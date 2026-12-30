namespace FufuLauncher.Services.CodeSigning;

public sealed class ManifestSignatureEnvelope
{
	public int SchemaVersion { get; set; }

	public string Algorithm { get; set; } = string.Empty;

	public string SignerThumbprintSha256 { get; set; } = string.Empty;

	public string SignedFile { get; set; } = string.Empty;

	public string SignedFileSha256 { get; set; } = string.Empty;

	public string SignatureBase64 { get; set; } = string.Empty;

	public string SignedUtc { get; set; } = string.Empty;
}
