using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public class GachaPoolMetadata
{
	[JsonPropertyName("version")]
	public string Version { get; set; }

	[JsonPropertyName("poolName")]
	public string PoolName { get; set; } = string.Empty;

	[JsonPropertyName("bannerImageUrl")]
	public string BannerImageUrl { get; set; } = string.Empty;

	[JsonPropertyName("start")]
	public string Start { get; set; }

	[JsonPropertyName("end")]
	public string End { get; set; }

	[JsonPropertyName("items")]
	public List<GachaPoolItem> Items { get; set; } = new List<GachaPoolItem>();
}
