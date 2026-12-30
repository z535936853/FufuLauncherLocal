using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public sealed class CloudLoginSessionData
{
	[JsonPropertyName("stoken")]
	public string Stoken { get; set; } = string.Empty;

	[JsonPropertyName("stoken_expires_in")]
	public long StokenExpiresIn { get; set; }

	[JsonPropertyName("ltoken")]
	public string Ltoken { get; set; } = string.Empty;

	[JsonPropertyName("ltoken_expires_in")]
	public long LtokenExpiresIn { get; set; }

	[JsonPropertyName("account_status")]
	public string AccountStatus { get; set; } = "active";

	[JsonPropertyName("locked")]
	public bool Locked { get; set; }

	[JsonPropertyName("locked_at")]
	[JsonConverter(typeof(FlexibleTimestampConverter))]
	public string? LockedAt { get; set; }
}
