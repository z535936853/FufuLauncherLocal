namespace FufuLauncher.ViewModels;

public sealed class DcBar
{
	public string Label { get; init; } = string.Empty;

	public double Value { get; init; }

	public string ValueText { get; init; } = string.Empty;

	public string ColorTag { get; init; } = "accent";

	public bool IsHighlighted { get; init; }
}
