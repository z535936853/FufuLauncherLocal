using System;
using System.Linq;
using System.Security.Cryptography.X509Certificates;

namespace FufuLauncher.Services.CodeSigning;

public sealed class VerifiedTrustPackage : IDisposable
{
	public required string Directory { get; init; }

	public required TrustManifest Manifest { get; init; }

	public required X509Certificate2 Root { get; init; }

	public required X509Certificate2 Issuer { get; init; }

	public X509Certificate2? ManifestSigner { get; init; }

	public string RootThumbprintSha256 { get; init; } = string.Empty;

	public string ManifestSignatureReason { get; init; } = string.Empty;

	public bool MatchesPinnedRoot { get; init; }

	public string SignerIdPrefix
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(Manifest.SignerIdOuPrefix))
			{
				return Manifest.SignerIdOuPrefix;
			}
			return "SignerId-";
		}
	}

	public bool IsRevoked(string serialNumberHex)
	{
		return Manifest.RevokedSerialNumbers.Any((string s) => s.Equals(serialNumberHex, StringComparison.OrdinalIgnoreCase));
	}

	public void Dispose()
	{
		Root.Dispose();
		Issuer.Dispose();
		ManifestSigner?.Dispose();
	}
}
