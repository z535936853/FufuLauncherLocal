using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public class PostItem
{
	[JsonPropertyName("id")]
	public string Id { get; set; }

	[JsonPropertyName("type")]
	public string Type { get; set; }

	[JsonPropertyName("title")]
	public string Title { get; set; }

	[JsonPropertyName("link")]
	public string Link { get; set; }

	[JsonPropertyName("date")]
	public string Date { get; set; }

	[JsonPropertyName("i18n_identifier")]
	public string I18nIdentifier { get; set; }
}
