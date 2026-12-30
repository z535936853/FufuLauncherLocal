using System.Collections.Generic;
using System.Text.Json.Serialization;

public class RedeemCodeItem
{
	[JsonPropertyName("title")]
	public string Title { get; set; } = string.Empty;

	[JsonPropertyName("content")]
	public string Content { get; set; } = string.Empty;

	[JsonPropertyName("time")]
	public string Time { get; set; } = string.Empty;

	[JsonPropertyName("codes")]
	public List<string> Codes { get; set; } = new List<string>();

	[JsonPropertyName("valid")]
	public string Valid { get; set; } = string.Empty;
}
