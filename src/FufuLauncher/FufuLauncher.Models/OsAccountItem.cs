using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public class OsAccountItem
{
	[JsonPropertyName("nickname")]
	public string Nickname { get; set; }

	[JsonPropertyName("game_uid")]
	public string GameUid { get; set; }

	[JsonPropertyName("region")]
	public string Region { get; set; }
}
