using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public class WishBannerItem
{
	[JsonPropertyName("avatar")]
	public string Avatar { get; set; }

	[JsonPropertyName("version")]
	public string Version { get; set; }

	[JsonPropertyName("star5_role")]
	public List<string> Star5Role { get; set; }

	[JsonPropertyName("star4_role")]
	public List<string> Star4Role { get; set; }

	[JsonPropertyName("time")]
	public string Time { get; set; }
}
