using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public sealed class CloudQuotaData
{
	[JsonPropertyName("utc_date")]
	public string UtcDate { get; set; } = string.Empty;

	[JsonPropertyName("resets_at")]
	public long ResetsAt { get; set; }

	[JsonPropertyName("daily")]
	public CloudQuotaDaily Daily { get; set; } = new CloudQuotaDaily();

	[JsonPropertyName("storage")]
	public CloudQuotaStorage Storage { get; set; } = new CloudQuotaStorage();

	[JsonPropertyName("base_limits")]
	public CloudQuotaLimits BaseLimits { get; set; } = new CloudQuotaLimits();

	[JsonPropertyName("effective_limits")]
	public CloudQuotaLimits EffectiveLimits { get; set; } = new CloudQuotaLimits();

	[JsonPropertyName("upgrade")]
	public CloudQuotaUpgradeInfo Upgrade { get; set; } = new CloudQuotaUpgradeInfo();
}
