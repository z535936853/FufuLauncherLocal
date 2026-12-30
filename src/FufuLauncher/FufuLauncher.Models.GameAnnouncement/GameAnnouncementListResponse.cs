using System.Text.Json.Serialization;

namespace FufuLauncher.Models.GameAnnouncement;

public class GameAnnouncementListResponse
{
	[JsonPropertyName("retcode")]
	public int Retcode { get; set; }

	[JsonPropertyName("message")]
	public string Message { get; set; } = string.Empty;

	[JsonPropertyName("data")]
	public AnnouncementWrapper Data { get; set; }
}
