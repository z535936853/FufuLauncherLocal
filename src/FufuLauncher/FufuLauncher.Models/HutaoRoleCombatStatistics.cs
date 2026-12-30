using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public sealed class HutaoRoleCombatStatistics
{
	[JsonPropertyName("ScheduleId")]
	public int ScheduleId { get; set; }

	[JsonPropertyName("RecordTotal")]
	public int RecordTotal { get; set; }

	[JsonPropertyName("Timestamp")]
	public long Timestamp { get; set; }

	[JsonPropertyName("BackupAvatarRates")]
	public List<HutaoItemRateIntDouble> BackupAvatarRates { get; set; } = new List<HutaoItemRateIntDouble>();
}
