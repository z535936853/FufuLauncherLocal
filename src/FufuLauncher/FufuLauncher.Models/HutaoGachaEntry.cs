using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public sealed class HutaoGachaEntry
{
	[JsonPropertyName("Uid")]
	public string Uid { get; set; } = string.Empty;

	[JsonPropertyName("ItemCount")]
	public int ItemCount { get; set; }

	[JsonPropertyName("Excluded")]
	public bool Excluded { get; set; }
}
