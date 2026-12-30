using System.Text.Json.Serialization;

namespace FufuLauncher.Models.MiHoYo.Passport;

public sealed class UidCookieToken
{
	[JsonPropertyName("uid")]
	public string Uid { get; set; } = "";

	[JsonPropertyName("cookie_token")]
	public string CookieToken { get; set; } = "";
}
