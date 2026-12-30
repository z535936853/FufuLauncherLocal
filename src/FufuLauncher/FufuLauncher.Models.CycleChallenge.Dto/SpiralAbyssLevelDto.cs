using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models.CycleChallenge.Dto;

public sealed class SpiralAbyssLevelDto
{
	[JsonPropertyName("index")]
	public int Index { get; set; }

	[JsonPropertyName("star")]
	public int Star { get; set; }

	[JsonPropertyName("max_star")]
	public int MaxStar { get; set; }

	[JsonPropertyName("battles")]
	public List<SpiralAbyssBattleDto>? Battles { get; set; }

	[JsonPropertyName("top_half_floor_monster")]
	public JsonElement? TopHalfFloorMonster { get; set; }

	[JsonPropertyName("bottom_half_floor_monster")]
	public JsonElement? BottomHalfFloorMonster { get; set; }
}
