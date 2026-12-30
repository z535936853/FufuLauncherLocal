using System.Text.Json.Serialization;

namespace FufuLauncher.Models.CycleChallenge.Dto;

public sealed class RoleCombatScheduleDto
{
	[JsonPropertyName("start_time")]
	[JsonConverter(typeof(FlexibleStringConverter))]
	public string? StartTime { get; set; }

	[JsonPropertyName("end_time")]
	[JsonConverter(typeof(FlexibleStringConverter))]
	public string? EndTime { get; set; }

	[JsonPropertyName("schedule_type")]
	public int? ScheduleType { get; set; }

	[JsonPropertyName("schedule_id")]
	[JsonConverter(typeof(FlexibleStringConverter))]
	public string? ScheduleId { get; set; }

	[JsonPropertyName("start_date_time")]
	public RoleCombatDateTimeDto? StartDateTime { get; set; }

	[JsonPropertyName("end_date_time")]
	public RoleCombatDateTimeDto? EndDateTime { get; set; }
}
