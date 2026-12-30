using System.Collections.Generic;
using FufuLauncher.ViewModels;

namespace FufuLauncher.Services;

public sealed record DataCenterAbyssSnapshot(string Title, string Version, string Tips, bool ShowClearTime, IReadOnlyList<DcKpiTile> Kpis, IReadOnlyList<DcTierGroup> Tiers, IReadOnlyList<DcRankRow> Ranks, IReadOnlyList<DcTeamCard> Teams, IReadOnlyList<DcMoverRow> Risers, IReadOnlyList<DcMoverRow> Fallers, IReadOnlyList<DcBar> RestartDistribution);
