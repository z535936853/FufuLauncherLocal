namespace FufuLauncher.ViewModels;

public sealed class DcKpiTile
{
	public string Glyph { get; init; } = "";

	public string Title { get; init; } = string.Empty;

	public string Value { get; init; } = "-";

	public string Caption { get; init; } = string.Empty;

	public string ColorTag { get; init; } = "accent";

	public bool HasCaption => !string.IsNullOrEmpty(Caption);
}
