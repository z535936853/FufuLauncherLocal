using System.Text.Json.Serialization;

namespace FufuLauncher.Services;

public class GateErrorData
{
	[JsonPropertyName("verify_url")]
	public string? VerifyUrl { get; set; }
}
