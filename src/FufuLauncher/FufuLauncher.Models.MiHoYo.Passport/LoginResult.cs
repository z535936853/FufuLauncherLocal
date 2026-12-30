using System.Text.Json.Serialization;

namespace FufuLauncher.Models.MiHoYo.Passport;

public sealed class LoginResult
{
	[JsonPropertyName("token")]
	public TokenWrapper? Token { get; set; }

	[JsonPropertyName("user_info")]
	public UserInformation? UserInfo { get; set; }

	[JsonPropertyName("reactivate_info")]
	public ReactivateInfo ReactivateInfo { get; set; } = new ReactivateInfo();

	[JsonPropertyName("login_ticket")]
	public string LoginTicket { get; set; } = "";
}
