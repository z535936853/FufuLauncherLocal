using System.Collections.Generic;

namespace FufuLauncher.Models.CycleChallenge;

public sealed record SpiralAbyssRankSection(SpiralAbyssRankKind Kind, IReadOnlyList<SpiralAbyssRankRow> Rows)
{
	public bool HasRows => Rows.Count > 0;
}
