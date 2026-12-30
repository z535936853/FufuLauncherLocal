using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public sealed class CloudOtpSentData
{
	[JsonPropertyName("expires_in")]
	public int ExpiresIn { get; set; }
}
