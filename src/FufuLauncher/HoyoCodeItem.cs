using System.Text.Json.Serialization;

public class HoyoCodeItem
{
	[JsonPropertyName("id")]
	public int Id { get; set; }

	[JsonPropertyName("code")]
	public string Code { get; set; } = string.Empty;

	[JsonPropertyName("status")]
	public string Status { get; set; } = string.Empty;

	[JsonPropertyName("game")]
	public string Game { get; set; } = string.Empty;

	[JsonPropertyName("rewards")]
	public string Rewards { get; set; } = string.Empty;
}
