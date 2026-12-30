using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public class GameInfoItem
{
	[JsonPropertyName("game")]
	public GameInfo Game { get; set; }

	[JsonPropertyName("backgrounds")]
	public BackgroundItem[] Backgrounds { get; set; }
}
