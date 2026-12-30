using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Security;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Security.Principal;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Constants;
using FufuLauncher.Helpers;

namespace FufuLauncher.Services.CodeSigning;

public sealed class CodeSigningTrustService
{
	private sealed class TrustIndex
	{
		public bool Ok { get; set; }

		public string? ReleaseId { get; set; }

		public List<TrustIndexFile> Files { get; set; } = new List<TrustIndexFile>();
	}

	private sealed class TrustIndexFile
	{
		public string Name { get; set; } = string.Empty;

		public string Sha256 { get; set; } = string.Empty;

		public long Size { get; set; }
	}

	public const string DefaultSyncEndpoint = "offline://certificate";

	public const string RootCerFileName = "ModsRootCA.cer";

	public const string PinnedRootFileName = "ModsRootCA.cer";

	private readonly object _sync = new object();

	private VerifiedTrustPackage? _package;

	private DateTime _lastLoadUtc = DateTime.MinValue;

	private string? _lastLoadError;

	public string? LastLoadError
	{
		get
		{
			lock (_sync)
			{
				return _lastLoadError;
			}
		}
	}

	public string SyncEndpoint { get; set; }

	public static string? PinnedRootCertificatePath
	{
		get
		{
			foreach (string item in TrustPackageLoader.CandidateDirectories())
			{
				string text = Path.Combine(item, "ModsRootCA.cer");
				if (File.Exists(text))
				{
					return text;
				}
			}
			return null;
		}
	}

	internal static string InstallStatePath => Path.Combine(AppPaths.SettingsDir, "trust-install-state.json");

	public CodeSigningTrustService()
	{
		SyncEndpoint = "offline://certificate";
	}

	public static string? GetPinnedRootThumbprint()
	{
		string pinnedRootCertificatePath = PinnedRootCertificatePath;
		if (pinnedRootCertificatePath == null)
		{
			return null;
		}
		try
		{
			using X509Certificate2 certificate = new X509Certificate2(pinnedRootCertificatePath);
			return ManifestSignatureVerifier.Sha256Thumbprint(certificate);
		}
		catch (Exception)
		{
			return null;
		}
	}

	public VerifiedTrustPackage? GetPackage(bool forceReload = false)
	{
		lock (_sync)
		{
			if (!forceReload && _package != null && DateTime.UtcNow - _lastLoadUtc < TimeSpan.FromMinutes(5.0))
			{
				return _package;
			}
			_package?.Dispose();
			_package = null;
			_lastLoadUtc = DateTime.UtcNow;
			_lastLoadError = null;
			string pinnedRootThumbprint = GetPinnedRootThumbprint();
			foreach (string item in TrustPackageLoader.CandidateDirectories())
			{
				if (!Directory.Exists(item) || !File.Exists(Path.Combine(item, "trust-manifest.json")))
				{
					continue;
				}
				try
				{
					VerifiedTrustPackage verifiedTrustPackage = TrustPackageLoader.Load(item, pinnedRootThumbprint);
					if (!verifiedTrustPackage.MatchesPinnedRoot)
					{
						_lastLoadError = string.Format("ModTrust_PkgRootMismatch_Format".GetLocalized(), verifiedTrustPackage.RootThumbprintSha256);
						verifiedTrustPackage.Dispose();
						continue;
					}
					_package = verifiedTrustPackage;
					return _package;
				}
				catch (Exception ex)
				{
					_lastLoadError = string.Format("ModTrust_PkgVerifyFailed_Format".GetLocalized(), item, ex.Message);
				}
			}
			return null;
		}
	}

	public TrustServiceStatus GetStatus()
	{
		string pinnedRootThumbprint = GetPinnedRootThumbprint();
		VerifiedTrustPackage package = GetPackage();
		if (package == null)
		{
			string text = TrustPackageLoader.CandidateDirectories().FirstOrDefault(Directory.Exists);
			return new TrustServiceStatus
			{
				PackageAvailable = (text != null),
				PackageVerified = false,
				MatchesPinnedRoot = false,
				PackageDirectory = text,
				PinnedRootThumbprintSha256 = pinnedRootThumbprint,
				SyncEndpoint = SyncEndpoint,
				PackageError = ((pinnedRootThumbprint == null) ? "ModTrust_NoPinnedRoot".GetLocalized() : (LastLoadError ?? "ModTrust_NoVerifiedPkg".GetLocalized()))
			};
		}
		bool flag = IsInstalled(package, TrustStoreScope.LocalMachine);
		bool flag2 = IsInstalled(package, TrustStoreScope.CurrentUser);
		TrustInstallState trustInstallState = ReadInstallState();
		bool flag3 = string.Equals(trustInstallState.RootThumbprintSha256, package.RootThumbprintSha256, StringComparison.OrdinalIgnoreCase);
		bool flag4 = flag && flag3 && trustInstallState.MachineInstalledUtc.HasValue;
		if (flag && !flag4)
		{
			trustInstallState.MachineInstalledUtc = DateTimeOffset.UtcNow;
			trustInstallState.RootThumbprintSha256 = package.RootThumbprintSha256;
			WriteInstallState(trustInstallState);
			flag4 = true;
		}
		bool flag5;
		if (flag)
		{
			flag5 = false;
			if (trustInstallState.UserInstalledUtc.HasValue)
			{
				trustInstallState.UserInstalledUtc = null;
				WriteInstallState(trustInstallState);
			}
		}
		else if (flag2)
		{
			flag5 = flag3 && trustInstallState.UserInstalledUtc.HasValue;
			if (!flag5)
			{
				trustInstallState.UserInstalledUtc = DateTimeOffset.UtcNow;
				trustInstallState.RootThumbprintSha256 = package.RootThumbprintSha256;
				WriteInstallState(trustInstallState);
				flag5 = true;
			}
		}
		else
		{
			flag5 = false;
		}
		return new TrustServiceStatus
		{
			PackageAvailable = true,
			PackageVerified = true,
			MatchesPinnedRoot = true,
			PackageDirectory = package.Directory,
			PinnedRootThumbprintSha256 = pinnedRootThumbprint,
			RootSubject = package.Root.Subject,
			RootThumbprintSha256 = package.RootThumbprintSha256,
			RootNotAfter = package.Root.NotAfter,
			RevokedCount = package.Manifest.RevokedSerialNumbers.Count,
			InstalledForCurrentUser = flag2,
			InstalledForLocalMachine = flag,
			UserScopeManaged = flag5,
			MachineScopeManaged = flag4,
			MachineProvidesTrust = flag,
			SyncEndpoint = SyncEndpoint
		};
	}

	private static TrustInstallState ReadInstallState()
	{
		try
		{
			if (!File.Exists(InstallStatePath))
			{
				return new TrustInstallState();
			}
			return JsonSerializer.Deserialize<TrustInstallState>(File.ReadAllText(InstallStatePath)) ?? new TrustInstallState();
		}
		catch (Exception)
		{
			return new TrustInstallState();
		}
	}

	private static void WriteInstallState(TrustInstallState state)
	{
		try
		{
			Directory.CreateDirectory(AppPaths.SettingsDir);
			string text = InstallStatePath + ".tmp";
			File.WriteAllText(text, JsonSerializer.Serialize(state, new JsonSerializerOptions
			{
				WriteIndented = true
			}));
			if (File.Exists(InstallStatePath))
			{
				File.Replace(text, InstallStatePath, null, ignoreMetadataErrors: true);
			}
			else
			{
				File.Move(text, InstallStatePath);
			}
		}
		catch (Exception)
		{
		}
	}

	private static void MarkScopeInstalled(VerifiedTrustPackage package, TrustStoreScope scope)
	{
		TrustInstallState trustInstallState = ReadInstallState();
		trustInstallState.RootThumbprintSha256 = package.RootThumbprintSha256;
		if (scope == TrustStoreScope.CurrentUser)
		{
			trustInstallState.UserInstalledUtc = DateTimeOffset.UtcNow;
		}
		else
		{
			trustInstallState.MachineInstalledUtc = DateTimeOffset.UtcNow;
		}
		WriteInstallState(trustInstallState);
	}

	private static void MarkScopeUninstalled(TrustStoreScope scope)
	{
		TrustInstallState trustInstallState = ReadInstallState();
		if (scope == TrustStoreScope.CurrentUser)
		{
			trustInstallState.UserInstalledUtc = null;
		}
		else
		{
			trustInstallState.MachineInstalledUtc = null;
		}
		WriteInstallState(trustInstallState);
	}

	public static bool IsInstalled(VerifiedTrustPackage package, TrustStoreScope scope)
	{
		if (IsCertificateInstalled(package.Root, StoreName.Root, scope, bySha256: true))
		{
			return IsCertificateInstalled(package.Issuer, StoreName.CertificateAuthority, scope, bySha256: true);
		}
		return false;
	}

	private static bool IsCertificateInstalled(X509Certificate2 certificate, StoreName storeName, TrustStoreScope scope, bool bySha256)
	{
		StoreLocation storeLocation = ((scope == TrustStoreScope.CurrentUser) ? StoreLocation.CurrentUser : StoreLocation.LocalMachine);
		try
		{
			using X509Store x509Store = new X509Store(storeName, storeLocation);
			x509Store.Open(OpenFlags.OpenExistingOnly);
			string expected = (bySha256 ? ManifestSignatureVerifier.Sha256Thumbprint(certificate) : certificate.Thumbprint.ToUpperInvariant());
			return x509Store.Certificates.Find(X509FindType.FindByThumbprint, certificate.Thumbprint, validOnly: false).Cast<X509Certificate2>().Any((X509Certificate2 c) => string.Equals(ManifestSignatureVerifier.Sha256Thumbprint(c), expected, StringComparison.OrdinalIgnoreCase));
		}
		catch (Exception)
		{
			return false;
		}
	}

	public TrustOperationResult InstallRoot(TrustStoreScope scope)
	{
		VerifiedTrustPackage package = GetPackage(forceReload: true);
		if (package == null)
		{
			return new TrustOperationResult
			{
				Ok = false,
				Message = "ModTrust_InstallPkgUnavailable".GetLocalized()
			};
		}
		if (scope == TrustStoreScope.CurrentUser && IsInstalled(package, TrustStoreScope.LocalMachine))
		{
			return new TrustOperationResult
			{
				Ok = false,
				Message = "ModTrust_MachineAlreadyCoversUser".GetLocalized()
			};
		}
		int added = 0;
		bool denied = false;
		string lastError = null;
		TryStoreOperation(scope, "install", delegate
		{
			if (AddToStore(package.Root, StoreName.Root, scope))
			{
				added++;
			}
			if (AddToStore(package.Issuer, StoreName.CertificateAuthority, scope))
			{
				added++;
			}
		}, ref denied, ref lastError);
		string arg = ((scope == TrustStoreScope.CurrentUser) ? "ModTrust_ScopeUser".GetLocalized() : "ModTrust_ScopeMachine".GetLocalized());
		if (denied)
		{
			return new TrustOperationResult
			{
				Ok = false,
				NeedsElevation = true,
				Message = (string.IsNullOrWhiteSpace(lastError) ? "ModTrust_AdminRequiredInstall".GetLocalized() : string.Format("ModTrust_AdminRequiredInstallDetail_Format".GetLocalized(), lastError))
			};
		}
		if (lastError != null)
		{
			return new TrustOperationResult
			{
				Ok = false,
				Message = string.Format("ModTrust_InstallFailedMsg_Format".GetLocalized(), lastError)
			};
		}
		MarkScopeInstalled(package, scope);
		return new TrustOperationResult
		{
			Ok = true,
			Message = ((added == 0) ? "ModTrust_CertAlreadyInstalled".GetLocalized() : string.Format("ModTrust_CertInstalledScope_Format".GetLocalized(), arg))
		};
	}

	private static void TryStoreOperation(TrustStoreScope scope, string action, Action operation, ref bool denied, ref string? lastError)
	{
		try
		{
			operation();
		}
		catch (Exception ex) when (IsAccessDenied(ex))
		{
			denied = true;
			lastError = ex.Message;
		}
		catch (Exception ex2)
		{
			lastError = ex2.Message;
		}
	}

	private static bool IsAccessDenied(Exception exception)
	{
		for (Exception ex = exception; ex != null; ex = ex.InnerException)
		{
			if ((ex is UnauthorizedAccessException || ex is SecurityException) ? true : false)
			{
				return true;
			}
			int num = ex.HResult & 0xFFFF;
			if ((num == 5 || num == 32) ? true : false)
			{
				return true;
			}
			if (ex.Message.Contains("拒绝访问", StringComparison.Ordinal) || ex.Message.Contains("Access is denied", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	private static bool AddToStore(X509Certificate2 certificate, StoreName storeName, TrustStoreScope scope)
	{
		using X509Store x509Store = new X509Store(storeName, (scope == TrustStoreScope.CurrentUser) ? StoreLocation.CurrentUser : StoreLocation.LocalMachine);
		x509Store.Open(OpenFlags.ReadWrite);
		if (x509Store.Certificates.Find(X509FindType.FindByThumbprint, certificate.Thumbprint, validOnly: false).Cast<X509Certificate2>().Any((X509Certificate2 c) => string.Equals(ManifestSignatureVerifier.Sha256Thumbprint(c), ManifestSignatureVerifier.Sha256Thumbprint(certificate), StringComparison.OrdinalIgnoreCase)))
		{
			return false;
		}
		x509Store.Add(certificate);
		return true;
	}

	public TrustOperationResult UninstallRoot(TrustStoreScope scope)
	{
		VerifiedTrustPackage package = GetPackage(forceReload: true);
		if (package == null)
		{
			return new TrustOperationResult
			{
				Ok = false,
				Message = "ModTrust_UninstallPkgUnavailable".GetLocalized()
			};
		}
		if (scope == TrustStoreScope.CurrentUser && IsInstalled(package, TrustStoreScope.LocalMachine))
		{
			return new TrustOperationResult
			{
				Ok = false,
				Message = "ModTrust_UninstallFromMachine".GetLocalized()
			};
		}
		TrustInstallState trustInstallState = ReadInstallState();
		if (!string.Equals(trustInstallState.RootThumbprintSha256, package.RootThumbprintSha256, StringComparison.OrdinalIgnoreCase) || !((scope == TrustStoreScope.CurrentUser) ? trustInstallState.UserInstalledUtc.HasValue : trustInstallState.MachineInstalledUtc.HasValue))
		{
			return new TrustOperationResult
			{
				Ok = false,
				Message = ((scope == TrustStoreScope.CurrentUser) ? "ModTrust_NoUserCertToUninstall".GetLocalized() : "ModTrust_NoMachineCertToUninstall".GetLocalized())
			};
		}
		int removed = 0;
		bool denied = false;
		string lastError = null;
		TryStoreOperation(scope, "uninstall", delegate
		{
			removed += RemoveFromStore(package.Root, StoreName.Root, scope);
			removed += RemoveFromStore(package.Issuer, StoreName.CertificateAuthority, scope);
		}, ref denied, ref lastError);
		string arg = ((scope == TrustStoreScope.CurrentUser) ? "ModTrust_ScopeUser".GetLocalized() : "ModTrust_ScopeMachine".GetLocalized());
		if (denied)
		{
			return new TrustOperationResult
			{
				Ok = false,
				NeedsElevation = true,
				Message = (string.IsNullOrWhiteSpace(lastError) ? "ModTrust_AdminRequiredUninstall".GetLocalized() : string.Format("ModTrust_AdminRequiredUninstallDetail_Format".GetLocalized(), lastError))
			};
		}
		if (lastError != null)
		{
			return new TrustOperationResult
			{
				Ok = false,
				Message = string.Format("ModTrust_UninstallFailedMsg_Format".GetLocalized(), lastError)
			};
		}
		MarkScopeUninstalled(scope);
		return new TrustOperationResult
		{
			Ok = true,
			Message = ((removed == 0) ? "ModTrust_CertNotInstalled".GetLocalized() : string.Format("ModTrust_CertUninstalledScope_Format".GetLocalized(), arg))
		};
	}

	private static int RemoveFromStore(X509Certificate2 certificate, StoreName storeName, TrustStoreScope scope)
	{
		using X509Store x509Store = new X509Store(storeName, (scope == TrustStoreScope.CurrentUser) ? StoreLocation.CurrentUser : StoreLocation.LocalMachine);
		x509Store.Open(OpenFlags.ReadWrite);
		List<X509Certificate2> list = (from X509Certificate2 c in x509Store.Certificates.Find(X509FindType.FindByThumbprint, certificate.Thumbprint, validOnly: false)
			where string.Equals(ManifestSignatureVerifier.Sha256Thumbprint(c), ManifestSignatureVerifier.Sha256Thumbprint(certificate), StringComparison.OrdinalIgnoreCase)
			select c).ToList();
		foreach (X509Certificate2 item in list)
		{
			x509Store.Remove(item);
		}
		return list.Count;
	}

	public static bool IsElevated()
	{
		try
		{
			using WindowsIdentity ntIdentity = WindowsIdentity.GetCurrent();
			return new WindowsPrincipal(ntIdentity).IsInRole(WindowsBuiltInRole.Administrator);
		}
		catch
		{
			return false;
		}
	}

	public async Task<TrustOperationResult> SyncFromEndpointAsync(string? endpoint = null, CancellationToken cancellationToken = default(CancellationToken))
	{
		string url = (string.IsNullOrWhiteSpace(endpoint) ? SyncEndpoint : endpoint).TrimEnd('/');
		if (!Uri.TryCreate(url, UriKind.Absolute, out Uri result) || result.Scheme != Uri.UriSchemeHttps || LocalNetworkPolicy.IsVendor(result))
		{
			return new TrustOperationResult
			{
				Ok = false,
				Message = "本地版不连接芙芙证书服务。"
			};
		}
		string pin = GetPinnedRootThumbprint();
		if (pin == null)
		{
			return new TrustOperationResult
			{
				Ok = false,
				Message = "ModTrust_SyncNoPinnedRoot".GetLocalized()
			};
		}
		string temporary = Path.Combine(Path.GetTempPath(), "FufuLauncher-TrustSync-" + Guid.NewGuid().ToString("N").Substring(0, 8));
		try
		{
			Directory.CreateDirectory(temporary);
			using HttpClient client = new HttpClient
			{
				Timeout = TimeSpan.FromSeconds(45.0)
			};
			client.DefaultRequestHeaders.UserAgent.ParseAdd("FufuLauncher-TrustSync/1.0");
			TrustIndex index = JsonSerializer.Deserialize<TrustIndex>(await client.GetStringAsync(ApiEndpoints.GetCertificateSyncIndexUrl(url), cancellationToken).ConfigureAwait(continueOnCapturedContext: false), new JsonSerializerOptions
			{
				PropertyNameCaseInsensitive = true
			});
			if (index == null || !index.Ok || index.Files.Count == 0)
			{
				return new TrustOperationResult
				{
					Ok = false,
					Message = "ModTrust_SyncInvalidIndex".GetLocalized()
				};
			}
			foreach (TrustIndexFile file in index.Files)
			{
				if (string.IsNullOrWhiteSpace(file.Name) || file.Name.Contains("..", StringComparison.Ordinal))
				{
					return new TrustOperationResult
					{
						Ok = false,
						Message = "ModTrust_SyncIllegalFilename".GetLocalized()
					};
				}
				byte[] array = await client.GetByteArrayAsync(ApiEndpoints.GetCertificateSyncFileUrl(url, file.Name), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				string text = Convert.ToHexString(SHA256.HashData(array));
				if (!string.Equals(text, file.Sha256, StringComparison.OrdinalIgnoreCase))
				{
					return new TrustOperationResult
					{
						Ok = false,
						Message = string.Format("ModTrust_SyncHashMismatch_Format".GetLocalized(), file.Name, file.Sha256, text)
					};
				}
				await File.WriteAllBytesAsync(Path.Combine(temporary, file.Name), array, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			}
			using VerifiedTrustPackage verifiedTrustPackage = TrustPackageLoader.Load(temporary, pin);
			if (!verifiedTrustPackage.MatchesPinnedRoot)
			{
				return new TrustOperationResult
				{
					Ok = false,
					Message = "ModTrust_SyncRootMismatch".GetLocalized()
				};
			}
			string text2 = Path.Combine(AppPaths.RootDir, "Trust");
			string text3 = text2 + ".new";
			if (Directory.Exists(text3))
			{
				Directory.Delete(text3, recursive: true);
			}
			Directory.CreateDirectory(text3);
			string[] files = Directory.GetFiles(temporary);
			foreach (string text4 in files)
			{
				File.Copy(text4, Path.Combine(text3, Path.GetFileName(text4)), overwrite: true);
			}
			if (Directory.Exists(text2))
			{
				Directory.Delete(text2, recursive: true);
			}
			Directory.Move(text3, text2);
			GetPackage(forceReload: true);
			return new TrustOperationResult
			{
				Ok = true,
				Message = string.Format("ModTrust_SyncUpdated_Format".GetLocalized(), index.ReleaseId, verifiedTrustPackage.Manifest.RevokedSerialNumbers.Count)
			};
		}
		catch (Exception ex)
		{
			return new TrustOperationResult
			{
				Ok = false,
				Message = string.Format("ModTrust_SyncFailed_Format".GetLocalized(), ex.Message)
			};
		}
		finally
		{
			try
			{
				if (Directory.Exists(temporary))
				{
					Directory.Delete(temporary, recursive: true);
				}
			}
			catch (Exception)
			{
			}
		}
	}
}
