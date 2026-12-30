using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public sealed class CloudActivationResultData
{
	[JsonPropertyName("effective_limits")]
	public CloudQuotaLimits? EffectiveLimits { get; set; }

	[JsonPropertyName("upgrade")]
	public CloudQuotaUpgradeInfo? Upgrade { get; set; }
}
