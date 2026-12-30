using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public sealed class HutaoGachaItem
{
	[JsonPropertyName("GachaType")]
	public int GachaType { get; set; }

	[JsonPropertyName("QueryType")]
	public int QueryType { get; set; }

	[JsonPropertyName("ItemId")]
	public int ItemId { get; set; }

	[JsonPropertyName("Time")]
	public string Time { get; set; } = string.Empty;

	[JsonPropertyName("Id")]
	public long Id { get; set; }
}
