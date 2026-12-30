using System.Text.Json.Serialization;

namespace FufuLauncher.Services.AuthTicket;

public class AuthTicketData
{
	[JsonPropertyName("ticket")]
	public string Ticket { get; set; } = string.Empty;
}
