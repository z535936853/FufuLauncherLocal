using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FufuLauncher.Services;

public class PluginStatsData
{
	[JsonPropertyName("id")]
	public string Id { get; set; } = string.Empty;

	[JsonPropertyName("name")]
	public string Name { get; set; } = string.Empty;

	[JsonPropertyName("total")]
	public long Total { get; set; }

	[JsonPropertyName("daily")]
	public List<DailyStat> Daily { get; set; } = new List<DailyStat>();

	[JsonPropertyName("monthly")]
	public List<MonthlyStat> Monthly { get; set; } = new List<MonthlyStat>();
}
