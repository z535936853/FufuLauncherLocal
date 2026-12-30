using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public class WishHistoryResponse
{
	[JsonPropertyName("code")]
	public int Code { get; set; }

	[JsonPropertyName("result")]
	public List<WishBannerItem> Result { get; set; }

	[JsonPropertyName("weapon")]
	public List<WishBannerItem> Weapon { get; set; }

	[JsonPropertyName("avatar_list")]
	public Dictionary<string, string> AvatarList { get; set; }
}
