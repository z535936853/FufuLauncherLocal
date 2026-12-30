using System.Text.Json.Serialization;

namespace FufuLauncher.Models.MiHoYo.Passport;

public sealed class ActionTicketInfoRequest
{
	[JsonPropertyName("action_type")]
	public string ActionType { get; set; } = "verify_for_component";

	[JsonPropertyName("action_ticket")]
	public string ActionTicket { get; set; } = "";

	[JsonPropertyName("email_captcha")]
	public string? EmailCaptcha { get; set; }

	[JsonPropertyName("verify_method")]
	public int? VerifyMethod { get; set; }
}
