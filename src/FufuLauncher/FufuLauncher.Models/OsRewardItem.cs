using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public class OsRewardItem
{
	[JsonPropertyName("icon")]
	public string Icon { get; set; }

	[JsonPropertyName("name")]
	public string Name { get; set; }

	[JsonPropertyName("cnt")]
	public int Count { get; set; }
}
