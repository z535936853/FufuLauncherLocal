using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using FufuLauncher.Helpers;

namespace FufuLauncher.Services.CodeSigning;

public static class CodeSignatureVerifier
{
	public static ModTrustResult VerifyFile(string filePath, VerifiedTrustPackage? package)
	{
		if (package == null)
		{
			return new ModTrustResult
			{
				FilePath = filePath,
				Status = ModTrustStatus.PackageUnavailable
			};
		}
		uint num = WinTrustInterop.VerifyFileIntegrity(filePath);
		bool flag = WinTrustInterop.IsContentDigestVerified(num);
		bool flag2 = num == 0;
		X509Certificate2 x509Certificate = TryReadLeaf(filePath);
		if (x509Certificate == null)
		{
			return new ModTrustResult
			{
				FilePath = filePath,
				Status = ModTrustStatus.Unsigned,
				OsChainTrusted = flag2
			};
		}
		try
		{
			string thumbprint = ManifestSignatureVerifier.Sha256Thumbprint(x509Certificate);
			string serialNumberHex = Convert.ToHexString(x509Certificate.GetSerialNumber());
			ModTrustResult modTrustResult = new ModTrustResult
			{
				FilePath = filePath,
				Status = ModTrustStatus.Untrusted,
				SignerSubject = x509Certificate.Subject,
				SignerId = CodeSigningPolicy.TryReadSignerId(x509Certificate, package.SignerIdPrefix),
				SerialNumberHex = serialNumberHex,
				ThumbprintSha256 = thumbprint,
				OsChainTrusted = flag2
			};
			if (!flag)
			{
				modTrustResult.Details.Add((num == 2148098064u) ? "ModTrust_Verify_BadDigest".GetLocalized() : string.Format("ModTrust_Verify_WinTrustFailed_Format".GetLocalized(), num));
				return modTrustResult.Clone(ModTrustStatus.Tampered);
			}
			if (package.Manifest.AdditionalTrustedLeafThumbprintsSha256.Any((string t) => t.Equals(thumbprint, StringComparison.OrdinalIgnoreCase)))
			{
				modTrustResult.Details.Add("ModTrust_Verify_Allowlisted".GetLocalized());
				return modTrustResult.Clone(ModTrustStatus.TrustedAllowlisted);
			}
			using (X509Chain x509Chain = new X509Chain())
			{
				x509Chain.ChainPolicy.TrustMode = X509ChainTrustMode.CustomRootTrust;
				x509Chain.ChainPolicy.CustomTrustStore.Add(package.Root);
				x509Chain.ChainPolicy.ExtraStore.Add(package.Issuer);
				x509Chain.ChainPolicy.RevocationMode = X509RevocationMode.NoCheck;
				x509Chain.ChainPolicy.ApplicationPolicy.Add(new Oid("1.3.6.1.5.5.7.3.3"));
				if (!x509Chain.Build(x509Certificate))
				{
					modTrustResult.Details.Add(string.Format("ModTrust_Verify_ChainIncomplete_Format".GetLocalized(), string.Join("; ", x509Chain.ChainStatus.Select((X509ChainStatus s) => s.StatusInformation.Trim()))));
					return modTrustResult;
				}
			}
			if (package.IsRevoked(modTrustResult.SerialNumberHex))
			{
				modTrustResult.Details.Add("ModTrust_Verify_Revoked".GetLocalized());
				return modTrustResult.Clone(ModTrustStatus.Revoked);
			}
			if (!CodeSigningPolicy.IsLeafPolicyCompliant(x509Certificate, package.Manifest.MaxLeafValidityDays, out IReadOnlyList<string> violations))
			{
				foreach (string item in violations)
				{
					modTrustResult.Details.Add(item);
				}
				return modTrustResult.Clone(ModTrustStatus.PolicyViolation);
			}
			if (!flag2)
			{
				modTrustResult.Details.Add("ModTrust_Verify_NoOsChain".GetLocalized());
			}
			modTrustResult.Details.Add("ModTrust_Verify_Compliant".GetLocalized());
			if (!string.IsNullOrEmpty(modTrustResult.SignerId))
			{
				modTrustResult.Details.Add(string.Format("ModTrust_Verify_SignerId_Format".GetLocalized(), modTrustResult.SignerId));
			}
			return modTrustResult.Clone(ModTrustStatus.TrustedPlatform);
		}
		finally
		{
			x509Certificate.Dispose();
		}
	}

	private static X509Certificate2? TryReadLeaf(string filePath)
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
}
