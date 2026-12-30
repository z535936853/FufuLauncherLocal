using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models.DataCenter;

public sealed class AbyssTierGroup
{
	[JsonPropertyName("rank_name")]
	public string? RankName { get; set; }

	[JsonPropertyName("rank_class")]
	public string? RankClass { get; set; }

	[JsonPropertyName("list")]
	public List<AbyssTierEntry>? List { get; set; }
}
