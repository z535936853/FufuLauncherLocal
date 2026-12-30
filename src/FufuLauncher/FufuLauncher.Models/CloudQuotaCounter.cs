using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public sealed class CloudQuotaCounter
{
	[JsonPropertyName("used")]
	public long Used { get; set; }

	[JsonPropertyName("limit")]
	public long Limit { get; set; }

	[JsonPropertyName("remaining")]
	public long Remaining { get; set; }
}
