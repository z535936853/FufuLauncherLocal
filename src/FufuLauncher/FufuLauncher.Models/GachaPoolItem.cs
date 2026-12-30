using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public class GachaPoolItem
{
	[JsonPropertyName("itemId")]
	public int ItemId { get; set; }

	[JsonPropertyName("imageUrl")]
	public string ImageUrl { get; set; }

	[JsonPropertyName("itemType")]
	public string ItemType { get; set; }

	[JsonPropertyName("name")]
	public string Name { get; set; }

	[JsonPropertyName("rankType")]
	public int RankType { get; set; }
}
