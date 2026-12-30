using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models.CycleChallenge.Dto;

public sealed class RoleCombatResponseDto
{
	[JsonPropertyName("data")]
	public List<RoleCombatEntryDto>? Data { get; set; }

	[JsonPropertyName("is_unlock")]
	public bool? IsUnlock { get; set; }

	[JsonPropertyName("links")]
	public RoleCombatLinksDto? Links { get; set; }
}
