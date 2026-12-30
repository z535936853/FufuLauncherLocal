using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models.CycleChallenge.Dto;

public sealed class HardChallengeModeDto
{
	[JsonPropertyName("best")]
	public HardChallengeBestDto? Best { get; set; }

	[JsonPropertyName("challenge")]
	public List<HardChallengeChallengeDto>? Challenges { get; set; }

	[JsonPropertyName("has_data")]
	public bool? HasData { get; set; }
}
