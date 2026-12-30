using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public class BackgroundData
{
	[JsonPropertyName("game_info_list")]
	public GameInfoItem[] GameInfoList { get; set; }
}
