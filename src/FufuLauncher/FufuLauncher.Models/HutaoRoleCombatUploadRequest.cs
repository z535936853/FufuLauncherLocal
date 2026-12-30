using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public sealed class HutaoRoleCombatUploadRequest
{
	[JsonPropertyName("Version")]
	public int Version { get; set; } = 1;

	[JsonPropertyName("Uid")]
	public string Uid { get; set; } = string.Empty;

	[JsonPropertyName("Identity")]
	public string Identity { get; set; } = "FufuLauncher";

	[JsonPropertyName("BackupAvatars")]
	public List<int> BackupAvatars { get; set; } = new List<int>();

	[JsonPropertyName("ScheduleId")]
	public int ScheduleId { get; set; }
}
