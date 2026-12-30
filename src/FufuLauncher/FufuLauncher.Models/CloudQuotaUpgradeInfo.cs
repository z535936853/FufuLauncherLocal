using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public sealed class CloudQuotaUpgradeInfo
{
	[JsonPropertyName("active")]
	public bool Active { get; set; }

	[JsonPropertyName("activated_at")]
	[JsonConverter(typeof(FlexibleTimestampConverter))]
	public string? ActivatedAt { get; set; }

	[JsonPropertyName("expires_at")]
	[JsonConverter(typeof(FlexibleTimestampConverter))]
	public string? ExpiresAt { get; set; }

	[JsonPropertyName("expires_in_seconds")]
	public long ExpiresInSeconds { get; set; }

	[JsonPropertyName("expanded_by")]
	public CloudQuotaLimits? ExpandedBy { get; set; }
}
