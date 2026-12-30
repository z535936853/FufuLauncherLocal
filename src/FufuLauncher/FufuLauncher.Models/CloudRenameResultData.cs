using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public sealed class CloudRenameResultData
{
	[JsonPropertyName("type")]
	public string Type { get; set; } = string.Empty;

	[JsonPropertyName("old_slot")]
	public string OldSlot { get; set; } = string.Empty;

	[JsonPropertyName("new_slot")]
	public string NewSlot { get; set; } = string.Empty;

	[JsonPropertyName("overwritten")]
	public bool Overwritten { get; set; }
}
