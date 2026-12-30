using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public class ContentInfo
{
	[JsonPropertyName("game")]
	public GameInfo Game { get; set; }

	[JsonPropertyName("language")]
	public string Language { get; set; }

	[JsonPropertyName("banners")]
	public BannerItem[] Banners { get; set; }

	[JsonPropertyName("posts")]
	public PostItem[] Posts { get; set; }

	[JsonPropertyName("social_media_list")]
	public SocialMediaItem[] SocialMediaList { get; set; }
}
