using System.Text.Json.Serialization;

namespace FufuLauncher.Models.MiHoYo.Passport;

public sealed class ReactivateInfo
{
	[JsonPropertyName("required")]
	public bool Required { get; set; }

	[JsonPropertyName("ticket")]
	public string Ticket { get; set; } = "";
}
