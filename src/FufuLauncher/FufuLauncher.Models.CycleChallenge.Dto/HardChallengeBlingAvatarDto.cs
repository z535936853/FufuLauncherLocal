using System.Text.Json.Serialization;

namespace FufuLauncher.Models.CycleChallenge.Dto;

public sealed class HardChallengeBlingAvatarDto
{
	[JsonPropertyName("avatar_id")]
	public int? AvatarId { get; set; }

	[JsonPropertyName("name")]
	public string? Name { get; set; }

	[JsonPropertyName("element")]
	public string? Element { get; set; }

	[JsonPropertyName("image")]
	[JsonConverter(typeof(FlexibleStringConverter))]
	public string? Image { get; set; }

	[JsonPropertyName("rarity")]
	public int? Rarity { get; set; }

	[JsonPropertyName("is_plus")]
	public bool? IsPlus { get; set; }
}
