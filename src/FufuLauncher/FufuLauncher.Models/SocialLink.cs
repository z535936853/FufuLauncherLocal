using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public class SocialLink
{
	[JsonPropertyName("title")]
	public string Title { get; set; }

	[JsonPropertyName("link")]
	public string Link { get; set; }

	[JsonPropertyName("login_state_in_link")]
	public bool LoginStateInLink { get; set; }
}
