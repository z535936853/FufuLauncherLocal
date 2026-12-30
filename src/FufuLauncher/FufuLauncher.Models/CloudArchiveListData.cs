using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public sealed class CloudArchiveListData
{
	[JsonPropertyName("r2_bytes_used")]
	public long R2BytesUsed { get; set; }

	[JsonPropertyName("r2_bytes_limit")]
	public long R2BytesLimit { get; set; }

	[JsonPropertyName("file_count")]
	public int FileCount { get; set; }

	[JsonPropertyName("file_count_limit")]
	public int FileCountLimit { get; set; }

	[JsonPropertyName("archives")]
	public List<CloudArchiveItem> Archives { get; set; } = new List<CloudArchiveItem>();

	[JsonPropertyName("remaining_quota")]
	public CloudRemainingQuotaSnapshot? RemainingQuota { get; set; }
}
