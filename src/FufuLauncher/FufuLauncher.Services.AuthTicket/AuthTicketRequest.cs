using System.Text.Json.Serialization;

namespace FufuLauncher.Services.AuthTicket;

public class AuthTicketRequest
{
	[JsonPropertyName("game_biz")]
	public string GameBiz { get; set; } = "hk4e_cn";

	[JsonPropertyName("mid")]
	public string Mid { get; set; } = string.Empty;

	[JsonPropertyName("stoken")]
	public string SToken { get; set; } = string.Empty;

	[JsonPropertyName("uid")]
	public int Uid { get; set; }
}
