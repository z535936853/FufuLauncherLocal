using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public class BackgroundInfo
{
	[JsonPropertyName("url")]
	public string Url { get; set; }
}
