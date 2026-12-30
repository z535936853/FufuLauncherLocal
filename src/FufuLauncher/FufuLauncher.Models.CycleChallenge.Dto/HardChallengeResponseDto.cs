using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models.CycleChallenge.Dto;

public sealed class HardChallengeResponseDto
{
	[JsonPropertyName("data")]
	public List<HardChallengeEntryDto>? Data { get; set; }

	[JsonPropertyName("is_unlock")]
	public bool? IsUnlock { get; set; }

	[JsonPropertyName("links")]
	public HardChallengeLinksDto? Links { get; set; }
}
