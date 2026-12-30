using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public class GameInfo
{
	[JsonPropertyName("id")]
	public string Id { get; set; }

	[JsonPropertyName("biz")]
	public string Biz { get; set; }
}
