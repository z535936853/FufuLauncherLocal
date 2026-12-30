using System.Text.Json.Serialization;

namespace FufuLauncher.Services;

public sealed class GeetestResult
{
	[JsonPropertyName("geetest_challenge")]
	public string Challenge { get; set; }

	[JsonPropertyName("geetest_validate")]
	public string Validate { get; set; }

	[JsonPropertyName("geetest_seccode")]
	public string Seccode { get; set; }

	[JsonPropertyName("geetest_error")]
	public int Error { get; set; }
}
