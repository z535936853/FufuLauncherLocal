using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models.CycleChallenge.Dto;

public sealed class RoleCombatRoundDto
{
	[JsonPropertyName("avatars")]
	public List<RoleCombatAvatarDto>? Avatars { get; set; }

	[JsonPropertyName("choice_cards")]
	public List<RoleCombatBuffDto>? ChoiceCards { get; set; }

	[JsonPropertyName("buffs")]
	public List<RoleCombatBuffDto>? Buffs { get; set; }

	[JsonPropertyName("is_get_medal")]
	public bool? IsGetMedal { get; set; }

	[JsonPropertyName("round_id")]
	public int? RoundId { get; set; }

	[JsonPropertyName("finish_time")]
	[JsonConverter(typeof(FlexibleStringConverter))]
	public string? FinishTime { get; set; }

	[JsonPropertyName("finish_date_time")]
	public RoleCombatDateTimeDto? FinishDateTime { get; set; }

	[JsonPropertyName("enemies")]
	public List<RoleCombatEnemyDto>? Enemies { get; set; }

	[JsonPropertyName("splendour_buff")]
	public RoleCombatSplendourBuffDto? SplendourBuff { get; set; }

	[JsonPropertyName("is_tarot")]
	public bool? IsTarot { get; set; }

	[JsonPropertyName("tarot_serial_no")]
	public int? TarotSerialNumber { get; set; }
}
