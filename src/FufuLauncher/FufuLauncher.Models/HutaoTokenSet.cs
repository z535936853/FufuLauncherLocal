using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public sealed class HutaoTokenSet
{
	[JsonPropertyName("AccessToken")]
	public string AccessToken { get; set; } = string.Empty;

	[JsonPropertyName("ExpiresIn")]
	public int ExpiresIn { get; set; }

	[JsonPropertyName("RefreshToken")]
	public string RefreshToken { get; set; } = string.Empty;
}
