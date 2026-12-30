using System.Text.Json.Serialization;

namespace FufuLauncher.Services;

public class LeaderboardEntry
{
	[JsonPropertyName("id")]
	public string Id { get; set; } = string.Empty;

	[JsonPropertyName("name")]
	public string Name { get; set; } = string.Empty;

	[JsonPropertyName("total")]
	public long Total { get; set; }
}
