using System.Text.Json.Serialization;

namespace FufuLauncher.Models.MiHoYo.Passport;

public sealed class ActionTicketInfo
{
	[JsonPropertyName("action_ticket")]
	public string ActionTicket { get; set; } = "";

	[JsonPropertyName("verify_info")]
	public VerifyInfo VerifyInfo { get; set; } = new VerifyInfo();

	[JsonPropertyName("user_info")]
	public UserInformation UserInfo { get; set; } = new UserInformation();

	[JsonPropertyName("captcha_sent")]
	public bool CaptchaSent { get; set; }
}
