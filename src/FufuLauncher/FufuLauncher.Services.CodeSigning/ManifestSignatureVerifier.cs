using System;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json;
using FufuLauncher.Helpers;

namespace FufuLauncher.Services.CodeSigning;

public static class ManifestSignatureVerifier
{
	public const string ExpectedAlgorithm = "RSASSA-PKCS1-v1_5-SHA256";

	public static bool Verify(byte[] manifestBytes, string signatureJson, X509Certificate2 signerCertificate, out string reason)
	{
		try
		{
			ManifestSignatureEnvelope manifestSignatureEnvelope = JsonSerializer.Deserialize<ManifestSignatureEnvelope>(signatureJson);
			if (manifestSignatureEnvelope == null)
			{
				reason = "ModTrust_Manifest_InvalidEnvelope".GetLocalized();
				return false;
			}
			if (!string.Equals(manifestSignatureEnvelope.Algorithm, "RSASSA-PKCS1-v1_5-SHA256", StringComparison.Ordinal))
			{
				reason = string.Format("ModTrust_Manifest_UnsupportedAlg_Format".GetLocalized(), manifestSignatureEnvelope.Algorithm);
				return false;
			}
			if (!string.Equals(manifestSignatureEnvelope.SignerThumbprintSha256, Sha256Thumbprint(signerCertificate), StringComparison.OrdinalIgnoreCase))
			{
				reason = "ModTrust_Manifest_ThumbprintMismatch".GetLocalized();
				return false;
			}
			if (!string.Equals(manifestSignatureEnvelope.SignedFileSha256, Convert.ToHexString(SHA256.HashData(manifestBytes)), StringComparison.OrdinalIgnoreCase))
			{
				reason = "ModTrust_Manifest_HashMismatch".GetLocalized();
				return false;
			}
			using RSA rSA = signerCertificate.GetRSAPublicKey();
			if (rSA == null)
			{
				reason = "ModTrust_Manifest_NotRsa".GetLocalized();
				return false;
			}
			byte[] signature = Convert.FromBase64String(manifestSignatureEnvelope.SignatureBase64);
			if (!rSA.VerifyData(manifestBytes, signature, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1))
			{
				reason = "ModTrust_Manifest_SigVerifyFailed".GetLocalized();
				return false;
			}
			reason = "ok";
			return true;
		}
		catch (Exception ex)
		{
			reason = string.Format("ModTrust_Manifest_VerifyException_Format".GetLocalized(), ex.Message);
			return false;
		}
	}

	public static string Sha256Thumbprint(X509Certificate2 certificate)
	{
		return Convert.ToHexString(SHA256.HashData(certificate.RawData));
	}
}
