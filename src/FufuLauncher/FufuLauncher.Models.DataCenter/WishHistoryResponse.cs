using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models.DataCenter;

public sealed class WishHistoryResponse
{
	[JsonPropertyName("code")]
	public int? Code { get; set; }

	[JsonPropertyName("result")]
	public List<WishBannerEntry>? Characters { get; set; }

	[JsonPropertyName("weapon")]
	public List<WishBannerEntry>? Weapons { get; set; }

	[JsonPropertyName("avatar_list")]
	public Dictionary<string, string>? AvatarList { get; set; }
}
