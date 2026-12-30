using System.Text.Json.Serialization;

namespace FufuLauncher.Models.MiHoYo.Passport;

public sealed class Risk
{
	[JsonPropertyName("risk_ticket")]
	public string RiskTicket { get; set; } = "";

	[JsonPropertyName("verify_str")]
	public string? VerifyString { get; set; }
}
