using System.Text.Json.Serialization;

namespace FufuLauncher.Models.CycleChallenge.Dto;

public sealed class RoleCombatAvatarStatisticsDto
{
	[JsonPropertyName("avatar_id")]
	public int? AvatarId { get; set; }

	[JsonPropertyName("avatar_icon")]
	[JsonConverter(typeof(FlexibleStringConverter))]
	public string? AvatarIcon { get; set; }

	[JsonPropertyName("value")]
	[JsonConverter(typeof(FlexibleStringConverter))]
	public string? Value { get; set; }

	[JsonPropertyName("rarity")]
	public int? Rarity { get; set; }
}
