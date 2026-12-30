using System.Text.Json.Serialization;

namespace FufuLauncher.Models.DataCenter;

public sealed class AbyssRestartEntry
{
	[JsonPropertyName("intro")]
	public string? Intro { get; set; }

	[JsonPropertyName("rate")]
	public double? Rate { get; set; }

	[JsonPropertyName("width")]
	public double? Width { get; set; }
}
