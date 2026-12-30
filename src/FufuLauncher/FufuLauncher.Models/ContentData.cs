using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public class ContentData
{
	[JsonPropertyName("content")]
	public ContentInfo Content { get; set; }
}
