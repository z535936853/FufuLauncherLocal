using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models.CycleChallenge.Dto;

public sealed class SpiralAbyssFloorDto
{
	[JsonPropertyName("index")]
	public int Index { get; set; }

	[JsonPropertyName("icon")]
	public string? Icon { get; set; }

	[JsonPropertyName("is_unlock")]
	public bool IsUnlock { get; set; }

	[JsonPropertyName("settle_time")]
	[JsonConverter(typeof(FlexibleStringConverter))]
	public string? SettleTime { get; set; }

	[JsonPropertyName("star")]
	public int Star { get; set; }

	[JsonPropertyName("max_star")]
	public int MaxStar { get; set; }

	[JsonPropertyName("ley_line_disorder")]
	public List<string>? LeyLineDisorder { get; set; }

	[JsonPropertyName("ley_line_disorder_upper")]
	public List<string>? LeyLineDisorderUpper { get; set; }

	[JsonPropertyName("ley_line_disorder_lower")]
	public List<string>? LeyLineDisorderLower { get; set; }

	[JsonPropertyName("settle_date_time")]
	public JsonElement? SettleDateTime { get; set; }

	[JsonPropertyName("levels")]
	public List<SpiralAbyssLevelDto>? Levels { get; set; }
}
