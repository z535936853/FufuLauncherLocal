using System.Text.Json.Serialization;

namespace FufuLauncher.Services;

public class DownloadTokenResponse
{
	[JsonPropertyName("dl_token")]
	public string DlToken { get; set; } = string.Empty;

	[JsonPropertyName("plugin_id")]
	public string PluginId { get; set; } = string.Empty;

	[JsonPropertyName("expires_in")]
	public int ExpiresIn { get; set; }
}
