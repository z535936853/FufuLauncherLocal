using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public sealed class CloudQuotaLimits
{
	[JsonPropertyName("user_daily_max_ops")]
	public long UserDailyMaxOps { get; set; }

	[JsonPropertyName("user_daily_max_uploads")]
	public long UserDailyMaxUploads { get; set; }

	[JsonPropertyName("user_daily_max_deletes")]
	public long UserDailyMaxDeletes { get; set; }

	[JsonPropertyName("max_user_r2_bytes")]
	public long MaxUserR2Bytes { get; set; }

	[JsonPropertyName("max_user_files")]
	public long MaxUserFiles { get; set; }
}
