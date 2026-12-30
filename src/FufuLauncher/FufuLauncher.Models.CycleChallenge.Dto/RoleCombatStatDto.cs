using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models.CycleChallenge.Dto;

public sealed class RoleCombatStatDto
{
	[JsonPropertyName("difficulty_id")]
	public int? DifficultyId { get; set; }

	[JsonPropertyName("max_round_id")]
	public int? MaxRoundId { get; set; }

	[JsonPropertyName("heraldry")]
	public int? Heraldry { get; set; }

	[JsonPropertyName("get_medal_round_list")]
	public List<int>? GetMedalRoundList { get; set; }

	[JsonPropertyName("medal_num")]
	public int? MedalNum { get; set; }

	[JsonPropertyName("coin_num")]
	public int? CoinNum { get; set; }

	[JsonPropertyName("avatar_bonus_num")]
	public int? AvatarBonusNum { get; set; }

	[JsonPropertyName("rent_cnt")]
	public int? RentCount { get; set; }

	[JsonPropertyName("tarot_finished_cnt")]
	public int? TarotFinishedCount { get; set; }
}
