using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models.CycleChallenge.Dto;

public sealed class SpiralAbyssDto
{
	[JsonPropertyName("uid")]
	[JsonConverter(typeof(FlexibleStringConverter))]
	public string? Uid { get; set; }

	[JsonPropertyName("schedule_id")]
	[JsonConverter(typeof(FlexibleStringConverter))]
	public string? ScheduleId { get; set; }

	[JsonPropertyName("start_time")]
	[JsonConverter(typeof(FlexibleStringConverter))]
	public string? StartTime { get; set; }

	[JsonPropertyName("end_time")]
	[JsonConverter(typeof(FlexibleStringConverter))]
	public string? EndTime { get; set; }

	[JsonPropertyName("total_battle_times")]
	public int TotalBattleTimes { get; set; }

	[JsonPropertyName("total_win_times")]
	public int TotalWinTimes { get; set; }

	[JsonPropertyName("max_floor")]
	[JsonConverter(typeof(FlexibleStringConverter))]
	public string? MaxFloor { get; set; }

	[JsonPropertyName("total_star")]
	public int TotalStar { get; set; }

	[JsonPropertyName("is_unlock")]
	public bool IsUnlock { get; set; }

	[JsonPropertyName("is_just_skipped_floor")]
	public bool IsJustSkippedFloor { get; set; }

	[JsonPropertyName("skipped_floor")]
	[JsonConverter(typeof(FlexibleStringConverter))]
	public string? SkippedFloor { get; set; }

	[JsonPropertyName("reveal_rank")]
	public List<SpiralAbyssRankDto>? RevealRank { get; set; }

	[JsonPropertyName("defeat_rank")]
	public List<SpiralAbyssRankDto>? DefeatRank { get; set; }

	[JsonPropertyName("damage_rank")]
	public List<SpiralAbyssRankDto>? DamageRank { get; set; }

	[JsonPropertyName("take_damage_rank")]
	public List<SpiralAbyssRankDto>? TakeDamageRank { get; set; }

	[JsonPropertyName("normal_skill_rank")]
	public List<SpiralAbyssRankDto>? NormalSkillRank { get; set; }

	[JsonPropertyName("energy_skill_rank")]
	public List<SpiralAbyssRankDto>? EnergySkillRank { get; set; }

	[JsonPropertyName("floors")]
	public List<SpiralAbyssFloorDto>? Floors { get; set; }
}
