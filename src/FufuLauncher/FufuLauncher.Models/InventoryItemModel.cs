using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public class InventoryItemModel
{
	public int Id { get; set; }

	public string Name { get; set; } = string.Empty;

	public string Category { get; set; } = string.Empty;

	public int OwnedCount { get; set; }

	public string? IconUrl { get; set; } = string.Empty;

	public int TargetCount { get; set; }

	[JsonIgnore]
	public string DisplayCount
	{
		get
		{
			if (OwnedCount < 10000)
			{
				return OwnedCount.ToString("N0");
			}
			return $"{(double)OwnedCount / 10000.0:F1}w";
		}
	}

	[JsonIgnore]
	public string ProgressText
	{
		get
		{
			if (TargetCount <= 0)
			{
				return OwnedCount.ToString();
			}
			return $"{OwnedCount} / {TargetCount}";
		}
	}

	[JsonIgnore]
	public bool IsTargetMet
	{
		get
		{
			if (TargetCount > 0)
			{
				return OwnedCount >= TargetCount;
			}
			return false;
		}
	}
}
