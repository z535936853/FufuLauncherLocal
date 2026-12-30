using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public sealed class CloudAccountStatusData
{
	[JsonPropertyName("account_status")]
	public string AccountStatus { get; set; } = "active";

	[JsonPropertyName("locked")]
	public bool Locked { get; set; }

	[JsonPropertyName("locked_at")]
	[JsonConverter(typeof(FlexibleTimestampConverter))]
	public string? LockedAt { get; set; }
}
