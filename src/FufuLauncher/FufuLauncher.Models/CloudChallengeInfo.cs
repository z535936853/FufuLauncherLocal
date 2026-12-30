using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public sealed class CloudChallengeInfo
{
	[JsonPropertyName("challenge_id")]
	public string ChallengeId { get; set; } = string.Empty;

	[JsonPropertyName("challenge_secret")]
	public string ChallengeSecret { get; set; } = string.Empty;

	[JsonPropertyName("captcha_url")]
	public string CaptchaUrl { get; set; } = string.Empty;

	[JsonPropertyName("poll_url")]
	public string PollUrl { get; set; } = string.Empty;

	[JsonPropertyName("expires_in")]
	public int ExpiresIn { get; set; }
}
