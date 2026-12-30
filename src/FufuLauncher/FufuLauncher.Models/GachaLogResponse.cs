using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public class GachaLogResponse
{
	[JsonPropertyName("retcode")]
	public int Retcode { get; set; }

	[JsonPropertyName("message")]
	public string Message { get; set; }

	[JsonPropertyName("data")]
	public GachaLogData Data { get; set; }
}
