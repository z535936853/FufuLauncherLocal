using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public sealed class HutaoApiResponse<T>
{
	[JsonPropertyName("retcode")]
	public int RetCode { get; set; }

	[JsonPropertyName("message")]
	public string? Message { get; set; }

	[JsonPropertyName("data")]
	public T? Data { get; set; }

	[JsonPropertyName("l10nKey")]
	public string? L10nKey { get; set; }

	[JsonIgnore]
	public bool IsSuccess => RetCode == 0;
}
