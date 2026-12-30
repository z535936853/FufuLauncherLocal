using System.Text.Json.Serialization;

namespace FufuLauncher.Models.DataCenter;

public sealed class AbyssOption
{
	[JsonPropertyName("title")]
	public string? Title { get; set; }

	[JsonPropertyName("value")]
	[JsonConverter(typeof(LenientStringConverter))]
	public string? Value { get; set; }
}
