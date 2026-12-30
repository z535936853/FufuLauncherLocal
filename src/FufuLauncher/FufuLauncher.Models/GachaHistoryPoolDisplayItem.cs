using System;
using System.Collections.Generic;

namespace FufuLauncher.Models;

public sealed class GachaHistoryPoolDisplayItem
{
	public string Key { get; init; } = string.Empty;

	public string Version { get; init; } = string.Empty;

	public string Name { get; init; } = string.Empty;

	public string Period { get; init; } = string.Empty;

	public string TotalPulls { get; init; } = string.Empty;

	public string BannerImageUrl { get; init; } = "ms-appx:///Assets/StoreLogo.png";

	public IReadOnlyList<GachaHistoryItemDisplayItem> FeaturedItems { get; init; } = Array.Empty<GachaHistoryItemDisplayItem>();

	public IReadOnlyList<GachaHistoryItemDisplayItem> FiveStarItems { get; init; } = Array.Empty<GachaHistoryItemDisplayItem>();

	public IReadOnlyList<GachaHistoryItemDisplayItem> FourStarItems { get; init; } = Array.Empty<GachaHistoryItemDisplayItem>();

	public IReadOnlyList<GachaHistoryItemDisplayItem> ThreeStarItems { get; init; } = Array.Empty<GachaHistoryItemDisplayItem>();

	public bool HasFiveStarItems => FiveStarItems.Count > 0;

	public bool HasFourStarItems => FourStarItems.Count > 0;

	public bool HasThreeStarItems => ThreeStarItems.Count > 0;

	public bool HasObtainedItems
	{
		get
		{
			if (!HasFiveStarItems && !HasFourStarItems)
			{
				return HasThreeStarItems;
			}
			return true;
		}
	}
}
