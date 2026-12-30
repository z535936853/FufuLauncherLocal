using System.Collections.Generic;

namespace FufuLauncher.ViewModels;

public sealed class DcCharacterCard
{
	public string Name { get; init; } = string.Empty;

	public string Ename { get; init; } = string.Empty;

	public string? Avatar { get; init; }

	public int Star { get; init; }

	public string StarTag
	{
		get
		{
			if (Star != 5)
			{
				return "star4";
			}
			return "star5";
		}
	}

	public string StarText { get; init; } = string.Empty;

	public double MetaScore { get; init; }

	public string MetaScoreText { get; init; } = string.Empty;

	public string TierText { get; init; } = string.Empty;

	public string TierTag { get; init; } = "f";

	public string LevelText { get; init; } = string.Empty;

	public string ConstellationText { get; init; } = string.Empty;

	public string TalentText { get; init; } = string.Empty;

	public string SampleText { get; init; } = string.Empty;

	public string DamageText { get; init; } = string.Empty;

	public string DamageName { get; init; } = string.Empty;

	public string AbyssRateText { get; init; } = string.Empty;

	public string StygianRateText { get; init; } = string.Empty;

	public string OwnRateText { get; init; } = string.Empty;

	public List<DcRateRow> TopWeapons { get; init; } = new List<DcRateRow>();

	public List<DcRateRow> TopArtifacts { get; init; } = new List<DcRateRow>();

	public string HeadlineText { get; init; } = string.Empty;

	public string HeadlineTag { get; init; } = "flat";

	public bool HasHeadline => !string.IsNullOrEmpty(HeadlineText);

	public double SortHeat { get; init; }

	public double SortOwn { get; init; }

	public double SortAbyss { get; init; }

	public double SortLevel { get; init; }

	public double SortDamage { get; init; }

	public double SortValue { get; init; }

	public string SearchKey { get; init; } = string.Empty;

	public DcCharacterDetail Detail { get; init; } = new DcCharacterDetail();
}
