using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public sealed class CloudRemainingQuotaSnapshot
{
	[JsonPropertyName("ops")]
	public long Ops { get; set; }

	[JsonPropertyName("uploads")]
	public long Uploads { get; set; }

	[JsonPropertyName("deletes")]
	public long Deletes { get; set; }
}
