namespace FufuLauncher.ViewModels;

public sealed class DcRateRow
{
	public string Name { get; init; } = string.Empty;

	public string? Icon { get; init; }

	public double Rate { get; init; }

	public string RateText { get; init; } = string.Empty;

	public string ColorTag { get; init; } = "accent";

	public bool HasIcon => !string.IsNullOrEmpty(Icon);
}
