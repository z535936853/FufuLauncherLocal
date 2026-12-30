using System.Text.Json.Serialization;

namespace FufuLauncher.Services.AuthTicket;

public class MihoyoApiResponse<T>
{
	[JsonPropertyName("retcode")]
	public int RetCode { get; set; }

	[JsonPropertyName("message")]
	public string Message { get; set; } = string.Empty;

	[JsonPropertyName("data")]
	public T? Data { get; set; }
}
