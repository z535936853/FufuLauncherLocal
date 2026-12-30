using System.Text.Json.Serialization;

namespace FufuLauncher.Services.AuthTicket;

public class AuthTicketRequestOversea
{
	[JsonPropertyName("biz_name")]
	public string BizName { get; set; } = "hk4e_global";

	[JsonPropertyName("mid")]
	public string Mid { get; set; } = string.Empty;

	[JsonPropertyName("stoken")]
	public string SToken { get; set; } = string.Empty;
}
