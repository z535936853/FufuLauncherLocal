using System.Collections.Generic;

namespace FufuLauncher.Services.CodeSigning;

public sealed class TrustManifest
{
	public int SchemaVersion { get; set; }

	public string? Product { get; set; }

	public string? Purpose { get; set; }

	public string? GeneratedUtc { get; set; }

	public string? RootCertificateFile { get; set; }

	public string? IssuerCertificateFile { get; set; }

	public string? ManifestSignerCertificateFile { get; set; }

	public string? RootThumbprintSha256 { get; set; }

	public string? RootSubject { get; set; }

	public string? RootNotAfterUtc { get; set; }

	public string? IssuerThumbprintSha256 { get; set; }

	public string? IssuerSubject { get; set; }

	public string? ManifestSignerThumbprintSha256 { get; set; }

	public List<string> AllowedEkuOids { get; set; } = new List<string>();

	public string? CustomPolicyOid { get; set; }

	public string? SignerIdOuPrefix { get; set; }

	public int MaxLeafValidityDays { get; set; } = 1185;

	public string? RevocationListFile { get; set; }

	public string? RevocationListUrl { get; set; }

	public List<string> RevokedSerialNumbers { get; set; } = new List<string>();

	public List<string> AdditionalTrustedLeafThumbprintsSha256 { get; set; } = new List<string>();
}
