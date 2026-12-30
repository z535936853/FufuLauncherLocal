using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models.CycleChallenge.Dto;

public sealed class HardChallengeMonsterDto
{
	[JsonPropertyName("name")]
	public string? Name { get; set; }

	[JsonPropertyName("level")]
	public int? Level { get; set; }

	[JsonPropertyName("icon")]
	[JsonConverter(typeof(FlexibleStringConverter))]
	public string? Icon { get; set; }

	[JsonPropertyName("desc")]
	public List<string>? Descriptions { get; set; }

	[JsonPropertyName("tags")]
	public List<HardChallengeMonsterTagDto>? Tags { get; set; }

	[JsonPropertyName("monster_id")]
	public int? MonsterId { get; set; }
}
