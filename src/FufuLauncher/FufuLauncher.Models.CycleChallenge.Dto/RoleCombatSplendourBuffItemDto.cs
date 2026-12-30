using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models.CycleChallenge.Dto;

public sealed class RoleCombatSplendourBuffItemDto
{
	[JsonPropertyName("icon")]
	public string? Icon { get; set; }

	[JsonPropertyName("name")]
	public string? Name { get; set; }

	[JsonPropertyName("level")]
	public int? Level { get; set; }

	[JsonPropertyName("level_effect")]
	public List<RoleCombatBuffDto>? LevelEffects { get; set; }
}
