namespace FufuLauncher.ViewModels;

public class IncomeSourceViewModel
{
	public string Action { get; set; } = "";

	public int Num { get; set; }

	public int Percent { get; set; }

	public string FormattedPercent => $"{Percent}%";

	public string Color { get; set; } = "#000000";
}
