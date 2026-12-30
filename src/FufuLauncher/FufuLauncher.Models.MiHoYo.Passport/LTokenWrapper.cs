using System.Text.Json.Serialization;

namespace FufuLauncher.Models.MiHoYo.Passport;

public sealed class LTokenWrapper
{
	[JsonPropertyName("ltoken")]
	public string LToken { get; set; } = "";
}
