using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public class SocialMediaItem
{
	[JsonPropertyName("id")]
	public string Id { get; set; }

	[JsonPropertyName("icon")]
	public ImageInfo Icon { get; set; }

	[JsonPropertyName("qr_image")]
	public ImageInfo QrImage { get; set; }

	[JsonPropertyName("qr_desc")]
	public string QrDesc { get; set; }

	[JsonPropertyName("links")]
	public SocialLink[] Links { get; set; }

	[JsonPropertyName("enable_red_dot")]
	public bool EnableRedDot { get; set; }

	[JsonPropertyName("red_dot_content")]
	public string RedDotContent { get; set; }
}
