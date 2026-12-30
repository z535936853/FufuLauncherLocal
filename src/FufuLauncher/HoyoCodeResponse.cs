using System.Collections.Generic;
using System.Text.Json.Serialization;

public class HoyoCodeResponse
{
	[JsonPropertyName("codes")]
	public List<HoyoCodeItem>? Codes { get; set; }

	[JsonPropertyName("game")]
	public string Game { get; set; } = string.Empty;
}
