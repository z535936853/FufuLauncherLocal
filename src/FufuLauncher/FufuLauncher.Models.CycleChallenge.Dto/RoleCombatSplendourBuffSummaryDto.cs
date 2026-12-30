using System.Text.Json.Serialization;

namespace FufuLauncher.Models.CycleChallenge.Dto;

public sealed class RoleCombatSplendourBuffSummaryDto
{
	[JsonPropertyName("total_level")]
	public int? TotalLevel { get; set; }

	[JsonPropertyName("desc")]
	public string? Description { get; set; }
}
