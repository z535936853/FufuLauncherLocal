namespace FufuLauncher.Services.AuthTicket;

public class AuthTicketResult
{
	public bool Success { get; set; }

	public string Ticket { get; set; } = string.Empty;

	public string ErrorMessage { get; set; } = string.Empty;
}
