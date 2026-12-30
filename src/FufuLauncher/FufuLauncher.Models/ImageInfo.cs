using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public class ImageInfo
{
	[JsonPropertyName("url")]
	public string Url { get; set; }

	[JsonPropertyName("link")]
	public string Link { get; set; }

	[JsonPropertyName("login_state_in_link")]
	public bool LoginStateInLink { get; set; }

	[JsonPropertyName("md5")]
	public string Md5 { get; set; }

	[JsonPropertyName("size")]
	public long Size { get; set; }

	[JsonPropertyName("hover_url")]
	public string HoverUrl { get; set; }
}
