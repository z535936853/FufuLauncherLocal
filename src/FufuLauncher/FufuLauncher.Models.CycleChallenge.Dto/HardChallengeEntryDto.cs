using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models.CycleChallenge.Dto;

public sealed class HardChallengeEntryDto
{
	[JsonPropertyName("schedule")]
	public HardChallengeScheduleDto? Schedule { get; set; }

	[JsonPropertyName("single")]
	public HardChallengeModeDto? Single { get; set; }

	[JsonPropertyName("mp")]
	public HardChallengeModeDto? MultiPlayer { get; set; }

	[JsonPropertyName("blings")]
	public List<HardChallengeBlingAvatarDto>? Blings { get; set; }
}
