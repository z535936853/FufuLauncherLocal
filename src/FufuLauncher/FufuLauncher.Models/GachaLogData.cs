using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public class GachaLogData
{
	[JsonPropertyName("region")]
	public string? Region { get; set; }

	[JsonPropertyName("list")]
	public List<GachaLogItem> List { get; set; } = new List<GachaLogItem>();
}
