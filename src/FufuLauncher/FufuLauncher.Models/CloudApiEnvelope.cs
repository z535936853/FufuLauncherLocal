using System.Text.Json;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public sealed class CloudApiEnvelope
{
	[JsonPropertyName("ok")]
	public bool Ok { get; set; }

	[JsonPropertyName("code")]
	public string Code { get; set; } = string.Empty;

	[JsonPropertyName("message")]
	public string Message { get; set; } = string.Empty;

	[JsonPropertyName("data")]
	public JsonElement? Data { get; set; }

	[JsonPropertyName("details")]
	public JsonElement? Details { get; set; }
}
