using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using FufuLauncher.Activation;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using FufuLauncher.Messages;
using FufuLauncher.Models;
using FufuLauncher.Models.GameServer;
using FufuLauncher.Services;
using FufuLauncher.Services.Background;
using FufuLauncher.Services.GameServer;
using FufuLauncher.Services.MiHoYo.DailyNote;
using FufuLauncher.Views;
using Microsoft.UI;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using WinRT.Interop;
using WinUIEx;
using Windows.Graphics;
using Windows.Media.Core;
using Windows.Media.Playback;
using Windows.Storage.Streams;
using Windows.UI;

namespace FufuLauncher.ViewModels;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Data.INotifyPropertyChanged")]
[WinRTExposedType(typeof(FufuLauncher_Models_FufuCloudUigfUidItemWinRTTypeDetails))]
public class MainViewModel : ObservableRecipient
{
	private sealed record InstalledGame(string Directory, GameServerScheme Scheme, Version Version);

	[ObservableProperty]
	private ImageSource _backgroundImageSource;

	[ObservableProperty]
	private MediaPlayer _backgroundVideoPlayer;

	private InMemoryRandomAccessStream _backgroundVideoStream;

	[ObservableProperty]
	private bool _isVideoBackground;

	[ObservableProperty]
	private bool _isBackgroundLoading;

	[ObservableProperty]
	private string _customBackgroundPath;

	[ObservableProperty]
	private bool _hasCustomBackground;

	[ObservableProperty]
	private ObservableCollection<BackgroundUrlInfo> _availableBackgrounds = new ObservableCollection<BackgroundUrlInfo>();

	[ObservableProperty]
	private bool _preferVideoBackground = true;

	[ObservableProperty]
	private bool _isBackgroundToggleEnabled = true;

	private bool _hasAttemptedAutoCheckin;

	private bool _isInternationalAccount;

	private int _checkinStatusVersion;

	[ObservableProperty]
	private string _checkinStatusText = "Checkin_LoadingStatus".GetLocalized();

	[ObservableProperty]
	private bool _isCheckinButtonEnabled = true;

	[ObservableProperty]
	private string _checkinButtonText = "Checkin_SignNow".GetLocalized();

	[ObservableProperty]
	private string _checkinSummary = "";

	[ObservableProperty]
	private bool _isCheckinLoaded;

	[ObservableProperty]
	private string _checkinStateGlyph = "\ue730";

	[ObservableProperty]
	private SolidColorBrush _checkinStateBrush = new SolidColorBrush(Colors.Gray);

	[ObservableProperty]
	private string _checkinStateTooltip = "Main_CheckinStateLoading".GetLocalized();

	[ObservableProperty]
	private ObservableCollection<BannerItem> _banners = new ObservableCollection<BannerItem>();

	[ObservableProperty]
	private ObservableCollection<PostItem> _activityPosts = new ObservableCollection<PostItem>();

	[ObservableProperty]
	private ObservableCollection<PostItem> _announcementPosts = new ObservableCollection<PostItem>();

	[ObservableProperty]
	private ObservableCollection<PostItem> _infoPosts = new ObservableCollection<PostItem>();

	[ObservableProperty]
	private ObservableCollection<SocialMediaItem> _socialMediaList = new ObservableCollection<SocialMediaItem>();

	[ObservableProperty]
	private bool _isNewsLoaded;

	private DispatcherQueueTimer _bannerTimer;

	private BannerItem _currentBanner;

	private readonly IHoyoverseContentService _contentService;

	private readonly IBackgroundRenderer _backgroundRenderer;

	private readonly IDevBuildDetectionService _devBuildDetectionService;

	private readonly ILocalSettingsService _localSettingsService;

	private readonly IHoyoverseCheckinService _checkinService;

	private readonly IUnifiedCheckinService _unifiedCheckinService;

	private readonly IGameLauncherService _gameLauncherService;

	private readonly INotificationService _notificationService;

	private readonly DailyNoteCardService _dailyNoteCardService;

	private readonly GameSessionService _gameSessionService;

	private readonly DispatcherQueue _dispatcherQueue;

	[ObservableProperty]
	private int _currentResin;

	[ObservableProperty]
	private int _maxResin;

	[ObservableProperty]
	private string _resinRecoveryTime = "";

	[ObservableProperty]
	private int _finishedTaskNum;

	[ObservableProperty]
	private int _totalTaskNum;

	[ObservableProperty]
	private int _currentHomeCoin;

	[ObservableProperty]
	private int _maxHomeCoin;

	[ObservableProperty]
	private int _currentExpeditionNum;

	[ObservableProperty]
	private int _maxExpeditionNum;

	[ObservableProperty]
	private bool _isTransformerObtained;

	[ObservableProperty]
	private string _transformerRecoveryTime = "";

	[ObservableProperty]
	private Visibility _showResin;

	[ObservableProperty]
	private Visibility _showDailyTasks;

	[ObservableProperty]
	private Visibility _showHomeCoin;

	[ObservableProperty]
	private Visibility _showExpeditions;

	[ObservableProperty]
	private Visibility _showTransformer;

	[ObservableProperty]
	private bool _isDailyNoteLoaded;

	[ObservableProperty]
	private string _dailyNoteStatus = "Home_NoData".GetLocalized();

	private int _dailyNoteVersion;

	[ObservableProperty]
	private bool _isGameNotLaunching;

	[ObservableProperty]
	private string _launchButtonText = "LaunchBtn_SelectPath".GetLocalized();

	[ObservableProperty]
	private bool _isLaunchButtonEnabled = true;

	[ObservableProperty]
	[NotifyPropertyChangedFor("ShowPredownloadButton")]
	private bool _isGameLaunching;

	[ObservableProperty]
	[NotifyPropertyChangedFor("ShowPredownloadButton")]
	private bool _isGameRunning;

	private const string UpdateGameGlyph = "\ue896";

	[ObservableProperty]
	[NotifyPropertyChangedFor("LaunchButtonIconSize")]
	private string _launchButtonIcon = "\ue768";

	private List<string> _cachedProcessNames;

	private CancellationTokenSource _gameMonitoringCts;

	private bool _cachedGameRunning;

	private DateTimeOffset _lastGameProcessCheck = DateTimeOffset.MinValue;

	private CancellationTokenSource _launchCts;

	private DateTime _lastLaunchButtonPressTime = DateTime.MinValue;

	private static readonly TimeSpan LaunchButtonCooldown = TimeSpan.FromSeconds(1.0);

	private InstalledGame? _checkedGame;

	private bool _gameNeedsUpdate;

	private HomePredownloadOffer? _predownloadOffer;

	private Task _gameUpdateCheck = Task.CompletedTask;

	private DateTimeOffset? _nextGameUpdateCheck;

	private readonly Dictionary<string, GameUpdateWindow> _homeUpdateWindows = new Dictionary<string, GameUpdateWindow>(StringComparer.OrdinalIgnoreCase);

	private readonly Dictionary<string, GameUpdateWindow> _homePredownloadWindows = new Dictionary<string, GameUpdateWindow>(StringComparer.OrdinalIgnoreCase);

	[ObservableProperty]
	private bool _useInjection;

	[ObservableProperty]
	private string _injectionModule = "DLL";

	[ObservableProperty]
	private ObservableCollection<InjectionModuleInfo> _availableInjectionModules = new ObservableCollection<InjectionModuleInfo>();

	[ObservableProperty]
	private Visibility _presetCardVisibility = Visibility.Collapsed;

	[ObservableProperty]
	private ObservableCollection<PresetModel> _pinnedPresets = new ObservableCollection<PresetModel>();

	[ObservableProperty]
	private Visibility _widgetCardVisibility = Visibility.Collapsed;

	[ObservableProperty]
	private Visibility _widgetGachaVisibility;

	[ObservableProperty]
	private Visibility _widgetAchievementVisibility;

	[ObservableProperty]
	private Visibility _widgetInventoryVisibility;

	[ObservableProperty]
	private Visibility _widgetPlayerRoleVisibility;

	[ObservableProperty]
	private Visibility _widgetDailyNoteWindowVisibility;

	[ObservableProperty]
	private Visibility _widgetVideoVisibility;

	[ObservableProperty]
	private Visibility _widgetBBSVisibility;

	[ObservableProperty]
	private Brush _panelBackgroundBrush;

	[ObservableProperty]
	private double _infoCardHeight = 285.0;

	[ObservableProperty]
	private string _infoExpandIcon = "\ue70e";

	private bool _isInfoCardExpanded = true;

	private double _panelOpacityValue = 0.5;

	[ObservableProperty]
	private bool _isPanelExpanded = true;

	[ObservableProperty]
	private Visibility _gameNewsCardVisibility;

	[ObservableProperty]
	private Visibility _checkinCardVisibility;

	[ObservableProperty]
	private Visibility _dailyNoteCardVisibility;

	[ObservableProperty]
	private SolidColorBrush _launchButtonOverlayBrush = new SolidColorBrush(Colors.Transparent);

	[ObservableProperty]
	private SolidColorBrush _gameNewsCardTextBrush = new SolidColorBrush(Colors.White);

	[ObservableProperty]
	private SolidColorBrush _launchButtonTextBrush = new SolidColorBrush(Colors.White);

	[ObservableProperty]
	private SolidColorBrush _gameCheckinTextBrush = new SolidColorBrush(Colors.White);

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? homePredownloadCommand;

	public IAsyncRelayCommand<BackgroundUrlInfo> SelectSpecificBackgroundCommand { get; }

	public Visibility ImageVisibility
	{
		get
		{
			if (!IsVideoBackground)
			{
				return Visibility.Visible;
			}
			return Visibility.Collapsed;
		}
	}

	public Visibility VideoVisibility
	{
		get
		{
			if (!IsVideoBackground)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public string BackgroundTypeToggleText => "Main_WallpaperSwitch".GetLocalized();

	public IAsyncRelayCommand LoadBackgroundCommand { get; }

	public IRelayCommand ToggleBackgroundTypeCommand { get; }

	public IAsyncRelayCommand ExecuteCheckinCommand { get; }

	public Visibility ActivityListVisibility
	{
		get
		{
			if (IsNewsLoaded && ActivityPosts.Count <= 0)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility ActivityEmptyVisibility
	{
		get
		{
			if (!IsNewsLoaded || ActivityPosts.Count != 0)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility AnnouncementListVisibility
	{
		get
		{
			if (IsNewsLoaded && AnnouncementPosts.Count <= 0)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility AnnouncementEmptyVisibility
	{
		get
		{
			if (!IsNewsLoaded || AnnouncementPosts.Count != 0)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility InfoListVisibility
	{
		get
		{
			if (IsNewsLoaded && InfoPosts.Count <= 0)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility InfoEmptyVisibility
	{
		get
		{
			if (!IsNewsLoaded || InfoPosts.Count != 0)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public string CurrentDayText => DateTime.Now.Day.ToString();

	public BannerItem CurrentBanner
	{
		get
		{
			return _currentBanner;
		}
		set
		{
			SetProperty(ref _currentBanner, value, "CurrentBanner");
		}
	}

	public double LaunchButtonIconSize => (LaunchButtonIcon == "\ue896") ? 18 : 20;

	public IAsyncRelayCommand LaunchGameCommand { get; }

	public IAsyncRelayCommand HomeGameCommand { get; }

	public bool ShowPredownloadButton
	{
		get
		{
			HomePredownloadOffer? predownloadOffer = _predownloadOffer;
			if (predownloadOffer != null && predownloadOffer.NeedsDownload && !IsGameLaunching)
			{
				return !IsGameRunning;
			}
			return false;
		}
	}

	public IRelayCommand<InjectionModuleInfo> SelectInjectionModuleCommand { get; }

	public bool IsPinnedPresetsEmpty => PinnedPresets.Count == 0;

	public IAsyncRelayCommand OpenPresetManagerCommand { get; }

	public IRelayCommand<PresetModel> QuickSwitchPresetCommand { get; }

	public IRelayCommand TogglePanelCommand { get; }

	public IRelayCommand ToggleInfoCardCommand { get; }

	public IAsyncRelayCommand OpenScreenshotFolderCommand { get; }

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public ImageSource BackgroundImageSource
	{
		get
		{
			return _backgroundImageSource;
		}
		[MemberNotNull("_backgroundImageSource")]
		set
		{
			if (!EqualityComparer<ImageSource>.Default.Equals(_backgroundImageSource, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.BackgroundImageSource);
				_backgroundImageSource = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.BackgroundImageSource);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public MediaPlayer BackgroundVideoPlayer
	{
		get
		{
			return _backgroundVideoPlayer;
		}
		[MemberNotNull("_backgroundVideoPlayer")]
		set
		{
			if (!EqualityComparer<MediaPlayer>.Default.Equals(_backgroundVideoPlayer, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.BackgroundVideoPlayer);
				_backgroundVideoPlayer = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.BackgroundVideoPlayer);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsVideoBackground
	{
		get
		{
			return _isVideoBackground;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isVideoBackground, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsVideoBackground);
				_isVideoBackground = value;
				OnIsVideoBackgroundChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsVideoBackground);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsBackgroundLoading
	{
		get
		{
			return _isBackgroundLoading;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isBackgroundLoading, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsBackgroundLoading);
				_isBackgroundLoading = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsBackgroundLoading);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string CustomBackgroundPath
	{
		get
		{
			return _customBackgroundPath;
		}
		[MemberNotNull("_customBackgroundPath")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_customBackgroundPath, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CustomBackgroundPath);
				_customBackgroundPath = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CustomBackgroundPath);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool HasCustomBackground
	{
		get
		{
			return _hasCustomBackground;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_hasCustomBackground, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HasCustomBackground);
				_hasCustomBackground = value;
				OnHasCustomBackgroundChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HasCustomBackground);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public ObservableCollection<BackgroundUrlInfo> AvailableBackgrounds
	{
		get
		{
			return _availableBackgrounds;
		}
		[MemberNotNull("_availableBackgrounds")]
		set
		{
			if (!EqualityComparer<ObservableCollection<BackgroundUrlInfo>>.Default.Equals(_availableBackgrounds, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AvailableBackgrounds);
				_availableBackgrounds = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AvailableBackgrounds);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool PreferVideoBackground
	{
		get
		{
			return _preferVideoBackground;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_preferVideoBackground, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.PreferVideoBackground);
				_preferVideoBackground = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.PreferVideoBackground);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsBackgroundToggleEnabled
	{
		get
		{
			return _isBackgroundToggleEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isBackgroundToggleEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsBackgroundToggleEnabled);
				_isBackgroundToggleEnabled = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsBackgroundToggleEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string CheckinStatusText
	{
		get
		{
			return _checkinStatusText;
		}
		[MemberNotNull("_checkinStatusText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_checkinStatusText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CheckinStatusText);
				_checkinStatusText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CheckinStatusText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsCheckinButtonEnabled
	{
		get
		{
			return _isCheckinButtonEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isCheckinButtonEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsCheckinButtonEnabled);
				_isCheckinButtonEnabled = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsCheckinButtonEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string CheckinButtonText
	{
		get
		{
			return _checkinButtonText;
		}
		[MemberNotNull("_checkinButtonText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_checkinButtonText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CheckinButtonText);
				_checkinButtonText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CheckinButtonText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string CheckinSummary
	{
		get
		{
			return _checkinSummary;
		}
		[MemberNotNull("_checkinSummary")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_checkinSummary, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CheckinSummary);
				_checkinSummary = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CheckinSummary);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsCheckinLoaded
	{
		get
		{
			return _isCheckinLoaded;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isCheckinLoaded, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsCheckinLoaded);
				_isCheckinLoaded = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsCheckinLoaded);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string CheckinStateGlyph
	{
		get
		{
			return _checkinStateGlyph;
		}
		[MemberNotNull("_checkinStateGlyph")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_checkinStateGlyph, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CheckinStateGlyph);
				_checkinStateGlyph = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CheckinStateGlyph);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public SolidColorBrush CheckinStateBrush
	{
		get
		{
			return _checkinStateBrush;
		}
		[MemberNotNull("_checkinStateBrush")]
		set
		{
			if (!EqualityComparer<SolidColorBrush>.Default.Equals(_checkinStateBrush, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CheckinStateBrush);
				_checkinStateBrush = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CheckinStateBrush);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string CheckinStateTooltip
	{
		get
		{
			return _checkinStateTooltip;
		}
		[MemberNotNull("_checkinStateTooltip")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_checkinStateTooltip, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CheckinStateTooltip);
				_checkinStateTooltip = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CheckinStateTooltip);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public ObservableCollection<BannerItem> Banners
	{
		get
		{
			return _banners;
		}
		[MemberNotNull("_banners")]
		set
		{
			if (!EqualityComparer<ObservableCollection<BannerItem>>.Default.Equals(_banners, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Banners);
				_banners = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Banners);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public ObservableCollection<PostItem> ActivityPosts
	{
		get
		{
			return _activityPosts;
		}
		[MemberNotNull("_activityPosts")]
		set
		{
			if (!EqualityComparer<ObservableCollection<PostItem>>.Default.Equals(_activityPosts, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ActivityPosts);
				_activityPosts = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ActivityPosts);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public ObservableCollection<PostItem> AnnouncementPosts
	{
		get
		{
			return _announcementPosts;
		}
		[MemberNotNull("_announcementPosts")]
		set
		{
			if (!EqualityComparer<ObservableCollection<PostItem>>.Default.Equals(_announcementPosts, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AnnouncementPosts);
				_announcementPosts = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AnnouncementPosts);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public ObservableCollection<PostItem> InfoPosts
	{
		get
		{
			return _infoPosts;
		}
		[MemberNotNull("_infoPosts")]
		set
		{
			if (!EqualityComparer<ObservableCollection<PostItem>>.Default.Equals(_infoPosts, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.InfoPosts);
				_infoPosts = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.InfoPosts);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public ObservableCollection<SocialMediaItem> SocialMediaList
	{
		get
		{
			return _socialMediaList;
		}
		[MemberNotNull("_socialMediaList")]
		set
		{
			if (!EqualityComparer<ObservableCollection<SocialMediaItem>>.Default.Equals(_socialMediaList, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SocialMediaList);
				_socialMediaList = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SocialMediaList);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsNewsLoaded
	{
		get
		{
			return _isNewsLoaded;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isNewsLoaded, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsNewsLoaded);
				_isNewsLoaded = value;
				OnIsNewsLoadedChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsNewsLoaded);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public int CurrentResin
	{
		get
		{
			return _currentResin;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(_currentResin, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CurrentResin);
				_currentResin = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CurrentResin);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public int MaxResin
	{
		get
		{
			return _maxResin;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(_maxResin, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.MaxResin);
				_maxResin = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.MaxResin);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string ResinRecoveryTime
	{
		get
		{
			return _resinRecoveryTime;
		}
		[MemberNotNull("_resinRecoveryTime")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_resinRecoveryTime, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ResinRecoveryTime);
				_resinRecoveryTime = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ResinRecoveryTime);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public int FinishedTaskNum
	{
		get
		{
			return _finishedTaskNum;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(_finishedTaskNum, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.FinishedTaskNum);
				_finishedTaskNum = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.FinishedTaskNum);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public int TotalTaskNum
	{
		get
		{
			return _totalTaskNum;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(_totalTaskNum, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.TotalTaskNum);
				_totalTaskNum = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.TotalTaskNum);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public int CurrentHomeCoin
	{
		get
		{
			return _currentHomeCoin;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(_currentHomeCoin, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CurrentHomeCoin);
				_currentHomeCoin = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CurrentHomeCoin);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public int MaxHomeCoin
	{
		get
		{
			return _maxHomeCoin;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(_maxHomeCoin, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.MaxHomeCoin);
				_maxHomeCoin = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.MaxHomeCoin);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public int CurrentExpeditionNum
	{
		get
		{
			return _currentExpeditionNum;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(_currentExpeditionNum, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CurrentExpeditionNum);
				_currentExpeditionNum = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CurrentExpeditionNum);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public int MaxExpeditionNum
	{
		get
		{
			return _maxExpeditionNum;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(_maxExpeditionNum, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.MaxExpeditionNum);
				_maxExpeditionNum = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.MaxExpeditionNum);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsTransformerObtained
	{
		get
		{
			return _isTransformerObtained;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isTransformerObtained, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsTransformerObtained);
				_isTransformerObtained = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsTransformerObtained);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string TransformerRecoveryTime
	{
		get
		{
			return _transformerRecoveryTime;
		}
		[MemberNotNull("_transformerRecoveryTime")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_transformerRecoveryTime, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.TransformerRecoveryTime);
				_transformerRecoveryTime = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.TransformerRecoveryTime);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public Visibility ShowResin
	{
		get
		{
			return _showResin;
		}
		set
		{
			if (!EqualityComparer<Visibility>.Default.Equals(_showResin, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ShowResin);
				_showResin = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ShowResin);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public Visibility ShowDailyTasks
	{
		get
		{
			return _showDailyTasks;
		}
		set
		{
			if (!EqualityComparer<Visibility>.Default.Equals(_showDailyTasks, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ShowDailyTasks);
				_showDailyTasks = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ShowDailyTasks);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public Visibility ShowHomeCoin
	{
		get
		{
			return _showHomeCoin;
		}
		set
		{
			if (!EqualityComparer<Visibility>.Default.Equals(_showHomeCoin, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ShowHomeCoin);
				_showHomeCoin = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ShowHomeCoin);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public Visibility ShowExpeditions
	{
		get
		{
			return _showExpeditions;
		}
		set
		{
			if (!EqualityComparer<Visibility>.Default.Equals(_showExpeditions, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ShowExpeditions);
				_showExpeditions = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ShowExpeditions);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public Visibility ShowTransformer
	{
		get
		{
			return _showTransformer;
		}
		set
		{
			if (!EqualityComparer<Visibility>.Default.Equals(_showTransformer, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ShowTransformer);
				_showTransformer = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ShowTransformer);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsDailyNoteLoaded
	{
		get
		{
			return _isDailyNoteLoaded;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isDailyNoteLoaded, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsDailyNoteLoaded);
				_isDailyNoteLoaded = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsDailyNoteLoaded);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string DailyNoteStatus
	{
		get
		{
			return _dailyNoteStatus;
		}
		[MemberNotNull("_dailyNoteStatus")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_dailyNoteStatus, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.DailyNoteStatus);
				_dailyNoteStatus = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.DailyNoteStatus);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsGameNotLaunching
	{
		get
		{
			return _isGameNotLaunching;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isGameNotLaunching, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsGameNotLaunching);
				_isGameNotLaunching = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsGameNotLaunching);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string LaunchButtonText
	{
		get
		{
			return _launchButtonText;
		}
		[MemberNotNull("_launchButtonText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_launchButtonText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.LaunchButtonText);
				_launchButtonText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.LaunchButtonText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsLaunchButtonEnabled
	{
		get
		{
			return _isLaunchButtonEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isLaunchButtonEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsLaunchButtonEnabled);
				_isLaunchButtonEnabled = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsLaunchButtonEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsGameLaunching
	{
		get
		{
			return _isGameLaunching;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isGameLaunching, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsGameLaunching);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ShowPredownloadButton);
				_isGameLaunching = value;
				OnIsGameLaunchingChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsGameLaunching);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ShowPredownloadButton);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsGameRunning
	{
		get
		{
			return _isGameRunning;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isGameRunning, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsGameRunning);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ShowPredownloadButton);
				_isGameRunning = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsGameRunning);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ShowPredownloadButton);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string LaunchButtonIcon
	{
		get
		{
			return _launchButtonIcon;
		}
		[MemberNotNull("_launchButtonIcon")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_launchButtonIcon, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.LaunchButtonIcon);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.LaunchButtonIconSize);
				_launchButtonIcon = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.LaunchButtonIcon);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.LaunchButtonIconSize);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool UseInjection
	{
		get
		{
			return _useInjection;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_useInjection, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.UseInjection);
				_useInjection = value;
				OnUseInjectionChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.UseInjection);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string InjectionModule
	{
		get
		{
			return _injectionModule;
		}
		[MemberNotNull("_injectionModule")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_injectionModule, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.InjectionModule);
				_injectionModule = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.InjectionModule);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public ObservableCollection<InjectionModuleInfo> AvailableInjectionModules
	{
		get
		{
			return _availableInjectionModules;
		}
		[MemberNotNull("_availableInjectionModules")]
		set
		{
			if (!EqualityComparer<ObservableCollection<InjectionModuleInfo>>.Default.Equals(_availableInjectionModules, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AvailableInjectionModules);
				_availableInjectionModules = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AvailableInjectionModules);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public Visibility PresetCardVisibility
	{
		get
		{
			return _presetCardVisibility;
		}
		set
		{
			if (!EqualityComparer<Visibility>.Default.Equals(_presetCardVisibility, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.PresetCardVisibility);
				_presetCardVisibility = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.PresetCardVisibility);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public ObservableCollection<PresetModel> PinnedPresets
	{
		get
		{
			return _pinnedPresets;
		}
		[MemberNotNull("_pinnedPresets")]
		set
		{
			if (!EqualityComparer<ObservableCollection<PresetModel>>.Default.Equals(_pinnedPresets, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.PinnedPresets);
				_pinnedPresets = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.PinnedPresets);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public Visibility WidgetCardVisibility
	{
		get
		{
			return _widgetCardVisibility;
		}
		set
		{
			if (!EqualityComparer<Visibility>.Default.Equals(_widgetCardVisibility, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.WidgetCardVisibility);
				_widgetCardVisibility = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.WidgetCardVisibility);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public Visibility WidgetGachaVisibility
	{
		get
		{
			return _widgetGachaVisibility;
		}
		set
		{
			if (!EqualityComparer<Visibility>.Default.Equals(_widgetGachaVisibility, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.WidgetGachaVisibility);
				_widgetGachaVisibility = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.WidgetGachaVisibility);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public Visibility WidgetAchievementVisibility
	{
		get
		{
			return _widgetAchievementVisibility;
		}
		set
		{
			if (!EqualityComparer<Visibility>.Default.Equals(_widgetAchievementVisibility, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.WidgetAchievementVisibility);
				_widgetAchievementVisibility = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.WidgetAchievementVisibility);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public Visibility WidgetInventoryVisibility
	{
		get
		{
			return _widgetInventoryVisibility;
		}
		set
		{
			if (!EqualityComparer<Visibility>.Default.Equals(_widgetInventoryVisibility, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.WidgetInventoryVisibility);
				_widgetInventoryVisibility = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.WidgetInventoryVisibility);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public Visibility WidgetPlayerRoleVisibility
	{
		get
		{
			return _widgetPlayerRoleVisibility;
		}
		set
		{
			if (!EqualityComparer<Visibility>.Default.Equals(_widgetPlayerRoleVisibility, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.WidgetPlayerRoleVisibility);
				_widgetPlayerRoleVisibility = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.WidgetPlayerRoleVisibility);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public Visibility WidgetDailyNoteWindowVisibility
	{
		get
		{
			return _widgetDailyNoteWindowVisibility;
		}
		set
		{
			if (!EqualityComparer<Visibility>.Default.Equals(_widgetDailyNoteWindowVisibility, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.WidgetDailyNoteWindowVisibility);
				_widgetDailyNoteWindowVisibility = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.WidgetDailyNoteWindowVisibility);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public Visibility WidgetVideoVisibility
	{
		get
		{
			return _widgetVideoVisibility;
		}
		set
		{
			if (!EqualityComparer<Visibility>.Default.Equals(_widgetVideoVisibility, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.WidgetVideoVisibility);
				_widgetVideoVisibility = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.WidgetVideoVisibility);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public Visibility WidgetBBSVisibility
	{
		get
		{
			return _widgetBBSVisibility;
		}
		set
		{
			if (!EqualityComparer<Visibility>.Default.Equals(_widgetBBSVisibility, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.WidgetBBSVisibility);
				_widgetBBSVisibility = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.WidgetBBSVisibility);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public Brush PanelBackgroundBrush
	{
		get
		{
			return _panelBackgroundBrush;
		}
		[MemberNotNull("_panelBackgroundBrush")]
		set
		{
			if (!EqualityComparer<Brush>.Default.Equals(_panelBackgroundBrush, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.PanelBackgroundBrush);
				_panelBackgroundBrush = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.PanelBackgroundBrush);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public double InfoCardHeight
	{
		get
		{
			return _infoCardHeight;
		}
		set
		{
			if (!EqualityComparer<double>.Default.Equals(_infoCardHeight, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.InfoCardHeight);
				_infoCardHeight = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.InfoCardHeight);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string InfoExpandIcon
	{
		get
		{
			return _infoExpandIcon;
		}
		[MemberNotNull("_infoExpandIcon")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_infoExpandIcon, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.InfoExpandIcon);
				_infoExpandIcon = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.InfoExpandIcon);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsPanelExpanded
	{
		get
		{
			return _isPanelExpanded;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isPanelExpanded, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsPanelExpanded);
				_isPanelExpanded = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsPanelExpanded);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public Visibility GameNewsCardVisibility
	{
		get
		{
			return _gameNewsCardVisibility;
		}
		set
		{
			if (!EqualityComparer<Visibility>.Default.Equals(_gameNewsCardVisibility, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.GameNewsCardVisibility);
				_gameNewsCardVisibility = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.GameNewsCardVisibility);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public Visibility CheckinCardVisibility
	{
		get
		{
			return _checkinCardVisibility;
		}
		set
		{
			if (!EqualityComparer<Visibility>.Default.Equals(_checkinCardVisibility, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CheckinCardVisibility);
				_checkinCardVisibility = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CheckinCardVisibility);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public Visibility DailyNoteCardVisibility
	{
		get
		{
			return _dailyNoteCardVisibility;
		}
		set
		{
			if (!EqualityComparer<Visibility>.Default.Equals(_dailyNoteCardVisibility, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.DailyNoteCardVisibility);
				_dailyNoteCardVisibility = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.DailyNoteCardVisibility);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public SolidColorBrush LaunchButtonOverlayBrush
	{
		get
		{
			return _launchButtonOverlayBrush;
		}
		[MemberNotNull("_launchButtonOverlayBrush")]
		set
		{
			if (!EqualityComparer<SolidColorBrush>.Default.Equals(_launchButtonOverlayBrush, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.LaunchButtonOverlayBrush);
				_launchButtonOverlayBrush = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.LaunchButtonOverlayBrush);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public SolidColorBrush GameNewsCardTextBrush
	{
		get
		{
			return _gameNewsCardTextBrush;
		}
		[MemberNotNull("_gameNewsCardTextBrush")]
		set
		{
			if (!EqualityComparer<SolidColorBrush>.Default.Equals(_gameNewsCardTextBrush, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.GameNewsCardTextBrush);
				_gameNewsCardTextBrush = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.GameNewsCardTextBrush);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public SolidColorBrush LaunchButtonTextBrush
	{
		get
		{
			return _launchButtonTextBrush;
		}
		[MemberNotNull("_launchButtonTextBrush")]
		set
		{
			if (!EqualityComparer<SolidColorBrush>.Default.Equals(_launchButtonTextBrush, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.LaunchButtonTextBrush);
				_launchButtonTextBrush = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.LaunchButtonTextBrush);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public SolidColorBrush GameCheckinTextBrush
	{
		get
		{
			return _gameCheckinTextBrush;
		}
		[MemberNotNull("_gameCheckinTextBrush")]
		set
		{
			if (!EqualityComparer<SolidColorBrush>.Default.Equals(_gameCheckinTextBrush, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.GameCheckinTextBrush);
				_gameCheckinTextBrush = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.GameCheckinTextBrush);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand HomePredownloadCommand => homePredownloadCommand ?? (homePredownloadCommand = new AsyncRelayCommand(HomePredownloadAsync));

	public event Action<bool> InfoCardToggledRequested;

	private async Task LoadAvailableBackgroundsAsync()
	{
		_ = 2;
		try
		{
			object obj = await _localSettingsService.ReadSettingAsync("BackgroundServer");
			ServerType server = ((obj != null) ? ((ServerType)Convert.ToInt32(obj)) : ServerType.CN);
			List<BackgroundUrlInfo> backgrounds = await App.GetService<IHoyoverseBackgroundService>().GetAvailableBackgroundsAsync(server);
			List<BackgroundUrlInfo> visibleBackgrounds = backgrounds.Where((BackgroundUrlInfo b) => _devBuildDetectionService.IsDevBuild || !b.IsVideo).ToList();
			await UpdateUI(delegate
			{
				AvailableBackgrounds.Clear();
				foreach (BackgroundUrlInfo item in visibleBackgrounds)
				{
					AvailableBackgrounds.Add(item);
				}
			});
			IEnumerable<string> imageUrls = from b in backgrounds
				where !b.IsVideo && !string.IsNullOrEmpty(b.Url)
				select b.Url;
			_backgroundRenderer.PreloadImageBackgroundsAsync(imageUrls);
		}
		catch (Exception)
		{
		}
	}

	private async Task SelectSpecificBackgroundAsync(BackgroundUrlInfo info)
	{
		if (info != null)
		{
			if (info.IsVideo && !_devBuildDetectionService.IsDevBuild)
			{
				_notificationService.Show("Main_LiveWallpaper".GetLocalized(), "Main_LiveWallpaperNotSupported".GetLocalized(), NotificationType.Warning);
				return;
			}
			await _localSettingsService.SaveSettingAsync("IsRandomBackgroundEnabled", value: false);
			await _localSettingsService.SaveSettingAsync("IsBingBackgroundEnabled", value: false);
			await _localSettingsService.SaveSettingAsync("IsBackgroundSlideshowEnabled", value: false);
			await _localSettingsService.SaveSettingAsync("IsBackgroundEnabled", value: false);
			RandomBackgroundService.ClearCache();
			await _localSettingsService.SaveSettingAsync("SelectedOnlineBackgroundUrl", info.Url);
			await _localSettingsService.SaveSettingAsync("SelectedOnlineBackgroundIsVideo", info.IsVideo);
			WeakReferenceMessenger.Default.Send(new BackgroundRefreshMessage());
		}
	}

	public async Task LoadCustomBackgroundPathAsync()
	{
		object obj = await _localSettingsService.ReadSettingAsync("CustomBackgroundPath");
		if (obj != null)
		{
			CustomBackgroundPath = obj.ToString();
			HasCustomBackground = File.Exists(CustomBackgroundPath);
		}
		else
		{
			HasCustomBackground = false;
		}
		IsBackgroundToggleEnabled = !HasCustomBackground;
	}

	private async Task SwitchToStaticBackgroundOnVersionChangeAsync()
	{
		_ = 3;
		try
		{
			string currentVersion = Assembly.GetEntryAssembly()?.GetName().Version?.ToString() ?? "";
			string text = (await _localSettingsService.ReadSettingAsync("LastAppVersion"))?.ToString() ?? "";
			if (!string.IsNullOrEmpty(text) && text != currentVersion && PreferVideoBackground)
			{
				PreferVideoBackground = false;
				await _localSettingsService.SaveSettingAsync("PreferVideoBackground", value: false);
				await _localSettingsService.SaveSettingAsync("UserPreferVideoBackground", value: false);
			}
			await _localSettingsService.SaveSettingAsync("LastAppVersion", currentVersion);
		}
		catch (Exception)
		{
		}
	}

	private async Task LoadBackgroundAsync()
	{
		await UpdateUI(delegate
		{
			IsBackgroundLoading = true;
		});
		try
		{
			BackgroundRenderResult bgResult = null;
			if (HasCustomBackground && !string.IsNullOrEmpty(CustomBackgroundPath) && File.Exists(CustomBackgroundPath))
			{
				bgResult = await _backgroundRenderer.GetCustomBackgroundAsync(CustomBackgroundPath);
			}
			if (bgResult == null)
			{
				object obj = await _localSettingsService.ReadSettingAsync("BackgroundServerKey");
				ServerType server = ServerType.CN;
				try
				{
					if (obj != null)
					{
						server = (ServerType)Convert.ToInt32(obj);
					}
				}
				catch
				{
				}
				bool preferVideo = PreferVideoBackground && _devBuildDetectionService.IsDevBuild;
				bgResult = await _backgroundRenderer.GetBackgroundAsync(server, preferVideo);
			}
			if (bgResult == null)
			{
				bgResult = await _backgroundRenderer.GetFallbackBackgroundAsync();
			}
			await UpdateUI(delegate
			{
				if (bgResult != null)
				{
					ClearBackground();
					if (bgResult.IsVideo && bgResult.VideoSource != null && _devBuildDetectionService.IsDevBuild)
					{
						SetupVideoPlayer(bgResult.VideoSource, bgResult.VideoStream);
					}
					else
					{
						BackgroundImageSource = bgResult.ImageSource;
					}
				}
			});
		}
		catch (Exception ex)
		{
			_ = ex;
			BackgroundRenderResult fallback = await _backgroundRenderer.GetFallbackBackgroundAsync();
			if (fallback != null)
			{
				await UpdateUI(delegate
				{
					ClearBackground();
					BackgroundImageSource = fallback.ImageSource;
				});
			}
		}
		finally
		{
			await UpdateUI(delegate
			{
				IsBackgroundLoading = false;
			});
		}
	}

	private void SetupVideoPlayer(MediaSource source, InMemoryRandomAccessStream stream)
	{
		_backgroundVideoStream = stream;
		if (BackgroundVideoPlayer == null)
		{
			BackgroundVideoPlayer = MediaPlayerHelper.CreateLoopingMutedPlayer();
			BackgroundVideoPlayer.MediaFailed += BackgroundVideoPlayer_MediaFailed;
		}
		BackgroundVideoPlayer.Source = source;
		BackgroundVideoPlayer.Play();
		IsVideoBackground = true;
	}

	private void ClearBackground()
	{
		BackgroundImageSource = null;
		if (BackgroundVideoPlayer != null)
		{
			BackgroundVideoPlayer.Pause();
			BackgroundVideoPlayer.MediaFailed -= BackgroundVideoPlayer_MediaFailed;
			try
			{
				BackgroundVideoPlayer.Dispose();
			}
			catch
			{
			}
			BackgroundVideoPlayer = null;
		}
		_backgroundVideoStream?.Dispose();
		_backgroundVideoStream = null;
		IsVideoBackground = false;
	}

	private void BackgroundVideoPlayer_MediaFailed(MediaPlayer sender, MediaPlayerFailedEventArgs args)
	{
	}

	private void ToggleBackgroundType()
	{
		if (!_devBuildDetectionService.IsDevBuild)
		{
			_notificationService.Show("Main_LiveWallpaper".GetLocalized(), "Main_LiveWallpaperNotSupported".GetLocalized(), NotificationType.Warning);
			return;
		}
		PreferVideoBackground = !PreferVideoBackground;
		OnPropertyChanged("BackgroundTypeToggleText");
		_localSettingsService.SaveSettingAsync("UserPreferVideoBackground", PreferVideoBackground);
		_localSettingsService.SaveSettingAsync("PreferVideoBackground", PreferVideoBackground);
		WeakReferenceMessenger.Default.Send(new BackgroundRefreshMessage());
	}

	private void UpdateCheckinIconState(string statusText)
	{
		if (!string.IsNullOrEmpty(statusText) && (statusText.Contains("成功") || statusText.Contains("已") || statusText == "Success" || statusText == "Checkin_Signed".GetLocalized()))
		{
			CheckinStateGlyph = "\ue73e";
			CheckinStateBrush = new SolidColorBrush(Colors.LightGreen);
			CheckinStateTooltip = "Checkin_Signed".GetLocalized();
		}
		else
		{
			CheckinStateGlyph = "\ue8d0";
			CheckinStateBrush = new SolidColorBrush(Colors.Gray)
			{
				Opacity = 0.8
			};
			CheckinStateTooltip = "Checkin_Unsigned".GetLocalized();
		}
		IsCheckinButtonEnabled = true;
		CheckinButtonText = "Checkin_SignNow".GetLocalized();
	}

	private async Task LoadCheckinStatusAsync()
	{
		if (_localSettingsService == null)
		{
			return;
		}
		int version = ++_checkinStatusVersion;
		IsCheckinLoaded = false;
		CheckinStatusText = "Checkin_LoadingStatus".GetLocalized();
		CheckinSummary = "";
		CheckinStateGlyph = "\ue730";
		CheckinStateBrush = new SolidColorBrush(Colors.Gray);
		object obj = await _localSettingsService.ReadSettingAsync("IsInternationalAccount");
		_isInternationalAccount = obj != null && obj.ToString().ToLower() == "true";
		try
		{
			GameRoleService roleService = App.GetService<GameRoleService>();
			string activeAccountId = App.GetService<AccountManager>().ActiveAccountId;
			await TryAutoCheckinAsync(version, activeAccountId);
			if (version != _checkinStatusVersion)
			{
				return;
			}
			SelectedGameRole selected = await roleService.GetCurrentAsync();
			if (version != _checkinStatusVersion)
			{
				return;
			}
			if (selected == null)
			{
				CheckinStatusText = "Checkin_NotLoggedIn".GetLocalized();
				CheckinSummary = "Checkin_PleaseLogin".GetLocalized();
				UpdateCheckinIconState("Fail");
				IsCheckinLoaded = true;
				return;
			}
			var (text, checkinSummary) = await _checkinService.GetCheckinStatusAsync(selected.Role.game_uid, selected.Cookies, selected.ServerType);
			if (version == _checkinStatusVersion && roleService.IsCurrent(selected))
			{
				CheckinStatusText = text;
				CheckinSummary = checkinSummary;
				UpdateCheckinIconState(text);
				IsCheckinLoaded = true;
			}
		}
		catch (Exception ex)
		{
			if (version == _checkinStatusVersion)
			{
				CheckinStatusText = "Checkin_LoadFailed".GetLocalized();
				CheckinSummary = ex.Message;
				UpdateCheckinIconState("Fail");
				IsCheckinLoaded = true;
			}
		}
	}

	private async Task TryAutoCheckinAsync(int version, string? accountId)
	{
		if (!_hasAttemptedAutoCheckin && accountId != null)
		{
			object obj = await _localSettingsService.ReadSettingAsync("IsAutoCheckinEnabled");
			if (!_hasAttemptedAutoCheckin && version == _checkinStatusVersion && !(App.GetService<AccountManager>().ActiveAccountId != accountId) && bool.TryParse(obj?.ToString(), out var result) && result)
			{
				_hasAttemptedAutoCheckin = true;
				await ExecuteCheckinAsync(automatic: true);
			}
		}
	}

	private Task ExecuteCheckinAsync()
	{
		return ExecuteCheckinAsync(automatic: false);
	}

	private async Task ExecuteCheckinAsync(bool automatic)
	{
		IsCheckinButtonEnabled = false;
		CheckinButtonText = "Checkin_CheckingIn".GetLocalized();
		CheckinStatusText = "Checkin_CheckingIn".GetLocalized();
		CheckinSummary = "Checkin_Executing".GetLocalized();
		try
		{
			try
			{
				Progress<string> progress = new Progress<string>(delegate(string msg)
				{
					_dispatcherQueue.TryEnqueue(delegate
					{
						CheckinButtonText = "Checkin_CheckingIn".GetLocalized();
						CheckinSummary = msg;
					});
				});
				UnifiedCheckinResult unifiedCheckinResult = await _unifiedCheckinService.ExecuteAllCheckinsAsync(progress);
				if (automatic && !unifiedCheckinResult.HasNewCheckinResults)
				{
					goto end_IL_006c;
				}
				CheckinStatusText = (unifiedCheckinResult.OverallSuccess ? "Checkin_Complete".GetLocalized() : "Checkin_PartialFailed".GetLocalized());
				CheckinSummary = unifiedCheckinResult.SummaryMessage;
				UpdateCheckinIconState(unifiedCheckinResult.OverallSuccess ? "Success" : "Fail");
				string title = unifiedCheckinResult.NotificationType switch
				{
					NotificationType.Success => "Checkin_Complete".GetLocalized(), 
					NotificationType.Warning => "Checkin_PartialFailed".GetLocalized(), 
					_ => "Account_CheckinFailed".GetLocalized(), 
				};
				_notificationService.Show(title, unifiedCheckinResult.GetDetailedSummary(), unifiedCheckinResult.NotificationType);
				goto end_IL_0066;
				end_IL_006c:;
			}
			catch (Exception ex)
			{
				CheckinStatusText = "Checkin_ExecuteFailed".GetLocalized();
				CheckinSummary = ex.Message;
				UpdateCheckinIconState("Fail");
				_notificationService.Show("Account_CheckinException".GetLocalized(), ex.Message, NotificationType.Error, 3000);
				goto end_IL_0066;
			}
			end_IL_0066:;
		}
		finally
		{
			if (!automatic)
			{
				await Task.Delay(2000);
				await LoadCheckinStatusAsync();
			}
		}
	}

	private void NotifyNewsEmptyStates()
	{
		OnPropertyChanged("ActivityListVisibility");
		OnPropertyChanged("ActivityEmptyVisibility");
		OnPropertyChanged("AnnouncementListVisibility");
		OnPropertyChanged("AnnouncementEmptyVisibility");
		OnPropertyChanged("InfoListVisibility");
		OnPropertyChanged("InfoEmptyVisibility");
	}

	private async Task LoadContentAsync()
	{
		if (Banners != null && Banners.Count > 0)
		{
			if (CurrentBanner == null)
			{
				CurrentBanner = Banners[0];
			}
			_bannerTimer?.Start();
			IsNewsLoaded = true;
			NotifyNewsEmptyStates();
			return;
		}
		try
		{
			object obj = await _localSettingsService.ReadSettingAsync("BackgroundServer");
			ServerType server = ((obj != null) ? ((ServerType)Convert.ToInt32(obj)) : ServerType.CN);
			ContentInfo content = await _contentService.GetGameContentAsync(server);
			if (content == null)
			{
				await UpdateUI(delegate
				{
					IsNewsLoaded = true;
					NotifyNewsEmptyStates();
				});
				return;
			}
			await UpdateUI(delegate
			{
				_bannerTimer?.Stop();
				CurrentBanner = null;
				Banners.Clear();
				BannerItem[] array = content.Banners ?? Array.Empty<BannerItem>();
				foreach (BannerItem item in array)
				{
					Banners.Add(item);
				}
				PostItem[] source = content.Posts ?? Array.Empty<PostItem>();
				ActivityPosts.Clear();
				foreach (PostItem item3 in source.Where((PostItem p) => p.Type == "POST_TYPE_ACTIVITY"))
				{
					ActivityPosts.Add(item3);
				}
				AnnouncementPosts.Clear();
				foreach (PostItem item4 in source.Where((PostItem p) => p.Type == "POST_TYPE_ANNOUNCE"))
				{
					AnnouncementPosts.Add(item4);
				}
				InfoPosts.Clear();
				foreach (PostItem item5 in source.Where((PostItem p) => p.Type == "POST_TYPE_INFO"))
				{
					InfoPosts.Add(item5);
				}
				SocialMediaList.Clear();
				SocialMediaItem[] array2 = content.SocialMediaList ?? Array.Empty<SocialMediaItem>();
				foreach (SocialMediaItem item2 in array2)
				{
					SocialMediaList.Add(item2);
				}
				IsNewsLoaded = true;
				NotifyNewsEmptyStates();
				if (Banners.Count > 0)
				{
					_dispatcherQueue.TryEnqueue(async delegate
					{
						try
						{
							await Task.Delay(50);
							if (Banners.Count > 0)
							{
								CurrentBanner = Banners[0];
								_bannerTimer?.Start();
							}
						}
						catch (Exception)
						{
						}
					});
				}
			});
		}
		catch (Exception ex)
		{
			_ = ex;
			await UpdateUI(delegate
			{
				IsNewsLoaded = true;
				NotifyNewsEmptyStates();
			});
		}
	}

	private void RotateBanner()
	{
		if (Banners == null || Banners.Count < 2)
		{
			return;
		}
		if (CurrentBanner == null)
		{
			CurrentBanner = Banners[0];
			return;
		}
		try
		{
			int num = Banners.IndexOf(CurrentBanner);
			if (num == -1)
			{
				num = 0;
			}
			int index = (num + 1) % Banners.Count;
			CurrentBanner = Banners[index];
		}
		catch (Exception)
		{
		}
	}

	public MainViewModel(IHoyoverseBackgroundService backgroundService, IHoyoverseContentService contentService, IBackgroundRenderer backgroundRenderer, IDevBuildDetectionService devBuildDetectionService, ILocalSettingsService localSettingsService, IHoyoverseCheckinService checkinService, IUnifiedCheckinService unifiedCheckinService, IGameLauncherService gameLauncherService, ILauncherService launcherService, INavigationService navigationService, INotificationService notificationService, DailyNoteCardService dailyNoteCardService, GameSessionService gameSessionService)
	{
		_contentService = contentService;
		_backgroundRenderer = backgroundRenderer;
		_devBuildDetectionService = devBuildDetectionService;
		_localSettingsService = localSettingsService;
		_checkinService = checkinService;
		_unifiedCheckinService = unifiedCheckinService;
		_gameLauncherService = gameLauncherService;
		_notificationService = notificationService;
		_dailyNoteCardService = dailyNoteCardService;
		_gameSessionService = gameSessionService;
		_dispatcherQueue = App.MainWindow.DispatcherQueue;
		WeakReferenceMessenger.Default.Register<TextStyleChangedMessage>(this, async delegate
		{
			await LoadTextStylesAsync();
		});
		WeakReferenceMessenger.Default.Register<CardVisibilityChangedMessage>(this, async delegate
		{
			await LoadCardVisibilityAsync();
		});
		WeakReferenceMessenger.Default.Register<AccountChangedMessage>(this, async delegate
		{
			await ClearDailyNoteDataAsync();
			await Task.WhenAll(LoadDailyNoteAsync(force: true), LoadCheckinStatusAsync());
		});
		WeakReferenceMessenger.Default.Register(this, delegate(object r, GameRoleChangedMessage m)
		{
			_dispatcherQueue.TryEnqueue(async delegate
			{
				if (!(App.GetService<AccountManager>().ActiveAccountId != m.AccountId))
				{
					await ClearDailyNoteDataAsync();
					await Task.WhenAll(LoadDailyNoteAsync(force: true), LoadCheckinStatusAsync());
				}
			});
		});
		WeakReferenceMessenger.Default.Register(this, delegate(object r, GameRolesUpdatedMessage m)
		{
			_dispatcherQueue.TryEnqueue(async delegate
			{
				AccountEntry activeAccountEntry = App.GetService<AccountManager>().GetActiveAccountEntry();
				if (!(activeAccountEntry?.Id != m.AccountId) && GameRoleSelection.Current(activeAccountEntry) == null)
				{
					await ClearDailyNoteDataAsync();
					await Task.WhenAll(LoadDailyNoteAsync(force: true), LoadCheckinStatusAsync());
				}
			});
		});
		WeakReferenceMessenger.Default.Register(this, async delegate(object r, DevBuildDetectionCompletedMessage m)
		{
			if (m.Value)
			{
				await LoadAvailableBackgroundsAsync();
				await LoadBackgroundAsync();
			}
			else
			{
				if (PreferVideoBackground)
				{
					PreferVideoBackground = false;
					await _localSettingsService.SaveSettingAsync("PreferVideoBackground", value: false);
					await _localSettingsService.SaveSettingAsync("UserPreferVideoBackground", value: false);
				}
				await LoadAvailableBackgroundsAsync();
				await LoadBackgroundAsync();
			}
		});
		_bannerTimer = _dispatcherQueue.CreateTimer();
		_bannerTimer.Interval = TimeSpan.FromSeconds(5.0);
		_bannerTimer.Tick += delegate
		{
			RotateBanner();
		};
		LoadBackgroundCommand = new AsyncRelayCommand(LoadBackgroundAsync);
		TogglePanelCommand = new RelayCommand(delegate
		{
			IsPanelExpanded = !IsPanelExpanded;
		});
		ToggleInfoCardCommand = new RelayCommand(ToggleInfoCard);
		ToggleBackgroundTypeCommand = new RelayCommand(ToggleBackgroundType);
		ExecuteCheckinCommand = new AsyncRelayCommand(ExecuteCheckinAsync);
		LaunchGameCommand = new AsyncRelayCommand(() => LaunchGameAsync(fromHome: false), AsyncRelayCommandOptions.AllowConcurrentExecutions);
		HomeGameCommand = new AsyncRelayCommand(() => LaunchGameAsync(fromHome: true), AsyncRelayCommandOptions.AllowConcurrentExecutions);
		OpenScreenshotFolderCommand = new AsyncRelayCommand(OpenScreenshotFolderAsync);
		SelectSpecificBackgroundCommand = new AsyncRelayCommand<BackgroundUrlInfo>(SelectSpecificBackgroundAsync);
		OpenPresetManagerCommand = new AsyncRelayCommand(OpenPresetManagerAsync);
		QuickSwitchPresetCommand = new RelayCommand<PresetModel>(QuickSwitchPreset);
		SelectInjectionModuleCommand = new RelayCommand<InjectionModuleInfo>(SelectInjectionModule);
		InitializeInjectionModules();
		WeakReferenceMessenger.Default.Register<GamePathChangedMessage>(this, delegate
		{
			_dispatcherQueue?.TryEnqueue(delegate
			{
				UpdateLaunchButtonState();
				RefreshGameUpdateAsync();
			});
		});
		_gameMonitoringCts = new CancellationTokenSource();
		StartGameMonitoringLoopAsync(_gameMonitoringCts.Token);
		WeakReferenceMessenger.Default.Register(this, delegate(object r, PanelOpacityChangedMessage m)
		{
			_dispatcherQueue.TryEnqueue(delegate
			{
				_panelOpacityValue = m.Value;
				UpdatePanelBackgroundBrush();
			});
		});
	}

	public async Task InitializeAsync()
	{
		RefreshGameUpdateAsync();
		await LoadTextStylesAsync();
		await LoadUserPreferencesAsync();
		await SwitchToStaticBackgroundOnVersionChangeAsync();
		await LoadCustomBackgroundPathAsync();
		Task task = LoadBackgroundAsync();
		Task task2 = LoadAvailableBackgroundsAsync();
		Task task3 = LoadContentAsync();
		Task task4 = LoadCheckinStatusAsync();
		Task task5 = LoadDailyNoteAsync();
		Task<bool> getInjectionTask = _gameLauncherService.GetUseInjectionAsync();
		Task task6 = LoadPinnedPresetsAsync();
		await Task.WhenAll(task, task2, task3, task4, task5, getInjectionTask, task6);
		UseInjection = getInjectionTask.Result;
		await LoadInjectionModuleAsync();
		try
		{
			object obj = await _localSettingsService.ReadSettingAsync("PanelBackgroundOpacity");
			if (obj != null)
			{
				_panelOpacityValue = Convert.ToDouble(obj);
			}
		}
		catch
		{
		}
		UpdatePanelBackgroundBrush();
		UpdateLaunchButtonState();
	}

	public async Task OnPageReturnedAsync()
	{
		RefreshGameUpdateAsync();
		await RefreshSettingsAsync();
		await LoadUserPreferencesAsync();
		Task task = ForceRefreshGameStateAsync();
		Task task2 = LoadCheckinStatusAsync();
		Task task3 = LoadPinnedPresetsAsync();
		await Task.WhenAll(task, task2, task3);
	}

	private async Task RefreshSettingsAsync()
	{
		_cachedProcessNames = null;
		object obj = await _localSettingsService.ReadSettingAsync("IsInternationalAccount");
		_isInternationalAccount = obj != null && obj.ToString().ToLower() == "true";
	}

	public void Cleanup()
	{
		_bannerTimer?.Stop();
		try
		{
			_gameMonitoringCts?.Cancel();
			_gameMonitoringCts?.Dispose();
		}
		catch
		{
		}
		if (BackgroundVideoPlayer != null)
		{
			try
			{
				BackgroundVideoPlayer.Pause();
				BackgroundVideoPlayer = null;
			}
			catch
			{
			}
		}
		WeakReferenceMessenger.Default.UnregisterAll(this);
	}

	private Task UpdateUI(Action uiAction)
	{
		if (_dispatcherQueue == null)
		{
			uiAction();
			return Task.CompletedTask;
		}
		return _dispatcherQueue.EnqueueAsync(delegate
		{
			uiAction();
		});
	}

	public async Task LoadDailyNoteAsync(bool force = false)
	{
		object obj = await _localSettingsService.ReadSettingAsync("IsHideDailyNoteCardEnabled");
		if (obj != null && Convert.ToBoolean(obj))
		{
			IsDailyNoteLoaded = false;
		}
		else
		{
			if (!force && IsDailyNoteLoaded)
			{
				return;
			}
			int version = Interlocked.Increment(ref _dailyNoteVersion);
			try
			{
				await ClearDailyNoteDataAsync(version);
				GameRoleService roles = App.GetService<GameRoleService>();
				SelectedGameRole selected = await roles.GetCurrentAsync();
				if (version != _dailyNoteVersion)
				{
					return;
				}
				DailyNoteCardData dailyNoteCardData = ((!(selected == null)) ? (await _dailyNoteCardService.LoadCardDataAsync(selected.Role.game_uid, selected.Role.region, selected.AccountId)) : null);
				DailyNoteCardData dailyNoteData = dailyNoteCardData;
				await UpdateUI(delegate
				{
					if (version == _dailyNoteVersion)
					{
						if (selected == null || dailyNoteData == null || !roles.IsCurrent(selected))
						{
							DailyNoteStatus = "Home_NoData".GetLocalized();
						}
						else
						{
							CurrentResin = dailyNoteData.CurrentResin;
							MaxResin = dailyNoteData.MaxResin;
							FinishedTaskNum = dailyNoteData.FinishedTaskNum;
							TotalTaskNum = dailyNoteData.TotalTaskNum;
							CurrentHomeCoin = dailyNoteData.CurrentHomeCoin;
							MaxHomeCoin = dailyNoteData.MaxHomeCoin;
							CurrentExpeditionNum = dailyNoteData.CurrentExpeditionNum;
							MaxExpeditionNum = dailyNoteData.MaxExpeditionNum;
							IsTransformerObtained = dailyNoteData.IsTransformerObtained;
							TransformerRecoveryTime = dailyNoteData.TransformerRecoveryTime;
							IsDailyNoteLoaded = true;
						}
					}
				});
			}
			catch (Exception ex)
			{
				Exception ex2 = ex;
				await UpdateUI(delegate
				{
					if (version == _dailyNoteVersion)
					{
						DailyNoteStatus = ((ex2 is DailyNoteApiException ex3 && MiyousheCheckinGame.IsLoginExpired(ex3.Retcode)) ? "DailyNote_ReloginRequired".GetLocalized() : ex2.Message);
					}
				});
			}
		}
	}

	private Task ClearDailyNoteDataAsync(int? loadingVersion = null)
	{
		int version = loadingVersion ?? Interlocked.Increment(ref _dailyNoteVersion);
		return UpdateUI(delegate
		{
			if (version == _dailyNoteVersion)
			{
				DailyNoteStatus = (loadingVersion.HasValue ? "Common_Loading" : "Home_NoData").GetLocalized();
				IsDailyNoteLoaded = false;
				CurrentResin = 0;
				MaxResin = 0;
				FinishedTaskNum = 0;
				TotalTaskNum = 0;
				CurrentHomeCoin = 0;
				MaxHomeCoin = 0;
				CurrentExpeditionNum = 0;
				MaxExpeditionNum = 0;
				IsTransformerObtained = false;
				TransformerRecoveryTime = "";
			}
		});
	}

	private async Task<List<string>> GetTargetProcessNamesAsync()
	{
		if (_cachedProcessNames == null)
		{
			_cachedProcessNames = (await GameExeManager.GetExeNamesAsync()).Select(Path.GetFileNameWithoutExtension).ToList();
		}
		return _cachedProcessNames;
	}

	public void UpdateLaunchButtonState()
	{
		string text = _localSettingsService.ReadSettingAsync("GameInstallationPath").Result as string;
		bool flag = !string.IsNullOrEmpty(text) && Directory.Exists(text.Trim('"').Trim());
		if (IsGameRunning)
		{
			LaunchButtonText = "LaunchBtn_ExitGame".GetLocalized();
			LaunchButtonIcon = "\ue711";
		}
		else if (flag && _gameNeedsUpdate)
		{
			LaunchButtonText = "LaunchBtn_UpdateGame".GetLocalized();
			LaunchButtonIcon = "\ue896";
		}
		else
		{
			LaunchButtonText = (flag ? "LaunchBtn_StartGame" : "LaunchBtn_SelectPath").GetLocalized();
			LaunchButtonIcon = "\ue768";
		}
		OnPropertyChanged("LaunchButtonText");
		OnPropertyChanged("LaunchButtonIcon");
		IsLaunchButtonEnabled = true;
	}

	private async Task LaunchGameAsync(bool fromHome)
	{
		DateTime utcNow = DateTime.UtcNow;
		if (utcNow - _lastLaunchButtonPressTime <= LaunchButtonCooldown)
		{
			return;
		}
		_lastLaunchButtonPressTime = utcNow;
		if (IsGameLaunching)
		{
			_launchCts?.Cancel();
			return;
		}
		InstalledGame updateSelection = ((fromHome && _gameNeedsUpdate && !IsGameRunning) ? _checkedGame : null);
		await ForceRefreshGameStateAsync();
		if (IsGameRunning)
		{
			if ((object)updateSelection == null)
			{
				await TerminateGameAsync();
				await Task.Delay(1200);
				await ForceRefreshGameStateAsync();
			}
			return;
		}
		if (!_gameLauncherService.IsGamePathSelected())
		{
			if (_dispatcherQueue == null || _dispatcherQueue.HasThreadAccess)
			{
				Navigate();
			}
			else
			{
				_dispatcherQueue.TryEnqueue(Navigate);
			}
			return;
		}
		bool flag = fromHome;
		if (flag)
		{
			flag = await TryOpenHomeGameUpdateAsync(updateSelection);
		}
		if (flag)
		{
			return;
		}
		IsGameLaunching = true;
		LaunchButtonText = "LaunchBtn_Launching".GetLocalized();
		OnPropertyChanged("LaunchButtonText");
		_launchCts = new CancellationTokenSource();
		try
		{
			LaunchResult result = await _gameLauncherService.LaunchGameAsync(_launchCts.Token);
			if (result.Cancelled)
			{
				_notificationService.Show("LaunchCancelled_Title".GetLocalized(), "LaunchCancelled_Msg".GetLocalized(), NotificationType.Information, 3000);
				return;
			}
			if (result.Success)
			{
				await ForceRefreshGameStateAsync();
				await ApplyPostLaunchBehaviorAsync();
			}
			else if (result.PluginDllConflicts.Count > 0)
			{
				if (!(await PluginDllConflictDialog.ShowAsync(result.PluginDllConflicts)))
				{
					_notificationService.Show("LaunchErr_LaunchFailed".GetLocalized(), result.ErrorMessage, NotificationType.Error, 0);
				}
			}
			else
			{
				_notificationService.Show("LaunchErr_LaunchFailed".GetLocalized(), result.ErrorMessage, NotificationType.Error, 0);
			}
		}
		finally
		{
			IsGameLaunching = false;
			IsLaunchButtonEnabled = true;
			await ForceRefreshGameStateAsync();
			UpdateLaunchButtonState();
		}
		static void Navigate()
		{
			if (App.MainWindow is MainWindow mainWindow)
			{
				mainWindow.NavigateToGameSettingsPage();
			}
		}
	}

	private async Task ApplyPostLaunchBehaviorAsync()
	{
		if (!(await _localSettingsService.ReadSettingAsync("PostLaunchBehavior") is string value) || !Enum.TryParse<PostLaunchBehavior>(value, out var result))
		{
			return;
		}
		switch (result)
		{
		case PostLaunchBehavior.MinimizeToTray:
			_dispatcherQueue.TryEnqueue(delegate
			{
				App.MainWindow.Hide();
			});
			break;
		case PostLaunchBehavior.Exit:
			await SaveStateBeforeExitAsync();
			_dispatcherQueue.TryEnqueue(delegate
			{
				Application.Current.Exit();
			});
			break;
		}
	}

	private async Task SaveStateBeforeExitAsync()
	{
		_ = 1;
		try
		{
			ILocalSettingsService windowSaveService = App.GetService<ILocalSettingsService>();
			AppWindow fromWindowId = AppWindow.GetFromWindowId(Win32Interop.GetWindowIdFromWindow(WindowNative.GetWindowHandle(App.MainWindow)));
			if (fromWindowId != null)
			{
				SizeInt32 size = fromWindowId.Size;
				await windowSaveService.SaveSettingAsync("WindowWidth", size.Width);
				await windowSaveService.SaveSettingAsync("WindowHeight", size.Height);
			}
		}
		catch
		{
		}
	}

	private async Task ForceRefreshGameStateAsync()
	{
		bool flag = await CheckGameProcessRunningAsync(forceRefresh: true);
		if (flag != IsGameRunning)
		{
			await SetGameRunningStateAsync(flag);
		}
	}

	private async Task<bool> CheckGameProcessRunningAsync(bool forceRefresh = false)
	{
		DateTimeOffset now = DateTimeOffset.UtcNow;
		TimeSpan timeSpan = (IsGameRunning ? TimeSpan.FromSeconds(1.0) : TimeSpan.FromSeconds(1.0));
		if (!forceRefresh && now - _lastGameProcessCheck < timeSpan)
		{
			return _cachedGameRunning;
		}
		try
		{
			_cachedGameRunning = (await GetTargetProcessNamesAsync()).Any(HasRunningProcess);
		}
		catch
		{
			_cachedGameRunning = false;
		}
		_lastGameProcessCheck = now;
		return _cachedGameRunning;
	}

	private static bool HasRunningProcess(string processName)
	{
		return GameProcessHelper.HasRunningProcess(processName);
	}

	private async Task SetGameRunningStateAsync(bool isRunning, string temporaryText = null)
	{
		bool stateChanged = IsGameRunning != isRunning;
		await UpdateUI(delegate
		{
			IsGameRunning = isRunning;
			LaunchButtonIcon = (isRunning ? "\ue711" : "\ue768");
			if (temporaryText != null)
			{
				LaunchButtonText = temporaryText;
			}
			else
			{
				UpdateLaunchButtonState();
			}
			OnPropertyChanged("LaunchButtonText");
			OnPropertyChanged("LaunchButtonIcon");
			OnPropertyChanged("IsGameRunning");
		});
		if (stateChanged)
		{
			WeakReferenceMessenger.Default.Send(new GameRunningStateChangedMessage(isRunning));
		}
	}

	private async Task TerminateGameAsync()
	{
		IsLaunchButtonEnabled = false;
		await SetGameRunningStateAsync(isRunning: true, "LaunchBtn_Terminating".GetLocalized());
		try
		{
			if (await _gameSessionService.StopGameAsync() == 0)
			{
				await SetGameRunningStateAsync(isRunning: false);
				UpdateLaunchButtonState();
				return;
			}
			await Task.Delay(1000);
			await SetGameRunningStateAsync(isRunning: false);
			UpdateLaunchButtonState();
		}
		catch (Exception ex)
		{
			_notificationService.Show("Main_GameTerminateFailed".GetLocalized(), ex.Message, NotificationType.Error, 0);
			await SetGameRunningStateAsync(isRunning: false);
			UpdateLaunchButtonState();
		}
		finally
		{
			IsLaunchButtonEnabled = true;
		}
	}

	private async Task StartGameMonitoringLoopAsync(CancellationToken token)
	{
		while (!token.IsCancellationRequested)
		{
			try
			{
				bool currentState = await CheckGameProcessRunningAsync();
				if (currentState != IsGameRunning)
				{
					await SetGameRunningStateAsync(currentState);
				}
				if (!currentState)
				{
					DateTimeOffset utcNow = DateTimeOffset.UtcNow;
					DateTimeOffset? nextGameUpdateCheck = _nextGameUpdateCheck;
					if (utcNow >= nextGameUpdateCheck)
					{
						RefreshGameUpdateAsync();
					}
				}
			}
			catch (Exception)
			{
			}
			await Task.Delay(IsGameRunning ? 1000 : 1000, token);
		}
	}

	private InstalledGame? ReadInstalledGame()
	{
		try
		{
			string gamePath = _gameLauncherService.GetGamePath();
			if (!Directory.Exists(gamePath))
			{
				return null;
			}
			GameServerConfigurationService service = App.GetService<GameServerConfigurationService>();
			GameServerScheme gameServerScheme = service.TryDetectCurrentScheme(gamePath);
			object result;
			if (gameServerScheme != null)
			{
				Version version = SophonBuildClient.ParseGameVersion(service.TryGetGameVersion(gamePath));
				if ((object)version != null)
				{
					result = new InstalledGame(gamePath, gameServerScheme, version);
					goto IL_0045;
				}
			}
			result = null;
			goto IL_0045;
			IL_0045:
			return (InstalledGame?)result;
		}
		catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
		{
			return null;
		}
	}

	private async Task RefreshPredownloadAfterAsync(Task versionCheck)
	{
		await versionCheck;
		if (versionCheck != _gameUpdateCheck)
		{
			return;
		}
		HomePredownloadOffer offer = _predownloadOffer;
		if (offer != null)
		{
			await offer.RefreshCacheAsync();
			if (_predownloadOffer == offer)
			{
				OnPropertyChanged("ShowPredownloadButton");
			}
		}
	}

	public Task RefreshGameUpdateAsync(bool forceVersionCheck = false, bool waitForPredownloadCache = true)
	{
		InstalledGame installedGame = ReadInstalledGame();
		if (!forceVersionCheck && installedGame == _checkedGame)
		{
			DateTimeOffset utcNow = DateTimeOffset.UtcNow;
			DateTimeOffset? nextGameUpdateCheck = _nextGameUpdateCheck;
			if (utcNow < nextGameUpdateCheck)
			{
				if (!waitForPredownloadCache)
				{
					return _gameUpdateCheck;
				}
				return RefreshPredownloadAfterAsync(_gameUpdateCheck);
			}
		}
		if (installedGame != _checkedGame)
		{
			_gameNeedsUpdate = false;
			SetPredownloadOffer(null);
			if (!IsGameRunning && !IsGameLaunching)
			{
				UpdateLaunchButtonState();
			}
		}
		_checkedGame = installedGame;
		_nextGameUpdateCheck = DateTimeOffset.UtcNow.AddMinutes(10.0);
		_gameUpdateCheck = (((object)installedGame == null) ? Task.CompletedTask : CheckReleasedVersionAsync(installedGame));
		Task result = RefreshPredownloadAfterAsync(_gameUpdateCheck);
		if (!waitForPredownloadCache)
		{
			return _gameUpdateCheck;
		}
		return result;
	}

	private async Task CheckReleasedVersionAsync(InstalledGame game)
	{
		using CancellationTokenSource timeout = CancellationTokenSource.CreateLinkedTokenSource(_gameMonitoringCts.Token);
		timeout.CancelAfter(TimeSpan.FromSeconds(8.0));
		try
		{
			var (version, predownload) = await App.GetService<SophonBuildClient>().GetBranchVersionsAsync(game.Scheme, timeout.Token);
			if ((object)_checkedGame != game)
			{
				return;
			}
			_gameNeedsUpdate = version > game.Version;
			if (!IsGameRunning && !IsGameLaunching)
			{
				UpdateLaunchButtonState();
			}
			if (version != game.Version || (object)predownload == null || predownload <= version)
			{
				SetPredownloadOffer(null);
			}
			else if (_predownloadOffer?.Target != predownload)
			{
				SetPredownloadOffer(new HomePredownloadOffer(predownload, () => GameUpdateService.IsPredownloadFinished(game.Directory, out PredownloadStatus status) && SophonBuildClient.ParseGameVersion(status?.Tag) == predownload));
			}
		}
		catch (Exception)
		{
			if ((object)_checkedGame == game)
			{
				SetPredownloadOffer(null);
				_nextGameUpdateCheck = DateTimeOffset.UtcNow.AddMinutes(1.0);
			}
		}
	}

	private void SetPredownloadOffer(HomePredownloadOffer? offer)
	{
		if (_predownloadOffer != offer)
		{
			_predownloadOffer = offer;
			OnPropertyChanged("ShowPredownloadButton");
		}
	}

	[RelayCommand]
	private async Task HomePredownloadAsync()
	{
		InstalledGame game = _checkedGame;
		HomePredownloadOffer offer = _predownloadOffer;
		if (!ShowPredownloadButton || (object)game == null)
		{
			return;
		}
		await RefreshGameUpdateAsync();
		if (!(game != _checkedGame) && offer == _predownloadOffer && ShowPredownloadButton)
		{
			if (game != ReadInstalledGame())
			{
				RefreshGameUpdateAsync();
			}
			else
			{
				OpenHomeGameWindow(game, GameUpdateOperationKind.Predownload);
			}
		}
	}

	private async Task<bool> TryOpenHomeGameUpdateAsync(InstalledGame? updateSelection)
	{
		Task task = RefreshGameUpdateAsync(forceVersionCheck: false, waitForPredownloadCache: false);
		if (!task.IsCompleted)
		{
			InstalledGame installation = _checkedGame;
			await task;
			if ((object)installation != _checkedGame)
			{
				return true;
			}
			if (installation != ReadInstalledGame())
			{
				RefreshGameUpdateAsync();
				return true;
			}
		}
		if (IsGameLaunching || IsGameRunning)
		{
			return true;
		}
		if ((object)updateSelection != null && updateSelection != _checkedGame)
		{
			return true;
		}
		if (!_gameNeedsUpdate || (object)_checkedGame == null)
		{
			return (object)updateSelection != null;
		}
		OpenHomeGameWindow(_checkedGame, GameUpdateOperationKind.Update);
		return true;
	}

	private void OpenHomeGameWindow(InstalledGame game, GameUpdateOperationKind kind)
	{
		string path = game.Directory;
		Dictionary<string, GameUpdateWindow> windows = ((kind == GameUpdateOperationKind.Predownload) ? _homePredownloadWindows : _homeUpdateWindows);
		if (!windows.TryGetValue(path, out GameUpdateWindow value))
		{
			value = new GameUpdateWindow(path, kind, autoStart: true);
			windows.Add(path, value);
			HomePredownloadOffer offer = _predownloadOffer;
			value.OperationCompleted += delegate(object? sender, GameUpdateResult result)
			{
				if (kind == GameUpdateOperationKind.Predownload && offer != null && offer == _predownloadOffer)
				{
					if (result == GameUpdateResult.NothingToDo)
					{
						SetPredownloadOffer(null);
					}
					else
					{
						offer.MarkComplete();
						OnPropertyChanged("ShowPredownloadButton");
					}
				}
				bool flag = kind == GameUpdateOperationKind.Update || result == GameUpdateResult.Completed;
				RefreshGameUpdateAsync(flag && string.Equals(path, _checkedGame?.Directory, StringComparison.OrdinalIgnoreCase));
			};
			value.Closed += delegate
			{
				windows.Remove(path);
				RefreshGameUpdateAsync();
			};
		}
		value.Activate();
	}

	private void InitializeInjectionModules()
	{
		AvailableInjectionModules = new ObservableCollection<InjectionModuleInfo>
		{
			new InjectionModuleInfo
			{
				Id = "DLL",
				Name = "InjectionBuiltIn".GetLocalized(),
				Description = "InjectionBuiltInDesc".GetLocalized(),
				IsSelected = true
			},
			new InjectionModuleInfo
			{
				Id = "EXE",
				Name = "InjectionStandalone".GetLocalized(),
				Description = "InjectionStandaloneDesc".GetLocalized(),
				IsSelected = false
			}
		};
	}

	private void SelectInjectionModule(InjectionModuleInfo module)
	{
		if (module == null)
		{
			return;
		}
		InjectionModule = module.Id;
		foreach (InjectionModuleInfo availableInjectionModule in AvailableInjectionModules)
		{
			availableInjectionModule.IsSelected = availableInjectionModule.Id == module.Id;
		}
		_localSettingsService.SaveSettingAsync("InjectionModule", module.Id);
	}

	private async Task LoadInjectionModuleAsync()
	{
		try
		{
			string text = (InjectionModule = (await _localSettingsService.ReadSettingAsync("InjectionModule"))?.ToString() ?? "DLL");
			foreach (InjectionModuleInfo availableInjectionModule in AvailableInjectionModules)
			{
				availableInjectionModule.IsSelected = availableInjectionModule.Id == text;
			}
		}
		catch
		{
		}
	}

	private async Task OpenPresetManagerAsync()
	{
		PresetManagerWindow presetManagerWindow = new PresetManagerWindow();
		presetManagerWindow.Closed += async delegate
		{
			await LoadPinnedPresetsAsync();
		};
		presetManagerWindow.Activate();
	}

	private void RefreshPresetsActiveStatus(string activeId)
	{
		foreach (PresetModel pinnedPreset in PinnedPresets)
		{
			pinnedPreset.IsActive = pinnedPreset.Id == activeId;
		}
	}

	private string GetActivePresetIdFromFile()
	{
		return PluginPresetStorage.ReadActivePresetId(AppPaths.PluginPresetsDir);
	}

	public async Task LoadPinnedPresetsAsync()
	{
		object obj = await _localSettingsService.ReadSettingAsync("PinnedPresetIds");
		List<string> pinnedIds = new List<string>();
		if (obj != null)
		{
			try
			{
				pinnedIds = JsonSerializer.Deserialize<List<string>>(obj.ToString());
			}
			catch
			{
			}
		}
		IReadOnlyList<PresetModel> presets = await Task.Run(() => PluginPresetStorage.ReadPresets(AppPaths.PluginPresetsDir));
		string activeId = GetActivePresetIdFromFile();
		HashSet<string> pinned = new HashSet<string>(pinnedIds, StringComparer.OrdinalIgnoreCase);
		await _dispatcherQueue.EnqueueAsync(delegate
		{
			PinnedPresets.Clear();
			foreach (PresetModel item in presets)
			{
				if (pinned.Contains(item.Id))
				{
					item.IsActive = item.Id == activeId;
					PinnedPresets.Add(item);
				}
			}
			OnPropertyChanged("IsPinnedPresetsEmpty");
		});
	}

	private void QuickSwitchPreset(PresetModel targetPreset)
	{
		if (targetPreset == null)
		{
			return;
		}
		try
		{
			PluginSettingsViewModel pluginSettingsViewModel = new PluginSettingsViewModel();
			PresetModel presetModel = pluginSettingsViewModel.AvailablePresets.FirstOrDefault((PresetModel p) => p.Id == targetPreset.Id);
			if (presetModel != null)
			{
				pluginSettingsViewModel.SwitchPreset(presetModel);
				RefreshPresetsActiveStatus(targetPreset.Id);
			}
			else
			{
				_notificationService.Show("Main_PresetSwitchFailed".GetLocalized(), "Main_PresetNotFound".GetLocalized(), NotificationType.Error, 3000);
			}
		}
		catch (Exception ex)
		{
			_notificationService.Show("Main_PresetSwitchFailed".GetLocalized(), ex.Message, NotificationType.Error, 3000);
		}
	}

	private void ToggleInfoCard()
	{
		_isInfoCardExpanded = !_isInfoCardExpanded;
		if (_isInfoCardExpanded)
		{
			InfoExpandIcon = "\ue70e";
		}
		else
		{
			InfoExpandIcon = "\ue70d";
		}
		this.InfoCardToggledRequested?.Invoke(_isInfoCardExpanded);
	}

	private void UpdatePanelBackgroundBrush()
	{
		try
		{
			ElementTheme elementTheme = App.GetService<IThemeSelectorService>().Theme;
			if (elementTheme == ElementTheme.Default)
			{
				elementTheme = ((Application.Current.RequestedTheme == ApplicationTheme.Light) ? ElementTheme.Light : ElementTheme.Dark);
			}
			Color color = ((elementTheme != ElementTheme.Light) ? Color.FromArgb(byte.MaxValue, 32, 32, 32) : Colors.White);
			PanelBackgroundBrush = new SolidColorBrush(color)
			{
				Opacity = _panelOpacityValue
			};
		}
		catch (Exception)
		{
		}
	}

	private async Task LoadCardVisibilityAsync()
	{
		object obj = await _localSettingsService.ReadSettingAsync("IsHideGameNewsCardEnabled");
		bool flag = obj != null && Convert.ToBoolean(obj);
		GameNewsCardVisibility = (flag ? Visibility.Collapsed : Visibility.Visible);
		object obj2 = await _localSettingsService.ReadSettingAsync("IsHideCheckinCardEnabled");
		bool flag2 = obj2 != null && Convert.ToBoolean(obj2);
		CheckinCardVisibility = (flag2 ? Visibility.Collapsed : Visibility.Visible);
		object obj3 = await _localSettingsService.ReadSettingAsync("IsHideDailyNoteCardEnabled");
		bool flag3 = obj3 == null || Convert.ToBoolean(obj3);
		DailyNoteCardVisibility = (flag3 ? Visibility.Collapsed : Visibility.Visible);
		int activeCount = 0;
		object obj4 = await _localSettingsService.ReadSettingAsync("ShowDailyNoteResin");
		bool flag4 = obj4 == null || Convert.ToBoolean(obj4);
		if (flag4)
		{
			activeCount++;
		}
		ShowResin = ((!flag4) ? Visibility.Collapsed : Visibility.Visible);
		object obj5 = await _localSettingsService.ReadSettingAsync("ShowDailyNoteDailyTasks");
		bool flag5 = (obj5 == null || Convert.ToBoolean(obj5)) && activeCount < 3;
		if (flag5)
		{
			activeCount++;
		}
		ShowDailyTasks = ((!flag5) ? Visibility.Collapsed : Visibility.Visible);
		object obj6 = await _localSettingsService.ReadSettingAsync("ShowDailyNoteHomeCoin");
		bool flag6 = (obj6 == null || Convert.ToBoolean(obj6)) && activeCount < 3;
		if (flag6)
		{
			activeCount++;
		}
		ShowHomeCoin = ((!flag6) ? Visibility.Collapsed : Visibility.Visible);
		object obj7 = await _localSettingsService.ReadSettingAsync("ShowDailyNoteExpeditions");
		bool flag7 = (obj7 == null || Convert.ToBoolean(obj7)) && activeCount < 3;
		if (flag7)
		{
			activeCount++;
		}
		ShowExpeditions = ((!flag7) ? Visibility.Collapsed : Visibility.Visible);
		object obj8 = await _localSettingsService.ReadSettingAsync("ShowDailyNoteTransformer");
		bool flag8 = (obj8 == null || Convert.ToBoolean(obj8)) && activeCount < 3;
		ShowTransformer = ((!flag8) ? Visibility.Collapsed : Visibility.Visible);
		object obj9 = await _localSettingsService.ReadSettingAsync("IsShowPresetCardEnabled");
		bool flag9 = obj9 != null && Convert.ToBoolean(obj9);
		PresetCardVisibility = ((!flag9) ? Visibility.Collapsed : Visibility.Visible);
		object obj10 = await _localSettingsService.ReadSettingAsync("IsShowWidgetCardEnabled");
		bool flag10 = obj10 != null && Convert.ToBoolean(obj10);
		WidgetCardVisibility = ((!flag10) ? Visibility.Collapsed : Visibility.Visible);
		object obj11 = await _localSettingsService.ReadSettingAsync("ShowWidgetGacha");
		WidgetGachaVisibility = ((obj11 != null && !Convert.ToBoolean(obj11)) ? Visibility.Collapsed : Visibility.Visible);
		object obj12 = await _localSettingsService.ReadSettingAsync("ShowWidgetAchievement");
		WidgetAchievementVisibility = ((obj12 != null && !Convert.ToBoolean(obj12)) ? Visibility.Collapsed : Visibility.Visible);
		object obj13 = await _localSettingsService.ReadSettingAsync("ShowWidgetInventory");
		WidgetInventoryVisibility = ((obj13 != null && !Convert.ToBoolean(obj13)) ? Visibility.Collapsed : Visibility.Visible);
		object obj14 = await _localSettingsService.ReadSettingAsync("ShowWidgetPlayerRole");
		WidgetPlayerRoleVisibility = ((obj14 != null && !Convert.ToBoolean(obj14)) ? Visibility.Collapsed : Visibility.Visible);
		object obj15 = await _localSettingsService.ReadSettingAsync("ShowWidgetDailyNoteWindow");
		WidgetDailyNoteWindowVisibility = ((obj15 != null && !Convert.ToBoolean(obj15)) ? Visibility.Collapsed : Visibility.Visible);
		object obj16 = await _localSettingsService.ReadSettingAsync("ShowWidgetVideo");
		WidgetVideoVisibility = ((obj16 != null && !Convert.ToBoolean(obj16)) ? Visibility.Collapsed : Visibility.Visible);
		object obj17 = await _localSettingsService.ReadSettingAsync("ShowWidgetBBS");
		WidgetBBSVisibility = ((obj17 != null && !Convert.ToBoolean(obj17)) ? Visibility.Collapsed : Visibility.Visible);
	}

	private async Task LoadUserPreferencesAsync()
	{
		await LoadCardVisibilityAsync();
		object obj = await _localSettingsService.ReadSettingAsync("PreferVideoBackground");
		if (obj != null)
		{
			PreferVideoBackground = Convert.ToBoolean(obj);
		}
		if (_devBuildDetectionService.HasChecked && !_devBuildDetectionService.IsDevBuild && PreferVideoBackground)
		{
			PreferVideoBackground = false;
			await _localSettingsService.SaveSettingAsync("PreferVideoBackground", value: false);
			await _localSettingsService.SaveSettingAsync("UserPreferVideoBackground", value: false);
		}
		object obj2 = await _localSettingsService.ReadSettingAsync("PanelBackgroundOpacity");
		try
		{
			_panelOpacityValue = ((obj2 != null) ? Convert.ToDouble(obj2) : 0.5);
		}
		catch
		{
			_panelOpacityValue = 0.5;
		}
	}

	private async Task LoadTextStylesAsync()
	{
		string newsColor = ((await _localSettingsService.ReadSettingAsync("GameNewsCardTextColor")) as string) ?? "#FFFFFF";
		double opacity = Convert.ToDouble((await _localSettingsService.ReadSettingAsync("GameNewsCardTextOpacity")) ?? ((object)1.0));
		GameNewsCardTextBrush = CreateBrush(newsColor, opacity);
		string launchColor = ((await _localSettingsService.ReadSettingAsync("LaunchButtonTextColor")) as string) ?? "#FFFFFF";
		double opacity2 = Convert.ToDouble((await _localSettingsService.ReadSettingAsync("LaunchButtonTextOpacity")) ?? ((object)1.0));
		LaunchButtonTextBrush = CreateBrush(launchColor, opacity2);
		string checkinColor = ((await _localSettingsService.ReadSettingAsync("GameCheckinTextColor")) as string) ?? "#FFFFFF";
		double opacity3 = Convert.ToDouble((await _localSettingsService.ReadSettingAsync("GameCheckinTextOpacity")) ?? ((object)1.0));
		GameCheckinTextBrush = CreateBrush(checkinColor, opacity3);
		string hex = ((await _localSettingsService.ReadSettingAsync("LaunchButtonOverlayColor")) as string) ?? "#0078D7";
		string themeColorHex = App.GetService<IAutoThemeColorService>().ThemeColorHex;
		if (!string.IsNullOrWhiteSpace(themeColorHex))
		{
			hex = themeColorHex;
		}
		LaunchButtonOverlayBrush = CreateBrush(hex, 0.4);
	}

	private SolidColorBrush CreateBrush(string hex, double opacity)
	{
		try
		{
			if (string.IsNullOrEmpty(hex))
			{
				hex = "#FFFFFF";
			}
			if (!hex.StartsWith("#"))
			{
				hex = "#" + hex;
			}
			if (hex.Length == 4)
			{
				hex = "#" + hex[1] + hex[1] + hex[2] + hex[2] + hex[3] + hex[3];
			}
			if (hex.Length != 7 && hex.Length != 9)
			{
				hex = "#FFFFFF";
			}
			byte b = byte.MaxValue;
			byte r;
			byte g;
			byte b2;
			if (hex.Length == 9)
			{
				b = Convert.ToByte(hex.Substring(1, 2), 16);
				r = Convert.ToByte(hex.Substring(3, 2), 16);
				g = Convert.ToByte(hex.Substring(5, 2), 16);
				b2 = Convert.ToByte(hex.Substring(7, 2), 16);
			}
			else
			{
				r = Convert.ToByte(hex.Substring(1, 2), 16);
				g = Convert.ToByte(hex.Substring(3, 2), 16);
				b2 = Convert.ToByte(hex.Substring(5, 2), 16);
			}
			b = (byte)((double)(int)b * opacity);
			return new SolidColorBrush(Color.FromArgb(b, r, g, b2));
		}
		catch
		{
			return new SolidColorBrush(Color.FromArgb((byte)(255.0 * opacity), byte.MaxValue, byte.MaxValue, byte.MaxValue));
		}
	}

	private async Task OpenScreenshotFolderAsync()
	{
		string text = (await _localSettingsService.ReadSettingAsync("GameInstallationPath"))?.ToString()?.Trim('"')?.Trim();
		string gameScreenshotPath = "";
		if (!string.IsNullOrEmpty(text) && Directory.Exists(text))
		{
			gameScreenshotPath = Path.Combine(text, "ScreenShot");
		}
		string text2 = (await _localSettingsService.ReadSettingAsync("ScreenshotSavePath"))?.ToString()?.Trim('"')?.Trim();
		if (string.IsNullOrEmpty(text2))
		{
			text2 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "FufuScreenshots");
		}
		bool num = !string.IsNullOrEmpty(gameScreenshotPath) && Directory.Exists(gameScreenshotPath);
		bool flag = Directory.Exists(text2);
		if (!num && !flag)
		{
			_notificationService.Show("Screenshot_FolderNotFound".GetLocalized(), "Screenshot_FolderNotFoundMsg".GetLocalized(), NotificationType.Error, 0);
			return;
		}
		try
		{
			new ScreenshotGalleryWindow(gameScreenshotPath ?? "", text2 ?? "").Activate();
		}
		catch (Exception ex)
		{
			_notificationService.Show("Common_OpenFailed".GetLocalized(), string.Format("Main_InitViewFailed_Format".GetLocalized(), ex.Message), NotificationType.Error, 0);
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsVideoBackgroundChanged(bool value)
	{
		OnPropertyChanged("ImageVisibility");
		OnPropertyChanged("VideoVisibility");
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnHasCustomBackgroundChanged(bool value)
	{
		IsBackgroundToggleEnabled = !value;
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsNewsLoadedChanged(bool value)
	{
		NotifyNewsEmptyStates();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsGameLaunchingChanged(bool value)
	{
		IsGameNotLaunching = !value;
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnUseInjectionChanged(bool value)
	{
		Task.Run(async delegate
		{
			await _gameLauncherService.SetUseInjectionAsync(value);
			bool actual = await _gameLauncherService.GetUseInjectionAsync();
			if (actual != value)
			{
				await UpdateUI(delegate
				{
					UseInjection = actual;
				});
			}
			await UpdateUI(delegate
			{
				UpdateLaunchButtonState();
			});
		});
	}
}
