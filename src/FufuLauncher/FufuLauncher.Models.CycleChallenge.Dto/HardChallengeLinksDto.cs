using System.Text.Json.Serialization;

namespace FufuLauncher.Models.CycleChallenge.Dto;

public sealed class HardChallengeLinksDto
{
	[JsonPropertyName("lineup_link")]
	public string? LineupLink { get; set; }

	[JsonPropertyName("play_link")]
	public string? PlayLink { get; set; }
}
