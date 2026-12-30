using System.Text.Json.Serialization;

namespace FufuLauncher.Models.CycleChallenge.Dto;

public sealed class HardChallengeScheduleDto
{
	[JsonPropertyName("schedule_id")]
	[JsonConverter(typeof(FlexibleStringConverter))]
	public string? ScheduleId { get; set; }

	[JsonPropertyName("start_time")]
	[JsonConverter(typeof(FlexibleStringConverter))]
	public string? StartTime { get; set; }

	[JsonPropertyName("end_time")]
	[JsonConverter(typeof(FlexibleStringConverter))]
	public string? EndTime { get; set; }

	[JsonPropertyName("start_date_time")]
	public HardChallengeDateTimeDto? StartDateTime { get; set; }

	[JsonPropertyName("end_date_time")]
	public HardChallengeDateTimeDto? EndDateTime { get; set; }

	[JsonPropertyName("is_valid")]
	public bool? IsValid { get; set; }

	[JsonPropertyName("name")]
	public string? Name { get; set; }
}
