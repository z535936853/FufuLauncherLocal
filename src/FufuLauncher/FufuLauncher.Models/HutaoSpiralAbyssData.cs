using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public sealed class HutaoSpiralAbyssData
{
	[JsonPropertyName("ScheduleId")]
	public int ScheduleId { get; set; }

	[JsonPropertyName("TotalBattleTimes")]
	public int TotalBattleTimes { get; set; }

	[JsonPropertyName("TotalWinTimes")]
	public int TotalWinTimes { get; set; }

	[JsonPropertyName("Damage")]
	public HutaoAbyssItemRank Damage { get; set; } = new HutaoAbyssItemRank();

	[JsonPropertyName("Defeat")]
	public HutaoAbyssItemRank Defeat { get; set; } = new HutaoAbyssItemRank();

	[JsonPropertyName("EnergySkill")]
	public HutaoAbyssItemRank EnergySkill { get; set; } = new HutaoAbyssItemRank();

	[JsonPropertyName("NormalSkill")]
	public HutaoAbyssItemRank NormalSkill { get; set; } = new HutaoAbyssItemRank();

	[JsonPropertyName("TakeDamage")]
	public HutaoAbyssItemRank TakeDamage { get; set; } = new HutaoAbyssItemRank();

	[JsonPropertyName("Floors")]
	public List<HutaoAbyssFloor> Floors { get; set; } = new List<HutaoAbyssFloor>();
}
