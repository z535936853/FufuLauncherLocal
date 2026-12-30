using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public class OsSignResponseData
{
	[JsonPropertyName("code")]
	public string Code { get; set; }

	[JsonPropertyName("first_bind")]
	public bool FirstBind { get; set; }
}
