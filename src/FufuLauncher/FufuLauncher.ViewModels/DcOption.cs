namespace FufuLauncher.ViewModels;

public sealed class DcOption
{
	public string Title { get; init; } = string.Empty;

	public string? Value { get; init; }

	public override string ToString()
	{
		return Title;
	}
}
