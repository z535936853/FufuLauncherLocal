namespace FufuLauncher.ViewModels;

public sealed class DcMoverRow
{
	public string Name { get; init; } = string.Empty;

	public string? Avatar { get; init; }

	public int Star { get; init; }

	public string CurrentText { get; init; } = string.Empty;

	public string PreviousText { get; init; } = string.Empty;

	public string ChangeText { get; init; } = string.Empty;

	public string ChangeGlyph { get; init; } = "";

	public string ChangeTag { get; init; } = "flat";
}
