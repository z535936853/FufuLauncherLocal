using System.Text.Json.Serialization;

namespace FufuLauncher.Models.CycleChallenge.Dto;

public sealed class RoleCombatEnemyDto
{
	[JsonPropertyName("name")]
	public string? Name { get; set; }

	[JsonPropertyName("icon")]
	[JsonConverter(typeof(FlexibleStringConverter))]
	public string? Icon { get; set; }

	[JsonPropertyName("level")]
	public int? Level { get; set; }
}
