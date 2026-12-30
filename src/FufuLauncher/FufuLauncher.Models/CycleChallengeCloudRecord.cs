using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public sealed class CycleChallengeCloudRecord
{
	[JsonPropertyName("uid")]
	public string Uid { get; set; } = string.Empty;

	[JsonPropertyName("mode")]
	public int Mode { get; set; }

	[JsonPropertyName("schedule_id")]
	public string ScheduleId { get; set; } = string.Empty;

	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	[JsonPropertyName("account_id")]
	public string? AccountId { get; set; }

	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	[JsonPropertyName("start_utc")]
	public string? StartUtc { get; set; }

	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	[JsonPropertyName("end_utc")]
	public string? EndUtc { get; set; }

	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	[JsonPropertyName("summary")]
	public string? Summary { get; set; }

	[JsonPropertyName("payload")]
	public string Payload { get; set; } = string.Empty;

	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	[JsonPropertyName("fetched_at")]
	public string? FetchedAt { get; set; }

	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	[JsonPropertyName("api_version")]
	public string? ApiVersion { get; set; }
}
