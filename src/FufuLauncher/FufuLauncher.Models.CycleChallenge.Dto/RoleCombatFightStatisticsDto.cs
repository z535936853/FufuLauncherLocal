using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models.CycleChallenge.Dto;

public sealed class RoleCombatFightStatisticsDto
{
	[JsonPropertyName("max_defeat_avatar")]
	public RoleCombatAvatarStatisticsDto? MaxDefeatAvatar { get; set; }

	[JsonPropertyName("max_damage_avatar")]
	public RoleCombatAvatarStatisticsDto? MaxDamageAvatar { get; set; }

	[JsonPropertyName("max_take_damage_avatar")]
	public RoleCombatAvatarStatisticsDto? MaxTakeDamageAvatar { get; set; }

	[JsonPropertyName("total_coin_consumed")]
	public RoleCombatAvatarStatisticsDto? TotalCoinConsumed { get; set; }

	[JsonPropertyName("shortest_avatar_list")]
	public List<RoleCombatAvatarStatisticsDto>? ShortestAvatarList { get; set; }

	[JsonPropertyName("total_use_time")]
	public int? TotalUseTime { get; set; }

	[JsonPropertyName("is_show_battle_stats")]
	public bool? IsShowBattleStats { get; set; }
}
