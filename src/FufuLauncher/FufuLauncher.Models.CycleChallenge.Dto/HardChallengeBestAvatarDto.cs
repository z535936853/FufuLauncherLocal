using System.Text.Json.Serialization;

namespace FufuLauncher.Models.CycleChallenge.Dto;

public sealed class HardChallengeBestAvatarDto
{
	[JsonPropertyName("avatar_id")]
	public int? AvatarId { get; set; }

	[JsonPropertyName("side_icon")]
	[JsonConverter(typeof(FlexibleStringConverter))]
	public string? SideIcon { get; set; }

	[JsonPropertyName("dps")]
	[JsonConverter(typeof(FlexibleStringConverter))]
	public string? Dps { get; set; }

	[JsonPropertyName("type")]
	public int? Type { get; set; }
}
