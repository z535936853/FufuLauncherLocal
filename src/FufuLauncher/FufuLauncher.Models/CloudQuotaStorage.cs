using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public sealed class CloudQuotaStorage
{
	[JsonPropertyName("r2_bytes")]
	public CloudQuotaCounter R2Bytes { get; set; } = new CloudQuotaCounter();

	[JsonPropertyName("files")]
	public CloudQuotaCounter Files { get; set; } = new CloudQuotaCounter();
}
