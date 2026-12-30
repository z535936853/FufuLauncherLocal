using System;
using System.Collections.Generic;
using FufuLauncher.ViewModels;

namespace FufuLauncher.Services;

public sealed record DataCenterReportSnapshot(DateTimeOffset ExportedAt, string AppVersion, string DataSource, string Status, IReadOnlyList<DcKpiTile> OverviewKpis, IReadOnlyList<DcInsight> Insights, IReadOnlyList<DcMoverRow> Risers, IReadOnlyList<DcMoverRow> Fallers, IReadOnlyList<DcRankRow> TopTier, IReadOnlyList<DcCountRow> ValuePicks, IReadOnlyList<DcWishBanner> ActiveBanners, IReadOnlyList<DcRerunCard> OverdueReruns, IReadOnlyList<DcCharacterCard> Characters, DataCenterAbyssSnapshot Spiral, DataCenterAbyssSnapshot Stygian, IReadOnlyList<DcWishBanner> CharacterBanners, IReadOnlyList<DcWishBanner> WeaponBanners, IReadOnlyList<DcCountRow> TopReruns, IReadOnlyList<DcCountRow> TopCompanions, IReadOnlyList<IReadOnlyList<DcRerunCard>> RerunGroups);
