using System;
using System.Collections.Generic;

namespace FufuLauncher.Models;

public sealed class HutaoStatisticsBundle
{
	public bool IsLastPeriod { get; init; }

	public IReadOnlyList<string> QueriedUids { get; init; } = Array.Empty<string>();

	public HutaoAbyssOverview? Overview { get; init; }

	public HutaoRoleCombatStatistics? RoleCombat { get; init; }

	public IReadOnlyList<HutaoUidRankItem> UidRanks { get; init; } = Array.Empty<HutaoUidRankItem>();

	public Dictionary<int, List<HutaoRankDisplayItem>> UtilizationByFloor { get; init; } = new Dictionary<int, List<HutaoRankDisplayItem>>();

	public Dictionary<int, List<HutaoRankDisplayItem>> AttendanceByFloor { get; init; } = new Dictionary<int, List<HutaoRankDisplayItem>>();

	public List<HutaoRankDisplayItem> HoldingRates { get; init; } = new List<HutaoRankDisplayItem>();

	public Dictionary<int, List<HutaoRankDisplayItem>> TeamsByFloor { get; init; } = new Dictionary<int, List<HutaoRankDisplayItem>>();

	public List<HutaoRankDisplayItem> RoleCombatRates { get; init; } = new List<HutaoRankDisplayItem>();
}
