using System.Text.Json.Serialization;

namespace FufuLauncher.Models.CycleChallenge.Dto;

public sealed class SpiralAbyssRankDto
{
	[JsonPropertyName("avatar_id")]
	public int AvatarId { get; set; }

	[JsonPropertyName("avatar_icon")]
	public string? AvatarIcon { get; set; }

	[JsonPropertyName("value")]
	public long Value { get; set; }

	[JsonPropertyName("rarity")]
	public int Rarity { get; set; }
}
