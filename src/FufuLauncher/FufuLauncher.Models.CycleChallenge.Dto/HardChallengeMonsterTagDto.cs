using System.Text.Json.Serialization;

namespace FufuLauncher.Models.CycleChallenge.Dto;

public sealed class HardChallengeMonsterTagDto
{
	[JsonPropertyName("type")]
	public int? Type { get; set; }

	[JsonPropertyName("desc")]
	public string? Description { get; set; }
}
