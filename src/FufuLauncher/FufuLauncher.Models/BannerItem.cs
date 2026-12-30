using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public class BannerItem
{
	[JsonPropertyName("id")]
	public string Id { get; set; }

	[JsonPropertyName("image")]
	public ImageInfo Image { get; set; }

	[JsonPropertyName("i18n_identifier")]
	public string I18nIdentifier { get; set; }
}
