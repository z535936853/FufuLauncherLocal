using System.Collections.Generic;
using FufuLauncher.Models.CycleChallenge;

namespace FufuLauncher.Views.Controls.CycleChallenge;

public sealed record SpiralAbyssRankSectionView(string Title, IReadOnlyList<SpiralAbyssRankRow> Rows)
{
	public bool HasRows => Rows.Count > 0;
}
