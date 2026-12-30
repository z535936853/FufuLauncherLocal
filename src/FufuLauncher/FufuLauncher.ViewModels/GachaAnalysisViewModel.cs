using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Text.RegularExpressions.Generated;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Data.Entities;
using FufuLauncher.Data.Repositories;
using FufuLauncher.Helpers;
using FufuLauncher.Messages;
using FufuLauncher.Models;
using FufuLauncher.Models.UIGF;
using FufuLauncher.Services;
using Microsoft.UI.Xaml;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using Windows.Storage.Pickers;

namespace FufuLauncher.ViewModels;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Data.INotifyPropertyChanged")]
[WinRTExposedType(typeof(FufuLauncher_Models_FufuCloudUigfUidItemWinRTTypeDetails))]
public class GachaAnalysisViewModel : ObservableObject
{
	private sealed record HistoryPoolSource(GachaPoolMetadata Pool, string PoolType, IReadOnlyList<GachaLogItem> Logs);

	private sealed record HistoryPoolBuildResult(string PoolType, DateTime StartsAt, GachaHistoryPoolDisplayItem Display);

	private sealed record CharacterPoolCandidate(GachaPoolMetadata Pool, string PoolType);

	private static readonly HashSet<string> CloudSupportedUigfLangs;

	private static readonly HashSet<string> CloudValidHk4eGachaTypes;

	private static readonly HashSet<string> CloudValidHk4eUigfTypes;

	private bool _isFetchingPoolMetadata;

	private Dictionary<string, int> _charNameToIdMap;

	private Dictionary<string, int> _weaponNameToIdMap;

	private readonly string _gachaDataPath;

	private readonly MetadataRepository _metadataRepo;

	private readonly GachaService _gachaService;

	private readonly AccountManager _accountManager;

	private readonly ILocalSettingsService _localSettingsService;

	private const string LastSelectedUidKey = "GachaLastSelectedUid";

	private static readonly HttpClient _httpClient;

	private List<GachaLogItem> _cachedCharacterLogs = new List<GachaLogItem>();

	private List<GachaLogItem> _cachedWeaponLogs = new List<GachaLogItem>();

	private List<GachaLogItem> _cachedChronicledLogs = new List<GachaLogItem>();

	private List<GachaLogItem> _cachedNoviceLogs = new List<GachaLogItem>();

	private List<GachaLogItem> _cachedStandardLogs = new List<GachaLogItem>();

	private List<ScrapedMetadata> _savedMetadata = new List<ScrapedMetadata>();

	private string _currentUid = "";

	private string _uidBeforeAddNew = "";

	private int _refreshVersion;

	private bool _analysisDashboardDirty = true;

	[ObservableProperty]
	private string _gachaUrl;

	[ObservableProperty]
	private string _crawlerStatus;

	[ObservableProperty]
	[NotifyPropertyChangedFor("CanSwitchRole")]
	private bool _isFetching;

	[ObservableProperty]
	[NotifyPropertyChangedFor("CanSwitchRole")]
	private bool _isScraping;

	[ObservableProperty]
	private GachaStatistic _characterStats;

	[ObservableProperty]
	private GachaStatistic _weaponStats;

	[ObservableProperty]
	private GachaStatistic _chronicledStats;

	[ObservableProperty]
	private GachaStatistic _standardStats;

	[ObservableProperty]
	private ObservableCollection<GachaDisplayItem> _characterFiveStars = new ObservableCollection<GachaDisplayItem>();

	[ObservableProperty]
	private ObservableCollection<GachaDisplayItem> _weaponFiveStars = new ObservableCollection<GachaDisplayItem>();

	[ObservableProperty]
	private ObservableCollection<GachaDisplayItem> _chronicledFiveStars = new ObservableCollection<GachaDisplayItem>();

	[ObservableProperty]
	private ObservableCollection<GachaDisplayItem> _standardFiveStars = new ObservableCollection<GachaDisplayItem>();

	[ObservableProperty]
	private ObservableCollection<GachaDisplayItem> _characterFourStars = new ObservableCollection<GachaDisplayItem>();

	[ObservableProperty]
	private ObservableCollection<GachaDisplayItem> _weaponFourStars = new ObservableCollection<GachaDisplayItem>();

	[ObservableProperty]
	private ObservableCollection<GachaDisplayItem> _chronicledFourStars = new ObservableCollection<GachaDisplayItem>();

	[ObservableProperty]
	private ObservableCollection<GachaDisplayItem> _standardFourStars = new ObservableCollection<GachaDisplayItem>();

	[ObservableProperty]
	private ObservableCollection<ScrapedMetadata> _characterMetadataPreview = new ObservableCollection<ScrapedMetadata>();

	[ObservableProperty]
	private ObservableCollection<ScrapedMetadata> _weaponMetadataPreview = new ObservableCollection<ScrapedMetadata>();

	[ObservableProperty]
	private ObservableCollection<string> _knownUids = new ObservableCollection<string>();

	[ObservableProperty]
	private ObservableCollection<string> _uidComboItems = new ObservableCollection<string>();

	[ObservableProperty]
	private string _selectedUid = "";

	[ObservableProperty]
	private bool _isCharacterFourStarVisible;

	[ObservableProperty]
	private bool _isWeaponFourStarVisible;

	[ObservableProperty]
	private bool _isChronicledFourStarVisible;

	[ObservableProperty]
	private bool _isStandardFourStarVisible;

	[ObservableProperty]
	private bool _hasGachaData;

	[ObservableProperty]
	[NotifyPropertyChangedFor("CanSwitchRole")]
	private bool _isDataLoaded;

	[ObservableProperty]
	private bool _isOverviewSelected = true;

	[ObservableProperty]
	private bool _isHistorySelected;

	[ObservableProperty]
	private bool _isAnalysisLoading;

	[ObservableProperty]
	private bool _isAnalysisReady;

	[ObservableProperty]
	private GachaAnalysisDashboard _analysisDashboard = GachaAnalysisDashboard.Empty();

	[ObservableProperty]
	private bool _isCardViewMode;

	public Action RequestMetadataScrapeAction;

	public Action<string> OnErrorAction;

	public Func<Window> GetWindow;

	public Func<string, string, Task<bool>> OnUidMismatchAsync;

	public Func<string, string, string, Task> OnShowConfirmDialogAsync;

	public Func<string, Task> OnRequireReLoginAsync;

	private const double AnalysisColumnMaxHeight = 132.0;

	private bool _historyDirty = true;

	private int _historyPageIndex;

	private List<GachaHistoryPoolDisplayItem> _allHistoryPools = new List<GachaHistoryPoolDisplayItem>();

	private List<List<GachaHistoryPoolDisplayItem>> _historyPages = new List<List<GachaHistoryPoolDisplayItem>>();

	[ObservableProperty]
	private ObservableCollection<GachaHistoryPoolDisplayItem> _historyPools = new ObservableCollection<GachaHistoryPoolDisplayItem>();

	[ObservableProperty]
	private GachaHistoryPoolDisplayItem? _selectedHistoryPool;

	[ObservableProperty]
	private bool _isHistoryLoading;

	[ObservableProperty]
	private bool _isHistoryReady;

	[ObservableProperty]
	private bool _hideEmptyHistoryPools;

	[ObservableProperty]
	private bool _hasNewerHistoryPage;

	[ObservableProperty]
	private bool _hasOlderHistoryPage;

	[ObservableProperty]
	private string _historyPageSummary = string.Empty;

	private const string CharacterPoolType = "301";

	private static readonly string[] CharacterPoolTypes;

	private static readonly string[] StoragePoolTypes;

	private bool _archiveSelectionOverride;

	private bool _pendingRoleSwitch;

	private int _roleVersion;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand<string>? switchUidCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? addNewUserCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? preFetchMetadataCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? fetchGachaDataCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? fetchFromGameCacheCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? showNewerHistoryPageCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? showOlderHistoryPageCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand<bool>? fetchFromMiYouSheCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand<string>? exportUigfCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? importUigfCommand;

	public bool CanSwitchRole
	{
		get
		{
			if (IsDataLoaded && !IsFetching)
			{
				return !IsScraping;
			}
			return false;
		}
	}

	public bool ShowCharacterFourDivider
	{
		get
		{
			if (IsCharacterFourStarVisible)
			{
				ObservableCollection<GachaDisplayItem> characterFourStars = CharacterFourStars;
				if (characterFourStars == null)
				{
					return false;
				}
				return characterFourStars.Count > 0;
			}
			return false;
		}
	}

	public bool ShowWeaponFourDivider
	{
		get
		{
			if (IsWeaponFourStarVisible)
			{
				ObservableCollection<GachaDisplayItem> weaponFourStars = WeaponFourStars;
				if (weaponFourStars == null)
				{
					return false;
				}
				return weaponFourStars.Count > 0;
			}
			return false;
		}
	}

	public bool ShowChronicledFourDivider
	{
		get
		{
			if (IsChronicledFourStarVisible)
			{
				ObservableCollection<GachaDisplayItem> chronicledFourStars = ChronicledFourStars;
				if (chronicledFourStars == null)
				{
					return false;
				}
				return chronicledFourStars.Count > 0;
			}
			return false;
		}
	}

	public bool ShowStandardFourDivider
	{
		get
		{
			if (IsStandardFourStarVisible)
			{
				ObservableCollection<GachaDisplayItem> standardFourStars = StandardFourStars;
				if (standardFourStars == null)
				{
					return false;
				}
				return standardFourStars.Count > 0;
			}
			return false;
		}
	}

	public bool ShowCharacterNoRecords
	{
		get
		{
			GachaStatistic characterStats = CharacterStats;
			if (characterStats != null && characterStats.FiveStarCount == 0)
			{
				if (IsCharacterFourStarVisible)
				{
					ObservableCollection<GachaDisplayItem> characterFourStars = CharacterFourStars;
					if (characterFourStars == null)
					{
						return false;
					}
					return characterFourStars.Count == 0;
				}
				return true;
			}
			return false;
		}
	}

	public bool ShowWeaponNoRecords
	{
		get
		{
			GachaStatistic weaponStats = WeaponStats;
			if (weaponStats != null && weaponStats.FiveStarCount == 0)
			{
				if (IsWeaponFourStarVisible)
				{
					ObservableCollection<GachaDisplayItem> weaponFourStars = WeaponFourStars;
					if (weaponFourStars == null)
					{
						return false;
					}
					return weaponFourStars.Count == 0;
				}
				return true;
			}
			return false;
		}
	}

	public bool ShowChronicledNoRecords
	{
		get
		{
			GachaStatistic chronicledStats = ChronicledStats;
			if (chronicledStats != null && chronicledStats.FiveStarCount == 0)
			{
				if (IsChronicledFourStarVisible)
				{
					ObservableCollection<GachaDisplayItem> chronicledFourStars = ChronicledFourStars;
					if (chronicledFourStars == null)
					{
						return false;
					}
					return chronicledFourStars.Count == 0;
				}
				return true;
			}
			return false;
		}
	}

	public bool ShowStandardNoRecords
	{
		get
		{
			GachaStatistic standardStats = StandardStats;
			if (standardStats != null && standardStats.FiveStarCount == 0)
			{
				if (IsStandardFourStarVisible)
				{
					ObservableCollection<GachaDisplayItem> standardFourStars = StandardFourStars;
					if (standardFourStars == null)
					{
						return false;
					}
					return standardFourStars.Count == 0;
				}
				return true;
			}
			return false;
		}
	}

	public static string AddNewUserItem => "Gacha_AddNewUser".GetLocalized();

	public bool IsListViewMode => !IsCardViewMode;

	public bool ShowOverviewList
	{
		get
		{
			if (IsOverviewSelected)
			{
				return !IsCardViewMode;
			}
			return false;
		}
	}

	public bool ShowOverviewCards
	{
		get
		{
			if (IsOverviewSelected)
			{
				return IsCardViewMode;
			}
			return false;
		}
	}

	public bool IsAnalysisSelected
	{
		get
		{
			if (!IsOverviewSelected)
			{
				return !IsHistorySelected;
			}
			return false;
		}
	}

	public bool ShowAnalysisLoading
	{
		get
		{
			if (IsAnalysisSelected)
			{
				return IsAnalysisLoading;
			}
			return false;
		}
	}

	public bool ShowAnalysisContent
	{
		get
		{
			if (IsAnalysisSelected && IsAnalysisReady)
			{
				return !IsAnalysisLoading;
			}
			return false;
		}
	}

	public bool ShowHistoryLoading
	{
		get
		{
			if (IsHistorySelected)
			{
				return IsHistoryLoading;
			}
			return false;
		}
	}

	public bool ShowHistoryContent
	{
		get
		{
			if (IsHistorySelected && IsHistoryReady)
			{
				return SelectedHistoryPool != null;
			}
			return false;
		}
	}

	public bool ShowHistoryEmpty
	{
		get
		{
			if (IsHistorySelected && IsHistoryReady)
			{
				return HistoryPools.Count == 0;
			}
			return false;
		}
	}

	public string HistoryEmptyTitle
	{
		get
		{
			if (!HideEmptyHistoryPools)
			{
				return "GachaHistory_EmptyTitle".GetLocalized();
			}
			return "GachaHistory_EmptyFilteredTitle".GetLocalized();
		}
	}

	public string HistoryEmptyDescription
	{
		get
		{
			if (!HideEmptyHistoryPools)
			{
				return "GachaHistory_EmptyDescription".GetLocalized();
			}
			return "GachaHistory_EmptyFilteredDescription".GetLocalized();
		}
	}

	private GameRoleService RoleService => App.GetService<GameRoleService>();

	public GameRoleScope RoleSelection { get; } = new GameRoleScope();

	public bool IsUpdatingRoleList { get; private set; }

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string GachaUrl
	{
		get
		{
			return _gachaUrl;
		}
		[MemberNotNull("_gachaUrl")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_gachaUrl, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.GachaUrl);
				_gachaUrl = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.GachaUrl);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string CrawlerStatus
	{
		get
		{
			return _crawlerStatus;
		}
		[MemberNotNull("_crawlerStatus")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_crawlerStatus, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CrawlerStatus);
				_crawlerStatus = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CrawlerStatus);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsFetching
	{
		get
		{
			return _isFetching;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isFetching, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsFetching);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CanSwitchRole);
				_isFetching = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsFetching);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CanSwitchRole);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsScraping
	{
		get
		{
			return _isScraping;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isScraping, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsScraping);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CanSwitchRole);
				_isScraping = value;
				OnIsScrapingChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsScraping);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CanSwitchRole);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public GachaStatistic CharacterStats
	{
		get
		{
			return _characterStats;
		}
		[MemberNotNull("_characterStats")]
		set
		{
			if (!EqualityComparer<GachaStatistic>.Default.Equals(_characterStats, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CharacterStats);
				_characterStats = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CharacterStats);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public GachaStatistic WeaponStats
	{
		get
		{
			return _weaponStats;
		}
		[MemberNotNull("_weaponStats")]
		set
		{
			if (!EqualityComparer<GachaStatistic>.Default.Equals(_weaponStats, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.WeaponStats);
				_weaponStats = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.WeaponStats);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public GachaStatistic ChronicledStats
	{
		get
		{
			return _chronicledStats;
		}
		[MemberNotNull("_chronicledStats")]
		set
		{
			if (!EqualityComparer<GachaStatistic>.Default.Equals(_chronicledStats, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ChronicledStats);
				_chronicledStats = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ChronicledStats);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public GachaStatistic StandardStats
	{
		get
		{
			return _standardStats;
		}
		[MemberNotNull("_standardStats")]
		set
		{
			if (!EqualityComparer<GachaStatistic>.Default.Equals(_standardStats, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.StandardStats);
				_standardStats = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.StandardStats);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public ObservableCollection<GachaDisplayItem> CharacterFiveStars
	{
		get
		{
			return _characterFiveStars;
		}
		[MemberNotNull("_characterFiveStars")]
		set
		{
			if (!EqualityComparer<ObservableCollection<GachaDisplayItem>>.Default.Equals(_characterFiveStars, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CharacterFiveStars);
				_characterFiveStars = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CharacterFiveStars);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public ObservableCollection<GachaDisplayItem> WeaponFiveStars
	{
		get
		{
			return _weaponFiveStars;
		}
		[MemberNotNull("_weaponFiveStars")]
		set
		{
			if (!EqualityComparer<ObservableCollection<GachaDisplayItem>>.Default.Equals(_weaponFiveStars, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.WeaponFiveStars);
				_weaponFiveStars = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.WeaponFiveStars);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public ObservableCollection<GachaDisplayItem> ChronicledFiveStars
	{
		get
		{
			return _chronicledFiveStars;
		}
		[MemberNotNull("_chronicledFiveStars")]
		set
		{
			if (!EqualityComparer<ObservableCollection<GachaDisplayItem>>.Default.Equals(_chronicledFiveStars, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ChronicledFiveStars);
				_chronicledFiveStars = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ChronicledFiveStars);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public ObservableCollection<GachaDisplayItem> StandardFiveStars
	{
		get
		{
			return _standardFiveStars;
		}
		[MemberNotNull("_standardFiveStars")]
		set
		{
			if (!EqualityComparer<ObservableCollection<GachaDisplayItem>>.Default.Equals(_standardFiveStars, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.StandardFiveStars);
				_standardFiveStars = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.StandardFiveStars);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public ObservableCollection<GachaDisplayItem> CharacterFourStars
	{
		get
		{
			return _characterFourStars;
		}
		[MemberNotNull("_characterFourStars")]
		set
		{
			if (!EqualityComparer<ObservableCollection<GachaDisplayItem>>.Default.Equals(_characterFourStars, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CharacterFourStars);
				_characterFourStars = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CharacterFourStars);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public ObservableCollection<GachaDisplayItem> WeaponFourStars
	{
		get
		{
			return _weaponFourStars;
		}
		[MemberNotNull("_weaponFourStars")]
		set
		{
			if (!EqualityComparer<ObservableCollection<GachaDisplayItem>>.Default.Equals(_weaponFourStars, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.WeaponFourStars);
				_weaponFourStars = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.WeaponFourStars);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public ObservableCollection<GachaDisplayItem> ChronicledFourStars
	{
		get
		{
			return _chronicledFourStars;
		}
		[MemberNotNull("_chronicledFourStars")]
		set
		{
			if (!EqualityComparer<ObservableCollection<GachaDisplayItem>>.Default.Equals(_chronicledFourStars, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ChronicledFourStars);
				_chronicledFourStars = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ChronicledFourStars);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public ObservableCollection<GachaDisplayItem> StandardFourStars
	{
		get
		{
			return _standardFourStars;
		}
		[MemberNotNull("_standardFourStars")]
		set
		{
			if (!EqualityComparer<ObservableCollection<GachaDisplayItem>>.Default.Equals(_standardFourStars, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.StandardFourStars);
				_standardFourStars = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.StandardFourStars);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public ObservableCollection<ScrapedMetadata> CharacterMetadataPreview
	{
		get
		{
			return _characterMetadataPreview;
		}
		[MemberNotNull("_characterMetadataPreview")]
		set
		{
			if (!EqualityComparer<ObservableCollection<ScrapedMetadata>>.Default.Equals(_characterMetadataPreview, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CharacterMetadataPreview);
				_characterMetadataPreview = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CharacterMetadataPreview);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public ObservableCollection<ScrapedMetadata> WeaponMetadataPreview
	{
		get
		{
			return _weaponMetadataPreview;
		}
		[MemberNotNull("_weaponMetadataPreview")]
		set
		{
			if (!EqualityComparer<ObservableCollection<ScrapedMetadata>>.Default.Equals(_weaponMetadataPreview, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.WeaponMetadataPreview);
				_weaponMetadataPreview = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.WeaponMetadataPreview);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public ObservableCollection<string> KnownUids
	{
		get
		{
			return _knownUids;
		}
		[MemberNotNull("_knownUids")]
		set
		{
			if (!EqualityComparer<ObservableCollection<string>>.Default.Equals(_knownUids, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.KnownUids);
				_knownUids = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.KnownUids);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public ObservableCollection<string> UidComboItems
	{
		get
		{
			return _uidComboItems;
		}
		[MemberNotNull("_uidComboItems")]
		set
		{
			if (!EqualityComparer<ObservableCollection<string>>.Default.Equals(_uidComboItems, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.UidComboItems);
				_uidComboItems = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.UidComboItems);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string SelectedUid
	{
		get
		{
			return _selectedUid;
		}
		[MemberNotNull("_selectedUid")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_selectedUid, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SelectedUid);
				_selectedUid = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SelectedUid);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsCharacterFourStarVisible
	{
		get
		{
			return _isCharacterFourStarVisible;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isCharacterFourStarVisible, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsCharacterFourStarVisible);
				_isCharacterFourStarVisible = value;
				OnIsCharacterFourStarVisibleChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsCharacterFourStarVisible);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsWeaponFourStarVisible
	{
		get
		{
			return _isWeaponFourStarVisible;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isWeaponFourStarVisible, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsWeaponFourStarVisible);
				_isWeaponFourStarVisible = value;
				OnIsWeaponFourStarVisibleChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsWeaponFourStarVisible);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsChronicledFourStarVisible
	{
		get
		{
			return _isChronicledFourStarVisible;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isChronicledFourStarVisible, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsChronicledFourStarVisible);
				_isChronicledFourStarVisible = value;
				OnIsChronicledFourStarVisibleChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsChronicledFourStarVisible);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsStandardFourStarVisible
	{
		get
		{
			return _isStandardFourStarVisible;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isStandardFourStarVisible, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsStandardFourStarVisible);
				_isStandardFourStarVisible = value;
				OnIsStandardFourStarVisibleChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsStandardFourStarVisible);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool HasGachaData
	{
		get
		{
			return _hasGachaData;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_hasGachaData, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HasGachaData);
				_hasGachaData = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HasGachaData);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsDataLoaded
	{
		get
		{
			return _isDataLoaded;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isDataLoaded, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsDataLoaded);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CanSwitchRole);
				_isDataLoaded = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsDataLoaded);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CanSwitchRole);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsOverviewSelected
	{
		get
		{
			return _isOverviewSelected;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isOverviewSelected, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsOverviewSelected);
				_isOverviewSelected = value;
				OnIsOverviewSelectedChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsOverviewSelected);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsHistorySelected
	{
		get
		{
			return _isHistorySelected;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isHistorySelected, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsHistorySelected);
				_isHistorySelected = value;
				OnIsHistorySelectedChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsHistorySelected);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsAnalysisLoading
	{
		get
		{
			return _isAnalysisLoading;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isAnalysisLoading, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsAnalysisLoading);
				_isAnalysisLoading = value;
				OnIsAnalysisLoadingChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsAnalysisLoading);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsAnalysisReady
	{
		get
		{
			return _isAnalysisReady;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isAnalysisReady, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsAnalysisReady);
				_isAnalysisReady = value;
				OnIsAnalysisReadyChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsAnalysisReady);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public GachaAnalysisDashboard AnalysisDashboard
	{
		get
		{
			return _analysisDashboard;
		}
		[MemberNotNull("_analysisDashboard")]
		set
		{
			if (!EqualityComparer<GachaAnalysisDashboard>.Default.Equals(_analysisDashboard, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AnalysisDashboard);
				_analysisDashboard = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AnalysisDashboard);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsCardViewMode
	{
		get
		{
			return _isCardViewMode;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isCardViewMode, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsCardViewMode);
				_isCardViewMode = value;
				OnIsCardViewModeChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsCardViewMode);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public ObservableCollection<GachaHistoryPoolDisplayItem> HistoryPools
	{
		get
		{
			return _historyPools;
		}
		[MemberNotNull("_historyPools")]
		set
		{
			if (!EqualityComparer<ObservableCollection<GachaHistoryPoolDisplayItem>>.Default.Equals(_historyPools, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HistoryPools);
				_historyPools = value;
				OnHistoryPoolsChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HistoryPools);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public GachaHistoryPoolDisplayItem? SelectedHistoryPool
	{
		get
		{
			return _selectedHistoryPool;
		}
		set
		{
			if (!EqualityComparer<GachaHistoryPoolDisplayItem>.Default.Equals(_selectedHistoryPool, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SelectedHistoryPool);
				_selectedHistoryPool = value;
				OnSelectedHistoryPoolChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SelectedHistoryPool);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsHistoryLoading
	{
		get
		{
			return _isHistoryLoading;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isHistoryLoading, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsHistoryLoading);
				_isHistoryLoading = value;
				OnIsHistoryLoadingChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsHistoryLoading);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsHistoryReady
	{
		get
		{
			return _isHistoryReady;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isHistoryReady, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsHistoryReady);
				_isHistoryReady = value;
				OnIsHistoryReadyChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsHistoryReady);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool HideEmptyHistoryPools
	{
		get
		{
			return _hideEmptyHistoryPools;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_hideEmptyHistoryPools, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HideEmptyHistoryPools);
				_hideEmptyHistoryPools = value;
				OnHideEmptyHistoryPoolsChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HideEmptyHistoryPools);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool HasNewerHistoryPage
	{
		get
		{
			return _hasNewerHistoryPage;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_hasNewerHistoryPage, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HasNewerHistoryPage);
				_hasNewerHistoryPage = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HasNewerHistoryPage);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool HasOlderHistoryPage
	{
		get
		{
			return _hasOlderHistoryPage;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_hasOlderHistoryPage, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HasOlderHistoryPage);
				_hasOlderHistoryPage = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HasOlderHistoryPage);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string HistoryPageSummary
	{
		get
		{
			return _historyPageSummary;
		}
		[MemberNotNull("_historyPageSummary")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_historyPageSummary, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HistoryPageSummary);
				_historyPageSummary = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HistoryPageSummary);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand<string> SwitchUidCommand => switchUidCommand ?? (switchUidCommand = new AsyncRelayCommand<string>(SwitchUidAsync));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand AddNewUserCommand => addNewUserCommand ?? (addNewUserCommand = new AsyncRelayCommand(AddNewUserAsync));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand PreFetchMetadataCommand => preFetchMetadataCommand ?? (preFetchMetadataCommand = new RelayCommand(PreFetchMetadata));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand FetchGachaDataCommand => fetchGachaDataCommand ?? (fetchGachaDataCommand = new AsyncRelayCommand(FetchGachaDataAsync));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand FetchFromGameCacheCommand => fetchFromGameCacheCommand ?? (fetchFromGameCacheCommand = new AsyncRelayCommand(FetchFromGameCacheAsync));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand ShowNewerHistoryPageCommand => showNewerHistoryPageCommand ?? (showNewerHistoryPageCommand = new RelayCommand(ShowNewerHistoryPage));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand ShowOlderHistoryPageCommand => showOlderHistoryPageCommand ?? (showOlderHistoryPageCommand = new RelayCommand(ShowOlderHistoryPage));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand<bool> FetchFromMiYouSheCommand => fetchFromMiYouSheCommand ?? (fetchFromMiYouSheCommand = new AsyncRelayCommand<bool>(FetchFromMiYouSheAsync));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand<string> ExportUigfCommand => exportUigfCommand ?? (exportUigfCommand = new AsyncRelayCommand<string>(ExportUigfAsync));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand ImportUigfCommand => importUigfCommand ?? (importUigfCommand = new AsyncRelayCommand(ImportUigfAsync));

	[GeneratedRegex("^[0-9]{1,19}$", RegexOptions.CultureInvariant)]
	[GeneratedCode("System.Text.RegularExpressions.Generator", "8.0.14.42015")]
	private static Regex ValidRecordIdRegex()
	{
		return _003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__ValidIdRegex_7.Instance;
	}

	[GeneratedRegex("^\\d{4}-\\d{2}-\\d{2} \\d{2}:\\d{2}:\\d{2}$", RegexOptions.CultureInvariant)]
	[GeneratedCode("System.Text.RegularExpressions.Generator", "8.0.14.42015")]
	private static Regex ValidRecordTimeRegex()
	{
		return _003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__ValidTimeRegex_8.Instance;
	}

	public List<string> GetAvailableLocalUids()
	{
		if (!string.IsNullOrEmpty(_currentUid))
		{
			SaveGachaLogsToDb();
		}
		return (from u in QueryKnownUidsFromDb()
			where !string.IsNullOrWhiteSpace(u)
			select u).Distinct<string>(StringComparer.Ordinal).ToList();
	}

	public int GetLocalUidRecordCount(string uid)
	{
		if (string.IsNullOrWhiteSpace(uid))
		{
			return 0;
		}
		if (string.Equals(uid, _currentUid, StringComparison.Ordinal))
		{
			SaveGachaLogsToDb();
		}
		return _metadataRepo.GetGachaLogsByUid(uid).Count;
	}

	public string BuildStrictUigfV4Json(IReadOnlyList<string> targetUids)
	{
		if (!string.IsNullOrEmpty(_currentUid))
		{
			SaveGachaLogsToDb();
		}
		List<string> list = (from u in targetUids ?? Array.Empty<string>()
			where !string.IsNullOrWhiteSpace(u)
			select u.Trim()).Distinct<string>(StringComparer.Ordinal).Take(100).ToList();
		if (list.Count == 0)
		{
			return string.Empty;
		}
		List<object> list2 = new List<object>();
		int num = 0;
		foreach (string uid in list)
		{
			if (uid.Length > 64)
			{
				continue;
			}
			List<GachaLogEntity> gachaLogsByUid = _metadataRepo.GetGachaLogsByUid(uid);
			if (gachaLogsByUid.Count == 0)
			{
				continue;
			}
			List<GachaLogItem> list3 = gachaLogsByUid.Select((GachaLogEntity e) => new GachaLogItem
			{
				Id = e.Id,
				Uid = uid,
				GachaType = e.GachaType,
				ItemId = (e.ItemId ?? string.Empty),
				Count = (e.Count ?? "1"),
				Time = (e.Time ?? string.Empty),
				Name = (e.Name ?? string.Empty),
				Lang = (e.Lang ?? string.Empty),
				ItemType = (e.ItemType ?? string.Empty),
				RankType = (e.RankType ?? string.Empty)
			}).ToList();
			FillMissingFieldsFromMetadata(list3);
			string lang = list3.Select((GachaLogItem x) => (x.Lang ?? string.Empty).Trim().ToLowerInvariant()).FirstOrDefault((string l) => CloudSupportedUigfLangs.Contains(l)) ?? "zh-cn";
			List<object> list4 = new List<object>();
			foreach (GachaLogItem item in list3)
			{
				if (num >= 250000)
				{
					break;
				}
				string text = (item.Id ?? string.Empty).Trim();
				if (!ValidRecordIdRegex().IsMatch(text))
				{
					continue;
				}
				string text2 = NormalizeUigfTime(item.Time);
				if (text2 == null)
				{
					continue;
				}
				string text3 = (item.GachaType ?? string.Empty).Trim();
				string normalizedGachaType = GetNormalizedGachaType(text3);
				string text4 = (CloudValidHk4eGachaTypes.Contains(text3) ? text3 : (CloudValidHk4eGachaTypes.Contains(normalizedGachaType) ? normalizedGachaType : null));
				if (text4 != null)
				{
					string text5 = GameToUigfGachaType(text4);
					if (!CloudValidHk4eUigfTypes.Contains(text5))
					{
						text5 = ((text4 == "400") ? "301" : "200");
					}
					list4.Add(new
					{
						uigf_gacha_type = text5,
						gacha_type = text4,
						item_id = TruncateString(item.ItemId, 64),
						count = (string.IsNullOrWhiteSpace(item.Count) ? "1" : TruncateString(item.Count, 16)),
						time = text2,
						name = TruncateString(item.Name, 128),
						item_type = TruncateString(item.ItemType, 64),
						rank_type = TruncateString(item.RankType, 16),
						id = text
					});
					num++;
				}
			}
			if (list4.Count != 0)
			{
				list2.Add(new
				{
					uid = uid,
					timezone = ResolveDefaultTimezone(uid),
					lang = lang,
					list = list4
				});
				if (num >= 250000)
				{
					break;
				}
			}
		}
		if (list2.Count == 0)
		{
			return string.Empty;
		}
		string text6 = ((!string.IsNullOrWhiteSpace(AppVersionHelper.NumericVersion)) ? AppVersionHelper.NumericVersion : "1.0.0");
		if (text6.Length > 64)
		{
			text6 = text6.Substring(0, 64);
		}
		return JsonSerializer.Serialize(new
		{
			info = new
			{
				export_timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
				export_app = "FufuLauncher",
				export_app_version = text6,
				version = "v4.0"
			},
			hk4e = list2
		}, new JsonSerializerOptions
		{
			WriteIndented = false,
			Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
		});
	}

	public async Task<(bool Success, int ImportedAccounts, int ImportedRecords, string? DisplayUid)> ImportUigfJsonFromCloudAsync(string jsonContent)
	{
		if (string.IsNullOrWhiteSpace(jsonContent))
		{
			return (Success: false, ImportedAccounts: 0, ImportedRecords: 0, DisplayUid: null);
		}
		UIGFJson uIGFJson;
		try
		{
			uIGFJson = JsonSerializer.Deserialize<UIGFJson>(jsonContent, new JsonSerializerOptions
			{
				PropertyNameCaseInsensitive = true
			});
		}
		catch (Exception)
		{
			return (Success: false, ImportedAccounts: 0, ImportedRecords: 0, DisplayUid: null);
		}
		if (uIGFJson == null)
		{
			return (Success: false, ImportedAccounts: 0, ImportedRecords: 0, DisplayUid: null);
		}
		Dictionary<string, List<GachaLogItem>> dictionary = new Dictionary<string, List<GachaLogItem>>(StringComparer.Ordinal);
		if (uIGFJson.Hk4e != null && uIGFJson.Hk4e.Count > 0)
		{
			foreach (UIGFEntry item in uIGFJson.Hk4e)
			{
				string text = (item.Uid ?? string.Empty).Trim();
				if (string.IsNullOrWhiteSpace(text) || item.List == null || item.List.Count == 0)
				{
					continue;
				}
				if (!dictionary.TryGetValue(text, out var value))
				{
					value = (dictionary[text] = new List<GachaLogItem>());
				}
				string lang = (string.IsNullOrWhiteSpace(item.Lang) ? "zh-cn" : item.Lang);
				foreach (UIGFItem item2 in item.List)
				{
					if (!string.IsNullOrWhiteSpace(item2.Id))
					{
						value.Add(ConvertUigfItem(item2, text, lang));
					}
				}
			}
		}
		else if (uIGFJson.List != null && uIGFJson.List.Count > 0)
		{
			string text2 = (string.IsNullOrWhiteSpace(uIGFJson.Info?.Uid) ? "unknown" : uIGFJson.Info.Uid.Trim());
			string lang2 = (string.IsNullOrWhiteSpace(uIGFJson.Info?.Lang) ? "zh-cn" : uIGFJson.Info.Lang);
			List<GachaLogItem> list2 = new List<GachaLogItem>();
			foreach (UIGFItem item3 in uIGFJson.List)
			{
				if (!string.IsNullOrWhiteSpace(item3.Id))
				{
					list2.Add(ConvertUigfItem(item3, text2, lang2));
				}
			}
			if (list2.Count > 0)
			{
				dictionary[text2] = list2;
			}
		}
		List<KeyValuePair<string, List<GachaLogItem>>> validAccounts = dictionary.Where((KeyValuePair<string, List<GachaLogItem>> kv) => kv.Value.Count > 0).ToList();
		if (validAccounts.Count == 0)
		{
			return (Success: false, ImportedAccounts: 0, ImportedRecords: 0, DisplayUid: null);
		}
		if (!string.IsNullOrEmpty(_currentUid))
		{
			SaveGachaLogsToDb();
		}
		if (_savedMetadata.Count == 0)
		{
			LoadMetadataFromDb();
		}
		int totalImportedRecords = 0;
		List<string> importedUids = new List<string>(validAccounts.Count);
		await Task.Run(delegate
		{
			foreach (KeyValuePair<string, List<GachaLogItem>> item4 in validAccounts)
			{
				item4.Deconstruct(out var key, out var value2);
				string uid = key;
				List<GachaLogItem> list3 = (from g in value2.GroupBy<GachaLogItem, string>((GachaLogItem x) => x.Id, StringComparer.Ordinal)
					select g.First()).ToList();
				FillMissingFieldsFromMetadata(list3);
				List<GachaLogItem> existing = (from g in (from e in _metadataRepo.GetGachaLogsByUid(uid)
						where !string.IsNullOrWhiteSpace(e.Id)
						select e).GroupBy<GachaLogEntity, string>((GachaLogEntity e) => e.Id, StringComparer.Ordinal)
					select g.First() into entity
					select new GachaLogItem
					{
						Id = entity.Id,
						Uid = uid,
						GachaType = entity.GachaType,
						ItemId = (entity.ItemId ?? string.Empty),
						Count = (entity.Count ?? "1"),
						Time = (entity.Time ?? string.Empty),
						Name = (entity.Name ?? string.Empty),
						Lang = (entity.Lang ?? string.Empty),
						ItemType = (entity.ItemType ?? string.Empty),
						RankType = (entity.RankType ?? string.Empty)
					}).ToList();
				List<GachaLogItem> list4 = MergeLogs(existing, list3);
				List<GachaLogEntity> list5 = new List<GachaLogEntity>(list4.Count);
				AddLogItems(list5, list4);
				foreach (GachaLogEntity item5 in list5)
				{
					if (string.IsNullOrWhiteSpace(item5.Uid))
					{
						item5.Uid = uid;
					}
				}
				_metadataRepo.ReplaceGachaLogs(uid, list5);
				totalImportedRecords += list3.Count;
				importedUids.Add(uid);
			}
		});
		List<string> uids = QueryKnownUidsFromDb();
		string text3 = (_currentUid = ((!string.IsNullOrWhiteSpace(_currentUid) && importedUids.Contains<string>(_currentUid, StringComparer.Ordinal)) ? _currentUid : importedUids[0]));
		_refreshVersion++;
		LoadGachaLogsFromDb(text3);
		_localSettingsService.SaveSettingAsync("GachaLastSelectedUid", text3);
		RefreshKnownUidsUI(uids);
		SelectedUid = text3;
		if (_cachedCharacterLogs.Count + _cachedWeaponLogs.Count + _cachedChronicledLogs.Count + _cachedNoviceLogs.Count + _cachedStandardLogs.Count > 0)
		{
			RefreshUIFromCache();
			HasGachaData = true;
		}
		return (Success: true, ImportedAccounts: importedUids.Count, ImportedRecords: totalImportedRecords, DisplayUid: text3);
	}

	private static GachaLogItem ConvertUigfItem(UIGFItem rec, string uid, string lang)
	{
		return new GachaLogItem
		{
			Id = (rec.Id ?? string.Empty).Trim(),
			Uid = uid,
			GachaType = (string.IsNullOrWhiteSpace(rec.GachaType) ? (rec.UigfGachaType ?? "200") : rec.GachaType.Trim()),
			ItemId = (rec.ItemId ?? string.Empty),
			Count = (string.IsNullOrWhiteSpace(rec.Count) ? "1" : rec.Count),
			Time = (rec.Time ?? string.Empty),
			Name = (rec.Name ?? string.Empty),
			Lang = lang,
			ItemType = (rec.ItemType ?? string.Empty),
			RankType = (rec.RankType ?? string.Empty)
		};
	}

	private static string? NormalizeUigfTime(string? rawTime)
	{
		if (string.IsNullOrWhiteSpace(rawTime))
		{
			return null;
		}
		string text = rawTime.Trim();
		if (ValidRecordTimeRegex().IsMatch(text))
		{
			return text;
		}
		if (!DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out var result))
		{
			return null;
		}
		return result.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
	}

	private static int ResolveDefaultTimezone(string uid)
	{
		if (uid.StartsWith('6'))
		{
			return -5;
		}
		if (uid.StartsWith('7'))
		{
			return 1;
		}
		return 8;
	}

	private static string TruncateString(string? value, int maxLen)
	{
		if (string.IsNullOrEmpty(value))
		{
			return string.Empty;
		}
		string text = value.Trim();
		if (text.Length > maxLen)
		{
			return text.Substring(0, maxLen);
		}
		return text;
	}

	[RelayCommand]
	private async Task SwitchUidAsync(string uid)
	{
		if (!IsFetching && !IsScraping && !string.IsNullOrEmpty(uid) && !(uid == _currentUid))
		{
			AccountEntry activeAccountEntry = _accountManager.GetActiveAccountEntry();
			GameRoleInfo gameRoleInfo = activeAccountEntry?.GameRoles?.FirstOrDefault((GameRoleInfo r) => r.game_uid == uid);
			_archiveSelectionOverride = true;
			if (gameRoleInfo != null)
			{
				await RoleService.SelectAsync(activeAccountEntry.Id, gameRoleInfo, RoleSelection);
			}
			await SwitchToUidAsync(uid);
		}
	}

	[RelayCommand]
	private async Task AddNewUserAsync()
	{
		_archiveSelectionOverride = true;
		if (!string.IsNullOrEmpty(_currentUid))
		{
			SaveGachaLogsToDb();
			_uidBeforeAddNew = _currentUid;
		}
		_currentUid = "";
		_cachedCharacterLogs.Clear();
		_cachedWeaponLogs.Clear();
		_cachedChronicledLogs.Clear();
		_cachedNoviceLogs.Clear();
		_cachedStandardLogs.Clear();
		App.MainWindow.DispatcherQueue.TryEnqueue(delegate
		{
			SelectedUid = "";
			ClearCollections();
			CharacterStats = new GachaStatistic
			{
				PoolName = "Gacha_Pool_Character".GetLocalized()
			};
			WeaponStats = new GachaStatistic
			{
				PoolName = "Gacha_Pool_Weapon".GetLocalized()
			};
			ChronicledStats = new GachaStatistic
			{
				PoolName = "Gacha_Pool_Chronicled".GetLocalized()
			};
			StandardStats = new GachaStatistic
			{
				PoolName = "Gacha_Pool_Standard".GetLocalized()
			};
			InvalidateAnalysisDashboard();
			HasGachaData = false;
			CrawlerStatus = "Gacha_WaitingForData".GetLocalized();
		});
	}

	[RelayCommand]
	private void PreFetchMetadata()
	{
		if (!IsScraping)
		{
			IsScraping = true;
			CrawlerStatus = "Gacha_RefreshingMetadata".GetLocalized();
			RequestMetadataScrapeAction?.Invoke();
		}
	}

	static GachaAnalysisViewModel()
	{
		CloudSupportedUigfLangs = new HashSet<string>(StringComparer.Ordinal)
		{
			"de-de", "en-us", "es-es", "fr-fr", "id-id", "it-it", "ja-jp", "ko-kr", "pt-pt", "ru-ru",
			"th-th", "tr-tr", "vi-vn", "zh-cn", "zh-tw"
		};
		CloudValidHk4eGachaTypes = new HashSet<string>(StringComparer.Ordinal) { "100", "200", "301", "302", "400", "500" };
		CloudValidHk4eUigfTypes = new HashSet<string>(StringComparer.Ordinal) { "100", "200", "301", "302", "500" };
		_httpClient = new HttpClient(new HttpClientHandler
		{
			AutomaticDecompression = (DecompressionMethods.GZip | DecompressionMethods.Deflate)
		});
		CharacterPoolTypes = new string[2] { "301", "400" };
		string[] characterPoolTypes = CharacterPoolTypes;
		int num = 0;
		string[] array = new string[2 + characterPoolTypes.Length];
		ReadOnlySpan<string> readOnlySpan = new ReadOnlySpan<string>(characterPoolTypes);
		readOnlySpan.CopyTo(new Span<string>(array).Slice(num, readOnlySpan.Length));
		num += readOnlySpan.Length;
		array[num] = "302";
		num++;
		array[num] = "500";
		StoragePoolTypes = array;
		if (_httpClient.DefaultRequestHeaders.UserAgent.Count == 0)
		{
			_httpClient.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36");
			_httpClient.DefaultRequestHeaders.Add("Referer", "https://webstatic.mihoyo.com");
		}
	}

	public GachaAnalysisViewModel(ILocalSettingsService localSettingsService, AccountManager accountManager, MetadataRepository metadataRepo)
	{
		_localSettingsService = localSettingsService;
		_gachaDataPath = AppPaths.GachaDataFile;
		_metadataRepo = metadataRepo;
		_gachaService = new GachaService();
		_accountManager = accountManager;
		_crawlerStatus = "Gacha_WaitingForData".GetLocalized();
		_characterStats = new GachaStatistic
		{
			PoolName = "Gacha_Pool_Character".GetLocalized()
		};
		_weaponStats = new GachaStatistic
		{
			PoolName = "Gacha_Pool_Weapon".GetLocalized()
		};
		_chronicledStats = new GachaStatistic
		{
			PoolName = "Gacha_Pool_Chronicled".GetLocalized()
		};
		_standardStats = new GachaStatistic
		{
			PoolName = "Gacha_Pool_Standard".GetLocalized()
		};
	}

	public async Task ShowOverviewAsync()
	{
		IsHistorySelected = false;
		IsOverviewSelected = true;
		await Task.CompletedTask;
	}

	public async Task ShowAnalysisAsync()
	{
		IsHistorySelected = false;
		IsOverviewSelected = false;
		await EnsureAnalysisDashboardAsync();
	}

	private async Task EnsureAnalysisDashboardAsync()
	{
		if (IsAnalysisLoading || (IsAnalysisReady && !_analysisDashboardDirty))
		{
			return;
		}
		int version = _refreshVersion;
		List<GachaLogItem> charLogs = _cachedCharacterLogs.OrderBy((GachaLogItem x) => x.Id).ToList();
		List<GachaLogItem> weaponLogs = _cachedWeaponLogs.OrderBy((GachaLogItem x) => x.Id).ToList();
		List<GachaLogItem> chronicledLogs = _cachedChronicledLogs.OrderBy((GachaLogItem x) => x.Id).ToList();
		List<GachaLogItem> noviceLogs = _cachedNoviceLogs.OrderBy((GachaLogItem x) => x.Id).ToList();
		List<GachaLogItem> standardLogs = _cachedStandardLogs.OrderBy((GachaLogItem x) => x.Id).ToList();
		IsAnalysisLoading = true;
		IsAnalysisReady = false;
		AnalysisDashboard = GachaAnalysisDashboard.Empty();
		try
		{
			GachaAnalysisDashboard analysisDashboard = await Task.Run(() => BuildAnalysisDashboard(charLogs, weaponLogs, chronicledLogs, noviceLogs, standardLogs));
			if (_refreshVersion == version)
			{
				AnalysisDashboard = analysisDashboard;
				_analysisDashboardDirty = false;
				IsAnalysisReady = true;
			}
		}
		finally
		{
			IsAnalysisLoading = false;
		}
	}

	private void InvalidateAnalysisDashboard()
	{
		_analysisDashboardDirty = true;
		IsAnalysisReady = false;
		AnalysisDashboard = GachaAnalysisDashboard.Empty();
	}

	private GachaAnalysisDashboard BuildAnalysisDashboard(List<GachaLogItem> charLogs, List<GachaLogItem> weaponLogs, List<GachaLogItem> chronicledLogs, List<GachaLogItem> noviceLogs, List<GachaLogItem> standardLogs)
	{
		List<GachaLogItem> list = (from x in charLogs.Concat(weaponLogs).Concat(chronicledLogs).Concat(noviceLogs)
				.Concat(standardLogs)
			orderby x.Id
			select x).ToList();
		if (list.Count == 0)
		{
			return GachaAnalysisDashboard.Empty();
		}
		int count = list.Count;
		int num = list.Count((GachaLogItem x) => x.RankType == "5");
		int num2 = list.Count((GachaLogItem x) => x.RankType == "4");
		int num3 = count - num - num2;
		int num4 = count * 160;
		string hint = FormatRate(num, count);
		string hint2 = FormatRate(num2, count);
		List<double> list2 = CalculateFiveStarCharacterPities(charLogs, weaponLogs, chronicledLogs, noviceLogs, standardLogs);
		double num5 = ((list2.Count == 0) ? 0.0 : list2.Average());
		List<(string, string, int, DateTime, string)> list3 = (from x in BuildFiveStarTimeline(charLogs, "Gacha_Pool_Character".GetLocalized()).Concat(BuildFiveStarTimeline(weaponLogs, "Gacha_Pool_Weapon".GetLocalized())).Concat(BuildFiveStarTimeline(chronicledLogs, "Gacha_Pool_Chronicled".GetLocalized())).Concat(BuildFiveStarTimeline(noviceLogs, "Gacha_Pool_Novice".GetLocalized()))
				.Concat(BuildFiveStarTimeline(standardLogs, "Gacha_Pool_Standard".GetLocalized()))
			orderby x.Time
			select x).ToList();
		double num6 = ((list3.Count == 0) ? 0.0 : list3.Average<(string, string, int, DateTime, string)>(((string Name, string PoolName, int Pity, DateTime Time, string TimeText) x) => x.Pity));
		(string, string, int, DateTime, string) tuple = list3.OrderBy<(string, string, int, DateTime, string), int>(((string Name, string PoolName, int Pity, DateTime Time, string TimeText) x) => x.Pity).FirstOrDefault();
		(string, string, int, DateTime, string) tuple2 = list3.OrderByDescending<(string, string, int, DateTime, string), int>(((string Name, string PoolName, int Pity, DateTime Time, string TimeText) x) => x.Pity).FirstOrDefault();
		(string, int) tuple3 = new(string, int)[5]
		{
			("Gacha_Pool_Character".GetLocalized(), CalculateCurrentFiveStarPity(charLogs)),
			("Gacha_Pool_Weapon".GetLocalized(), CalculateCurrentFiveStarPity(weaponLogs)),
			("Gacha_Pool_Chronicled".GetLocalized(), CalculateCurrentFiveStarPity(chronicledLogs)),
			("Gacha_Pool_Novice".GetLocalized(), CalculateCurrentFiveStarPity(noviceLogs)),
			("Gacha_Pool_Standard".GetLocalized(), CalculateCurrentFiveStarPity(standardLogs))
		}.OrderByDescending(((string, int) x) => x.Item2).First();
		DateTime dateTime;
		List<IGrouping<string, DateTime>> list4 = (from x in list
			select (!TryParseTime(x.Time, out dateTime)) ? ((DateTime?)null) : new DateTime?(dateTime) into x
			where x.HasValue
			select x.Value into x
			group x by x.ToString("yyyy-MM") into x
			orderby x.Key
			select x).ToList();
		int count2 = list4.Count;
		double num7 = ((count2 == 0) ? 0.0 : list4.Average((IGrouping<string, DateTime> x) => x.Count()));
		IGrouping<string, DateTime> grouping = (from x in list4
			orderby x.Count() descending, x.Key descending
			select x).FirstOrDefault();
		List<IGrouping<string, GachaLogItem>> source = (from x in list
			where !string.IsNullOrWhiteSpace(x.Time)
			group x by GetNormalizedGachaType(x.GachaType) + "|" + x.Time).ToList();
		List<IGrouping<string, GachaLogItem>> list5 = source.Where((IGrouping<string, GachaLogItem> x) => x.Count() >= 10).ToList();
		List<IGrouping<string, GachaLogItem>> list6 = source.Where((IGrouping<string, GachaLogItem> x) => x.Count() == 1).ToList();
		int num8 = list5.Count((IGrouping<string, GachaLogItem> x) => x.Any((GachaLogItem i) => i.RankType == "5"));
		int num9 = list6.Count((IGrouping<string, GachaLogItem> x) => x.Any((GachaLogItem i) => i.RankType == "5"));
		GachaAnalysisDashboard gachaAnalysisDashboard = new GachaAnalysisDashboard
		{
			TenPullCount = list5.Count,
			TenPullGoldCount = num8,
			TenPullGoldRateText = FormatRate(num8, list5.Count),
			SinglePullCount = list6.Count,
			SinglePullGoldCount = num9,
			SinglePullGoldRateText = FormatRate(num9, list6.Count),
			AverageFiveStarCharacterPulls = num5,
			AverageFiveStarCharacterPullsText = ((num5 <= 0.0) ? "0" : num5.ToString("0.#")),
			AverageFiveStarCharacterPrimogems = (int)Math.Round(num5 * 160.0),
			AverageFiveStarCharacterPrimogemsText = ((num5 <= 0.0) ? "0" : ((int)Math.Round(num5 * 160.0)).ToString("N0")),
			AverageFiveStarPullsText = ((num6 <= 0.0) ? "0" : num6.ToString("0.#")),
			CurrentDeepestPityText = string.Format("Gacha_Pulls_Format".GetLocalized(), tuple3.Item2),
			CurrentDeepestPityHint = ((tuple3.Item2 <= 0) ? "Gacha_NoFiveStarPity".GetLocalized() : string.Format("Gacha_CurrentDeepest_Format".GetLocalized(), tuple3.Item1)),
			BestFiveStarPityText = ((list3.Count == 0) ? string.Format("Gacha_Pulls_Format".GetLocalized(), 0) : string.Format("Gacha_Pulls_Format".GetLocalized(), tuple.Item3)),
			BestFiveStarPityHint = ((list3.Count == 0) ? "Gacha_NoFiveStarRecords".GetLocalized() : (tuple.Item2 + " · " + tuple.Item1)),
			WorstFiveStarPityText = ((list3.Count == 0) ? string.Format("Gacha_Pulls_Format".GetLocalized(), 0) : string.Format("Gacha_Pulls_Format".GetLocalized(), tuple2.Item3)),
			WorstFiveStarPityHint = ((list3.Count == 0) ? "Gacha_NoFiveStarRecords".GetLocalized() : (tuple2.Item2 + " · " + tuple2.Item1)),
			ActiveMonthCountText = count2.ToString(),
			MonthlyAveragePullsText = ((num7 <= 0.0) ? "0" : num7.ToString("0.#")),
			BusiestMonthText = ((grouping == null) ? "Common_None".GetLocalized() : grouping.Key),
			BusiestMonthPullsText = ((grouping == null) ? string.Format("Gacha_Pulls_Format".GetLocalized(), 0) : string.Format("Gacha_Pulls_Format".GetLocalized(), grouping.Count())),
			DateRangeText = BuildDateRangeText(list)
		};
		gachaAnalysisDashboard.KpiItems = new ObservableCollection<GachaKpiItem>
		{
			new GachaKpiItem
			{
				Glyph = "\ue8ef",
				Label = "Gacha_Kpi_TotalPulls".GetLocalized(),
				Value = count.ToString(),
				Hint = string.Format("Gacha_Kpi_PrimogemsEstimate_Format".GetLocalized(), num4)
			},
			new GachaKpiItem
			{
				Glyph = "\ue8c7",
				Label = "Gacha_Kpi_PrimogemsCost".GetLocalized(),
				Value = num4.ToString("N0"),
				Hint = "Gacha_Kpi_PerPullCost".GetLocalized()
			},
			new GachaKpiItem
			{
				Glyph = "\ue735",
				Label = "Gacha_Kpi_FiveStarPulls".GetLocalized(),
				Value = num.ToString(),
				Hint = hint
			},
			new GachaKpiItem
			{
				Glyph = "\ue734",
				Label = "Gacha_Kpi_FourStarPulls".GetLocalized(),
				Value = num2.ToString(),
				Hint = hint2
			},
			new GachaKpiItem
			{
				Glyph = "\ue7c1",
				Label = "Gacha_Kpi_FiveStarCharAvg".GetLocalized(),
				Value = string.Format("Gacha_Pulls_Format".GetLocalized(), gachaAnalysisDashboard.AverageFiveStarCharacterPullsText),
				Hint = string.Format("Gacha_Kpi_PrimogemsEstimate_Format".GetLocalized(), gachaAnalysisDashboard.AverageFiveStarCharacterPrimogemsText)
			},
			new GachaKpiItem
			{
				Glyph = "\ue7c1",
				Label = "Gacha_Kpi_FiveStarAvg".GetLocalized(),
				Value = string.Format("Gacha_Pulls_Format".GetLocalized(), gachaAnalysisDashboard.AverageFiveStarPullsText),
				Hint = "Gacha_Kpi_AllPoolFiveStar".GetLocalized()
			},
			new GachaKpiItem
			{
				Glyph = "\ue8a5",
				Label = "Gacha_Kpi_DeepestPity".GetLocalized(),
				Value = gachaAnalysisDashboard.CurrentDeepestPityText,
				Hint = gachaAnalysisDashboard.CurrentDeepestPityHint
			},
			new GachaKpiItem
			{
				Glyph = "\ue74c",
				Label = "Gacha_Kpi_BestFiveStar".GetLocalized(),
				Value = gachaAnalysisDashboard.BestFiveStarPityText,
				Hint = gachaAnalysisDashboard.BestFiveStarPityHint
			},
			new GachaKpiItem
			{
				Glyph = "\ue7ba",
				Label = "Gacha_Kpi_WorstFiveStar".GetLocalized(),
				Value = gachaAnalysisDashboard.WorstFiveStarPityText,
				Hint = gachaAnalysisDashboard.WorstFiveStarPityHint
			},
			new GachaKpiItem
			{
				Glyph = "\ue787",
				Label = "Gacha_Kpi_ActiveMonths".GetLocalized(),
				Value = gachaAnalysisDashboard.ActiveMonthCountText,
				Hint = string.Format("Gacha_Kpi_MonthlyAvg_Format".GetLocalized(), gachaAnalysisDashboard.MonthlyAveragePullsText)
			}
		};
		gachaAnalysisDashboard.PoolDistribution = BuildSharePoints(new(string, double, string)[5]
		{
			("Gacha_Pool_Character".GetLocalized(), charLogs.Count, string.Format("Gacha_Pulls_Format".GetLocalized(), charLogs.Count)),
			("Gacha_Pool_Weapon".GetLocalized(), weaponLogs.Count, string.Format("Gacha_Pulls_Format".GetLocalized(), weaponLogs.Count)),
			("Gacha_Pool_Chronicled".GetLocalized(), chronicledLogs.Count, string.Format("Gacha_Pulls_Format".GetLocalized(), chronicledLogs.Count)),
			("Gacha_Pool_Novice".GetLocalized(), noviceLogs.Count, string.Format("Gacha_Pulls_Format".GetLocalized(), noviceLogs.Count)),
			("Gacha_Pool_Standard".GetLocalized(), standardLogs.Count, string.Format("Gacha_Pulls_Format".GetLocalized(), standardLogs.Count))
		});
		gachaAnalysisDashboard.PoolPieSlices = BuildPieSlices(gachaAnalysisDashboard.PoolDistribution);
		gachaAnalysisDashboard.RarityDistribution = BuildSharePoints(new(string, double, string)[3]
		{
			("Gacha_Rarity_5Star".GetLocalized(), num, string.Format("Gacha_Items_Format".GetLocalized(), num)),
			("Gacha_Rarity_4Star".GetLocalized(), num2, string.Format("Gacha_Items_Format".GetLocalized(), num2)),
			("Gacha_Rarity_3Star".GetLocalized(), num3, string.Format("Gacha_Items_Format".GetLocalized(), num3))
		});
		gachaAnalysisDashboard.RarityPieSlices = BuildPieSlices(gachaAnalysisDashboard.RarityDistribution);
		gachaAnalysisDashboard.RecentFiveStarPities = BuildRelativePoints(from x in list3.TakeLast(12)
			select ((string Name, double, string, string))(Name: x.Name, x.Pity, string.Format("Gacha_Pulls_Format".GetLocalized(), x.Pity), x.PoolName + " · " + FormatShortDate(x.TimeText)));
		gachaAnalysisDashboard.FourStarTopItems = BuildRelativePoints(from x in (from x in list
				where x.RankType == "4"
				group x by (!string.IsNullOrWhiteSpace(x.Name)) ? x.Name : "Gacha_UnknownFourStar".GetLocalized() into x
				orderby x.Count() descending, x.Key
				select x).Take(10)
			select ((string Key, double, string, string))(Key: x.Key, x.Count(), string.Format("Gacha_Times_Format".GetLocalized(), x.Count()), "Gacha_FourStarPull".GetLocalized()));
		gachaAnalysisDashboard.PityBuckets = BuildRelativePoints(from x in list3
			group x by GetPityBucket(x.Pity) into x
			select ((string Label, double, string, string Hint))(Label: x.Key.Label, x.Count(), string.Format("Gacha_Times_Format".GetLocalized(), x.Count()), Hint: x.Key.Hint) into x
			orderby GetPityBucketOrder(x.Label)
			select x);
		gachaAnalysisDashboard.MonthlyPulls = BuildRelativePoints(list4.Select((IGrouping<string, DateTime> x) => ((string Key, double, string, string))(Key: x.Key, x.Count(), string.Format("Gacha_Pulls_Format".GetLocalized(), x.Count()), "Gacha_AllRarityRecords".GetLocalized())));
		return gachaAnalysisDashboard;
	}

	private static int CalculateCurrentFiveStarPity(List<GachaLogItem> logs)
	{
		int num = 0;
		foreach (GachaLogItem item in logs.OrderBy((GachaLogItem x) => x.Id))
		{
			num++;
			if (item.RankType == "5")
			{
				num = 0;
			}
		}
		return num;
	}

	private static ObservableCollection<GachaChartPoint> BuildSharePoints(IEnumerable<(string Label, double Value, string Display)> values)
	{
		List<(string, double, string)> source = values.ToList();
		double total = source.Sum<(string, double, string)>(((string Label, double Value, string Display) x) => x.Value);
		return new ObservableCollection<GachaChartPoint>(source.Select<(string, double, string), GachaChartPoint>(delegate((string Label, double Value, string Display) x, int index)
		{
			double num = ((total <= 0.0) ? 0.0 : (x.Value * 100.0 / total));
			return new GachaChartPoint
			{
				Label = x.Label,
				Value = x.Value,
				Percentage = num,
				BarWidth = ToColumnWidth(num),
				BarHeight = ToColumnHeight(num),
				DisplayValue = ((total <= 0.0) ? x.Display : $"{x.Display} · {num:0.#}%"),
				ColorIndex = index
			};
		}));
	}

	private static ObservableCollection<GachaChartPoint> BuildRelativePoints(IEnumerable<(string Label, double Value, string Display, string SubLabel)> values)
	{
		List<(string, double, string, string)> list = values.ToList();
		double max = ((list.Count == 0) ? 0.0 : list.Max<(string, double, string, string)>(((string Label, double Value, string Display, string SubLabel) x) => x.Value));
		return new ObservableCollection<GachaChartPoint>(list.Select<(string, double, string, string), GachaChartPoint>(delegate((string Label, double Value, string Display, string SubLabel) x, int index)
		{
			double percentage = ((max <= 0.0) ? 0.0 : Math.Max(4.0, x.Value * 100.0 / max));
			return new GachaChartPoint
			{
				Label = x.Label,
				SubLabel = x.SubLabel,
				Value = x.Value,
				Percentage = percentage,
				BarWidth = ToColumnWidth(percentage),
				BarHeight = ToColumnHeight(percentage),
				DisplayValue = x.Display,
				ColorIndex = index
			};
		}));
	}

	private static double ToColumnHeight(double percentage)
	{
		if (percentage <= 0.0)
		{
			return 0.0;
		}
		return Math.Max(8.0, percentage / 100.0 * 132.0);
	}

	private static double ToColumnWidth(double percentage)
	{
		if (percentage <= 0.0)
		{
			return 14.0;
		}
		return Math.Clamp(14.0 + percentage * 0.1, 16.0, 24.0);
	}

	private static ObservableCollection<GachaPieSlice> BuildPieSlices(IEnumerable<GachaChartPoint> points)
	{
		ObservableCollection<GachaPieSlice> observableCollection = new ObservableCollection<GachaPieSlice>();
		List<GachaChartPoint> list = points.Where((GachaChartPoint x) => x.Value > 0.0).ToList();
		double num = list.Sum((GachaChartPoint x) => x.Value);
		if (num <= 0.0)
		{
			return observableCollection;
		}
		double num2 = -90.0;
		for (int num3 = 0; num3 < list.Count; num3++)
		{
			GachaChartPoint gachaChartPoint = list[num3];
			double num4 = gachaChartPoint.Value / num * 360.0;
			if (num3 == list.Count - 1)
			{
				num4 = 270.0 - num2;
			}
			observableCollection.Add(new GachaPieSlice
			{
				Label = gachaChartPoint.Label,
				DisplayValue = gachaChartPoint.DisplayValue,
				Percentage = gachaChartPoint.Percentage,
				StartAngle = num2,
				SweepAngle = num4,
				ColorIndex = gachaChartPoint.ColorIndex
			});
			num2 += num4;
		}
		return observableCollection;
	}

	private static List<double> CalculateFiveStarCharacterPities(params List<GachaLogItem>[] logLists)
	{
		List<double> list = new List<double>();
		foreach (List<GachaLogItem> source in logLists)
		{
			int num = 0;
			foreach (GachaLogItem item in source.OrderBy((GachaLogItem x) => x.Id))
			{
				num++;
				if (!(item.RankType != "5"))
				{
					bool flag = item.ItemType?.Contains("角色") ?? false;
					if (!flag)
					{
						string normalizedGachaType = GetNormalizedGachaType(item.GachaType);
						bool flag2 = ((normalizedGachaType == "100" || normalizedGachaType == "301") ? true : false);
						flag = flag2;
					}
					if (flag)
					{
						list.Add(num);
					}
					num = 0;
				}
			}
		}
		return list;
	}

	private static List<(string Name, string PoolName, int Pity, DateTime Time, string TimeText)> BuildFiveStarTimeline(List<GachaLogItem> logs, string poolName)
	{
		List<(string, string, int, DateTime, string)> list = new List<(string, string, int, DateTime, string)>();
		int num = 0;
		foreach (GachaLogItem item in logs.OrderBy((GachaLogItem x) => x.Id))
		{
			num++;
			if (!(item.RankType != "5"))
			{
				list.Add((string.IsNullOrWhiteSpace(item.Name) ? "Gacha_UnknownFiveStar".GetLocalized() : item.Name, poolName, num, TryParseTime(item.Time, out var dateTime) ? dateTime : DateTime.MinValue, item.Time ?? ""));
				num = 0;
			}
		}
		return list;
	}

	private static string BuildDateRangeText(List<GachaLogItem> logs)
	{
		DateTime dateTime;
		List<DateTime> list = (from x in logs
			select (!TryParseTime(x.Time, out dateTime)) ? ((DateTime?)null) : new DateTime?(dateTime) into x
			where x.HasValue
			select x.Value into x
			orderby x
			select x).ToList();
		if (list.Count == 0)
		{
			return "Gacha_NoDateRecords".GetLocalized();
		}
		return $"{list.First():yyyy.MM.dd} - {list.Last():yyyy.MM.dd}";
	}

	private static string FormatRate(int hit, int total)
	{
		if (total > 0)
		{
			return $"{(double)hit * 100.0 / (double)total:0.##}%";
		}
		return "0%";
	}

	private static bool TryParseTime(string time, out DateTime dateTime)
	{
		return DateTime.TryParse(time, out dateTime);
	}

	private static string FormatShortDate(string time)
	{
		if (!TryParseTime(time, out var dateTime))
		{
			return "Common_Unknown".GetLocalized();
		}
		return dateTime.ToString("MM.dd");
	}

	private static (string Label, string Hint) GetPityBucket(int pity)
	{
		if (pity <= 75)
		{
			if (pity > 30)
			{
				if (pity <= 60)
				{
					return (Label: "31-60", Hint: "Gacha_Bucket_Middle".GetLocalized());
				}
				return (Label: "61-75", Hint: "Gacha_Bucket_NearSoft".GetLocalized());
			}
			return (Label: "1-30", Hint: "Gacha_Bucket_Lucky".GetLocalized());
		}
		if (pity <= 90)
		{
			return (Label: "76-90", Hint: "Gacha_Bucket_Pity".GetLocalized());
		}
		return (Label: "90+", Hint: "Gacha_Bucket_Anomaly".GetLocalized());
	}

	private static int GetPityBucketOrder(string label)
	{
		return label switch
		{
			"1-30" => 0, 
			"31-60" => 1, 
			"61-75" => 2, 
			"76-90" => 3, 
			_ => 4, 
		};
	}

	private void ClearCollections()
	{
		CharacterFiveStars = new ObservableCollection<GachaDisplayItem>();
		CharacterFourStars = new ObservableCollection<GachaDisplayItem>();
		WeaponFiveStars = new ObservableCollection<GachaDisplayItem>();
		WeaponFourStars = new ObservableCollection<GachaDisplayItem>();
		ChronicledFiveStars = new ObservableCollection<GachaDisplayItem>();
		ChronicledFourStars = new ObservableCollection<GachaDisplayItem>();
		StandardFiveStars = new ObservableCollection<GachaDisplayItem>();
		StandardFourStars = new ObservableCollection<GachaDisplayItem>();
		InvalidateAnalysisDashboard();
		InvalidateHistory();
	}

	private ObservableCollection<GachaDisplayItem> BuildDisplayCollection(List<FiveStarRecord> records, string typeHint, List<GachaPoolMetadata> pools = null, string poolType = "")
	{
		PityStatus[] array = new PityStatus[records.Count];
		bool wasPreviousLost = false;
		for (int num = records.Count - 1; num >= 0; num--)
		{
			FiveStarRecord fiveStarRecord = records[num];
			GachaLogItem item = new GachaLogItem
			{
				Name = fiveStarRecord.Name,
				Time = fiveStarRecord.Time,
				RankType = fiveStarRecord.Rank.ToString(),
				ItemId = (fiveStarRecord.ItemId ?? "")
			};
			PityStatus pityStatus = ((pools != null) ? DeterminePityStatus(item, pools, fiveStarRecord.PityUsed, wasPreviousLost) : PityStatus.None);
			if (fiveStarRecord.Rank == 5)
			{
				wasPreviousLost = pityStatus == PityStatus.LostPity;
			}
			array[num] = pityStatus;
		}
		GachaDisplayItem[] array2 = new GachaDisplayItem[records.Count];
		for (int i = 0; i < records.Count; i++)
		{
			FiveStarRecord fiveStarRecord2 = records[i];
			array2[i] = new GachaDisplayItem
			{
				Name = fiveStarRecord2.Name,
				Count = fiveStarRecord2.PityUsed,
				Time = fiveStarRecord2.Time,
				Rank = fiveStarRecord2.Rank,
				Type = typeHint,
				PoolType = poolType,
				ImageUrl = "ms-appx:///Assets/StoreLogo.png",
				PityStatus = array[i]
			};
		}
		return new ObservableCollection<GachaDisplayItem>(array2);
	}

	private PityStatus DeterminePityStatus(GachaLogItem item, List<GachaPoolMetadata> pools, int pityCount, bool wasPreviousLost)
	{
		if (pools == null || pools.Count == 0)
		{
			return PityStatus.None;
		}
		if (!DateTime.TryParse(item.Time, out var pullTime))
		{
			return PityStatus.None;
		}
		List<GachaPoolMetadata> list = pools.Where(delegate(GachaPoolMetadata p)
		{
			if (!DateTime.TryParse(p.Start, out var result) || !DateTime.TryParse(p.End, out var result2))
			{
				return false;
			}
			return pullTime >= result && pullTime <= result2;
		}).ToList();
		if (list.Count == 0)
		{
			return PityStatus.None;
		}
		if (list.All((GachaPoolMetadata p) => p.Items == null || p.Items.Count == 0))
		{
			return PityStatus.None;
		}
		bool flag = list.Any((GachaPoolMetadata pool) => pool.Items.Any((GachaPoolItem p) => IsLogForPoolItem(item, p)));
		if (item.RankType == "5")
		{
			if (flag)
			{
				if (!wasPreviousLost)
				{
					return PityStatus.SmallPity;
				}
				return PityStatus.Guaranteed;
			}
			return PityStatus.LostPity;
		}
		if (item.RankType == "4" && flag)
		{
			return PityStatus.Up;
		}
		return PityStatus.None;
	}

	[RelayCommand]
	private async Task FetchGachaDataAsync()
	{
		if (IsFetching || IsScraping)
		{
			return;
		}
		if (string.IsNullOrWhiteSpace(GachaUrl))
		{
			CrawlerStatus = "Gacha_PleaseEnterValidUrl".GetLocalized();
			return;
		}
		IsFetching = true;
		CrawlerStatus = "Gacha_ParsingApiUrl".GetLocalized();
		try
		{
			GachaLink gachaLink = GachaUrlHelper.Parse(GachaUrl);
			if (gachaLink == null)
			{
				CrawlerStatus = "Gacha_InvalidUrlFormat".GetLocalized();
				IsFetching = false;
				return;
			}
			await FetchFromLinkAsync(gachaLink);
		}
		catch (Exception ex)
		{
			CrawlerStatus = string.Format("Common_OperationFailed_Format".GetLocalized(), ex.Message);
			IsFetching = false;
			OnErrorAction?.Invoke(CrawlerStatus);
		}
		if (!IsScraping)
		{
			IsFetching = false;
		}
		await FinishPendingRoleSwitchAsync();
	}

	[RelayCommand]
	private async Task FetchFromGameCacheAsync()
	{
		if (IsFetching || IsScraping)
		{
			return;
		}
		IsFetching = true;
		CrawlerStatus = "GachaAnalysis_CacheReading".GetLocalized();
		try
		{
			_ = 1;
			try
			{
				string gamePath = App.GetService<IGameLauncherService>().GetGamePath();
				if (string.IsNullOrWhiteSpace(gamePath))
				{
					CacheFetchFailed("GachaAnalysis_CacheMissingPath");
					return;
				}
				GachaLink gachaLink = await GachaCacheService.FindLatestLinkAsync(gamePath);
				if (gachaLink == null)
				{
					CacheFetchFailed("GachaAnalysis_CacheNoLink");
					return;
				}
				await FetchFromLinkAsync(gachaLink);
			}
			catch (DirectoryNotFoundException)
			{
				CacheFetchFailed("GachaAnalysis_CacheMissingPath");
			}
			catch (FileNotFoundException)
			{
				CacheFetchFailed("GachaAnalysis_CacheNoLink");
			}
			catch (IOException)
			{
				CacheFetchFailed("GachaAnalysis_CacheReadFailed");
			}
			catch (Exception ex4)
			{
				CrawlerStatus = string.Format("Common_OperationFailed_Format".GetLocalized(), ex4.Message);
				OnErrorAction?.Invoke(CrawlerStatus);
			}
		}
		finally
		{
			if (!IsScraping)
			{
				IsFetching = false;
			}
			await FinishPendingRoleSwitchAsync();
		}
	}

	private void CacheFetchFailed(string resourceKey)
	{
		CrawlerStatus = resourceKey.GetLocalized();
		OnErrorAction?.Invoke(CrawlerStatus);
	}

	private async Task FetchFromLinkAsync(GachaLink link, string? expectedUid = null, bool incremental = false, bool switchToSelectedRole = false)
	{
		int roleVersion = _roleVersion;
		bool useBaseline = incremental && !string.IsNullOrEmpty(expectedUid) && _currentUid == expectedUid;
		string charPoolName = "Gacha_Pool_Character".GetLocalized();
		string weaponPoolName = "Gacha_Pool_Weapon".GetLocalized();
		string chronicledPoolName = "Gacha_Pool_Chronicled".GetLocalized();
		string novicePoolName = "Gacha_Pool_Novice".GetLocalized();
		string standardPoolName = "Gacha_Pool_Standard".GetLocalized();
		CrawlerStatus = string.Format("Gacha_FetchingType_Format".GetLocalized(), charPoolName);
		List<GachaLogItem> charLogs = await _gachaService.FetchGachaLogAsync(link.ApiUrl, "301", delegate(int count)
		{
			OnProgress(charPoolName, count);
		}, useBaseline ? GetNewestLogId(_cachedCharacterLogs) : 0, requireComplete: true, link.Region, expectedUid);
		CrawlerStatus = string.Format("Gacha_PoolCountNextPool_Format".GetLocalized(), charPoolName, charLogs.Count, weaponPoolName);
		List<GachaLogItem> weaponLogs = await _gachaService.FetchGachaLogAsync(link.ApiUrl, "302", delegate(int count)
		{
			OnProgress(weaponPoolName, count);
		}, useBaseline ? GetNewestLogId(_cachedWeaponLogs) : 0, requireComplete: true, link.Region, expectedUid);
		CrawlerStatus = string.Format("Gacha_PoolCountNextPool_Format".GetLocalized(), weaponPoolName, weaponLogs.Count, chronicledPoolName);
		List<GachaLogItem> chronicledLogs = await _gachaService.FetchGachaLogAsync(link.ApiUrl, "500", delegate(int count)
		{
			OnProgress(chronicledPoolName, count);
		}, useBaseline ? GetNewestLogId(_cachedChronicledLogs) : 0, requireComplete: true, link.Region, expectedUid);
		CrawlerStatus = string.Format("Gacha_PoolCountNextPool_Format".GetLocalized(), chronicledPoolName, chronicledLogs.Count, novicePoolName);
		List<GachaLogItem> noviceLogs = await _gachaService.FetchGachaLogAsync(link.ApiUrl, "100", delegate(int count)
		{
			OnProgress(novicePoolName, count);
		}, useBaseline ? GetNewestLogId(_cachedNoviceLogs) : 0, requireComplete: true, link.Region, expectedUid);
		CrawlerStatus = string.Format("Gacha_PoolCountNextPool_Format".GetLocalized(), novicePoolName, noviceLogs.Count, standardPoolName);
		List<GachaLogItem> standardLogs = await _gachaService.FetchGachaLogAsync(link.ApiUrl, "200", delegate(int count)
		{
			OnProgress(standardPoolName, count);
		}, useBaseline ? GetNewestLogId(_cachedStandardLogs) : 0, requireComplete: true, link.Region, expectedUid);
		List<GachaLogItem> allFetched = charLogs.Concat(weaponLogs).Concat(chronicledLogs).Concat(noviceLogs)
			.Concat(standardLogs)
			.ToList();
		if (!CanApply())
		{
			CrawlerStatus = "Gacha_RoleSwitchedDiscardOld".GetLocalized();
			return;
		}
		if (allFetched.Count == 0)
		{
			if (!string.IsNullOrEmpty(expectedUid) && _currentUid == expectedUid && _cachedCharacterLogs.Count + _cachedWeaponLogs.Count + _cachedChronicledLogs.Count + _cachedNoviceLogs.Count + _cachedStandardLogs.Count > 0)
			{
				CrawlerStatus = string.Format("Gacha_NoNewRecordsKeptExisting_Format".GetLocalized(), expectedUid);
				return;
			}
			CrawlerStatus = "Gacha_NoRecordsKeptExisting".GetLocalized();
			OnErrorAction?.Invoke(CrawlerStatus);
			return;
		}
		List<string> list = allFetched.Select((GachaLogItem l) => l.Uid).Distinct().ToList();
		if (list.Count != 1)
		{
			throw new GachaFetchException("Gacha_MultiAccountMismatchError".GetLocalized(), null);
		}
		string fetchedUid = list[0];
		if (switchToSelectedRole)
		{
			if (string.IsNullOrEmpty(expectedUid) || fetchedUid != expectedUid)
			{
				throw new GachaFetchException("Gacha_RoleUidMismatchError".GetLocalized(), null);
			}
			await SwitchToUidAsync(fetchedUid);
		}
		else if (!(await HandleUidMismatchAsync(fetchedUid)))
		{
			CrawlerStatus = "Gacha_ImportCancelledExistingUnchanged".GetLocalized();
			return;
		}
		if (CanApply())
		{
			if (!switchToSelectedRole)
			{
				_archiveSelectionOverride = true;
			}
			_currentUid = fetchedUid;
			_uidBeforeAddNew = "";
			_cachedCharacterLogs = MergeLogs(_cachedCharacterLogs, charLogs);
			_cachedWeaponLogs = MergeLogs(_cachedWeaponLogs, weaponLogs);
			_cachedChronicledLogs = MergeLogs(_cachedChronicledLogs, chronicledLogs);
			_cachedNoviceLogs = MergeLogs(_cachedNoviceLogs, noviceLogs);
			_cachedStandardLogs = MergeLogs(_cachedStandardLogs, standardLogs);
			FillMissingFieldsFromMetadata(charLogs, weaponLogs, chronicledLogs, noviceLogs, standardLogs);
			CrawlerStatus = string.Format("Gacha_FetchDoneCheckingImages_Format".GetLocalized(), fetchedUid, allFetched.Count);
			HasGachaData = true;
			SaveGachaDataAsync();
			if (RequestMetadataScrapeAction != null)
			{
				IsScraping = true;
				RequestMetadataScrapeAction();
			}
			else
			{
				RefreshUIFromCache();
			}
		}
		bool CanApply()
		{
			if (roleVersion == _roleVersion)
			{
				return !_pendingRoleSwitch;
			}
			return false;
		}
		void OnProgress(string pool, int count)
		{
			App.MainWindow.DispatcherQueue.TryEnqueue(delegate
			{
				CrawlerStatus = string.Format("Gacha_FetchPoolRecordsProgress_Format".GetLocalized(), pool, count);
			});
		}
	}

	private bool FillMissingFieldsFromMetadata(params List<GachaLogItem>[] logLists)
	{
		if (_savedMetadata.Count == 0)
		{
			return false;
		}
		Dictionary<string, ScrapedMetadata> dictionary = new Dictionary<string, ScrapedMetadata>();
		Dictionary<string, ScrapedMetadata> dictionary2 = new Dictionary<string, ScrapedMetadata>();
		foreach (ScrapedMetadata savedMetadatum in _savedMetadata)
		{
			if (!string.IsNullOrEmpty(savedMetadatum.Name) && !string.IsNullOrEmpty(savedMetadatum.ItemId))
			{
				dictionary[savedMetadatum.Name] = savedMetadatum;
			}
			if (!string.IsNullOrEmpty(savedMetadatum.ItemId))
			{
				dictionary2[savedMetadatum.ItemId] = savedMetadatum;
			}
		}
		int num = 0;
		int num2 = 0;
		bool result = false;
		for (int i = 0; i < logLists.Length; i++)
		{
			foreach (GachaLogItem item in logLists[i])
			{
				if (string.IsNullOrEmpty(item.ItemId) && !string.IsNullOrEmpty(item.Name) && dictionary.TryGetValue(item.Name, out var value))
				{
					item.ItemId = value.ItemId;
					num++;
					result = true;
				}
				if (string.IsNullOrEmpty(item.Name) && !string.IsNullOrEmpty(item.ItemId) && dictionary2.TryGetValue(item.ItemId, out var value2))
				{
					item.Name = value2.Name;
					num2++;
					result = true;
				}
				if (string.IsNullOrEmpty(item.RankType) && !string.IsNullOrEmpty(item.ItemId) && dictionary2.TryGetValue(item.ItemId, out var value3) && !string.IsNullOrEmpty(value3.Rank))
				{
					item.RankType = value3.Rank;
					result = true;
				}
			}
		}
		return result;
	}

	private static long GetNewestLogId(List<GachaLogItem> logs)
	{
		if (logs == null || logs.Count == 0)
		{
			return 0L;
		}
		long num = 0L;
		foreach (GachaLogItem log in logs)
		{
			if (long.TryParse(log.Id, out var result) && result > num)
			{
				num = result;
			}
		}
		return num;
	}

	private static string GetNormalizedGachaType(string gachaType)
	{
		switch (gachaType)
		{
		case "301":
		case "400":
			return "301";
		case "302":
			return "302";
		case "200":
			return "200";
		case "100":
			return "100";
		case "500":
			return "500";
		default:
			return "200";
		}
	}

	private static string GameToUigfGachaType(string gameType)
	{
		return gameType switch
		{
			"100" => "100", 
			"200" => "200", 
			"301" => "301", 
			"302" => "302", 
			"400" => "301", 
			"500" => "500", 
			_ => gameType, 
		};
	}

	private static bool IsLogForPoolItem(GachaLogItem log, GachaPoolItem item)
	{
		if (item.ItemId <= 0 || !(log.ItemId == item.ItemId.ToString()))
		{
			if (!string.IsNullOrWhiteSpace(item.Name))
			{
				return string.Equals(log.Name, item.Name, StringComparison.Ordinal);
			}
			return false;
		}
		return true;
	}

	public async Task ShowHistoryAsync()
	{
		IsHistorySelected = true;
		IsOverviewSelected = false;
		await EnsureHistoryAsync();
	}

	private async Task EnsureHistoryAsync()
	{
		if (IsHistoryLoading || (IsHistoryReady && !_historyDirty))
		{
			return;
		}
		int version = _refreshVersion;
		List<GachaLogItem> characterLogs = _cachedCharacterLogs.ToList();
		List<GachaLogItem> weaponLogs = _cachedWeaponLogs.ToList();
		List<GachaLogItem> chronicledLogs = _cachedChronicledLogs.ToList();
		List<ScrapedMetadata> itemMetadata = _savedMetadata.ToList();
		string selectedKey = SelectedHistoryPool?.Key;
		string selectedVersion = SelectedHistoryPool?.Version;
		IsHistoryLoading = true;
		IsHistoryReady = false;
		try
		{
			List<GachaHistoryPoolDisplayItem> allHistoryPools = await Task.Run(() => BuildHistoryPools(characterLogs, weaponLogs, chronicledLogs, itemMetadata));
			if (_refreshVersion == version)
			{
				_allHistoryPools = allHistoryPools;
				ConfigureHistoryPages(selectedKey, selectedVersion);
				_historyDirty = false;
				IsHistoryReady = true;
			}
		}
		finally
		{
			IsHistoryLoading = false;
		}
	}

	private void ConfigureHistoryPages(string? selectedKey, string? selectedVersion)
	{
		IEnumerable<GachaHistoryPoolDisplayItem> enumerable;
		if (!HideEmptyHistoryPools)
		{
			IEnumerable<GachaHistoryPoolDisplayItem> allHistoryPools = _allHistoryPools;
			enumerable = allHistoryPools;
		}
		else
		{
			enumerable = _allHistoryPools.Where((GachaHistoryPoolDisplayItem pool) => pool.HasObtainedItems);
		}
		IEnumerable<GachaHistoryPoolDisplayItem> source = enumerable;
		_historyPages = (from @group in source.GroupBy<GachaHistoryPoolDisplayItem, string>((GachaHistoryPoolDisplayItem pool) => pool.Version, StringComparer.Ordinal)
			select @group.ToList()).ToList();
		int pageIndex = 0;
		if (!string.IsNullOrWhiteSpace(selectedKey))
		{
			int num = _historyPages.FindIndex((List<GachaHistoryPoolDisplayItem> page) => page.Any((GachaHistoryPoolDisplayItem pool) => pool.Key == selectedKey));
			if (num >= 0)
			{
				pageIndex = num;
			}
			else if (!string.IsNullOrWhiteSpace(selectedVersion))
			{
				int num2 = _historyPages.FindIndex((List<GachaHistoryPoolDisplayItem> page) => page.Any((GachaHistoryPoolDisplayItem pool) => pool.Version == selectedVersion));
				if (num2 >= 0)
				{
					pageIndex = num2;
				}
			}
		}
		ShowHistoryPage(pageIndex, selectedKey);
	}

	private void ShowHistoryPage(int pageIndex, string? selectedKey = null)
	{
		if (_historyPages.Count == 0)
		{
			_historyPageIndex = 0;
			HistoryPools = new ObservableCollection<GachaHistoryPoolDisplayItem>();
			SelectedHistoryPool = null;
			HasNewerHistoryPage = false;
			HasOlderHistoryPage = false;
			HistoryPageSummary = string.Empty;
			return;
		}
		_historyPageIndex = Math.Clamp(pageIndex, 0, _historyPages.Count - 1);
		List<GachaHistoryPoolDisplayItem> list = _historyPages[_historyPageIndex];
		HistoryPools = new ObservableCollection<GachaHistoryPoolDisplayItem>(list);
		SelectedHistoryPool = list.FirstOrDefault((GachaHistoryPoolDisplayItem pool) => pool.Key == selectedKey) ?? list.FirstOrDefault();
		HasNewerHistoryPage = _historyPageIndex > 0;
		HasOlderHistoryPage = _historyPageIndex < _historyPages.Count - 1;
		HistoryPageSummary = $"{list[0].Version} · {_historyPageIndex + 1} / {_historyPages.Count}";
	}

	[RelayCommand]
	private void ShowNewerHistoryPage()
	{
		if (HasNewerHistoryPage)
		{
			ShowHistoryPage(_historyPageIndex - 1);
		}
	}

	[RelayCommand]
	private void ShowOlderHistoryPage()
	{
		if (HasOlderHistoryPage)
		{
			ShowHistoryPage(_historyPageIndex + 1);
		}
	}

	private List<GachaHistoryPoolDisplayItem> BuildHistoryPools(IReadOnlyList<GachaLogItem> characterLogs, IReadOnlyList<GachaLogItem> weaponLogs, IReadOnlyList<GachaLogItem> chronicledLogs, IReadOnlyList<ScrapedMetadata> itemMetadata)
	{
		Dictionary<string, ScrapedMetadata> metadataById = (from item in itemMetadata
			where !string.IsNullOrWhiteSpace(item.ItemId)
			group item by item.ItemId).ToDictionary((IGrouping<string, ScrapedMetadata> group) => group.Key, (IGrouping<string, ScrapedMetadata> group) => group.First());
		Dictionary<string, ScrapedMetadata> metadataByName = (from item in itemMetadata
			where !string.IsNullOrWhiteSpace(item.Name)
			group item by item.Name).ToDictionary<IGrouping<string, ScrapedMetadata>, string, ScrapedMetadata>((IGrouping<string, ScrapedMetadata> group) => group.Key, (IGrouping<string, ScrapedMetadata> group) => group.First(), StringComparer.Ordinal);
		List<HistoryPoolSource> list = new List<HistoryPoolSource>();
		foreach (IGrouping<(string, string), CharacterPoolCandidate> item in from candidate in LoadCharacterPoolCandidates()
			group candidate by (Start: candidate.Pool.Start, End: candidate.Pool.End))
		{
			foreach (CharacterPoolCandidate item2 in ResolveCharacterPoolTypes(item.ToList(), characterLogs))
			{
				list.Add(new HistoryPoolSource(item2.Pool, item2.PoolType, characterLogs));
			}
		}
		list.AddRange(from pool in LoadPoolMetadataFromDb("302")
			select new HistoryPoolSource(pool, "302", weaponLogs));
		list.AddRange(from pool in LoadPoolMetadataFromDb("500")
			select new HistoryPoolSource(pool, "500", chronicledLogs));
		return (from source in list
			select TryCreateHistoryPool(source, metadataById, metadataByName) into result
			where result != null
			select (result) into result
			orderby result.StartsAt descending, GetHistoryPoolOrder(result.PoolType)
			select result.Display).ToList();
	}

	private static HistoryPoolBuildResult? TryCreateHistoryPool(HistoryPoolSource source, IReadOnlyDictionary<string, ScrapedMetadata> metadataById, IReadOnlyDictionary<string, ScrapedMetadata> metadataByName)
	{
		if (!DateTime.TryParse(source.Pool.Start, out var startsAt) || !DateTime.TryParse(source.Pool.End, out var endsAt))
		{
			return null;
		}
		List<GachaLogItem> pulls = source.Logs.Where((GachaLogItem log) => IsLogForPool(log, source.PoolType) && IsLogInPeriod(log, startsAt, endsAt)).ToList();
		List<GachaHistoryItemDisplayItem> featuredItems = (from item in source.Pool.Items.Select(delegate(GachaPoolItem item)
			{
				ScrapedMetadata scrapedMetadata = FindItemMetadata((item.ItemId > 0) ? item.ItemId.ToString() : string.Empty, item.Name, metadataById, metadataByName);
				int rank = ResolveRank(item.RankType, scrapedMetadata?.Rank);
				int pullCount = pulls.Count((GachaLogItem log) => IsLogForPoolItem(log, item));
				return new GachaHistoryItemDisplayItem
				{
					Name = item.Name,
					ImageUrl = ResolveImageUrl(scrapedMetadata?.ImgSrc),
					Rank = rank,
					PullCount = pullCount
				};
			})
			orderby item.Rank descending
			select item).ThenBy<GachaHistoryItemDisplayItem, string>((GachaHistoryItemDisplayItem item) => item.Name, StringComparer.Ordinal).ToList();
		List<GachaHistoryItemDisplayItem> source2 = (from item in pulls.GroupBy<GachaLogItem, string>((GachaLogItem log) => string.IsNullOrWhiteSpace(log.ItemId) ? ("name:" + log.Name) : ("id:" + log.ItemId), StringComparer.Ordinal).Select(delegate(IGrouping<string, GachaLogItem> @group)
			{
				GachaLogItem gachaLogItem = @group.First();
				ScrapedMetadata scrapedMetadata = FindItemMetadata(gachaLogItem.ItemId, gachaLogItem.Name, metadataById, metadataByName);
				int num = ResolveRank(gachaLogItem.RankType, scrapedMetadata?.Rank);
				if (num <= 0)
				{
					num = 3;
				}
				return new GachaHistoryItemDisplayItem
				{
					Name = ((!string.IsNullOrWhiteSpace(gachaLogItem.Name)) ? gachaLogItem.Name : (scrapedMetadata?.Name ?? gachaLogItem.ItemId)),
					ImageUrl = ResolveImageUrl(scrapedMetadata?.ImgSrc),
					Rank = num,
					PullCount = @group.Count()
				};
			})
			orderby item.PullCount descending
			select item).ThenBy<GachaHistoryItemDisplayItem, string>((GachaHistoryItemDisplayItem item) => item.Name, StringComparer.Ordinal).ToList();
		string name = ((!string.IsNullOrWhiteSpace(source.Pool.PoolName)) ? source.Pool.PoolName : BuildFallbackPoolName(source.PoolType, featuredItems));
		return new HistoryPoolBuildResult(source.PoolType, startsAt, new GachaHistoryPoolDisplayItem
		{
			Key = $"{source.PoolType}|{source.Pool.Version}|{startsAt:O}",
			Version = NormalizeHistoryVersion(source.Pool.Version),
			Name = name,
			Period = string.Format("GachaHistory_PeriodFormat".GetLocalized(), startsAt, endsAt),
			TotalPulls = string.Format("GachaHistory_TotalPullsFormat".GetLocalized(), pulls.Count),
			BannerImageUrl = ResolveImageUrl(source.Pool.BannerImageUrl),
			FeaturedItems = featuredItems,
			FiveStarItems = source2.Where((GachaHistoryItemDisplayItem item) => item.Rank == 5).ToList(),
			FourStarItems = source2.Where((GachaHistoryItemDisplayItem item) => item.Rank == 4).ToList(),
			ThreeStarItems = source2.Where((GachaHistoryItemDisplayItem item) => item.Rank <= 3).ToList()
		});
	}

	private static ScrapedMetadata? FindItemMetadata(string itemId, string itemName, IReadOnlyDictionary<string, ScrapedMetadata> metadataById, IReadOnlyDictionary<string, ScrapedMetadata> metadataByName)
	{
		if (!string.IsNullOrWhiteSpace(itemId) && metadataById.TryGetValue(itemId, out ScrapedMetadata value))
		{
			return value;
		}
		if (!string.IsNullOrWhiteSpace(itemName) && metadataByName.TryGetValue(itemName, out ScrapedMetadata value2))
		{
			return value2;
		}
		return null;
	}

	private static int ResolveRank(int rank, string? metadataRank)
	{
		if (rank > 0)
		{
			return rank;
		}
		if (!int.TryParse(metadataRank, out var result))
		{
			return 0;
		}
		return result;
	}

	private static int ResolveRank(string? rank, string? metadataRank)
	{
		if (int.TryParse(rank, out var result))
		{
			return result;
		}
		if (!int.TryParse(metadataRank, out result))
		{
			return 0;
		}
		return result;
	}

	private static string ResolveImageUrl(string? imageUrl)
	{
		if (!string.IsNullOrWhiteSpace(imageUrl))
		{
			return imageUrl;
		}
		return "ms-appx:///Assets/StoreLogo.png";
	}

	private static string BuildFallbackPoolName(string poolType, IReadOnlyList<GachaHistoryItemDisplayItem> featuredItems)
	{
		List<string> list = (from item in featuredItems
			where item.Rank == 5
			select item.Name into name
			where !string.IsNullOrWhiteSpace(name)
			select name).ToList();
		if (list.Count > 0)
		{
			return string.Join(" / ", list);
		}
		switch (poolType)
		{
		case "301":
		case "400":
			return "GachaHistory_CharacterEvent".GetLocalized();
		case "302":
			return "GachaHistory_WeaponEvent".GetLocalized();
		case "500":
			return "GachaHistory_Chronicled".GetLocalized();
		default:
			return "GachaHistory_Limited".GetLocalized();
		}
	}

	private static bool IsLogForPool(GachaLogItem log, string poolType)
	{
		return poolType switch
		{
			"301" => log.GachaType == "301", 
			"400" => log.GachaType == "400", 
			"302" => log.GachaType == "302", 
			"500" => log.GachaType == "500", 
			_ => false, 
		};
	}

	private static List<CharacterPoolCandidate> ResolveCharacterPoolTypes(IReadOnlyList<CharacterPoolCandidate> window, IReadOnlyList<GachaLogItem> characterLogs)
	{
		List<CharacterPoolCandidate> list = window.OrderBy<CharacterPoolCandidate, string>((CharacterPoolCandidate candidate) => candidate.Pool.Version, StringComparer.Ordinal).ThenBy<CharacterPoolCandidate, string>((CharacterPoolCandidate candidate) => candidate.PoolType, StringComparer.Ordinal).Take(2)
			.ToList();
		if (list.Count == 0)
		{
			return new List<CharacterPoolCandidate>();
		}
		int num;
		if (list.Count == 1)
		{
			num = 1;
			List<CharacterPoolCandidate> list2 = new List<CharacterPoolCandidate>(num);
			CollectionsMarshal.SetCount(list2, num);
			CollectionsMarshal.AsSpan(list2)[0] = new CharacterPoolCandidate(list[0].Pool, "301");
			return list2;
		}
		GachaPoolMetadata pool = list[0].Pool;
		GachaPoolMetadata pool2 = list[1].Pool;
		int num2 = CountPoolTypeEvidence(pool, "301", characterLogs) + CountPoolTypeEvidence(pool2, "400", characterLogs);
		if (CountPoolTypeEvidence(pool, "400", characterLogs) + CountPoolTypeEvidence(pool2, "301", characterLogs) <= num2)
		{
			num = 2;
			List<CharacterPoolCandidate> list3 = new List<CharacterPoolCandidate>(num);
			CollectionsMarshal.SetCount(list3, num);
			Span<CharacterPoolCandidate> span = CollectionsMarshal.AsSpan(list3);
			span[0] = new CharacterPoolCandidate(pool, "301");
			span[1] = new CharacterPoolCandidate(pool2, "400");
			return list3;
		}
		num = 2;
		List<CharacterPoolCandidate> list4 = new List<CharacterPoolCandidate>(num);
		CollectionsMarshal.SetCount(list4, num);
		Span<CharacterPoolCandidate> span2 = CollectionsMarshal.AsSpan(list4);
		span2[0] = new CharacterPoolCandidate(pool, "400");
		span2[1] = new CharacterPoolCandidate(pool2, "301");
		return list4;
	}

	private static int CountPoolTypeEvidence(GachaPoolMetadata pool, string poolType, IReadOnlyList<GachaLogItem> characterLogs)
	{
		if (!DateTime.TryParse(pool.Start, out var startsAt) || !DateTime.TryParse(pool.End, out var endsAt))
		{
			return 0;
		}
		return characterLogs.Count((GachaLogItem log) => log.GachaType == poolType && log.RankType == "5" && IsLogInPeriod(log, startsAt, endsAt) && pool.Items.Any((GachaPoolItem item) => IsLogForPoolItem(log, item)));
	}

	private static bool IsLogInPeriod(GachaLogItem log, DateTime startsAt, DateTime endsAt)
	{
		if (DateTime.TryParse(log.Time, out var result) && result >= startsAt)
		{
			return result <= endsAt;
		}
		return false;
	}

	private static string NormalizeHistoryVersion(string version)
	{
		Match match = Regex.Match(version ?? string.Empty, "\\d+\\.\\d+");
		if (match.Success)
		{
			return "v" + match.Value;
		}
		string text = Regex.Replace(version ?? string.Empty, "-\\d+$", string.Empty).Replace("上半", string.Empty, StringComparison.Ordinal).Replace("下半", string.Empty, StringComparison.Ordinal)
			.Replace("混池", string.Empty, StringComparison.Ordinal)
			.Trim();
		if (!text.StartsWith('v'))
		{
			return "v" + text;
		}
		return text;
	}

	private static int GetHistoryPoolOrder(string poolType)
	{
		return poolType switch
		{
			"301" => 0, 
			"400" => 1, 
			"302" => 2, 
			"500" => 3, 
			_ => 4, 
		};
	}

	private void InvalidateHistory()
	{
		_historyDirty = true;
		IsHistoryReady = false;
	}

	public async Task LoadSavedGachaDataAsync()
	{
		(List<string>, int) tuple = await Task.Run(delegate
		{
			InitializeDatabase();
			LoadMetadataFromDb();
			if (File.Exists(_gachaDataPath))
			{
				try
				{
					LocalGachaData localGachaData = JsonSerializer.Deserialize<LocalGachaData>(File.ReadAllText(_gachaDataPath));
					if (localGachaData != null)
					{
						GachaUrl = localGachaData.Url;
						List<GachaLogItem> list = (localGachaData.CharacterLogs ?? new List<GachaLogItem>()).Concat(localGachaData.WeaponLogs ?? new List<GachaLogItem>()).Concat(localGachaData.StandardLogs ?? new List<GachaLogItem>()).ToList();
						if (list.Count > 0)
						{
							MigrateJsonToDb(list);
							File.Move(_gachaDataPath, _gachaDataPath + ".bak");
						}
					}
				}
				catch (Exception)
				{
				}
			}
			List<string> list2 = QueryKnownUidsFromDb();
			string text = "";
			try
			{
				text = (_localSettingsService.ReadSettingAsync("GachaLastSelectedUid").GetAwaiter().GetResult() as string) ?? "";
			}
			catch
			{
			}
			if (list2.Count > 0)
			{
				if (!string.IsNullOrEmpty(text) && list2.Contains(text))
				{
					_currentUid = text;
				}
				else
				{
					_currentUid = list2[0];
				}
				LoadGachaLogsFromDb(_currentUid);
				_localSettingsService.SaveSettingAsync("GachaLastSelectedUid", _currentUid);
			}
			return (uids: list2, Count: _savedMetadata.Count);
		});
		List<string> uids = tuple.Item1;
		int metadataCount = tuple.Item2;
		AccountEntry activeAccountEntry = _accountManager.GetActiveAccountEntry();
		if (activeAccountEntry != null)
		{
			_currentUid = RoleSelection.Current(activeAccountEntry)?.game_uid ?? "";
			LoadGachaLogsFromDb(_currentUid);
		}
		if (uids.Count > 0 || activeAccountEntry != null)
		{
			App.MainWindow.DispatcherQueue.TryEnqueue(delegate
			{
				RefreshKnownUidsUI(uids);
				SelectedUid = _currentUid;
				HasGachaData = _cachedCharacterLogs.Count + _cachedWeaponLogs.Count + _cachedChronicledLogs.Count + _cachedNoviceLogs.Count + _cachedStandardLogs.Count > 0;
				if (HasGachaData)
				{
					RefreshUIFromCache();
				}
				else
				{
					ClearCollections();
				}
				IsDataLoaded = true;
				CrawlerStatus = ((!HasGachaData) ? "Gacha_RoleNoRecords".GetLocalized() : ((metadataCount > 0) ? "Gacha_LocalDataLoaded".GetLocalized() : "Gacha_LocalHistoryLoaded".GetLocalized()));
			});
			if (!HasPoolMetadataCache())
			{
				FetchGachaPoolMetadataAsync();
			}
		}
		else
		{
			App.MainWindow.DispatcherQueue.TryEnqueue(delegate
			{
				UidComboItems.Clear();
				UidComboItems.Add(AddNewUserItem);
				IsDataLoaded = true;
			});
		}
	}

	private void MigrateJsonToDb(List<GachaLogItem> logs)
	{
		List<GachaLogEntity> logs2 = logs.Select((GachaLogItem item) => new GachaLogEntity
		{
			Id = (item.Id ?? ""),
			Uid = (item.Uid ?? "unknown"),
			GachaType = (item.GachaType ?? ""),
			ItemId = item.ItemId,
			Count = item.Count,
			Time = item.Time,
			Name = item.Name,
			Lang = item.Lang,
			ItemType = item.ItemType,
			RankType = item.RankType
		}).ToList();
		_metadataRepo.InsertOrIgnoreGachaLogs(logs2);
	}

	private void SaveGachaDataAsync()
	{
		SaveGachaLogsToDb();
		RefreshKnownUids();
		if (RequestMetadataScrapeAction == null)
		{
			FetchGachaPoolMetadataAsync();
		}
	}

	private List<GachaLogItem> MergeLogs(List<GachaLogItem> existing, List<GachaLogItem> incoming)
	{
		if (existing == null)
		{
			existing = new List<GachaLogItem>();
		}
		if (incoming == null || incoming.Count == 0)
		{
			return existing;
		}
		Dictionary<string, GachaLogItem> dictionary = existing.ToDictionary((GachaLogItem x) => x.Id);
		foreach (GachaLogItem item in incoming)
		{
			if (!dictionary.ContainsKey(item.Id))
			{
				dictionary[item.Id] = item;
			}
		}
		return dictionary.Values.OrderBy((GachaLogItem x) => x.Id).ToList();
	}

	private void RefreshUIFromCache()
	{
		List<GachaLogItem> charLogs = _cachedCharacterLogs.OrderBy((GachaLogItem x) => x.Id).ToList();
		List<GachaLogItem> weaponLogs = _cachedWeaponLogs.OrderBy((GachaLogItem x) => x.Id).ToList();
		List<GachaLogItem> chronicledLogs = _cachedChronicledLogs.OrderBy((GachaLogItem x) => x.Id).ToList();
		List<GachaLogItem> standardLogs = _cachedStandardLogs.OrderBy((GachaLogItem x) => x.Id).ToList();
		int version = ++_refreshVersion;
		Task.Run(delegate
		{
			try
			{
				List<GachaPoolMetadata> pools = LoadCharacterPoolMetadata();
				List<GachaPoolMetadata> pools2 = LoadPoolMetadataFromDb("302");
				GachaStatistic charStats = _gachaService.AnalyzePool("301", charLogs);
				GachaStatistic weaponStats = _gachaService.AnalyzePool("302", weaponLogs);
				GachaStatistic chronicledStats = _gachaService.AnalyzePool("500", chronicledLogs);
				GachaStatistic standardStats = _gachaService.AnalyzePool("200", standardLogs);
				ObservableCollection<GachaDisplayItem> charFive = BuildDisplayCollection(charStats.FiveStarRecords, "角色", pools, "301");
				ObservableCollection<GachaDisplayItem> charFour = BuildDisplayCollection(charStats.FourStarRecords, "角色", pools, "301");
				ObservableCollection<GachaDisplayItem> weaponFive = BuildDisplayCollection(weaponStats.FiveStarRecords, "武器", pools2, "302");
				ObservableCollection<GachaDisplayItem> weaponFour = BuildDisplayCollection(weaponStats.FourStarRecords, "武器", pools2, "302");
				ObservableCollection<GachaDisplayItem> chronicledFive = BuildDisplayCollection(chronicledStats.FiveStarRecords, "集录", null, "500");
				ObservableCollection<GachaDisplayItem> chronicledFour = BuildDisplayCollection(chronicledStats.FourStarRecords, "集录", null, "500");
				ObservableCollection<GachaDisplayItem> standardFive = BuildDisplayCollection(standardStats.FiveStarRecords, "常驻", null, "200");
				ObservableCollection<GachaDisplayItem> standardFour = BuildDisplayCollection(standardStats.FourStarRecords, "常驻", null, "200");
				App.MainWindow.DispatcherQueue.TryEnqueue(delegate
				{
					if (_refreshVersion == version)
					{
						CharacterStats = charStats;
						WeaponStats = weaponStats;
						ChronicledStats = chronicledStats;
						StandardStats = standardStats;
						CharacterFiveStars = charFive;
						CharacterFourStars = charFour;
						WeaponFiveStars = weaponFive;
						WeaponFourStars = weaponFour;
						ChronicledFiveStars = chronicledFive;
						ChronicledFourStars = chronicledFour;
						StandardFiveStars = standardFive;
						StandardFourStars = standardFour;
						InvalidateAnalysisDashboard();
						InvalidateHistory();
						OnPropertyChanged("ShowCharacterNoRecords");
						OnPropertyChanged("ShowWeaponNoRecords");
						OnPropertyChanged("ShowChronicledNoRecords");
						OnPropertyChanged("ShowStandardNoRecords");
						OnPropertyChanged("ShowCharacterFourDivider");
						OnPropertyChanged("ShowWeaponFourDivider");
						OnPropertyChanged("ShowChronicledFourDivider");
						OnPropertyChanged("ShowStandardFourDivider");
						if (_savedMetadata != null && _savedMetadata.Count > 0)
						{
							ApplyMetadataToUIAsync(_savedMetadata);
						}
						if (IsAnalysisSelected)
						{
							EnsureAnalysisDashboardAsync();
						}
						if (IsHistorySelected)
						{
							EnsureHistoryAsync();
						}
					}
				});
			}
			catch (Exception)
			{
			}
		});
	}

	private async Task<string> GetCurrentCookieAsync()
	{
		string activeAccountId = _accountManager.ActiveAccountId;
		if (activeAccountId == null)
		{
			return null;
		}
		Dictionary<string, string> dictionary = await _accountManager.LoadCookiesAsync(activeAccountId);
		if (dictionary == null || dictionary.Count == 0)
		{
			return null;
		}
		return string.Join("; ", dictionary.Select((KeyValuePair<string, string> kv) => kv.Key + "=" + kv.Value));
	}

	public async Task FetchMetadataFromApiAsync()
	{
		IsScraping = true;
		CrawlerStatus = "Gacha_CrawlerStatus_FetchingMetaApi".GetLocalized();
		try
		{
			string cookie = await GetCurrentCookieAsync();
			List<ScrapedMetadata> results = new List<ScrapedMetadata>();
			results.AddRange(await FetchCalculatorListWithRetryAsync("https://api-takumi.mihoyo.com/event/e20200928calculate/v1/avatar/list", new
			{
				page = 1,
				size = 1000,
				is_all = true
			}, cookie, "char"));
			results.AddRange(await FetchCalculatorListWithRetryAsync("https://api-takumi.mihoyo.com/event/e20200928calculate/v1/weapon/list", new
			{
				page = 1,
				size = 1000,
				weapon_levels = new int[5] { 1, 2, 3, 4, 5 }
			}, cookie, "weapon"));
			UpdateMetadata(results, deferRefresh: true);
			await FetchGachaPoolMetadataAsync(deferRefresh: true);
		}
		catch (Exception)
		{
			UpdateMetadata(null, deferRefresh: true);
		}
		finally
		{
			App.MainWindow.DispatcherQueue.TryEnqueue(delegate
			{
				RefreshUIFromCache();
			});
		}
	}

	private async Task<List<ScrapedMetadata>> FetchCalculatorListWithRetryAsync(string url, object payload, string? cookie, string type)
	{
		int[] delays = new int[3] { 1000, 2000, 4000 };
		string typeName = ((type == "char") ? "Gacha_ItemType_Character".GetLocalized() : "Gacha_ItemType_Weapon".GetLocalized());
		for (int attempt = 1; attempt <= 3; attempt++)
		{
			List<ScrapedMetadata> list = await FetchCalculatorListAsync(url, payload, cookie, type);
			if (list.Count > 0)
			{
				return list;
			}
			if (attempt < 3)
			{
				CrawlerStatus = string.Format("Gacha_CrawlerStatus_MetaRetry_Format".GetLocalized(), typeName, delays[attempt - 1] / 1000, attempt, 3);
				await Task.Delay(delays[attempt - 1]);
			}
		}
		return new List<ScrapedMetadata>();
	}

	private async Task<List<ScrapedMetadata>> FetchCalculatorListAsync(string url, object payload, string? cookie, string type)
	{
		List<ScrapedMetadata> list = new List<ScrapedMetadata>();
		try
		{
			HttpRequestMessage httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, url);
			if (!string.IsNullOrEmpty(cookie))
			{
				httpRequestMessage.Headers.TryAddWithoutValidation("Cookie", cookie);
			}
			httpRequestMessage.Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
			using JsonDocument jsonDocument = JsonDocument.Parse(await (await _httpClient.SendAsync(httpRequestMessage)).Content.ReadAsStringAsync());
			if (!jsonDocument.RootElement.TryGetProperty("data", out var value))
			{
				return list;
			}
			if (!value.TryGetProperty("list", out var value2))
			{
				return list;
			}
			foreach (JsonElement item in value2.EnumerateArray())
			{
				JsonElement value3;
				string text = (item.TryGetProperty("name", out value3) ? value3.GetString() : null);
				if (string.IsNullOrEmpty(text) || text == "旅行者")
				{
					continue;
				}
				JsonElement value4;
				string itemId = (item.TryGetProperty("id", out value4) ? value4.GetInt32().ToString() : "");
				JsonElement value5;
				string imgSrc = (item.TryGetProperty("icon", out value5) ? value5.GetString() : null);
				string rank = "";
				JsonElement value7;
				if (type == "char")
				{
					if (item.TryGetProperty("avatar_level", out var value6))
					{
						rank = value6.GetInt32().ToString();
					}
				}
				else if (item.TryGetProperty("weapon_level", out value7))
				{
					rank = value7.GetInt32().ToString();
				}
				string elementSrc = "";
				if (type == "char" && item.TryGetProperty("element_attr_id", out var value8))
				{
					elementSrc = ElementMapping.GetElementIconUrl(value8.GetInt32()) ?? "";
				}
				list.Add(new ScrapedMetadata
				{
					Name = text,
					ImgSrc = imgSrc,
					ElementSrc = elementSrc,
					Type = type,
					ItemId = itemId,
					Rank = rank
				});
			}
		}
		catch (Exception)
		{
		}
		return list;
	}

	public void UpdateMetadata(List<ScrapedMetadata> scrapedData, bool deferRefresh = false)
	{
		IsFetching = false;
		IsScraping = false;
		if (scrapedData == null || scrapedData.Count == 0)
		{
			CrawlerStatus = "Gacha_CrawlerStatus_NoNewImages".GetLocalized();
			EnrichAndPersistCachedLogs(deferRefresh);
			return;
		}
		CrawlerStatus = string.Format("Gacha_CrawlerStatus_ImagesUpdated_Format".GetLocalized(), scrapedData.Count);
		SaveMetadataToDb(scrapedData);
		LoadMetadataFromDb();
		ApplyMetadataToUIAsync(_savedMetadata);
		EnrichAndPersistCachedLogs(deferRefresh);
	}

	private void EnrichAndPersistCachedLogs(bool deferRefresh = false)
	{
		if (!string.IsNullOrEmpty(_currentUid) && _cachedCharacterLogs.Count + _cachedWeaponLogs.Count + _cachedChronicledLogs.Count + _cachedNoviceLogs.Count + _cachedStandardLogs.Count != 0 && FillMissingFieldsFromMetadata(_cachedCharacterLogs, _cachedWeaponLogs, _cachedChronicledLogs, _cachedNoviceLogs, _cachedStandardLogs))
		{
			SaveGachaLogsToDb();
			if (!deferRefresh)
			{
				RefreshUIFromCache();
			}
		}
	}

	private async Task ApplyMetadataToUIAsync(List<ScrapedMetadata> metadataList)
	{
		if (metadataList != null && metadataList.Count != 0)
		{
			Dictionary<string, ScrapedMetadata> metaDict = (from x in metadataList
				group x by x.Name).ToDictionary((IGrouping<string, ScrapedMetadata> g) => g.Key, (IGrouping<string, ScrapedMetadata> g) => g.First());
			await UpdateCollectionImagesAsync(CharacterFiveStars, metaDict);
			await UpdateCollectionImagesAsync(CharacterFourStars, metaDict);
			await UpdateCollectionImagesAsync(WeaponFiveStars, metaDict);
			await UpdateCollectionImagesAsync(WeaponFourStars, metaDict);
			await UpdateCollectionImagesAsync(ChronicledFiveStars, metaDict);
			await UpdateCollectionImagesAsync(ChronicledFourStars, metaDict);
			await UpdateCollectionImagesAsync(StandardFiveStars, metaDict);
			await UpdateCollectionImagesAsync(StandardFourStars, metaDict);
		}
	}

	private async Task UpdateCollectionImagesAsync(ObservableCollection<GachaDisplayItem> collection, Dictionary<string, ScrapedMetadata> metaDict)
	{
		if (collection == null || collection.Count == 0)
		{
			return;
		}
		List<GachaDisplayItem> items = collection.ToList();
		List<(GachaDisplayItem item, string imgUrl, string elementUrl)> updates = new List<(GachaDisplayItem, string, string)>();
		await Task.Run(delegate
		{
			foreach (GachaDisplayItem item in items)
			{
				ScrapedMetadata scrapedMetadata = null;
				scrapedMetadata = ((!metaDict.TryGetValue(item.Name, out ScrapedMetadata value)) ? metaDict.Values.FirstOrDefault((ScrapedMetadata x) => x.Name != null && item.Name != null && (x.Name.Contains(item.Name) || item.Name.Contains(x.Name))) : value);
				if (scrapedMetadata != null)
				{
					string text = ((!string.IsNullOrEmpty(scrapedMetadata.ImgSrc)) ? scrapedMetadata.ImgSrc : null);
					string text2 = (((item.Type == "角色" || item.Type == "常驻") && !string.IsNullOrEmpty(scrapedMetadata.ElementSrc)) ? scrapedMetadata.ElementSrc : null);
					if (text != null || text2 != null)
					{
						updates.Add((item, text, text2));
					}
				}
			}
		});
		if (updates.Count <= 0)
		{
			return;
		}
		App.MainWindow.DispatcherQueue.TryEnqueue(delegate
		{
			foreach (var (gachaDisplayItem, text, text2) in updates)
			{
				if (text != null)
				{
					gachaDisplayItem.ImageUrl = text;
				}
				if (text2 != null)
				{
					gachaDisplayItem.ElementUrl = text2;
				}
			}
		});
	}

	[RelayCommand]
	private async Task FetchFromMiYouSheAsync(bool incremental)
	{
		if (IsFetching || IsScraping)
		{
			return;
		}
		IsFetching = true;
		CrawlerStatus = "GachaAnalysis_ReadingBoundRoles".GetLocalized();
		try
		{
			string targetUid = _currentUid;
			if (string.IsNullOrEmpty(targetUid))
			{
				targetUid = (await RoleService.GetCurrentAsync(RoleSelection))?.Role.game_uid;
			}
			if (string.IsNullOrEmpty(targetUid))
			{
				throw new InvalidOperationException("Gacha_SelectRoleInSwitch".GetLocalized());
			}
			GachaAccountRolesResult gachaAccountRolesResult = await new GachaAccountResolver(async (string id) => await _accountManager.LoadCookiesAsync(id), _gachaService.GetBoundRolesAsync).ResolveAsync(_accountManager.GetAllAccounts().ToList(), _accountManager.ActiveAccountId, targetUid);
			if (gachaAccountRolesResult.Roles.Count == 0)
			{
				CrawlerStatus = (string.IsNullOrEmpty(targetUid) ? "Gacha_NoBoundRoleFound".GetLocalized() : string.Format("Gacha_NoAccountBoundToUid_Format".GetLocalized(), targetUid));
				if (gachaAccountRolesResult.Errors.Count > 0)
				{
					CrawlerStatus = CrawlerStatus + "\n" + string.Join("\n", gachaAccountRolesResult.Errors);
				}
				OnErrorAction?.Invoke(CrawlerStatus);
				return;
			}
			GachaAccountRole selected = gachaAccountRolesResult.Roles[0];
			Dictionary<string, string> cookies = selected.Cookies;
			CrawlerStatus = (incremental ? "Gacha_GenAuthKeyIncremental".GetLocalized() : "Gacha_GenAuthKeyFull".GetLocalized());
			await FetchFromLinkAsync(await _gachaService.GenerateAuthKeyAsync(cookies, selected.Role), selected.Role.game_uid, incremental, switchToSelectedRole: true);
		}
		catch (GachaAuthKeyException ex)
		{
			if (ex.RequiresReLogin)
			{
				CrawlerStatus = ex.Message;
				if (OnRequireReLoginAsync != null)
				{
					await OnRequireReLoginAsync(CrawlerStatus);
				}
				else
				{
					OnErrorAction?.Invoke(CrawlerStatus);
				}
				return;
			}
			CrawlerStatus = ex.ReturnCode switch
			{
				1002 => "Gacha_AuthCode1002".GetLocalized(), 
				1016 => "Gacha_AuthCode1016".GetLocalized(), 
				_ => ex.Message + "Gacha_AuthCheckLoginSuffix".GetLocalized(), 
			};
			OnErrorAction?.Invoke(CrawlerStatus);
		}
		catch (Exception ex2)
		{
			CrawlerStatus = string.Format("Common_OperationFailed_Format".GetLocalized(), ex2.Message);
			OnErrorAction?.Invoke(CrawlerStatus);
		}
		finally
		{
			if (!IsScraping)
			{
				IsFetching = false;
			}
			await FinishPendingRoleSwitchAsync();
		}
	}

	private void InitializeDatabase()
	{
	}

	private void LoadMetadataFromDb()
	{
		_savedMetadata.Clear();
		App.MainWindow.DispatcherQueue.TryEnqueue(delegate
		{
			CharacterMetadataPreview.Clear();
			WeaponMetadataPreview.Clear();
		});
		foreach (MetadataEntity allMetadatum in _metadataRepo.GetAllMetadata())
		{
			ScrapedMetadata item = new ScrapedMetadata
			{
				Name = allMetadatum.Name,
				ImgSrc = (string.IsNullOrWhiteSpace(allMetadatum.ImgSrc) ? null : allMetadatum.ImgSrc),
				ElementSrc = (string.IsNullOrWhiteSpace(allMetadatum.ElementSrc) ? null : allMetadatum.ElementSrc),
				Type = allMetadatum.Type,
				Rank = allMetadatum.Rank,
				ItemId = allMetadatum.ItemId
			};
			_savedMetadata.Add(item);
			bool isChar = item.Type == "char";
			App.MainWindow.DispatcherQueue.TryEnqueue(delegate
			{
				if (isChar)
				{
					CharacterMetadataPreview.Add(item);
				}
				else
				{
					WeaponMetadataPreview.Add(item);
				}
			});
		}
	}

	private void SaveMetadataToDb(List<ScrapedMetadata> newItems)
	{
		List<MetadataEntity> items = newItems.Select((ScrapedMetadata item) => new MetadataEntity
		{
			Name = (item.Name ?? ""),
			ImgSrc = (item.ImgSrc ?? ""),
			ElementSrc = (item.ElementSrc ?? ""),
			Type = (item.Type ?? ""),
			Rank = (item.Rank ?? ""),
			ItemId = (item.ItemId ?? "")
		}).ToList();
		_metadataRepo.UpsertMetadata(items);
	}

	private List<string> QueryKnownUidsFromDb()
	{
		return _metadataRepo.GetDistinctUids();
	}

	private void RefreshKnownUids()
	{
		List<string> uids = QueryKnownUidsFromDb();
		string current = _currentUid;
		App.MainWindow.DispatcherQueue.TryEnqueue(delegate
		{
			RefreshKnownUidsUI(uids);
			if (!string.IsNullOrEmpty(current) && UidComboItems.Contains(current))
			{
				SelectedUid = current;
			}
		});
	}

	private void RefreshKnownUidsUI(List<string> uids)
	{
		IsUpdatingRoleList = true;
		string selectedUid = SelectedUid;
		KnownUids.Clear();
		UidComboItems.Clear();
		foreach (string uid in uids)
		{
			KnownUids.Add(uid);
		}
		foreach (string item in (_accountManager.GetActiveAccountEntry()?.GameRoles?.Select((GameRoleInfo r) => r.game_uid) ?? Array.Empty<string>()).Concat(uids).Distinct())
		{
			UidComboItems.Add(item);
		}
		UidComboItems.Add(AddNewUserItem);
		SelectedUid = selectedUid;
		IsUpdatingRoleList = false;
	}

	private void LoadGachaLogsFromDb(string uid)
	{
		_cachedCharacterLogs.Clear();
		_cachedWeaponLogs.Clear();
		_cachedChronicledLogs.Clear();
		_cachedNoviceLogs.Clear();
		_cachedStandardLogs.Clear();
		if (string.IsNullOrEmpty(uid))
		{
			return;
		}
		try
		{
			foreach (GachaLogEntity item in _metadataRepo.GetGachaLogsByUid(uid))
			{
				GachaLogItem gachaLogItem = new GachaLogItem
				{
					Id = item.Id,
					Uid = uid,
					GachaType = item.GachaType,
					ItemId = item.ItemId,
					Count = item.Count,
					Time = item.Time,
					Name = item.Name,
					Lang = item.Lang,
					ItemType = item.ItemType,
					RankType = item.RankType
				};
				switch (GetNormalizedGachaType(gachaLogItem.GachaType))
				{
				case "301":
					_cachedCharacterLogs.Add(gachaLogItem);
					break;
				case "302":
					_cachedWeaponLogs.Add(gachaLogItem);
					break;
				case "500":
					_cachedChronicledLogs.Add(gachaLogItem);
					break;
				case "100":
					_cachedNoviceLogs.Add(gachaLogItem);
					break;
				default:
					_cachedStandardLogs.Add(gachaLogItem);
					break;
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private void SaveGachaLogsToDb()
	{
		if (string.IsNullOrEmpty(_currentUid))
		{
			return;
		}
		try
		{
			_ = _cachedCharacterLogs.Count;
			_ = _cachedWeaponLogs.Count;
			_ = _cachedChronicledLogs.Count;
			_ = _cachedNoviceLogs.Count;
			_ = _cachedStandardLogs.Count;
			List<GachaLogEntity> list = new List<GachaLogEntity>();
			AddLogItems(list, _cachedCharacterLogs);
			AddLogItems(list, _cachedWeaponLogs);
			AddLogItems(list, _cachedChronicledLogs);
			AddLogItems(list, _cachedNoviceLogs);
			AddLogItems(list, _cachedStandardLogs);
			_metadataRepo.ReplaceGachaLogs(_currentUid, list);
		}
		catch (Exception)
		{
		}
	}

	private static void AddLogItems(List<GachaLogEntity> target, List<GachaLogItem> source)
	{
		foreach (GachaLogItem item in source)
		{
			target.Add(new GachaLogEntity
			{
				Id = (item.Id ?? ""),
				GachaType = (item.GachaType ?? ""),
				ItemId = item.ItemId,
				Count = item.Count,
				Time = item.Time,
				Name = item.Name,
				Lang = item.Lang,
				ItemType = item.ItemType,
				RankType = item.RankType
			});
		}
	}

	private async Task SwitchToUidAsync(string uid)
	{
		if (_currentUid == uid)
		{
			return;
		}
		if (!string.IsNullOrEmpty(_currentUid))
		{
			SaveGachaLogsToDb();
		}
		_currentUid = uid;
		_refreshVersion++;
		LoadGachaLogsFromDb(uid);
		_localSettingsService.SaveSettingAsync("GachaLastSelectedUid", uid);
		App.MainWindow.DispatcherQueue.TryEnqueue(delegate
		{
			if (!(_currentUid != uid))
			{
				SelectedUid = uid;
				if (_cachedCharacterLogs.Count + _cachedWeaponLogs.Count + _cachedChronicledLogs.Count + _cachedStandardLogs.Count > 0)
				{
					RefreshUIFromCache();
					HasGachaData = true;
					CrawlerStatus = string.Format("Gacha_SwitchedToUid_Format".GetLocalized(), uid);
				}
				else
				{
					ClearCollections();
					CharacterStats = new GachaStatistic
					{
						PoolName = "Gacha_Pool_Character".GetLocalized()
					};
					WeaponStats = new GachaStatistic
					{
						PoolName = "Gacha_Pool_Weapon".GetLocalized()
					};
					ChronicledStats = new GachaStatistic
					{
						PoolName = "Gacha_Pool_Chronicled".GetLocalized()
					};
					StandardStats = new GachaStatistic
					{
						PoolName = "Gacha_Pool_Standard".GetLocalized()
					};
					InvalidateAnalysisDashboard();
					HasGachaData = false;
					CrawlerStatus = "Gacha_AccountNoRecords".GetLocalized();
				}
			}
		});
	}

	private async Task<bool> HandleUidMismatchAsync(string incomingUid)
	{
		if (string.IsNullOrEmpty(incomingUid))
		{
			return true;
		}
		if (string.IsNullOrEmpty(_currentUid))
		{
			return true;
		}
		if (_currentUid == incomingUid)
		{
			return true;
		}
		if (OnUidMismatchAsync != null)
		{
			if (await OnUidMismatchAsync(_currentUid, incomingUid))
			{
				await SwitchToUidAsync(incomingUid);
				return true;
			}
			return false;
		}
		return false;
	}

	public async Task ClearGachaDataAsync(string? expectedUid = null)
	{
		if (IsFetching || IsScraping || (expectedUid != null && _currentUid != expectedUid))
		{
			return;
		}
		try
		{
			if (string.IsNullOrEmpty(_currentUid))
			{
				WeakReferenceMessenger.Default.Send(new NotificationMessage("Common_DeleteFailed".GetLocalized(), "Gacha_NoAccountSelected".GetLocalized(), NotificationType.Error, 3000));
				return;
			}
			string deletedUid = _currentUid;
			_metadataRepo.DeleteGachaLogsByUid(deletedUid);
			List<string> list = QueryKnownUidsFromDb();
			AccountEntry activeAccountEntry = _accountManager.GetActiveAccountEntry();
			string nextUid = ((activeAccountEntry == null) ? null : RoleSelection.Current(activeAccountEntry))?.game_uid ?? list.FirstOrDefault() ?? "";
			_currentUid = "";
			_refreshVersion++;
			_cachedCharacterLogs.Clear();
			_cachedWeaponLogs.Clear();
			_cachedChronicledLogs.Clear();
			_cachedNoviceLogs.Clear();
			_cachedStandardLogs.Clear();
			RefreshKnownUidsUI(list);
			ClearCollections();
			CharacterStats = new GachaStatistic
			{
				PoolName = "Gacha_Pool_Character".GetLocalized()
			};
			WeaponStats = new GachaStatistic
			{
				PoolName = "Gacha_Pool_Weapon".GetLocalized()
			};
			ChronicledStats = new GachaStatistic
			{
				PoolName = "Gacha_Pool_Chronicled".GetLocalized()
			};
			StandardStats = new GachaStatistic
			{
				PoolName = "Gacha_Pool_Standard".GetLocalized()
			};
			HasGachaData = false;
			SelectedUid = "";
			GachaUrl = "";
			await _localSettingsService.SaveSettingAsync("GachaLastSelectedUid", nextUid);
			if (!string.IsNullOrEmpty(nextUid))
			{
				await SwitchToUidAsync(nextUid);
			}
			CrawlerStatus = string.Format("Gacha_DeletedUidRecords_Format".GetLocalized(), deletedUid);
			WeakReferenceMessenger.Default.Send(new NotificationMessage("Common_DeleteSuccess".GetLocalized(), string.Format("Gacha_DeletedUidRecordsDetail_Format".GetLocalized(), deletedUid), NotificationType.Success, 3000));
		}
		catch (Exception ex)
		{
			WeakReferenceMessenger.Default.Send(new NotificationMessage("Common_DeleteFailed".GetLocalized(), string.Format("Common_DeleteFailed_Format".GetLocalized(), ex.Message), NotificationType.Error));
		}
	}

	private async Task FetchGachaPoolMetadataAsync(bool deferRefresh = false)
	{
		if (_isFetchingPoolMetadata)
		{
			return;
		}
		_isFetchingPoolMetadata = true;
		try
		{
			if (_savedMetadata.Count == 0)
			{
				return;
			}
			CrawlerStatus = "Gacha_FetchingPoolMetadata".GetLocalized();
			_charNameToIdMap = BuildNameToIdMap("char");
			_weaponNameToIdMap = BuildNameToIdMap("weapon");
			WishHistoryResponse data = JsonSerializer.Deserialize<WishHistoryResponse>(await _httpClient.GetStringAsync("https://api.yshelper.com/ys/getWishHistory.php?lang=zh-Hans"));
			if (data?.Result == null || data.Weapon == null)
			{
				return;
			}
			List<(GachaPoolMetadata pool, string poolType)> allPools = new List<(GachaPoolMetadata, string)>();
			foreach (IGrouping<(string, string), WishBannerItem> item4 in from wishBannerItem in data.Result
				where GetVersionPeriod(wishBannerItem.Version) != "混池"
				group wishBannerItem by (Version: wishBannerItem.Version, Time: wishBannerItem.Time))
			{
				List<WishBannerItem> list = item4.Take(2).ToList();
				item4.Count();
				_ = 2;
				foreach (WishBannerItem item5 in list)
				{
					string versionPeriod = GetVersionPeriod(item5.Version);
					var (startTime, endTime) = ParseTimeRange(item5.Time, versionPeriod);
					allPools.Add((CreatePoolMetadata(item5, startTime, endTime, BuildPoolName(item5.Star5Role, "Gacha_Pool_Character_FullName".GetLocalized()), _charNameToIdMap, data.AvatarList), "301"));
				}
			}
			foreach (WishBannerItem item6 in data.Weapon.Where((WishBannerItem wishBannerItem) => GetVersionPeriod(wishBannerItem.Version) != "混池"))
			{
				string versionPeriod2 = GetVersionPeriod(item6.Version);
				var (startTime2, endTime2) = ParseTimeRange(item6.Time, versionPeriod2);
				allPools.Add((CreatePoolMetadata(item6, startTime2, endTime2, BuildPoolName(item6.Star5Role, "Gacha_Pool_Weapon_FullName".GetLocalized()), _weaponNameToIdMap, data.AvatarList), "302"));
			}
			foreach (IGrouping<(string, string), (WishBannerItem, string)> item7 in from entry in (from item4 in data.Result
					where GetVersionPeriod(item4.Version) == "混池"
					select (Item: item4, Type: "char")).Concat(from item4 in data.Weapon
					where GetVersionPeriod(item4.Version) == "混池"
					select (Item: item4, Type: "weapon"))
				group entry by (Version: entry.Item.Version, Time: entry.Item.Time))
			{
				WishBannerItem item = item7.First().Item1;
				(string startTime, string endTime) tuple3 = ParseTimeRange(item.Time, "混池");
				string item2 = tuple3.startTime;
				string item3 = tuple3.endTime;
				List<GachaPoolItem> items = (from gachaPoolItem in item7.SelectMany<(WishBannerItem, string), GachaPoolItem>(((WishBannerItem Item, string Type) entry) => ConvertNamesToItems(entry.Item.Star5Role, entry.Item.Star4Role, (entry.Type == "char") ? _charNameToIdMap : _weaponNameToIdMap, data.AvatarList))
					group gachaPoolItem by (gachaPoolItem.ItemId > 0) ? $"id:{gachaPoolItem.ItemId}" : ("name:" + gachaPoolItem.Name) into itemGroup
					select itemGroup.First()).ToList();
				allPools.Add((new GachaPoolMetadata
				{
					Version = item.Version,
					PoolName = "Gacha_Pool_Chronicled".GetLocalized(),
					BannerImageUrl = (item7.Select<(WishBannerItem, string), string>(((WishBannerItem Item, string Type) entry) => entry.Item.Avatar).FirstOrDefault((string url) => !string.IsNullOrWhiteSpace(url)) ?? string.Empty),
					Start = item2,
					End = item3,
					Items = items
				}, "500"));
			}
			ApplyStorageVersionSuffixes(allPools);
			string[] storagePoolTypes = StoragePoolTypes;
			foreach (string poolType in storagePoolTypes)
			{
				await SavePoolMetadataToDbAsync((from entry in allPools
					where entry.poolType == poolType
					select entry.pool).ToList(), poolType);
			}
			int num2 = allPools.Count<(GachaPoolMetadata, string)>(((GachaPoolMetadata pool, string poolType) p) => p.poolType == "301");
			int num3 = allPools.Count<(GachaPoolMetadata, string)>(((GachaPoolMetadata pool, string poolType) p) => p.poolType == "302");
			int num4 = allPools.Count<(GachaPoolMetadata, string)>(((GachaPoolMetadata pool, string poolType) p) => p.poolType == "500");
			CrawlerStatus = string.Format("Gacha_CrawlerStatus_PoolMetaComplete_Format".GetLocalized(), allPools.Count, num2, num3, num4);
			if (!deferRefresh && _cachedCharacterLogs.Count + _cachedWeaponLogs.Count + _cachedChronicledLogs.Count > 0)
			{
				App.MainWindow.DispatcherQueue.TryEnqueue(delegate
				{
					RefreshUIFromCache();
				});
			}
		}
		catch (Exception)
		{
		}
		finally
		{
			_isFetchingPoolMetadata = false;
		}
	}

	private Dictionary<string, int> BuildNameToIdMap(string type)
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		foreach (ScrapedMetadata savedMetadatum in _savedMetadata)
		{
			if (!(savedMetadatum.Type != type) && !string.IsNullOrEmpty(savedMetadatum.Name) && !string.IsNullOrEmpty(savedMetadatum.ItemId) && !dictionary.ContainsKey(savedMetadatum.Name) && int.TryParse(savedMetadatum.ItemId, out var result))
			{
				dictionary[savedMetadatum.Name] = result;
			}
		}
		return dictionary;
	}

	private static string GetVersionPeriod(string fullVersion)
	{
		if (fullVersion.Contains("混池"))
		{
			return "混池";
		}
		if (fullVersion.Contains("上半"))
		{
			return "上半";
		}
		if (fullVersion.Contains("下半"))
		{
			return "下半";
		}
		if (fullVersion.Contains("中"))
		{
			return "下半";
		}
		return "";
	}

	private static GachaPoolMetadata CreatePoolMetadata(WishBannerItem item, string startTime, string endTime, string poolName, Dictionary<string, int> nameToIdMap, Dictionary<string, string> avatarList)
	{
		return new GachaPoolMetadata
		{
			Version = item.Version,
			PoolName = poolName,
			BannerImageUrl = (item.Avatar ?? string.Empty),
			Start = startTime,
			End = endTime,
			Items = ConvertNamesToItems(item.Star5Role, item.Star4Role, nameToIdMap, avatarList)
		};
	}

	private static string BuildPoolName(IEnumerable<string> featuredFiveStars, string fallback)
	{
		List<string> list = featuredFiveStars.Where((string name) => !string.IsNullOrWhiteSpace(name)).ToList();
		if (list.Count != 0)
		{
			return string.Join(" / ", list);
		}
		return fallback;
	}

	private static void ApplyStorageVersionSuffixes(List<(GachaPoolMetadata pool, string poolType)> pools)
	{
		foreach (IGrouping<(string, string), (GachaPoolMetadata, string)> item in from entry in pools
			group entry by (poolType: entry.poolType, Version: entry.pool.Version))
		{
			int num = 0;
			foreach (var item2 in item.OrderBy<(GachaPoolMetadata, string), string>(((GachaPoolMetadata pool, string poolType) item) => item.pool.Start, StringComparer.Ordinal))
			{
				num++;
				if (num > 1)
				{
					item2.Item1.Version = $"{item2.Item1.Version}-{num}";
				}
			}
		}
	}

	private static (string startTime, string endTime) ParseTimeRange(string timeRange, string period)
	{
		string[] array = timeRange.Split('-');
		string text = array[0].Trim();
		string text2 = array[1].Trim();
		if (period == "上半")
		{
			return (startTime: text + " 07:00:00", endTime: text2 + " 17:59:59");
		}
		return (startTime: text + " 18:00:00", endTime: text2 + " 14:59:59");
	}

	private static List<GachaPoolItem> ConvertNamesToItems(List<string> star5Names, List<string> star4Names, Dictionary<string, int> nameToIdMap, Dictionary<string, string> avatarList)
	{
		List<GachaPoolItem> list = new List<GachaPoolItem>();
		foreach (string star5Name in star5Names)
		{
			nameToIdMap.TryGetValue(star5Name, out var value);
			list.Add(new GachaPoolItem
			{
				ItemId = value,
				Name = star5Name,
				ImageUrl = (avatarList.TryGetValue(star5Name, out string value2) ? value2 : ""),
				RankType = 5
			});
		}
		foreach (string star4Name in star4Names)
		{
			nameToIdMap.TryGetValue(star4Name, out var value3);
			list.Add(new GachaPoolItem
			{
				ItemId = value3,
				Name = star4Name,
				ImageUrl = (avatarList.TryGetValue(star4Name, out string value4) ? value4 : ""),
				RankType = 4
			});
		}
		return list;
	}

	private async Task SavePoolMetadataToDbAsync(List<GachaPoolMetadata> pools, string poolType)
	{
		if (pools == null)
		{
			return;
		}
		JsonSerializerOptions jsonOptions = new JsonSerializerOptions
		{
			Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
		};
		List<GachaPoolMetadataEntity> pools2 = pools.Select((GachaPoolMetadata pool) => new GachaPoolMetadataEntity
		{
			Version = pool.Version,
			PoolName = pool.PoolName,
			BannerImageUrl = pool.BannerImageUrl,
			StartTime = pool.Start,
			EndTime = pool.End,
			UpItems = JsonSerializer.Serialize(pool.Items.Select((GachaPoolItem i) => i.ItemId), jsonOptions),
			UpItemNames = JsonSerializer.Serialize(pool.Items.Select((GachaPoolItem i) => i.Name), jsonOptions)
		}).ToList();
		_metadataRepo.ReplacePoolMetadata(poolType, pools2);
		await Task.CompletedTask;
	}

	private List<GachaPoolMetadata> LoadPoolMetadataFromDb(params string[] poolTypes)
	{
		return _metadataRepo.GetPoolMetadataByType(poolTypes).Select(ToPoolMetadata).ToList();
	}

	private List<GachaPoolMetadata> LoadCharacterPoolMetadata()
	{
		return LoadPoolMetadataFromDb(CharacterPoolTypes);
	}

	private List<CharacterPoolCandidate> LoadCharacterPoolCandidates()
	{
		return (from entity in _metadataRepo.GetPoolMetadataByType(CharacterPoolTypes)
			select new CharacterPoolCandidate(ToPoolMetadata(entity), entity.PoolType)).ToList();
	}

	private static GachaPoolMetadata ToPoolMetadata(GachaPoolMetadataEntity entity)
	{
		List<int> list;
		try
		{
			list = JsonSerializer.Deserialize<List<int>>(entity.UpItems) ?? new List<int>();
		}
		catch (JsonException)
		{
			list = new List<int>();
		}
		List<string> list2;
		try
		{
			list2 = JsonSerializer.Deserialize<List<string>>(entity.UpItemNames) ?? new List<string>();
		}
		catch (JsonException)
		{
			list2 = new List<string>();
		}
		List<GachaPoolItem> list3 = new List<GachaPoolItem>();
		for (int i = 0; i < list.Count; i++)
		{
			list3.Add(new GachaPoolItem
			{
				ItemId = list[i],
				Name = ((i < list2.Count) ? list2[i] : "")
			});
		}
		return new GachaPoolMetadata
		{
			Version = entity.Version,
			PoolName = entity.PoolName,
			BannerImageUrl = entity.BannerImageUrl,
			Start = entity.StartTime,
			End = entity.EndTime,
			Items = list3
		};
	}

	private bool HasPoolMetadataCache()
	{
		return _metadataRepo.HasPoolMetadata();
	}

	public void SubscribeToRoleChanges()
	{
		WeakReferenceMessenger.Default.Register<GameRoleChangedMessage>(this, delegate
		{
			if (!_archiveSelectionOverride && !RoleSelection.HasOverride)
			{
				RoleChanged();
			}
		});
		WeakReferenceMessenger.Default.Register(this, delegate(object r, FeatureGameRoleChangedMessage m)
		{
			if (m.Scope == RoleSelection)
			{
				RoleChanged();
			}
		});
		WeakReferenceMessenger.Default.Register<AccountChangedMessage>(this, delegate
		{
			RoleSelection.Reset();
			_archiveSelectionOverride = false;
			RoleChanged();
		});
		WeakReferenceMessenger.Default.Register<GameRolesUpdatedMessage>(this, delegate
		{
			App.MainWindow.DispatcherQueue.TryEnqueue(delegate
			{
				RefreshKnownUidsUI(QueryKnownUidsFromDb());
				SelectedUid = _currentUid;
			});
		});
	}

	public void CleanupRoleChanges()
	{
		WeakReferenceMessenger.Default.UnregisterAll(this);
	}

	private void RoleChanged()
	{
		_roleVersion++;
		_pendingRoleSwitch = true;
		App.MainWindow.DispatcherQueue.TryEnqueue(async delegate
		{
			if (IsDataLoaded && !IsFetching && !IsScraping)
			{
				await FinishPendingRoleSwitchAsync();
			}
		});
	}

	public async Task InitializeSharedRolesAsync()
	{
		try
		{
			await RoleService.RefreshAsync();
		}
		catch (Exception ex)
		{
			CrawlerStatus = ex.Message;
		}
		if (!_archiveSelectionOverride)
		{
			_pendingRoleSwitch = true;
			await FinishPendingRoleSwitchAsync();
		}
	}

	private async Task FinishPendingRoleSwitchAsync()
	{
		if (!_pendingRoleSwitch || !IsDataLoaded || IsFetching || IsScraping)
		{
			return;
		}
		_pendingRoleSwitch = false;
		RefreshKnownUidsUI(QueryKnownUidsFromDb());
		AccountEntry activeAccountEntry = _accountManager.GetActiveAccountEntry();
		if (activeAccountEntry != null)
		{
			GameRoleInfo role = RoleSelection.Current(activeAccountEntry);
			await SwitchToUidAsync(role?.game_uid ?? "");
			if (role == null)
			{
				CrawlerStatus = "GameRole_Unavailable".GetLocalized();
			}
		}
	}

	[RelayCommand]
	private async Task ExportUigfAsync(string version)
	{
		if (string.IsNullOrEmpty(version))
		{
			version = "v4.2";
		}
		try
		{
			List<GachaLogItem> allLogs = _cachedCharacterLogs.Concat(_cachedWeaponLogs).Concat(_cachedChronicledLogs).Concat(_cachedNoviceLogs)
				.Concat(_cachedStandardLogs)
				.ToList();
			if (allLogs.Count == 0)
			{
				OnErrorAction?.Invoke("Gacha_NoDataToExport".GetLocalized());
				return;
			}
			string text = _currentUid;
			if (string.IsNullOrEmpty(text))
			{
				text = "unknown";
			}
			object value;
			if (version.StartsWith("v4"))
			{
				var anon = new
				{
					uid = text,
					timezone = 8,
					lang = "zh-cn",
					list = allLogs.Select((GachaLogItem log) => new
					{
						uigf_gacha_type = GameToUigfGachaType(log.GachaType),
						gacha_type = log.GachaType,
						item_id = (log.ItemId ?? ""),
						count = (log.Count ?? "1"),
						time = (log.Time ?? ""),
						name = (log.Name ?? ""),
						item_type = (log.ItemType ?? ""),
						rank_type = (log.RankType ?? ""),
						id = (log.Id ?? "")
					}).ToList()
				};
				var info = new
				{
					export_timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
					export_app = "FufuLauncher",
					export_app_version = $"{Assembly.GetEntryAssembly()?.GetName().Version}",
					version = version
				};
				value = ((!(version == "v4.2")) ? ((object)new
				{
					info = info,
					hk4e = new[] { anon }
				}) : ((object)new
				{
					hkrpg = Array.Empty<object>(),
					hk4e_ugc = Array.Empty<object>(),
					info = info,
					hk4e = new[] { anon }
				}));
			}
			else
			{
				string export_time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
				value = new
				{
					info = new
					{
						uid = text,
						lang = "zh-cn",
						export_time = export_time,
						export_app = "FufuLauncher",
						export_app_version = $"{Assembly.GetEntryAssembly()?.GetName().Version}",
						uigf_version = version,
						export_timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds()
					},
					list = allLogs.Select((GachaLogItem log) => new
					{
						uigf_gacha_type = GameToUigfGachaType(log.GachaType),
						gacha_type = log.GachaType,
						item_id = (log.ItemId ?? ""),
						count = (log.Count ?? "1"),
						time = (log.Time ?? ""),
						name = (log.Name ?? ""),
						item_type = (log.ItemType ?? ""),
						rank_type = (log.RankType ?? ""),
						id = (log.Id ?? "")
					}).ToList()
				};
			}
			string json = JsonSerializer.Serialize(value, new JsonSerializerOptions
			{
				WriteIndented = true,
				Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
			});
			string path = await FilePickerService.PickSaveFileAsync(GetWindow?.Invoke(), new(string, string[])[1] { ("Common_JsonFile".GetLocalized(), new string[1] { ".json" }) }, $"UIGF_{version.Replace(".", "")}_{text}_{DateTimeOffset.UtcNow:yyyyMMdd}", PickerLocationId.DocumentsLibrary, delegate(string msg)
			{
				OnErrorAction?.Invoke(msg);
			});
			if (!string.IsNullOrEmpty(path))
			{
				await File.WriteAllTextAsync(path, json);
				WeakReferenceMessenger.Default.Send(new NotificationMessage("Common_ExportSuccess".GetLocalized(), string.Format("Gacha_ExportSuccessDetail_Format".GetLocalized(), allLogs.Count, Path.GetFileName(path), version), NotificationType.Success, 3000));
			}
		}
		catch (Exception ex)
		{
			CrawlerStatus = string.Format("Gacha_ExportFailed_Format".GetLocalized(), ex.Message);
			OnErrorAction?.Invoke(CrawlerStatus);
		}
	}

	[RelayCommand]
	private async Task ImportUigfAsync()
	{
		_ = 3;
		try
		{
			string text = await FilePickerService.PickOpenFileAsync(GetWindow?.Invoke(), new(string, string[])[1] { ("Common_JsonFile".GetLocalized(), new string[1] { ".json" }) }, PickerLocationId.DocumentsLibrary, delegate(string msg)
			{
				OnErrorAction?.Invoke(msg);
			});
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			IsFetching = true;
			CrawlerStatus = "Gacha_ReadingUigf".GetLocalized();
			using JsonDocument doc = JsonDocument.Parse(await File.ReadAllTextAsync(text));
			JsonElement rootElement = doc.RootElement;
			string text2 = "";
			if (rootElement.TryGetProperty("info", out var value))
			{
				JsonElement value3;
				if (value.TryGetProperty("version", out var value2))
				{
					text2 = value2.GetString() ?? "";
				}
				else if (value.TryGetProperty("uigf_version", out value3))
				{
					text2 = value3.GetString() ?? "";
				}
			}
			if (string.IsNullOrEmpty(text2))
			{
				CrawlerStatus = "Gacha_UnrecognizedUigfVersion".GetLocalized();
				IsFetching = false;
				OnErrorAction?.Invoke(CrawlerStatus);
				return;
			}
			List<JsonElement> items = new List<JsonElement>();
			string importUid = "";
			int entryTimezone = 8;
			string entryLang = "zh-cn";
			if (text2.StartsWith("v4"))
			{
				if (!rootElement.TryGetProperty("hk4e", out var value4) || value4.GetArrayLength() == 0)
				{
					CrawlerStatus = "Gacha_NoValidRecordsInFile".GetLocalized();
					IsFetching = false;
					OnErrorAction?.Invoke(CrawlerStatus);
					return;
				}
				JsonElement jsonElement = value4.EnumerateArray().FirstOrDefault();
				importUid = (jsonElement.TryGetProperty("uid", out var value5) ? (value5.GetString() ?? "") : "");
				entryTimezone = (jsonElement.TryGetProperty("timezone", out var value6) ? value6.GetInt32() : 8);
				entryLang = (jsonElement.TryGetProperty("lang", out var value7) ? (value7.GetString() ?? "zh-cn") : "zh-cn");
				if (jsonElement.TryGetProperty("list", out var value8) && value8.ValueKind == JsonValueKind.Array)
				{
					items = value8.EnumerateArray().ToList();
				}
			}
			else
			{
				if (!text2.StartsWith("v2") && !text2.StartsWith("v3"))
				{
					CrawlerStatus = string.Format("Gacha_UnsupportedUigfVersion_Format".GetLocalized(), text2);
					IsFetching = false;
					OnErrorAction?.Invoke(CrawlerStatus);
					return;
				}
				importUid = (value.TryGetProperty("uid", out var value9) ? (value9.GetString() ?? "") : "");
				entryLang = (value.TryGetProperty("lang", out var value10) ? (value10.GetString() ?? "zh-cn") : "zh-cn");
				if (rootElement.TryGetProperty("list", out var value11) && value11.ValueKind == JsonValueKind.Array)
				{
					items = value11.EnumerateArray().ToList();
				}
			}
			if (items.Count == 0)
			{
				CrawlerStatus = "Gacha_NoRecordsInFile".GetLocalized();
				IsFetching = false;
				OnErrorAction?.Invoke(CrawlerStatus);
				return;
			}
			foreach (JsonElement item in items)
			{
				if (!item.TryGetProperty("id", out var value12) || !item.TryGetProperty("item_id", out value12) || !item.TryGetProperty("time", out value12) || !item.TryGetProperty("gacha_type", out value12))
				{
					CrawlerStatus = "Gacha_IncompleteRecordsInFile".GetLocalized();
					IsFetching = false;
					OnErrorAction?.Invoke(CrawlerStatus);
					return;
				}
			}
			if (!(await HandleUidMismatchAsync(importUid)))
			{
				IsFetching = false;
				return;
			}
			_archiveSelectionOverride = true;
			_currentUid = importUid;
			if (_savedMetadata.Count == 0)
			{
				CrawlerStatus = "Gacha_FetchingMetadata".GetLocalized();
				await FetchMetadataFromApiAsync();
				IsFetching = true;
			}
			CrawlerStatus = string.Format("Gacha_ImportingProgress_Format".GetLocalized(), items.Count);
			List<GachaLogItem> list = items.Select(delegate(JsonElement uigfItem)
			{
				string gachaType = uigfItem.GetProperty("gacha_type").GetString() ?? "";
				string text3 = uigfItem.GetProperty("time").GetString() ?? "";
				if (entryTimezone != 8 && !string.IsNullOrEmpty(text3))
				{
					try
					{
						if (DateTime.TryParse(text3, out var result))
						{
							text3 = result.AddHours(8 - entryTimezone).ToString("yyyy-MM-dd HH:mm:ss");
						}
					}
					catch
					{
					}
				}
				JsonElement value13;
				JsonElement value14;
				JsonElement value15;
				return new GachaLogItem
				{
					Id = (uigfItem.GetProperty("id").GetString() ?? ""),
					Uid = importUid,
					GachaType = gachaType,
					ItemId = (uigfItem.GetProperty("item_id").GetString() ?? ""),
					Time = text3,
					Name = (uigfItem.TryGetProperty("name", out value13) ? (value13.GetString() ?? "") : ""),
					RankType = (uigfItem.TryGetProperty("rank_type", out value14) ? (value14.GetString() ?? "") : ""),
					ItemType = (uigfItem.TryGetProperty("item_type", out value15) ? (value15.GetString() ?? "") : ""),
					Lang = entryLang
				};
			}).ToList();
			FillMissingFieldsFromMetadata(list);
			_cachedCharacterLogs = MergeLogs(_cachedCharacterLogs, list.Where((GachaLogItem x) => GetNormalizedGachaType(x.GachaType) == "301").ToList());
			_cachedWeaponLogs = MergeLogs(_cachedWeaponLogs, list.Where((GachaLogItem x) => GetNormalizedGachaType(x.GachaType) == "302").ToList());
			_cachedChronicledLogs = MergeLogs(_cachedChronicledLogs, list.Where((GachaLogItem x) => GetNormalizedGachaType(x.GachaType) == "500").ToList());
			_cachedNoviceLogs = MergeLogs(_cachedNoviceLogs, list.Where((GachaLogItem x) => GetNormalizedGachaType(x.GachaType) == "100").ToList());
			_cachedStandardLogs = MergeLogs(_cachedStandardLogs, list.Where((GachaLogItem x) => GetNormalizedGachaType(x.GachaType) == "200").ToList());
			HasGachaData = true;
			SaveGachaDataAsync();
			int num = _cachedCharacterLogs.Count + _cachedWeaponLogs.Count + _cachedChronicledLogs.Count + _cachedNoviceLogs.Count + _cachedStandardLogs.Count;
			CrawlerStatus = string.Format("Gacha_ImportDone_Format".GetLocalized(), num);
			IsScraping = true;
			if (RequestMetadataScrapeAction != null)
			{
				RequestMetadataScrapeAction();
			}
			else
			{
				RefreshUIFromCache();
			}
		}
		catch (Exception ex)
		{
			CrawlerStatus = string.Format("Gacha_ImportFailed_Format".GetLocalized(), ex.GetType().Name, ex.Message);
			IsFetching = false;
			OnErrorAction?.Invoke(CrawlerStatus);
		}
		if (!IsScraping)
		{
			IsFetching = false;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsScrapingChanged(bool value)
	{
		if (!value && _pendingRoleSwitch)
		{
			App.MainWindow.DispatcherQueue.TryEnqueue(async delegate
			{
				await FinishPendingRoleSwitchAsync();
			});
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsCharacterFourStarVisibleChanged(bool value)
	{
		OnPropertyChanged("ShowCharacterNoRecords");
		OnPropertyChanged("ShowCharacterFourDivider");
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsWeaponFourStarVisibleChanged(bool value)
	{
		OnPropertyChanged("ShowWeaponNoRecords");
		OnPropertyChanged("ShowWeaponFourDivider");
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsChronicledFourStarVisibleChanged(bool value)
	{
		OnPropertyChanged("ShowChronicledNoRecords");
		OnPropertyChanged("ShowChronicledFourDivider");
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsStandardFourStarVisibleChanged(bool value)
	{
		OnPropertyChanged("ShowStandardNoRecords");
		OnPropertyChanged("ShowStandardFourDivider");
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsOverviewSelectedChanged(bool value)
	{
		OnPropertyChanged("IsAnalysisSelected");
		OnPropertyChanged("ShowAnalysisLoading");
		OnPropertyChanged("ShowAnalysisContent");
		OnPropertyChanged("ShowOverviewList");
		OnPropertyChanged("ShowOverviewCards");
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsHistorySelectedChanged(bool value)
	{
		OnPropertyChanged("IsAnalysisSelected");
		OnPropertyChanged("ShowAnalysisLoading");
		OnPropertyChanged("ShowAnalysisContent");
		OnPropertyChanged("ShowHistoryLoading");
		OnPropertyChanged("ShowHistoryContent");
		OnPropertyChanged("ShowHistoryEmpty");
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsAnalysisLoadingChanged(bool value)
	{
		OnPropertyChanged("ShowAnalysisLoading");
		OnPropertyChanged("ShowAnalysisContent");
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsAnalysisReadyChanged(bool value)
	{
		OnPropertyChanged("ShowAnalysisLoading");
		OnPropertyChanged("ShowAnalysisContent");
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsCardViewModeChanged(bool value)
	{
		OnPropertyChanged("IsListViewMode");
		OnPropertyChanged("ShowOverviewList");
		OnPropertyChanged("ShowOverviewCards");
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnHistoryPoolsChanged(ObservableCollection<GachaHistoryPoolDisplayItem> value)
	{
		OnPropertyChanged("ShowHistoryEmpty");
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnSelectedHistoryPoolChanged(GachaHistoryPoolDisplayItem? value)
	{
		OnPropertyChanged("ShowHistoryContent");
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsHistoryLoadingChanged(bool value)
	{
		OnPropertyChanged("ShowHistoryLoading");
		OnPropertyChanged("ShowHistoryContent");
		OnPropertyChanged("ShowHistoryEmpty");
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsHistoryReadyChanged(bool value)
	{
		OnPropertyChanged("ShowHistoryLoading");
		OnPropertyChanged("ShowHistoryContent");
		OnPropertyChanged("ShowHistoryEmpty");
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnHideEmptyHistoryPoolsChanged(bool value)
	{
		string selectedKey = SelectedHistoryPool?.Key;
		string selectedVersion = SelectedHistoryPool?.Version;
		ConfigureHistoryPages(selectedKey, selectedVersion);
		OnPropertyChanged("ShowHistoryContent");
		OnPropertyChanged("ShowHistoryEmpty");
		OnPropertyChanged("HistoryEmptyTitle");
		OnPropertyChanged("HistoryEmptyDescription");
	}
}
