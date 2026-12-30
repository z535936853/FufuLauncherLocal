using System.Text.Json.Serialization;

namespace FufuLauncher.Models.CycleChallenge.Dto;

public sealed class RoleCombatEntryDto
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

	[JsonPropertyName("difficulty_id")]
	public int? DifficultyId { get; set; }

	[JsonPropertyName("max_round_id")]
	public int? MaxRoundId { get; set; }

	[JsonPropertyName("heraldry")]
	public int? Heraldry { get; set; }

	[JsonPropertyName("medal_num")]
	public int? MedalNum { get; set; }

	[JsonPropertyName("detail")]
	public RoleCombatDetailDto? Detail { get; set; }

	[JsonPropertyName("stat")]
	public RoleCombatStatDto? Stat { get; set; }

	[JsonPropertyName("schedule")]
	public RoleCombatScheduleDto? Schedule { get; set; }

	[JsonPropertyName("has_data")]
	public bool? HasData { get; set; }

	[JsonPropertyName("has_detail_data")]
	public bool? HasDetailData { get; set; }
}
