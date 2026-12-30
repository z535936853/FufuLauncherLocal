using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using CommunityToolkit.Mvvm.Messaging.Messages;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using FufuLauncher.Messages;
using FufuLauncher.Models;
using FufuLauncher.Models.GameAnnouncement;
using FufuLauncher.Services;
using FufuLauncher.Services.Background;
using Microsoft.UI;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using Windows.System.UserProfile;
using Windows.UI;

namespace FufuLauncher.ViewModels;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Data.INotifyPropertyChanged")]
[WinRTExposedType(typeof(FufuLauncher_Models_FufuCloudUigfUidItemWinRTTypeDetails))]
public class SettingsViewModel : ObservableRecipient
{
	[ObservableProperty]
	private AnnouncementViewMode _announcementViewMode;

	private int _backgroundQualityChangeVersion;

	private bool _backgroundQualityLoaded;

	private bool _backgroundAntialiasLoaded;

	private CancellationTokenSource? _antialiasSaveCts;

	private CancellationTokenSource? _antialiasRefreshCts;

	private bool _isBackgroundImageAntialiasEnabled;

	private double _backgroundImageAntialiasStrength = 50.0;

	private CheckinOptions _defaultCheckinOptions = new CheckinOptions();

	private bool _isApplyingCheckinOptions;

	private bool _isMovingCheckinAccount;

	private readonly IThemeSelectorService _themeSelectorService;

	private readonly IAutoThemeColorService _autoThemeColorService;

	private readonly IBackgroundRenderer _backgroundRenderer;

	private readonly IDevBuildDetectionService _devBuildDetectionService;

	private readonly ILocalSettingsService _localSettingsService;

	private readonly INavigationService _navigationService;

	private readonly IGameLauncherService _gameLauncherService;

	private readonly IFilePickerService _filePickerService;

	private readonly INotificationService _notificationService;

	private readonly AccountManager _accountManager;

	private readonly DispatcherQueue _dispatcherQueue;

	[ObservableProperty]
	private ElementTheme _elementTheme;

	[ObservableProperty]
	private string _versionDescription;

	[ObservableProperty]
	private ServerType _selectedServer;

	[ObservableProperty]
	private bool _isBackgroundEnabled = true;

	[ObservableProperty]
	private bool _isRandomBackgroundEnabled;

	[ObservableProperty]
	private RandomBackgroundType _randomBackgroundType;

	[ObservableProperty]
	private AppLanguage _selectedLanguage;

	[ObservableProperty]
	private bool _minimizeToTray;

	[ObservableProperty]
	private bool _isStartupEnabled;

	[ObservableProperty]
	private string _customBackgroundPath;

	[ObservableProperty]
	private bool _hasCustomBackground;

	[ObservableProperty]
	private bool _isBackgroundSlideshowEnabled;

	[ObservableProperty]
	private string _backgroundSlideshowFolder;

	[ObservableProperty]
	private bool _hasBackgroundSlideshowFolder;

	[ObservableProperty]
	private int _backgroundSlideshowInterval = 60;

	[ObservableProperty]
	private BackgroundImageQuality _backgroundQuality = BackgroundImageQuality.High;

	[ObservableProperty]
	private string _appThemeColor = "";

	[ObservableProperty]
	private Color _appThemeColorObj = Color.FromArgb(byte.MaxValue, 0, 120, 215);

	[ObservableProperty]
	private SolidColorBrush _autoThemeColorPreviewBrush = new SolidColorBrush(Colors.Transparent);

	[ObservableProperty]
	private string _autoThemeColorPreviewText = string.Empty;

	[ObservableProperty]
	private Visibility _autoThemeColorPreviewVisibility = Visibility.Collapsed;

	private Color _launchButtonOverlayColorObj = Color.FromArgb(byte.MaxValue, 0, 120, 215);

	[ObservableProperty]
	[NotifyPropertyChangedFor("IsManualThemeColorEnabled")]
	private bool _isAutoThemeColorEnabled;

	[ObservableProperty]
	private double _panelBackgroundOpacity = 0.5;

	[ObservableProperty]
	private bool _isShortTermSupportEnabled;

	[ObservableProperty]
	private bool _isBetterGIIntegrationEnabled;

	[ObservableProperty]
	private bool _isBetterGICloseOnExitEnabled;

	private double _betterGIStartupDelaySeconds;

	[ObservableProperty]
	private double _globalBackgroundOverlayOpacity;

	[ObservableProperty]
	private double _contentFrameBackgroundOpacity = 0.5;

	[ObservableProperty]
	private bool _isSaveWindowSizeEnabled;

	[ObservableProperty]
	private bool _isMinWindowSizeLimitEnabled = true;

	[ObservableProperty]
	private NotificationPosition _notificationPosition;

	[ObservableProperty]
	private double _globalBackgroundImageOpacity = 1.0;

	[ObservableProperty]
	private bool _isAcrylicOverlayEnabled;

	[ObservableProperty]
	private bool _isPageOverlaySemiTransparentEnabled;

	[ObservableProperty]
	private double _pageOverlayTargetOpacity = 0.7;

	[ObservableProperty]
	private bool _isHamburgerButtonEnabled;

	[ObservableProperty]
	private bool _isPluginContentTranslationEnabled = true;

	[ObservableProperty]
	private bool _isHideGameNewsCardEnabled;

	[ObservableProperty]
	private bool _isHideCheckinCardEnabled;

	[ObservableProperty]
	private bool _isHideDailyNoteCardEnabled = true;

	[ObservableProperty]
	private bool _showDailyNoteResin = true;

	[ObservableProperty]
	private bool _showDailyNoteDailyTasks = true;

	[ObservableProperty]
	private bool _showDailyNoteHomeCoin = true;

	[ObservableProperty]
	private bool _showDailyNoteExpeditions;

	[ObservableProperty]
	private bool _showDailyNoteTransformer;

	[ObservableProperty]
	private string _gameNewsCardTextColor = "#FFFFFF";

	[ObservableProperty]
	private double _gameNewsCardTextOpacity = 1.0;

	[ObservableProperty]
	private string _launchButtonTextColor = "#FFFFFF";

	[ObservableProperty]
	private double _launchButtonTextOpacity = 1.0;

	[ObservableProperty]
	private string _gameCheckinTextColor = "#FFFFFF";

	[ObservableProperty]
	private double _gameCheckinTextOpacity = 1.0;

	[ObservableProperty]
	private WindowBackdropType _currentWindowBackdrop;

	[ObservableProperty]
	private string _webView2CacheSize;

	[ObservableProperty]
	private bool _isAutoCheckinEnabled;

	[ObservableProperty]
	private bool _isShowPresetCardEnabled;

	[ObservableProperty]
	private bool _isShowWidgetCardEnabled;

	[ObservableProperty]
	private bool _showWidgetGacha = true;

	[ObservableProperty]
	private bool _showWidgetAchievement = true;

	[ObservableProperty]
	private bool _showWidgetInventory = true;

	[ObservableProperty]
	private bool _showWidgetPlayerRole = true;

	[ObservableProperty]
	private bool _showWidgetDailyNoteWindow = true;

	[ObservableProperty]
	private bool _showWidgetVideo = true;

	[ObservableProperty]
	private bool _showWidgetBBS = true;

	[ObservableProperty]
	private AppProcessPriority _appProcessPriority;

	[ObservableProperty]
	private string _customBackgroundApiUrl = "";

	[ObservableProperty]
	private string _currentBackgroundApiUrl = "";

	[ObservableProperty]
	private string _launchButtonOverlayColor = "#0078D7";

	[ObservableProperty]
	private bool _isCpuUsageWarningEnabled = true;

	[ObservableProperty]
	private double _cpuUsageWarningThreshold = 30.0;

	[ObservableProperty]
	private bool _isMemoryReleaseEnabled = true;

	[ObservableProperty]
	private bool _isScreenshotEnabled;

	[ObservableProperty]
	private string _screenshotHotkey = "F12";

	[ObservableProperty]
	private string _screenshotSavePath;

	[ObservableProperty]
	private bool _hasScreenshotSavePath;

	[ObservableProperty]
	private bool _isUseThirdPartyCDNEnabled = true;

	[ObservableProperty]
	private bool _isPreviewUpdateAnnouncementEnabled = true;

	[ObservableProperty]
	private bool _isPluginMirrorAccelerationEnabled = true;

	[ObservableProperty]
	private bool _ignoreConstraintRestrictions;

	[ObservableProperty]
	private bool _ignorePluginGameVersionRestriction;

	[ObservableProperty]
	private bool _isCaptchaPopupDisabled;

	[ObservableProperty]
	private bool _isCaptchaNoticeEnabled = true;

	[ObservableProperty]
	private bool _isTelemetryEnabled;

	[ObservableProperty]
	private bool _isGameCheckinEnabled = true;

	[ObservableProperty]
	private ObservableCollection<CheckinGameItem> _checkinGames = new ObservableCollection<CheckinGameItem>();

	[ObservableProperty]
	[NotifyPropertyChangedFor("CheckinOptionsCaption", new string[] { "CanEditCheckinOptions", "CanEditCheckinGames" })]
	private bool _isBatchCheckinEnabled;

	[ObservableProperty]
	private bool _isCommunityCheckinEnabled = true;

	[ObservableProperty]
	private bool _isCloudGameCheckinEnabled;

	[ObservableProperty]
	private ObservableCollection<CheckinAccountItem> _checkinAccounts = new ObservableCollection<CheckinAccountItem>();

	[ObservableProperty]
	[NotifyPropertyChangedFor("CheckinOptionsCaption", new string[] { "CanEditCheckinOptions", "CanEditCheckinGames" })]
	private CheckinAccountItem? _selectedCheckinAccount;

	[ObservableProperty]
	private bool _isLoadingCheckinAccounts;

	private bool _isInitializing;

	[ObservableProperty]
	private bool _isStartupSoundEnabled;

	[ObservableProperty]
	private string _startupSoundPath;

	[ObservableProperty]
	private bool _hasCustomStartupSound;

	private static string? _cachedWebView2CacheSize;

	private bool _isUpdatingDailyNote;

	private static readonly string[] _immediateSectionIds = new string[2] { "AppearanceItem", "HomeCardsItem" };

	private readonly List<string> _sectionOrder = new List<string>();

	private readonly Dictionary<string, Func<Task>> _sectionLoaders = new Dictionary<string, Func<Task>>();

	private readonly Dictionary<string, TaskCompletionSource<bool>> _sectionSignals = new Dictionary<string, TaskCompletionSource<bool>>();

	private readonly HashSet<string> _pendingSections = new HashSet<string>();

	private readonly HashSet<string> _loadingSections = new HashSet<string>();

	private readonly List<string> _requestedSections = new List<string>();

	private readonly object _sectionLock = new object();

	private bool _sectionPassRunning;

	[ObservableProperty]
	private string _dataPath = AppPaths.DataDir;

	[ObservableProperty]
	private string _cachePath = AppPaths.CacheDir;

	[ObservableProperty]
	[NotifyPropertyChangedFor("HasPathError")]
	private string _pathError = string.Empty;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? changeDataPathCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? changeCachePathCommand;

	public bool IsBackgroundImageAntialiasEnabled
	{
		get
		{
			return _isBackgroundImageAntialiasEnabled;
		}
		set
		{
			if (_isBackgroundImageAntialiasEnabled != value)
			{
				OnPropertyChanging("IsBackgroundImageAntialiasEnabled");
				_isBackgroundImageAntialiasEnabled = value;
				OnPropertyChanged("IsBackgroundImageAntialiasEnabled");
				OnIsBackgroundImageAntialiasEnabledChanged(value);
			}
		}
	}

	public double BackgroundImageAntialiasStrength
	{
		get
		{
			return _backgroundImageAntialiasStrength;
		}
		set
		{
			if (_backgroundImageAntialiasStrength != value)
			{
				OnPropertyChanging("BackgroundImageAntialiasStrength");
				_backgroundImageAntialiasStrength = value;
				OnPropertyChanged("BackgroundImageAntialiasStrength");
				OnBackgroundImageAntialiasStrengthChanged(value);
			}
		}
	}

	public bool CanEditCheckinOptions
	{
		get
		{
			if (IsBatchCheckinEnabled)
			{
				return SelectedCheckinAccount != null;
			}
			return true;
		}
	}

	public bool CanEditCheckinGames
	{
		get
		{
			if (CanEditCheckinOptions)
			{
				return IsGameCheckinEnabled;
			}
			return false;
		}
	}

	public string CheckinOptionsCaption
	{
		get
		{
			CheckinAccountItem selectedCheckinAccount = SelectedCheckinAccount;
			if (selectedCheckinAccount == null)
			{
				return "Checkin_SelectAccount".GetLocalized();
			}
			return string.Format("Checkin_ConfiguringAccount".GetLocalized(), selectedCheckinAccount.Nickname, selectedCheckinAccount.Uid);
		}
	}

	public string AppVersion => string.Format("AppVersionFormat".GetLocalized(), AppVersionHelper.FullVersion);

	public bool IsPreviewBuild => AppVersionHelper.IsPreviewBuild;

	public bool IsManualThemeColorEnabled => !IsAutoThemeColorEnabled;

	public Color LaunchButtonOverlayColorObj
	{
		get
		{
			return _launchButtonOverlayColorObj;
		}
		set
		{
			if (!(_launchButtonOverlayColorObj == value))
			{
				_launchButtonOverlayColorObj = value;
				OnPropertyChanged("LaunchButtonOverlayColorObj");
				OnLaunchButtonOverlayColorObjChanged(value);
			}
		}
	}

	public double BetterGIStartupDelaySeconds
	{
		get
		{
			return _betterGIStartupDelaySeconds;
		}
		set
		{
			double num = (double.IsNaN(value) ? 0.0 : Math.Clamp(value, 0.0, 60.0));
			if (SetProperty(ref _betterGIStartupDelaySeconds, num, "BetterGIStartupDelaySeconds") && !_isInitializing)
			{
				_localSettingsService.SaveSettingAsync("BetterGIStartupDelaySeconds", num);
			}
		}
	}

	public IAsyncRelayCommand SelectScreenshotFolderCommand { get; }

	public IAsyncRelayCommand ClearScreenshotFolderCommand { get; }

	public IAsyncRelayCommand OpenScreenshotFolderCommand { get; }

	public ObservableCollection<NavItemConfig> NavItems { get; } = new ObservableCollection<NavItemConfig>();

	public IAsyncRelayCommand ClearWebView2CacheCommand { get; }

	public ICommand SwitchThemeCommand { get; }

	public ICommand SwitchLanguageCommand { get; }

	public IAsyncRelayCommand SelectCustomBackgroundCommand { get; }

	public IAsyncRelayCommand SelectBackgroundSlideshowFolderCommand { get; }

	public IAsyncRelayCommand ClearBackgroundSlideshowFolderCommand { get; }

	public ICommand CheckUpdateCommand { get; }

	public ICommand CheckPreviewUpdateCommand { get; }

	public ICommand CheckRollbackCommand { get; }

	public IAsyncRelayCommand SelectStartupSoundCommand { get; }

	public IAsyncRelayCommand ClearStartupSoundCommand { get; }

	public IAsyncRelayCommand ClearCustomBackgroundCommand { get; }

	public IAsyncRelayCommand ResetBackgroundApiCommand { get; }

	public IAsyncRelayCommand ResetLaunchButtonOverlayColorCommand { get; }

	public IAsyncRelayCommand ResetAppThemeColorCommand { get; }

	public IAsyncRelayCommand ResetCpuUsageWarningSettingsCommand { get; }

	public LaunchConfigurationViewModel LaunchConfiguration { get; }

	public bool HasPathError => !string.IsNullOrEmpty(PathError);

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public AnnouncementViewMode AnnouncementViewMode
	{
		get
		{
			return _announcementViewMode;
		}
		set
		{
			if (!EqualityComparer<AnnouncementViewMode>.Default.Equals(_announcementViewMode, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AnnouncementViewMode);
				_announcementViewMode = value;
				OnAnnouncementViewModeChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AnnouncementViewMode);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public ElementTheme ElementTheme
	{
		get
		{
			return _elementTheme;
		}
		set
		{
			if (!EqualityComparer<ElementTheme>.Default.Equals(_elementTheme, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ElementTheme);
				_elementTheme = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ElementTheme);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string VersionDescription
	{
		get
		{
			return _versionDescription;
		}
		[MemberNotNull("_versionDescription")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_versionDescription, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.VersionDescription);
				_versionDescription = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.VersionDescription);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public ServerType SelectedServer
	{
		get
		{
			return _selectedServer;
		}
		set
		{
			if (!EqualityComparer<ServerType>.Default.Equals(_selectedServer, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SelectedServer);
				_selectedServer = value;
				OnSelectedServerChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SelectedServer);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsBackgroundEnabled
	{
		get
		{
			return _isBackgroundEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isBackgroundEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsBackgroundEnabled);
				_isBackgroundEnabled = value;
				OnIsBackgroundEnabledChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsBackgroundEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsRandomBackgroundEnabled
	{
		get
		{
			return _isRandomBackgroundEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isRandomBackgroundEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsRandomBackgroundEnabled);
				_isRandomBackgroundEnabled = value;
				OnIsRandomBackgroundEnabledChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsRandomBackgroundEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public RandomBackgroundType RandomBackgroundType
	{
		get
		{
			return _randomBackgroundType;
		}
		set
		{
			if (!EqualityComparer<RandomBackgroundType>.Default.Equals(_randomBackgroundType, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.RandomBackgroundType);
				_randomBackgroundType = value;
				OnRandomBackgroundTypeChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.RandomBackgroundType);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public AppLanguage SelectedLanguage
	{
		get
		{
			return _selectedLanguage;
		}
		set
		{
			if (!EqualityComparer<AppLanguage>.Default.Equals(_selectedLanguage, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SelectedLanguage);
				_selectedLanguage = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SelectedLanguage);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool MinimizeToTray
	{
		get
		{
			return _minimizeToTray;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_minimizeToTray, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.MinimizeToTray);
				_minimizeToTray = value;
				OnMinimizeToTrayChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.MinimizeToTray);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsStartupEnabled
	{
		get
		{
			return _isStartupEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isStartupEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsStartupEnabled);
				_isStartupEnabled = value;
				OnIsStartupEnabledChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsStartupEnabled);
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
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HasCustomBackground);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsBackgroundSlideshowEnabled
	{
		get
		{
			return _isBackgroundSlideshowEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isBackgroundSlideshowEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsBackgroundSlideshowEnabled);
				_isBackgroundSlideshowEnabled = value;
				OnIsBackgroundSlideshowEnabledChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsBackgroundSlideshowEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string BackgroundSlideshowFolder
	{
		get
		{
			return _backgroundSlideshowFolder;
		}
		[MemberNotNull("_backgroundSlideshowFolder")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_backgroundSlideshowFolder, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.BackgroundSlideshowFolder);
				_backgroundSlideshowFolder = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.BackgroundSlideshowFolder);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool HasBackgroundSlideshowFolder
	{
		get
		{
			return _hasBackgroundSlideshowFolder;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_hasBackgroundSlideshowFolder, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HasBackgroundSlideshowFolder);
				_hasBackgroundSlideshowFolder = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HasBackgroundSlideshowFolder);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public int BackgroundSlideshowInterval
	{
		get
		{
			return _backgroundSlideshowInterval;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(_backgroundSlideshowInterval, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.BackgroundSlideshowInterval);
				_backgroundSlideshowInterval = value;
				OnBackgroundSlideshowIntervalChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.BackgroundSlideshowInterval);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public BackgroundImageQuality BackgroundQuality
	{
		get
		{
			return _backgroundQuality;
		}
		set
		{
			if (!EqualityComparer<BackgroundImageQuality>.Default.Equals(_backgroundQuality, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.BackgroundQuality);
				_backgroundQuality = value;
				OnBackgroundQualityChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.BackgroundQuality);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string AppThemeColor
	{
		get
		{
			return _appThemeColor;
		}
		[MemberNotNull("_appThemeColor")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_appThemeColor, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AppThemeColor);
				_appThemeColor = value;
				OnAppThemeColorChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AppThemeColor);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public Color AppThemeColorObj
	{
		get
		{
			return _appThemeColorObj;
		}
		set
		{
			if (!EqualityComparer<Color>.Default.Equals(_appThemeColorObj, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AppThemeColorObj);
				_appThemeColorObj = value;
				OnAppThemeColorObjChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AppThemeColorObj);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public SolidColorBrush AutoThemeColorPreviewBrush
	{
		get
		{
			return _autoThemeColorPreviewBrush;
		}
		[MemberNotNull("_autoThemeColorPreviewBrush")]
		set
		{
			if (!EqualityComparer<SolidColorBrush>.Default.Equals(_autoThemeColorPreviewBrush, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AutoThemeColorPreviewBrush);
				_autoThemeColorPreviewBrush = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AutoThemeColorPreviewBrush);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string AutoThemeColorPreviewText
	{
		get
		{
			return _autoThemeColorPreviewText;
		}
		[MemberNotNull("_autoThemeColorPreviewText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_autoThemeColorPreviewText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AutoThemeColorPreviewText);
				_autoThemeColorPreviewText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AutoThemeColorPreviewText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public Visibility AutoThemeColorPreviewVisibility
	{
		get
		{
			return _autoThemeColorPreviewVisibility;
		}
		set
		{
			if (!EqualityComparer<Visibility>.Default.Equals(_autoThemeColorPreviewVisibility, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AutoThemeColorPreviewVisibility);
				_autoThemeColorPreviewVisibility = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AutoThemeColorPreviewVisibility);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsAutoThemeColorEnabled
	{
		get
		{
			return _isAutoThemeColorEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isAutoThemeColorEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsAutoThemeColorEnabled);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsManualThemeColorEnabled);
				_isAutoThemeColorEnabled = value;
				OnIsAutoThemeColorEnabledChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsAutoThemeColorEnabled);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsManualThemeColorEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public double PanelBackgroundOpacity
	{
		get
		{
			return _panelBackgroundOpacity;
		}
		set
		{
			if (!EqualityComparer<double>.Default.Equals(_panelBackgroundOpacity, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.PanelBackgroundOpacity);
				_panelBackgroundOpacity = value;
				OnPanelBackgroundOpacityChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.PanelBackgroundOpacity);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsShortTermSupportEnabled
	{
		get
		{
			return _isShortTermSupportEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isShortTermSupportEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsShortTermSupportEnabled);
				_isShortTermSupportEnabled = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsShortTermSupportEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsBetterGIIntegrationEnabled
	{
		get
		{
			return _isBetterGIIntegrationEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isBetterGIIntegrationEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsBetterGIIntegrationEnabled);
				_isBetterGIIntegrationEnabled = value;
				OnIsBetterGIIntegrationEnabledChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsBetterGIIntegrationEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsBetterGICloseOnExitEnabled
	{
		get
		{
			return _isBetterGICloseOnExitEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isBetterGICloseOnExitEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsBetterGICloseOnExitEnabled);
				_isBetterGICloseOnExitEnabled = value;
				OnIsBetterGICloseOnExitEnabledChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsBetterGICloseOnExitEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public double GlobalBackgroundOverlayOpacity
	{
		get
		{
			return _globalBackgroundOverlayOpacity;
		}
		set
		{
			if (!EqualityComparer<double>.Default.Equals(_globalBackgroundOverlayOpacity, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.GlobalBackgroundOverlayOpacity);
				_globalBackgroundOverlayOpacity = value;
				OnGlobalBackgroundOverlayOpacityChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.GlobalBackgroundOverlayOpacity);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public double ContentFrameBackgroundOpacity
	{
		get
		{
			return _contentFrameBackgroundOpacity;
		}
		set
		{
			if (!EqualityComparer<double>.Default.Equals(_contentFrameBackgroundOpacity, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ContentFrameBackgroundOpacity);
				_contentFrameBackgroundOpacity = value;
				OnContentFrameBackgroundOpacityChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ContentFrameBackgroundOpacity);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsSaveWindowSizeEnabled
	{
		get
		{
			return _isSaveWindowSizeEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isSaveWindowSizeEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsSaveWindowSizeEnabled);
				_isSaveWindowSizeEnabled = value;
				OnIsSaveWindowSizeEnabledChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsSaveWindowSizeEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsMinWindowSizeLimitEnabled
	{
		get
		{
			return _isMinWindowSizeLimitEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isMinWindowSizeLimitEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsMinWindowSizeLimitEnabled);
				_isMinWindowSizeLimitEnabled = value;
				OnIsMinWindowSizeLimitEnabledChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsMinWindowSizeLimitEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public NotificationPosition NotificationPosition
	{
		get
		{
			return _notificationPosition;
		}
		set
		{
			if (!EqualityComparer<NotificationPosition>.Default.Equals(_notificationPosition, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.NotificationPosition);
				_notificationPosition = value;
				OnNotificationPositionChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.NotificationPosition);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public double GlobalBackgroundImageOpacity
	{
		get
		{
			return _globalBackgroundImageOpacity;
		}
		set
		{
			if (!EqualityComparer<double>.Default.Equals(_globalBackgroundImageOpacity, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.GlobalBackgroundImageOpacity);
				_globalBackgroundImageOpacity = value;
				OnGlobalBackgroundImageOpacityChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.GlobalBackgroundImageOpacity);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsAcrylicOverlayEnabled
	{
		get
		{
			return _isAcrylicOverlayEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isAcrylicOverlayEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsAcrylicOverlayEnabled);
				_isAcrylicOverlayEnabled = value;
				OnIsAcrylicOverlayEnabledChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsAcrylicOverlayEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsPageOverlaySemiTransparentEnabled
	{
		get
		{
			return _isPageOverlaySemiTransparentEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isPageOverlaySemiTransparentEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsPageOverlaySemiTransparentEnabled);
				_isPageOverlaySemiTransparentEnabled = value;
				OnIsPageOverlaySemiTransparentEnabledChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsPageOverlaySemiTransparentEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public double PageOverlayTargetOpacity
	{
		get
		{
			return _pageOverlayTargetOpacity;
		}
		set
		{
			if (!EqualityComparer<double>.Default.Equals(_pageOverlayTargetOpacity, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.PageOverlayTargetOpacity);
				_pageOverlayTargetOpacity = value;
				OnPageOverlayTargetOpacityChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.PageOverlayTargetOpacity);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsHamburgerButtonEnabled
	{
		get
		{
			return _isHamburgerButtonEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isHamburgerButtonEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsHamburgerButtonEnabled);
				_isHamburgerButtonEnabled = value;
				OnIsHamburgerButtonEnabledChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsHamburgerButtonEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsPluginContentTranslationEnabled
	{
		get
		{
			return _isPluginContentTranslationEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isPluginContentTranslationEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsPluginContentTranslationEnabled);
				_isPluginContentTranslationEnabled = value;
				OnIsPluginContentTranslationEnabledChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsPluginContentTranslationEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsHideGameNewsCardEnabled
	{
		get
		{
			return _isHideGameNewsCardEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isHideGameNewsCardEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsHideGameNewsCardEnabled);
				_isHideGameNewsCardEnabled = value;
				OnIsHideGameNewsCardEnabledChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsHideGameNewsCardEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsHideCheckinCardEnabled
	{
		get
		{
			return _isHideCheckinCardEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isHideCheckinCardEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsHideCheckinCardEnabled);
				_isHideCheckinCardEnabled = value;
				OnIsHideCheckinCardEnabledChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsHideCheckinCardEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsHideDailyNoteCardEnabled
	{
		get
		{
			return _isHideDailyNoteCardEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isHideDailyNoteCardEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsHideDailyNoteCardEnabled);
				_isHideDailyNoteCardEnabled = value;
				OnIsHideDailyNoteCardEnabledChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsHideDailyNoteCardEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool ShowDailyNoteResin
	{
		get
		{
			return _showDailyNoteResin;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_showDailyNoteResin, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ShowDailyNoteResin);
				_showDailyNoteResin = value;
				OnShowDailyNoteResinChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ShowDailyNoteResin);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool ShowDailyNoteDailyTasks
	{
		get
		{
			return _showDailyNoteDailyTasks;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_showDailyNoteDailyTasks, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ShowDailyNoteDailyTasks);
				_showDailyNoteDailyTasks = value;
				OnShowDailyNoteDailyTasksChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ShowDailyNoteDailyTasks);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool ShowDailyNoteHomeCoin
	{
		get
		{
			return _showDailyNoteHomeCoin;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_showDailyNoteHomeCoin, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ShowDailyNoteHomeCoin);
				_showDailyNoteHomeCoin = value;
				OnShowDailyNoteHomeCoinChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ShowDailyNoteHomeCoin);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool ShowDailyNoteExpeditions
	{
		get
		{
			return _showDailyNoteExpeditions;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_showDailyNoteExpeditions, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ShowDailyNoteExpeditions);
				_showDailyNoteExpeditions = value;
				OnShowDailyNoteExpeditionsChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ShowDailyNoteExpeditions);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool ShowDailyNoteTransformer
	{
		get
		{
			return _showDailyNoteTransformer;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_showDailyNoteTransformer, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ShowDailyNoteTransformer);
				_showDailyNoteTransformer = value;
				OnShowDailyNoteTransformerChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ShowDailyNoteTransformer);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string GameNewsCardTextColor
	{
		get
		{
			return _gameNewsCardTextColor;
		}
		[MemberNotNull("_gameNewsCardTextColor")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_gameNewsCardTextColor, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.GameNewsCardTextColor);
				_gameNewsCardTextColor = value;
				OnGameNewsCardTextColorChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.GameNewsCardTextColor);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public double GameNewsCardTextOpacity
	{
		get
		{
			return _gameNewsCardTextOpacity;
		}
		set
		{
			if (!EqualityComparer<double>.Default.Equals(_gameNewsCardTextOpacity, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.GameNewsCardTextOpacity);
				_gameNewsCardTextOpacity = value;
				OnGameNewsCardTextOpacityChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.GameNewsCardTextOpacity);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string LaunchButtonTextColor
	{
		get
		{
			return _launchButtonTextColor;
		}
		[MemberNotNull("_launchButtonTextColor")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_launchButtonTextColor, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.LaunchButtonTextColor);
				_launchButtonTextColor = value;
				OnLaunchButtonTextColorChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.LaunchButtonTextColor);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public double LaunchButtonTextOpacity
	{
		get
		{
			return _launchButtonTextOpacity;
		}
		set
		{
			if (!EqualityComparer<double>.Default.Equals(_launchButtonTextOpacity, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.LaunchButtonTextOpacity);
				_launchButtonTextOpacity = value;
				OnLaunchButtonTextOpacityChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.LaunchButtonTextOpacity);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string GameCheckinTextColor
	{
		get
		{
			return _gameCheckinTextColor;
		}
		[MemberNotNull("_gameCheckinTextColor")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_gameCheckinTextColor, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.GameCheckinTextColor);
				_gameCheckinTextColor = value;
				OnGameCheckinTextColorChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.GameCheckinTextColor);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public double GameCheckinTextOpacity
	{
		get
		{
			return _gameCheckinTextOpacity;
		}
		set
		{
			if (!EqualityComparer<double>.Default.Equals(_gameCheckinTextOpacity, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.GameCheckinTextOpacity);
				_gameCheckinTextOpacity = value;
				OnGameCheckinTextOpacityChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.GameCheckinTextOpacity);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public WindowBackdropType CurrentWindowBackdrop
	{
		get
		{
			return _currentWindowBackdrop;
		}
		set
		{
			if (!EqualityComparer<WindowBackdropType>.Default.Equals(_currentWindowBackdrop, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CurrentWindowBackdrop);
				_currentWindowBackdrop = value;
				OnCurrentWindowBackdropChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CurrentWindowBackdrop);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string WebView2CacheSize
	{
		get
		{
			return _webView2CacheSize;
		}
		[MemberNotNull("_webView2CacheSize")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_webView2CacheSize, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.WebView2CacheSize);
				_webView2CacheSize = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.WebView2CacheSize);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsAutoCheckinEnabled
	{
		get
		{
			return _isAutoCheckinEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isAutoCheckinEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsAutoCheckinEnabled);
				_isAutoCheckinEnabled = value;
				OnIsAutoCheckinEnabledChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsAutoCheckinEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsShowPresetCardEnabled
	{
		get
		{
			return _isShowPresetCardEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isShowPresetCardEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsShowPresetCardEnabled);
				_isShowPresetCardEnabled = value;
				OnIsShowPresetCardEnabledChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsShowPresetCardEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsShowWidgetCardEnabled
	{
		get
		{
			return _isShowWidgetCardEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isShowWidgetCardEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsShowWidgetCardEnabled);
				_isShowWidgetCardEnabled = value;
				OnIsShowWidgetCardEnabledChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsShowWidgetCardEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool ShowWidgetGacha
	{
		get
		{
			return _showWidgetGacha;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_showWidgetGacha, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ShowWidgetGacha);
				_showWidgetGacha = value;
				OnShowWidgetGachaChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ShowWidgetGacha);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool ShowWidgetAchievement
	{
		get
		{
			return _showWidgetAchievement;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_showWidgetAchievement, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ShowWidgetAchievement);
				_showWidgetAchievement = value;
				OnShowWidgetAchievementChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ShowWidgetAchievement);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool ShowWidgetInventory
	{
		get
		{
			return _showWidgetInventory;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_showWidgetInventory, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ShowWidgetInventory);
				_showWidgetInventory = value;
				OnShowWidgetInventoryChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ShowWidgetInventory);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool ShowWidgetPlayerRole
	{
		get
		{
			return _showWidgetPlayerRole;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_showWidgetPlayerRole, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ShowWidgetPlayerRole);
				_showWidgetPlayerRole = value;
				OnShowWidgetPlayerRoleChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ShowWidgetPlayerRole);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool ShowWidgetDailyNoteWindow
	{
		get
		{
			return _showWidgetDailyNoteWindow;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_showWidgetDailyNoteWindow, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ShowWidgetDailyNoteWindow);
				_showWidgetDailyNoteWindow = value;
				OnShowWidgetDailyNoteWindowChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ShowWidgetDailyNoteWindow);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool ShowWidgetVideo
	{
		get
		{
			return _showWidgetVideo;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_showWidgetVideo, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ShowWidgetVideo);
				_showWidgetVideo = value;
				OnShowWidgetVideoChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ShowWidgetVideo);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool ShowWidgetBBS
	{
		get
		{
			return _showWidgetBBS;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_showWidgetBBS, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ShowWidgetBBS);
				_showWidgetBBS = value;
				OnShowWidgetBBSChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ShowWidgetBBS);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public AppProcessPriority AppProcessPriority
	{
		get
		{
			return _appProcessPriority;
		}
		set
		{
			if (!EqualityComparer<AppProcessPriority>.Default.Equals(_appProcessPriority, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AppProcessPriority);
				_appProcessPriority = value;
				OnAppProcessPriorityChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AppProcessPriority);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string CustomBackgroundApiUrl
	{
		get
		{
			return _customBackgroundApiUrl;
		}
		[MemberNotNull("_customBackgroundApiUrl")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_customBackgroundApiUrl, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CustomBackgroundApiUrl);
				_customBackgroundApiUrl = value;
				OnCustomBackgroundApiUrlChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CustomBackgroundApiUrl);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string CurrentBackgroundApiUrl
	{
		get
		{
			return _currentBackgroundApiUrl;
		}
		[MemberNotNull("_currentBackgroundApiUrl")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_currentBackgroundApiUrl, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CurrentBackgroundApiUrl);
				_currentBackgroundApiUrl = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CurrentBackgroundApiUrl);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string LaunchButtonOverlayColor
	{
		get
		{
			return _launchButtonOverlayColor;
		}
		[MemberNotNull("_launchButtonOverlayColor")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_launchButtonOverlayColor, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.LaunchButtonOverlayColor);
				_launchButtonOverlayColor = value;
				OnLaunchButtonOverlayColorChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.LaunchButtonOverlayColor);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsCpuUsageWarningEnabled
	{
		get
		{
			return _isCpuUsageWarningEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isCpuUsageWarningEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsCpuUsageWarningEnabled);
				_isCpuUsageWarningEnabled = value;
				OnIsCpuUsageWarningEnabledChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsCpuUsageWarningEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public double CpuUsageWarningThreshold
	{
		get
		{
			return _cpuUsageWarningThreshold;
		}
		set
		{
			if (!EqualityComparer<double>.Default.Equals(_cpuUsageWarningThreshold, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CpuUsageWarningThreshold);
				_cpuUsageWarningThreshold = value;
				OnCpuUsageWarningThresholdChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CpuUsageWarningThreshold);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsMemoryReleaseEnabled
	{
		get
		{
			return _isMemoryReleaseEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isMemoryReleaseEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsMemoryReleaseEnabled);
				_isMemoryReleaseEnabled = value;
				OnIsMemoryReleaseEnabledChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsMemoryReleaseEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsScreenshotEnabled
	{
		get
		{
			return _isScreenshotEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isScreenshotEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsScreenshotEnabled);
				_isScreenshotEnabled = value;
				OnIsScreenshotEnabledChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsScreenshotEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string ScreenshotHotkey
	{
		get
		{
			return _screenshotHotkey;
		}
		[MemberNotNull("_screenshotHotkey")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_screenshotHotkey, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ScreenshotHotkey);
				_screenshotHotkey = value;
				OnScreenshotHotkeyChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ScreenshotHotkey);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string ScreenshotSavePath
	{
		get
		{
			return _screenshotSavePath;
		}
		[MemberNotNull("_screenshotSavePath")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_screenshotSavePath, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ScreenshotSavePath);
				_screenshotSavePath = value;
				OnScreenshotSavePathChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ScreenshotSavePath);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool HasScreenshotSavePath
	{
		get
		{
			return _hasScreenshotSavePath;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_hasScreenshotSavePath, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HasScreenshotSavePath);
				_hasScreenshotSavePath = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HasScreenshotSavePath);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsUseThirdPartyCDNEnabled
	{
		get
		{
			return _isUseThirdPartyCDNEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isUseThirdPartyCDNEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsUseThirdPartyCDNEnabled);
				_isUseThirdPartyCDNEnabled = value;
				OnIsUseThirdPartyCDNEnabledChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsUseThirdPartyCDNEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsPreviewUpdateAnnouncementEnabled
	{
		get
		{
			return _isPreviewUpdateAnnouncementEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isPreviewUpdateAnnouncementEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsPreviewUpdateAnnouncementEnabled);
				_isPreviewUpdateAnnouncementEnabled = value;
				OnIsPreviewUpdateAnnouncementEnabledChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsPreviewUpdateAnnouncementEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsPluginMirrorAccelerationEnabled
	{
		get
		{
			return _isPluginMirrorAccelerationEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isPluginMirrorAccelerationEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsPluginMirrorAccelerationEnabled);
				_isPluginMirrorAccelerationEnabled = value;
				OnIsPluginMirrorAccelerationEnabledChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsPluginMirrorAccelerationEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IgnoreConstraintRestrictions
	{
		get
		{
			return _ignoreConstraintRestrictions;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_ignoreConstraintRestrictions, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IgnoreConstraintRestrictions);
				_ignoreConstraintRestrictions = value;
				OnIgnoreConstraintRestrictionsChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IgnoreConstraintRestrictions);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IgnorePluginGameVersionRestriction
	{
		get
		{
			return _ignorePluginGameVersionRestriction;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_ignorePluginGameVersionRestriction, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IgnorePluginGameVersionRestriction);
				_ignorePluginGameVersionRestriction = value;
				OnIgnorePluginGameVersionRestrictionChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IgnorePluginGameVersionRestriction);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsCaptchaPopupDisabled
	{
		get
		{
			return _isCaptchaPopupDisabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isCaptchaPopupDisabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsCaptchaPopupDisabled);
				_isCaptchaPopupDisabled = value;
				OnIsCaptchaPopupDisabledChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsCaptchaPopupDisabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsCaptchaNoticeEnabled
	{
		get
		{
			return _isCaptchaNoticeEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isCaptchaNoticeEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsCaptchaNoticeEnabled);
				_isCaptchaNoticeEnabled = value;
				OnIsCaptchaNoticeEnabledChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsCaptchaNoticeEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsTelemetryEnabled
	{
		get
		{
			return _isTelemetryEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isTelemetryEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsTelemetryEnabled);
				_isTelemetryEnabled = value;
				OnIsTelemetryEnabledChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsTelemetryEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsGameCheckinEnabled
	{
		get
		{
			return _isGameCheckinEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isGameCheckinEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsGameCheckinEnabled);
				_isGameCheckinEnabled = value;
				OnIsGameCheckinEnabledChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsGameCheckinEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public ObservableCollection<CheckinGameItem> CheckinGames
	{
		get
		{
			return _checkinGames;
		}
		[MemberNotNull("_checkinGames")]
		set
		{
			if (!EqualityComparer<ObservableCollection<CheckinGameItem>>.Default.Equals(_checkinGames, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CheckinGames);
				_checkinGames = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CheckinGames);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsBatchCheckinEnabled
	{
		get
		{
			return _isBatchCheckinEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isBatchCheckinEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsBatchCheckinEnabled);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CheckinOptionsCaption);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CanEditCheckinOptions);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CanEditCheckinGames);
				_isBatchCheckinEnabled = value;
				OnIsBatchCheckinEnabledChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsBatchCheckinEnabled);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CheckinOptionsCaption);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CanEditCheckinOptions);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CanEditCheckinGames);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsCommunityCheckinEnabled
	{
		get
		{
			return _isCommunityCheckinEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isCommunityCheckinEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsCommunityCheckinEnabled);
				_isCommunityCheckinEnabled = value;
				OnIsCommunityCheckinEnabledChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsCommunityCheckinEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsCloudGameCheckinEnabled
	{
		get
		{
			return _isCloudGameCheckinEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isCloudGameCheckinEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsCloudGameCheckinEnabled);
				_isCloudGameCheckinEnabled = value;
				OnIsCloudGameCheckinEnabledChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsCloudGameCheckinEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public ObservableCollection<CheckinAccountItem> CheckinAccounts
	{
		get
		{
			return _checkinAccounts;
		}
		[MemberNotNull("_checkinAccounts")]
		set
		{
			if (!EqualityComparer<ObservableCollection<CheckinAccountItem>>.Default.Equals(_checkinAccounts, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CheckinAccounts);
				_checkinAccounts = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CheckinAccounts);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public CheckinAccountItem? SelectedCheckinAccount
	{
		get
		{
			return _selectedCheckinAccount;
		}
		set
		{
			if (!EqualityComparer<CheckinAccountItem>.Default.Equals(_selectedCheckinAccount, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SelectedCheckinAccount);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CheckinOptionsCaption);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CanEditCheckinOptions);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CanEditCheckinGames);
				_selectedCheckinAccount = value;
				OnSelectedCheckinAccountChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SelectedCheckinAccount);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CheckinOptionsCaption);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CanEditCheckinOptions);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CanEditCheckinGames);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsLoadingCheckinAccounts
	{
		get
		{
			return _isLoadingCheckinAccounts;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isLoadingCheckinAccounts, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsLoadingCheckinAccounts);
				_isLoadingCheckinAccounts = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsLoadingCheckinAccounts);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsStartupSoundEnabled
	{
		get
		{
			return _isStartupSoundEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isStartupSoundEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsStartupSoundEnabled);
				_isStartupSoundEnabled = value;
				OnIsStartupSoundEnabledChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsStartupSoundEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string StartupSoundPath
	{
		get
		{
			return _startupSoundPath;
		}
		[MemberNotNull("_startupSoundPath")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_startupSoundPath, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.StartupSoundPath);
				_startupSoundPath = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.StartupSoundPath);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool HasCustomStartupSound
	{
		get
		{
			return _hasCustomStartupSound;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_hasCustomStartupSound, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HasCustomStartupSound);
				_hasCustomStartupSound = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HasCustomStartupSound);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string DataPath
	{
		get
		{
			return _dataPath;
		}
		[MemberNotNull("_dataPath")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_dataPath, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.DataPath);
				_dataPath = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.DataPath);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string CachePath
	{
		get
		{
			return _cachePath;
		}
		[MemberNotNull("_cachePath")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_cachePath, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CachePath);
				_cachePath = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CachePath);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string PathError
	{
		get
		{
			return _pathError;
		}
		[MemberNotNull("_pathError")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_pathError, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.PathError);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HasPathError);
				_pathError = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.PathError);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HasPathError);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand ChangeDataPathCommand => changeDataPathCommand ?? (changeDataPathCommand = new AsyncRelayCommand(ChangeDataPathAsync));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand ChangeCachePathCommand => changeCachePathCommand ?? (changeCachePathCommand = new AsyncRelayCommand(ChangeCachePathAsync));

	public event Func<string, Task>? SectionLoadCompleted;

	private async Task ResetLaunchButtonOverlayColorAsync()
	{
		LaunchButtonOverlayColor = "#0078D7";
		await _localSettingsService.SaveSettingAsync("LaunchButtonOverlayColor", "#0078D7");
		WeakReferenceMessenger.Default.Send(new TextStyleChangedMessage());
	}

	private async Task ResetAppThemeColorAsync()
	{
		Color systemAccentColor = GetSystemAccentColor();
		AppThemeColor = string.Empty;
		if (_appThemeColorObj != systemAccentColor)
		{
			_appThemeColorObj = systemAccentColor;
			OnPropertyChanged("AppThemeColorObj");
		}
		ThemeHelper.ApplyThemeColor(ToHexColor(systemAccentColor));
		WeakReferenceMessenger.Default.Send(new AcrylicSettingChangedMessage(isEnabled: true));
		await _localSettingsService.SaveSettingAsync("AppThemeColor", string.Empty);
	}

	private static Color GetSystemAccentColor()
	{
		return ThemeHelper.GetSystemAccentColor();
	}

	private void OnLaunchButtonOverlayColorObjChanged(Color value)
	{
		string text = ToHexColor(value);
		if (LaunchButtonOverlayColor != text)
		{
			LaunchButtonOverlayColor = text;
		}
	}

	private async Task SaveAndApplyAutoThemeColorAsync(bool isEnabled)
	{
		await _localSettingsService.SaveSettingAsync("IsAutoThemeColorEnabled", isEnabled);
		if (!isEnabled)
		{
			await _autoThemeColorService.RestoreManualColorsAsync();
		}
		else
		{
			await ApplyAutoThemeColorFromCurrentBackgroundAsync();
		}
	}

	private async Task ApplyAutoThemeColorFromCurrentBackgroundAsync()
	{
		try
		{
			await _autoThemeColorService.ApplyForCurrentBackgroundAsync();
		}
		catch (Exception)
		{
		}
	}

	private void ApplyAutoThemeColorPreview()
	{
		string themeColorHex = _autoThemeColorService.ThemeColorHex;
		if (!IsAutoThemeColorEnabled || string.IsNullOrWhiteSpace(themeColorHex) || !TryParseColor(themeColorHex, out var color))
		{
			AutoThemeColorPreviewText = string.Empty;
			AutoThemeColorPreviewVisibility = Visibility.Collapsed;
		}
		else
		{
			AutoThemeColorPreviewBrush = new SolidColorBrush(color);
			AutoThemeColorPreviewText = ToHexColor(color);
			AutoThemeColorPreviewVisibility = Visibility.Visible;
		}
	}

	private static bool TryParseColor(string? value, out Color color)
	{
		color = default(Color);
		if (string.IsNullOrWhiteSpace(value))
		{
			return false;
		}
		string text = value.Trim();
		if (text.StartsWith("#"))
		{
			text = text.Substring(1);
		}
		if (text.Length == 3)
		{
			text = $"{text[0]}{text[0]}{text[1]}{text[1]}{text[2]}{text[2]}";
		}
		if (text.Length != 6 && text.Length != 8)
		{
			return false;
		}
		try
		{
			int num = 0;
			byte a = byte.MaxValue;
			if (text.Length == 8)
			{
				a = Convert.ToByte(text.Substring(0, 2), 16);
				num = 2;
			}
			color = Color.FromArgb(a, Convert.ToByte(text.Substring(num, 2), 16), Convert.ToByte(text.Substring(num + 2, 2), 16), Convert.ToByte(text.Substring(num + 4, 2), 16));
			return true;
		}
		catch
		{
			return false;
		}
	}

	private static string ToHexColor(Color color)
	{
		return ThemeHelper.ToHexColor(color);
	}

	private async Task ResetBackgroundApiAsync()
	{
		CustomBackgroundApiUrl = string.Empty;
		CurrentBackgroundApiUrl = GetDefaultBackgroundApiUrl(SelectedServer);
		await _localSettingsService.SaveSettingAsync("CustomBackgroundApiUrl", string.Empty);
		await _localSettingsService.SaveSettingAsync("BackgroundJsonHash", string.Empty);
		await _localSettingsService.SaveSettingAsync("SelectedOnlineBackgroundUrl", string.Empty);
		await _localSettingsService.SaveSettingAsync("SelectedOnlineBackgroundIsVideo", value: false);
		WeakReferenceMessenger.Default.Send(new BackgroundRefreshMessage());
	}

	private static string GetDefaultBackgroundApiUrl(ServerType server)
	{
		return server switch
		{
			ServerType.CN => "https://hyp-api.mihoyo.com/hyp/hyp-connect/api/getAllGameBasicInfo?launcher_id=jGHBHlcOq1&language=zh-cn&game_id=1Z8W5NHUQb", 
			ServerType.OS => "https://sg-hyp-api.hoyoverse.com/hyp/hyp-connect/api/getAllGameBasicInfo?launcher_id=VYTpXlbWo8&game_id=gopR6Cufr3&language=zh-cn", 
			_ => "https://hyp-api.mihoyo.com/hyp/hyp-connect/api/getAllGameBasicInfo?launcher_id=jGHBHlcOq1&language=zh-cn&game_id=1Z8W5NHUQb", 
		};
	}

	private async Task ClearCustomBackgroundAsync()
	{
		try
		{
			await _localSettingsService.SaveSettingAsync<string>("CustomBackgroundPath", null);
			CustomBackgroundPath = null;
			HasCustomBackground = false;
			WeakReferenceMessenger.Default.Send(new BackgroundRefreshMessage());
		}
		catch (Exception)
		{
		}
	}

	private async void ShowDialogMessage(string title, string content)
	{
		try
		{
			await new ContentDialog
			{
				Title = title,
				Content = content,
				CloseButtonText = "Dialog_OK".GetLocalized(),
				XamlRoot = App.MainWindow.Content.XamlRoot
			}.ShowAsync();
		}
		catch
		{
		}
	}

	private async Task LoadCustomBackgroundSettingsAsync()
	{
		_backgroundAntialiasLoaded = false;
		object obj = await _localSettingsService.ReadSettingAsync("CustomBackgroundPath");
		if (obj != null)
		{
			CustomBackgroundPath = obj.ToString();
			HasCustomBackground = File.Exists(CustomBackgroundPath);
		}
		else
		{
			CustomBackgroundPath = null;
			HasCustomBackground = false;
		}
		object obj2 = await _localSettingsService.ReadSettingAsync("IsBackgroundSlideshowEnabled");
		IsBackgroundSlideshowEnabled = obj2 != null && Convert.ToBoolean(obj2);
		object obj3 = await _localSettingsService.ReadSettingAsync("BackgroundSlideshowFolder");
		if (obj3 != null)
		{
			BackgroundSlideshowFolder = obj3.ToString();
			HasBackgroundSlideshowFolder = Directory.Exists(BackgroundSlideshowFolder);
		}
		else
		{
			BackgroundSlideshowFolder = null;
			HasBackgroundSlideshowFolder = false;
		}
		object obj4 = await _localSettingsService.ReadSettingAsync("BackgroundSlideshowInterval");
		if (obj4 != null)
		{
			BackgroundSlideshowInterval = Convert.ToInt32(obj4);
		}
		else
		{
			BackgroundSlideshowInterval = 60;
		}
		object obj5 = await _localSettingsService.ReadSettingAsync("IsRandomBackgroundEnabled");
		IsRandomBackgroundEnabled = obj5 != null && Convert.ToBoolean(obj5);
		RandomBackgroundType = RandomBackgroundService.ParseType((await _localSettingsService.ReadSettingAsync("RandomBackgroundType"))?.ToString());
		BackgroundQuality = await BackgroundImageQualitySettings.GetEffectiveQualityAsync();
		_backgroundQualityLoaded = true;
		(bool, int) tuple = await BackgroundImageAntialiasSettings.GetAsync();
		IsBackgroundImageAntialiasEnabled = tuple.Item1;
		BackgroundImageAntialiasStrength = tuple.Item2;
		_backgroundAntialiasLoaded = true;
	}

	private async Task ApplyBackgroundQualityAsync(BackgroundImageQuality value)
	{
		int version = ++_backgroundQualityChangeVersion;
		try
		{
			await BackgroundImageQualitySettings.SetUserQualityAsync(value);
		}
		catch (Exception)
		{
		}
		if (version == _backgroundQualityChangeVersion)
		{
			_backgroundRenderer.ClearImageCaches();
			WeakReferenceMessenger.Default.Send(new BackgroundRefreshMessage());
		}
	}

	private void OnIsBackgroundImageAntialiasEnabledChanged(bool value)
	{
		if (!_isInitializing && _backgroundAntialiasLoaded)
		{
			SaveBackgroundAntialiasEnabledAsync(value);
		}
	}

	private async Task SaveBackgroundAntialiasEnabledAsync(bool value)
	{
		try
		{
			await BackgroundImageAntialiasSettings.SetEnabledAsync(value);
		}
		catch (Exception)
		{
		}
		ScheduleBackgroundAntialiasRefresh();
	}

	private void OnBackgroundImageAntialiasStrengthChanged(double value)
	{
		if (!_isInitializing && _backgroundAntialiasLoaded)
		{
			_antialiasSaveCts?.Cancel();
			SaveBackgroundAntialiasStrengthAsync(token: (_antialiasSaveCts = new CancellationTokenSource()).Token, value: (int)Math.Round(Math.Clamp(value, 0.0, 100.0)));
		}
	}

	private async Task SaveBackgroundAntialiasStrengthAsync(int value, CancellationToken token)
	{
		try
		{
			await Task.Delay(200, token);
		}
		catch (OperationCanceledException)
		{
			return;
		}
		if (!token.IsCancellationRequested)
		{
			try
			{
				await BackgroundImageAntialiasSettings.SetStrengthAsync(value);
			}
			catch (Exception)
			{
			}
			if (IsBackgroundImageAntialiasEnabled)
			{
				ScheduleBackgroundAntialiasRefresh();
			}
		}
	}

	private void ScheduleBackgroundAntialiasRefresh()
	{
		_antialiasRefreshCts?.Cancel();
		RefreshBackgroundAntialiasAsync((_antialiasRefreshCts = new CancellationTokenSource()).Token);
	}

	private async Task RefreshBackgroundAntialiasAsync(CancellationToken token)
	{
		try
		{
			await Task.Delay(250, token);
		}
		catch (OperationCanceledException)
		{
			return;
		}
		if (!token.IsCancellationRequested)
		{
			_backgroundRenderer.ClearImageCaches();
			WeakReferenceMessenger.Default.Send(new BackgroundRefreshMessage());
		}
	}

	private async Task ApplyRandomBackgroundSettingAsync(bool value)
	{
		await _localSettingsService.SaveSettingAsync("IsRandomBackgroundEnabled", value);
		if (value)
		{
			if (IsBackgroundEnabled)
			{
				IsBackgroundEnabled = false;
			}
			if (IsBackgroundSlideshowEnabled)
			{
				IsBackgroundSlideshowEnabled = false;
			}
		}
		else
		{
			RandomBackgroundService.ClearCache();
		}
		WeakReferenceMessenger.Default.Send(new BackgroundRefreshMessage());
	}

	private async Task SelectCustomBackgroundAsync()
	{
		_ = 2;
		try
		{
			string text = await _filePickerService.PickImageOrVideoAsync();
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			bool flag;
			switch (Path.GetExtension(text).ToLowerInvariant())
			{
			case ".mp4":
			case ".webm":
			case ".mkv":
			case ".avi":
			case ".mov":
				flag = true;
				break;
			default:
				flag = false;
				break;
			}
			if (flag && !_devBuildDetectionService.IsDevBuild)
			{
				ShowDialogMessage("Common_Notice".GetLocalized(), "Settings_LiveWallpaperDevOnly".GetLocalized());
				return;
			}
			CustomBackgroundPath = text;
			HasCustomBackground = true;
			if (IsRandomBackgroundEnabled)
			{
				IsRandomBackgroundEnabled = false;
			}
			if (!IsBackgroundEnabled)
			{
				IsBackgroundEnabled = true;
			}
			await _localSettingsService.SaveSettingAsync("CustomBackgroundPath", text);
			WeakReferenceMessenger.Default.Send(new BackgroundRefreshMessage());
			await RefreshMainPageBackground();
		}
		catch (Exception)
		{
		}
	}

	private async Task SelectBackgroundSlideshowFolderAsync()
	{
		_ = 1;
		try
		{
			string text = await _filePickerService.PickFolderAsync();
			if (!string.IsNullOrEmpty(text))
			{
				BackgroundSlideshowFolder = text;
				HasBackgroundSlideshowFolder = true;
				await _localSettingsService.SaveSettingAsync("BackgroundSlideshowFolder", text);
				WeakReferenceMessenger.Default.Send(new BackgroundRefreshMessage());
			}
		}
		catch (Exception)
		{
		}
	}

	private async Task ClearBackgroundSlideshowFolderAsync()
	{
		try
		{
			await _localSettingsService.SaveSettingAsync<string>("BackgroundSlideshowFolder", null);
			BackgroundSlideshowFolder = null;
			HasBackgroundSlideshowFolder = false;
			WeakReferenceMessenger.Default.Send(new BackgroundRefreshMessage());
		}
		catch (Exception)
		{
		}
	}

	private async Task RefreshMainPageBackground()
	{
		await Task.CompletedTask;
	}

	private void CheckAndLimitDailyNoteItems(string settingName, Action revertAction)
	{
		if (!_isUpdatingDailyNote)
		{
			int num = 0;
			if (ShowDailyNoteResin)
			{
				num++;
			}
			if (ShowDailyNoteDailyTasks)
			{
				num++;
			}
			if (ShowDailyNoteHomeCoin)
			{
				num++;
			}
			if (ShowDailyNoteExpeditions)
			{
				num++;
			}
			if (ShowDailyNoteTransformer)
			{
				num++;
			}
			if (num > 3)
			{
				_isUpdatingDailyNote = true;
				revertAction();
				_isUpdatingDailyNote = false;
				return;
			}
			bool value = settingName switch
			{
				"ShowDailyNoteResin" => ShowDailyNoteResin, 
				"ShowDailyNoteDailyTasks" => ShowDailyNoteDailyTasks, 
				"ShowDailyNoteHomeCoin" => ShowDailyNoteHomeCoin, 
				"ShowDailyNoteExpeditions" => ShowDailyNoteExpeditions, 
				"ShowDailyNoteTransformer" => ShowDailyNoteTransformer, 
				_ => false, 
			};
			_localSettingsService.SaveSettingAsync(settingName, value);
			WeakReferenceMessenger.Default.Send(new CardVisibilityChangedMessage());
		}
	}

	private void SaveCheckinOption(string key, bool value)
	{
		if (_isInitializing || _isApplyingCheckinOptions)
		{
			return;
		}
		CheckinOptions checkinOptions = CaptureCheckinOptions();
		if (IsBatchCheckinEnabled)
		{
			CheckinAccountItem selectedCheckinAccount = SelectedCheckinAccount;
			if (selectedCheckinAccount != null)
			{
				selectedCheckinAccount.Options = checkinOptions;
				new CheckinSettingsStore(_localSettingsService).SaveAccountAsync(selectedCheckinAccount.AccountId, checkinOptions);
			}
		}
		else
		{
			_defaultCheckinOptions = checkinOptions;
			_localSettingsService.SaveSettingAsync(key, value);
		}
	}

	private CheckinOptions CaptureCheckinOptions()
	{
		return new CheckinOptions
		{
			IsGameCheckinEnabled = IsGameCheckinEnabled,
			IsCommunityCheckinEnabled = IsCommunityCheckinEnabled,
			IsCloudGameCheckinEnabled = IsCloudGameCheckinEnabled,
			Games = CheckinGames.ToDictionary((CheckinGameItem g) => g.GameBiz, (CheckinGameItem g) => g.IsSelected)
		};
	}

	private void ApplyCheckinOptions()
	{
		CheckinOptions checkinOptions = ((!IsBatchCheckinEnabled) ? _defaultCheckinOptions : (SelectedCheckinAccount?.Options ?? _defaultCheckinOptions));
		_isApplyingCheckinOptions = true;
		try
		{
			IsGameCheckinEnabled = checkinOptions.IsGameCheckinEnabled;
			IsCommunityCheckinEnabled = checkinOptions.IsCommunityCheckinEnabled;
			IsCloudGameCheckinEnabled = checkinOptions.IsCloudGameCheckinEnabled;
			foreach (CheckinGameItem checkinGame in CheckinGames)
			{
				checkinGame.IsSelected = checkinOptions.IsGameEnabled(checkinGame.GameBiz);
			}
		}
		finally
		{
			_isApplyingCheckinOptions = false;
		}
	}

	private async Task LoadCheckinSectionAsync()
	{
		CheckinSettingsStore store = new CheckinSettingsStore(_localSettingsService);
		_defaultCheckinOptions = await store.LoadDefaultsAsync();
		IsAutoCheckinEnabled = await store.ReadBoolAsync("IsAutoCheckinEnabled", defaultValue: false);
		IsBatchCheckinEnabled = await store.ReadBoolAsync("IsBatchCheckinEnabled", defaultValue: false);
		LoadCheckinGames();
		await LoadCheckinAccountsAsync();
		ApplyCheckinOptions();
	}

	private void LoadCheckinGames()
	{
		ObservableCollection<CheckinGameItem> observableCollection = new ObservableCollection<CheckinGameItem>();
		string[] array = new string[6] { "nap_cn", "hkrpg_cn", "nxx_cn", "bh3_cn", "bh2_cn", "hyg_cn" };
		foreach (string gameBiz in array)
		{
			MiyousheCheckinGame game = MiyousheCheckinGame.SupportedGames.First((MiyousheCheckinGame g) => g.GameBiz == gameBiz);
			CheckinGameItem item = new CheckinGameItem(game)
			{
				IsSelected = _defaultCheckinOptions.IsGameEnabled(gameBiz)
			};
			item.PropertyChanged += delegate(object? _, PropertyChangedEventArgs e)
			{
				if (e.PropertyName == "IsSelected")
				{
					SaveCheckinOption(item.SettingKey, item.IsSelected);
				}
			};
			observableCollection.Add(item);
		}
		CheckinGames = observableCollection;
	}

	private async Task LoadCheckinAccountsAsync()
	{
		_ = 4;
		try
		{
			object obj = await _localSettingsService.ReadSettingAsync("CheckinDisabledUids");
			HashSet<string> disabledUids = new HashSet<string>();
			if (obj != null)
			{
				try
				{
					List<string> list = JsonSerializer.Deserialize<List<string>>(obj.ToString() ?? "[]");
					if (list != null)
					{
						disabledUids = new HashSet<string>(list);
					}
				}
				catch
				{
				}
			}
			ObservableCollection<CheckinAccountItem> accounts = new ObservableCollection<CheckinAccountItem>();
			CheckinSettingsStore store = new CheckinSettingsStore(_localSettingsService);
			List<AccountEntry> allAccounts = _accountManager.GetAllAccounts();
			foreach (AccountEntry entry in allAccounts)
			{
				Dictionary<string, string> dictionary = await _accountManager.LoadCookiesAsync(entry.Id);
				if (dictionary != null && dictionary.Count != 0)
				{
					string uid = entry.Stuid;
					string nickname = entry.Nickname ?? string.Format("Account_User_Format".GetLocalized(), uid);
					string key = "CloudComboToken_" + uid;
					bool hasCloudCredential = !string.IsNullOrEmpty((await _localSettingsService.ReadSettingAsync(key))?.ToString());
					ObservableCollection<CheckinAccountItem> observableCollection = accounts;
					CheckinAccountItem checkinAccountItem = new CheckinAccountItem
					{
						AccountId = entry.Id
					};
					CheckinAccountItem checkinAccountItem2 = checkinAccountItem;
					checkinAccountItem2.Options = await store.LoadAccountAsync(entry.Id);
					checkinAccountItem.Uid = uid;
					checkinAccountItem.Nickname = nickname;
					checkinAccountItem.IsSelected = !disabledUids.Contains(uid);
					checkinAccountItem.HasCloudCredential = hasCloudCredential;
					observableCollection.Add(checkinAccountItem);
				}
			}
			string selectedId = SelectedCheckinAccount?.AccountId ?? _accountManager.ActiveAccountId;
			IEnumerable<CheckinAccountItem> accounts2 = accounts;
			CheckinAccounts = new ObservableCollection<CheckinAccountItem>(CheckinSettingsStore.ApplyOrder(accounts2, await store.LoadOrderAsync(), (CheckinAccountItem a) => a.AccountId));
			SelectedCheckinAccount = CheckinAccounts.FirstOrDefault((CheckinAccountItem a) => a.AccountId == selectedId) ?? CheckinAccounts.FirstOrDefault();
			UpdateCheckinAccountMoveAvailability();
			foreach (CheckinAccountItem checkinAccount in CheckinAccounts)
			{
				checkinAccount.PropertyChanged += async delegate(object? s, PropertyChangedEventArgs e)
				{
					if (e.PropertyName == "IsSelected")
					{
						List<string> value = (from a in CheckinAccounts
							where !a.IsSelected
							select a.Uid).ToList();
						await _localSettingsService.SaveSettingAsync("CheckinDisabledUids", JsonSerializer.Serialize(value));
					}
				};
			}
		}
		catch (Exception)
		{
		}
	}

	public async Task MoveCheckinAccountAsync(CheckinAccountItem account, int offset)
	{
		bool flag = _isMovingCheckinAccount;
		if (!flag)
		{
			bool flag2 = ((offset == -1 || offset == 1) ? true : false);
			flag = !flag2;
		}
		if (flag)
		{
			return;
		}
		ObservableCollection<CheckinAccountItem> accounts = CheckinAccounts;
		int oldIndex = accounts.IndexOf(account);
		int newIndex = oldIndex + offset;
		if (oldIndex < 0 || newIndex < 0 || newIndex >= accounts.Count)
		{
			return;
		}
		CheckinAccountItem selectedAccount = SelectedCheckinAccount;
		_isMovingCheckinAccount = true;
		UpdateCheckinAccountMoveAvailability();
		accounts.Move(oldIndex, newIndex);
		SelectedCheckinAccount = selectedAccount;
		try
		{
			if (!(await new CheckinSettingsStore(_localSettingsService).SaveOrderAsync(accounts.Select((CheckinAccountItem a) => a.AccountId))))
			{
				accounts.Move(newIndex, oldIndex);
			}
		}
		catch (Exception)
		{
			accounts.Move(newIndex, oldIndex);
			WeakReferenceMessenger.Default.Send(new NotificationMessage("Checkin_MoveFailed".GetLocalized(), "Checkin_MoveFailedMessage".GetLocalized(), NotificationType.Error));
		}
		finally
		{
			if (CheckinAccounts == accounts)
			{
				SelectedCheckinAccount = selectedAccount;
			}
			_isMovingCheckinAccount = false;
			UpdateCheckinAccountMoveAvailability();
		}
	}

	private void UpdateCheckinAccountMoveAvailability()
	{
		for (int i = 0; i < CheckinAccounts.Count; i++)
		{
			CheckinAccounts[i].CanMoveUp = !_isMovingCheckinAccount && i > 0;
			CheckinAccounts[i].CanMoveDown = !_isMovingCheckinAccount && i < CheckinAccounts.Count - 1;
		}
	}

	private void ApplyCloudCredentialState(CloudCredentialUpdatedMessage message)
	{
		foreach (CheckinAccountItem item in CheckinAccounts.Where((CheckinAccountItem a) => a.Uid == message.Value))
		{
			item.HasCloudCredential = message.HasCredential;
		}
	}

	public static async Task<bool> SaveCloudCredentialAsync(string uid, string credential, string credentialUid)
	{
		if (string.IsNullOrWhiteSpace(uid) || string.IsNullOrWhiteSpace(credential) || !string.Equals(uid, credentialUid, StringComparison.Ordinal))
		{
			return false;
		}
		try
		{
			ILocalSettingsService service = App.GetService<ILocalSettingsService>();
			string key = "CloudComboToken_" + uid;
			if (!(await service.TrySaveSettingAsync(key, credential)))
			{
				return false;
			}
			WeakReferenceMessenger.Default.Send(new CloudCredentialUpdatedMessage(uid, hasCredential: true));
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	public async Task RemoveCloudCredentialAsync(string uid)
	{
		_ = 1;
		try
		{
			string key = "CloudComboToken_" + uid;
			await _localSettingsService.RemoveSettingAsync(key);
			if (!string.IsNullOrEmpty((await _localSettingsService.ReadSettingAsync(key))?.ToString()))
			{
				throw new InvalidOperationException("The cloud credential is still present after deletion.");
			}
			WeakReferenceMessenger.Default.Send(new CloudCredentialUpdatedMessage(uid, hasCredential: false));
		}
		catch (Exception)
		{
			WeakReferenceMessenger.Default.Send(new NotificationMessage("CloudCredential_Title".GetLocalized(), "CloudCredential_RemoveFailed".GetLocalized(), NotificationType.Error));
		}
	}

	public SettingsViewModel(IThemeSelectorService themeSelectorService, IAutoThemeColorService autoThemeColorService, IBackgroundRenderer backgroundRenderer, IDevBuildDetectionService devBuildDetectionService, ILocalSettingsService localSettingsService, INavigationService navigationService, IGameLauncherService gameLauncherService, IFilePickerService filePickerService, INotificationService notificationService, AccountManager accountManager, LaunchConfigurationViewModel launchConfiguration)
	{
		_themeSelectorService = themeSelectorService;
		_autoThemeColorService = autoThemeColorService;
		_backgroundRenderer = backgroundRenderer;
		_devBuildDetectionService = devBuildDetectionService;
		_localSettingsService = localSettingsService;
		_navigationService = navigationService;
		_gameLauncherService = gameLauncherService;
		_filePickerService = filePickerService;
		_notificationService = notificationService;
		_accountManager = accountManager;
		LaunchConfiguration = launchConfiguration;
		_dispatcherQueue = App.MainWindow.DispatcherQueue;
		RegisterSettingSections();
		SelectStartupSoundCommand = new AsyncRelayCommand(SelectStartupSoundAsync);
		ClearStartupSoundCommand = new AsyncRelayCommand(ClearStartupSound);
		CheckUpdateCommand = new RelayCommand(CheckUpdate);
		CheckPreviewUpdateCommand = new RelayCommand(CheckPreviewUpdate);
		CheckRollbackCommand = new RelayCommand(CheckRollback);
		ElementTheme = _themeSelectorService.Theme;
		_versionDescription = GetVersionDescription();
		ClearWebView2CacheCommand = new AsyncRelayCommand(ClearWebView2CacheAsync);
		UpdateWebView2CacheSizeAsync();
		ClearCustomBackgroundCommand = new AsyncRelayCommand(ClearCustomBackgroundAsync);
		ResetBackgroundApiCommand = new AsyncRelayCommand(ResetBackgroundApiAsync);
		ResetCpuUsageWarningSettingsCommand = new AsyncRelayCommand(ResetCpuUsageWarningSettingsAsync);
		ResetLaunchButtonOverlayColorCommand = new AsyncRelayCommand(ResetLaunchButtonOverlayColorAsync);
		ResetAppThemeColorCommand = new AsyncRelayCommand(ResetAppThemeColorAsync);
		WeakReferenceMessenger.Default.Register<TextStyleChangedMessage>(this, delegate
		{
			_dispatcherQueue.TryEnqueue(ApplyAutoThemeColorPreview);
		});
		WeakReferenceMessenger.Default.Register(this, delegate(object r, CloudCredentialUpdatedMessage m)
		{
			_dispatcherQueue.TryEnqueue(delegate
			{
				ApplyCloudCredentialState(m);
			});
		});
		SwitchThemeCommand = new RelayCommand<ElementTheme>(async delegate(ElementTheme param)
		{
			if (ElementTheme != param)
			{
				ElementTheme = param;
				await _themeSelectorService.SetThemeAsync(param);
			}
		});
		SwitchLanguageCommand = new RelayCommand<object>(async delegate(object? param)
		{
			try
			{
				AppLanguage language = (SelectedLanguage = (AppLanguage)Convert.ToInt32(param));
				await ApplyLanguageChangeAsync(language);
			}
			catch (Exception)
			{
			}
		});
		SelectCustomBackgroundCommand = new AsyncRelayCommand(SelectCustomBackgroundAsync);
		SelectBackgroundSlideshowFolderCommand = new AsyncRelayCommand(SelectBackgroundSlideshowFolderAsync);
		ClearBackgroundSlideshowFolderCommand = new AsyncRelayCommand(ClearBackgroundSlideshowFolderAsync);
		SelectScreenshotFolderCommand = new AsyncRelayCommand(SelectScreenshotFolderAsync);
		ClearScreenshotFolderCommand = new AsyncRelayCommand(ClearScreenshotFolderAsync);
		OpenScreenshotFolderCommand = new AsyncRelayCommand(OpenScreenshotFolderAsync);
	}

	private async Task ApplyLanguageChangeAsync(AppLanguage language)
	{
		_ = 1;
		try
		{
			await _localSettingsService.SaveSettingAsync("AppLanguage", (int)language);
			ResourceExtensions.SetLanguage(LanguagePreferenceResolver.Resolve(language, GlobalizationPreferences.Languages));
			if (language == AppLanguage.zhCN || language == AppLanguage.Default)
			{
				SelectedServer = ServerType.CN;
			}
			else
			{
				SelectedServer = ServerType.OS;
			}
			if (await new ContentDialog
			{
				Title = "LanguageChangedTitle".GetLocalized(),
				Content = "LanguageChangedMessage".GetLocalized(),
				PrimaryButtonText = "RestartNowBtn".GetLocalized(),
				CloseButtonText = "RestartLaterBtn".GetLocalized(),
				XamlRoot = App.MainWindow.Content.XamlRoot
			}.ShowAsync() == ContentDialogResult.Primary)
			{
				RestartApp();
			}
		}
		catch (Exception)
		{
		}
	}

	private static void RestartApp()
	{
		if (!AppRestartHelper.TryRestart())
		{
			WeakReferenceMessenger.Default.Send(new NotificationMessage("Restart_FailedTitle".GetLocalized(), "Restart_FailedMessage".GetLocalized(), NotificationType.Warning, 6000));
		}
	}

	private async Task ResetCpuUsageWarningSettingsAsync()
	{
		IsCpuUsageWarningEnabled = true;
		CpuUsageWarningThreshold = 30.0;
		await _localSettingsService.SaveSettingAsync("IsCpuUsageWarningEnabled", value: true);
		await _localSettingsService.SaveSettingAsync("CpuUsageWarningThreshold", 30.0);
	}

	private void ApplyProcessPriority(AppProcessPriority priority)
	{
		try
		{
			Process currentProcess = Process.GetCurrentProcess();
			switch (priority)
			{
			case AppProcessPriority.Normal:
				currentProcess.PriorityClass = ProcessPriorityClass.Normal;
				break;
			case AppProcessPriority.AboveNormal:
				currentProcess.PriorityClass = ProcessPriorityClass.AboveNormal;
				break;
			case AppProcessPriority.High:
				currentProcess.PriorityClass = ProcessPriorityClass.High;
				break;
			}
		}
		catch (Exception)
		{
		}
	}

	private async Task LoadAppearanceSectionAsync()
	{
		ElementTheme = _themeSelectorService.Theme;
		AppThemeColor = (await _localSettingsService.ReadSettingAsync("AppThemeColor"))?.ToString() ?? string.Empty;
		if (string.IsNullOrWhiteSpace(AppThemeColor))
		{
			_appThemeColorObj = GetSystemAccentColor();
			OnPropertyChanged("AppThemeColorObj");
		}
		LaunchButtonOverlayColor = (await _localSettingsService.ReadSettingAsync("LaunchButtonOverlayColor"))?.ToString() ?? "#0078D7";
		object obj = await _localSettingsService.ReadSettingAsync("IsAutoThemeColorEnabled");
		IsAutoThemeColorEnabled = obj != null && Convert.ToBoolean(obj);
		ApplyAutoThemeColorPreview();
	}

	private async Task LoadHomeCardsSectionAsync()
	{
		object obj = await _localSettingsService.ReadSettingAsync("IsHideGameNewsCardEnabled");
		IsHideGameNewsCardEnabled = obj != null && Convert.ToBoolean(obj);
		object obj2 = await _localSettingsService.ReadSettingAsync("IsHideCheckinCardEnabled");
		IsHideCheckinCardEnabled = obj2 != null && Convert.ToBoolean(obj2);
		object obj3 = await _localSettingsService.ReadSettingAsync("IsShowPresetCardEnabled");
		IsShowPresetCardEnabled = obj3 == null || Convert.ToBoolean(obj3);
		object obj4 = await _localSettingsService.ReadSettingAsync("IsShowWidgetCardEnabled");
		IsShowWidgetCardEnabled = obj4 == null || Convert.ToBoolean(obj4);
	}

	private async Task LoadGameAnnouncementSectionAsync()
	{
		AnnouncementViewMode = ((await _localSettingsService.ReadSettingAsync("AnnouncementViewMode") is string value && Enum.TryParse<AnnouncementViewMode>(value, out var result)) ? result : AnnouncementViewMode.New);
	}

	private async Task LoadWidgetsSectionAsync()
	{
		object obj = await _localSettingsService.ReadSettingAsync("ShowWidgetGacha");
		ShowWidgetGacha = obj == null || Convert.ToBoolean(obj);
		object obj2 = await _localSettingsService.ReadSettingAsync("ShowWidgetAchievement");
		ShowWidgetAchievement = obj2 == null || Convert.ToBoolean(obj2);
		object obj3 = await _localSettingsService.ReadSettingAsync("ShowWidgetInventory");
		ShowWidgetInventory = obj3 == null || Convert.ToBoolean(obj3);
		object obj4 = await _localSettingsService.ReadSettingAsync("ShowWidgetPlayerRole");
		ShowWidgetPlayerRole = obj4 == null || Convert.ToBoolean(obj4);
		object obj5 = await _localSettingsService.ReadSettingAsync("ShowWidgetDailyNoteWindow");
		ShowWidgetDailyNoteWindow = obj5 == null || Convert.ToBoolean(obj5);
		object obj6 = await _localSettingsService.ReadSettingAsync("ShowWidgetVideo");
		ShowWidgetVideo = obj6 == null || Convert.ToBoolean(obj6);
		object obj7 = await _localSettingsService.ReadSettingAsync("ShowWidgetBBS");
		ShowWidgetBBS = obj7 == null || Convert.ToBoolean(obj7);
	}

	private async Task LoadNotesSectionAsync()
	{
		object obj = await _localSettingsService.ReadSettingAsync("IsHideDailyNoteCardEnabled");
		IsHideDailyNoteCardEnabled = obj != null && Convert.ToBoolean(obj);
		bool wasUpdatingDailyNote = _isUpdatingDailyNote;
		_isUpdatingDailyNote = true;
		try
		{
			int activeCount = 0;
			object obj2 = await _localSettingsService.ReadSettingAsync("ShowDailyNoteResin");
			ShowDailyNoteResin = obj2 == null || Convert.ToBoolean(obj2);
			if (ShowDailyNoteResin)
			{
				activeCount++;
			}
			object obj3 = await _localSettingsService.ReadSettingAsync("ShowDailyNoteDailyTasks");
			ShowDailyNoteDailyTasks = (obj3 == null || Convert.ToBoolean(obj3)) && activeCount < 3;
			if (ShowDailyNoteDailyTasks)
			{
				activeCount++;
			}
			object obj4 = await _localSettingsService.ReadSettingAsync("ShowDailyNoteHomeCoin");
			ShowDailyNoteHomeCoin = (obj4 == null || Convert.ToBoolean(obj4)) && activeCount < 3;
			if (ShowDailyNoteHomeCoin)
			{
				activeCount++;
			}
			object obj5 = await _localSettingsService.ReadSettingAsync("ShowDailyNoteExpeditions");
			ShowDailyNoteExpeditions = (obj5 == null || Convert.ToBoolean(obj5)) && activeCount < 3;
			if (ShowDailyNoteExpeditions)
			{
				activeCount++;
			}
			object obj6 = await _localSettingsService.ReadSettingAsync("ShowDailyNoteTransformer");
			ShowDailyNoteTransformer = (obj6 == null || Convert.ToBoolean(obj6)) && activeCount < 3;
		}
		finally
		{
			_isUpdatingDailyNote = wasUpdatingDailyNote;
		}
	}

	private async Task LoadHomeTextSectionAsync()
	{
		GameNewsCardTextColor = (await _localSettingsService.ReadSettingAsync("GameNewsCardTextColor"))?.ToString() ?? "#FFFFFF";
		object obj = await _localSettingsService.ReadSettingAsync("GameNewsCardTextOpacity");
		GameNewsCardTextOpacity = ((obj != null) ? Convert.ToDouble(obj) : 1.0);
		LaunchButtonTextColor = (await _localSettingsService.ReadSettingAsync("LaunchButtonTextColor"))?.ToString() ?? "#FFFFFF";
		object obj2 = await _localSettingsService.ReadSettingAsync("LaunchButtonTextOpacity");
		LaunchButtonTextOpacity = ((obj2 != null) ? Convert.ToDouble(obj2) : 1.0);
		GameCheckinTextColor = (await _localSettingsService.ReadSettingAsync("GameCheckinTextColor"))?.ToString() ?? "#FFFFFF";
		object obj3 = await _localSettingsService.ReadSettingAsync("GameCheckinTextOpacity");
		GameCheckinTextOpacity = ((obj3 != null) ? Convert.ToDouble(obj3) : 1.0);
	}

	private async Task LoadBackgroundSectionAsync()
	{
		object obj = await _localSettingsService.ReadSettingAsync("BackgroundServer");
		SelectedServer = ((obj != null) ? ((ServerType)Convert.ToInt32(obj)) : ServerType.CN);
		CustomBackgroundApiUrl = (await _localSettingsService.ReadSettingAsync("CustomBackgroundApiUrl"))?.ToString() ?? string.Empty;
		CurrentBackgroundApiUrl = (string.IsNullOrWhiteSpace(CustomBackgroundApiUrl) ? GetDefaultBackgroundApiUrl(SelectedServer) : CustomBackgroundApiUrl);
		object obj2 = await _localSettingsService.ReadSettingAsync("IsBackgroundEnabled");
		IsBackgroundEnabled = obj2 == null || Convert.ToBoolean(obj2);
		object obj3 = await _localSettingsService.ReadSettingAsync("IsAcrylicOverlayEnabled");
		IsAcrylicOverlayEnabled = obj3 == null || Convert.ToBoolean(obj3);
		object obj4 = await _localSettingsService.ReadSettingAsync("IsPageOverlaySemiTransparentEnabled");
		IsPageOverlaySemiTransparentEnabled = obj4 != null && Convert.ToBoolean(obj4);
		object obj5 = await _localSettingsService.ReadSettingAsync("PageOverlayTargetOpacity");
		PageOverlayTargetOpacity = ((obj5 != null && double.TryParse(obj5.ToString(), out var result)) ? Math.Clamp(result, 0.1, 1.0) : 0.7);
		GlobalBackgroundOverlayOpacity = await ReadDoubleSettingAsync("GlobalBackgroundOverlayOpacity", 0.0);
		ContentFrameBackgroundOpacity = await ReadDoubleSettingAsync("ContentFrameBackgroundOpacity", 0.5);
		PanelBackgroundOpacity = await ReadDoubleSettingAsync("PanelBackgroundOpacity", 0.5);
		GlobalBackgroundImageOpacity = await ReadDoubleSettingAsync("GlobalBackgroundImageOpacity", 1.0);
		await LoadCustomBackgroundSettingsAsync();
	}

	private async Task<double> ReadDoubleSettingAsync(string key, double fallback)
	{
		object obj = await _localSettingsService.ReadSettingAsync(key);
		if (obj == null)
		{
			return fallback;
		}
		try
		{
			return Convert.ToDouble(obj);
		}
		catch
		{
			return fallback;
		}
	}

	private async Task LoadWindowEffectsSectionAsync()
	{
		object obj = await _localSettingsService.ReadSettingAsync("WindowBackdrop");
		CurrentWindowBackdrop = ((obj == null) ? WindowBackdropType.Acrylic : ((WindowBackdropType)Convert.ToInt32(obj)));
		object obj2 = await _localSettingsService.ReadSettingAsync("IsHamburgerButtonEnabled");
		IsHamburgerButtonEnabled = obj2 != null && Convert.ToBoolean(obj2);
	}

	private Task LoadLaunchConfigSectionAsync()
	{
		return LaunchConfiguration.LoadAsync();
	}

	private async Task LoadScreenshotSectionAsync()
	{
		object obj = await _localSettingsService.ReadSettingAsync("IsScreenshotEnabled");
		IsScreenshotEnabled = obj != null && Convert.ToBoolean(obj);
		ScreenshotHotkey = (await _localSettingsService.ReadSettingAsync("ScreenshotHotkey"))?.ToString() ?? "F12";
		ScreenshotSavePath = (await _localSettingsService.ReadSettingAsync("ScreenshotSavePath"))?.ToString();
		HasScreenshotSavePath = !string.IsNullOrEmpty(ScreenshotSavePath);
	}

	private async Task LoadLanguageSectionAsync()
	{
		object obj = await _localSettingsService.ReadSettingAsync("AppLanguage");
		SelectedLanguage = ((obj != null) ? ((AppLanguage)Convert.ToInt32(obj)) : AppLanguage.Default);
		await PluginContentTranslationService.Instance.InitializeAsync();
		IsPluginContentTranslationEnabled = PluginContentTranslationService.Instance.IsEnabled;
	}

	private async Task LoadWindowBehaviorSectionAsync()
	{
		object obj = await _localSettingsService.ReadSettingAsync("MinimizeToTray");
		MinimizeToTray = obj != null && Convert.ToBoolean(obj);
		object obj2 = await _localSettingsService.ReadSettingAsync("IsSaveWindowSizeEnabled");
		IsSaveWindowSizeEnabled = obj2 != null && Convert.ToBoolean(obj2);
		object obj3 = await _localSettingsService.ReadSettingAsync("IsMinWindowSizeLimitEnabled");
		IsMinWindowSizeLimitEnabled = obj3 == null || Convert.ToBoolean(obj3);
		object obj4 = await _localSettingsService.ReadSettingAsync("NotificationPosition");
		NotificationPosition = ((obj4 != null) ? ((NotificationPosition)Convert.ToInt32(obj4)) : NotificationPosition.BottomRight);
		if (!(App.MainWindow is MainWindow mainWindow))
		{
			return;
		}
		IReadOnlyList<NavItemConfig> obj5 = await mainWindow.GetSidebarSettingsAsync();
		NavItems.Clear();
		foreach (NavItemConfig item in obj5)
		{
			NavItems.Add(item);
		}
	}

	private async Task LoadStartupSectionAsync()
	{
		object obj = await _localSettingsService.ReadSettingAsync("IsStartupEnabled");
		bool flag = obj != null && Convert.ToBoolean(obj);
		bool flag2 = (IsStartupEnabled = StartupManager.IsRegistered());
		if (flag2 != flag)
		{
			await _localSettingsService.SaveSettingAsync("IsStartupEnabled", flag2);
		}
	}

	private async Task LoadStartupSoundSectionAsync()
	{
		object obj = await _localSettingsService.ReadSettingAsync("IsStartupSoundEnabled");
		IsStartupSoundEnabled = obj != null && Convert.ToBoolean(obj);
		object obj2 = await _localSettingsService.ReadSettingAsync("StartupSoundPath");
		if (obj2 != null)
		{
			StartupSoundPath = obj2.ToString();
			HasCustomStartupSound = File.Exists(StartupSoundPath);
		}
		else
		{
			StartupSoundPath = null;
			HasCustomStartupSound = false;
		}
	}

	private async Task LoadAdvancedOptionsSectionAsync()
	{
		UpdateWebView2CacheSizeAsync();
		IsTelemetryEnabled = await TelemetryOptIn.ResolveEnabledAsync(_localSettingsService);
		object obj = await _localSettingsService.ReadSettingAsync("IsCpuUsageWarningEnabled");
		IsCpuUsageWarningEnabled = obj == null || Convert.ToBoolean(obj);
		object obj2 = await _localSettingsService.ReadSettingAsync("CpuUsageWarningThreshold");
		CpuUsageWarningThreshold = ((obj2 != null) ? Math.Clamp(Convert.ToDouble(obj2), 5.0, 100.0) : 30.0);
		object obj3 = await _localSettingsService.ReadSettingAsync("IsMemoryReleaseEnabled");
		IsMemoryReleaseEnabled = obj3 == null || Convert.ToBoolean(obj3);
		object obj4 = await _localSettingsService.ReadSettingAsync("AppProcessPriority");
		AppProcessPriority = ((obj4 != null) ? ((AppProcessPriority)Convert.ToInt32(obj4)) : AppProcessPriority.Normal);
		object obj5 = await _localSettingsService.ReadSettingAsync("IsCaptchaPopupDisabled");
		IsCaptchaPopupDisabled = obj5 != null && Convert.ToBoolean(obj5);
		object obj6 = await _localSettingsService.ReadSettingAsync("IsCaptchaNoticeEnabled");
		IsCaptchaNoticeEnabled = obj6 == null || Convert.ToBoolean(obj6);
		object obj7 = await _localSettingsService.ReadSettingAsync("IgnoreConstraintRestrictions");
		IgnoreConstraintRestrictions = obj7 != null && Convert.ToBoolean(obj7);
		object obj8 = await _localSettingsService.ReadSettingAsync("IgnorePluginGameVersionRestriction");
		IgnorePluginGameVersionRestriction = obj8 != null && Convert.ToBoolean(obj8);
		object obj9 = await _localSettingsService.ReadSettingAsync("IsShortTermSupportEnabled");
		IsShortTermSupportEnabled = obj9 != null && Convert.ToBoolean(obj9);
		object obj10 = await _localSettingsService.ReadSettingAsync("IsBetterGIIntegrationEnabled");
		IsBetterGIIntegrationEnabled = obj10 != null && Convert.ToBoolean(obj10);
		object obj11 = await _localSettingsService.ReadSettingAsync("IsBetterGICloseOnExitEnabled");
		IsBetterGICloseOnExitEnabled = obj11 != null && Convert.ToBoolean(obj11);
		object obj12 = await _localSettingsService.ReadSettingAsync("BetterGIStartupDelaySeconds");
		BetterGIStartupDelaySeconds = ((obj12 != null) ? Math.Clamp(Convert.ToDouble(obj12), 0.0, 60.0) : 0.0);
	}

	private Task LoadStoragePathSectionAsync()
	{
		RefreshStoragePaths();
		return Task.CompletedTask;
	}

	private async Task LoadUpdateSectionAsync()
	{
		object obj = await _localSettingsService.ReadSettingAsync("IsUseThirdPartyCDNEnabled");
		IsUseThirdPartyCDNEnabled = obj == null || Convert.ToBoolean(obj);
		object obj2 = await _localSettingsService.ReadSettingAsync("IsPreviewUpdateAnnouncementEnabled");
		IsPreviewUpdateAnnouncementEnabled = obj2 == null || Convert.ToBoolean(obj2);
		object obj3 = await _localSettingsService.ReadSettingAsync("IsPluginMirrorAccelerationEnabled");
		IsPluginMirrorAccelerationEnabled = obj3 == null || Convert.ToBoolean(obj3);
	}

	private static Task LoadAboutSectionAsync()
	{
		return Task.CompletedTask;
	}

	private static Task LoadSecurityAuthSectionAsync()
	{
		return Task.CompletedTask;
	}

	private async Task SelectScreenshotFolderAsync()
	{
		try
		{
			string text = await _filePickerService.PickFolderAsync();
			if (!string.IsNullOrEmpty(text))
			{
				ScreenshotSavePath = text;
			}
		}
		catch (Exception)
		{
		}
	}

	private async Task ClearScreenshotFolderAsync()
	{
		ScreenshotSavePath = null;
		HasScreenshotSavePath = false;
		await _localSettingsService.SaveSettingAsync<string>("ScreenshotSavePath", null);
	}

	private async Task OpenScreenshotFolderAsync()
	{
		string text = ScreenshotSavePath;
		if (string.IsNullOrEmpty(text))
		{
			text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "FufuScreenshots");
		}
		if (Directory.Exists(text))
		{
			Process.Start(new ProcessStartInfo
			{
				FileName = text,
				UseShellExecute = true
			});
		}
		else
		{
			Directory.CreateDirectory(text);
			Process.Start(new ProcessStartInfo
			{
				FileName = text,
				UseShellExecute = true
			});
		}
		await Task.CompletedTask;
	}

	private void RegisterSettingSections()
	{
		RegisterSection("AppearanceItem", LoadAppearanceSectionAsync);
		RegisterSection("HomeCardsItem", LoadHomeCardsSectionAsync);
		RegisterSection("GameAnnouncementItem", LoadGameAnnouncementSectionAsync);
		RegisterSection("WidgetsItem", LoadWidgetsSectionAsync);
		RegisterSection("NotesItem", LoadNotesSectionAsync);
		RegisterSection("HomeTextItem", LoadHomeTextSectionAsync);
		RegisterSection("ImageSourceItem", () => Task.CompletedTask);
		RegisterSection("BackgroundItem", LoadBackgroundSectionAsync);
		RegisterSection("WindowEffectsItem", LoadWindowEffectsSectionAsync);
		RegisterSection("LaunchConfigItem", LoadLaunchConfigSectionAsync);
		RegisterSection("ScreenshotSettingsItem", LoadScreenshotSectionAsync);
		RegisterSection("QuickFpsItem", () => Task.CompletedTask);
		RegisterSection("CheckinSettingsItem", LoadCheckinSectionAsync);
		RegisterSection("LanguageItem", LoadLanguageSectionAsync);
		RegisterSection("WindowBehaviorItem", LoadWindowBehaviorSectionAsync);
		RegisterSection("StartupItem", LoadStartupSectionAsync);
		RegisterSection("StartupSoundItem", LoadStartupSoundSectionAsync);
		RegisterSection("AdvancedOptionsItem", LoadAdvancedOptionsSectionAsync);
		RegisterSection("StoragePathItem", LoadStoragePathSectionAsync);
		RegisterSection("UpdateItem", LoadUpdateSectionAsync);
		RegisterSection("AboutItem", LoadAboutSectionAsync);
		RegisterSection("SecurityAuthItem", LoadSecurityAuthSectionAsync);
		RegisterSection("ServiceStatusItem", () => Task.CompletedTask);
		RegisterSection("McpItem", () => Task.CompletedTask);
	}

	private void RegisterSection(string sectionId, Func<Task> loader)
	{
		if (_sectionLoaders.ContainsKey(sectionId))
		{
			return;
		}
		_sectionOrder.Add(sectionId);
		_sectionLoaders[sectionId] = loader;
		lock (_sectionLock)
		{
			_pendingSections.Add(sectionId);
		}
	}

	public async Task ReloadSettingsAsync()
	{
		ResetSectionLoadState();
		string[] immediateSectionIds = _immediateSectionIds;
		foreach (string sectionId in immediateSectionIds)
		{
			await EnsureSectionLoadedAsync(sectionId);
		}
		EnsurePassRunning();
	}

	public async Task RequestSectionAsync(string sectionId)
	{
		while (true)
		{
			lock (_sectionLock)
			{
				if (!_pendingSections.Contains(sectionId))
				{
					break;
				}
				if (!_requestedSections.Contains(sectionId))
				{
					_requestedSections.Add(sectionId);
				}
			}
			EnsurePassRunning();
			await EnsureSectionLoadedAsync(sectionId);
			lock (_sectionLock)
			{
				if (!_pendingSections.Contains(sectionId))
				{
					break;
				}
			}
		}
	}

	private Task EnsureSectionLoadedAsync(string sectionId)
	{
		bool flag = false;
		TaskCompletionSource<bool> taskCompletionSource;
		lock (_sectionLock)
		{
			if (!_sectionLoaders.ContainsKey(sectionId) || !_pendingSections.Contains(sectionId))
			{
				return Task.CompletedTask;
			}
			if (_sectionSignals.TryGetValue(sectionId, out TaskCompletionSource<bool> value))
			{
				taskCompletionSource = value;
			}
			else
			{
				taskCompletionSource = CreateSectionSignal();
				_sectionSignals[sectionId] = taskCompletionSource;
			}
			if (_loadingSections.Add(sectionId))
			{
				flag = true;
			}
		}
		if (flag)
		{
			RunSectionLoadAsync(sectionId, taskCompletionSource);
		}
		return taskCompletionSource.Task;
	}

	private async Task RunSectionLoadAsync(string sectionId, TaskCompletionSource<bool> signal)
	{
		try
		{
			await LoadSectionAsync(sectionId);
		}
		catch (Exception)
		{
		}
		finally
		{
			lock (_sectionLock)
			{
				if (GetSectionSignal(sectionId) == signal)
				{
					_loadingSections.Remove(sectionId);
					_pendingSections.Remove(sectionId);
				}
			}
			signal.TrySetResult(result: true);
		}
	}

	private async Task LoadSectionAsync(string sectionId)
	{
		bool wasInitializing = _isInitializing;
		_isInitializing = true;
		try
		{
			if (_sectionLoaders.TryGetValue(sectionId, out Func<Task> value))
			{
				await value();
			}
		}
		catch (Exception)
		{
		}
		finally
		{
			_isInitializing = wasInitializing;
		}
		await NotifySectionLoadCompletedAsync(sectionId);
	}

	private async Task NotifySectionLoadCompletedAsync(string sectionId)
	{
		Func<string, Task> func = this.SectionLoadCompleted;
		if (func == null)
		{
			return;
		}
		Delegate[] invocationList = func.GetInvocationList();
		foreach (Delegate obj in invocationList)
		{
			try
			{
				await ((Func<string, Task>)obj)(sectionId);
			}
			catch (Exception)
			{
			}
		}
	}

	private void EnsurePassRunning()
	{
		if (!_dispatcherQueue.HasThreadAccess)
		{
			_dispatcherQueue.TryEnqueue(EnsurePassRunning);
			return;
		}
		lock (_sectionLock)
		{
			if (_sectionPassRunning || _pendingSections.Count == 0)
			{
				return;
			}
			_sectionPassRunning = true;
		}
		RunSectionPassAsync();
	}

	private async Task RunSectionPassAsync()
	{
		while (true)
		{
			string text;
			lock (_sectionLock)
			{
				text = NextPendingSection();
				if (text == null)
				{
					_sectionPassRunning = false;
					break;
				}
			}
			await EnsureSectionLoadedAsync(text);
			await YieldToDispatcherAsync();
		}
	}

	private string? NextPendingSection()
	{
		foreach (string requestedSection in _requestedSections)
		{
			if (_pendingSections.Contains(requestedSection))
			{
				return requestedSection;
			}
		}
		foreach (string item in _sectionOrder)
		{
			if (_pendingSections.Contains(item))
			{
				return item;
			}
		}
		return null;
	}

	private void ResetSectionLoadState()
	{
		lock (_sectionLock)
		{
			foreach (TaskCompletionSource<bool> value in _sectionSignals.Values)
			{
				value.TrySetResult(result: true);
			}
			_sectionSignals.Clear();
			_pendingSections.Clear();
			_loadingSections.Clear();
			_requestedSections.Clear();
			foreach (string item in _sectionOrder)
			{
				_pendingSections.Add(item);
				_sectionSignals[item] = CreateSectionSignal();
			}
		}
	}

	private TaskCompletionSource<bool>? GetSectionSignal(string sectionId)
	{
		if (!_sectionSignals.TryGetValue(sectionId, out TaskCompletionSource<bool> value))
		{
			return null;
		}
		return value;
	}

	private static TaskCompletionSource<bool> CreateSectionSignal()
	{
		return new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
	}

	private Task YieldToDispatcherAsync()
	{
		TaskCompletionSource<bool> completion = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
		if (!_dispatcherQueue.TryEnqueue(DispatcherQueuePriority.Low, delegate
		{
			completion.TrySetResult(result: true);
		}))
		{
			completion.TrySetResult(result: true);
		}
		return completion.Task;
	}

	private async Task SelectStartupSoundAsync()
	{
		_ = 1;
		try
		{
			string text = await _filePickerService.PickAudioFileAsync();
			if (!string.IsNullOrEmpty(text))
			{
				StartupSoundPath = text;
				HasCustomStartupSound = true;
				await _localSettingsService.SaveSettingAsync("StartupSoundPath", text);
			}
		}
		catch (Exception)
		{
		}
	}

	private async Task ClearStartupSound()
	{
		try
		{
			await _localSettingsService.SaveSettingAsync<string>("StartupSoundPath", null);
			StartupSoundPath = null;
			HasCustomStartupSound = false;
		}
		catch (Exception)
		{
		}
	}

	[RelayCommand]
	private async Task ChangeDataPathAsync()
	{
		await ChangeStoragePathAsync(isDataPath: true);
	}

	[RelayCommand]
	private async Task ChangeCachePathAsync()
	{
		await ChangeStoragePathAsync(isDataPath: false);
	}

	private async Task ChangeStoragePathAsync(bool isDataPath)
	{
		_ = 1;
		try
		{
			string text = await _filePickerService.PickFolderAsync();
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			PathError = string.Empty;
			string text2 = (isDataPath ? text : DataPath);
			string text3 = (isDataPath ? CachePath : text);
			if (IsSamePath(text2, DataPath) && IsSamePath(text3, CachePath))
			{
				return;
			}
			string text4 = AppPaths.ValidateCustomPaths(text2, text3);
			if (text4 != null)
			{
				PathError = text4;
				return;
			}
			AppPaths.SaveCustomPaths(text2, text3);
			DataPath = AppPaths.DataDir;
			CachePath = AppPaths.CacheDir;
			if (await new ContentDialog
			{
				Title = "StoragePath_RestartTitle".GetLocalized(),
				Content = "StoragePath_RestartMessage".GetLocalized(),
				PrimaryButtonText = "RestartNowBtn".GetLocalized(),
				CloseButtonText = "RestartLaterBtn".GetLocalized(),
				XamlRoot = App.MainWindow.Content.XamlRoot
			}.ShowAsync() == ContentDialogResult.Primary)
			{
				RestartApp();
			}
		}
		catch (Exception ex)
		{
			PathError = string.Format("StoragePath_Error_SaveFailed".GetLocalized(), ex.Message);
		}
	}

	private static bool IsSamePath(string path1, string path2)
	{
		if (string.IsNullOrWhiteSpace(path1) || string.IsNullOrWhiteSpace(path2))
		{
			return false;
		}
		try
		{
			return string.Equals(Path.GetFullPath(path1).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar), Path.GetFullPath(path2).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar), StringComparison.OrdinalIgnoreCase);
		}
		catch
		{
			return false;
		}
	}

	private void RefreshStoragePaths()
	{
		DataPath = AppPaths.DataDir;
		CachePath = AppPaths.CacheDir;
		PathError = string.Empty;
	}

	private void CheckUpdate()
	{
		LaunchUpdater();
	}

	private void CheckPreviewUpdate()
	{
		LaunchUpdater(isPreview: true);
	}

	private void CheckRollback()
	{
		LaunchUpdater(isPreview: false, rollback: true);
	}

	private void LaunchUpdater(bool isPreview = false, bool rollback = false)
	{
	}

	private static string GetVersionDescription()
	{
		return "FufuLauncher - " + AppVersionHelper.FullVersion;
	}

	private string FormatSize(long bytes)
	{
		if (bytes == 0L)
		{
			return "0 B";
		}
		string[] array = new string[5] { "B", "KB", "MB", "GB", "TB" };
		int num = 0;
		decimal num2 = bytes;
		while (Math.Round(num2 / 1024m) >= 1m)
		{
			num2 /= 1024m;
			num++;
		}
		return $"{num2:n2} {array[num]}";
	}

	private async void UpdateWebView2CacheSizeAsync(bool forceRefresh = false)
	{
		try
		{
			string cacheFolder = Path.Combine(AppContext.BaseDirectory, "FufuLauncher.exe.WebView2");
			if (!Directory.Exists(cacheFolder))
			{
				WebView2CacheSize = "0 MB";
				return;
			}
			if (!forceRefresh && _cachedWebView2CacheSize != null)
			{
				WebView2CacheSize = _cachedWebView2CacheSize;
				return;
			}
			WebView2CacheSize = (_cachedWebView2CacheSize = FormatSize(await Task.Run(() => GetDirectorySize(new DirectoryInfo(cacheFolder)))));
		}
		catch
		{
			WebView2CacheSize = "Common_UnknownSize".GetLocalized();
		}
	}

	private long GetDirectorySize(DirectoryInfo d)
	{
		long num = 0L;
		try
		{
			FileInfo[] files = d.GetFiles();
			foreach (FileInfo fileInfo in files)
			{
				num += fileInfo.Length;
			}
			DirectoryInfo[] directories = d.GetDirectories();
			foreach (DirectoryInfo d2 in directories)
			{
				num += GetDirectorySize(d2);
			}
		}
		catch
		{
		}
		return num;
	}

	private async Task ClearWebView2CacheAsync()
	{
		try
		{
			string cacheFolder = Path.Combine(AppContext.BaseDirectory, "FufuLauncher.exe.WebView2");
			if (Directory.Exists(cacheFolder))
			{
				await Task.Run(delegate
				{
					SafeDeleteDirectory(cacheFolder);
				});
			}
			UpdateWebView2CacheSizeAsync(forceRefresh: true);
		}
		catch (Exception)
		{
		}
	}

	private void SafeDeleteDirectory(string targetDir)
	{
		try
		{
			string[] files = Directory.GetFiles(targetDir);
			string[] directories = Directory.GetDirectories(targetDir);
			string[] array = files;
			foreach (string path in array)
			{
				try
				{
					File.SetAttributes(path, FileAttributes.Normal);
					File.Delete(path);
				}
				catch
				{
				}
			}
			array = directories;
			foreach (string text in array)
			{
				SafeDeleteDirectory(text);
				try
				{
					Directory.Delete(text, recursive: false);
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
	}

	private async Task ApplyStartupEnabledAsync(bool enabled)
	{
		if (StartupManager.TryApply(enabled, out string _))
		{
			await _localSettingsService.SaveSettingAsync("IsStartupEnabled", enabled);
			return;
		}
		bool isInitializing = _isInitializing;
		_isInitializing = true;
		try
		{
			IsStartupEnabled = !enabled;
		}
		finally
		{
			_isInitializing = isInitializing;
		}
		await _localSettingsService.SaveSettingAsync("IsStartupEnabled", !enabled);
		_notificationService.Show("RunAtStartupFailedTitle".GetLocalized(), "RunAtStartupFailedMessage".GetLocalized(), NotificationType.Error);
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnAnnouncementViewModeChanged(AnnouncementViewMode value)
	{
		if (!_isInitializing)
		{
			_localSettingsService.SaveSettingAsync("AnnouncementViewMode", value.ToString());
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnSelectedServerChanged(ServerType value)
	{
		if (!_isInitializing)
		{
			CurrentBackgroundApiUrl = (string.IsNullOrWhiteSpace(CustomBackgroundApiUrl) ? GetDefaultBackgroundApiUrl(value) : CustomBackgroundApiUrl);
			_localSettingsService.SaveSettingAsync("BackgroundServer", (int)value);
			WeakReferenceMessenger.Default.Send(new BackgroundRefreshMessage());
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsBackgroundEnabledChanged(bool value)
	{
		if (!_isInitializing)
		{
			if (value && IsRandomBackgroundEnabled)
			{
				IsRandomBackgroundEnabled = false;
			}
			_localSettingsService.SaveSettingAsync("IsBackgroundEnabled", value);
			WeakReferenceMessenger.Default.Send(new BackgroundRefreshMessage());
			if (!value)
			{
				_backgroundRenderer.ClearCustomBackground();
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsRandomBackgroundEnabledChanged(bool value)
	{
		if (!_isInitializing)
		{
			ApplyRandomBackgroundSettingAsync(value);
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnRandomBackgroundTypeChanged(RandomBackgroundType value)
	{
		if (!_isInitializing)
		{
			_localSettingsService.SaveSettingAsync("RandomBackgroundType", value.ToString());
			RandomBackgroundService.ClearCache();
			WeakReferenceMessenger.Default.Send(new BackgroundRefreshMessage());
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnMinimizeToTrayChanged(bool value)
	{
		if (!_isInitializing)
		{
			_localSettingsService.SaveSettingAsync("MinimizeToTray", value);
			WeakReferenceMessenger.Default.Send(new MinimizeToTrayChangedMessage(value));
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsStartupEnabledChanged(bool value)
	{
		if (!_isInitializing)
		{
			ApplyStartupEnabledAsync(value);
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsBackgroundSlideshowEnabledChanged(bool value)
	{
		if (!_isInitializing)
		{
			if (value && IsRandomBackgroundEnabled)
			{
				IsRandomBackgroundEnabled = false;
			}
			if (value && !IsBackgroundEnabled)
			{
				IsBackgroundEnabled = true;
			}
			_localSettingsService.SaveSettingAsync("IsBackgroundSlideshowEnabled", value);
			WeakReferenceMessenger.Default.Send(new BackgroundRefreshMessage());
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnBackgroundSlideshowIntervalChanged(int value)
	{
		if (!_isInitializing)
		{
			if (value < 1)
			{
				value = 1;
			}
			_localSettingsService.SaveSettingAsync("BackgroundSlideshowInterval", value);
			WeakReferenceMessenger.Default.Send(new BackgroundRefreshMessage());
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnBackgroundQualityChanged(BackgroundImageQuality value)
	{
		if (!_isInitializing && _backgroundQualityLoaded && Enum.IsDefined(typeof(BackgroundImageQuality), value))
		{
			ApplyBackgroundQualityAsync(value);
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnAppThemeColorChanged(string value)
	{
		if (!_isInitializing)
		{
			_localSettingsService.SaveSettingAsync("AppThemeColor", value);
		}
		if (TryParseColor(value, out var color) && _appThemeColorObj != color)
		{
			_appThemeColorObj = color;
			OnPropertyChanged("AppThemeColorObj");
		}
		if (!_isInitializing && !IsAutoThemeColorEnabled)
		{
			WeakReferenceMessenger.Default.Send(new AcrylicSettingChangedMessage(isEnabled: true));
			ThemeHelper.ApplyThemeColor(value);
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnAppThemeColorObjChanged(Color value)
	{
		string text = ToHexColor(value);
		if (AppThemeColor != text)
		{
			AppThemeColor = text;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsAutoThemeColorEnabledChanged(bool value)
	{
		if (!_isInitializing)
		{
			SaveAndApplyAutoThemeColorAsync(value);
			ApplyAutoThemeColorPreview();
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnPanelBackgroundOpacityChanged(double value)
	{
		double num = Math.Clamp(value, 0.0, 1.0);
		if (Math.Abs(num - value) > 0.001)
		{
			PanelBackgroundOpacity = num;
		}
		else if (!_isInitializing)
		{
			_localSettingsService.SaveSettingAsync("PanelBackgroundOpacity", num);
			WeakReferenceMessenger.Default.Send(new PanelOpacityChangedMessage(num));
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsBetterGIIntegrationEnabledChanged(bool value)
	{
		if (!_isInitializing)
		{
			_localSettingsService.SaveSettingAsync("IsBetterGIIntegrationEnabled", value);
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsBetterGICloseOnExitEnabledChanged(bool value)
	{
		if (!_isInitializing)
		{
			_localSettingsService.SaveSettingAsync("IsBetterGICloseOnExitEnabled", value);
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnGlobalBackgroundOverlayOpacityChanged(double value)
	{
		double num = Math.Clamp(value, 0.0, 1.0);
		if (Math.Abs(num - value) > 0.0001)
		{
			GlobalBackgroundOverlayOpacity = num;
		}
		else if (!_isInitializing)
		{
			_localSettingsService.SaveSettingAsync("GlobalBackgroundOverlayOpacity", num);
			WeakReferenceMessenger.Default.Send(new BackgroundOverlayOpacityChangedMessage(num));
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnContentFrameBackgroundOpacityChanged(double value)
	{
		double num = Math.Clamp(value, 0.0, 1.0);
		if (Math.Abs(num - value) > 0.0001)
		{
			ContentFrameBackgroundOpacity = num;
		}
		else if (!_isInitializing)
		{
			_localSettingsService.SaveSettingAsync("ContentFrameBackgroundOpacity", num);
			WeakReferenceMessenger.Default.Send(new FrameBackgroundOpacityChangedMessage(num));
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsSaveWindowSizeEnabledChanged(bool value)
	{
		if (!_isInitializing)
		{
			_localSettingsService.SaveSettingAsync("IsSaveWindowSizeEnabled", value);
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsMinWindowSizeLimitEnabledChanged(bool value)
	{
		if (!_isInitializing)
		{
			_localSettingsService.SaveSettingAsync("IsMinWindowSizeLimitEnabled", value);
			WeakReferenceMessenger.Default.Send(new MinWindowSizeLimitChangedMessage(value));
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnNotificationPositionChanged(NotificationPosition value)
	{
		if (!_isInitializing)
		{
			_localSettingsService.SaveSettingAsync("NotificationPosition", (int)value);
			WeakReferenceMessenger.Default.Send(new ValueChangedMessage<NotificationPosition>(value));
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnGlobalBackgroundImageOpacityChanged(double value)
	{
		double num = Math.Clamp(value, 0.0, 1.0);
		if (Math.Abs(num - value) > 0.0001)
		{
			GlobalBackgroundImageOpacity = num;
		}
		else if (!_isInitializing)
		{
			_localSettingsService.SaveSettingAsync("GlobalBackgroundImageOpacity", num);
			WeakReferenceMessenger.Default.Send(new BackgroundImageOpacityChangedMessage(num));
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsAcrylicOverlayEnabledChanged(bool value)
	{
		if (!_isInitializing)
		{
			_localSettingsService.SaveSettingAsync("IsAcrylicOverlayEnabled", value);
			WeakReferenceMessenger.Default.Send(new OverlayStyleChangedMessage(value));
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsPageOverlaySemiTransparentEnabledChanged(bool value)
	{
		if (!_isInitializing)
		{
			_localSettingsService.SaveSettingAsync("IsPageOverlaySemiTransparentEnabled", value);
			WeakReferenceMessenger.Default.Send(new PageOverlayOpacityModeChangedMessage(value));
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnPageOverlayTargetOpacityChanged(double value)
	{
		if (!_isInitializing)
		{
			double num = Math.Clamp(value, 0.1, 1.0);
			if (Math.Abs(num - value) > 0.0001)
			{
				PageOverlayTargetOpacity = num;
				return;
			}
			_localSettingsService.SaveSettingAsync("PageOverlayTargetOpacity", num);
			WeakReferenceMessenger.Default.Send(new PageOverlayTargetOpacityChangedMessage(num));
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsHamburgerButtonEnabledChanged(bool value)
	{
		if (!_isInitializing)
		{
			_localSettingsService.SaveSettingAsync("IsHamburgerButtonEnabled", value);
			WeakReferenceMessenger.Default.Send(new HamburgerButtonVisibilityChangedMessage(value));
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsPluginContentTranslationEnabledChanged(bool value)
	{
		if (!_isInitializing)
		{
			PluginContentTranslationService.Instance.SetEnabledAsync(value);
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsHideGameNewsCardEnabledChanged(bool value)
	{
		if (!_isInitializing)
		{
			_localSettingsService.SaveSettingAsync("IsHideGameNewsCardEnabled", value);
			WeakReferenceMessenger.Default.Send(new CardVisibilityChangedMessage());
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsHideCheckinCardEnabledChanged(bool value)
	{
		if (!_isInitializing)
		{
			_localSettingsService.SaveSettingAsync("IsHideCheckinCardEnabled", value);
			WeakReferenceMessenger.Default.Send(new CardVisibilityChangedMessage());
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsHideDailyNoteCardEnabledChanged(bool value)
	{
		if (!_isInitializing)
		{
			_localSettingsService.SaveSettingAsync("IsHideDailyNoteCardEnabled", value);
			WeakReferenceMessenger.Default.Send(new CardVisibilityChangedMessage());
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnShowDailyNoteResinChanged(bool value)
	{
		CheckAndLimitDailyNoteItems("ShowDailyNoteResin", delegate
		{
			ShowDailyNoteResin = false;
		});
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnShowDailyNoteDailyTasksChanged(bool value)
	{
		CheckAndLimitDailyNoteItems("ShowDailyNoteDailyTasks", delegate
		{
			ShowDailyNoteDailyTasks = false;
		});
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnShowDailyNoteHomeCoinChanged(bool value)
	{
		CheckAndLimitDailyNoteItems("ShowDailyNoteHomeCoin", delegate
		{
			ShowDailyNoteHomeCoin = false;
		});
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnShowDailyNoteExpeditionsChanged(bool value)
	{
		CheckAndLimitDailyNoteItems("ShowDailyNoteExpeditions", delegate
		{
			ShowDailyNoteExpeditions = false;
		});
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnShowDailyNoteTransformerChanged(bool value)
	{
		CheckAndLimitDailyNoteItems("ShowDailyNoteTransformer", delegate
		{
			ShowDailyNoteTransformer = false;
		});
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnGameNewsCardTextColorChanged(string value)
	{
		if (!_isInitializing)
		{
			_localSettingsService.SaveSettingAsync("GameNewsCardTextColor", value);
			WeakReferenceMessenger.Default.Send(new TextStyleChangedMessage());
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnGameNewsCardTextOpacityChanged(double value)
	{
		if (!_isInitializing)
		{
			_localSettingsService.SaveSettingAsync("GameNewsCardTextOpacity", value);
			WeakReferenceMessenger.Default.Send(new TextStyleChangedMessage());
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnLaunchButtonTextColorChanged(string value)
	{
		if (!_isInitializing)
		{
			_localSettingsService.SaveSettingAsync("LaunchButtonTextColor", value);
			WeakReferenceMessenger.Default.Send(new TextStyleChangedMessage());
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnLaunchButtonTextOpacityChanged(double value)
	{
		if (!_isInitializing)
		{
			_localSettingsService.SaveSettingAsync("LaunchButtonTextOpacity", value);
			WeakReferenceMessenger.Default.Send(new TextStyleChangedMessage());
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnGameCheckinTextColorChanged(string value)
	{
		if (!_isInitializing)
		{
			_localSettingsService.SaveSettingAsync("GameCheckinTextColor", value);
			WeakReferenceMessenger.Default.Send(new TextStyleChangedMessage());
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnGameCheckinTextOpacityChanged(double value)
	{
		if (!_isInitializing)
		{
			_localSettingsService.SaveSettingAsync("GameCheckinTextOpacity", value);
			WeakReferenceMessenger.Default.Send(new TextStyleChangedMessage());
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnCurrentWindowBackdropChanged(WindowBackdropType value)
	{
		if (!_isInitializing)
		{
			_localSettingsService.SaveSettingAsync("WindowBackdrop", (int)value);
			WeakReferenceMessenger.Default.Send(new ValueChangedMessage<WindowBackdropType>(value));
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsAutoCheckinEnabledChanged(bool value)
	{
		if (!_isInitializing)
		{
			_localSettingsService.SaveSettingAsync("IsAutoCheckinEnabled", value);
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsShowPresetCardEnabledChanged(bool value)
	{
		if (!_isInitializing)
		{
			_localSettingsService.SaveSettingAsync("IsShowPresetCardEnabled", value);
			WeakReferenceMessenger.Default.Send(new CardVisibilityChangedMessage());
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsShowWidgetCardEnabledChanged(bool value)
	{
		if (!_isInitializing)
		{
			_localSettingsService.SaveSettingAsync("IsShowWidgetCardEnabled", value);
			WeakReferenceMessenger.Default.Send(new CardVisibilityChangedMessage());
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnShowWidgetGachaChanged(bool value)
	{
		if (!_isInitializing)
		{
			_localSettingsService.SaveSettingAsync("ShowWidgetGacha", value);
			WeakReferenceMessenger.Default.Send(new CardVisibilityChangedMessage());
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnShowWidgetAchievementChanged(bool value)
	{
		if (!_isInitializing)
		{
			_localSettingsService.SaveSettingAsync("ShowWidgetAchievement", value);
			WeakReferenceMessenger.Default.Send(new CardVisibilityChangedMessage());
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnShowWidgetInventoryChanged(bool value)
	{
		if (!_isInitializing)
		{
			_localSettingsService.SaveSettingAsync("ShowWidgetInventory", value);
			WeakReferenceMessenger.Default.Send(new CardVisibilityChangedMessage());
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnShowWidgetPlayerRoleChanged(bool value)
	{
		if (!_isInitializing)
		{
			_localSettingsService.SaveSettingAsync("ShowWidgetPlayerRole", value);
			WeakReferenceMessenger.Default.Send(new CardVisibilityChangedMessage());
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnShowWidgetDailyNoteWindowChanged(bool value)
	{
		if (!_isInitializing)
		{
			_localSettingsService.SaveSettingAsync("ShowWidgetDailyNoteWindow", value);
			WeakReferenceMessenger.Default.Send(new CardVisibilityChangedMessage());
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnShowWidgetVideoChanged(bool value)
	{
		if (!_isInitializing)
		{
			_localSettingsService.SaveSettingAsync("ShowWidgetVideo", value);
			WeakReferenceMessenger.Default.Send(new CardVisibilityChangedMessage());
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnShowWidgetBBSChanged(bool value)
	{
		if (!_isInitializing)
		{
			_localSettingsService.SaveSettingAsync("ShowWidgetBBS", value);
			WeakReferenceMessenger.Default.Send(new CardVisibilityChangedMessage());
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnAppProcessPriorityChanged(AppProcessPriority value)
	{
		if (!_isInitializing)
		{
			_localSettingsService.SaveSettingAsync("AppProcessPriority", (int)value);
		}
		ApplyProcessPriority(value);
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnCustomBackgroundApiUrlChanged(string value)
	{
		if (!_isInitializing)
		{
			string text = value?.Trim() ?? string.Empty;
			if (string.IsNullOrEmpty(text) || (Uri.TryCreate(text, UriKind.Absolute, out Uri result) && (!(result.Scheme != Uri.UriSchemeHttp) || !(result.Scheme != Uri.UriSchemeHttps))))
			{
				_localSettingsService.SaveSettingAsync("CustomBackgroundApiUrl", text);
				CurrentBackgroundApiUrl = (string.IsNullOrWhiteSpace(text) ? GetDefaultBackgroundApiUrl(SelectedServer) : text);
				_localSettingsService.SaveSettingAsync("BackgroundJsonHash", string.Empty);
				_localSettingsService.SaveSettingAsync("SelectedOnlineBackgroundUrl", string.Empty);
				_localSettingsService.SaveSettingAsync("SelectedOnlineBackgroundIsVideo", value: false);
				WeakReferenceMessenger.Default.Send(new BackgroundRefreshMessage());
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnLaunchButtonOverlayColorChanged(string value)
	{
		if (TryParseColor(value, out var color) && _launchButtonOverlayColorObj != color)
		{
			_launchButtonOverlayColorObj = color;
			OnPropertyChanged("LaunchButtonOverlayColorObj");
		}
		if (!_isInitializing)
		{
			_localSettingsService.SaveSettingAsync("LaunchButtonOverlayColor", value);
			WeakReferenceMessenger.Default.Send(new TextStyleChangedMessage());
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsCpuUsageWarningEnabledChanged(bool value)
	{
		if (!_isInitializing)
		{
			_localSettingsService.SaveSettingAsync("IsCpuUsageWarningEnabled", value);
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnCpuUsageWarningThresholdChanged(double value)
	{
		if (!_isInitializing)
		{
			_localSettingsService.SaveSettingAsync("CpuUsageWarningThreshold", Math.Clamp(value, 5.0, 100.0));
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsMemoryReleaseEnabledChanged(bool value)
	{
		if (!_isInitializing)
		{
			_localSettingsService.SaveSettingAsync("IsMemoryReleaseEnabled", value);
			WeakReferenceMessenger.Default.Send(new MemoryReleaseEnabledChangedMessage(value));
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsScreenshotEnabledChanged(bool value)
	{
		if (!_isInitializing)
		{
			_localSettingsService.SaveSettingAsync("IsScreenshotEnabled", value);
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnScreenshotHotkeyChanged(string value)
	{
		if (!_isInitializing)
		{
			_localSettingsService.SaveSettingAsync("ScreenshotHotkey", value);
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnScreenshotSavePathChanged(string value)
	{
		if (!_isInitializing)
		{
			HasScreenshotSavePath = !string.IsNullOrEmpty(value);
			_localSettingsService.SaveSettingAsync("ScreenshotSavePath", value);
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsUseThirdPartyCDNEnabledChanged(bool value)
	{
		if (!_isInitializing)
		{
			_localSettingsService.SaveSettingAsync("IsUseThirdPartyCDNEnabled", value);
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsPreviewUpdateAnnouncementEnabledChanged(bool value)
	{
		if (!_isInitializing)
		{
			_localSettingsService.SaveSettingAsync("IsPreviewUpdateAnnouncementEnabled", value);
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsPluginMirrorAccelerationEnabledChanged(bool value)
	{
		if (!_isInitializing)
		{
			_localSettingsService.SaveSettingAsync("IsPluginMirrorAccelerationEnabled", value);
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIgnoreConstraintRestrictionsChanged(bool value)
	{
		if (!_isInitializing)
		{
			_localSettingsService.SaveSettingAsync("IgnoreConstraintRestrictions", value);
			App.GetService<ConstraintService>().SetIgnoreRestrictionsAsync(value);
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIgnorePluginGameVersionRestrictionChanged(bool value)
	{
		if (!_isInitializing)
		{
			_localSettingsService.SaveSettingAsync("IgnorePluginGameVersionRestriction", value);
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsCaptchaPopupDisabledChanged(bool value)
	{
		if (!_isInitializing)
		{
			_localSettingsService.SaveSettingAsync("IsCaptchaPopupDisabled", value);
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsCaptchaNoticeEnabledChanged(bool value)
	{
		if (!_isInitializing)
		{
			_localSettingsService.SaveSettingAsync("IsCaptchaNoticeEnabled", value);
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsTelemetryEnabledChanged(bool value)
	{
		if (!_isInitializing)
		{
			TelemetryOptIn.SaveUserChoiceAsync(_localSettingsService, value);
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsGameCheckinEnabledChanged(bool value)
	{
		OnPropertyChanged("CanEditCheckinGames");
		SaveCheckinOption("IsGameCheckinEnabled", value);
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsBatchCheckinEnabledChanged(bool value)
	{
		if (!_isInitializing)
		{
			_localSettingsService.SaveSettingAsync("IsBatchCheckinEnabled", value);
			ApplyCheckinOptions();
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsCommunityCheckinEnabledChanged(bool value)
	{
		SaveCheckinOption("IsCommunityCheckinEnabled", value);
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsCloudGameCheckinEnabledChanged(bool value)
	{
		SaveCheckinOption("IsCloudGameCheckinEnabled", value);
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnSelectedCheckinAccountChanged(CheckinAccountItem? value)
	{
		ApplyCheckinOptions();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsStartupSoundEnabledChanged(bool value)
	{
		if (!_isInitializing)
		{
			_localSettingsService.SaveSettingAsync("IsStartupSoundEnabled", value);
		}
	}
}
