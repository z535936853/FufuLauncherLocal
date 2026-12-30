namespace FufuLauncher.Models;

public sealed class GachaHistoryItemDisplayItem
{
	public string Name { get; init; } = string.Empty;

	public string ImageUrl { get; init; } = "ms-appx:///Assets/StoreLogo.png";

	public int Rank { get; init; }

	public int PullCount { get; init; }

	public string CountText => PullCount.ToString();
}
