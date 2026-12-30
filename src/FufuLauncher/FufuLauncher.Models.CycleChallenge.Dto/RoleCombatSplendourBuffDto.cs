using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models.CycleChallenge.Dto;

public sealed class RoleCombatSplendourBuffDto
{
	[JsonPropertyName("summary")]
	public RoleCombatSplendourBuffSummaryDto? Summary { get; set; }

	[JsonPropertyName("buffs")]
	public List<RoleCombatSplendourBuffItemDto>? Buffs { get; set; }
}
