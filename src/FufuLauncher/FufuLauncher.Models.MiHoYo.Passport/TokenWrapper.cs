using System.Text.Json.Serialization;

namespace FufuLauncher.Models.MiHoYo.Passport;

public sealed class TokenWrapper
{
	[JsonPropertyName("token_type")]
	public int TokenType { get; set; }

	[JsonPropertyName("token")]
	public string Token { get; set; } = "";
}
