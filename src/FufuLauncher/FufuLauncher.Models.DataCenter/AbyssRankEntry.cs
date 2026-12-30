using System.Text.Json.Serialization;

namespace FufuLauncher.Models.DataCenter;

public sealed class AbyssRankEntry
{
	[JsonPropertyName("name")]
	public string? Name { get; set; }

	[JsonPropertyName("star")]
	public int? Star { get; set; }

	[JsonPropertyName("avatar")]
	public string? Avatar { get; set; }

	[JsonPropertyName("use")]
	public double? UseCount { get; set; }

	[JsonPropertyName("own")]
	public double? OwnCount { get; set; }

	[JsonPropertyName("use_rate")]
	public double? UseRate { get; set; }

	[JsonPropertyName("own_rate")]
	public double? OwnRate { get; set; }

	[JsonPropertyName("collection")]
	public double? AvgConstellation { get; set; }

	[JsonPropertyName("time")]
	public double? ClearTime { get; set; }

	[JsonPropertyName("rank_class")]
	public string? RankClass { get; set; }

	[JsonPropertyName("use_rate_old")]
	public double? UseRateOld { get; set; }

	[JsonPropertyName("use_rate_change")]
	public double? UseRateChange { get; set; }
}
