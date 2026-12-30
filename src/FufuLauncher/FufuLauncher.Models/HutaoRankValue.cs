using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public sealed class HutaoRankValue
{
	[JsonPropertyName("Item")]
	public int Item { get; set; }

	[JsonPropertyName("Value")]
	public int Value { get; set; }

	[JsonPropertyName("Rate")]
	public double Rate { get; set; }

	[JsonPropertyName("RateOnAvatar")]
	public double RateOnAvatar { get; set; }
}
