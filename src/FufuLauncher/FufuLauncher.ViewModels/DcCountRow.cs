namespace FufuLauncher.ViewModels;

public sealed class DcCountRow
{
	public int Position { get; init; }

	public string PositionText => Position.ToString();

	public string Name { get; init; } = string.Empty;

	public string? Icon { get; init; }

	public int Star { get; init; } = 5;

	public string CountText { get; init; } = string.Empty;

	public string DetailText { get; init; } = string.Empty;

	public double Ratio { get; init; }

	public bool HasIcon => !string.IsNullOrEmpty(Icon);
}
