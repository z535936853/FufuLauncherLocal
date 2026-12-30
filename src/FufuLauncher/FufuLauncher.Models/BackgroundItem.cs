using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public class BackgroundItem
{
	[JsonPropertyName("background")]
	public BackgroundInfo Background { get; set; }

	[JsonPropertyName("video")]
	public VideoInfo Video { get; set; }

	[JsonPropertyName("type")]
	public string Type { get; set; }
}
