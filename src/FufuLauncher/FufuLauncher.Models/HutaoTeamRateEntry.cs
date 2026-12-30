using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public sealed class HutaoTeamRateEntry
{
	[JsonPropertyName("Item")]
	public string Item { get; set; } = string.Empty;

	[JsonPropertyName("Rate")]
	public int Rate { get; set; }
}
