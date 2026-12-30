using System.Text.Json.Serialization;

namespace FufuLauncher.Models.GameServer;

public sealed class SophonPatchDownloadInfo
{
	[JsonPropertyName("encryption")]
	public uint Encryption { get; set; }

	[JsonPropertyName("password")]
	public string? Password { get; set; }

	[JsonPropertyName("compression")]
	public uint Compression { get; set; }

	[JsonPropertyName("url_prefix")]
	public string UrlPrefix { get; set; } = string.Empty;

	[JsonPropertyName("url_suffix")]
	public string? UrlSuffix { get; set; }
}
