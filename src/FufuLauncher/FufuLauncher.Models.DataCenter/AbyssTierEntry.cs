using System.Text.Json.Serialization;

namespace FufuLauncher.Models.DataCenter;

public sealed class AbyssTierEntry
{
	[JsonPropertyName("name")]
	public string? Name { get; set; }

	[JsonPropertyName("ename")]
	public string? Ename { get; set; }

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

	[JsonPropertyName("c0_rate")]
	public double? C0Rate { get; set; }

	[JsonPropertyName("c1_rate")]
	public double? C1Rate { get; set; }

	[JsonPropertyName("c2_rate")]
	public double? C2Rate { get; set; }

	[JsonPropertyName("c3_rate")]
	public double? C3Rate { get; set; }

	[JsonPropertyName("c4_rate")]
	public double? C4Rate { get; set; }

	[JsonPropertyName("c5_rate")]
	public double? C5Rate { get; set; }

	[JsonPropertyName("c6_rate")]
	public double? C6Rate { get; set; }
}
