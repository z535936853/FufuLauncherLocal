using System.Text.Json.Serialization;

namespace FufuLauncher.Services;

public class MonthlyStat
{
	[JsonPropertyName("month")]
	public string Month { get; set; } = string.Empty;

	[JsonPropertyName("count")]
	public long Count { get; set; }
}
