using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public sealed class CloudQuotaDaily
{
	[JsonPropertyName("ops")]
	public CloudQuotaCounter Ops { get; set; } = new CloudQuotaCounter();

	[JsonPropertyName("uploads")]
	public CloudQuotaCounter Uploads { get; set; } = new CloudQuotaCounter();

	[JsonPropertyName("deletes")]
	public CloudQuotaCounter Deletes { get; set; } = new CloudQuotaCounter();
}
