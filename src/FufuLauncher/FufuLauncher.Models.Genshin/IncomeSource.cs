using System.Text.Json.Serialization;

namespace FufuLauncher.Models.Genshin;

public class IncomeSource
{
	[JsonPropertyName("action_id")]
	public int ActionId { get; set; }

	[JsonPropertyName("action")]
	public string Action { get; set; } = "";

	[JsonPropertyName("num")]
	public int Num { get; set; }

	[JsonPropertyName("percent")]
	public int Percent { get; set; }
}
