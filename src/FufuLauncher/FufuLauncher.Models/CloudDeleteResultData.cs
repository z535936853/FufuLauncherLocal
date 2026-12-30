using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public sealed class CloudDeleteResultData
{
	[JsonPropertyName("type")]
	public string Type { get; set; } = string.Empty;

	[JsonPropertyName("slot")]
	public string Slot { get; set; } = string.Empty;

	[JsonPropertyName("freed_bytes")]
	public long FreedBytes { get; set; }
}
