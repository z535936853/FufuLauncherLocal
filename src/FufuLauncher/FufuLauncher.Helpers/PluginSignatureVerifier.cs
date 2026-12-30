using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;

namespace FufuLauncher.Helpers;

public static class PluginSignatureVerifier
{
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct WinTrustFileInfo
	{
		public uint StructSize;

		public nint FilePath;

		public nint FileHandle;

		public nint KnownSubject;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct WinTrustData
	{
		public uint StructSize;

		public nint PolicyCallbackData;

		public nint SipClientData;

		public uint UiChoice;

		public uint RevocationChecks;

		public uint UnionChoice;

		public nint FileInfo;

		public uint StateAction;

		public nint StateData;

		public nint UrlReference;

		public uint ProvFlags;

		public uint UiContext;
	}

	private const uint TRUST_E_NOSIGNATURE = 2148204800u;

	private const uint TRUST_E_BAD_DIGEST = 2148098064u;

	private const uint TRUST_E_SUBJECT_NOT_TRUSTED = 2148204548u;

	private const uint CERT_E_EXPIRED = 2148204801u;

	private const uint CERT_E_UNTRUSTEDTESTROOT = 2148204802u;

	private const uint CERT_E_CHAINING = 2148204810u;

	private const uint CERT_E_REVOKED = 2148204812u;

	private const uint CERT_E_UNTRUSTEDROOT = 2148204809u;

	private const uint CERT_E_WRONG_USAGE = 2148204816u;

	private const uint WTD_UI_NONE = 2u;

	private const uint WTD_REVOKE_NONE = 0u;

	private const uint WTD_CHOICE_FILE = 1u;

	private const uint WTD_STATEACTION_IGNORE = 0u;

	private const uint WTD_REVOCATION_CHECK_NONE = 16u;

	private const uint WTD_CACHE_ONLY_URL_RETRIEVAL = 4096u;

	private static readonly Guid WINTRUST_ACTION_GENERIC_VERIFY_V2 = new Guid("00AAC56B-CD44-11d0-8CC2-00C04FC295EE");

	[DllImport("wintrust.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
	private static extern uint WinVerifyTrust(nint hwnd, [MarshalAs(UnmanagedType.LPStruct)] Guid actionId, nint data);

	public static IReadOnlyList<PluginSignatureInfo> VerifyInstalledPlugins()
	{
		List<PluginSignatureInfo> list = new List<PluginSignatureInfo>();
		try
		{
			string text = Path.Combine(AppContext.BaseDirectory, "Plugins");
			if (!Directory.Exists(text))
			{
				return list;
			}
			foreach (string item in EnumeratePluginFiles(text))
			{
				list.Add(VerifyFile(item));
			}
		}
		catch (Exception)
		{
		}
		return list.OrderBy<PluginSignatureInfo, string>((PluginSignatureInfo info) => info.DisplayName, StringComparer.OrdinalIgnoreCase).ThenBy<PluginSignatureInfo, string>((PluginSignatureInfo info) => info.FilePath, StringComparer.OrdinalIgnoreCase).ToList();
	}

	public static PluginSignatureInfo VerifyFile(string filePath)
	{
		PluginSignatureInfo pluginSignatureInfo = new PluginSignatureInfo
		{
			FilePath = filePath
		};
		string fileName = Path.GetFileName(Path.GetDirectoryName(filePath) ?? string.Empty);
		pluginSignatureInfo.DisplayName = (string.IsNullOrEmpty(fileName) ? Path.GetFileName(filePath) : fileName);
		uint num = VerifyTrust(filePath);
		X509Certificate2 x509Certificate = TryReadCertificate(filePath);
		pluginSignatureInfo.IsSigned = x509Certificate != null || num != 2148204800u;
		pluginSignatureInfo.IsTrusted = pluginSignatureInfo.IsSigned && num == 0;
		pluginSignatureInfo.TrustStatus = DescribeTrust(num, pluginSignatureInfo.IsSigned);
		pluginSignatureInfo.Details.Add(new PluginSignatureDetail("PluginSignature_File".GetLocalized(), filePath));
		if (x509Certificate != null)
		{
			pluginSignatureInfo.Details.Add(new PluginSignatureDetail("PluginSignature_Signer".GetLocalized(), x509Certificate.Subject));
			pluginSignatureInfo.Details.Add(new PluginSignatureDetail("PluginSignature_Issuer".GetLocalized(), x509Certificate.Issuer));
			pluginSignatureInfo.Details.Add(new PluginSignatureDetail("PluginSignature_SerialNumber".GetLocalized(), x509Certificate.SerialNumber));
			pluginSignatureInfo.Details.Add(new PluginSignatureDetail("PluginSignature_Thumbprint".GetLocalized(), x509Certificate.Thumbprint));
			pluginSignatureInfo.Details.Add(new PluginSignatureDetail("PluginSignature_ValidFrom".GetLocalized(), x509Certificate.NotBefore.ToString("yyyy-MM-dd HH:mm:ss")));
			pluginSignatureInfo.Details.Add(new PluginSignatureDetail("PluginSignature_ValidTo".GetLocalized(), x509Certificate.NotAfter.ToString("yyyy-MM-dd HH:mm:ss")));
			pluginSignatureInfo.Details.Add(new PluginSignatureDetail("PluginSignature_SignatureAlgorithm".GetLocalized(), GetAlgorithmName(x509Certificate)));
			pluginSignatureInfo.Details.Add(new PluginSignatureDetail("PluginSignature_PublicKey".GetLocalized(), GetPublicKeyName(x509Certificate)));
			x509Certificate.Dispose();
		}
		pluginSignatureInfo.Details.Add(new PluginSignatureDetail("PluginSignature_TrustStatus".GetLocalized(), pluginSignatureInfo.TrustStatus));
		return pluginSignatureInfo;
	}

	private static IEnumerable<string> EnumeratePluginFiles(string pluginsDir)
	{
		try
		{
			return Directory.GetFiles(pluginsDir, "*", SearchOption.AllDirectories).Where(IsPluginFile).ToList();
		}
		catch (Exception)
		{
			return Array.Empty<string>();
		}
	}

	private static bool IsPluginFile(string path)
	{
		string fileName = Path.GetFileName(path);
		if (!fileName.EndsWith(".dll", StringComparison.OrdinalIgnoreCase) && !fileName.EndsWith(".dll.disabled", StringComparison.OrdinalIgnoreCase))
		{
			return fileName.EndsWith(".disabled", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	private static X509Certificate2? TryReadCertificate(string filePath)
	{
		try
		{
			return new X509Certificate2(X509Certificate.CreateFromSignedFile(filePath));
		}
		catch (Exception)
		{
			return null;
		}
	}

	private static uint VerifyTrust(string filePath)
	{
		nint num = IntPtr.Zero;
		nint num2 = IntPtr.Zero;
		nint num3 = IntPtr.Zero;
		try
		{
			num = Marshal.StringToHGlobalUni(filePath);
			WinTrustFileInfo structure = new WinTrustFileInfo
			{
				StructSize = (uint)Marshal.SizeOf<WinTrustFileInfo>(),
				FilePath = num,
				FileHandle = IntPtr.Zero,
				KnownSubject = IntPtr.Zero
			};
			num2 = Marshal.AllocHGlobal(Marshal.SizeOf<WinTrustFileInfo>());
			Marshal.StructureToPtr(structure, num2, fDeleteOld: false);
			WinTrustData structure2 = new WinTrustData
			{
				StructSize = (uint)Marshal.SizeOf<WinTrustData>(),
				PolicyCallbackData = IntPtr.Zero,
				SipClientData = IntPtr.Zero,
				UiChoice = 2u,
				RevocationChecks = 0u,
				UnionChoice = 1u,
				FileInfo = num2,
				StateAction = 0u,
				StateData = IntPtr.Zero,
				UrlReference = IntPtr.Zero,
				ProvFlags = 4112u,
				UiContext = 0u
			};
			num3 = Marshal.AllocHGlobal(Marshal.SizeOf<WinTrustData>());
			Marshal.StructureToPtr(structure2, num3, fDeleteOld: false);
			return WinVerifyTrust(IntPtr.Zero, WINTRUST_ACTION_GENERIC_VERIFY_V2, num3);
		}
		catch (Exception)
		{
			return 2148204800u;
		}
		finally
		{
			if (num3 != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(num3);
			}
			if (num2 != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(num2);
			}
			if (num != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(num);
			}
		}
	}

	private static string DescribeTrust(uint trustResult, bool isSigned)
	{
		string text;
		switch (trustResult)
		{
		case 0u:
			return "PluginSignature_TrustValid".GetLocalized();
		case 2148204800u:
			return "PluginSignature_TrustNotSigned".GetLocalized();
		case 2148098064u:
			text = "PluginSignature_TrustBadDigest";
			break;
		case 2148204548u:
			text = "PluginSignature_TrustSubjectNotTrusted";
			break;
		case 2148204801u:
			text = "PluginSignature_TrustExpired";
			break;
		case 2148204812u:
			text = "PluginSignature_TrustRevoked";
			break;
		case 2148204809u:
			text = "PluginSignature_TrustUntrustedRoot";
			break;
		case 2148204802u:
			text = "PluginSignature_TrustUntrustedRoot";
			break;
		case 2148204810u:
			text = "PluginSignature_TrustUntrustedRoot";
			break;
		case 2148204816u:
			text = "PluginSignature_TrustWrongUsage";
			break;
		default:
			text = null;
			break;
		}
		string text2 = text;
		if (text2 != null)
		{
			return text2.GetLocalized();
		}
		if (!isSigned)
		{
			return "PluginSignature_TrustNotSigned".GetLocalized();
		}
		return string.Format("PluginSignature_TrustUnknown".GetLocalized(), trustResult.ToString("X8"));
	}

	private static string GetAlgorithmName(X509Certificate2 certificate)
	{
		try
		{
			return certificate.SignatureAlgorithm.FriendlyName ?? certificate.SignatureAlgorithm.Value ?? string.Empty;
		}
		catch (Exception)
		{
			return string.Empty;
		}
	}

	private static string GetPublicKeyName(X509Certificate2 certificate)
	{
		try
		{
			return certificate.PublicKey.Oid.FriendlyName ?? certificate.PublicKey.Oid.Value ?? string.Empty;
		}
		catch (Exception)
		{
			return string.Empty;
		}
	}
}
