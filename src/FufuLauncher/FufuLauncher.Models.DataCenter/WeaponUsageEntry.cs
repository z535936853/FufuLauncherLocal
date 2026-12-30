using System.Text.Json.Serialization;

namespace FufuLauncher.Models.DataCenter;

public sealed class WeaponUsageEntry
{
	[JsonPropertyName("name")]
	public string? Name { get; set; }

	[JsonPropertyName("avatar")]
	public string? Avatar { get; set; }

	[JsonPropertyName("rate")]
	public double? Rate { get; set; }
}
