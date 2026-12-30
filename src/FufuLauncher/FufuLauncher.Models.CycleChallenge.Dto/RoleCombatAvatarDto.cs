using System.Text.Json.Serialization;

namespace FufuLauncher.Models.CycleChallenge.Dto;

public sealed class RoleCombatAvatarDto
{
	[JsonPropertyName("avatar_id")]
	public int? AvatarId { get; set; }

	[JsonPropertyName("avatar_type")]
	public int? AvatarType { get; set; }

	[JsonPropertyName("name")]
	public string? Name { get; set; }

	[JsonPropertyName("element")]
	public string? Element { get; set; }

	[JsonPropertyName("image")]
	[JsonConverter(typeof(FlexibleStringConverter))]
	public string? Image { get; set; }

	[JsonPropertyName("level")]
	public int? Level { get; set; }

	[JsonPropertyName("rarity")]
	public int? Rarity { get; set; }
}
