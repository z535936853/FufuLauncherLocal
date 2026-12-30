using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models.GameAnnouncement;

public class AnnouncementContentList
{
	[JsonPropertyName("list")]
	public List<AnnouncementContent> List { get; set; } = new List<AnnouncementContent>();
}
