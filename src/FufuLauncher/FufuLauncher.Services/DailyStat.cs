using System.Text.Json.Serialization;

namespace FufuLauncher.Services;

public class DailyStat
{
	[JsonPropertyName("date")]
	public string Date { get; set; } = string.Empty;

	[JsonPropertyName("count")]
	public long Count { get; set; }
}
