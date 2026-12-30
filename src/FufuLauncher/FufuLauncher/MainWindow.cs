using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using CommunityToolkit.Mvvm.Messaging.Messages;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using FufuLauncher.Messages;
using FufuLauncher.Models;
using FufuLauncher.Models.MiHoYo.Identity;
using FufuLauncher.Models.Miyoushe;
using FufuLauncher.Services;
using FufuLauncher.Services.Background;
using FufuLauncher.Services.Mcp;
using FufuLauncher.Services.Miyoushe;
using FufuLauncher.Tray;
using FufuLauncher.ViewModels;
using FufuLauncher.Views;
using H.NotifyIcon;
using H.NotifyIcon.Core;
using Microsoft.UI;
using Microsoft.UI.Composition;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Input;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Hosting;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Media.Imaging;
using Microsoft.UI.Xaml.Shapes;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using WinUIEx;
using Windows.ApplicationModel.DataTransfer;
using Windows.Foundation;
using Windows.Graphics;
using Windows.Graphics.Imaging;
using Windows.Media.Core;
using Windows.Media.Editing;
using Windows.Media.Playback;
using Windows.Storage;
using Windows.UI;
using Windows.UI.ViewManagement;

namespace FufuLauncher;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
public sealed class MainWindow : WindowEx, IComponentConnector
{
	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private interface IMainWindow_Bindings
	{
		void Initialize();

		void Update();

		void StopTracking();

		void DisconnectUnloadedObject(int connectionId);
	}

	private interface IMainWindow_BindingsScopeConnector
	{
		WeakReference Parent { get; set; }

		bool ContainsElement(int connectionId);

		void RegisterForElementConnection(int connectionId, IComponentConnector connector);
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	private static class XamlBindingSetters
	{
		public static void Set_H_NotifyIcon_TaskbarIcon_LeftClickCommand(TaskbarIcon obj, ICommand value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = (ICommand)XamlBindingHelper.ConvertValue(typeof(ICommand), targetNullValue);
			}
			obj.LeftClickCommand = value;
		}

		public static void Set_H_NotifyIcon_TaskbarIcon_DoubleClickCommand(TaskbarIcon obj, ICommand value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = (ICommand)XamlBindingHelper.ConvertValue(typeof(ICommand), targetNullValue);
			}
			obj.DoubleClickCommand = value;
		}

		public static void Set_H_NotifyIcon_TaskbarIcon_RightClickCommand(TaskbarIcon obj, ICommand value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = (ICommand)XamlBindingHelper.ConvertValue(typeof(ICommand), targetNullValue);
			}
			obj.RightClickCommand = value;
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
	[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
	private class MainWindow_obj1_Bindings : IComponentConnector, IMainWindow_Bindings
	{
		private MainWindow dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private TaskbarIcon obj3;

		public void Connect(int connectionId, object target)
		{
			if (connectionId == 3)
			{
				obj3 = target.As<TaskbarIcon>();
			}
		}

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		public IComponentConnector GetBindingConnector(int connectionId, object target)
		{
			return null;
		}

		public void Initialize()
		{
			if (!initialized)
			{
				Update();
			}
		}

		public void Update()
		{
			Update_(dataRoot, int.MinValue);
			initialized = true;
		}

		public void StopTracking()
		{
		}

		public void DisconnectUnloadedObject(int connectionId)
		{
			throw new ArgumentException("No unloadable elements to disconnect.");
		}

		public bool SetDataRoot(object newDataRoot)
		{
			if (newDataRoot != null)
			{
				dataRoot = newDataRoot.As<MainWindow>();
				return true;
			}
			return false;
		}

		public void Activated(object obj, WindowActivatedEventArgs data)
		{
			Initialize();
		}

		public void Loading(FrameworkElement src, object data)
		{
			Initialize();
		}

		private void Update_(MainWindow obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_ShowWindowCommand(obj.ShowWindowCommand, phase);
				Update_ShowTrayMenuCommand(obj.ShowTrayMenuCommand, phase);
			}
		}

		private void Update_ShowWindowCommand(IRelayCommand obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_H_NotifyIcon_TaskbarIcon_LeftClickCommand(obj3, obj, null);
				XamlBindingSetters.Set_H_NotifyIcon_TaskbarIcon_DoubleClickCommand(obj3, obj, null);
			}
		}

		private void Update_ShowTrayMenuCommand(IRelayCommand obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_H_NotifyIcon_TaskbarIcon_RightClickCommand(obj3, obj, null);
			}
		}
	}

	private Action? _accountFlyoutClosedAction;

	private string? _accountAvatarUrl;

	private string? _accountPendantUrl;

	private bool _showAccountAvatarPendant;

	private BitmapImage? _navAvatarImage;

	private BitmapImage? _pendantImage;

	private bool _accountPendantLoadFailed;

	private bool _accountPendantCacheInvalidated;

	private bool _accountPendantUrlRefreshRequested;

	private static readonly Uri DefaultAccountAvatarUri = new Uri("ms-appx:///Assets/DefaultAvatar.png");

	private BackgroundRenderResult? _randomBackgroundResult;

	private bool _randomBackgroundFetchStarted;

	private RandomBackgroundType? _randomBackgroundLoadType;

	private BackgroundImageQuality? _randomBackgroundQuality;

	private int _randomBackgroundReloadVersion;

	private bool _isFirstBackgroundLoad = true;

	private static readonly TimeSpan NormalMemoryReleaseInterval = TimeSpan.FromMinutes(10.0);

	private static readonly TimeSpan GameMemoryTelemetryDuration = TimeSpan.FromMinutes(5.0);

	private static readonly TimeSpan GameMemoryTelemetryInterval = TimeSpan.FromSeconds(10.0);

	private const double MinGameMemoryReleaseMinutes = 3.0;

	private const double MaxGameMemoryReleaseMinutes = 20.0;

	private const double NormalGameMemoryReleaseMinutes = 10.0;

	private readonly SystemResourceMonitor _systemResourceMonitor = new SystemResourceMonitor();

	private readonly Stopwatch _gameMemoryTelemetryStopwatch = new Stopwatch();

	private readonly List<(double Cpu, int Memory)> _gameMemorySamples = new List<(double, int)>();

	private DispatcherTimer? _gameMemoryTelemetryTimer;

	private DispatcherTimer? _gameMemoryReleaseTimer;

	private bool _isGameMemoryStrategyActive;

	private bool _isMemoryReleaseEnabled = true;

	private bool _isGameRunning;

	private CancellationTokenSource? _shopPlanLifetime;

	private const string HomeNavTag = "FufuLauncher.ViewModels.MainViewModel";

	private const string SettingsNavTag = "FufuLauncher.ViewModels.SettingsViewModel";

	private const string GameSettingsNavTag = "FufuLauncher.ViewModels.GameSettingsViewModel";

	private const string ToolboxNavTag = "FufuLauncher.ViewModels.ControlPanelViewModel";

	private Task<IReadOnlyList<NavItemConfig>>? _navItemsTask;

	private DispatcherQueue dispatcherQueue;

	private UISettings settings;

	private readonly IBackgroundRenderer _backgroundRenderer;

	private readonly IDevBuildDetectionService _devBuildDetectionService;

	private readonly ILocalSettingsService _localSettingsService;

	private readonly BingWallpaperService _bingWallpaperService;

	private readonly IAutoThemeColorService _autoThemeColorService;

	private readonly AccountManager _accountManager;

	private MediaPlayer? _globalBackgroundPlayer;

	private IMediaPlaybackSource? _suspendedVideoSource;

	private TypedEventHandler<MediaPlayer, MediaPlayerFailedEventArgs>? _bgVideoFailedHandler;

	private MediaSource? _bgVideoFallbackSource;

	private Storyboard? _bgImageFadeStoryboard;

	private int _backgroundLoadVersion;

	private bool _isFallbackBackground;

	private int? _slideshowLoadingVersion;

	private double _frameBackgroundOpacity;

	private bool _minimizeToTray;

	private bool _isExit;

	private TrayIconController? _trayIconController;

	private bool _isOverlayShown;

	private Storyboard? _pageOverlayStoryboard;

	private bool _isAcrylicOverlayEnabled;

	private bool _isPageOverlaySemiTransparent;

	private bool _isOnboardingBackdrop;

	private double _pageOverlayTargetOpacity = 1.0;

	private bool _isHamburgerButtonEnabled;

	private NotificationPosition _notificationPosition;

	private bool _isVideoBackground;

	private DispatcherTimer _messageDismissTimer;

	private readonly NetworkMonitorService _networkMonitorService;

	private bool _isSystemMessageVisible;

	private bool _isMainUiLoaded;

	private DispatcherTimer _constraintCheckTimer;

	private readonly ConstraintService _constraintService;

	private DispatcherTimer _memoryOptimizationTimer;

	private DispatcherTimer _periodicMemoryTimer;

	private DispatcherTimer _slideshowTimer;

	private List<string> _slideshowImages = new List<string>();

	private int _currentSlideshowIndex;

	private bool _isSuspended;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid RootGrid;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TaskbarIcon TrayIcon;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid GlobalBackgroundHost;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid PageBackgroundOverlay;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Frame AgreementFrame;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private NavigationView NavigationView;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid SystemMessageBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid NotificationContainer;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid AppTitleBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button MinimizeToTrayButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Image TitleBarIcon;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock TitleBarText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock TitleBarVersionText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel NotificationPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TranslateTransform SystemMessageTranslate;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private FontIcon SystemMessageIcon;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock SystemMessageText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button AccountNavButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock AccountNavText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Image AccountNavPendant;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Flyout AccountFlyout;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel AccountFlyoutProfilePanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel AccountFlyoutGuestPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock AccountFlyoutLevel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock AccountFlyoutServer;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock AccountFlyoutGameUid;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock AccountFlyoutCommunityUid;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock AccountFlyoutNickname;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private PersonPicture AccountFlyoutAvatar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Image AccountFlyoutPendant;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private FontIcon AccountNavPlaceholderIcon;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Image AccountNavAvatar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private FontIcon SettingsIcon;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private RotateTransform SettingsIconRotation;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Frame ContentFrame;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TranslateTransform OverlayTranslate;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Image GlobalBackgroundImage;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private MediaPlayerElement GlobalBackgroundVideo;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Rectangle GlobalBackgroundOverlay;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private IMainWindow_Bindings Bindings;

	public BackgroundRenderResult? CurrentGlobalBackground { get; private set; }

	public bool IsAgreementShowing { get; private set; }

	public IRelayCommand ShowWindowCommand { get; }

	public IRelayCommand ExitApplicationCommand { get; }

	public IRelayCommand ShowTrayMenuCommand { get; }

	public event Action<BackgroundRenderResult>? GlobalBackgroundApplied;

	public event Action<ImageSource>? GlobalBackgroundImageAvailable;

	private void AccountNavButton_Click(object sender, RoutedEventArgs e)
	{
		RefreshAccountMenu();
	}

	private void RefreshAccountMenu()
	{
		AccountNavText.Visibility = ((!NavigationView.IsPaneOpen) ? Visibility.Collapsed : Visibility.Visible);
		AccountEntry activeAccountEntry = _accountManager.GetActiveAccountEntry();
		if (activeAccountEntry == null)
		{
			_accountAvatarUrl = null;
			ResetNavAvatar();
			ApplyAccountAvatarPendant(null);
			AccountNavText.Text = "Account_MenuTitle".GetLocalized();
			AccountFlyoutProfilePanel.Visibility = Visibility.Collapsed;
			AccountFlyoutGuestPanel.Visibility = Visibility.Visible;
			return;
		}
		GameRoleInfo gameRoleInfo = GameRoleSelection.Current(activeAccountEntry);
		string text = activeAccountEntry.Nickname;
		if (string.IsNullOrWhiteSpace(text))
		{
			text = gameRoleInfo?.nickname ?? string.Empty;
		}
		if (string.IsNullOrWhiteSpace(text))
		{
			text = string.Format("Account_User_Format".GetLocalized(), activeAccountEntry.Stuid);
		}
		if (_navAvatarImage == null || !string.Equals(_accountAvatarUrl, activeAccountEntry.AvatarUrl, StringComparison.Ordinal))
		{
			_accountAvatarUrl = activeAccountEntry.AvatarUrl;
			ShowNavAvatar(activeAccountEntry.AvatarUrl);
			ApplyFlyoutAvatar(activeAccountEntry.AvatarUrl);
		}
		ApplyAccountAvatarPendant(_showAccountAvatarPendant ? activeAccountEntry.AvatarPendantUrl : null);
		AccountNavText.Text = text;
		AccountFlyoutNickname.Text = text;
		AccountFlyoutCommunityUid.Text = FormatAccountValue(activeAccountEntry.Stuid);
		AccountFlyoutGameUid.Text = FormatAccountValue(gameRoleInfo?.game_uid ?? activeAccountEntry.GameUid);
		string text2 = gameRoleInfo?.region_name;
		AccountFlyoutServer.Text = ((!string.IsNullOrWhiteSpace(text2)) ? text2 : ((activeAccountEntry.ServerType == "os" || activeAccountEntry.Id.StartsWith("os_", StringComparison.Ordinal)) ? "Account_Server_Global".GetLocalized() : "Account_Server_CN".GetLocalized()));
		AccountFlyoutLevel.Text = ((gameRoleInfo != null && gameRoleInfo.level > 0) ? gameRoleInfo.level.ToString() : "Common_None".GetLocalized());
		AccountFlyoutProfilePanel.Visibility = Visibility.Visible;
		AccountFlyoutGuestPanel.Visibility = Visibility.Collapsed;
	}

	private static string FormatAccountValue(string? value)
	{
		if (!string.IsNullOrWhiteSpace(value))
		{
			return value;
		}
		return "Common_None".GetLocalized();
	}

	private void ApplyAccountAvatarPendant(string? url)
	{
		string text = AccountAvatarPendant.NormalizeUrl(url);
		if (!string.Equals(_accountPendantUrl, text, StringComparison.Ordinal) || _accountPendantLoadFailed)
		{
			if (!string.Equals(_accountPendantUrl, text, StringComparison.Ordinal))
			{
				_accountPendantCacheInvalidated = false;
				_accountPendantUrlRefreshRequested = false;
			}
			_accountPendantUrl = text;
			_accountPendantLoadFailed = false;
			if (text == null)
			{
				SetPendantSource(null);
				return;
			}
			SetPendantSource(AccountAvatarPendantCache.TryGetCachedFile(text, out string path) ? path : text);
			AccountAvatarPendantCache.EnsureCachedAsync(text);
		}
	}

	private void SetPendantSource(string? source)
	{
		try
		{
			DetachPendantImage();
			if (source == null)
			{
				AccountNavPendant.Source = null;
				AccountFlyoutPendant.Source = null;
				return;
			}
			BitmapImage bitmapImage = new BitmapImage(new Uri(source));
			bitmapImage.ImageFailed += OnPendantImageFailed;
			_pendantImage = bitmapImage;
			AccountNavPendant.Source = bitmapImage;
			AccountFlyoutPendant.Source = bitmapImage;
		}
		catch (Exception)
		{
		}
	}

	private void DetachPendantImage()
	{
		if (!(_pendantImage == null))
		{
			_pendantImage.ImageFailed -= OnPendantImageFailed;
			_pendantImage = null;
		}
	}

	private void OnPendantImageFailed(object sender, ExceptionRoutedEventArgs e)
	{
		if (!(sender is BitmapImage bitmapImage) || (object)bitmapImage != _pendantImage)
		{
			return;
		}
		Uri uriSource = bitmapImage.UriSource;
		string accountPendantUrl = _accountPendantUrl;
		if (accountPendantUrl == null)
		{
			SetPendantSource(null);
			return;
		}
		string path;
		if ((object)uriSource != null && uriSource.IsFile)
		{
			if (!_accountPendantCacheInvalidated && AccountAvatarPendantCache.Invalidate(accountPendantUrl))
			{
				_accountPendantCacheInvalidated = true;
				_accountPendantLoadFailed = true;
				SetPendantSource(accountPendantUrl);
				AccountAvatarPendantCache.EnsureCachedAsync(accountPendantUrl);
				return;
			}
		}
		else if (AccountAvatarPendantCache.TryGetCachedFile(accountPendantUrl, out path))
		{
			SetPendantSource(path);
			return;
		}
		_accountPendantLoadFailed = true;
		SetPendantSource(null);
		if (!_accountPendantUrlRefreshRequested)
		{
			_accountPendantUrlRefreshRequested = true;
			SyncAccountAvatarPendantAsync(forceRefreshUrl: true);
		}
	}

	private async Task SyncAccountAvatarPendantAsync(bool forceRefreshUrl)
	{
		_ = 4;
		try
		{
			if (!_showAccountAvatarPendant)
			{
				return;
			}
			AccountManager accountManager = App.GetService<AccountManager>();
			AccountEntry entry = accountManager.GetActiveAccountEntry();
			if (entry == null || entry.Id.StartsWith("os", StringComparison.OrdinalIgnoreCase))
			{
				return;
			}
			string pendant = AccountAvatarPendant.NormalizeUrl(entry.AvatarPendantUrl);
			if (pendant != null && !forceRefreshUrl)
			{
				await AccountAvatarPendantCache.EnsureCachedAsync(pendant);
				return;
			}
			Dictionary<string, string> dictionary = await accountManager.LoadCookiesAsync(entry.Id);
			if (dictionary == null || dictionary.Count == 0)
			{
				return;
			}
			string cookie = string.Join("; ", dictionary.Select((KeyValuePair<string, string> kv) => kv.Key + "=" + kv.Value));
			UserFullInfoResponse userFullInfoResponse = await App.GetService<IUserInfoService>().GetUserFullInfoAsync(cookie, entry.ServerType);
			if ((object)userFullInfoResponse == null || userFullInfoResponse.retcode != 0)
			{
				return;
			}
			string fetched = AccountAvatarPendant.NormalizeUrl(userFullInfoResponse.data?.user_info?.pendant);
			if (fetched != null && !string.Equals(fetched, pendant, StringComparison.Ordinal))
			{
				await accountManager.UpdateAvatarPendantAsync(entry.Id, fetched);
				await AccountAvatarPendantCache.EnsureCachedAsync(fetched);
				dispatcherQueue.TryEnqueue(delegate
				{
					WeakReferenceMessenger.Default.Send(new AccountAvatarChangedMessage());
				});
			}
		}
		catch (Exception)
		{
		}
	}

	private static Uri ResolveAccountAvatarUri(string? avatarUrl)
	{
		if (!string.IsNullOrWhiteSpace(avatarUrl) && Uri.TryCreate(avatarUrl, UriKind.Absolute, out Uri result))
		{
			return result;
		}
		return DefaultAccountAvatarUri;
	}

	private void ShowNavAvatar(string? avatarUrl)
	{
		DetachNavAvatarImage();
		BitmapImage bitmapImage = new BitmapImage();
		bitmapImage.ImageOpened += OnNavAvatarImageOpened;
		bitmapImage.ImageFailed += OnNavAvatarImageFailed;
		_navAvatarImage = bitmapImage;
		AccountNavPlaceholderIcon.Visibility = Visibility.Visible;
		AccountNavAvatar.Source = bitmapImage;
		bitmapImage.UriSource = ResolveAccountAvatarUri(avatarUrl);
	}

	private void ApplyFlyoutAvatar(string? avatarUrl)
	{
		BitmapImage image = new BitmapImage();
		image.ImageFailed += delegate
		{
			if ((object)AccountFlyoutAvatar.ProfilePicture == image && image.UriSource != DefaultAccountAvatarUri)
			{
				image.UriSource = DefaultAccountAvatarUri;
			}
		};
		AccountFlyoutAvatar.ProfilePicture = image;
		image.UriSource = ResolveAccountAvatarUri(avatarUrl);
	}

	private void OnNavAvatarImageOpened(object sender, RoutedEventArgs e)
	{
		if (sender == _navAvatarImage)
		{
			AccountNavPlaceholderIcon.Visibility = Visibility.Collapsed;
		}
	}

	private void OnNavAvatarImageFailed(object sender, ExceptionRoutedEventArgs e)
	{
		if (sender is BitmapImage bitmapImage && (object)bitmapImage == _navAvatarImage)
		{
			if (bitmapImage.UriSource != DefaultAccountAvatarUri)
			{
				bitmapImage.UriSource = DefaultAccountAvatarUri;
			}
			else
			{
				ResetNavAvatar();
			}
		}
	}

	private void ResetNavAvatar()
	{
		DetachNavAvatarImage();
		AccountNavAvatar.Source = null;
		AccountNavPlaceholderIcon.Visibility = Visibility.Visible;
	}

	private void DetachNavAvatarImage()
	{
		if (!(_navAvatarImage == null))
		{
			_navAvatarImage.ImageOpened -= OnNavAvatarImageOpened;
			_navAvatarImage.ImageFailed -= OnNavAvatarImageFailed;
			_navAvatarImage = null;
		}
	}

	private void AccountSwitchButton_Click(object sender, RoutedEventArgs e)
	{
		_accountFlyoutClosedAction = ShowAccountSwitchFlyout;
		AccountFlyout.Hide();
	}

	private void RoleSwitchButton_Click(object sender, RoutedEventArgs e)
	{
		_accountFlyoutClosedAction = ShowRoleSwitchFlyout;
		AccountFlyout.Hide();
	}

	private void ShowAccountSwitchFlyout()
	{
		MenuFlyout menuFlyout = new MenuFlyout
		{
			Placement = FlyoutPlacementMode.RightEdgeAlignedBottom
		};
		string activeAccountId = _accountManager.ActiveAccountId;
		foreach (AccountEntry account in _accountManager.GetAllAccounts())
		{
			string text = (string.IsNullOrWhiteSpace(account.Nickname) ? account.Stuid : account.Nickname);
			RadioMenuFlyoutItem radioMenuFlyoutItem = new RadioMenuFlyoutItem
			{
				FontFamily = (FontFamily)Application.Current.Resources["AppGlobalFont"],
				Text = text + " · " + account.Stuid,
				GroupName = "AccountSwitch",
				IsChecked = (account.Id == activeAccountId)
			};
			radioMenuFlyoutItem.Click += async delegate
			{
				await SwitchAccountAsync(account);
			};
			menuFlyout.Items.Add(radioMenuFlyoutItem);
		}
		if (menuFlyout.Items.Count == 0)
		{
			menuFlyout.Items.Add(new MenuFlyoutItem
			{
				FontFamily = (FontFamily)Application.Current.Resources["AppGlobalFont"],
				Text = "Account_NotLoggedIn".GetLocalized(),
				IsEnabled = false
			});
		}
		menuFlyout.ShowAt(AccountNavButton);
	}

	private async Task SwitchAccountAsync(AccountEntry account)
	{
		if (account.Id == _accountManager.ActiveAccountId)
		{
			return;
		}
		try
		{
			await _accountManager.SwitchAccountAsync(account.Id);
			WeakReferenceMessenger.Default.Send(new AccountChangedMessage());
			RefreshAccountMenu();
			await RefreshAccountPageAsync(accountChanged: true);
		}
		catch (Exception)
		{
		}
	}

	private void ShowRoleSwitchFlyout()
	{
		MenuFlyout menuFlyout = new MenuFlyout
		{
			Placement = FlyoutPlacementMode.RightEdgeAlignedBottom
		};
		AccountEntry entry = _accountManager.GetActiveAccountEntry();
		List<GameRoleInfo> list = ((entry == null) ? new List<GameRoleInfo>() : GameRoleSelection.Filter(entry.GameRoles ?? new List<GameRoleInfo>(), entry.ServerType));
		GameRoleInfo gameRoleInfo = ((entry == null) ? null : GameRoleSelection.Current(entry));
		foreach (GameRoleInfo role in list)
		{
			string text = (string.IsNullOrWhiteSpace(role.nickname) ? role.game_uid : $"{role.nickname} · {role.region_name} · {role.game_uid}");
			RadioMenuFlyoutItem radioMenuFlyoutItem = new RadioMenuFlyoutItem
			{
				FontFamily = (FontFamily)Application.Current.Resources["AppGlobalFont"],
				Text = text,
				GroupName = "RoleSwitch",
				IsChecked = (gameRoleInfo != null && role.game_uid == gameRoleInfo.game_uid && role.region == gameRoleInfo.region)
			};
			radioMenuFlyoutItem.Click += async delegate
			{
				await SwitchRoleAsync(entry.Id, role);
			};
			menuFlyout.Items.Add(radioMenuFlyoutItem);
		}
		if (list.Count == 0)
		{
			menuFlyout.Items.Add(new MenuFlyoutItem
			{
				FontFamily = (FontFamily)Application.Current.Resources["AppGlobalFont"],
				Text = "Account_NoCharacters".GetLocalized(),
				IsEnabled = false
			});
		}
		menuFlyout.ShowAt(AccountNavButton);
	}

	private async Task SwitchRoleAsync(string accountId, GameRoleInfo role)
	{
		_ = 1;
		try
		{
			await App.GetService<GameRoleService>().SelectAsync(accountId, role);
			RefreshAccountMenu();
			await RefreshAccountPageAsync(accountChanged: false);
		}
		catch (Exception)
		{
		}
	}

	private async Task RefreshAccountPageAsync(bool accountChanged)
	{
		if (ContentFrame.Content is AccountPage accountPage)
		{
			await accountPage.RefreshForSidebarSwitchAsync(accountChanged);
		}
	}

	private async void AccountFlyoutGoToAccount_Click(object sender, RoutedEventArgs e)
	{
		AccountFlyout.Hide();
		await NavigateToAccountPageAsync();
	}

	private async Task LoadBackgroundImageOpacityAsync()
	{
		try
		{
			object obj = await _localSettingsService.ReadSettingAsync("GlobalBackgroundImageOpacity");
			double value = 1.0;
			if (obj != null && double.TryParse(obj.ToString(), out var result))
			{
				value = result;
			}
			ApplyBackgroundImageOpacity(value);
		}
		catch
		{
			ApplyBackgroundImageOpacity(1.0);
		}
	}

	private void ApplyBackgroundImageOpacity(double value)
	{
		StopBackgroundImageAnimation();
		double opacity = (double.IsFinite(value) ? Math.Clamp(value, 0.0, 1.0) : 1.0);
		if (GlobalBackgroundImage != null)
		{
			GlobalBackgroundImage.Opacity = opacity;
		}
		if (GlobalBackgroundVideo != null)
		{
			GlobalBackgroundVideo.Opacity = opacity;
		}
	}

	private void UpdateBackgroundOverlayTheme()
	{
		try
		{
			if (!_isExit && base.Content is FrameworkElement { ActualTheme: var elementTheme })
			{
				if (elementTheme == ElementTheme.Default)
				{
					elementTheme = ((Application.Current.RequestedTheme != ApplicationTheme.Dark) ? ElementTheme.Light : ElementTheme.Dark);
				}
				Color color = ((elementTheme == ElementTheme.Dark) ? Color.FromArgb(byte.MaxValue, 32, 32, 32) : Color.FromArgb(byte.MaxValue, 243, 243, 243));
				GlobalBackgroundOverlay.Fill = new SolidColorBrush(color);
				if ((_isAcrylicOverlayEnabled || _isOnboardingBackdrop) && !_isVideoBackground)
				{
					PageBackgroundOverlay.Background = new AcrylicBrush
					{
						TintColor = color,
						TintOpacity = 0.6,
						FallbackColor = color
					};
				}
				else
				{
					PageBackgroundOverlay.Background = new SolidColorBrush(color);
				}
				ApplyFrameBackgroundOpacity(_frameBackgroundOpacity);
			}
		}
		catch (ObjectDisposedException)
		{
		}
		catch (COMException)
		{
		}
	}

	private void ShowOnboardingBackdrop()
	{
		try
		{
			_isOnboardingBackdrop = true;
			UpdateBackgroundOverlayTheme();
			OverlayTranslate.Y = 0.0;
			PageBackgroundOverlay.Opacity = 1.0;
			_isOverlayShown = true;
		}
		catch (Exception)
		{
		}
	}

	private async Task LoadOnboardingBackdropImageAsync()
	{
		_ = 1;
		try
		{
			await ApplyGlobalBackgroundAsync(version: Interlocked.Increment(ref _backgroundLoadVersion), result: await _backgroundRenderer.GetFallbackBackgroundAsync());
		}
		catch (Exception)
		{
		}
	}

	private async Task ApplyAutoThemeColorAsync(ImageSource? backgroundImage)
	{
		try
		{
			await _autoThemeColorService.ApplyForBackgroundAsync(backgroundImage);
		}
		catch (Exception)
		{
		}
	}

	private async Task LoadGlobalBackgroundAsync()
	{
		int version = Interlocked.Increment(ref _backgroundLoadVersion);
		bool isInitialBackgroundLoad = _isFirstBackgroundLoad;
		_isFirstBackgroundLoad = false;
		StopSlideshow();
		try
		{
			object obj = await _localSettingsService.ReadSettingAsync("IsRandomBackgroundEnabled");
			if (obj != null && Convert.ToBoolean(obj))
			{
				RandomBackgroundType type = RandomBackgroundService.ParseType((await _localSettingsService.ReadSettingAsync("RandomBackgroundType"))?.ToString());
				await LoadRandomBackgroundAsync(type);
				return;
			}
			object obj2 = await _localSettingsService.ReadSettingAsync("IsBingBackgroundEnabled");
			if (obj2 != null && Convert.ToBoolean(obj2))
			{
				ResetRandomBackgroundState();
				await LoadBingBackgroundAsync(version, isInitialBackgroundLoad);
				return;
			}
			ResetRandomBackgroundState();
			if (GlobalBackgroundImage.Source == null && !_isVideoBackground)
			{
				await ApplyGlobalBackgroundAsync(await _backgroundRenderer.GetFallbackBackgroundAsync(), version);
			}
			if (version != _backgroundLoadVersion || _isExit)
			{
				return;
			}
			object obj3 = await _localSettingsService.ReadSettingAsync("IsBackgroundEnabled");
			if (obj3 == null || Convert.ToBoolean(obj3))
			{
				object obj4 = await _localSettingsService.ReadSettingAsync("IsBackgroundSlideshowEnabled");
				if (obj4 != null && Convert.ToBoolean(obj4))
				{
					string slideshowFolder = (await _localSettingsService.ReadSettingAsync("BackgroundSlideshowFolder"))?.ToString();
					if (!string.IsNullOrEmpty(slideshowFolder) && Directory.Exists(slideshowFolder))
					{
						object obj5 = await _localSettingsService.ReadSettingAsync("BackgroundSlideshowInterval");
						int num = ((obj5 != null) ? Convert.ToInt32(obj5) : 60);
						if (num < 1)
						{
							num = 1;
						}
						if (await StartSlideshowAsync(slideshowFolder, num, version))
						{
							return;
						}
					}
				}
				string text = (await _localSettingsService.ReadSettingAsync("CustomBackgroundPath"))?.ToString();
				if (!string.IsNullOrEmpty(text) && File.Exists(text))
				{
					BackgroundRenderResult backgroundRenderResult = await _backgroundRenderer.GetCustomBackgroundAsync(text);
					if (backgroundRenderResult != null)
					{
						await ApplyGlobalBackgroundAsync(backgroundRenderResult, version);
						return;
					}
				}
			}
			object obj6 = await _localSettingsService.ReadSettingAsync("PreferVideoBackground");
			bool preferVideo = obj6 != null && Convert.ToBoolean(obj6) && _devBuildDetectionService.IsDevBuild;
			object obj7 = await _localSettingsService.ReadSettingAsync("BackgroundServer");
			FufuLauncher.Models.ServerType server = ((obj7 != null) ? ((FufuLauncher.Models.ServerType)Convert.ToInt32(obj7)) : FufuLauncher.Models.ServerType.CN);
			BackgroundRenderResult backgroundRenderResult2 = await _backgroundRenderer.GetBackgroundAsync(server, preferVideo);
			if (backgroundRenderResult2 != null)
			{
				await ApplyGlobalBackgroundAsync(backgroundRenderResult2, version);
			}
		}
		catch (Exception ex)
		{
			_ = ex;
			if (version != _backgroundLoadVersion || _isExit)
			{
				return;
			}
			StopSlideshow();
			await ApplyGlobalBackgroundAsync(await _backgroundRenderer.GetFallbackBackgroundAsync(), version);
		}
	}

	private void ResetRandomBackgroundState()
	{
		_randomBackgroundResult = null;
		_randomBackgroundFetchStarted = false;
		_randomBackgroundLoadType = null;
		_randomBackgroundQuality = null;
		_randomBackgroundReloadVersion++;
		RandomBackgroundService.ClearCache();
	}

	private async Task LoadBingBackgroundAsync(int version, bool isInitialBackgroundLoad)
	{
		try
		{
			string savedUrl = (await _localSettingsService.ReadSettingAsync("BingWallpaperUrl"))?.ToString();
			bool changeOnStartup = true;
			object obj = await _localSettingsService.ReadSettingAsync("IsBingBackgroundChangeOnStartupEnabled");
			if (obj != null)
			{
				changeOnStartup = Convert.ToBoolean(obj);
			}
			object obj2 = await _localSettingsService.ReadSettingAsync("BingWallpaperYear");
			int bingYear = 0;
			if (obj2 != null)
			{
				int.TryParse(obj2.ToString(), out bingYear);
			}
			object obj3 = await _localSettingsService.ReadSettingAsync("IsBingWallpaperOfficial");
			bool bingOfficial = obj3 != null && Convert.ToBoolean(obj3);
			bool num = isInitialBackgroundLoad && changeOnStartup;
			bool appliedCached = false;
			bool flag = false;
			if (num)
			{
				BingWallpaperLoadResult cached = await _bingWallpaperService.LoadCachedAsync();
				if (version != _backgroundLoadVersion || _isExit)
				{
					return;
				}
				if (cached != null)
				{
					await SaveBingWallpaperSettingsAsync(cached.Wallpaper);
					await ApplyGlobalBackgroundAsync(cached.Result, version);
					appliedCached = true;
				}
				BingWallpaperLoadResult fetched = await _bingWallpaperService.FetchAndCacheAsync(savedUrl, bingYear, bingOfficial);
				flag = true;
				if (version != _backgroundLoadVersion || _isExit)
				{
					return;
				}
				if (fetched != null)
				{
					await SaveBingWallpaperSettingsAsync(fetched.Wallpaper);
					await ApplyGlobalBackgroundAsync(fetched.Result, version);
					return;
				}
				if (appliedCached)
				{
					return;
				}
			}
			if (!string.IsNullOrWhiteSpace(savedUrl))
			{
				BackgroundRenderResult backgroundRenderResult = await _backgroundRenderer.GetSpecificOnlineBackgroundAsync(savedUrl, isVideo: false);
				if (version == _backgroundLoadVersion && !_isExit)
				{
					if (backgroundRenderResult == null)
					{
						backgroundRenderResult = await _backgroundRenderer.GetFallbackBackgroundAsync();
					}
					await ApplyGlobalBackgroundAsync(backgroundRenderResult, version);
				}
				return;
			}
			if (!flag)
			{
				BingWallpaperLoadResult fetched = await _bingWallpaperService.FetchAndCacheAsync(null, bingYear, bingOfficial);
				if (version != _backgroundLoadVersion || _isExit)
				{
					return;
				}
				if (fetched != null)
				{
					await SaveBingWallpaperSettingsAsync(fetched.Wallpaper);
					await ApplyGlobalBackgroundAsync(fetched.Result, version);
					return;
				}
			}
			await ApplyGlobalBackgroundAsync(await _backgroundRenderer.GetFallbackBackgroundAsync(), version);
		}
		catch (Exception ex)
		{
			_ = ex;
			if (version == _backgroundLoadVersion && !_isExit)
			{
				await ApplyGlobalBackgroundAsync(await _backgroundRenderer.GetFallbackBackgroundAsync(), version);
			}
		}
	}

	private async Task SaveBingWallpaperSettingsAsync(BingWallpaperItem wallpaper)
	{
		await _localSettingsService.SaveSettingAsync("BingWallpaperUrl", wallpaper.Url);
		await _localSettingsService.SaveSettingAsync("BingWallpaperCopyright", wallpaper.Copyright);
	}

	public void CancelPendingBackgroundLoad()
	{
		Interlocked.Increment(ref _backgroundLoadVersion);
		CancelRandomBackgroundLoad();
		StopSlideshow();
	}

	private void CancelRandomBackgroundLoad()
	{
		_randomBackgroundResult = null;
		_randomBackgroundFetchStarted = false;
		_randomBackgroundLoadType = null;
		_randomBackgroundQuality = null;
		_randomBackgroundReloadVersion++;
	}

	public async Task ReloadRandomBackgroundAsync(bool forceNewImage)
	{
		if (!_isExit)
		{
			if (forceNewImage)
			{
				ResetRandomBackgroundState();
			}
			await LoadGlobalBackgroundAsync();
		}
	}

	public async Task<bool> StepSlideshowAsync(int direction)
	{
		if (_isExit || _slideshowImages.Count == 0)
		{
			return false;
		}
		int count = _slideshowImages.Count;
		_currentSlideshowIndex = (_currentSlideshowIndex - 1 + direction + count) % count;
		return await ShowNextSlideshowImageAsync(_backgroundLoadVersion);
	}

	public void StopSlideshowBackground()
	{
		StopSlideshow();
		_slideshowImages.Clear();
		_currentSlideshowIndex = 0;
	}

	private async Task LoadRandomBackgroundAsync(RandomBackgroundType type)
	{
		if (_randomBackgroundLoadType != type)
		{
			_randomBackgroundLoadType = type;
			_randomBackgroundResult = null;
			_randomBackgroundFetchStarted = false;
			_randomBackgroundQuality = null;
			_randomBackgroundReloadVersion++;
		}
		int loadId = _randomBackgroundReloadVersion;
		BackgroundImageQuality backgroundImageQuality = await BackgroundImageQualitySettings.GetEffectiveQualityAsync();
		if (!IsRandomBackgroundLoadCurrent(loadId, type))
		{
			return;
		}
		bool qualityChanged = _randomBackgroundQuality.HasValue && _randomBackgroundQuality.Value != backgroundImageQuality;
		if (qualityChanged)
		{
			_randomBackgroundResult = null;
			_randomBackgroundFetchStarted = false;
			_randomBackgroundQuality = backgroundImageQuality;
			_randomBackgroundReloadVersion++;
			loadId = _randomBackgroundReloadVersion;
		}
		else
		{
			_randomBackgroundQuality = backgroundImageQuality;
		}
		object obj = await _localSettingsService.ReadSettingAsync("IsRandomBackgroundPinned");
		if (obj != null && Convert.ToBoolean(obj))
		{
			BackgroundRenderResult backgroundRenderResult = await RandomBackgroundService.LoadPinnedAsync();
			if (!IsRandomBackgroundLoadCurrent(loadId, type))
			{
				return;
			}
			if (backgroundRenderResult != null)
			{
				_randomBackgroundResult = backgroundRenderResult;
				if ((object)GlobalBackgroundImage.Source != backgroundRenderResult.ImageSource)
				{
					await ApplyGlobalBackgroundAsync(backgroundRenderResult, _backgroundLoadVersion);
				}
			}
			else if (GlobalBackgroundImage.Source == null && !_isVideoBackground)
			{
				BackgroundRenderResult backgroundRenderResult2 = await _backgroundRenderer.GetFallbackBackgroundAsync();
				if (backgroundRenderResult2 != null && IsRandomBackgroundLoadCurrent(loadId, type))
				{
					await ApplyGlobalBackgroundAsync(backgroundRenderResult2, _backgroundLoadVersion);
				}
			}
		}
		else if (_randomBackgroundResult != null)
		{
			if (IsRandomBackgroundLoadCurrent(loadId, type) && (object)GlobalBackgroundImage.Source != _randomBackgroundResult.ImageSource)
			{
				await ApplyGlobalBackgroundAsync(_randomBackgroundResult, _backgroundLoadVersion);
			}
		}
		else
		{
			if (_randomBackgroundFetchStarted)
			{
				return;
			}
			_randomBackgroundFetchStarted = true;
			BackgroundRenderResult backgroundRenderResult3 = await RandomBackgroundService.LoadCachedAsync(type);
			if (!IsRandomBackgroundLoadCurrent(loadId, type))
			{
				return;
			}
			if (backgroundRenderResult3 != null)
			{
				_randomBackgroundResult = backgroundRenderResult3;
				await ApplyGlobalBackgroundAsync(backgroundRenderResult3, _backgroundLoadVersion);
				if (qualityChanged)
				{
					return;
				}
			}
			else if (GlobalBackgroundImage.Source == null && !_isVideoBackground)
			{
				BackgroundRenderResult backgroundRenderResult4 = await _backgroundRenderer.GetFallbackBackgroundAsync();
				if (backgroundRenderResult4 != null && IsRandomBackgroundLoadCurrent(loadId, type))
				{
					await ApplyGlobalBackgroundAsync(backgroundRenderResult4, _backgroundLoadVersion);
				}
			}
			if (!IsRandomBackgroundLoadCurrent(loadId, type))
			{
				return;
			}
			BackgroundRenderResult fetched = await RandomBackgroundService.FetchAndCacheAsync(type);
			if (fetched != null && IsRandomBackgroundLoadCurrent(loadId, type))
			{
				object obj2 = await _localSettingsService.ReadSettingAsync("IsRandomBackgroundEnabled");
				if (obj2 != null && Convert.ToBoolean(obj2) && RandomBackgroundService.ParseType((await _localSettingsService.ReadSettingAsync("RandomBackgroundType"))?.ToString()) == type && IsRandomBackgroundLoadCurrent(loadId, type))
				{
					_randomBackgroundResult = fetched;
					await ApplyGlobalBackgroundAsync(fetched, _backgroundLoadVersion);
				}
			}
		}
	}

	private bool IsRandomBackgroundLoadCurrent(int loadId, RandomBackgroundType type)
	{
		if (loadId == _randomBackgroundReloadVersion && _randomBackgroundLoadType == type)
		{
			return !_isExit;
		}
		return false;
	}

	private void StopSlideshow()
	{
		if (_slideshowTimer != null)
		{
			_slideshowTimer.Stop();
			_slideshowTimer = null;
		}
	}

	private async Task<bool> StartSlideshowAsync(string folder, int intervalSeconds, int version)
	{
		if (version != _backgroundLoadVersion || _isExit)
		{
			return true;
		}
		StopSlideshow();
		try
		{
			string[] extensions = new string[4] { ".jpg", ".jpeg", ".png", ".bmp" };
			_slideshowImages = (from f in Directory.GetFiles(folder)
				where ((ReadOnlySpan<string>)extensions).Contains(System.IO.Path.GetExtension(f).ToLowerInvariant())
				select f).ToList();
			if (_slideshowImages.Count == 0)
			{
				return false;
			}
			_currentSlideshowIndex = 0;
			if (!(await ShowNextSlideshowImageAsync(version)))
			{
				return false;
			}
			if (version != _backgroundLoadVersion || _isExit)
			{
				return true;
			}
			_slideshowTimer = new DispatcherTimer
			{
				Interval = TimeSpan.FromSeconds(intervalSeconds)
			};
			_slideshowTimer.Tick += async delegate
			{
				await ShowNextSlideshowImageAsync(version);
			};
			_slideshowTimer.Start();
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	private async Task<bool> ShowNextSlideshowImageAsync(int version)
	{
		if (_slideshowLoadingVersion == version || version != _backgroundLoadVersion || _isExit)
		{
			return false;
		}
		_slideshowLoadingVersion = version;
		try
		{
			for (int attempt = 0; attempt < _slideshowImages.Count; attempt++)
			{
				if (version != _backgroundLoadVersion || _isExit)
				{
					return false;
				}
				if (_currentSlideshowIndex >= _slideshowImages.Count)
				{
					_currentSlideshowIndex = 0;
				}
				string filePath = _slideshowImages[_currentSlideshowIndex++];
				BackgroundRenderResult backgroundRenderResult = await _backgroundRenderer.GetCustomBackgroundAsync(filePath);
				if (backgroundRenderResult != null)
				{
					await ApplyGlobalBackgroundAsync(backgroundRenderResult, version);
					return true;
				}
			}
			return false;
		}
		catch (Exception)
		{
			return false;
		}
		finally
		{
			if (_slideshowLoadingVersion == version)
			{
				_slideshowLoadingVersion = null;
			}
		}
	}

	private void DisposeGlobalBackgroundPlayer()
	{
		MediaPlayer player = _globalBackgroundPlayer;
		_globalBackgroundPlayer = null;
		_suspendedVideoSource = null;
		try
		{
			GlobalBackgroundVideo.SetMediaPlayer(null);
		}
		catch
		{
		}
		if (player != null)
		{
			if (_bgVideoFailedHandler != null)
			{
				player.MediaFailed -= _bgVideoFailedHandler;
			}
			player.Pause();
			player.Source = null;
			Task.Run(delegate
			{
				try
				{
					player.Dispose();
				}
				catch
				{
				}
			});
		}
		_bgVideoFailedHandler = null;
	}

	private static string DescribeBackgroundImage(ImageSource? source)
	{
		if (source is WriteableBitmap writeableBitmap)
		{
			return $"{writeableBitmap.PixelWidth}x{writeableBitmap.PixelHeight}";
		}
		return source?.GetType().Name ?? "null";
	}

	private async Task ApplyGlobalBackgroundAsync(BackgroundRenderResult? result, int? version = null, MediaSource? expectedVideoSource = null)
	{
		if (_isExit || (version.HasValue && version != _backgroundLoadVersion) || result == null)
		{
			return;
		}
		_ = Environment.TickCount64;
		double finalOpacity = 1.0;
		try
		{
			object obj = await _localSettingsService.ReadSettingAsync("GlobalBackgroundImageOpacity");
			if (obj != null && double.TryParse(obj.ToString(), out var result2) && double.IsFinite(result2))
			{
				finalOpacity = Math.Clamp(result2, 0.0, 1.0);
			}
		}
		catch
		{
		}
		await RunOnUIThreadAsync(delegate
		{
			if (!_isExit && (!version.HasValue || version == _backgroundLoadVersion) && (!(expectedVideoSource != null) || _globalBackgroundPlayer?.Source == expectedVideoSource))
			{
				CurrentGlobalBackground = result;
				StopBackgroundImageAnimation();
				_isFallbackBackground = result.IsFallback;
				if (result.IsVideo)
				{
					_isVideoBackground = true;
					_bgVideoFallbackSource = null;
					GlobalBackgroundImage.Source = null;
					GlobalBackgroundImage.Visibility = Visibility.Collapsed;
					GlobalBackgroundVideo.Visibility = Visibility.Visible;
					GlobalBackgroundVideo.Opacity = finalOpacity;
					if (_globalBackgroundPlayer == null)
					{
						_globalBackgroundPlayer = MediaPlayerHelper.CreateLoopingMutedPlayer();
						_bgVideoFailedHandler = OnGlobalBackgroundVideoFailed;
						_globalBackgroundPlayer.MediaFailed += _bgVideoFailedHandler;
						GlobalBackgroundVideo.SetMediaPlayer(_globalBackgroundPlayer);
					}
					if (_globalBackgroundPlayer.Source != result.VideoSource)
					{
						_globalBackgroundPlayer.Pause();
						_globalBackgroundPlayer.Source = null;
						_globalBackgroundPlayer.Source = result.VideoSource;
					}
					if (_globalBackgroundPlayer.PlaybackSession.PlaybackState != MediaPlaybackState.Playing)
					{
						_globalBackgroundPlayer.Play();
					}
				}
				else
				{
					bool isVideoBackground = _isVideoBackground;
					_isVideoBackground = false;
					DisposeGlobalBackgroundPlayer();
					GlobalBackgroundVideo.Visibility = Visibility.Collapsed;
					GlobalBackgroundImage.Source = result.ImageSource;
					if (result.ImageSource != null && !result.IsFallback)
					{
						this.GlobalBackgroundImageAvailable?.Invoke(result.ImageSource);
					}
					GlobalBackgroundImage.Opacity = finalOpacity;
					GlobalBackgroundImage.Visibility = Visibility.Visible;
					DoubleAnimation doubleAnimation = new DoubleAnimation
					{
						From = 0.0,
						To = finalOpacity,
						Duration = TimeSpan.FromMilliseconds(400.0),
						EasingFunction = new CircleEase
						{
							EasingMode = EasingMode.EaseOut
						}
					};
					Storyboard.SetTarget(doubleAnimation, GlobalBackgroundImage);
					Storyboard.SetTargetProperty(doubleAnimation, "Opacity");
					_bgImageFadeStoryboard = new Storyboard();
					_bgImageFadeStoryboard.Children.Add(doubleAnimation);
					try
					{
						_bgImageFadeStoryboard.Begin();
					}
					catch (Exception)
					{
						StopBackgroundImageAnimation();
					}
					if (isVideoBackground)
					{
						FlushMemory();
					}
				}
				UpdateBackgroundOverlayTheme();
				if (!result.IsVideo)
				{
					ApplyAutoThemeColorAsync(result.ImageSource);
				}
			}
		});
		if (!_isExit && (!version.HasValue || version == _backgroundLoadVersion))
		{
			CurrentGlobalBackground = result;
			this.GlobalBackgroundApplied?.Invoke(result);
		}
	}

	private void OnGlobalBackgroundVideoFailed(MediaPlayer sender, MediaPlayerFailedEventArgs args)
	{
		if (_isExit || (object)sender != _globalBackgroundPlayer)
		{
			return;
		}
		MediaSource failedSource = sender.Source as MediaSource;
		if (failedSource == null || (object)failedSource == _bgVideoFallbackSource)
		{
			return;
		}
		_bgVideoFallbackSource = failedSource;
		dispatcherQueue.TryEnqueue(async delegate
		{
			try
			{
				await ShowVideoFirstFrameFallbackAsync(failedSource);
			}
			catch (Exception)
			{
			}
			finally
			{
				if ((object)_bgVideoFallbackSource == failedSource)
				{
					_bgVideoFallbackSource = null;
				}
			}
		});
	}

	private async Task ShowVideoFirstFrameFallbackAsync(MediaSource failedSource)
	{
		int version = _backgroundLoadVersion;
		string text = ((failedSource.Uri?.IsFile ?? false) ? failedSource.Uri.LocalPath : null);
		if (string.IsNullOrEmpty(text) || !File.Exists(text))
		{
			await ApplyFallbackBackgroundImageAsync(failedSource);
			return;
		}
		try
		{
			MediaClip item = await MediaClip.CreateFromFileAsync(await StorageFile.GetFileFromPathAsync(text));
			ImageStream sourceAsync = await new MediaComposition
			{
				Clips = { item }
			}.GetThumbnailAsync(TimeSpan.Zero, 1920, 1080, VideoFramePrecision.NearestKeyFrame);
			BitmapImage bitmap = new BitmapImage();
			await bitmap.SetSourceAsync(sourceAsync);
			if (_globalBackgroundPlayer?.Source != failedSource)
			{
				return;
			}
			await ApplyGlobalBackgroundAsync(new BackgroundRenderResult
			{
				ImageSource = bitmap
			}, version, failedSource);
		}
		catch (Exception ex)
		{
			_ = ex;
			await ApplyFallbackBackgroundImageAsync(failedSource);
		}
	}

	private async Task ApplyFallbackBackgroundImageAsync(MediaSource failedSource)
	{
		if (!_isExit)
		{
			int version = _backgroundLoadVersion;
			BackgroundRenderResult result = await _backgroundRenderer.GetFallbackBackgroundAsync();
			if (_globalBackgroundPlayer?.Source == failedSource)
			{
				await ApplyGlobalBackgroundAsync(result, version, failedSource);
			}
		}
	}

	private async void OnGlobalBackgroundImageFailed(object sender, ExceptionRoutedEventArgs args)
	{
		if (_isExit || _isFallbackBackground)
		{
			return;
		}
		_isFallbackBackground = true;
		int version = _backgroundLoadVersion;
		ImageSource failedSource = GlobalBackgroundImage.Source;
		try
		{
			BackgroundRenderResult result = await _backgroundRenderer.GetFallbackBackgroundAsync();
			if ((object)GlobalBackgroundImage.Source == failedSource)
			{
				await ApplyGlobalBackgroundAsync(result, version);
			}
		}
		catch (Exception)
		{
		}
	}

	private void StopBackgroundImageAnimation()
	{
		_bgImageFadeStoryboard?.Stop();
		_bgImageFadeStoryboard = null;
	}

	private void FlushMemory(bool force = false)
	{
		if (!_isMemoryReleaseEnabled)
		{
			return;
		}
		try
		{
			bool flag = base.AppWindow.Presenter.Kind == AppWindowPresenterKind.Overlapped && ((OverlappedPresenter)base.AppWindow.Presenter).State == OverlappedPresenterState.Minimized;
			bool flag2 = !base.Visible;
			if (force || flag || flag2)
			{
				if ((flag || flag2) && ContentFrame.BackStackDepth > 0)
				{
					ContentFrame.BackStack.Clear();
				}
				MemoryOptimizationService.FlushMemory();
			}
		}
		catch (Exception)
		{
		}
	}

	private void ReleaseMemoryAfterSuspend()
	{
		try
		{
			bool num = base.AppWindow.Presenter.Kind == AppWindowPresenterKind.Overlapped && ((OverlappedPresenter)base.AppWindow.Presenter).State == OverlappedPresenterState.Minimized;
			bool flag = !base.Visible;
			if ((num || flag) && ContentFrame.BackStackDepth > 0)
			{
				ContentFrame.BackStack.Clear();
			}
			MemoryOptimizationService.FlushMemory();
			using (Process.GetCurrentProcess())
			{
			}
		}
		catch (Exception)
		{
		}
	}

	private void OnMemoryOptimizationTick(object sender, object e)
	{
		_memoryOptimizationTimer.Stop();
		PerformMemoryOptimization();
	}

	private void PerformMemoryOptimization()
	{
		if (_isSuspended)
		{
			return;
		}
		_isSuspended = true;
		try
		{
			if (_globalBackgroundPlayer != null && _globalBackgroundPlayer.PlaybackSession != null)
			{
				try
				{
					if (_globalBackgroundPlayer.PlaybackSession.CanPause)
					{
						_globalBackgroundPlayer.Pause();
					}
					_suspendedVideoSource = _globalBackgroundPlayer.Source;
					_globalBackgroundPlayer.Source = null;
				}
				catch (COMException)
				{
				}
			}
		}
		catch (Exception)
		{
		}
		_slideshowTimer?.Stop();
		_networkMonitorService.Stop();
		_messageDismissTimer.Stop();
		ReleaseMemoryAfterSuspend();
	}

	private void RestoreFromSuspension()
	{
		_memoryOptimizationTimer.Stop();
		if (!_isSuspended)
		{
			return;
		}
		_isSuspended = false;
		try
		{
			if (_isVideoBackground && _globalBackgroundPlayer != null)
			{
				if (_suspendedVideoSource != null)
				{
					_globalBackgroundPlayer.Source = _suspendedVideoSource;
					_suspendedVideoSource = null;
				}
				_globalBackgroundPlayer.Play();
			}
		}
		catch (COMException)
		{
		}
		catch (Exception)
		{
		}
		_slideshowTimer?.Start();
		if (!_networkMonitorService.IsEnabled)
		{
			_networkMonitorService.Start();
		}
	}

	private void ApplyGameMemoryStrategy(bool isRunning)
	{
		_isGameRunning = isRunning;
		if (_isMemoryReleaseEnabled && !_isExit)
		{
			if (isRunning)
			{
				StartGameMemoryStrategy();
			}
			else
			{
				StopGameMemoryStrategy();
			}
		}
	}

	private async Task LoadMemoryReleaseSettingAsync()
	{
		try
		{
			object obj = await _localSettingsService.ReadSettingAsync("IsMemoryReleaseEnabled");
			bool isEnabled = obj == null || Convert.ToBoolean(obj);
			dispatcherQueue.TryEnqueue(delegate
			{
				ApplyMemoryReleaseEnabled(isEnabled);
			});
		}
		catch (Exception)
		{
		}
	}

	private void ApplyMemoryReleaseEnabled(bool isEnabled)
	{
		if (!_isExit)
		{
			_isMemoryReleaseEnabled = isEnabled;
			if (!isEnabled)
			{
				StopGameMemoryStrategy(restoreNormal: false);
				_periodicMemoryTimer?.Stop();
			}
			else if (_isGameRunning)
			{
				StartGameMemoryStrategy();
			}
			else if (_periodicMemoryTimer != null && !_periodicMemoryTimer.IsEnabled)
			{
				_periodicMemoryTimer.Start();
			}
		}
	}

	private void StartGameMemoryStrategy()
	{
		if (_isMemoryReleaseEnabled && _isGameRunning && !_isGameMemoryStrategyActive)
		{
			_isGameMemoryStrategyActive = true;
			_periodicMemoryTimer?.Stop();
			_gameMemoryTelemetryTimer?.Stop();
			_gameMemoryReleaseTimer?.Stop();
			_gameMemoryReleaseTimer = null;
			_gameMemorySamples.Clear();
			_systemResourceMonitor.ResetCpuBaseline();
			_systemResourceMonitor.SampleCpuUsagePercent();
			_gameMemoryTelemetryStopwatch.Restart();
			_gameMemoryTelemetryTimer = new DispatcherTimer
			{
				Interval = GameMemoryTelemetryInterval
			};
			_gameMemoryTelemetryTimer.Tick += OnGameMemoryTelemetryTick;
			_gameMemoryTelemetryTimer.Start();
		}
	}

	private void OnGameMemoryTelemetryTick(object? sender, object e)
	{
		if (_isMemoryReleaseEnabled && _isGameMemoryStrategyActive)
		{
			double? num = _systemResourceMonitor.SampleCpuUsagePercent();
			int memoryUsagePercent = _systemResourceMonitor.GetMemoryUsagePercent();
			if (num.HasValue)
			{
				_gameMemorySamples.Add((num.Value, memoryUsagePercent));
			}
			if (!(_gameMemoryTelemetryStopwatch.Elapsed < GameMemoryTelemetryDuration))
			{
				_gameMemoryTelemetryTimer?.Stop();
				_gameMemoryTelemetryTimer = null;
				StartGameMemoryReleaseTimer();
			}
		}
	}

	private void StartGameMemoryReleaseTimer()
	{
		if (_isMemoryReleaseEnabled && _isGameMemoryStrategyActive)
		{
			(double Cpu, double Memory) averageGameMemorySamples = GetAverageGameMemorySamples();
			double item = averageGameMemorySamples.Cpu;
			double item2 = averageGameMemorySamples.Memory;
			double value = Math.Clamp(10.0 + item / 10.0 - item2 / 10.0, 3.0, 20.0);
			_gameMemoryTelemetryStopwatch.Stop();
			_gameMemoryReleaseTimer = new DispatcherTimer
			{
				Interval = TimeSpan.FromMinutes(value)
			};
			_gameMemoryReleaseTimer.Tick += OnGameMemoryReleaseTick;
			_gameMemoryReleaseTimer.Start();
		}
	}

	private (double Cpu, double Memory) GetAverageGameMemorySamples()
	{
		if (_gameMemorySamples.Count == 0)
		{
			return (Cpu: 0.0, Memory: 0.0);
		}
		double num = 0.0;
		double num2 = 0.0;
		foreach (var gameMemorySample in _gameMemorySamples)
		{
			num += gameMemorySample.Cpu;
			num2 += (double)gameMemorySample.Memory;
		}
		return (Cpu: num / (double)_gameMemorySamples.Count, Memory: num2 / (double)_gameMemorySamples.Count);
	}

	private void OnGameMemoryReleaseTick(object? sender, object e)
	{
		if (_isMemoryReleaseEnabled && _isGameMemoryStrategyActive)
		{
			FlushMemory(force: true);
		}
	}

	private void StopGameMemoryStrategy(bool restoreNormal = true)
	{
		_isGameMemoryStrategyActive = false;
		_gameMemoryTelemetryTimer?.Stop();
		_gameMemoryTelemetryTimer = null;
		_gameMemoryReleaseTimer?.Stop();
		_gameMemoryReleaseTimer = null;
		_gameMemoryTelemetryStopwatch.Stop();
		_gameMemorySamples.Clear();
		_systemResourceMonitor.ResetCpuBaseline();
		if (restoreNormal && !_isExit && _isMemoryReleaseEnabled && _periodicMemoryTimer != null && !_periodicMemoryTimer.IsEnabled)
		{
			_periodicMemoryTimer.Start();
		}
	}

	internal void StartMiyousheShopPlans()
	{
		if (_shopPlanLifetime != null)
		{
			return;
		}
		_shopPlanLifetime = new CancellationTokenSource();
		CancellationToken ct = _shopPlanLifetime.Token;
		MiyousheShopExecution execution = App.GetService<MiyousheShopExecution>();
		execution.Completed += OnShopPlanCompleted;
		Task.Run(async delegate
		{
			try
			{
				await execution.RunAsync(ct);
			}
			catch (Exception)
			{
			}
			finally
			{
				execution.Completed -= OnShopPlanCompleted;
			}
		});
	}

	private void OnShopPlanCompleted(MiyousheShopPlan plan)
	{
		base.DispatcherQueue.TryEnqueue(delegate
		{
			if (_isExit)
			{
				return;
			}
			try
			{
				TrayIcon.ShowNotification("MiyousheShop_Notification".GetLocalized(), plan.GoodsName + " · " + plan.StatusText, NotificationIcon.Info);
			}
			catch (Exception)
			{
			}
		});
	}

	private async void NavigationView_Loaded(object sender, RoutedEventArgs e)
	{
		bool isAccepted = false;
		try
		{
			isAccepted = await LocalAgreementConsent.IsAcceptedAsync(_localSettingsService);
		}
		catch
		{
		}
		if (isAccepted)
		{
			await PerformMainInitAsync();
		}
	}

	private async Task PerformMainInitAsync()
	{
		_ = 10;
		try
		{
			foreach (object menuItem in NavigationView.MenuItems)
			{
				if (menuItem is FrameworkElement element)
				{
					SetupSpringAnimation(element);
				}
			}
			foreach (object footerMenuItem in NavigationView.FooterMenuItems)
			{
				if (footerMenuItem is FrameworkElement element2)
				{
					SetupSpringAnimation(element2);
				}
			}
			await LoadFrameBackgroundOpacityAsync();
			await LoadOverlayOpacityAsync();
			await LoadAcrylicOverlaySettingAsync();
			await LoadPageOverlayOpacitySettingAsync();
			await LoadHamburgerButtonSettingAsync();
			await LoadAndApplyAcrylicSettingAsync();
			LoadGlobalBackgroundAsync();
			await LoadMinimizeToTraySettingAsync();
			await LoadMinWindowSizeLimitSettingAsync();
			await LoadNotificationPositionAsync();
			await GetSidebarSettingsAsync();
			_showAccountAvatarPendant = bool.TryParse((await _localSettingsService.ReadSettingAsync("IsAvatarPendantEnabled"))?.ToString(), out var result) && result;
			ShowMainContent();
			Task.Run(async delegate
			{
				await AccountAvatarPendantCache.PruneAsync();
				await SyncAccountAvatarPendantAsync(forceRefreshUrl: false);
			});
			Task.Run(async delegate
			{
				await new StarPromotionService(_localSettingsService, dispatcherQueue).CheckAndShowPromptAsync();
			});
			Task.Run(async delegate
			{
				_ = 2;
				try
				{
					AccountManager accountManager = App.GetService<AccountManager>();
					string activeId = accountManager.ActiveAccountId;
					if (activeId != null && !activeId.StartsWith("os", StringComparison.OrdinalIgnoreCase))
					{
						Dictionary<string, string> cookies = await accountManager.LoadCookiesAsync(activeId);
						if (cookies != null && cookies.Count > 0)
						{
							using TokenRefreshService refreshService = new TokenRefreshService();
							Dictionary<string, string> dictionary = await refreshService.RefreshCookieAsync(cookies, FufuLauncher.Models.MiHoYo.Identity.ServerType.Cn);
							if (dictionary != null)
							{
								await accountManager.UpdateCookiesAsync(activeId, cookies, dictionary);
							}
						}
					}
				}
				catch (Exception)
				{
				}
			});
			Task.Run(async () => await HashValidationService.ValidateFilesAsync());
		}
		catch
		{
			ShowMainContent();
		}
	}

	private void SetupSpringAnimation(FrameworkElement element)
	{
		Visual visual = ElementCompositionPreview.GetElementVisual(element);
		Compositor compositor = visual.Compositor;
		element.SizeChanged += delegate(object _, SizeChangedEventArgs e)
		{
			visual.CenterPoint = new Vector3((float)e.NewSize.Width / 2f, (float)e.NewSize.Height / 2f, 0f);
		};
		element.PointerPressed += delegate
		{
			SpringVector3NaturalMotionAnimation springVector3NaturalMotionAnimation = compositor.CreateSpringVector3Animation();
			springVector3NaturalMotionAnimation.Target = "Scale";
			springVector3NaturalMotionAnimation.FinalValue = new Vector3(0.92f, 0.92f, 1f);
			springVector3NaturalMotionAnimation.Period = TimeSpan.FromMilliseconds(20.0);
			springVector3NaturalMotionAnimation.DampingRatio = 0.6f;
			visual.StartAnimation("Scale", springVector3NaturalMotionAnimation);
		};
		element.PointerReleased += delegate
		{
			ResetScale();
		};
		element.PointerExited += delegate
		{
			ResetScale();
		};
		void ResetScale()
		{
			SpringVector3NaturalMotionAnimation springVector3NaturalMotionAnimation = compositor.CreateSpringVector3Animation();
			springVector3NaturalMotionAnimation.Target = "Scale";
			springVector3NaturalMotionAnimation.FinalValue = new Vector3(1f, 1f, 1f);
			springVector3NaturalMotionAnimation.Period = TimeSpan.FromMilliseconds(60.0);
			springVector3NaturalMotionAnimation.DampingRatio = 0.5f;
			visual.StartAnimation("Scale", springVector3NaturalMotionAnimation);
		}
	}

	private void ShowAgreementPage()
	{
		_isMainUiLoaded = false;
		SystemMessageBar.Visibility = Visibility.Collapsed;
		_networkMonitorService.Stop();
		base.Width = 850.0;
		base.Height = 560.0;
		WindowManagerHelper.CenterWindowOnScreen(base.AppWindow, base.Width, base.Height);
		AgreementFrame.Visibility = Visibility.Visible;
		NavigationView.Visibility = Visibility.Collapsed;
		AgreementFrame.Navigate(typeof(AgreementPage));
		SyncPageTheme();
	}

	private async void ShowMainContent()
	{
		_isOnboardingBackdrop = false;
		UpdateBackgroundOverlayTheme();
		AgreementFrame.Visibility = Visibility.Collapsed;
		NavigationView.Visibility = Visibility.Visible;
		RefreshAccountMenu();
		NavigationView.SelectedItem = NavigationView.MenuItems[0];
		try
		{
			if (ContentFrame.CurrentSourcePageType != typeof(MainPage))
			{
				ContentFrame.Navigate(typeof(MainPage));
			}
		}
		catch (InvalidCastException)
		{
		}
		SyncPageTheme();
		UpdatePageOverlayState(isMainPage: true);
		_isMainUiLoaded = true;
		if (LocalProfile.Preview || ((ReadOnlySpan<string>)Environment.GetCommandLineArgs()).Contains("--plugin-settings"))
		{
			base.DispatcherQueue.TryEnqueue(delegate
			{
				string tag = (LocalProfile.Preview ? Environment.GetEnvironmentVariable("FUFU_TEST_PAGE") : null) switch
				{
					"home" => "FufuLauncher.ViewModels.MainViewModel", 
					"settings" => "FufuLauncher.ViewModels.SettingsViewModel", 
					"help" => "FufuLauncher.ViewModels.HelpViewModel", 
					"manager" => "FufuLauncher.ViewModels.PluginViewModel", 
					"store" => "FufuLauncher.ViewModels.PluginStoreViewModel", 
					_ => "FufuLauncher.ViewModels.PluginSettingsViewModel", 
				};
				NavigationViewItem navigationViewItem = GetAllNavItems().FirstOrDefault((NavigationViewItem n) => n.Tag as string == tag);
				if ((object)navigationViewItem != null && navigationViewItem.Visibility == Visibility.Visible)
				{
					NavigationView.SelectedItem = navigationViewItem;
				}
			});
		}
		SystemMessageBar.Visibility = Visibility.Visible;
		_networkMonitorService.Start();
		_networkMonitorService.CheckNetworkAndProxyStatusAsync();
		object obj = await _localSettingsService.ReadSettingAsync("IsRedeemCodeNotificationEnabled");
		if (obj != null && !Convert.ToBoolean(obj))
		{
			return;
		}
		new RedeemCodeReminderService(_localSettingsService).CheckRedeemCodesAsync(delegate(NotificationMessage msg)
		{
			dispatcherQueue.TryEnqueue(delegate
			{
				ShowNotification(msg);
			});
		});
	}

	private void NavigationView_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
	{
		RefreshAccountMenu();
		if (args.SelectedItem is NavigationViewItem { Tag: var tag })
		{
			string text = tag?.ToString();
			if (text == "FufuLauncher.ViewModels.SettingsViewModel")
			{
				DoubleAnimation doubleAnimation = new DoubleAnimation
				{
					From = 0.0,
					To = 360.0,
					Duration = new Duration(TimeSpan.FromSeconds(0.7)),
					EasingFunction = new CircleEase
					{
						EasingMode = EasingMode.EaseOut
					}
				};
				Storyboard.SetTarget(doubleAnimation, SettingsIconRotation);
				Storyboard.SetTargetProperty(doubleAnimation, "Angle");
				Storyboard storyboard = new Storyboard();
				storyboard.Children.Add(doubleAnimation);
				storyboard.Begin();
			}
			if (!string.IsNullOrEmpty(text))
			{
				NavigateToPage(text);
			}
		}
	}

	private void NavigationView_PaneOpened(NavigationView sender, object args)
	{
		if (AccountNavText != null)
		{
			AccountNavText.Visibility = Visibility.Visible;
		}
		if (_notificationPosition == NotificationPosition.TopLeft || _notificationPosition == NotificationPosition.BottomLeft)
		{
			ApplyNotificationPosition(_notificationPosition);
		}
	}

	private void NavigationView_PaneClosed(NavigationView sender, object args)
	{
		if (AccountNavText != null)
		{
			AccountNavText.Visibility = Visibility.Collapsed;
		}
		if (_notificationPosition == NotificationPosition.TopLeft || _notificationPosition == NotificationPosition.BottomLeft)
		{
			ApplyNotificationPosition(_notificationPosition);
		}
	}

	internal async void NavigateToPage(string viewModelTag, bool force = false)
	{
		viewModelTag = GetCurrentNavTag(viewModelTag);
		if (!force && !IsNavItemVisible(viewModelTag))
		{
			ShowNotification(new NotificationMessage("HiddenFeatureTitle".GetLocalized(), "HiddenFeatureMessage".GetLocalized(), NotificationType.Warning, 3000));
			NavigationView.SelectedItem = null;
			ContentFrame.Navigate(typeof(HiddenPage), null, new SuppressNavigationTransitionInfo());
			SyncPageTheme();
			return;
		}
		Type pageType = viewModelTag switch
		{
			"FufuLauncher.ViewModels.MainViewModel" => typeof(MainPage), 
			"FufuLauncher.ViewModels.GameSettingsViewModel" => typeof(GameSettingsPage), 
			"FufuLauncher.ViewModels.SettingsViewModel" => typeof(SettingsPage), 
			"FufuLauncher.ViewModels.AccountViewModel" => typeof(AccountPage), 
			"FufuLauncher.ViewModels.OtherViewModel" => typeof(OtherPage), 
			"FufuLauncher.ViewModels.ControlPanelViewModel" => typeof(ControlPanelPage), 
			"FufuLauncher.ViewModels.PluginViewModel" => typeof(PluginPage), 
			"FufuLauncher.ViewModels.PluginStoreViewModel" => typeof(PluginStorePage), 
			"FufuLauncher.ViewModels.PluginSettingsViewModel" => typeof(PluginSettingsPage), 
			"FufuLauncher.ViewModels.HelpViewModel" => typeof(HelpPage), 
			_ => null, 
		};
		if (!(pageType != null) || !(ContentFrame.CurrentSourcePageType != pageType))
		{
			return;
		}
		if (ContentFrame.Content is Page page)
		{
			Storyboard storyboard = page.FindName("ExitStoryboard") as Storyboard;
			if (storyboard != null)
			{
				storyboard.Begin();
				await Task.Delay(300);
			}
		}
		try
		{
			ContentFrame.Navigate(pageType, null, new SuppressNavigationTransitionInfo());
			SyncPageTheme();
		}
		catch (InvalidCastException)
		{
			return;
		}
		bool flag = pageType == typeof(MainPage);
		UpdatePageOverlayState(flag);
		if (flag)
		{
			NavigationViewItem navigationViewItem = GetAllNavItems().FirstOrDefault((NavigationViewItem i) => i.Tag is string text && text == "FufuLauncher.ViewModels.MainViewModel");
			if (navigationViewItem != null)
			{
				NavigationView.SelectedItem = navigationViewItem;
			}
		}
	}

	public async Task NavigateToSettingsUpdateSectionAsync()
	{
		if (_isExit)
		{
			return;
		}
		try
		{
			Activate();
		}
		catch (COMException)
		{
			return;
		}
		for (int i = 0; i < 40; i++)
		{
			if (_isMainUiLoaded)
			{
				break;
			}
			await Task.Delay(100);
		}
		NavigationViewItem navigationViewItem = NavigationView.FooterMenuItems.OfType<NavigationViewItem>().FirstOrDefault((NavigationViewItem item) => item.Tag?.ToString() == "FufuLauncher.ViewModels.SettingsViewModel");
		if (navigationViewItem != null)
		{
			NavigationView.SelectedItem = navigationViewItem;
		}
		else
		{
			NavigateToPage("FufuLauncher.ViewModels.SettingsViewModel");
		}
		for (int i = 0; i < 40; i++)
		{
			if (ContentFrame.Content is SettingsPage settingsPage)
			{
				await settingsPage.NavigateToUpdateSectionAsync();
				break;
			}
			await Task.Delay(100);
		}
	}

	public async Task NavigateToSettingsPageAsync()
	{
		if (_isExit)
		{
			return;
		}
		try
		{
			Activate();
		}
		catch (COMException)
		{
			return;
		}
		for (int i = 0; i < 40; i++)
		{
			if (_isMainUiLoaded)
			{
				break;
			}
			await Task.Delay(100);
		}
		NavigationViewItem navigationViewItem = NavigationView.FooterMenuItems.OfType<NavigationViewItem>().FirstOrDefault((NavigationViewItem item) => item.Tag?.ToString() == "FufuLauncher.ViewModels.SettingsViewModel");
		if (navigationViewItem != null)
		{
			NavigationView.SelectedItem = navigationViewItem;
		}
		else
		{
			NavigateToPage("FufuLauncher.ViewModels.SettingsViewModel");
		}
		for (int i = 0; i < 40; i++)
		{
			if (ContentFrame.Content is SettingsPage settingsPage)
			{
				await settingsPage.NavigateToCheckinSettingsAsync();
				break;
			}
			await Task.Delay(100);
		}
	}

	public async Task NavigateToSettingsTrustSectionAsync()
	{
		if (_isExit)
		{
			return;
		}
		try
		{
			Activate();
		}
		catch (COMException)
		{
			return;
		}
		for (int i = 0; i < 40; i++)
		{
			if (_isMainUiLoaded)
			{
				break;
			}
			await Task.Delay(100);
		}
		NavigationViewItem navigationViewItem = NavigationView.FooterMenuItems.OfType<NavigationViewItem>().FirstOrDefault((NavigationViewItem item) => item.Tag?.ToString() == "FufuLauncher.ViewModels.SettingsViewModel");
		if (navigationViewItem != null)
		{
			NavigationView.SelectedItem = navigationViewItem;
		}
		else
		{
			NavigateToPage("FufuLauncher.ViewModels.SettingsViewModel");
		}
		for (int i = 0; i < 40; i++)
		{
			if (ContentFrame.Content is SettingsPage settingsPage)
			{
				await settingsPage.NavigateToTrustInstallAsync();
				break;
			}
			await Task.Delay(100);
		}
	}

	public async Task NavigateToAccountPageAsync()
	{
		if (_isExit)
		{
			return;
		}
		try
		{
			Activate();
		}
		catch (COMException)
		{
			return;
		}
		for (int i = 0; i < 40; i++)
		{
			if (_isMainUiLoaded)
			{
				break;
			}
			await Task.Delay(100);
		}
		NavigationViewItem navigationViewItem = NavigationView.MenuItems.OfType<NavigationViewItem>().FirstOrDefault((NavigationViewItem item) => item.Tag?.ToString() == "FufuLauncher.ViewModels.AccountViewModel");
		if (navigationViewItem != null)
		{
			NavigationView.SelectedItem = navigationViewItem;
		}
		else
		{
			NavigateToPage("FufuLauncher.ViewModels.AccountViewModel");
		}
	}

	public void NavigateToGameSettingsPage()
	{
		if (_isExit)
		{
			return;
		}
		NavigationViewItem navigationViewItem = GetAllNavItems().FirstOrDefault((NavigationViewItem i) => i.Tag is string text && text == "FufuLauncher.ViewModels.GameSettingsViewModel");
		if ((object)navigationViewItem != null && navigationViewItem.Visibility == Visibility.Visible)
		{
			if (NavigationView.SelectedItem == navigationViewItem)
			{
				NavigateToPage("FufuLauncher.ViewModels.GameSettingsViewModel");
			}
			else
			{
				NavigationView.SelectedItem = navigationViewItem;
			}
		}
		else
		{
			NavigationView.SelectedItem = null;
			NavigateToPage("FufuLauncher.ViewModels.GameSettingsViewModel", force: true);
		}
	}

	public void NavigateToBlankPage()
	{
		NavigateToGameSettingsPage();
	}

	public async Task NavigateToGameSettingsPageAsync()
	{
		if (_isExit)
		{
			return;
		}
		try
		{
			Activate();
		}
		catch (COMException)
		{
			return;
		}
		for (int i = 0; i < 40; i++)
		{
			if (_isMainUiLoaded)
			{
				break;
			}
			await Task.Delay(100);
		}
		NavigateToGameSettingsPage();
	}

	public Task NavigateToBlankPageAsync()
	{
		return NavigateToGameSettingsPageAsync();
	}

	internal Task<IReadOnlyList<NavItemConfig>> GetSidebarSettingsAsync()
	{
		if (_navItemsTask == null || _navItemsTask.IsFaulted)
		{
			_navItemsTask = LoadSidebarSettingsAsync();
		}
		return _navItemsTask;
	}

	private async Task<IReadOnlyList<NavItemConfig>> LoadSidebarSettingsAsync()
	{
		List<NavItemConfig> configs = new List<NavItemConfig>();
		foreach (NavigationViewItem item in GetAllNavItems())
		{
			string key = (item.Tag as string) ?? item.Name;
			if (string.IsNullOrWhiteSpace(key))
			{
				continue;
			}
			string text = (item.Content as string) ?? AutomationProperties.GetName(item);
			NavItemConfig navItemConfig = new NavItemConfig();
			navItemConfig.DisplayName = (string.IsNullOrWhiteSpace(text) ? key : text);
			NavItemConfig navItemConfig2 = navItemConfig;
			string text2 = key;
			bool isForceVisible = ((text2 == "FufuLauncher.ViewModels.MainViewModel" || text2 == "FufuLauncher.ViewModels.SettingsViewModel") ? true : false);
			navItemConfig2.IsForceVisible = isForceVisible;
			NavItemConfig config = navItemConfig;
			if (!config.IsForceVisible)
			{
				string settingKey = GetNavVisibilitySettingKey(key);
				object obj = await _localSettingsService.ReadSettingAsync(settingKey);
				if (obj == null)
				{
					string text3 = key;
					text2 = ((text3 == "FufuLauncher.ViewModels.GameSettingsViewModel") ? "NavVisible_BlankViewModel" : ((!(text3 == "FufuLauncher.ViewModels.ControlPanelViewModel")) ? null : "NavVisible_ControlPanelModel"));
					string text4 = text2;
					if (text4 != null)
					{
						obj = await _localSettingsService.ReadSettingAsync(text4);
					}
				}
				config.IsUserVisible = (bool.TryParse(obj?.ToString(), out var result) ? result : (item.Visibility == Visibility.Visible));
				config.VisibilityChanged += async delegate
				{
					bool isUserVisible = config.IsUserVisible;
					item.Visibility = ((!isUserVisible) ? Visibility.Collapsed : Visibility.Visible);
					await _localSettingsService.SaveSettingAsync(settingKey, isUserVisible);
				};
			}
			item.Visibility = ((!config.IsUserVisible) ? Visibility.Collapsed : Visibility.Visible);
			configs.Add(config);
		}
		return configs;
	}

	private static string GetNavVisibilitySettingKey(string tag)
	{
		string text = (tag.StartsWith("FufuLauncher.ViewModels.", StringComparison.Ordinal) ? tag.Substring("FufuLauncher.ViewModels.".Length) : tag);
		return "NavVisible_" + text;
	}

	private static string GetCurrentNavTag(string tag)
	{
		if (!(tag == "FufuLauncher.ViewModels.BlankViewModel"))
		{
			if (tag == "FufuLauncher.ViewModels.ControlPanelModel")
			{
				return "FufuLauncher.ViewModels.ControlPanelViewModel";
			}
			return tag;
		}
		return "FufuLauncher.ViewModels.GameSettingsViewModel";
	}

	private bool IsNavItemVisible(string tag)
	{
		NavigationViewItem? navigationViewItem = GetAllNavItems().FirstOrDefault((NavigationViewItem i) => i.Tag as string == tag);
		if ((object)navigationViewItem == null)
		{
			return true;
		}
		return navigationViewItem.Visibility != Visibility.Collapsed;
	}

	internal bool CanNavigateToPage(string viewModelKey)
	{
		return IsNavItemVisible(GetCurrentNavTag(viewModelKey));
	}

	private IEnumerable<NavigationViewItem> GetAllNavItems()
	{
		return NavigationView.MenuItems.Concat(NavigationView.FooterMenuItems).OfType<NavigationViewItem>();
	}

	private void UpdatePageOverlayState(bool isMainPage)
	{
		try
		{
			double num = ((base.Bounds.Height > 0.0) ? base.Bounds.Height : 1000.0);
			double num2 = (_isPageOverlaySemiTransparent ? _pageOverlayTargetOpacity : 1.0);
			if (isMainPage && _isOverlayShown)
			{
				PageBackgroundOverlay.Opacity = num2;
				DoubleAnimation doubleAnimation = new DoubleAnimation
				{
					From = OverlayTranslate.Y,
					To = num + 100.0,
					Duration = TimeSpan.FromMilliseconds(400.0),
					EasingFunction = new CubicEase
					{
						EasingMode = EasingMode.EaseIn
					}
				};
				Storyboard storyboard = new Storyboard();
				Storyboard.SetTarget(doubleAnimation, OverlayTranslate);
				Storyboard.SetTargetProperty(doubleAnimation, "Y");
				storyboard.Children.Add(doubleAnimation);
				storyboard.Completed += delegate
				{
					if (!_isOverlayShown)
					{
						PageBackgroundOverlay.Opacity = 0.0;
					}
				};
				_pageOverlayStoryboard?.Stop();
				_pageOverlayStoryboard = storyboard;
				storyboard.Begin();
				_isOverlayShown = false;
			}
			else if (!isMainPage && !_isOverlayShown)
			{
				OverlayTranslate.Y = num;
				PageBackgroundOverlay.Opacity = 0.0;
				DoubleAnimation doubleAnimation2 = new DoubleAnimation
				{
					From = num,
					To = 0.0,
					Duration = TimeSpan.FromMilliseconds(500.0),
					EasingFunction = new CubicEase
					{
						EasingMode = EasingMode.EaseOut
					}
				};
				DoubleAnimation doubleAnimation3 = new DoubleAnimation
				{
					From = 0.0,
					To = num2,
					Duration = TimeSpan.FromMilliseconds(500.0),
					EasingFunction = new CubicEase
					{
						EasingMode = EasingMode.EaseOut
					}
				};
				Storyboard storyboard2 = new Storyboard();
				Storyboard.SetTarget(doubleAnimation2, OverlayTranslate);
				Storyboard.SetTargetProperty(doubleAnimation2, "Y");
				Storyboard.SetTarget(doubleAnimation3, PageBackgroundOverlay);
				Storyboard.SetTargetProperty(doubleAnimation3, "Opacity");
				storyboard2.Children.Add(doubleAnimation2);
				storyboard2.Children.Add(doubleAnimation3);
				_pageOverlayStoryboard?.Stop();
				_pageOverlayStoryboard = storyboard2;
				storyboard2.Begin();
				_isOverlayShown = true;
			}
			else if (!isMainPage && _isOverlayShown)
			{
				OverlayTranslate.Y = 0.0;
				PageBackgroundOverlay.Opacity = num2;
			}
		}
		catch (Exception)
		{
		}
	}

	private void MainWindow_SizeChanged(object sender, WindowSizeChangedEventArgs args)
	{
		if (!_isOverlayShown)
		{
			OverlayTranslate.Y = base.Bounds.Height + 100.0;
		}
	}

	private async Task LoadHamburgerButtonSettingAsync()
	{
		try
		{
			object obj = await _localSettingsService.ReadSettingAsync("IsHamburgerButtonEnabled");
			_isHamburgerButtonEnabled = obj != null && Convert.ToBoolean(obj);
			ApplyHamburgerButtonVisibility(_isHamburgerButtonEnabled);
		}
		catch
		{
			_isHamburgerButtonEnabled = false;
		}
	}

	private void ApplyHamburgerButtonVisibility(bool isEnabled)
	{
		NavigationView.IsPaneToggleButtonVisible = isEnabled;
		if (!isEnabled)
		{
			NavigationView.IsPaneOpen = false;
		}
	}

	private void ShowNotification(NotificationMessage message)
	{
		try
		{
			if (NotificationContainer.Visibility == Visibility.Collapsed || (NotificationContainer.Tag is string text && text == "Closing"))
			{
				NotificationContainer.Tag = null;
				NotificationContainer.Visibility = Visibility.Visible;
				PlayContainerEntranceAnimation();
			}
			InfoBar infoBar = CreateInfoBar(message);
			NotificationPanel.Children.Insert(0, infoBar);
			PlayEntranceAnimation(infoBar);
			if (message.Duration > 0)
			{
				SetupAutoDismiss(infoBar, message.Duration);
			}
		}
		catch
		{
		}
	}

	private InfoBar CreateInfoBar(NotificationMessage message)
	{
		int num = ((_notificationPosition == NotificationPosition.TopLeft || _notificationPosition == NotificationPosition.BottomLeft) ? (-380) : 380);
		InfoBar infoBar = new InfoBar
		{
			FontFamily = (FontFamily)Application.Current.Resources["AppGlobalFont"],
			Title = message.Title,
			Message = message.Message,
			Severity = GetInfoBarSeverity(message.Type),
			IsOpen = true,
			IsClosable = true,
			Margin = new Thickness(0.0, 0.0, 0.0, 8.0),
			Width = 360.0,
			RenderTransform = new TranslateTransform
			{
				X = num
			},
			Opacity = 0.0
		};
		if (!string.IsNullOrEmpty(message.CopyText))
		{
			infoBar.ActionButton = CreateCopyActionButton(message.CopyText);
		}
		infoBar.Closing += delegate(InfoBar sender, InfoBarClosingEventArgs args)
		{
			args.Cancel = true;
			if (!(infoBar.Tag is string text) || !(text == "Closing"))
			{
				infoBar.Tag = "Closing";
				infoBar.IsHitTestVisible = false;
				DismissInfoBar(infoBar);
			}
		};
		return infoBar;
	}

	private Button CreateCopyActionButton(string copyText)
	{
		Button copyButton = new Button
		{
			Content = "CopyBtn".GetLocalized()
		};
		copyButton.Click += delegate
		{
			try
			{
				DataPackage dataPackage = new DataPackage();
				dataPackage.SetText(copyText);
				Clipboard.SetContent(dataPackage);
			}
			catch
			{
			}
			copyButton.Content = "Btn_Copied".GetLocalized();
			copyButton.IsEnabled = false;
			Task.Delay(1000).ContinueWith(delegate
			{
				dispatcherQueue.TryEnqueue(delegate
				{
					copyButton.Content = "CopyBtn".GetLocalized();
					copyButton.IsEnabled = true;
				});
			});
		};
		return copyButton;
	}

	private InfoBarSeverity GetInfoBarSeverity(NotificationType type)
	{
		return type switch
		{
			NotificationType.Success => InfoBarSeverity.Success, 
			NotificationType.Warning => InfoBarSeverity.Warning, 
			NotificationType.Error => InfoBarSeverity.Error, 
			_ => InfoBarSeverity.Informational, 
		};
	}

	private void PlayEntranceAnimation(FrameworkElement element)
	{
		int num = ((_notificationPosition == NotificationPosition.TopLeft || _notificationPosition == NotificationPosition.BottomLeft) ? (-380) : 380);
		DoubleAnimation doubleAnimation = new DoubleAnimation
		{
			From = num,
			To = 0.0,
			Duration = new Duration(TimeSpan.FromMilliseconds(300.0)),
			EasingFunction = new CircleEase
			{
				EasingMode = EasingMode.EaseOut
			}
		};
		Storyboard.SetTarget(doubleAnimation, element.RenderTransform);
		Storyboard.SetTargetProperty(doubleAnimation, "X");
		DoubleAnimation doubleAnimation2 = new DoubleAnimation
		{
			From = 0.0,
			To = 1.0,
			Duration = new Duration(TimeSpan.FromMilliseconds(300.0)),
			EasingFunction = new CircleEase
			{
				EasingMode = EasingMode.EaseOut
			}
		};
		Storyboard.SetTarget(doubleAnimation2, element);
		Storyboard.SetTargetProperty(doubleAnimation2, "Opacity");
		Storyboard storyboard = new Storyboard();
		storyboard.Children.Add(doubleAnimation);
		storyboard.Children.Add(doubleAnimation2);
		storyboard.Begin();
	}

	private void DismissInfoBar(FrameworkElement element)
	{
		if (element is InfoBar infoBar && (infoBar.Title == "RedeemCodeExpired".GetLocalized() || infoBar.Title == "RedeemCodeToday".GetLocalized() || infoBar.Title == "RedeemCodeNew".GetLocalized() || infoBar.Title == "RedeemCodeExpiring".GetLocalized()))
		{
			_localSettingsService.SaveSettingAsync("LastRedeemCodeReminderDate", DateTime.Now.ToString("yyyy-MM-dd"));
		}
		int num = ((_notificationPosition == NotificationPosition.TopLeft || _notificationPosition == NotificationPosition.BottomLeft) ? (-380) : 380);
		DoubleAnimation doubleAnimation = new DoubleAnimation
		{
			From = 0.0,
			To = num,
			Duration = new Duration(TimeSpan.FromMilliseconds(300.0)),
			EasingFunction = new CircleEase
			{
				EasingMode = EasingMode.EaseIn
			}
		};
		Storyboard.SetTarget(doubleAnimation, element.RenderTransform);
		Storyboard.SetTargetProperty(doubleAnimation, "X");
		DoubleAnimation doubleAnimation2 = new DoubleAnimation
		{
			From = 1.0,
			To = 0.0,
			Duration = new Duration(TimeSpan.FromMilliseconds(300.0)),
			EasingFunction = new CircleEase
			{
				EasingMode = EasingMode.EaseIn
			}
		};
		Storyboard.SetTarget(doubleAnimation2, element);
		Storyboard.SetTargetProperty(doubleAnimation2, "Opacity");
		Storyboard obj = new Storyboard
		{
			Children = 
			{
				(Timeline)doubleAnimation,
				(Timeline)doubleAnimation2
			}
		};
		if (NotificationPanel.Children.OfType<InfoBar>().All((InfoBar c) => c.Tag is string text && text == "Closing"))
		{
			PlayContainerExitAnimation();
		}
		obj.Completed += delegate
		{
			CollapseNotification(element);
		};
		obj.Begin();
	}

	private void CollapseNotification(FrameworkElement element)
	{
		try
		{
			int num = NotificationPanel.Children.IndexOf(element);
			if (num < 0)
			{
				return;
			}
			double num2 = ((num == NotificationPanel.Children.Count - 1) ? 0.0 : NotificationPanel.Spacing);
			Thickness margin = element.Margin;
			double num3 = element.ActualHeight + margin.Top + margin.Bottom + num2;
			NotificationPanel.Children.Remove(element);
			if (num3 <= 0.0)
			{
				return;
			}
			Border placeholder = new Border
			{
				Height = Math.Max(0.0, num3 - num2),
				Margin = new Thickness(0.0, 0.0, 0.0, 0.0 - num2),
				HorizontalAlignment = HorizontalAlignment.Stretch,
				IsHitTestVisible = false
			};
			NotificationPanel.Children.Insert(num, placeholder);
			DoubleAnimation doubleAnimation = new DoubleAnimation
			{
				To = 0.0,
				Duration = new Duration(TimeSpan.FromMilliseconds(220.0)),
				EasingFunction = new CubicEase
				{
					EasingMode = EasingMode.EaseOut
				},
				EnableDependentAnimation = true
			};
			Storyboard.SetTarget(doubleAnimation, placeholder);
			Storyboard.SetTargetProperty(doubleAnimation, "Height");
			Storyboard storyboard = new Storyboard();
			storyboard.Children.Add(doubleAnimation);
			storyboard.Completed += delegate
			{
				try
				{
					NotificationPanel.Children.Remove(placeholder);
				}
				catch
				{
				}
			};
			storyboard.Begin();
		}
		catch
		{
			try
			{
				NotificationPanel.Children.Remove(element);
			}
			catch
			{
			}
		}
	}

	private void ClearAllNotifications_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			foreach (UIElement item in NotificationPanel.Children.ToList())
			{
				if (item is InfoBar infoBar && (!(infoBar.Tag is string text) || !(text == "Closing")))
				{
					infoBar.Tag = "Closing";
					infoBar.IsHitTestVisible = false;
					DismissInfoBar(infoBar);
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private async void NotificationSettings_Click(object sender, RoutedEventArgs e)
	{
		NavigationViewItem navigationViewItem = GetAllNavItems().FirstOrDefault((NavigationViewItem i) => i.Tag?.ToString() == "FufuLauncher.ViewModels.SettingsViewModel");
		if (navigationViewItem != null)
		{
			NavigationView.SelectedItem = navigationViewItem;
		}
		NavigateToPage("FufuLauncher.ViewModels.SettingsViewModel");
		await Task.Delay(500);
		if (ContentFrame.Content is SettingsPage settingsPage)
		{
			await settingsPage.NavigateToNotificationPositionAsync();
		}
	}

	private void PlayContainerEntranceAnimation()
	{
		Point renderTransformOrigin = _notificationPosition switch
		{
			NotificationPosition.TopRight => new Point(1f, 0f), 
			NotificationPosition.TopLeft => new Point(0f, 0f), 
			NotificationPosition.BottomLeft => new Point(0f, 1f), 
			_ => new Point(1f, 1f), 
		};
		NotificationContainer.RenderTransformOrigin = renderTransformOrigin;
		ScaleTransform scaleTransform = new ScaleTransform
		{
			ScaleX = 0.8,
			ScaleY = 0.8
		};
		NotificationContainer.RenderTransform = scaleTransform;
		NotificationContainer.Opacity = 0.0;
		DoubleAnimation doubleAnimation = new DoubleAnimation
		{
			From = 0.8,
			To = 1.0,
			Duration = new Duration(TimeSpan.FromMilliseconds(350.0)),
			EasingFunction = new CircleEase
			{
				EasingMode = EasingMode.EaseOut
			}
		};
		Storyboard.SetTarget(doubleAnimation, scaleTransform);
		Storyboard.SetTargetProperty(doubleAnimation, "ScaleX");
		DoubleAnimation doubleAnimation2 = new DoubleAnimation
		{
			From = 0.8,
			To = 1.0,
			Duration = new Duration(TimeSpan.FromMilliseconds(350.0)),
			EasingFunction = new CircleEase
			{
				EasingMode = EasingMode.EaseOut
			}
		};
		Storyboard.SetTarget(doubleAnimation2, scaleTransform);
		Storyboard.SetTargetProperty(doubleAnimation2, "ScaleY");
		DoubleAnimation doubleAnimation3 = new DoubleAnimation
		{
			From = 0.0,
			To = 1.0,
			Duration = new Duration(TimeSpan.FromMilliseconds(300.0)),
			EasingFunction = new CircleEase
			{
				EasingMode = EasingMode.EaseOut
			}
		};
		Storyboard.SetTarget(doubleAnimation3, NotificationContainer);
		Storyboard.SetTargetProperty(doubleAnimation3, "Opacity");
		Storyboard storyboard = new Storyboard();
		storyboard.Children.Add(doubleAnimation);
		storyboard.Children.Add(doubleAnimation2);
		storyboard.Children.Add(doubleAnimation3);
		storyboard.Begin();
	}

	private void PlayContainerExitAnimation()
	{
		if (NotificationContainer.Tag is string text && text == "Closing")
		{
			return;
		}
		NotificationContainer.Tag = "Closing";
		Point renderTransformOrigin = _notificationPosition switch
		{
			NotificationPosition.TopRight => new Point(1f, 0f), 
			NotificationPosition.TopLeft => new Point(0f, 0f), 
			NotificationPosition.BottomLeft => new Point(0f, 1f), 
			_ => new Point(1f, 1f), 
		};
		NotificationContainer.RenderTransformOrigin = renderTransformOrigin;
		ScaleTransform scaleTransform = NotificationContainer.RenderTransform as ScaleTransform;
		if ((object)scaleTransform == null)
		{
			scaleTransform = new ScaleTransform
			{
				ScaleX = 1.0,
				ScaleY = 1.0
			};
			NotificationContainer.RenderTransform = scaleTransform;
		}
		DoubleAnimation doubleAnimation = new DoubleAnimation
		{
			From = 1.0,
			To = 0.8,
			Duration = new Duration(TimeSpan.FromMilliseconds(300.0)),
			EasingFunction = new CircleEase
			{
				EasingMode = EasingMode.EaseIn
			}
		};
		Storyboard.SetTarget(doubleAnimation, scaleTransform);
		Storyboard.SetTargetProperty(doubleAnimation, "ScaleX");
		DoubleAnimation doubleAnimation2 = new DoubleAnimation
		{
			From = 1.0,
			To = 0.8,
			Duration = new Duration(TimeSpan.FromMilliseconds(300.0)),
			EasingFunction = new CircleEase
			{
				EasingMode = EasingMode.EaseIn
			}
		};
		Storyboard.SetTarget(doubleAnimation2, scaleTransform);
		Storyboard.SetTargetProperty(doubleAnimation2, "ScaleY");
		DoubleAnimation doubleAnimation3 = new DoubleAnimation
		{
			From = NotificationContainer.Opacity,
			To = 0.0,
			Duration = new Duration(TimeSpan.FromMilliseconds(300.0)),
			EasingFunction = new CircleEase
			{
				EasingMode = EasingMode.EaseIn
			}
		};
		Storyboard.SetTarget(doubleAnimation3, NotificationContainer);
		Storyboard.SetTargetProperty(doubleAnimation3, "Opacity");
		Storyboard storyboard = new Storyboard();
		storyboard.Children.Add(doubleAnimation);
		storyboard.Children.Add(doubleAnimation2);
		storyboard.Children.Add(doubleAnimation3);
		storyboard.Completed += delegate
		{
			if (NotificationContainer.Tag is string text2 && text2 == "Closing")
			{
				NotificationContainer.Visibility = Visibility.Collapsed;
			}
		};
		storyboard.Begin();
	}

	private void SetupAutoDismiss(FrameworkElement element, int duration)
	{
		DispatcherQueueTimer timer = dispatcherQueue.CreateTimer();
		timer.Interval = TimeSpan.FromMilliseconds(duration);
		timer.Tick += delegate
		{
			timer.Stop();
			if (!(element.Tag is string text) || !(text == "Closing"))
			{
				element.Tag = "Closing";
				element.IsHitTestVisible = false;
				DismissInfoBar(element);
			}
		};
		timer.Start();
	}

	private async Task LoadNotificationPositionAsync()
	{
		try
		{
			object obj = await _localSettingsService.ReadSettingAsync("NotificationPosition");
			NotificationPosition position = ((obj != null) ? ((NotificationPosition)Convert.ToInt32(obj)) : NotificationPosition.BottomRight);
			ApplyNotificationPosition(position);
		}
		catch
		{
			ApplyNotificationPosition(NotificationPosition.BottomRight);
		}
	}

	private void ApplyNotificationPosition(NotificationPosition position)
	{
		_notificationPosition = position;
		double left = (NavigationView.IsPaneOpen ? NavigationView.OpenPaneLength : NavigationView.CompactPaneLength) + 24.0;
		switch (position)
		{
		case NotificationPosition.TopRight:
			NotificationContainer.HorizontalAlignment = HorizontalAlignment.Right;
			NotificationContainer.VerticalAlignment = VerticalAlignment.Top;
			NotificationContainer.Margin = new Thickness(0.0, 48.0, 24.0, 0.0);
			break;
		case NotificationPosition.TopLeft:
			NotificationContainer.HorizontalAlignment = HorizontalAlignment.Left;
			NotificationContainer.VerticalAlignment = VerticalAlignment.Top;
			NotificationContainer.Margin = new Thickness(left, 48.0, 0.0, 0.0);
			break;
		case NotificationPosition.BottomLeft:
			NotificationContainer.HorizontalAlignment = HorizontalAlignment.Left;
			NotificationContainer.VerticalAlignment = VerticalAlignment.Bottom;
			NotificationContainer.Margin = new Thickness(left, 0.0, 0.0, 24.0);
			break;
		default:
			NotificationContainer.HorizontalAlignment = HorizontalAlignment.Right;
			NotificationContainer.VerticalAlignment = VerticalAlignment.Bottom;
			NotificationContainer.Margin = new Thickness(0.0, 0.0, 24.0, 24.0);
			break;
		}
	}

	private async Task LoadOverlayOpacityAsync()
	{
		try
		{
			object obj = await _localSettingsService.ReadSettingAsync("GlobalBackgroundOverlayOpacity");
			double value = 0.0;
			if (obj != null && double.TryParse(obj.ToString(), out var result))
			{
				value = result;
			}
			ApplyOverlayOpacity(value);
		}
		catch
		{
			ApplyOverlayOpacity(0.0);
		}
	}

	private async Task LoadFrameBackgroundOpacityAsync()
	{
		try
		{
			object obj = await _localSettingsService.ReadSettingAsync("ContentFrameBackgroundOpacity");
			double value = 0.0;
			if (obj != null && double.TryParse(obj.ToString(), out var result))
			{
				value = result;
			}
			ApplyFrameBackgroundOpacity(value);
		}
		catch
		{
			ApplyFrameBackgroundOpacity(0.0);
		}
	}

	private void ApplyOverlayOpacity(double value)
	{
		GlobalBackgroundOverlay.Opacity = Math.Clamp(value, 0.0, 1.0);
	}

	private void ApplyFrameBackgroundOpacity(double value)
	{
		_frameBackgroundOpacity = Math.Clamp(value, 0.0, 1.0);
		if (ContentFrame == null)
		{
			return;
		}
		if (_frameBackgroundOpacity < 0.05)
		{
			ContentFrame.Background = new SolidColorBrush(Colors.Transparent);
			return;
		}
		SolidColorBrush solidColorBrush2;
		if (ContentFrame.Background is SolidColorBrush solidColorBrush)
		{
			solidColorBrush2 = solidColorBrush;
		}
		else
		{
			solidColorBrush2 = new SolidColorBrush();
			ContentFrame.Background = solidColorBrush2;
		}
		ElementTheme elementTheme = ElementTheme.Default;
		if (base.Content is FrameworkElement frameworkElement)
		{
			elementTheme = frameworkElement.ActualTheme;
			if (elementTheme == ElementTheme.Default)
			{
				elementTheme = ((Application.Current.RequestedTheme != ApplicationTheme.Dark) ? ElementTheme.Light : ElementTheme.Dark);
			}
		}
		Color color = ((elementTheme == ElementTheme.Dark) ? Colors.Black : Colors.White);
		color.A = (byte)(_frameBackgroundOpacity * 255.0);
		solidColorBrush2.Color = color;
	}

	private async Task LoadAcrylicOverlaySettingAsync()
	{
		try
		{
			object obj = await _localSettingsService.ReadSettingAsync("IsAcrylicOverlayEnabled");
			_isAcrylicOverlayEnabled = obj != null && Convert.ToBoolean(obj);
			UpdateBackgroundOverlayTheme();
		}
		catch
		{
			_isAcrylicOverlayEnabled = false;
		}
	}

	private async Task LoadPageOverlayOpacitySettingAsync()
	{
		_ = 1;
		try
		{
			object obj = await _localSettingsService.ReadSettingAsync("IsPageOverlaySemiTransparentEnabled");
			_isPageOverlaySemiTransparent = obj != null && Convert.ToBoolean(obj);
			object obj2 = await _localSettingsService.ReadSettingAsync("PageOverlayTargetOpacity");
			if (obj2 != null && double.TryParse(obj2.ToString(), out var result))
			{
				_pageOverlayTargetOpacity = Math.Clamp(result, 0.1, 1.0);
			}
			else
			{
				_pageOverlayTargetOpacity = 0.7;
			}
		}
		catch
		{
			_isPageOverlaySemiTransparent = false;
			_pageOverlayTargetOpacity = 0.7;
		}
	}

	private void OnNetworkStatusChanged(object? sender, NetworkStatusChangedEventArgs e)
	{
		if (_isMainUiLoaded)
		{
			string message = "";
			string iconGlyph = "";
			Color iconColor = Colors.White;
			if (e.IsNetworkLost)
			{
				message = "NetDisconnected".GetLocalized();
				iconGlyph = "\ueb55";
				iconColor = Colors.OrangeRed;
			}
			else if (e.IsProxyNewlyEnabled)
			{
				message = "NetProxyWarning".GetLocalized();
				iconGlyph = "\ue12b";
				iconColor = Colors.DodgerBlue;
			}
			ShowAutoDismissMessage(message, iconGlyph, iconColor);
		}
	}

	private void ShowAutoDismissMessage(string message, string iconGlyph, Color iconColor)
	{
		if (_isMainUiLoaded)
		{
			if (SystemMessageBar.Visibility == Visibility.Collapsed)
			{
				SystemMessageBar.Visibility = Visibility.Visible;
			}
			SystemMessageText.Text = message;
			SystemMessageIcon.Glyph = iconGlyph;
			SystemMessageIcon.Foreground = new SolidColorBrush(iconColor);
			_messageDismissTimer.Stop();
			_messageDismissTimer.Start();
			if (!_isSystemMessageVisible)
			{
				_isSystemMessageVisible = true;
				DoubleAnimation doubleAnimation = new DoubleAnimation
				{
					From = 100.0,
					To = 0.0,
					Duration = TimeSpan.FromMilliseconds(400.0),
					EasingFunction = new CircleEase
					{
						EasingMode = EasingMode.EaseOut
					}
				};
				Storyboard.SetTarget(doubleAnimation, SystemMessageTranslate);
				Storyboard.SetTargetProperty(doubleAnimation, "Y");
				Storyboard storyboard = new Storyboard();
				storyboard.Children.Add(doubleAnimation);
				storyboard.Begin();
			}
		}
	}

	private void HideSystemMessage()
	{
		_messageDismissTimer.Stop();
		if (_isSystemMessageVisible)
		{
			_isSystemMessageVisible = false;
			DoubleAnimation doubleAnimation = new DoubleAnimation
			{
				From = 0.0,
				To = 100.0,
				Duration = TimeSpan.FromMilliseconds(400.0),
				EasingFunction = new CircleEase
				{
					EasingMode = EasingMode.EaseIn
				}
			};
			Storyboard.SetTarget(doubleAnimation, SystemMessageTranslate);
			Storyboard.SetTargetProperty(doubleAnimation, "Y");
			Storyboard storyboard = new Storyboard();
			storyboard.Children.Add(doubleAnimation);
			storyboard.Begin();
		}
	}

	private async Task CheckPeriodicConstraintAsync()
	{
		try
		{
			await _constraintService.RefreshAsync();
		}
		catch (Exception)
		{
		}
	}

	private async Task CheckAndWarnVCRedistAsync()
	{
		string ignoreFilePath = System.IO.Path.Combine(AppContext.BaseDirectory, ".no_vc_warning");
		if (File.Exists(ignoreFilePath) || SystemEnvironmentHelper.IsVCRedistInstalled())
		{
			return;
		}
		try
		{
			UIElement content = base.Content;
			FrameworkElement rootElement = content as FrameworkElement;
			if ((object)rootElement == null)
			{
				return;
			}
			if (rootElement.XamlRoot == null)
			{
				TaskCompletionSource<bool> tcs = new TaskCompletionSource<bool>();
				RoutedEventHandler onLoaded = null;
				onLoaded = delegate
				{
					rootElement.Loaded -= onLoaded;
					tcs.TrySetResult(result: true);
				};
				rootElement.Loaded += onLoaded;
				await tcs.Task;
			}
			switch (await new ContentDialog
			{
				XamlRoot = rootElement.XamlRoot,
				Title = "VcRuntimeMissingTitle".GetLocalized(),
				Content = "VcRuntimeMissingContent".GetLocalized(),
				PrimaryButtonText = "GoToDownload".GetLocalized(),
				SecondaryButtonText = "DontRemindAgain".GetLocalized(),
				CloseButtonText = "IgnoreWarning".GetLocalized(),
				DefaultButton = ContentDialogButton.Primary
			}.ShowAsync())
			{
			case ContentDialogResult.Primary:
				Process.Start(new ProcessStartInfo
				{
					FileName = "https://aka.ms/vc14/vc_redist.x64.exe",
					UseShellExecute = true
				});
				break;
			case ContentDialogResult.Secondary:
				File.Create(ignoreFilePath).Dispose();
				break;
			}
		}
		catch (Exception)
		{
		}
	}

	private void ShowWindow()
	{
		RestoreFromSuspension();
		if (base.AppWindow.Presenter is OverlappedPresenter { State: OverlappedPresenterState.Minimized } overlappedPresenter)
		{
			overlappedPresenter.Restore();
		}
		this.Show();
		Activate();
		this.SetForegroundWindow();
	}

	private void AppWindow_Changed(AppWindow sender, AppWindowChangedEventArgs args)
	{
		if (!args.DidPresenterChange)
		{
			return;
		}
		UpdateTitleBarLayout();
		OverlappedPresenter overlappedPresenter = sender.Presenter as OverlappedPresenter;
		if (!(overlappedPresenter != null))
		{
			return;
		}
		if (overlappedPresenter.State == OverlappedPresenterState.Minimized)
		{
			if (!_memoryOptimizationTimer.IsEnabled)
			{
				_memoryOptimizationTimer.Start();
			}
		}
		else if (overlappedPresenter.State != OverlappedPresenterState.Minimized)
		{
			RestoreFromSuspension();
		}
	}

	private void DisposeTrayIcon()
	{
		try
		{
			_trayIconController?.Dispose();
		}
		catch
		{
		}
		TrayIcon.Dispose();
	}

	private void CleanupWindowResources()
	{
		_shopPlanLifetime?.Cancel();
		_memoryOptimizationTimer?.Stop();
		_periodicMemoryTimer?.Stop();
		_gameMemoryTelemetryTimer?.Stop();
		_gameMemoryReleaseTimer?.Stop();
		_messageDismissTimer?.Stop();
		_slideshowTimer?.Stop();
		_networkMonitorService.Stop();
		try
		{
			App.GetService<MainViewModel>()?.Cleanup();
		}
		catch
		{
		}
		try
		{
			App.GetService<ControlPanelViewModel>()?.Cleanup();
		}
		catch
		{
		}
		DisposeGlobalBackgroundPlayer();
		StopBackgroundImageAnimation();
		Interlocked.Increment(ref _backgroundLoadVersion);
		GlobalBackgroundImage.Source = null;
		WeakReferenceMessenger.Default.UnregisterAll(this);
		settings.ColorValuesChanged -= Settings_ColorValuesChanged;
	}

	private async void ExitApplication()
	{
		try
		{
			await App.GetService<McpHostService>().StopAsync();
		}
		catch (Exception)
		{
		}
		try
		{
			using CancellationTokenSource cts = new CancellationTokenSource(TimeSpan.FromSeconds(3.0));
			await SaveWindowSizeAsync().WaitAsync(cts.Token);
		}
		catch
		{
		}
		_isExit = true;
		CleanupWindowResources();
		DisposeTrayIcon();
		Close();
	}

	private async void AppWindow_Closing(AppWindow sender, AppWindowClosingEventArgs args)
	{
		if (_isExit)
		{
			return;
		}
		args.Cancel = true;
		if (!_isMainUiLoaded)
		{
			_isExit = true;
			CleanupWindowResources();
			DisposeTrayIcon();
			Close();
			return;
		}
		if (_minimizeToTray)
		{
			HideToTray();
			return;
		}
		try
		{
			using CancellationTokenSource cts = new CancellationTokenSource(TimeSpan.FromSeconds(3.0));
			await SaveWindowSizeAsync().WaitAsync(cts.Token);
		}
		catch
		{
		}
		_isExit = true;
		CleanupWindowResources();
		DisposeTrayIcon();
		Close();
	}

	private void MinimizeToTrayButton_Click(object sender, RoutedEventArgs e)
	{
		HideToTray();
	}

	private void HideToTray()
	{
		this.Hide();
		_memoryOptimizationTimer.Start();
	}

	private async Task SaveWindowSizeAsync()
	{
		_ = 2;
		try
		{
			ILocalSettingsService localSettings = App.GetService<ILocalSettingsService>();
			object obj = await localSettings.ReadSettingAsync("IsSaveWindowSizeEnabled");
			if (obj != null && Convert.ToBoolean(obj))
			{
				OverlappedPresenter overlappedPresenter = base.AppWindow.Presenter as OverlappedPresenter;
				if (overlappedPresenter != null && overlappedPresenter.State != OverlappedPresenterState.Minimized && base.Width > 0.0 && base.Height > 0.0)
				{
					await localSettings.SaveSettingAsync("SavedWindowWidth", base.Width);
					await localSettings.SaveSettingAsync("SavedWindowHeight", base.Height);
				}
			}
		}
		catch
		{
		}
	}

	public async Task InitializeWindowSizeAsync()
	{
		_ = 1;
		try
		{
			ILocalSettingsService localSettings = App.GetService<ILocalSettingsService>();
			if (!(await LocalAgreementConsent.IsAcceptedAsync(localSettings)))
			{
				IsAgreementShowing = true;
				base.Width = 850.0;
				base.Height = 640.0;
				WindowManagerHelper.CenterWindowOnScreen(base.AppWindow, base.Width, base.Height);
				ShowOnboardingBackdrop();
				LoadOnboardingBackdropImageAsync();
				AgreementFrame.Visibility = Visibility.Visible;
				AgreementFrame.Navigate(typeof(LanguageSelectionPage));
				SyncPageTheme();
			}
			else
			{
				await ApplyMainWindowSizeAsync(localSettings);
			}
		}
		catch
		{
			base.Width = 850.0;
			base.Height = 560.0;
			WindowManagerHelper.CenterWindowOnScreen(base.AppWindow, base.Width, base.Height);
		}
	}

	private async Task ApplyMainWindowSizeAsync(ILocalSettingsService? localSettings = null)
	{
		_ = 2;
		try
		{
			if (localSettings == null)
			{
				localSettings = App.GetService<ILocalSettingsService>();
			}
			object obj = await localSettings.ReadSettingAsync("IsSaveWindowSizeEnabled");
			if (obj != null && Convert.ToBoolean(obj))
			{
				object widthObj = await localSettings.ReadSettingAsync("SavedWindowWidth");
				object obj2 = await localSettings.ReadSettingAsync("SavedWindowHeight");
				if (widthObj != null && obj2 != null && double.TryParse(widthObj.ToString(), out var result) && double.TryParse(obj2.ToString(), out var result2))
				{
					base.Width = result;
					base.Height = result2;
					if (!_isOverlayShown)
					{
						OverlayTranslate.Y = result2 + 100.0;
					}
					WindowManagerHelper.CenterWindowOnScreen(base.AppWindow, base.Width, base.Height);
					return;
				}
			}
			base.Width = 1360.0;
			base.Height = 768.0;
			if (!_isOverlayShown)
			{
				OverlayTranslate.Y = base.Height + 100.0;
			}
			WindowManagerHelper.CenterWindowOnScreen(base.AppWindow, base.Width, base.Height);
		}
		catch
		{
			base.Width = 1360.0;
			base.Height = 768.0;
			WindowManagerHelper.CenterWindowOnScreen(base.AppWindow, base.Width, base.Height);
		}
	}

	private void OnWindowActivated(object sender, WindowActivatedEventArgs args)
	{
		try
		{
			SetTitleBar(AppTitleBar);
			UpdateTitleBarLayout();
			string text = System.IO.Path.Combine(AppContext.BaseDirectory, "Assets/WindowIcon.ico");
			if (File.Exists(text))
			{
				TitleBarIcon.Source = new BitmapImage(new Uri(text));
			}
			UpdateTitleBarWithAdminStatus();
		}
		catch
		{
		}
		base.Activated -= OnWindowActivated;
	}

	private void AppTitleBar_Loaded(object sender, RoutedEventArgs e)
	{
		AppTitleBar.Loaded -= AppTitleBar_Loaded;
		AppTitleBar.XamlRoot.Changed += delegate
		{
			UpdateTitleBarLayout();
		};
		UpdateTitleBarLayout();
	}

	private void UpdateTitleBarLayout()
	{
		XamlRoot xamlRoot = AppTitleBar.XamlRoot;
		if ((object)xamlRoot != null)
		{
			AppWindowTitleBar titleBar = base.AppWindow.TitleBar;
			double rasterizationScale = xamlRoot.RasterizationScale;
			AppTitleBar.Margin = new Thickness(80.0, 0.0, (double)titleBar.RightInset / rasterizationScale, 0.0);
			MinimizeToTrayButton.Height = (double)titleBar.Height / rasterizationScale;
			int num = (int)Math.Round(MinimizeToTrayButton.Width * rasterizationScale);
			int num2 = (int)Math.Round(xamlRoot.Size.Width * rasterizationScale) - titleBar.RightInset;
			InputNonClientPointerSource.GetForWindowId(base.AppWindow.Id).SetRegionRects(NonClientRegionKind.Passthrough, new RectInt32[1]
			{
				new RectInt32(num2 - num, 0, num, titleBar.Height)
			});
		}
	}

	private void UpdateTitleBarWithAdminStatus()
	{
		try
		{
			bool flag = SystemEnvironmentHelper.IsRunningAsAdministrator();
			TitleBarText.Text = (flag ? "AppDisplayNameAdmin".GetLocalized() : "AppDisplayName".GetLocalized());
			if (AppVersionHelper.IsPreviewBuild)
			{
				TitleBarVersionText.Text = string.Format("PreviewVersionBadgeFormat".GetLocalized(), AppVersionHelper.NumericVersion);
				TitleBarVersionText.Visibility = Visibility.Visible;
			}
		}
		catch
		{
		}
	}

	public void ShowDevBuildBadge()
	{
		try
		{
			TitleBarVersionText.Text = string.Format("DevVersionBadgeFormat".GetLocalized(), AppVersionHelper.NumericVersion);
			TitleBarVersionText.Visibility = Visibility.Visible;
		}
		catch
		{
		}
	}

	private void Settings_ColorValuesChanged(UISettings sender, object args)
	{
		dispatcherQueue.TryEnqueue(delegate
		{
			TitleBarHelper.ApplySystemThemeToCaptionButtons();
		});
	}

	private void ApplyBackdrop(WindowBackdropType type)
	{
		try
		{
			base.SystemBackdrop = null;
			switch (type)
			{
			case WindowBackdropType.Mica:
				base.SystemBackdrop = new MicaBackdrop();
				break;
			case WindowBackdropType.Acrylic:
				base.SystemBackdrop = new DesktopAcrylicBackdrop();
				break;
			}
		}
		catch
		{
		}
	}

	private async Task LoadAndApplyAcrylicSettingAsync()
	{
		_ = 1;
		try
		{
			ILocalSettingsService localSettingsService = App.GetService<ILocalSettingsService>();
			object obj = await localSettingsService.ReadSettingAsync("WindowBackdrop");
			WindowBackdropType type;
			if (obj != null)
			{
				type = (WindowBackdropType)Convert.ToInt32(obj);
			}
			else
			{
				object obj2 = await localSettingsService.ReadSettingAsync("IsAcrylicEnabled");
				type = ((obj2 != null && Convert.ToBoolean(obj2)) ? WindowBackdropType.Acrylic : WindowBackdropType.Acrylic);
			}
			ApplyBackdrop(type);
		}
		catch
		{
			ApplyBackdrop(WindowBackdropType.Acrylic);
		}
	}

	private async Task LoadMinimizeToTraySettingAsync()
	{
		try
		{
			object obj = await _localSettingsService.ReadSettingAsync("MinimizeToTray");
			_minimizeToTray = obj != null && Convert.ToBoolean(obj);
		}
		catch
		{
			_minimizeToTray = false;
		}
	}

	private async Task LoadMinWindowSizeLimitSettingAsync()
	{
		try
		{
			object obj = await _localSettingsService.ReadSettingAsync("IsMinWindowSizeLimitEnabled");
			bool enabled = obj == null || Convert.ToBoolean(obj);
			ApplyMinWindowSizeLimit(enabled);
		}
		catch
		{
			ApplyMinWindowSizeLimit(enabled: true);
		}
	}

	private void ApplyMinWindowSizeLimit(bool enabled)
	{
		if (enabled && !LocalProfile.Preview)
		{
			base.MinWidth = 1360.0;
			base.MinHeight = 768.0;
		}
		else
		{
			base.MinWidth = 0.0;
			base.MinHeight = 0.0;
		}
	}

	private void SyncPageTheme()
	{
		if (base.Content is FrameworkElement frameworkElement)
		{
			if (ContentFrame.Content is FrameworkElement frameworkElement2)
			{
				frameworkElement2.RequestedTheme = frameworkElement.RequestedTheme;
			}
			if (AgreementFrame.Content is FrameworkElement frameworkElement3)
			{
				frameworkElement3.RequestedTheme = frameworkElement.RequestedTheme;
			}
		}
	}

	private Task RunOnUIThreadAsync(Action action)
	{
		if (dispatcherQueue.HasThreadAccess)
		{
			action();
			return Task.CompletedTask;
		}
		TaskCompletionSource tcs = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
		if (!dispatcherQueue.TryEnqueue(delegate
		{
			try
			{
				action();
				tcs.SetResult();
			}
			catch (Exception exception)
			{
				tcs.SetException(exception);
			}
		}))
		{
			tcs.SetException(new InvalidOperationException("MainWindow_DispatcherClosed".GetLocalized()));
		}
		return tcs.Task;
	}

	public MainWindow()
	{
		try
		{
			InitializeComponent();
		}
		catch (Exception ex) when (ex is XamlParseException || ex is FileNotFoundException)
		{
			_ = ex.InnerException;
			try
			{
				InitializeComponent();
			}
			catch (Exception)
			{
				throw;
			}
		}
		catch (Exception ex3)
		{
			_ = ex3.InnerException;
			throw;
		}
		PluginFolderHelper.CheckAndCreatePluginsFolder();
		ShowWindowCommand = new RelayCommand(ShowWindow);
		ExitApplicationCommand = new RelayCommand(ExitApplication);
		_trayIconController = new TrayIconController(TrayIcon, this, ShowWindowCommand, ExitApplicationCommand);
		ShowTrayMenuCommand = new RelayCommand(delegate
		{
			_trayIconController?.ShowTrayMenu();
		});
		TrayIcon.RightClickCommand = ShowTrayMenuCommand;
		TrayIcon.LeftClickCommand = ShowWindowCommand;
		TrayIcon.DoubleClickCommand = ShowWindowCommand;
		base.AppWindow.SetIcon(System.IO.Path.Combine(AppContext.BaseDirectory, "Assets/WindowIcon.ico"));
		base.Title = "AppDisplayName".GetLocalized();
		base.ExtendsContentIntoTitleBar = true;
		base.AppWindow.Closing += AppWindow_Closing;
		dispatcherQueue = DispatcherQueue.GetForCurrentThread();
		LuaPluginInstaller.UIDispatcher = dispatcherQueue;
		RootGrid.Loaded += delegate
		{
			LuaPluginInstaller.MainXamlRoot = RootGrid.XamlRoot;
		};
		settings = new UISettings();
		settings.ColorValuesChanged += Settings_ColorValuesChanged;
		_backgroundRenderer = App.GetService<IBackgroundRenderer>();
		_devBuildDetectionService = App.GetService<IDevBuildDetectionService>();
		_localSettingsService = App.GetService<ILocalSettingsService>();
		_bingWallpaperService = App.GetService<BingWallpaperService>();
		_autoThemeColorService = App.GetService<IAutoThemeColorService>();
		_accountManager = App.GetService<AccountManager>();
		AccountFlyout.Closed += delegate
		{
			Action action = _accountFlyoutClosedAction;
			_accountFlyoutClosedAction = null;
			if (action != null)
			{
				dispatcherQueue.TryEnqueue(delegate
				{
					action();
				});
			}
		};
		WeakReferenceMessenger.Default.Register<AgreementAcceptedMessage>(this, delegate
		{
			dispatcherQueue.TryEnqueue(async delegate
			{
				_ = 3;
				try
				{
					IsAgreementShowing = false;
					AgreementFrame.Visibility = Visibility.Collapsed;
					AgreementFrame.Content = null;
					await ApplyMainWindowSizeAsync();
					await Task.Delay(50);
					await PerformMainInitAsync();
					await CheckAndWarnVCRedistAsync();
				}
				catch (Exception)
				{
				}
			});
			Task.Run(async delegate
			{
				_ = 1;
				try
				{
					await Task.Delay(800);
					await ((App)Application.Current).PlayStartupSoundAsync();
				}
				catch (Exception)
				{
				}
			});
		});
		WeakReferenceMessenger.Default.Register(this, delegate(object _, GameRunningStateChangedMessage m)
		{
			dispatcherQueue.TryEnqueue(delegate
			{
				ApplyGameMemoryStrategy(m.IsRunning);
			});
			if (!m.IsRunning)
			{
				dispatcherQueue.TryEnqueue(async delegate
				{
					await CheckPeriodicConstraintAsync();
				});
			}
		});
		WeakReferenceMessenger.Default.Register(this, delegate(object _, MemoryReleaseEnabledChangedMessage m)
		{
			dispatcherQueue.TryEnqueue(delegate
			{
				ApplyMemoryReleaseEnabled(m.IsEnabled);
			});
		});
		WeakReferenceMessenger.Default.Register(this, delegate(object _, OverlayStyleChangedMessage m)
		{
			_isAcrylicOverlayEnabled = m.Value;
			dispatcherQueue.TryEnqueue(delegate
			{
				UpdateBackgroundOverlayTheme();
			});
		});
		WeakReferenceMessenger.Default.Register(this, delegate(object _, PageOverlayOpacityModeChangedMessage m)
		{
			_isPageOverlaySemiTransparent = m.Value;
			dispatcherQueue.TryEnqueue(delegate
			{
				if (_isOverlayShown)
				{
					PageBackgroundOverlay.Opacity = (_isPageOverlaySemiTransparent ? _pageOverlayTargetOpacity : 1.0);
				}
			});
		});
		WeakReferenceMessenger.Default.Register(this, delegate(object _, PageOverlayTargetOpacityChangedMessage m)
		{
			_pageOverlayTargetOpacity = Math.Clamp(m.Value, 0.1, 1.0);
			dispatcherQueue.TryEnqueue(delegate
			{
				if (_isOverlayShown && _isPageOverlaySemiTransparent)
				{
					PageBackgroundOverlay.Opacity = _pageOverlayTargetOpacity;
				}
			});
		});
		WeakReferenceMessenger.Default.Register(this, delegate(object _, HamburgerButtonVisibilityChangedMessage m)
		{
			_isHamburgerButtonEnabled = m.Value;
			dispatcherQueue.TryEnqueue(delegate
			{
				ApplyHamburgerButtonVisibility(_isHamburgerButtonEnabled);
			});
		});
		if (base.Content is FrameworkElement frameworkElement)
		{
			frameworkElement.ActualThemeChanged += delegate
			{
				UpdateBackgroundOverlayTheme();
				SyncPageTheme();
			};
		}
		WeakReferenceMessenger.Default.Register(this, delegate(object _, ValueChangedMessage<WindowBackdropType> m)
		{
			dispatcherQueue.TryEnqueue(delegate
			{
				ApplyBackdrop(m.Value);
			});
		});
		WeakReferenceMessenger.Default.Register(this, delegate(object _, NotificationMessage m)
		{
			dispatcherQueue.TryEnqueue(delegate
			{
				ShowNotification(m);
			});
		});
		WeakReferenceMessenger.Default.Register(this, delegate(object _, ValueChangedMessage<NotificationPosition> m)
		{
			dispatcherQueue.TryEnqueue(delegate
			{
				ApplyNotificationPosition(m.Value);
			});
		});
		WeakReferenceMessenger.Default.Register<BackgroundRefreshMessage>(this, delegate
		{
			dispatcherQueue.TryEnqueue(async delegate
			{
				await LoadGlobalBackgroundAsync();
			});
		});
		WeakReferenceMessenger.Default.Register(this, delegate(object _, BackgroundOverlayOpacityChangedMessage m)
		{
			dispatcherQueue.TryEnqueue(delegate
			{
				ApplyOverlayOpacity(m.Value);
			});
		});
		WeakReferenceMessenger.Default.Register<AccountChangedMessage>(this, delegate
		{
			dispatcherQueue.TryEnqueue(RefreshAccountMenu);
		});
		WeakReferenceMessenger.Default.Register(this, delegate(object _, AccountAvatarChangedMessage m)
		{
			dispatcherQueue.TryEnqueue(delegate
			{
				bool? pendantEnabled = m.PendantEnabled;
				if (pendantEnabled.HasValue)
				{
					bool valueOrDefault = pendantEnabled == true;
					_showAccountAvatarPendant = valueOrDefault;
				}
				RefreshAccountMenu();
			});
		});
		WeakReferenceMessenger.Default.Register<GameRoleChangedMessage>(this, delegate
		{
			dispatcherQueue.TryEnqueue(RefreshAccountMenu);
		});
		_memoryOptimizationTimer = new DispatcherTimer
		{
			Interval = TimeSpan.FromSeconds(5.0)
		};
		_memoryOptimizationTimer.Tick += OnMemoryOptimizationTick;
		_periodicMemoryTimer = new DispatcherTimer
		{
			Interval = NormalMemoryReleaseInterval
		};
		_periodicMemoryTimer.Tick += delegate
		{
			FlushMemory(force: true);
		};
		_periodicMemoryTimer.Start();
		LoadMemoryReleaseSettingAsync();
		base.AppWindow.Changed += AppWindow_Changed;
		WeakReferenceMessenger.Default.Register(this, delegate(object _, FrameBackgroundOpacityChangedMessage m)
		{
			dispatcherQueue.TryEnqueue(delegate
			{
				ApplyFrameBackgroundOpacity(m.Value);
			});
		});
		WeakReferenceMessenger.Default.Register(this, delegate(object _, MinimizeToTrayChangedMessage m)
		{
			_minimizeToTray = m.Value;
		});
		WeakReferenceMessenger.Default.Register(this, delegate(object _, MinWindowSizeLimitChangedMessage m)
		{
			dispatcherQueue.TryEnqueue(delegate
			{
				ApplyMinWindowSizeLimit(m.Value);
			});
		});
		WeakReferenceMessenger.Default.Register(this, delegate(object _, BackgroundImageOpacityChangedMessage m)
		{
			dispatcherQueue.TryEnqueue(delegate
			{
				ApplyBackgroundImageOpacity(m.Value);
			});
		});
		dispatcherQueue.TryEnqueue(async delegate
		{
			await LoadBackgroundImageOpacityAsync();
		});
		base.Activated += OnWindowActivated;
		if (!AppPaths.IsFirstRun)
		{
			dispatcherQueue.TryEnqueue(async delegate
			{
				try
				{
					await CheckAndWarnVCRedistAsync();
				}
				catch (Exception)
				{
				}
			});
		}
		base.SizeChanged += MainWindow_SizeChanged;
		UpdateBackgroundOverlayTheme();
		_messageDismissTimer = new DispatcherTimer
		{
			Interval = TimeSpan.FromSeconds(4.0)
		};
		_messageDismissTimer.Tick += delegate
		{
			HideSystemMessage();
		};
		_networkMonitorService = new NetworkMonitorService();
		_networkMonitorService.NetworkStatusChanged += OnNetworkStatusChanged;
		_constraintService = App.GetService<ConstraintService>();
		_constraintCheckTimer = new DispatcherTimer
		{
			Interval = TimeSpan.FromMinutes(1.0)
		};
		_constraintCheckTimer.Tick += async delegate
		{
			await CheckPeriodicConstraintAsync();
		};
		if (!AppPaths.IsFirstRun)
		{
			_constraintCheckTimer.Start();
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///MainWindow.xaml");
			Application.LoadComponent(this, resourceLocator, ComponentResourceLocation.Application);
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void Connect(int connectionId, object target)
	{
		switch (connectionId)
		{
		case 2:
			RootGrid = target.As<Grid>();
			break;
		case 3:
			TrayIcon = target.As<TaskbarIcon>();
			break;
		case 4:
			GlobalBackgroundHost = target.As<Grid>();
			break;
		case 5:
			PageBackgroundOverlay = target.As<Grid>();
			break;
		case 6:
			AgreementFrame = target.As<Frame>();
			break;
		case 7:
			NavigationView = target.As<NavigationView>();
			NavigationView.SelectionChanged += NavigationView_SelectionChanged;
			NavigationView.Loaded += NavigationView_Loaded;
			NavigationView.PaneOpened += NavigationView_PaneOpened;
			NavigationView.PaneClosed += NavigationView_PaneClosed;
			break;
		case 8:
			SystemMessageBar = target.As<Grid>();
			break;
		case 9:
			NotificationContainer = target.As<Grid>();
			break;
		case 10:
			AppTitleBar = target.As<Grid>();
			AppTitleBar.Loaded += AppTitleBar_Loaded;
			break;
		case 11:
			MinimizeToTrayButton = target.As<Button>();
			MinimizeToTrayButton.Click += MinimizeToTrayButton_Click;
			break;
		case 12:
			TitleBarIcon = target.As<Image>();
			break;
		case 13:
			TitleBarText = target.As<TextBlock>();
			break;
		case 14:
			TitleBarVersionText = target.As<TextBlock>();
			break;
		case 15:
			NotificationPanel = target.As<StackPanel>();
			break;
		case 16:
			target.As<Button>().Click += NotificationSettings_Click;
			break;
		case 17:
			target.As<Button>().Click += ClearAllNotifications_Click;
			break;
		case 18:
			SystemMessageTranslate = target.As<TranslateTransform>();
			break;
		case 19:
			SystemMessageIcon = target.As<FontIcon>();
			break;
		case 20:
			SystemMessageText = target.As<TextBlock>();
			break;
		case 21:
			AccountNavButton = target.As<Button>();
			AccountNavButton.Click += AccountNavButton_Click;
			break;
		case 22:
			AccountNavText = target.As<TextBlock>();
			break;
		case 23:
			AccountNavPendant = target.As<Image>();
			break;
		case 24:
			AccountFlyout = target.As<Flyout>();
			break;
		case 25:
			AccountFlyoutProfilePanel = target.As<StackPanel>();
			break;
		case 26:
			AccountFlyoutGuestPanel = target.As<StackPanel>();
			break;
		case 27:
			target.As<Button>().Click += AccountFlyoutGoToAccount_Click;
			break;
		case 28:
			target.As<Button>().Click += AccountSwitchButton_Click;
			break;
		case 29:
			target.As<Button>().Click += RoleSwitchButton_Click;
			break;
		case 30:
			AccountFlyoutLevel = target.As<TextBlock>();
			break;
		case 31:
			AccountFlyoutServer = target.As<TextBlock>();
			break;
		case 32:
			AccountFlyoutGameUid = target.As<TextBlock>();
			break;
		case 33:
			AccountFlyoutCommunityUid = target.As<TextBlock>();
			break;
		case 34:
			AccountFlyoutNickname = target.As<TextBlock>();
			break;
		case 35:
			AccountFlyoutAvatar = target.As<PersonPicture>();
			break;
		case 36:
			AccountFlyoutPendant = target.As<Image>();
			break;
		case 37:
			AccountNavPlaceholderIcon = target.As<FontIcon>();
			break;
		case 38:
			AccountNavAvatar = target.As<Image>();
			break;
		case 39:
			SettingsIcon = target.As<FontIcon>();
			break;
		case 40:
			SettingsIconRotation = target.As<RotateTransform>();
			break;
		case 41:
			ContentFrame = target.As<Frame>();
			break;
		case 42:
			OverlayTranslate = target.As<TranslateTransform>();
			break;
		case 43:
			GlobalBackgroundImage = target.As<Image>();
			GlobalBackgroundImage.ImageFailed += OnGlobalBackgroundImageFailed;
			break;
		case 44:
			GlobalBackgroundVideo = target.As<MediaPlayerElement>();
			break;
		case 45:
			GlobalBackgroundOverlay = target.As<Rectangle>();
			break;
		}
		_contentLoaded = true;
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public IComponentConnector GetBindingConnector(int connectionId, object target)
	{
		IComponentConnector result = null;
		if (connectionId == 1)
		{
			WindowEx obj = (WindowEx)target;
			MainWindow_obj1_Bindings mainWindow_obj1_Bindings = new MainWindow_obj1_Bindings();
			result = mainWindow_obj1_Bindings;
			mainWindow_obj1_Bindings.SetDataRoot(this);
			Bindings = mainWindow_obj1_Bindings;
			obj.Activated += mainWindow_obj1_Bindings.Activated;
		}
		return result;
	}
}
