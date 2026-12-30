using System.Text.Json.Serialization;

namespace FufuLauncher.Services;

public class GateErrorResponse
{
	[JsonPropertyName("retcode")]
	public int Retcode { get; set; }

	[JsonPropertyName("message")]
	public string Message { get; set; } = string.Empty;

	[JsonPropertyName("data")]
	public GateErrorData? Data { get; set; }
}
