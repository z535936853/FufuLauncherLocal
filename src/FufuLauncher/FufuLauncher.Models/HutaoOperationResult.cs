namespace FufuLauncher.Models;

public sealed class HutaoOperationResult<T>
{
	public bool Ok { get; init; }

	public string Message { get; init; } = string.Empty;

	public T? Data { get; init; }

	public bool AuthInvalidated { get; init; }
}
