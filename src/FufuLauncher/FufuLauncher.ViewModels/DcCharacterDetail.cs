using System;
using System.Collections.Generic;

namespace FufuLauncher.ViewModels;

public sealed class DcCharacterDetail
{
	public string Name { get; set; } = string.Empty;

	public string Ename { get; set; } = string.Empty;

	public string? Avatar { get; set; }

	public string StarText { get; set; } = string.Empty;

	public string StarTag { get; set; } = "star5";

	public int Star
	{
		get
		{
			if (!string.Equals(StarTag, "star5", StringComparison.Ordinal))
			{
				return 4;
			}
			return 5;
		}
	}

	public string TierText { get; set; } = string.Empty;

	public string TierTag { get; set; } = "f";

	public string MetaScoreText { get; set; } = string.Empty;

	public string SubtitleText { get; set; } = string.Empty;

	public List<DcKpiTile> Metrics { get; set; } = new List<DcKpiTile>();

	public List<DcRateRow> Weapons { get; set; } = new List<DcRateRow>();

	public List<DcRateRow> Artifacts { get; set; } = new List<DcRateRow>();

	public List<DcBar> Constellations { get; set; } = new List<DcBar>();

	public List<DcTeamCard> Teams { get; set; } = new List<DcTeamCard>();

	public List<DcNamedIcon> BannerHistory { get; set; } = new List<DcNamedIcon>();

	public List<DcInsight> Insights { get; set; } = new List<DcInsight>();

	public string WishSummary { get; set; } = string.Empty;

	public string RerunSummary { get; set; } = string.Empty;

	public bool HasWeapons => Weapons.Count > 0;

	public bool HasArtifacts => Artifacts.Count > 0;

	public bool HasConstellations => Constellations.Count > 0;

	public bool HasTeams => Teams.Count > 0;

	public bool HasBannerHistory => BannerHistory.Count > 0;

	public bool HasInsights => Insights.Count > 0;

	public bool HasWishSummary => !string.IsNullOrEmpty(WishSummary);

	public bool HasRerunSummary => !string.IsNullOrEmpty(RerunSummary);
}
