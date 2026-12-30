using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models.DataCenter;

public sealed class ArtifactUsageEntry
{
	[JsonPropertyName("name")]
	public string? Name { get; set; }

	[JsonPropertyName("avatars")]
	public List<string>? Avatars { get; set; }

	[JsonPropertyName("rate")]
	public double? Rate { get; set; }
}
