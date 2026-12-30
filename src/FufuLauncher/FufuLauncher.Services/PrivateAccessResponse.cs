using System.Text.Json.Serialization;
using FufuLauncher.Models;

namespace FufuLauncher.Services;

public class PrivateAccessResponse
{
	[JsonPropertyName("archive_password")]
	public string? ArchivePassword { get; set; }

	[JsonPropertyName("plugin")]
	public PluginStoreItem? Plugin { get; set; }

	[JsonPropertyName("access_token")]
	public string AccessToken { get; set; } = string.Empty;

	[JsonPropertyName("expires_in")]
	public int ExpiresIn { get; set; }
}
