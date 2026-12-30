using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public class OsApiResponse<T>
{
	[JsonPropertyName("retcode")]
	public int RetCode { get; set; }

	[JsonPropertyName("message")]
	public string Message { get; set; }

	[JsonPropertyName("data")]
	public T Data { get; set; }
}
