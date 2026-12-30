namespace FufuLauncher.Services.CodeSigning;

public sealed class TrustOperationResult
{
	public bool Ok { get; init; }

	public string Message { get; init; } = string.Empty;

	public bool NeedsElevation { get; init; }
}
