using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public class VideoInfo
{
	[JsonPropertyName("url")]
	public string Url { get; set; }

	[JsonPropertyName("size")]
	public long Size { get; set; }
}
