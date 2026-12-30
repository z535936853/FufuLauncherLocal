namespace FufuLauncher.Services;

public sealed class DevVerifyStatusResult
{
	public bool Ok { get; init; }

	public int HttpStatusCode { get; init; }

	public string Code { get; init; } = string.Empty;

	public string Message { get; init; } = string.Empty;

	public bool Authorized { get; init; }

	public string Status { get; init; } = "unknown";
}
