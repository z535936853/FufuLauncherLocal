using System.Text.Json.Serialization;

namespace FufuLauncher.Models.MiHoYo.Passport;

public sealed class RiskVerify
{
	[JsonPropertyName("ticket")]
	public string Ticket { get; set; } = "";

	[JsonPropertyName("verify_type")]
	public string VerifyType { get; set; } = "";
}
