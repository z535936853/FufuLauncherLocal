using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public class HoyoverseBackgroundResponse
{
	[JsonPropertyName("retcode")]
	public int Retcode { get; set; }

	[JsonPropertyName("message")]
	public string Message { get; set; }

	[JsonPropertyName("data")]
	public BackgroundData Data { get; set; }
}
