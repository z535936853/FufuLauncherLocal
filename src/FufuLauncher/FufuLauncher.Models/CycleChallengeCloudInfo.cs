using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public sealed class CycleChallengeCloudInfo
{
	[JsonPropertyName("export_app")]
	public string ExportApp { get; set; } = "FufuLauncher";

	[JsonPropertyName("export_app_version")]
	public string? ExportAppVersion { get; set; }

	[JsonPropertyName("challenge_version")]
	public string ChallengeVersion { get; set; } = "v1.0";

	[JsonPropertyName("export_timestamp")]
	public long ExportTimestamp { get; set; }
}
