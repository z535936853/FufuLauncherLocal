using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models.CycleChallenge.Dto;

public sealed class HardChallengeChallengeDto
{
	[JsonPropertyName("name")]
	public string? Name { get; set; }

	[JsonPropertyName("second")]
	public int? Second { get; set; }

	[JsonPropertyName("teams")]
	public List<HardChallengeAvatarDto>? Teams { get; set; }

	[JsonPropertyName("best_avatar")]
	public List<HardChallengeBestAvatarDto>? BestAvatars { get; set; }

	[JsonPropertyName("monster")]
	public HardChallengeMonsterDto? Monster { get; set; }
}
