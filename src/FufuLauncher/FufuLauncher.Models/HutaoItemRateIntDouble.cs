using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public sealed class HutaoItemRateIntDouble
{
	[JsonPropertyName("Item")]
	public int Item { get; set; }

	[JsonPropertyName("Rate")]
	public double Rate { get; set; }
}
