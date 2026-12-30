using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models.GameAnnouncement;

public class AnnouncementListWrapper
{
	[JsonPropertyName("list")]
	public List<GameAnnouncement> List { get; set; } = new List<GameAnnouncement>();

	[JsonPropertyName("type_id")]
	public int TypeId { get; set; }

	[JsonPropertyName("type_label")]
	public string TypeLabel { get; set; } = string.Empty;
}
