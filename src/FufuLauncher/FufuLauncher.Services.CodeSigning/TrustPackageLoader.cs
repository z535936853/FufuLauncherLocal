using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json;
using FufuLauncher.Helpers;

namespace FufuLauncher.Services.CodeSigning;

public static class TrustPackageLoader
{
	public const string ManifestFileName = "trust-manifest.json";

	public const string ManifestSignatureFileName = "trust-manifest.json.sig";

	public const string RootCerFileName = "ModsRootCA.cer";

	public const string IssuerCerFileName = "ModsIntermediateCA.cer";

	public const string SignerCerFileName = "ModsManifestSigner.cer";

	public const string CrlFileName = "mods.crl";

	private static readonly JsonSerializerOptions ManifestJsonOptions = new JsonSerializerOptions
	{
		PropertyNameCaseInsensitive = true
	};

	public static VerifiedTrustPackage Load(string directory, string? pinnedRootThumbprintSha256 = null)
	{
		string path = Path.Combine(directory, "trust-manifest.json");
		string path2 = Path.Combine(directory, "trust-manifest.json.sig");
		string text = Path.Combine(directory, "ModsRootCA.cer");
		string text2 = Path.Combine(directory, "ModsIntermediateCA.cer");
		string text3 = Path.Combine(directory, "ModsManifestSigner.cer");
		if (!File.Exists(path))
		{
			throw new TrustPackageException("missing trust-manifest.json");
		}
		if (!File.Exists(path2))
		{
			throw new TrustPackageException("missing trust-manifest.json.sig (unsigned manifests are rejected)");
		}
		if (!File.Exists(text))
		{
			throw new TrustPackageException("missing ModsRootCA.cer");
		}
		if (!File.Exists(text2))
		{
			throw new TrustPackageException("missing ModsIntermediateCA.cer");
		}
		byte[] array = File.ReadAllBytes(path);
		TrustManifest trustManifest;
		try
		{
			trustManifest = JsonSerializer.Deserialize<TrustManifest>(array, ManifestJsonOptions) ?? throw new TrustPackageException("ModTrust_Pkg_ManifestEmpty".GetLocalized());
		}
		catch (JsonException ex)
		{
			throw new TrustPackageException(string.Format("ModTrust_Pkg_ManifestInvalidJson_Format".GetLocalized(), ex.Message));
		}
		X509Certificate2 x509Certificate = new X509Certificate2(text);
		X509Certificate2 x509Certificate2 = new X509Certificate2(text2);
		X509Certificate2 x509Certificate3 = (File.Exists(text3) ? new X509Certificate2(text3) : null);
		try
		{
			string text4 = ManifestSignatureVerifier.Sha256Thumbprint(x509Certificate);
			string b = ManifestSignatureVerifier.Sha256Thumbprint(x509Certificate2);
			if (!string.Equals(trustManifest.RootThumbprintSha256, text4, StringComparison.OrdinalIgnoreCase))
			{
				throw new TrustPackageException("ModTrust_Pkg_RootThumbprintMismatch".GetLocalized());
			}
			if (!string.Equals(trustManifest.IssuerThumbprintSha256, b, StringComparison.OrdinalIgnoreCase))
			{
				throw new TrustPackageException("ModTrust_Pkg_IssuingThumbprintMismatch".GetLocalized());
			}
			if (x509Certificate.Subject != x509Certificate.Issuer)
			{
				throw new TrustPackageException("ModTrust_Pkg_RootNotSelfSigned".GetLocalized());
			}
			if (x509Certificate.HasPrivateKey)
			{
				throw new TrustPackageException("ModTrust_Pkg_RootHasPrivateKey".GetLocalized());
			}
			string reason = "ModTrust_Pkg_NoSignerCert".GetLocalized();
			bool flag = false;
			if (x509Certificate3 != null)
			{
				flag = ManifestSignatureVerifier.Verify(array, File.ReadAllText(path2), x509Certificate3, out reason);
				if (flag)
				{
					using X509Chain x509Chain = new X509Chain();
					x509Chain.ChainPolicy.TrustMode = X509ChainTrustMode.CustomRootTrust;
					x509Chain.ChainPolicy.CustomTrustStore.Add(x509Certificate);
					x509Chain.ChainPolicy.ExtraStore.Add(x509Certificate2);
					x509Chain.ChainPolicy.RevocationMode = X509RevocationMode.NoCheck;
					x509Chain.ChainPolicy.ApplicationPolicy.Add(new Oid("1.3.6.1.5.5.7.3.3"));
					if (!x509Chain.Build(x509Certificate3))
					{
						flag = false;
						reason = "ModTrust_Pkg_SignerNotChained".GetLocalized();
					}
					else if (!string.IsNullOrWhiteSpace(trustManifest.ManifestSignerThumbprintSha256) && !string.Equals(trustManifest.ManifestSignerThumbprintSha256, ManifestSignatureVerifier.Sha256Thumbprint(x509Certificate3), StringComparison.OrdinalIgnoreCase))
					{
						flag = false;
						reason = "ModTrust_Pkg_SignerThumbprintMismatch".GetLocalized();
					}
				}
			}
			if (!flag)
			{
				throw new TrustPackageException(string.Format("ModTrust_Pkg_ManifestSigInvalid_Format".GetLocalized(), reason));
			}
			bool matchesPinnedRoot = string.IsNullOrWhiteSpace(pinnedRootThumbprintSha256) || string.Equals(pinnedRootThumbprintSha256, text4, StringComparison.OrdinalIgnoreCase);
			return new VerifiedTrustPackage
			{
				Directory = directory,
				Manifest = trustManifest,
				Root = x509Certificate,
				Issuer = x509Certificate2,
				ManifestSigner = x509Certificate3,
				RootThumbprintSha256 = text4,
				ManifestSignatureReason = reason,
				MatchesPinnedRoot = matchesPinnedRoot
			};
		}
		catch
		{
			x509Certificate.Dispose();
			x509Certificate2.Dispose();
			x509Certificate3?.Dispose();
			throw;
		}
	}

	public static IReadOnlyList<string> ReadRevokedSerials(string directory)
	{
		try
		{
			string path = Path.Combine(directory, "trust-manifest.json");
			if (!File.Exists(path))
			{
				return Array.Empty<string>();
			}
			IReadOnlyList<string> readOnlyList = JsonSerializer.Deserialize<TrustManifest>(File.ReadAllBytes(path), ManifestJsonOptions)?.RevokedSerialNumbers;
			return readOnlyList ?? Array.Empty<string>();
		}
		catch (Exception)
		{
			return Array.Empty<string>();
		}
	}

	public static IReadOnlyList<string> CandidateDirectories()
	{
		return new string[2]
		{
			Path.Combine(AppPaths.RootDir, "Trust"),
			Path.Combine(AppContext.BaseDirectory, "Assets", "Trust")
		};
	}
}
