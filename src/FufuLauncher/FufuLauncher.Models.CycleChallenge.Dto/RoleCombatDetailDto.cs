using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models.CycleChallenge.Dto;

public sealed class RoleCombatDetailDto
{
	[JsonPropertyName("rounds_data")]
	public List<RoleCombatRoundDto>? RoundsData { get; set; }

	[JsonPropertyName("detail_stat")]
	public RoleCombatStatDto? DetailStat { get; set; }

	[JsonPropertyName("lineup_link")]
	[JsonConverter(typeof(FlexibleStringConverter))]
	public string? LineupLink { get; set; }

	[JsonPropertyName("backup_avatars")]
	public List<RoleCombatAvatarDto>? BackupAvatars { get; set; }

	[JsonPropertyName("fight_statisic")]
	public RoleCombatFightStatisticsDto? FightStatistics { get; set; }
}
