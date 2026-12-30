using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models.DataCenter;

public sealed class WishBannerEntry
{
	[JsonPropertyName("avatar")]
	public string? Avatar { get; set; }

	[JsonPropertyName("version")]
	public string? Version { get; set; }

	[JsonPropertyName("time")]
	public string? Time { get; set; }

	[JsonPropertyName("star5_role")]
	public List<string>? Star5 { get; set; }

	[JsonPropertyName("star4_role")]
	public List<string>? Star4 { get; set; }
}
