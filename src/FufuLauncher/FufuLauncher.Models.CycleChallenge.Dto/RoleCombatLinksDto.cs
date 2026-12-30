using System.Text.Json.Serialization;

namespace FufuLauncher.Models.CycleChallenge.Dto;

public sealed class RoleCombatLinksDto
{
	[JsonPropertyName("lineup_link")]
	public string? LineupLink { get; set; }

	[JsonPropertyName("lineup_link_pc")]
	public string? LineupLinkPc { get; set; }

	[JsonPropertyName("strategy_link")]
	public string? StrategyLink { get; set; }

	[JsonPropertyName("lineup_publish_link")]
	public string? LineupPublishLink { get; set; }

	[JsonPropertyName("lineup_publish_link_pc")]
	public string? LineupPublishLinkPc { get; set; }
}
