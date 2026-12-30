namespace FufuLauncher.Models;

public sealed class CloudPullResult
{
	public bool Ok { get; init; }

	public int HttpStatusCode { get; init; }

	public string Code { get; init; } = string.Empty;

	public string Message { get; init; } = string.Empty;

	public string DataType { get; init; } = string.Empty;

	public string Slot { get; init; } = string.Empty;

	public string Sha256 { get; init; } = string.Empty;

	public long CompressedBytes { get; init; }

	public long RawBytes { get; init; }

	public string JsonContent { get; init; } = string.Empty;
}
