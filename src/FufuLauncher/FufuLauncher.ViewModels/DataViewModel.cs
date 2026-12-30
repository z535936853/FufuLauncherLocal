using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using FufuLauncher.Messages;
using FufuLauncher.Models.DataCenter;
using FufuLauncher.Services;
using Microsoft.UI.Xaml;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using Windows.Storage.Pickers;

namespace FufuLauncher.ViewModels;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Data.INotifyPropertyChanged")]
[WinRTExposedType(typeof(FufuLauncher_Models_FufuCloudUigfUidItemWinRTTypeDetails))]
public sealed class DataViewModel : INotifyPropertyChanged
{
	private sealed class WishCharacterStat
	{
		public int Count { get; set; }

		public string LatestVersion { get; set; } = "-";

		public DateTime? LatestDate { get; set; }

		public double? DaysSince { get; set; }

		public double? AverageGap { get; set; }

		public List<string> Banners { get; } = new List<string>();

		public List<DateTime> Dates { get; } = new List<DateTime>();
	}

	private List<DcCharacterCard> _filteredCharacters = new List<DcCharacterCard>();

	private string _characterSearch = string.Empty;

	private int _characterStarFilter;

	private string _characterSort = "heat";

	private int _characterShown;

	private DcCharacterDetail? _selectedCharacter;

	private const string Dash = "-";

	private const int CharacterPageSize = 24;

	private const int WishPageSize = 12;

	private const int TeamPageSize = 20;

	private const string GlyphInfo = "\ue946";

	private const string GlyphChart = "\ue9d9";

	private const string GlyphStarFill = "\ue735";

	private const string GlyphStar = "\ue734";

	private const string GlyphSync = "\ue895";

	private const string GlyphPeople = "\ue77b";

	private const string GlyphFlag = "\ue7c1";

	private const string GlyphBolt = "\ue945";

	private const string GlyphStopwatch = "\ue916";

	private const string GlyphLevel = "\ue9d2";

	private const string GlyphUp = "\ue74a";

	private const string GlyphDown = "\ue74b";

	private const string GlyphHistory = "\ue81c";

	private const string GlyphWeapon = "\ue7ef";

	private const string GlyphArtifact = "\ue9f9";

	private const string GlyphWarning = "\ue7ba";

	private const string GlyphCheck = "\ue73e";

	private readonly GameStatsService _stats;

	private readonly IDataCenterPdfReportService _pdfReport;

	private readonly INotificationService _notificationService;

	private RoleAvgResponse? _roleAvg;

	private AbyssStatsBundle? _spiralLatest;

	private AbyssStatsBundle? _stygianLatest;

	private AbyssStatsBundle? _spiralView;

	private AbyssStatsBundle? _stygianView;

	private WishHistoryResponse? _wish;

	private RerunResponse? _rerun;

	private Dictionary<string, WishCharacterStat> _wishStats = new Dictionary<string, WishCharacterStat>(StringComparer.Ordinal);

	private readonly List<DcCharacterCard> _allCharacters = new List<DcCharacterCard>();

	private readonly List<DcWishBanner> _allCharacterBanners = new List<DcWishBanner>();

	private readonly List<DcWishBanner> _allWeaponBanners = new List<DcWishBanner>();

	private readonly List<List<DcRerunCard>> _rerunGroups = new List<List<DcRerunCard>>();

	private CancellationTokenSource? _cts;

	private bool _isInitialized;

	private DataCenterView _currentView;

	private bool _isLoading;

	private bool _isExporting;

	private bool _hasError;

	private string _errorMessage = string.Empty;

	private string _statusMessage = string.Empty;

	private string _dataSourceText = L("DataPage_DataProvidedBy");

	private int _rerunGroup;

	private string _rerunSort = "urgency";

	private string _rerunSearch = string.Empty;

	private List<DcWishBanner> _filteredBanners = new List<DcWishBanner>();

	private bool _wishShowWeapons;

	private string _wishSearch = string.Empty;

	private int _wishShown;

	public DcAbyssSection Spiral { get; }

	public DcAbyssSection Stygian { get; }

	public ObservableCollection<DcCharacterCard> Characters { get; } = new ObservableCollection<DcCharacterCard>();

	public List<DcOption> CharacterSortOptions { get; }

	public List<DcOption> StarFilterOptions { get; }

	public string CharacterCountText { get; private set; } = string.Empty;

	public bool HasMoreCharacters { get; private set; }

	public bool HasNoCharacters { get; private set; }

	public string CharacterMoreText { get; private set; } = string.Empty;

	public DcCharacterDetail? SelectedCharacter
	{
		get
		{
			return _selectedCharacter;
		}
		private set
		{
			_selectedCharacter = value;
			OnPropertyChanged("SelectedCharacter");
			OnPropertyChanged("SelectedCharacterTitle");
		}
	}

	public string SelectedCharacterTitle
	{
		get
		{
			if (SelectedCharacter != null)
			{
				return LF("DataPage_DetailTitle", SelectedCharacter.Name);
			}
			return string.Empty;
		}
	}

	public DataCenterView CurrentView
	{
		get
		{
			return _currentView;
		}
		private set
		{
			if (_currentView != value)
			{
				_currentView = value;
				OnPropertyChanged("CurrentView");
				OnPropertyChanged("IsOverview");
				OnPropertyChanged("IsCharacters");
				OnPropertyChanged("IsSpiralAbyss");
				OnPropertyChanged("IsStygian");
				OnPropertyChanged("IsWish");
				OnPropertyChanged("IsRerun");
				OnPropertyChanged("IsTimeline");
				OnPropertyChanged("IsScrollContentVisible");
			}
		}
	}

	public bool IsOverview => _currentView == DataCenterView.Overview;

	public bool IsCharacters => _currentView == DataCenterView.Characters;

	public bool IsSpiralAbyss => _currentView == DataCenterView.SpiralAbyss;

	public bool IsStygian => _currentView == DataCenterView.Stygian;

	public bool IsWish => _currentView == DataCenterView.Wish;

	public bool IsRerun => _currentView == DataCenterView.Rerun;

	public bool IsTimeline => _currentView == DataCenterView.Timeline;

	public bool IsScrollContentVisible => _currentView != DataCenterView.Timeline;

	public bool IsLoading
	{
		get
		{
			return _isLoading;
		}
		private set
		{
			if (_isLoading != value)
			{
				_isLoading = value;
				OnPropertyChanged("IsLoading");
				OnPropertyChanged("ShowInitialSkeleton");
				OnPropertyChanged("CanExportPdf");
			}
		}
	}

	public bool IsExporting
	{
		get
		{
			return _isExporting;
		}
		private set
		{
			if (_isExporting != value)
			{
				_isExporting = value;
				OnPropertyChanged("IsExporting");
				OnPropertyChanged("CanExportPdf");
			}
		}
	}

	public bool CanExportPdf
	{
		get
		{
			if (!IsLoading && !IsExporting)
			{
				return HasExportableData;
			}
			return false;
		}
	}

	private bool HasExportableData
	{
		get
		{
			if (OverviewKpis.Count <= 0 && _allCharacters.Count <= 0 && Spiral.Ranks.Count <= 0)
			{
				return Stygian.Ranks.Count > 0;
			}
			return true;
		}
	}

	public bool ShowInitialSkeleton
	{
		get
		{
			if (IsLoading && !HasExportableData)
			{
				return !HasError;
			}
			return false;
		}
	}

	public bool HasError
	{
		get
		{
			return _hasError;
		}
		private set
		{
			if (_hasError != value)
			{
				_hasError = value;
				OnPropertyChanged("HasError");
				OnPropertyChanged("ShowInitialSkeleton");
			}
		}
	}

	public string ErrorMessage
	{
		get
		{
			return _errorMessage;
		}
		private set
		{
			if (!(_errorMessage == value))
			{
				_errorMessage = value;
				OnPropertyChanged("ErrorMessage");
			}
		}
	}

	public string StatusMessage
	{
		get
		{
			return _statusMessage;
		}
		private set
		{
			if (!(_statusMessage == value))
			{
				_statusMessage = value;
				OnPropertyChanged("StatusMessage");
			}
		}
	}

	public string DataSourceText
	{
		get
		{
			return _dataSourceText;
		}
		private set
		{
			if (!(_dataSourceText == value))
			{
				_dataSourceText = value;
				OnPropertyChanged("DataSourceText");
			}
		}
	}

	private static string ListSep => L("DataPage_ListSeparator");

	private static string ClauseSep => L("DataPage_ClauseSeparator");

	public ObservableCollection<DcKpiTile> OverviewKpis { get; } = new ObservableCollection<DcKpiTile>();

	public ObservableCollection<DcInsight> OverviewInsights { get; } = new ObservableCollection<DcInsight>();

	public ObservableCollection<DcMoverRow> OverviewRisers { get; } = new ObservableCollection<DcMoverRow>();

	public ObservableCollection<DcMoverRow> OverviewFallers { get; } = new ObservableCollection<DcMoverRow>();

	public ObservableCollection<DcRankRow> OverviewTopTier { get; } = new ObservableCollection<DcRankRow>();

	public ObservableCollection<DcWishBanner> OverviewBanners { get; } = new ObservableCollection<DcWishBanner>();

	public ObservableCollection<DcCountRow> OverviewValuePicks { get; } = new ObservableCollection<DcCountRow>();

	public ObservableCollection<DcRerunCard> OverviewOverdue { get; } = new ObservableCollection<DcRerunCard>();

	public bool HasOverviewBanners { get; private set; }

	public bool HasOverviewMovers { get; private set; }

	public ObservableCollection<DcRerunCard> RerunCards { get; } = new ObservableCollection<DcRerunCard>();

	public List<DcOption> RerunGroupOptions { get; }

	public List<DcOption> RerunSortOptions { get; }

	public string RerunCountText { get; private set; } = string.Empty;

	public bool RerunHasNone { get; private set; }

	public ObservableCollection<DcWishBanner> WishBanners { get; } = new ObservableCollection<DcWishBanner>();

	public ObservableCollection<DcCountRow> WishTopReruns { get; } = new ObservableCollection<DcCountRow>();

	public ObservableCollection<DcCountRow> WishTopCompanions { get; } = new ObservableCollection<DcCountRow>();

	public bool WishShowWeapons => _wishShowWeapons;

	public bool WishShowCharacters => !_wishShowWeapons;

	public string WishCountText { get; private set; } = string.Empty;

	public bool WishHasMore { get; private set; }

	public bool WishHasNone { get; private set; }

	public string WishMoreText { get; private set; } = string.Empty;

	public event PropertyChangedEventHandler? PropertyChanged;

	public void SetAbyssSubView(DcAbyssSection? section, int subView)
	{
		section?.SetSubView(subView);
	}

	public void SetAbyssRankSort(DcAbyssSection? section, string? sort)
	{
		if (section != null)
		{
			section.RankSort = (string.IsNullOrEmpty(sort) ? "use" : sort);
			AbyssStatsBundle abyssStatsBundle = (section.IsStygian ? _stygianView : _spiralView);
			if (abyssStatsBundle != null)
			{
				BuildRanks(section, abyssStatsBundle);
			}
		}
	}

	public void ShowMoreTeams(DcAbyssSection? section)
	{
		if (section != null)
		{
			section.TeamShown = Math.Min(section.TeamShown + 20, section.AllTeams.Count);
			PushTeamPage(section);
		}
	}

	private void PushTeamPage(DcAbyssSection section)
	{
		section.Teams.Clear();
		for (int i = 0; i < section.TeamShown && i < section.AllTeams.Count; i++)
		{
			section.Teams.Add(section.AllTeams[i]);
		}
		int num = Math.Min(section.TeamShown, section.AllTeams.Count);
		section.TeamCountText = LF("DataPage_ShownCount", num, section.AllTeams.Count);
		section.HasMoreTeams = num < section.AllTeams.Count;
		section.TeamMoreText = LF("DataPage_ShowMore", Math.Min(20, Math.Max(0, section.AllTeams.Count - num)));
	}

	private void BuildAbyssSection(DcAbyssSection section, AbyssStatsBundle bundle)
	{
		AbyssStatsResponse response = bundle.Response;
		section.Kpis.Clear();
		section.Kpis.Add(new DcKpiTile
		{
			Glyph = "\ue9d9",
			Title = L("DataPage_KpiSample"),
			Value = Compact(response.SampleCount),
			Caption = (response.UpdateInfo ?? string.Empty),
			ColorTag = "accent"
		});
		section.Kpis.Add(new DcKpiTile
		{
			Glyph = "\ue735",
			Title = L("DataPage_KpiFullStar"),
			Value = (response.FullStarRate ?? "-"),
			Caption = L("DataPage_KpiOnceFullStar") + " " + (response.FullStarOnceRate ?? "-"),
			ColorTag = "up"
		});
		section.Kpis.Add(new DcKpiTile
		{
			Glyph = "\ue895",
			Title = L("DataPage_KpiRestart"),
			Value = Fmt(response.RestartTimesAvg, 1),
			Caption = L("DataPage_UnitTimesShort"),
			ColorTag = "accent"
		});
		section.Kpis.Add(new DcKpiTile
		{
			Glyph = "\ue77b",
			Title = L("DataPage_KpiCharacterCount"),
			Value = (response.HasList?.Count ?? 0).ToString(CultureInfo.InvariantCulture),
			Caption = CleanVersion(response.Version),
			ColorTag = "accent"
		});
		section.RestartDistribution.Clear();
		foreach (AbyssRestartEntry item in response.RestartInfo ?? new List<AbyssRestartEntry>())
		{
			section.RestartDistribution.Add(new DcBar
			{
				Label = (item.Intro ?? string.Empty),
				Value = item.Rate.GetValueOrDefault(),
				ValueText = PctText(item.Rate),
				ColorTag = "accent"
			});
		}
		if (section.RestartDistribution.All((DcBar bar) => bar.Value <= 0.0))
		{
			section.RestartDistribution.Clear();
		}
		section.ShowRestartDistribution = section.RestartDistribution.Count > 0;
		BuildTiers(section, bundle);
		BuildRanks(section, bundle);
		BuildTeams(section, bundle);
		BuildMovers(section, bundle);
		if (section.Versions.Count == 0)
		{
			foreach (AbyssOption item2 in response.HistoryList ?? new List<AbyssOption>())
			{
				section.Versions.Add(new DcOption
				{
					Title = (item2.Title ?? string.Empty),
					Value = item2.Value
				});
			}
			if (section.Versions.Count > 0)
			{
				section.LoadedVersion = section.Versions[0].Value;
				section.SelectedVersionIndex = 0;
			}
		}
		if (section.TeamFilters.Count == 0)
		{
			foreach (AbyssOption item3 in response.SelectList ?? new List<AbyssOption>())
			{
				section.TeamFilters.Add(new DcOption
				{
					Title = (item3.Title ?? string.Empty),
					Value = item3.Value
				});
			}
			if (section.TeamFilters.Count > 0)
			{
				section.LoadedTeamFilter = section.TeamFilters[0].Value;
				section.SelectedTeamFilterIndex = 0;
			}
		}
		section.Headline = response.Title ?? string.Empty;
		section.Tips = string.Join(" ", new string[2] { response.Tips, response.Tips2 }.Where((string text) => !string.IsNullOrEmpty(text)));
	}

	private static void BuildTiers(DcAbyssSection section, AbyssStatsBundle bundle)
	{
		section.Tiers.Clear();
		foreach (AbyssTierGroup tier in bundle.Tiers)
		{
			List<DcTierMember> list = new List<DcTierMember>();
			foreach (AbyssTierEntry item in (tier.List ?? new List<AbyssTierEntry>()).OrderByDescending((AbyssTierEntry x) => x.UseRate.GetValueOrDefault()))
			{
				List<string> list2 = new List<string> { L("DataPage_OwnRate") + " " + PctText(item.OwnRate) };
				if (item.C0Rate.HasValue)
				{
					list2.Add("C0 " + PctText(item.C0Rate));
				}
				double? clearTime = item.ClearTime;
				if (clearTime.HasValue && clearTime.GetValueOrDefault() > 0.0)
				{
					list2.Add(Fmt(item.ClearTime, 0) + "s");
				}
				list.Add(new DcTierMember
				{
					Name = (item.Name ?? string.Empty),
					Avatar = item.Avatar,
					Star = (item.Star ?? 5),
					UseRateText = PctText(item.UseRate),
					DetailText = string.Join(" · ", list2)
				});
			}
			if (list.Count != 0)
			{
				section.Tiers.Add(new DcTierGroup
				{
					RankName = (tier.RankName ?? string.Empty),
					TierTag = NormalizeTierTag(tier.RankClass),
					CountText = LF("DataPage_TierCount", list.Count),
					Description = TierDescription(tier.RankClass),
					Members = list
				});
			}
		}
	}

	private static void BuildRanks(DcAbyssSection section, AbyssStatsBundle bundle)
	{
		section.Ranks.Clear();
		IEnumerable<AbyssRankEntry> ranks = bundle.Ranks;
		ranks = section.RankSort switch
		{
			"own" => ranks.OrderByDescending((AbyssRankEntry x) => x.OwnRate.GetValueOrDefault()), 
			"change" => ranks.OrderByDescending((AbyssRankEntry x) => x.UseRateChange ?? double.MinValue), 
			"time" => from x in ranks.Where(delegate(AbyssRankEntry x)
				{
					double? clearTime2 = x.ClearTime;
					return clearTime2.HasValue && clearTime2.GetValueOrDefault() > 0.0;
				})
				orderby x.ClearTime
				select x, 
			_ => ranks.OrderByDescending((AbyssRankEntry x) => x.UseRate.GetValueOrDefault()), 
		};
		int num = 0;
		foreach (AbyssRankEntry item in ranks)
		{
			num++;
			double? useRateChange = item.UseRateChange;
			bool flag = useRateChange.HasValue && item.UseRateOld.HasValue && Math.Abs(useRateChange.Value) > 0.05;
			ObservableCollection<DcRankRow> ranks2 = section.Ranks;
			DcRankRow obj = new DcRankRow
			{
				Position = num,
				Name = (item.Name ?? string.Empty),
				Avatar = item.Avatar,
				Star = (item.Star ?? 5),
				UseRate = item.UseRate.GetValueOrDefault(),
				UseRateText = PctText(item.UseRate),
				OwnRateText = PctText(item.OwnRate),
				FieldShareText = PctText(item.UseRate.GetValueOrDefault() * item.OwnRate.GetValueOrDefault() / 100.0),
				ConstellationText = (item.AvgConstellation.HasValue ? ("C" + Fmt(item.AvgConstellation, 1)) : "-")
			};
			double? clearTime = item.ClearTime;
			obj.ClearTimeText = ((clearTime.HasValue && clearTime.GetValueOrDefault() > 0.0) ? (Fmt(item.ClearTime, 1) + "s") : "-");
			obj.HasClearTime = section.ShowClearTime;
			obj.HasChange = flag;
			obj.ChangeText = (flag ? SignedPct(useRateChange) : "-");
			obj.ChangeGlyph = (flag ? ((useRateChange > 0.0) ? "\ue74a" : "\ue74b") : string.Empty);
			obj.ChangeTag = ((!flag) ? "flat" : ((useRateChange > 0.0) ? "up" : "down"));
			obj.TierText = RankClassText(item.RankClass);
			obj.TierTag = NormalizeTierTag(item.RankClass);
			ranks2.Add(obj);
		}
	}

	private void BuildTeams(DcAbyssSection section, AbyssStatsBundle bundle)
	{
		section.AllTeams.Clear();
		int num = 0;
		foreach (AbyssTeamEntry item in bundle.Teams.OrderByDescending((AbyssTeamEntry t) => t.UseRate.GetValueOrDefault()))
		{
			List<DcTeamMember> list = new List<DcTeamMember>();
			foreach (AbyssTeamMember item2 in item.Members ?? new List<AbyssTeamMember>())
			{
				list.Add(new DcTeamMember
				{
					Avatar = item2.Avatar,
					Star = (item2.Star ?? 5),
					Name = (bundle.ResolveName(item2.Avatar) ?? string.Empty)
				});
			}
			if (list.Count != 0)
			{
				num++;
				List<DcBar> list2 = new List<DcBar>();
				AddHalf(list2, "DataPage_HalfFirst", item.FirstHalfRate);
				AddHalf(list2, "DataPage_HalfMid", item.MidHalfRate);
				AddHalf(list2, "DataPage_HalfSecond", item.SecondHalfRate);
				List<DcTeamCard> allTeams = section.AllTeams;
				DcTeamCard dcTeamCard = new DcTeamCard
				{
					Position = num,
					Members = list,
					TeamNames = string.Join(" · ", from m in list
						select m.Name into n
						where !string.IsNullOrEmpty(n)
						select n),
					UseRate = item.UseRate.GetValueOrDefault(),
					UseRateText = PctText(item.UseRate),
					HasRateText = PctText(item.HasRate),
					AttendRateText = PctText(item.AttendRate),
					UseCountText = LF("DataPage_TeamCount", Compact(item.UseCount))
				};
				double? clearTime = item.ClearTime;
				dcTeamCard.ClearTimeText = ((clearTime.HasValue && clearTime.GetValueOrDefault() > 0.0) ? (Fmt(item.ClearTime, 1) + "s") : "-");
				clearTime = item.ClearTime;
				dcTeamCard.HasClearTime = clearTime.HasValue && clearTime.GetValueOrDefault() > 0.0;
				dcTeamCard.HalfSplit = list2;
				allTeams.Add(dcTeamCard);
			}
		}
		section.TeamShown = Math.Min(20, section.AllTeams.Count);
		PushTeamPage(section);
	}

	private static void AddHalf(List<DcBar> target, string key, double? rate)
	{
		if (rate.HasValue && rate.GetValueOrDefault() > 0.0)
		{
			target.Add(new DcBar
			{
				Label = L(key),
				Value = rate.Value,
				ValueText = PctText(rate),
				ColorTag = "accent"
			});
		}
	}

	private static void BuildMovers(DcAbyssSection section, AbyssStatsBundle bundle)
	{
		section.Risers.Clear();
		section.Fallers.Clear();
		List<AbyssRankEntry> source = bundle.Ranks.Where((AbyssRankEntry r) => r.UseRateChange.HasValue && r.UseRateOld.HasValue && Math.Abs(r.UseRateChange.Value) > 0.05).ToList();
		foreach (AbyssRankEntry item in source.OrderByDescending((AbyssRankEntry r) => r.UseRateChange).Take(5))
		{
			section.Risers.Add(ToMover(item));
		}
		foreach (AbyssRankEntry item2 in source.OrderBy((AbyssRankEntry r) => r.UseRateChange).Take(5))
		{
			section.Fallers.Add(ToMover(item2));
		}
		section.HasMovers = section.Risers.Count > 0 || section.Fallers.Count > 0;
	}

	private static DcMoverRow ToMover(AbyssRankEntry item)
	{
		double valueOrDefault = item.UseRateChange.GetValueOrDefault();
		return new DcMoverRow
		{
			Name = (item.Name ?? string.Empty),
			Avatar = item.Avatar,
			Star = (item.Star ?? 5),
			CurrentText = PctText(item.UseRate),
			PreviousText = PctText(item.UseRateOld),
			ChangeText = SignedPct(valueOrDefault),
			ChangeGlyph = ((valueOrDefault > 0.0) ? "\ue74a" : "\ue74b"),
			ChangeTag = ((valueOrDefault > 0.0) ? "up" : "down")
		};
	}

	public void SearchCharacters(string? keyword)
	{
		_characterSearch = keyword?.Trim() ?? string.Empty;
		ApplyCharacterFilter();
	}

	public void SetCharacterStarFilter(int star)
	{
		_characterStarFilter = star;
		ApplyCharacterFilter();
	}

	public void SetCharacterSort(string? sort)
	{
		_characterSort = (string.IsNullOrEmpty(sort) ? "heat" : sort);
		ApplyCharacterFilter();
	}

	public void ShowMoreCharacters()
	{
		_characterShown = Math.Min(_characterShown + 24, _filteredCharacters.Count);
		PushCharacterPage();
	}

	private void ApplyCharacterFilter()
	{
		IEnumerable<DcCharacterCard> source = _allCharacters;
		int characterStarFilter = _characterStarFilter;
		if ((uint)(characterStarFilter - 4) <= 1u)
		{
			source = source.Where((DcCharacterCard c) => c.Star == _characterStarFilter);
		}
		if (!string.IsNullOrEmpty(_characterSearch))
		{
			source = source.Where((DcCharacterCard c) => c.SearchKey.Contains(_characterSearch, StringComparison.OrdinalIgnoreCase));
		}
		_filteredCharacters = (_characterSort switch
		{
			"abyss" => from c in source
				orderby c.SortAbyss descending, c.SortHeat descending
				select c, 
			"value" => from c in source
				orderby c.SortValue descending, c.SortAbyss descending
				select c, 
			"own" => from c in source
				orderby c.SortOwn descending, c.SortHeat descending
				select c, 
			"level" => from c in source
				orderby c.SortLevel descending, c.SortHeat descending
				select c, 
			"damage" => from c in source
				orderby c.SortDamage descending, c.SortHeat descending
				select c, 
			_ => from c in source
				orderby c.SortHeat descending, c.SortAbyss descending
				select c, 
		}).ToList();
		_characterShown = Math.Min(24, _filteredCharacters.Count);
		PushCharacterPage();
	}

	private void PushCharacterPage()
	{
		Characters.Clear();
		for (int i = 0; i < _characterShown; i++)
		{
			Characters.Add(_filteredCharacters[i]);
		}
		HasMoreCharacters = _characterShown < _filteredCharacters.Count;
		HasNoCharacters = _filteredCharacters.Count == 0;
		CharacterCountText = LF("DataPage_ShownCount", _characterShown, _filteredCharacters.Count);
		CharacterMoreText = LF("DataPage_ShowMore", Math.Min(24, Math.Max(0, _filteredCharacters.Count - _characterShown)));
		OnPropertyChanged("HasMoreCharacters");
		OnPropertyChanged("HasNoCharacters");
		OnPropertyChanged("CharacterCountText");
		OnPropertyChanged("CharacterMoreText");
	}

	public void SelectCharacter(DcCharacterCard? card)
	{
		SelectedCharacter = card?.Detail;
	}

	private void BuildCharacters()
	{
		_allCharacters.Clear();
		if (_roleAvg?.Result == null)
		{
			ApplyCharacterFilter();
			return;
		}
		Dictionary<string, AbyssRankEntry> dictionary = IndexRanks(_spiralLatest);
		Dictionary<string, AbyssRankEntry> dictionary2 = IndexRanks(_stygianLatest);
		Dictionary<string, AbyssTierEntry> dictionary3 = IndexTiers(_spiralLatest);
		Dictionary<string, AbyssTierEntry> dictionary4 = IndexTiers(_stygianLatest);
		Dictionary<string, RerunEntry> rerunIndex = IndexRerun();
		foreach (RoleAvgEntry item5 in _roleAvg.Result)
		{
			string role = item5.Role;
			if (!string.IsNullOrEmpty(role))
			{
				dictionary.TryGetValue(role, out var value);
				dictionary2.TryGetValue(role, out var value2);
				dictionary3.TryGetValue(role, out var value3);
				dictionary4.TryGetValue(role, out var value4);
				double valueOrDefault = (value?.UseRate).GetValueOrDefault();
				double valueOrDefault2 = (value2?.UseRate).GetValueOrDefault();
				double num = value?.OwnRate ?? (value2?.OwnRate).GetValueOrDefault();
				double num2 = valueOrDefault * num / 100.0;
				double num3 = Math.Clamp(0.4 * valueOrDefault + 0.25 * valueOrDefault2 + 0.2 * num2 + 0.15 * num, 0.0, 100.0);
				(string text, string tag) tuple = ScoreToTier(num3);
				string item = tuple.text;
				string item2 = tuple.tag;
				double num4 = valueOrDefault - num;
				int star = item5.Star ?? 5;
				(string text, string tag) tuple2 = BuildHeadline(num3, num4, num, value);
				string item3 = tuple2.text;
				string item4 = tuple2.tag;
				DcCharacterDetail detail = BuildCharacterDetail(item5, value, value2, value3 ?? value4, num3, item, item2, rerunIndex);
				_allCharacters.Add(new DcCharacterCard
				{
					Name = role,
					Ename = (item5.Ename ?? string.Empty),
					Avatar = item5.Avatar,
					Star = star,
					StarText = star + L("DataPage_StarUnit"),
					MetaScore = num3,
					MetaScoreText = num3.ToString("0", CultureInfo.InvariantCulture),
					TierText = item,
					TierTag = item2,
					LevelText = "Lv." + Fmt(item5.AvgLevel, 1),
					ConstellationText = "C" + Fmt(item5.AvgConstellation, 2),
					TalentText = $"{Fmt(item5.Ability1, 1)} / {Fmt(item5.Ability2, 1)} / {Fmt(item5.Ability3, 1)}",
					SampleText = LF("DataPage_SampleFormat", Compact(item5.RoleSum)),
					DamageText = NumText(item5.Damage),
					DamageName = (item5.DamageName ?? string.Empty),
					AbyssRateText = PctText(value?.UseRate),
					StygianRateText = PctText(value2?.UseRate),
					OwnRateText = PctText((num > 0.0) ? new double?(num) : ((double?)null)),
					TopWeapons = BuildWeaponRows(item5.Weapons, 3),
					TopArtifacts = BuildArtifactRows(item5.ArtifactSets, 3),
					HeadlineText = item3,
					HeadlineTag = item4,
					SortHeat = num3,
					SortOwn = num,
					SortAbyss = valueOrDefault,
					SortLevel = item5.AvgLevel.GetValueOrDefault(),
					SortDamage = item5.Damage.GetValueOrDefault(),
					SortValue = num4,
					SearchKey = string.Join(' ', role, item5.Ename, item5.DamageName),
					Detail = detail
				});
			}
		}
		ApplyCharacterFilter();
	}

	private static (string text, string tag) BuildHeadline(double score, double valueIndex, double ownRate, AbyssRankEntry? spiralRank)
	{
		if (score >= 78.0)
		{
			return (text: L("DataPage_HeadlineTop"), tag: "s1");
		}
		if (valueIndex >= 20.0)
		{
			return (text: L("DataPage_HeadlineValue"), tag: "up");
		}
		double? num = spiralRank?.UseRateChange;
		if (num.HasValue && num.GetValueOrDefault() >= 15.0)
		{
			return (text: L("DataPage_HeadlineRising"), tag: "up");
		}
		num = spiralRank?.UseRateChange;
		if (num.HasValue && num.GetValueOrDefault() <= -15.0)
		{
			return (text: L("DataPage_HeadlineFalling"), tag: "down");
		}
		if (ownRate >= 95.0)
		{
			return (text: L("DataPage_HeadlinePopular"), tag: "a");
		}
		return (text: string.Empty, tag: "flat");
	}

	private DcCharacterDetail BuildCharacterDetail(RoleAvgEntry entry, AbyssRankEntry? spiralRank, AbyssRankEntry? stygianRank, AbyssTierEntry? tierEntry, double score, string tierText, string tierTag, Dictionary<string, RerunEntry> rerunIndex)
	{
		string text = entry.Role ?? string.Empty;
		int num = entry.Star ?? 5;
		double? num2 = spiralRank?.OwnRate ?? stygianRank?.OwnRate;
		DcCharacterDetail dcCharacterDetail = new DcCharacterDetail
		{
			Name = text,
			Ename = (entry.Ename ?? string.Empty),
			Avatar = entry.Avatar,
			StarText = num + L("DataPage_StarUnit"),
			StarTag = ((num == 5) ? "star5" : "star4"),
			TierText = tierText,
			TierTag = tierTag,
			MetaScoreText = score.ToString("0", CultureInfo.InvariantCulture),
			SubtitleText = (string.IsNullOrEmpty(entry.DamageName) ? (entry.Ename ?? string.Empty) : (entry.Ename + " · " + entry.DamageName))
		};
		dcCharacterDetail.Metrics.Add(new DcKpiTile
		{
			Glyph = "\ue945",
			Title = L("DataPage_AbyssPick"),
			Value = PctText(spiralRank?.UseRate),
			Caption = RankClassText(spiralRank?.RankClass),
			ColorTag = "accent"
		});
		dcCharacterDetail.Metrics.Add(new DcKpiTile
		{
			Glyph = "\ue7c1",
			Title = L("DataPage_StygianPick"),
			Value = PctText(stygianRank?.UseRate),
			Caption = RankClassText(stygianRank?.RankClass),
			ColorTag = "accent"
		});
		dcCharacterDetail.Metrics.Add(new DcKpiTile
		{
			Glyph = "\ue77b",
			Title = L("DataPage_OwnRate"),
			Value = PctText(num2),
			Caption = L("DataPage_FieldShare") + " " + PctText((spiralRank?.UseRate).GetValueOrDefault() * num2.GetValueOrDefault() / 100.0),
			ColorTag = "accent"
		});
		dcCharacterDetail.Metrics.Add(new DcKpiTile
		{
			Glyph = "\ue9d2",
			Title = L("DataPage_MetricAvgLevel"),
			Value = "Lv." + Fmt(entry.AvgLevel, 1),
			Caption = L("DataPage_MetricTalent") + $" {Fmt(entry.Ability1, 1)}/{Fmt(entry.Ability2, 1)}/{Fmt(entry.Ability3, 1)}",
			ColorTag = "accent"
		});
		dcCharacterDetail.Metrics.Add(new DcKpiTile
		{
			Glyph = "\ue734",
			Title = L("DataPage_MetricAvgConst"),
			Value = "C" + Fmt(entry.AvgConstellation, 2),
			Caption = L("DataPage_ZeroConstellation") + " " + PctText(tierEntry?.C0Rate ?? entry.C0),
			ColorTag = "accent"
		});
		dcCharacterDetail.Metrics.Add(new DcKpiTile
		{
			Glyph = "\ue945",
			Title = L("DataPage_CoreDamage"),
			Value = NumText(entry.Damage),
			Caption = (entry.DamageName ?? string.Empty),
			ColorTag = "accent"
		});
		double? num3 = stygianRank?.ClearTime;
		if (num3.HasValue && num3.GetValueOrDefault() > 0.0)
		{
			dcCharacterDetail.Metrics.Add(new DcKpiTile
			{
				Glyph = "\ue916",
				Title = L("DataPage_ClearTime"),
				Value = Fmt(stygianRank.ClearTime, 1) + "s",
				Caption = L("DataPage_TabStygian"),
				ColorTag = "accent"
			});
		}
		dcCharacterDetail.Metrics.Add(new DcKpiTile
		{
			Glyph = "\ue9d9",
			Title = L("DataPage_MetricSample"),
			Value = Compact(entry.RoleSum),
			Caption = CleanVersion(_roleAvg?.Version),
			ColorTag = "accent"
		});
		dcCharacterDetail.Weapons = BuildWeaponRows(entry.Weapons, 6);
		dcCharacterDetail.Artifacts = BuildArtifactRows(entry.ArtifactSets, 6);
		double?[] array = ((tierEntry == null) ? new double?[7] { entry.C0, entry.C1, entry.C2, entry.C3, entry.C4, entry.C5, entry.C6 } : new double?[7] { tierEntry.C0Rate, tierEntry.C1Rate, tierEntry.C2Rate, tierEntry.C3Rate, tierEntry.C4Rate, tierEntry.C5Rate, tierEntry.C6Rate });
		double num4 = array.Max((double? c) => c.GetValueOrDefault());
		for (int num5 = 0; num5 < array.Length; num5++)
		{
			double valueOrDefault = array[num5].GetValueOrDefault();
			dcCharacterDetail.Constellations.Add(new DcBar
			{
				Label = "C" + num5,
				Value = valueOrDefault,
				ValueText = PctText(valueOrDefault),
				ColorTag = ((num5 == 0) ? "accent" : "muted"),
				IsHighlighted = (valueOrDefault > 0.0 && Math.Abs(valueOrDefault - num4) < 0.001)
			});
		}
		dcCharacterDetail.Teams = FindTeamsFor(entry.Avatar, text, 4);
		if (_wishStats.TryGetValue(text, out WishCharacterStat value) && value.Count > 0)
		{
			foreach (string item in value.Banners.Take(12))
			{
				dcCharacterDetail.BannerHistory.Add(new DcNamedIcon
				{
					Name = item,
					Star = num
				});
			}
			dcCharacterDetail.WishSummary = LF("DataPage_WishSummaryFormat", value.Count, value.LatestVersion, value.DaysSince?.ToString("0", CultureInfo.InvariantCulture) ?? "-", value.AverageGap?.ToString("0", CultureInfo.InvariantCulture) ?? "-");
		}
		else
		{
			dcCharacterDetail.WishSummary = L("DataPage_WishSummaryNever");
		}
		if (rerunIndex.TryGetValue(text, out RerunEntry value2))
		{
			dcCharacterDetail.RerunSummary = LF("DataPage_RerunSummaryFormat", Fmt(value2.Days, 0), Fmt(value2.AvgDays, 0), Fmt(value2.MaxGapDays, 0));
		}
		BuildCharacterInsights(dcCharacterDetail, entry, spiralRank, num2, tierEntry, rerunIndex.GetValueOrDefault(text));
		return dcCharacterDetail;
	}

	private static void BuildCharacterInsights(DcCharacterDetail detail, RoleAvgEntry entry, AbyssRankEntry? spiralRank, double? ownRateValue, AbyssTierEntry? tierEntry, RerunEntry? rerun)
	{
		string text = entry.Role ?? string.Empty;
		double valueOrDefault = (spiralRank?.UseRate).GetValueOrDefault();
		double valueOrDefault2 = ownRateValue.GetValueOrDefault();
		if (valueOrDefault >= 60.0 && valueOrDefault2 > 0.0 && valueOrDefault - valueOrDefault2 >= 15.0)
		{
			detail.Insights.Add(new DcInsight
			{
				Glyph = "\ue735",
				ColorTag = "up",
				Title = L("DataPage_InsightValueTitle"),
				Body = LF("DataPage_InsightValueBody", text, PctText(valueOrDefault), PctText(valueOrDefault2))
			});
		}
		else if (valueOrDefault2 >= 95.0 && valueOrDefault > 0.0 && valueOrDefault < 30.0)
		{
			detail.Insights.Add(new DcInsight
			{
				Glyph = "\ue7ba",
				ColorTag = "down",
				Title = L("DataPage_InsightBenchTitle"),
				Body = LF("DataPage_InsightBenchBody", text, PctText(valueOrDefault2), PctText(valueOrDefault))
			});
		}
		if (spiralRank != null)
		{
			double? useRateChange = spiralRank.UseRateChange;
			if (useRateChange.HasValue)
			{
				double valueOrDefault3 = useRateChange.GetValueOrDefault();
				if (spiralRank.UseRateOld.HasValue && Math.Abs(valueOrDefault3) >= 8.0)
				{
					detail.Insights.Add(new DcInsight
					{
						Glyph = ((valueOrDefault3 > 0.0) ? "\ue74a" : "\ue74b"),
						ColorTag = ((valueOrDefault3 > 0.0) ? "up" : "down"),
						Title = ((valueOrDefault3 > 0.0) ? L("DataPage_InsightRiseTitle") : L("DataPage_InsightFallTitle")),
						Body = LF((valueOrDefault3 > 0.0) ? "DataPage_InsightRiseBody" : "DataPage_InsightFallBody", text, PctText(spiralRank.UseRateOld), PctText(spiralRank.UseRate))
					});
				}
			}
		}
		double? value = tierEntry?.C0Rate ?? entry.C0;
		if (value.HasValue && value.GetValueOrDefault() >= 70.0)
		{
			detail.Insights.Add(new DcInsight
			{
				Glyph = "\ue73e",
				ColorTag = "up",
				Title = L("DataPage_InsightNoConstTitle"),
				Body = LF("DataPage_InsightNoConstBody", text, PctText(value))
			});
		}
		else if (value.HasValue)
		{
			double valueOrDefault4 = value.GetValueOrDefault();
			if (valueOrDefault4 > 0.0 && valueOrDefault4 < 40.0)
			{
				detail.Insights.Add(new DcInsight
				{
					Glyph = "\ue7ba",
					ColorTag = "down",
					Title = L("DataPage_InsightConstTitle"),
					Body = LF("DataPage_InsightConstBody", text, PctText(value))
				});
			}
		}
		WeaponUsageEntry weaponUsageEntry = entry.Weapons?.FirstOrDefault();
		double? rate;
		if (weaponUsageEntry != null)
		{
			rate = weaponUsageEntry.Rate;
			if (rate.HasValue && rate.GetValueOrDefault() >= 50.0)
			{
				string name = weaponUsageEntry.Name;
				if (name != null && name.Length > 0)
				{
					detail.Insights.Add(new DcInsight
					{
						Glyph = "\ue7ef",
						ColorTag = "accent",
						Title = L("DataPage_InsightWeaponTitle"),
						Body = LF("DataPage_InsightWeaponBody", name, PctText(weaponUsageEntry.Rate), text)
					});
				}
			}
		}
		ArtifactUsageEntry artifactUsageEntry = entry.ArtifactSets?.FirstOrDefault();
		if (artifactUsageEntry != null)
		{
			rate = artifactUsageEntry.Rate;
			if (rate.HasValue && rate.GetValueOrDefault() >= 50.0)
			{
				string name2 = artifactUsageEntry.Name;
				if (name2 != null && name2.Length > 0)
				{
					detail.Insights.Add(new DcInsight
					{
						Glyph = "\ue9f9",
						ColorTag = "accent",
						Title = L("DataPage_InsightArtifactTitle"),
						Body = LF("DataPage_InsightArtifactBody", name2, PctText(artifactUsageEntry.Rate))
					});
				}
			}
		}
		if (rerun == null)
		{
			return;
		}
		rate = rerun.Days;
		if (rate.HasValue)
		{
			double valueOrDefault5 = rate.GetValueOrDefault();
			double? useRateChange = rerun.AvgDays;
			if (useRateChange.HasValue && useRateChange.GetValueOrDefault() > 0.0 && valueOrDefault5 >= rerun.AvgDays.Value)
			{
				detail.Insights.Add(new DcInsight
				{
					Glyph = "\ue81c",
					ColorTag = "up",
					Title = L("DataPage_InsightOverdueTitle"),
					Body = LF("DataPage_InsightOverdueBody", text, Fmt(valueOrDefault5, 0), Fmt(rerun.AvgDays, 0))
				});
			}
		}
	}

	private static Dictionary<string, AbyssRankEntry> IndexRanks(AbyssStatsBundle? bundle)
	{
		Dictionary<string, AbyssRankEntry> dictionary = new Dictionary<string, AbyssRankEntry>(StringComparer.Ordinal);
		foreach (AbyssRankEntry item in bundle?.Ranks ?? new List<AbyssRankEntry>())
		{
			if (!string.IsNullOrEmpty(item.Name))
			{
				dictionary[item.Name] = item;
			}
		}
		return dictionary;
	}

	private static Dictionary<string, AbyssTierEntry> IndexTiers(AbyssStatsBundle? bundle)
	{
		Dictionary<string, AbyssTierEntry> dictionary = new Dictionary<string, AbyssTierEntry>(StringComparer.Ordinal);
		foreach (AbyssTierGroup item in bundle?.Tiers ?? new List<AbyssTierGroup>())
		{
			foreach (AbyssTierEntry item2 in item.List ?? new List<AbyssTierEntry>())
			{
				if (!string.IsNullOrEmpty(item2.Name))
				{
					dictionary[item2.Name] = item2;
				}
			}
		}
		return dictionary;
	}

	private Dictionary<string, RerunEntry> IndexRerun()
	{
		Dictionary<string, RerunEntry> dictionary = new Dictionary<string, RerunEntry>(StringComparer.Ordinal);
		foreach (List<RerunEntry> item in (_rerun?.Result ?? new List<List<RerunEntry>>()).Take(2))
		{
			foreach (RerunEntry item2 in item)
			{
				if (!string.IsNullOrEmpty(item2.Name))
				{
					dictionary[item2.Name] = item2;
				}
			}
		}
		return dictionary;
	}

	private List<DcTeamCard> FindTeamsFor(string? avatar, string name, int take)
	{
		List<DcTeamCard> obj = ((Spiral.AllTeams.Count > 0) ? Spiral.AllTeams : Stygian.AllTeams);
		List<DcTeamCard> list = new List<DcTeamCard>();
		foreach (DcTeamCard item in obj)
		{
			if (item.Members.Any((DcTeamMember m) => (!string.IsNullOrEmpty(avatar) && string.Equals(m.Avatar, avatar, StringComparison.OrdinalIgnoreCase)) || (!string.IsNullOrEmpty(name) && string.Equals(m.Name, name, StringComparison.Ordinal))))
			{
				list.Add(item);
				if (list.Count >= take)
				{
					break;
				}
			}
		}
		return list;
	}

	private static List<DcRateRow> BuildWeaponRows(List<WeaponUsageEntry>? source, int take)
	{
		List<DcRateRow> list = new List<DcRateRow>();
		foreach (WeaponUsageEntry item in (source ?? new List<WeaponUsageEntry>()).Take(take))
		{
			list.Add(new DcRateRow
			{
				Name = (item.Name ?? string.Empty),
				Icon = item.Avatar,
				Rate = item.Rate.GetValueOrDefault(),
				RateText = PctText(item.Rate),
				ColorTag = "accent"
			});
		}
		return list;
	}

	private static List<DcRateRow> BuildArtifactRows(List<ArtifactUsageEntry>? source, int take)
	{
		List<DcRateRow> list = new List<DcRateRow>();
		foreach (ArtifactUsageEntry item in (source ?? new List<ArtifactUsageEntry>()).Take(take))
		{
			DcRateRow obj = new DcRateRow
			{
				Name = (item.Name ?? string.Empty)
			};
			List<string> avatars = item.Avatars;
			obj.Icon = ((avatars != null && avatars.Count > 0) ? avatars[0] : null);
			obj.Rate = item.Rate.GetValueOrDefault();
			obj.RateText = PctText(item.Rate);
			obj.ColorTag = "accent";
			list.Add(obj);
		}
		return list;
	}

	public DataViewModel(GameStatsService stats, IDataCenterPdfReportService pdfReport, INotificationService notificationService)
	{
		_stats = stats;
		_pdfReport = pdfReport;
		_notificationService = notificationService;
		List<DcOption> rankSortOptions = new List<DcOption>
		{
			new DcOption
			{
				Title = L("DataPage_UsageRate"),
				Value = "use"
			},
			new DcOption
			{
				Title = L("DataPage_OwnRate"),
				Value = "own"
			},
			new DcOption
			{
				Title = L("DataPage_ChangeVsLast"),
				Value = "change"
			},
			new DcOption
			{
				Title = L("DataPage_SpeedrunTime"),
				Value = "time"
			}
		};
		Spiral = new DcAbyssSection
		{
			IsStygian = false,
			ShowClearTime = false,
			RankSortOptions = rankSortOptions
		};
		Stygian = new DcAbyssSection
		{
			IsStygian = true,
			ShowClearTime = true,
			RankSortOptions = rankSortOptions
		};
		CharacterSortOptions = new List<DcOption>
		{
			new DcOption
			{
				Title = L("DataPage_SortHeat"),
				Value = "heat"
			},
			new DcOption
			{
				Title = L("DataPage_SortAbyss"),
				Value = "abyss"
			},
			new DcOption
			{
				Title = L("DataPage_SortValue"),
				Value = "value"
			},
			new DcOption
			{
				Title = L("DataPage_SortOwn"),
				Value = "own"
			},
			new DcOption
			{
				Title = L("DataPage_SortLevel"),
				Value = "level"
			},
			new DcOption
			{
				Title = L("DataPage_SortDamage"),
				Value = "damage"
			}
		};
		StarFilterOptions = new List<DcOption>
		{
			new DcOption
			{
				Title = L("DataPage_AllRoles"),
				Value = "0"
			},
			new DcOption
			{
				Title = L("DataPage_Only5Star"),
				Value = "5"
			},
			new DcOption
			{
				Title = L("DataPage_Only4Star"),
				Value = "4"
			}
		};
		RerunGroupOptions = new List<DcOption>
		{
			new DcOption
			{
				Title = L("DataPage_RerunChar5"),
				Value = "0"
			},
			new DcOption
			{
				Title = L("DataPage_RerunChar4"),
				Value = "1"
			},
			new DcOption
			{
				Title = L("DataPage_RerunWeapon5"),
				Value = "2"
			},
			new DcOption
			{
				Title = L("DataPage_RerunWeapon4"),
				Value = "3"
			}
		};
		RerunSortOptions = new List<DcOption>
		{
			new DcOption
			{
				Title = L("DataPage_RerunSortUrgency"),
				Value = "urgency"
			},
			new DcOption
			{
				Title = L("DataPage_RerunSortDays"),
				Value = "days"
			},
			new DcOption
			{
				Title = L("DataPage_RerunSortInterval"),
				Value = "interval"
			}
		};
	}

	public void SetView(DataCenterView view)
	{
		CurrentView = view;
	}

	private void OnPropertyChanged([CallerMemberName] string? name = null)
	{
		this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}

	public async Task ExportPdfAsync(Window? owner)
	{
		if (!CanExportPdf)
		{
			return;
		}
		string path = await FilePickerService.PickSaveFileAsync(owner, new(string, string[])[1] { (L("DataPage_ExportPdfFileType"), new string[1] { ".pdf" }) }, $"FufuLauncher_DataCenter_{DateTime.Now:yyyyMMdd}", PickerLocationId.DocumentsLibrary, delegate(string error)
		{
			StatusMessage = LF("DataPage_ExportFailed", error);
		});
		if (string.IsNullOrEmpty(path))
		{
			return;
		}
		string previousStatus = StatusMessage;
		IsExporting = true;
		StatusMessage = L("DataPage_Exporting");
		try
		{
			DataCenterReportSnapshot snapshot = CreateReportSnapshot(previousStatus);
			await _pdfReport.GenerateAsync(snapshot, path);
			StatusMessage = LF("DataPage_Exported", Path.GetFileName(path));
			_notificationService.Show(L("DataPage_ExportSuccessTitle"), StatusMessage, NotificationType.Success, 4000);
		}
		catch (Exception ex)
		{
			StatusMessage = LF("DataPage_ExportFailed", ex.Message);
			_notificationService.Show(L("DataPage_ExportFailedTitle"), StatusMessage, NotificationType.Error, 6000);
		}
		finally
		{
			IsExporting = false;
			if (StatusMessage == L("DataPage_Exporting"))
			{
				StatusMessage = previousStatus;
			}
		}
	}

	private DataCenterReportSnapshot CreateReportSnapshot(string status)
	{
		return new DataCenterReportSnapshot(DateTimeOffset.Now, Assembly.GetEntryAssembly()?.GetName().Version?.ToString() ?? "-", DataSourceText, status, OverviewKpis.ToList(), OverviewInsights.ToList(), OverviewRisers.ToList(), OverviewFallers.ToList(), OverviewTopTier.ToList(), OverviewValuePicks.ToList(), OverviewBanners.ToList(), OverviewOverdue.ToList(), _allCharacters.ToList(), CreateAbyssSnapshot(Spiral), CreateAbyssSnapshot(Stygian), _allCharacterBanners.ToList(), _allWeaponBanners.ToList(), WishTopReruns.ToList(), WishTopCompanions.ToList(), ((IEnumerable<List<DcRerunCard>>)_rerunGroups).Select((Func<List<DcRerunCard>, IReadOnlyList<DcRerunCard>>)((List<DcRerunCard> group) => group.ToList())).ToList());
	}

	private static DataCenterAbyssSnapshot CreateAbyssSnapshot(DcAbyssSection section)
	{
		return new DataCenterAbyssSnapshot(section.Headline, section.LoadedVersion ?? "-", section.Tips, section.ShowClearTime, section.Kpis.ToList(), section.Tiers.ToList(), section.Ranks.ToList(), section.AllTeams.ToList(), section.Risers.ToList(), section.Fallers.ToList(), section.RestartDistribution.ToList());
	}

	private static (string text, string tag) ScoreToTier(double score)
	{
		if (!(score >= 78.0))
		{
			if (!(score >= 60.0))
			{
				if (!(score >= 42.0))
				{
					if (score >= 22.0)
					{
						return (text: "T3", tag: "b");
					}
					return (text: "T4", tag: "f");
				}
				return (text: "T2", tag: "a");
			}
			return (text: "T1", tag: "s");
		}
		return (text: "T0", tag: "s1");
	}

	private static string NormalizeTierTag(string? rankClass)
	{
		return rankClass?.ToLowerInvariant() switch
		{
			"s1" => "s1", 
			"s" => "s", 
			"a" => "a", 
			"b" => "b", 
			_ => "f", 
		};
	}

	private static string RankClassText(string? rankClass)
	{
		return rankClass?.ToLowerInvariant() switch
		{
			"s1" => "S+", 
			"s" => "S", 
			"a" => "A", 
			"b" => "B", 
			"f" => "C", 
			_ => "-", 
		};
	}

	private static string TierDescription(string? rankClass)
	{
		return rankClass?.ToLowerInvariant() switch
		{
			"s1" => L("DataPage_TierS1Desc"), 
			"s" => L("DataPage_TierSDesc"), 
			"a" => L("DataPage_TierADesc"), 
			"b" => L("DataPage_TierBDesc"), 
			_ => L("DataPage_TierCDesc"), 
		};
	}

	private static (DateTime? start, DateTime? end) ParseRange(string? range)
	{
		if (string.IsNullOrWhiteSpace(range))
		{
			return (start: null, end: null);
		}
		string[] array = range.Split('-', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
		if (array.Length == 0)
		{
			return (start: null, end: null);
		}
		return (start: ParseDate(array[0]), end: (array.Length > 1) ? ParseDate(array[1]) : ((DateTime?)null));
	}

	private static DateTime? ParseDate(string text)
	{
		string[] formats = new string[4] { "yyyy/MM/dd", "yyyy/M/d", "yyyy-MM-dd", "yyyy.MM.dd" };
		if (DateTime.TryParseExact(text.Trim(), formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var result))
		{
			return result;
		}
		if (!DateTime.TryParse(text.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.None, out var result2))
		{
			return null;
		}
		return result2;
	}

	private static string CleanVersion(string? version)
	{
		if (string.IsNullOrWhiteSpace(version))
		{
			return "-";
		}
		int num = version.IndexOfAny(new char[2] { ':', '：' });
		if (num < 0 || num >= version.Length - 1)
		{
			return version.Trim();
		}
		return version.Substring(num + 1).Trim();
	}

	private static string Fmt(double? value, int decimals)
	{
		if (!value.HasValue)
		{
			return "-";
		}
		return value.Value.ToString("F" + decimals, CultureInfo.InvariantCulture);
	}

	private static string PctText(double? value)
	{
		if (!value.HasValue)
		{
			return "-";
		}
		return value.Value.ToString("0.#", CultureInfo.InvariantCulture) + "%";
	}

	private static string SignedPct(double? value)
	{
		if (!value.HasValue)
		{
			return "-";
		}
		return ((value.Value > 0.0) ? "+" : string.Empty) + value.Value.ToString("0.#", CultureInfo.InvariantCulture) + "%";
	}

	private static string NumText(double? value)
	{
		if (!value.HasValue)
		{
			return "-";
		}
		return value.Value.ToString("N0", CultureInfo.CurrentCulture);
	}

	private static string Compact(double? value)
	{
		if (!value.HasValue)
		{
			return "-";
		}
		double value2 = value.Value;
		double num = Math.Abs(value2);
		if (!(num >= 1000000000.0))
		{
			if (!(num >= 1000000.0))
			{
				if (num >= 10000.0)
				{
					return (value2 / 1000.0).ToString("0.#", CultureInfo.InvariantCulture) + "K";
				}
				return value2.ToString("N0", CultureInfo.CurrentCulture);
			}
			return (value2 / 1000000.0).ToString("0.##", CultureInfo.InvariantCulture) + "M";
		}
		return (value2 / 1000000000.0).ToString("0.##", CultureInfo.InvariantCulture) + "B";
	}

	private static string L(string key)
	{
		return key.GetLocalized();
	}

	private static string LF(string key, params object?[] args)
	{
		string localized = key.GetLocalized();
		try
		{
			return string.Format(CultureInfo.CurrentCulture, localized, args);
		}
		catch (FormatException)
		{
			return localized;
		}
	}

	public async Task InitializeAsync()
	{
		if (!_isInitialized)
		{
			_isInitialized = true;
			await LoadAllAsync(force: false);
		}
	}

	public Task RefreshAsync()
	{
		return LoadAllAsync(force: true);
	}

	private async Task LoadAllAsync(bool force)
	{
		if (IsLoading)
		{
			return;
		}
		_cts?.Cancel();
		_cts?.Dispose();
		_cts = new CancellationTokenSource(TimeSpan.FromMinutes(2.0));
		CancellationToken token = _cts.Token;
		IsLoading = true;
		HasError = false;
		ErrorMessage = string.Empty;
		StatusMessage = L("DataPage_Loading");
		try
		{
			Task<RoleAvgResponse?> roleTask = _stats.GetRoleAveragesAsync(force, token);
			Task<AbyssStatsBundle?> spiralTask = _stats.GetSpiralAbyssAsync(null, null, force, token);
			Task<AbyssStatsBundle?> stygianTask = _stats.GetStygianAsync(null, null, force, token);
			Task<WishHistoryResponse?> wishTask = _stats.GetWishHistoryAsync(force, token);
			Task<RerunResponse?> rerunTask = _stats.GetRerunListAsync(force, token);
			await Task.WhenAll(roleTask, spiralTask, stygianTask, wishTask, rerunTask);
			if (token.IsCancellationRequested)
			{
				return;
			}
			_roleAvg = roleTask.Result ?? _roleAvg;
			_spiralLatest = spiralTask.Result ?? _spiralLatest;
			_stygianLatest = stygianTask.Result ?? _stygianLatest;
			_wish = wishTask.Result ?? _wish;
			_rerun = rerunTask.Result ?? _rerun;
			_spiralView = _spiralLatest;
			_stygianView = _stygianLatest;
			int num = new bool[5]
			{
				_roleAvg != null,
				_spiralLatest != null,
				_stygianLatest != null,
				_wish != null,
				_rerun != null
			}.Count((bool ok) => ok);
			if (num == 0)
			{
				HasError = true;
				ErrorMessage = L("DataPage_LoadFailedBody");
				StatusMessage = string.Empty;
				return;
			}
			RebuildAll();
			if (num < 5)
			{
				StatusMessage = LF("DataPage_PartialData", 5 - num);
			}
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception)
		{
			HasError = _allCharacters.Count == 0 && OverviewKpis.Count == 0;
			ErrorMessage = L("DataPage_LoadFailedBody");
		}
		finally
		{
			IsLoading = false;
		}
	}

	public async Task ChangeAbyssVersionAsync(DcAbyssSection? section, string? version)
	{
		if (section == null || IsLoading)
		{
			return;
		}
		using CancellationTokenSource cts = new CancellationTokenSource(TimeSpan.FromSeconds(40.0));
		IsLoading = true;
		try
		{
			AbyssStatsBundle abyssStatsBundle = ((!section.IsStygian) ? (await _stats.GetSpiralAbyssAsync(version, null, forceRefresh: false, cts.Token)) : (await _stats.GetStygianAsync(version, null, forceRefresh: false, cts.Token)));
			AbyssStatsBundle abyssStatsBundle2 = abyssStatsBundle;
			if (abyssStatsBundle2 != null)
			{
				if (section.IsStygian)
				{
					_stygianView = abyssStatsBundle2;
				}
				else
				{
					_spiralView = abyssStatsBundle2;
				}
				BuildAbyssSection(section, abyssStatsBundle2);
			}
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception)
		{
		}
		finally
		{
			IsLoading = false;
		}
	}

	public async Task ChangeTeamFilterAsync(DcAbyssSection? section, string? role)
	{
		if (section == null || IsLoading)
		{
			return;
		}
		using CancellationTokenSource cts = new CancellationTokenSource(TimeSpan.FromSeconds(40.0));
		IsLoading = true;
		try
		{
			AbyssStatsBundle abyssStatsBundle = ((!section.IsStygian) ? (await _stats.GetSpiralAbyssAsync(null, role, forceRefresh: false, cts.Token)) : (await _stats.GetStygianAsync(null, role, forceRefresh: false, cts.Token)));
			AbyssStatsBundle abyssStatsBundle2 = abyssStatsBundle;
			if (abyssStatsBundle2 != null)
			{
				BuildTeams(section, abyssStatsBundle2);
			}
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception)
		{
		}
		finally
		{
			IsLoading = false;
		}
	}

	private void RebuildAll()
	{
		if (_spiralView != null)
		{
			BuildAbyssSection(Spiral, _spiralView);
		}
		if (_stygianView != null)
		{
			BuildAbyssSection(Stygian, _stygianView);
		}
		_wishStats = BuildWishStats();
		BuildWish();
		BuildRerun();
		BuildCharacters();
		BuildOverview();
		OnPropertyChanged("CanExportPdf");
		List<string> list = new List<string>();
		string text = _spiralLatest?.Response.Version;
		if (text != null && text.Length > 0)
		{
			list.Add(text);
		}
		string text2 = _spiralLatest?.Response.LastUpdate;
		if (text2 != null && text2.Length > 0)
		{
			list.Add(LF("DataPage_LastUpdate", text2));
		}
		StatusMessage = string.Join(" · ", list);
		string text3 = _roleAvg?.DataFrom;
		if (text3 != null && text3.Length > 0)
		{
			DataSourceText = text3 + "  |  " + L("DataPage_DataProvidedBy");
		}
	}

	private void BuildOverview()
	{
		OverviewKpis.Clear();
		OverviewInsights.Clear();
		OverviewRisers.Clear();
		OverviewFallers.Clear();
		OverviewTopTier.Clear();
		OverviewBanners.Clear();
		OverviewValuePicks.Clear();
		OverviewOverdue.Clear();
		AbyssStatsResponse abyssStatsResponse = _spiralLatest?.Response;
		AbyssStatsResponse abyssStatsResponse2 = _stygianLatest?.Response;
		OverviewKpis.Add(new DcKpiTile
		{
			Glyph = "\ue946",
			Title = L("DataPage_KpiVersion"),
			Value = CleanVersion(abyssStatsResponse?.Version ?? _roleAvg?.Version),
			Caption = (abyssStatsResponse?.UpdateInfo ?? string.Empty),
			ColorTag = "accent"
		});
		OverviewKpis.Add(new DcKpiTile
		{
			Glyph = "\ue9d9",
			Title = L("DataPage_KpiSample"),
			Value = Compact(abyssStatsResponse?.SampleCount),
			Caption = L("DataPage_KpiStygianSample") + " " + Compact(abyssStatsResponse2?.SampleCount),
			ColorTag = "accent"
		});
		OverviewKpis.Add(new DcKpiTile
		{
			Glyph = "\ue735",
			Title = L("DataPage_KpiFullStar"),
			Value = (abyssStatsResponse?.FullStarRate ?? "-"),
			Caption = L("DataPage_KpiOnceFullStar") + " " + (abyssStatsResponse?.FullStarOnceRate ?? "-"),
			ColorTag = "up"
		});
		OverviewKpis.Add(new DcKpiTile
		{
			Glyph = "\ue895",
			Title = L("DataPage_KpiRestart"),
			Value = Fmt(abyssStatsResponse?.RestartTimesAvg, 1),
			Caption = L("DataPage_UnitTimesShort"),
			ColorTag = "accent"
		});
		OverviewKpis.Add(new DcKpiTile
		{
			Glyph = "\ue77b",
			Title = L("DataPage_KpiCharacterCount"),
			Value = (_roleAvg?.Result?.Count).GetValueOrDefault().ToString(CultureInfo.InvariantCulture),
			Caption = (_roleAvg?.LastUpdate ?? string.Empty),
			ColorTag = "accent"
		});
		OverviewKpis.Add(new DcKpiTile
		{
			Glyph = "\ue734",
			Title = L("DataPage_KpiBannerCount"),
			Value = (_wish?.Characters?.Count).GetValueOrDefault().ToString(CultureInfo.InvariantCulture),
			Caption = LF("DataPage_KpiWeaponBanner", (_wish?.Weapons?.Count).GetValueOrDefault()),
			ColorTag = "accent"
		});
		foreach (DcMoverRow riser in Spiral.Risers)
		{
			OverviewRisers.Add(riser);
		}
		foreach (DcMoverRow faller in Spiral.Fallers)
		{
			OverviewFallers.Add(faller);
		}
		HasOverviewMovers = OverviewRisers.Count > 0 || OverviewFallers.Count > 0;
		OnPropertyChanged("HasOverviewMovers");
		HashSet<string> topNames = new HashSet<string>(StringComparer.Ordinal);
		foreach (AbyssTierGroup item in (_spiralLatest?.Tiers ?? new List<AbyssTierGroup>()).Concat(_stygianLatest?.Tiers ?? new List<AbyssTierGroup>()))
		{
			if (NormalizeTierTag(item.RankClass) != "s1")
			{
				continue;
			}
			foreach (AbyssTierEntry item2 in item.List ?? new List<AbyssTierEntry>())
			{
				if (!string.IsNullOrEmpty(item2.Name))
				{
					topNames.Add(item2.Name);
				}
			}
		}
		Dictionary<string, AbyssRankEntry> dictionary = IndexRanks(_spiralLatest);
		int num = 0;
		foreach (DcCharacterCard item3 in (from c in _allCharacters
			where topNames.Contains(c.Name)
			orderby c.SortHeat descending
			select c).Take(12))
		{
			num++;
			dictionary.TryGetValue(item3.Name, out var value);
			double? num2 = value?.UseRateChange;
			bool flag = num2.HasValue && value != null && value.UseRateOld.HasValue && Math.Abs(num2.Value) > 0.05;
			OverviewTopTier.Add(new DcRankRow
			{
				Position = num,
				Name = item3.Name,
				Avatar = item3.Avatar,
				Star = item3.Star,
				UseRate = item3.SortAbyss,
				UseRateText = item3.AbyssRateText,
				OwnRateText = item3.OwnRateText,
				FieldShareText = PctText(item3.SortAbyss * item3.SortOwn / 100.0),
				ConstellationText = item3.ConstellationText,
				ClearTimeText = "-",
				HasClearTime = false,
				HasChange = flag,
				ChangeText = (flag ? SignedPct(num2) : "-"),
				ChangeGlyph = (flag ? ((num2 > 0.0) ? "\ue74a" : "\ue74b") : string.Empty),
				ChangeTag = ((!flag) ? "flat" : ((num2 > 0.0) ? "up" : "down")),
				TierText = item3.TierText,
				TierTag = item3.TierTag
			});
		}
		foreach (DcWishBanner item4 in _allCharacterBanners.Where(delegate(DcWishBanner b)
		{
			string statusTag = b.StatusTag;
			return (statusTag == "up" || statusTag == "accent") ? true : false;
		}).Take(4))
		{
			OverviewBanners.Add(item4);
		}
		foreach (DcWishBanner item5 in _allWeaponBanners.Where((DcWishBanner b) => b.StatusTag == "up").Take(2))
		{
			OverviewBanners.Add(item5);
		}
		HasOverviewBanners = OverviewBanners.Count > 0;
		OnPropertyChanged("HasOverviewBanners");
		List<DcCharacterCard> list = (from c in _allCharacters
			where c.Star == 5 && c.SortAbyss >= 30.0 && c.SortValue > 0.0
			orderby c.SortValue descending
			select c).Take(8).ToList();
		double num3 = list.Select((DcCharacterCard c) => c.SortValue).DefaultIfEmpty(1.0).Max();
		num = 0;
		foreach (DcCharacterCard item6 in list)
		{
			num++;
			OverviewValuePicks.Add(new DcCountRow
			{
				Position = num,
				Name = item6.Name,
				Icon = item6.Avatar,
				Star = item6.Star,
				CountText = item6.AbyssRateText,
				DetailText = L("DataPage_OwnRate") + " " + item6.OwnRateText,
				Ratio = ((num3 > 0.0) ? (item6.SortValue * 100.0 / num3) : 0.0)
			});
		}
		if (_rerunGroups.Count > 0)
		{
			foreach (DcRerunCard item7 in _rerunGroups[0].OrderByDescending((DcRerunCard c) => c.SortUrgency).Take(6))
			{
				OverviewOverdue.Add(item7);
			}
		}
		BuildOverviewInsights();
	}

	private void BuildOverviewInsights()
	{
		AbyssStatsResponse abyssStatsResponse = _spiralLatest?.Response;
		List<string> list = (from r in OverviewTopTier.Take(3)
			select r.Name).ToList();
		if (abyssStatsResponse != null && list.Count > 0)
		{
			OverviewInsights.Add(new DcInsight
			{
				Glyph = "\ue9d9",
				ColorTag = "accent",
				Title = L("DataPage_InsightMetaTitle"),
				Body = LF("DataPage_InsightMetaBody", CleanVersion(abyssStatsResponse.Version), abyssStatsResponse.FullStarRate ?? "-", Fmt(abyssStatsResponse.RestartTimesAvg, 1), string.Join(ListSep, list))
			});
		}
		DcMoverRow dcMoverRow = OverviewRisers.FirstOrDefault();
		if (dcMoverRow != null)
		{
			OverviewInsights.Add(new DcInsight
			{
				Glyph = "\ue74a",
				ColorTag = "up",
				Title = L("DataPage_InsightRiseTitle"),
				Body = LF("DataPage_InsightRiseBody", dcMoverRow.Name, dcMoverRow.PreviousText, dcMoverRow.CurrentText)
			});
		}
		DcMoverRow dcMoverRow2 = OverviewFallers.FirstOrDefault();
		if (dcMoverRow2 != null)
		{
			OverviewInsights.Add(new DcInsight
			{
				Glyph = "\ue74b",
				ColorTag = "down",
				Title = L("DataPage_InsightFallTitle"),
				Body = LF("DataPage_InsightFallBody", dcMoverRow2.Name, dcMoverRow2.PreviousText, dcMoverRow2.CurrentText)
			});
		}
		DcCountRow pick = OverviewValuePicks.FirstOrDefault();
		if (pick != null)
		{
			DcCharacterCard dcCharacterCard = _allCharacters.FirstOrDefault((DcCharacterCard c) => c.Name == pick.Name);
			if (dcCharacterCard != null)
			{
				OverviewInsights.Add(new DcInsight
				{
					Glyph = "\ue735",
					ColorTag = "up",
					Title = L("DataPage_InsightValueTitle"),
					Body = LF("DataPage_InsightValueBody", dcCharacterCard.Name, dcCharacterCard.AbyssRateText, dcCharacterCard.OwnRateText)
				});
			}
		}
		List<DcWishBanner> list2 = _allCharacterBanners.Where((DcWishBanner b) => b.StatusTag == "up").ToList();
		if (list2.Count > 0)
		{
			List<string> list3 = (from s in list2.SelectMany((DcWishBanner b) => b.Star5)
				select s.Name).Distinct<string>(StringComparer.Ordinal).ToList();
			List<string> list4 = new List<string>();
			foreach (string name in list3.Take(4))
			{
				DcCharacterCard dcCharacterCard2 = _allCharacters.FirstOrDefault((DcCharacterCard c) => c.Name == name);
				list4.Add((dcCharacterCard2 == null) ? name : LF("DataPage_BannerAdviceItem", name, dcCharacterCard2.TierText, dcCharacterCard2.AbyssRateText));
			}
			OverviewInsights.Add(new DcInsight
			{
				Glyph = "\ue734",
				ColorTag = "accent",
				Title = L("DataPage_InsightBannerTitle"),
				Body = LF("DataPage_InsightBannerBody", string.Join(ListSep, list3), string.Join(ClauseSep, list4))
			});
		}
		else
		{
			OverviewInsights.Add(new DcInsight
			{
				Glyph = "\ue734",
				ColorTag = "flat",
				Title = L("DataPage_InsightBannerTitle"),
				Body = L("DataPage_InsightBannerNone")
			});
		}
		DcTeamCard dcTeamCard = Spiral.AllTeams.FirstOrDefault();
		if (dcTeamCard != null)
		{
			string teamNames = dcTeamCard.TeamNames;
			if (teamNames != null && teamNames.Length > 0)
			{
				OverviewInsights.Add(new DcInsight
				{
					Glyph = "\ue77b",
					ColorTag = "accent",
					Title = L("DataPage_InsightTeamTitle"),
					Body = LF("DataPage_InsightTeamBody", dcTeamCard.TeamNames, dcTeamCard.UseRateText)
				});
			}
		}
		DcRerunCard dcRerunCard = OverviewOverdue.FirstOrDefault();
		if (dcRerunCard != null)
		{
			ObservableCollection<DcInsight> overviewInsights = OverviewInsights;
			DcInsight dcInsight = new DcInsight
			{
				Glyph = "\ue81c",
				ColorTag = "up",
				Title = L("DataPage_InsightOverdueTitle")
			};
			DcInsight dcInsight2 = dcInsight;
			object[] obj = new object[3]
			{
				dcRerunCard.Name,
				dcRerunCard.SortDays.ToString("0", CultureInfo.InvariantCulture),
				null
			};
			double sortInterval = dcRerunCard.SortInterval;
			obj[2] = ((sortInterval > 0.0 && sortInterval < double.MaxValue) ? dcRerunCard.SortInterval.ToString("0", CultureInfo.InvariantCulture) : "-");
			dcInsight2.Body = LF("DataPage_InsightOverdueBody", obj);
			overviewInsights.Add(dcInsight);
		}
	}

	public void SetRerunGroup(int group)
	{
		_rerunGroup = group;
		ApplyRerunFilter();
	}

	public void SetRerunSort(string? sort)
	{
		_rerunSort = (string.IsNullOrEmpty(sort) ? "urgency" : sort);
		ApplyRerunFilter();
	}

	public void SearchRerun(string? keyword)
	{
		_rerunSearch = keyword?.Trim() ?? string.Empty;
		ApplyRerunFilter();
	}

	private void ApplyRerunFilter()
	{
		RerunCards.Clear();
		if (_rerunGroup >= 0 && _rerunGroup < _rerunGroups.Count)
		{
			IEnumerable<DcRerunCard> source = _rerunGroups[_rerunGroup];
			if (!string.IsNullOrEmpty(_rerunSearch))
			{
				source = source.Where((DcRerunCard c) => c.Name.Contains(_rerunSearch, StringComparison.OrdinalIgnoreCase));
			}
			string rerunSort = _rerunSort;
			IOrderedEnumerable<DcRerunCard> orderedEnumerable = ((rerunSort == "days") ? (from c in source
				orderby c.SortDays descending, c.SortUrgency descending
				select c) : ((!(rerunSort == "interval")) ? (from c in source
				orderby c.SortUrgency descending, c.SortDays descending
				select c) : (from c in source
				orderby c.SortInterval, c.SortUrgency descending
				select c)));
			source = orderedEnumerable;
			foreach (DcRerunCard item in source)
			{
				RerunCards.Add(item);
			}
		}
		RerunHasNone = RerunCards.Count == 0;
		RerunCountText = LF("DataPage_UnitEntries", RerunCards.Count);
		OnPropertyChanged("RerunHasNone");
		OnPropertyChanged("RerunCountText");
	}

	private void BuildRerun()
	{
		_rerunGroups.Clear();
		foreach (List<RerunEntry> item3 in _rerun?.Result ?? new List<List<RerunEntry>>())
		{
			List<DcRerunCard> list = new List<DcRerunCard>();
			foreach (RerunEntry item4 in item3)
			{
				if (!string.IsNullOrEmpty(item4.Name))
				{
					double valueOrDefault = item4.Days.GetValueOrDefault();
					double valueOrDefault2 = item4.AvgDays.GetValueOrDefault();
					double num = ((valueOrDefault2 > 0.0) ? (valueOrDefault / valueOrDefault2) : 0.0);
					(string, string) tuple = ((num >= 1.5) ? (L("DataPage_RerunOverdue"), "overdue") : ((num >= 1.0) ? (L("DataPage_RerunDue"), "due") : ((num >= 0.7) ? (L("DataPage_RerunSoon"), "soon") : ((!(num > 0.0)) ? (L("DataPage_RerunNever"), "flat") : (L("DataPage_RerunFresh"), "fresh")))));
					(string, string) tuple2 = tuple;
					string item = tuple2.Item1;
					string item2 = tuple2.Item2;
					string forecastText = ((!(valueOrDefault2 > 0.0)) ? string.Empty : ((valueOrDefault >= valueOrDefault2) ? LF("DataPage_RerunForecastOver", (valueOrDefault - valueOrDefault2).ToString("0", CultureInfo.InvariantCulture)) : LF("DataPage_RerunForecastLeft", (valueOrDefault2 - valueOrDefault).ToString("0", CultureInfo.InvariantCulture))));
					list.Add(new DcRerunCard
					{
						Name = item4.Name,
						Avatar = item4.Avatar,
						Star = (item4.Star ?? 5),
						DaysText = Fmt(item4.Days, 0),
						DaysCaption = L("DataPage_RerunDays"),
						AvgDaysText = LF("DataPage_RerunDaysValue", Fmt(item4.AvgDays, 0)),
						UpTimesText = LF("DataPage_RerunUpTimes", item4.UpTimes.GetValueOrDefault()),
						MaxGapText = LF("DataPage_RerunMaxGap", Fmt(item4.MaxGapDays, 0), item4.MaxGapPool ?? "-"),
						MinGapText = LF("DataPage_RerunMinGap", Fmt(item4.MinGapDays, 0), item4.MinGapPool ?? "-"),
						UrgencyText = item,
						UrgencyTag = item2,
						ForecastText = forecastText,
						ProgressValue = Math.Clamp(num * 100.0, 0.0, 100.0),
						SortUrgency = num,
						SortDays = valueOrDefault,
						SortInterval = ((valueOrDefault2 > 0.0) ? valueOrDefault2 : double.MaxValue),
						History = (item4.History ?? new List<string>()).Where((string h) => !string.IsNullOrWhiteSpace(h)).ToList()
					});
				}
			}
			_rerunGroups.Add(list);
		}
		ApplyRerunFilter();
	}

	public void SetWishCategory(bool weapons)
	{
		if (_wishShowWeapons != weapons)
		{
			_wishShowWeapons = weapons;
			OnPropertyChanged("WishShowWeapons");
			OnPropertyChanged("WishShowCharacters");
			ApplyWishFilter();
		}
	}

	public void SearchWish(string? keyword)
	{
		_wishSearch = keyword?.Trim() ?? string.Empty;
		ApplyWishFilter();
	}

	public void ShowMoreWish()
	{
		_wishShown = Math.Min(_wishShown + 12, _filteredBanners.Count);
		PushWishPage();
	}

	private void ApplyWishFilter()
	{
		IEnumerable<DcWishBanner> source = (_wishShowWeapons ? _allWeaponBanners : _allCharacterBanners);
		if (!string.IsNullOrEmpty(_wishSearch))
		{
			source = source.Where((DcWishBanner b) => b.SearchKey.Contains(_wishSearch, StringComparison.OrdinalIgnoreCase));
		}
		_filteredBanners = source.ToList();
		_wishShown = Math.Min(12, _filteredBanners.Count);
		PushWishPage();
	}

	private void PushWishPage()
	{
		WishBanners.Clear();
		for (int i = 0; i < _wishShown; i++)
		{
			WishBanners.Add(_filteredBanners[i]);
		}
		WishHasMore = _wishShown < _filteredBanners.Count;
		WishHasNone = _filteredBanners.Count == 0;
		WishCountText = LF("DataPage_ShownCount", _wishShown, _filteredBanners.Count);
		WishMoreText = LF("DataPage_ShowMore", Math.Min(12, Math.Max(0, _filteredBanners.Count - _wishShown)));
		OnPropertyChanged("WishHasMore");
		OnPropertyChanged("WishHasNone");
		OnPropertyChanged("WishCountText");
		OnPropertyChanged("WishMoreText");
	}

	private Dictionary<string, WishCharacterStat> BuildWishStats()
	{
		Dictionary<string, WishCharacterStat> dictionary = new Dictionary<string, WishCharacterStat>(StringComparer.Ordinal);
		if (_wish?.Characters == null)
		{
			return dictionary;
		}
		foreach (WishBannerEntry item2 in _wish.Characters.AsEnumerable().Reverse())
		{
			DateTime? item = ParseRange(item2.Time).start;
			foreach (string item3 in item2.Star5 ?? new List<string>())
			{
				if (!string.IsNullOrWhiteSpace(item3))
				{
					if (!dictionary.TryGetValue(item3, out var value))
					{
						value = (dictionary[item3] = new WishCharacterStat());
					}
					value.Count++;
					value.Banners.Insert(0, item2.Version ?? string.Empty);
					if (item.HasValue)
					{
						value.Dates.Add(item.Value);
						value.LatestDate = item;
					}
					value.LatestVersion = item2.Version ?? value.LatestVersion;
				}
			}
		}
		DateTime today = DateTime.Today;
		foreach (WishCharacterStat value2 in dictionary.Values)
		{
			if (value2.LatestDate.HasValue)
			{
				value2.DaysSince = (today - value2.LatestDate.Value).TotalDays;
			}
			if (value2.Dates.Count >= 2)
			{
				List<DateTime> list = value2.Dates.OrderBy((DateTime d) => d).ToList();
				List<double> list2 = new List<double>();
				for (int num = 1; num < list.Count; num++)
				{
					list2.Add((list[num] - list[num - 1]).TotalDays);
				}
				value2.AverageGap = list2.Average();
			}
		}
		return dictionary;
	}

	private void BuildWish()
	{
		_allCharacterBanners.Clear();
		_allWeaponBanners.Clear();
		WishTopReruns.Clear();
		WishTopCompanions.Clear();
		if (_wish == null)
		{
			ApplyWishFilter();
			return;
		}
		Dictionary<string, string> dictionary = _wish.AvatarList ?? new Dictionary<string, string>();
		foreach (WishBannerEntry item in _wish.Characters ?? new List<WishBannerEntry>())
		{
			_allCharacterBanners.Add(ToBanner(item, dictionary));
		}
		foreach (WishBannerEntry item2 in _wish.Weapons ?? new List<WishBannerEntry>())
		{
			_allWeaponBanners.Add(ToBanner(item2, dictionary));
		}
		int num = _wishStats.Values.Select((WishCharacterStat s) => s.Count).DefaultIfEmpty(1).Max();
		int num2 = 0;
		foreach (KeyValuePair<string, WishCharacterStat> item3 in _wishStats.OrderByDescending<KeyValuePair<string, WishCharacterStat>, int>((KeyValuePair<string, WishCharacterStat> p) => p.Value.Count).ThenBy<KeyValuePair<string, WishCharacterStat>, string>((KeyValuePair<string, WishCharacterStat> p) => p.Key, StringComparer.Ordinal).Take(10))
		{
			num2++;
			WishTopReruns.Add(new DcCountRow
			{
				Position = num2,
				Name = item3.Key,
				Icon = dictionary.GetValueOrDefault(item3.Key),
				CountText = LF("DataPage_WishUpTimes", item3.Value.Count),
				DetailText = (item3.Value.DaysSince.HasValue ? LF("DataPage_WishDaysAgo", item3.Value.DaysSince.Value.ToString("0", CultureInfo.InvariantCulture)) : item3.Value.LatestVersion),
				Ratio = ((num > 0) ? ((double)item3.Value.Count * 100.0 / (double)num) : 0.0)
			});
		}
		Dictionary<string, int> dictionary2 = new Dictionary<string, int>(StringComparer.Ordinal);
		foreach (WishBannerEntry item4 in _wish.Characters ?? new List<WishBannerEntry>())
		{
			foreach (string item5 in item4.Star4 ?? new List<string>())
			{
				if (!string.IsNullOrWhiteSpace(item5))
				{
					dictionary2[item5] = dictionary2.GetValueOrDefault(item5) + 1;
				}
			}
		}
		int num3 = dictionary2.Values.DefaultIfEmpty(1).Max();
		num2 = 0;
		foreach (KeyValuePair<string, int> item6 in dictionary2.OrderByDescending((KeyValuePair<string, int> p) => p.Value).ThenBy<KeyValuePair<string, int>, string>((KeyValuePair<string, int> p) => p.Key, StringComparer.Ordinal).Take(10))
		{
			num2++;
			WishTopCompanions.Add(new DcCountRow
			{
				Position = num2,
				Name = item6.Key,
				Icon = dictionary.GetValueOrDefault(item6.Key),
				Star = 4,
				CountText = LF("DataPage_WishUpTimes", item6.Value),
				Ratio = ((num3 > 0) ? ((double)item6.Value * 100.0 / (double)num3) : 0.0)
			});
		}
		ApplyWishFilter();
	}

	private static DcWishBanner ToBanner(WishBannerEntry banner, Dictionary<string, string> icons)
	{
		(DateTime? start, DateTime? end) tuple = ParseRange(banner.Time);
		DateTime? item = tuple.start;
		DateTime? item2 = tuple.end;
		DateTime today = DateTime.Today;
		string statusText = string.Empty;
		string statusTag = "flat";
		string relativeText = string.Empty;
		if (item.HasValue && item2.HasValue)
		{
			if (today >= item.Value && today <= item2.Value)
			{
				statusText = L("DataPage_WishOngoing");
				statusTag = "up";
				relativeText = LF("DataPage_WishDaysLeft", Math.Max(0.0, (item2.Value - today).TotalDays).ToString("0", CultureInfo.InvariantCulture));
			}
			else if (item.Value > today)
			{
				statusText = L("DataPage_WishUpcoming");
				statusTag = "accent";
				relativeText = LF("DataPage_WishDaysUntil", (item.Value - today).TotalDays.ToString("0", CultureInfo.InvariantCulture));
			}
			else
			{
				relativeText = LF("DataPage_WishDaysAgo", (today - item.Value).TotalDays.ToString("0", CultureInfo.InvariantCulture));
			}
		}
		List<DcNamedIcon> list = (from n in banner.Star5 ?? new List<string>()
			where !string.IsNullOrWhiteSpace(n)
			select new DcNamedIcon
			{
				Name = n,
				Icon = icons.GetValueOrDefault(n),
				Star = 5
			}).ToList();
		List<DcNamedIcon> list2 = (from n in banner.Star4 ?? new List<string>()
			where !string.IsNullOrWhiteSpace(n)
			select new DcNamedIcon
			{
				Name = n,
				Icon = icons.GetValueOrDefault(n),
				Star = 4
			}).ToList();
		DcWishBanner dcWishBanner = new DcWishBanner();
		dcWishBanner.Avatar = banner.Avatar;
		dcWishBanner.Version = banner.Version ?? string.Empty;
		dcWishBanner.TimeText = banner.Time ?? string.Empty;
		dcWishBanner.StatusText = statusText;
		dcWishBanner.StatusTag = statusTag;
		dcWishBanner.RelativeText = relativeText;
		dcWishBanner.Star5 = list;
		dcWishBanner.Star4 = list2;
		dcWishBanner.SearchKey = string.Join(' ', new string[1] { banner.Version ?? string.Empty }.Concat(list.Select((DcNamedIcon s) => s.Name)).Concat(list2.Select((DcNamedIcon s) => s.Name)));
		return dcWishBanner;
	}
}
