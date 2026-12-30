using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Messaging;
using FufuLauncher.Activation;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Data.Repositories;
using FufuLauncher.FufuLauncher_XamlTypeInfo;
using FufuLauncher.Helpers;
using FufuLauncher.Messages;
using FufuLauncher.Models;
using FufuLauncher.Models.GameServer;
using FufuLauncher.Services;
using FufuLauncher.Services.AuthTicket;
using FufuLauncher.Services.Background;
using FufuLauncher.Services.CodeSigning;
using FufuLauncher.Services.CycleChallenge;
using FufuLauncher.Services.Device;
using FufuLauncher.Services.GameAnnouncement;
using FufuLauncher.Services.GameServer;
using FufuLauncher.Services.Mcp;
using FufuLauncher.Services.MiHoYo;
using FufuLauncher.Services.MiHoYo.DailyNote;
using FufuLauncher.Services.MiHoYo.Fingerprint;
using FufuLauncher.Services.MiHoYo.Passport;
using FufuLauncher.Services.MiHoYo.Record;
using FufuLauncher.Services.MiHoYo.Transport;
using FufuLauncher.Services.Miyoushe;
using FufuLauncher.Services.PluginMirror;
using FufuLauncher.ViewModels;
using FufuLauncher.Views;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Markup;
using Microsoft.Windows.AppLifecycle;
using Microsoft.Windows.ApplicationModel.Resources;
using QuestPDF;
using QuestPDF.Infrastructure;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using WinUIEx;
using Windows.Globalization;
using Windows.Media.Core;
using Windows.Media.Playback;
using Windows.System.UserProfile;

namespace FufuLauncher;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.IApplicationOverrides")]
[WinRTExposedType(typeof(FufuLauncher_AppWinRTTypeDetails))]
public class App : Application, IXamlMetadataProvider
{
	private const uint MB_OK = 0u;

	private const uint MB_ICONERROR = 16u;

	private static DispatcherQueue _mainDispatcherQueue;

	private ProcessCpuUsageMonitor? _cpuUsageMonitor;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private XamlMetaDataProvider __appProvider;

	public IHost Host { get; }

	public static WindowEx MainWindow { get; private set; }

	public static AppLanguage? FirstRunSelectedLanguage { get; set; }

	public static UIElement? AppTitlebar { get; set; }

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	private XamlMetaDataProvider _AppProvider
	{
		get
		{
			if (__appProvider == null)
			{
				__appProvider = new XamlMetaDataProvider();
			}
			return __appProvider;
		}
	}

	private async Task PlayStartupSoundDelayedAsync()
	{
		_ = 1;
		try
		{
			await Task.Delay(800);
			await PlayStartupSoundAsync();
		}
		catch (Exception)
		{
		}
	}

	private async Task RunStartupUpdateCheckAsync()
	{
		_ = 1;
		try
		{
			await Task.Delay(500);
			await _mainDispatcherQueue.EnqueueAsync(async delegate
			{
				await CheckAndShowUpdateWindowAsync();
			});
		}
		catch (Exception)
		{
		}
	}

	private async Task CheckStoragePathsAsync()
	{
		_ = 1;
		try
		{
			if (AppPaths.HasMissingPaths)
			{
				List<string> list = new List<string>();
				if (AppPaths.MissingDataDir != null)
				{
					list.Add(string.Format("StoragePath_MissingDir".GetLocalized(), "AgreementPage_UserDataDir".GetLocalized(), AppPaths.MissingDataDir));
				}
				if (AppPaths.MissingCacheDir != null)
				{
					list.Add(string.Format("StoragePath_MissingDir".GetLocalized(), "AgreementPage_CacheDir".GetLocalized(), AppPaths.MissingCacheDir));
				}
				list.Add(string.Format("StoragePath_MissingHint".GetLocalized(), "NavSettings".GetLocalized(), "SectionStoragePaths".GetLocalized()));
				NotificationMessage notification = new NotificationMessage("StoragePath_MissingTitle".GetLocalized(), string.Join(Environment.NewLine, list), NotificationType.Warning, 0);
				await Task.Delay(1200);
				await _mainDispatcherQueue.EnqueueAsync(delegate
				{
					WeakReferenceMessenger.Default.Send(notification);
				});
			}
		}
		catch (Exception)
		{
		}
	}

	internal async Task PlayStartupSoundAsync()
	{
		_ = 2;
		try
		{
			ILocalSettingsService localSettingsService = GetService<ILocalSettingsService>();
			object obj = await localSettingsService.ReadSettingAsync("IsStartupSoundEnabled");
			if (obj == null || !Convert.ToBoolean(obj))
			{
				return;
			}
			object obj2 = await localSettingsService.ReadSettingAsync("StartupSoundPath");
			if (obj2 == null || string.IsNullOrEmpty(obj2.ToString()))
			{
				return;
			}
			string path = obj2.ToString();
			if (!File.Exists(path))
			{
				return;
			}
			await _mainDispatcherQueue.EnqueueAsync(delegate
			{
				try
				{
					MediaPlayer mediaPlayer = new MediaPlayer();
					MediaPlayerHelper.DisableSystemMediaControls(mediaPlayer);
					mediaPlayer.Source = MediaSource.CreateFromUri(new Uri(path));
					mediaPlayer.Volume = 0.7;
					int disposed = 0;
					mediaPlayer.MediaEnded += delegate
					{
						DisposeOnce();
					};
					mediaPlayer.MediaFailed += delegate
					{
						DisposeOnce();
					};
					mediaPlayer.Play();
					DispatcherQueueTimer timer = _mainDispatcherQueue.CreateTimer();
					timer.Interval = TimeSpan.FromSeconds(30.0);
					timer.Tick += delegate
					{
						timer.Stop();
						DisposeOnce();
					};
					timer.Start();
					void DisposeOnce()
					{
						if (Interlocked.Exchange(ref disposed, 1) == 0)
						{
							try
							{
								mediaPlayer.Dispose();
							}
							catch
							{
							}
						}
					}
				}
				catch (Exception)
				{
				}
			});
		}
		catch (Exception)
		{
		}
	}

	private async Task CheckAndShowUpdateWindowAsync()
	{
		try
		{
			UpdateCheckResult updateCheckResult = await GetService<IUpdateService>().CheckUpdateAsync();
			IDevBuildDetectionService service = GetService<IDevBuildDetectionService>();
			WeakReferenceMessenger.Default.Send(new DevBuildDetectionCompletedMessage(service.IsDevBuild));
			if (updateCheckResult.IsDevBuild && MainWindow is MainWindow mainWindow)
			{
				mainWindow.ShowDevBuildBadge();
				WeakReferenceMessenger.Default.Send(new BackgroundRefreshMessage());
			}
			if (updateCheckResult.ShouldShowUpdate)
			{
				MainWindow.Activate();
				UpdateNotificationWindow updateNotificationWindow = new UpdateNotificationWindow(updateCheckResult.UpdateInfoUrl, updateCheckResult.IsPreview);
				updateNotificationWindow.Title = (updateCheckResult.IsPreview ? string.Format("App_UpdatePreviewNoticeTitle_Format".GetLocalized(), updateCheckResult.ServerVersion) : string.Format("App_UpdateNoticeTitle_Format".GetLocalized(), updateCheckResult.ServerVersion));
				updateNotificationWindow.Activate();
			}
		}
		catch (Exception)
		{
		}
	}

	[DllImport("user32.dll", CharSet = CharSet.Auto)]
	public static extern int MessageBox(nint hWnd, string text, string caption, uint type);

	private void ShowCrashDialog(string source, Exception? ex)
	{
		if (ex != null)
		{
			string text = string.Format("Crash_Message".GetLocalized(), source, ex.Message, ex.StackTrace);
			if (!LocalProfile.Preview)
			{
				MessageBox(IntPtr.Zero, text, "Crash_Title".GetLocalized(), 16u);
			}
		}
	}

	private void TaskScheduler_UnobservedTaskException(object? sender, UnobservedTaskExceptionEventArgs e)
	{
		e.SetObserved();
		Exception ex = e.Exception?.GetBaseException();
		if (!(ex is SocketException) && !(ex is ObjectDisposedException) && !(ex is OperationCanceledException))
		{
			LogException(e.Exception, "UnobservedTaskException");
			ShowCrashDialog("Crash_Source_UnobservedTask".GetLocalized(), e.Exception);
		}
	}

	private void App_UnhandledException(object sender, Microsoft.UI.Xaml.UnhandledExceptionEventArgs e)
	{
		e.Handled = true;
		LogException(e.Exception, "App_UnhandledException");
		if (!(e.Exception is InvalidCastException) && !(e.Exception is COMException { HResult: -2147483623 }))
		{
			ShowCrashDialog("Crash_Source_UiUnhandled".GetLocalized(), e.Exception);
			Environment.Exit(-1);
		}
	}

	private void CurrentDomain_UnhandledException(object sender, System.UnhandledExceptionEventArgs e)
	{
		Exception ex = e.ExceptionObject as Exception;
		LogException(ex, "CurrentDomain_UnhandledException");
		ShowCrashDialog("Crash_Source_DomainFatal".GetLocalized(), ex);
		Environment.Exit(-1);
	}

	private void LogException(Exception? ex, string source)
	{
		if (ex == null)
		{
			return;
		}
		try
		{
			string path = Path.Combine(AppPaths.RootDir, "CrashLog.txt");
			Directory.CreateDirectory(Path.GetDirectoryName(path));
			string contents = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {source}\nException: {ex.GetType().Name}\nMessage: {ex.Message}\nStackTrace: {ex.StackTrace}\n" + new string('-', 80) + "\n";
			File.AppendAllText(path, contents);
		}
		catch
		{
		}
	}

	private static LaunchTriggerAction ParseRedirectedTrigger(AppActivationArguments? args)
	{
		try
		{
			if (args?.Data is LaunchActivatedEventArgs e)
			{
				return LaunchArguments.ParseTrigger(e.Arguments);
			}
		}
		catch (Exception)
		{
		}
		return LaunchTriggerAction.None;
	}

	private static void ProcessStartupLaunchArguments()
	{
		try
		{
			LaunchTriggerAction launchTriggerAction = LaunchArguments.ParseTrigger(Environment.GetCommandLineArgs());
			if (launchTriggerAction != LaunchTriggerAction.None)
			{
				TriggerGameUpdateOperationAsync(launchTriggerAction);
			}
		}
		catch (Exception)
		{
		}
	}

	private static async Task TriggerGameUpdateOperationAsync(LaunchTriggerAction trigger)
	{
		_ = 1;
		try
		{
			if (AppPaths.IsFirstRun || !(MainWindow is MainWindow { IsAgreementShowing: false }))
			{
				return;
			}
			GameUpdateOperationKind kind = ((trigger == LaunchTriggerAction.Predownload) ? GameUpdateOperationKind.Predownload : GameUpdateOperationKind.Update);
			string text = null;
			IGameConfigService service = GetService<IGameConfigService>();
			if (service != null)
			{
				text = await service.GetSavedGamePathAsync();
			}
			if (string.IsNullOrEmpty(text))
			{
				await ShowLaunchTriggerErrorAsync("Err_GamePathNotFound".GetLocalized());
				return;
			}
			if (File.Exists(text))
			{
				text = Path.GetDirectoryName(text) ?? text;
			}
			new GameUpdateWindow(text, kind, autoStart: true).Activate();
		}
		catch (Exception)
		{
		}
	}

	private static async Task ShowLaunchTriggerErrorAsync(string message)
	{
		try
		{
			XamlRoot xamlRoot = MainWindow?.Content?.XamlRoot;
			if ((object)xamlRoot != null)
			{
				await new ContentDialog
				{
					Title = "ErrorTitle".GetLocalized(),
					Content = message,
					CloseButtonText = "OkBtn".GetLocalized(),
					XamlRoot = xamlRoot
				}.ShowAsync();
			}
		}
		catch
		{
		}
	}

	private static IHost CreateHost()
	{
		return Microsoft.Extensions.Hosting.Host.CreateDefaultBuilder().UseContentRoot(AppContext.BaseDirectory).ConfigureHostConfiguration(delegate(IConfigurationBuilder config)
		{
			config.AddInMemoryCollection(new Dictionary<string, string> { ["hostBuilder:reloadConfigOnChange"] = "false" });
		})
			.ConfigureServices(delegate(HostBuilderContext context, IServiceCollection services)
			{
				services.AddTransient<ActivationHandler<LaunchActivatedEventArgs>, DefaultActivationHandler>();
				services.AddSingleton<LocalSettingsRepository>();
				services.AddSingleton<MetadataRepository>();
				services.AddSingleton<AchievementRepository>();
				services.AddSingleton<ILocalSettingsService, LocalSettingsService>();
				services.AddSingleton<IThemeSelectorService, ThemeSelectorService>();
				services.AddSingleton<IAutoThemeColorService, AutoThemeColorService>();
				services.AddSingleton<IHoyoverseBackgroundService, HoyoverseBackgroundService>();
				services.AddSingleton<IHoyoverseContentService, HoyoverseContentService>();
				services.AddSingleton<IBackgroundRenderer, BackgroundRenderer>();
				services.AddSingleton<BingWallpaperService>();
				services.AddSingleton<IActivationService, ActivationService>();
				services.AddSingleton<INavigationService, NavigationService>();
				services.AddSingleton<IFileService, FileService>();
				services.AddSingleton<MainViewModel>();
				services.AddTransient<MainPage>();
				services.AddSingleton<GameStatsService>();
				services.AddSingleton<IDataCenterPdfReportService, DataCenterPdfReportService>();
				services.AddTransient<DataViewModel>();
				services.AddTransient<DataPage>();
				services.AddSingleton<CycleChallengeRepository>();
				services.AddSingleton<GameRecordApiClient>();
				services.AddSingleton<CycleChallengeService>();
				services.AddTransient<CycleChallengeViewModel>();
				services.AddTransient<CycleChallengePage>();
				services.AddSingleton<LaunchConfigurationViewModel>();
				services.AddSingleton<QuickFpsConfigurationViewModel>();
				services.AddTransient<SettingsViewModel>();
				services.AddTransient<SettingsPage>();
				services.AddTransient<ImageSourceViewModel>();
				services.AddTransient<NullToVisibilityConverter>();
				services.AddTransient<BoolToVisibilityConverter>();
				services.AddTransient<BoolToGlyphConverter>();
				services.AddTransient<IntToVisibilityConverter>();
				services.AddTransient<AccountViewModel>();
				services.AddTransient<AccountPage>();
				services.AddSingleton<IGameLauncherService, GameLauncherService>();
				services.AddSingleton<IGameConfigService, GameConfigService>();
				services.AddSingleton<IAuthTicketService, AuthTicketService>();
				services.AddSingleton<IHoyoverseCheckinService, HoyoverseCheckinService>();
				services.AddSingleton<MiyousheGameCheckinService>();
				services.AddSingleton<ICommunityCheckinService, CommunityCheckinService>();
				services.AddSingleton<ICloudGameCheckinService, CloudGameCheckinService>();
				services.AddSingleton<IHoyolabRoleResolverService, HoyolabRoleResolverService>();
				services.AddSingleton<IUnifiedCheckinService, UnifiedCheckinService>();
				services.AddSingleton<DailyNoteCardService>();
				services.AddSingleton<GameSettingsViewModel>();
				services.AddTransient<GameSettingsPage>();
				services.AddSingleton<ILauncherService, LauncherService>();
				services.AddTransient<OtherViewModel>();
				services.AddTransient<OtherPage>();
				services.AddSingleton<IAutoClickerService, AutoClickerService>();
				services.AddSingleton<IScreenshotService, ScreenshotService>();
				services.AddSingleton<QuickFpsHotkeyService>();
				services.AddTransient<LanguageSelectionViewModel>();
				services.AddTransient<LanguageSelectionPage>();
				services.AddTransient<AgreementViewModel>();
				services.AddTransient<AgreementPage>();
				services.AddSingleton<IDevBuildDetectionService, DevBuildDetectionService>();
				services.AddSingleton<IUpdateService, UpdateService>();
				services.AddSingleton<GamePlayTimeStore>();
				services.AddSingleton<ControlPanelViewModel>();
				services.AddTransient<ControlPanelPage>();
				services.AddSingleton<IUserInfoService, UserInfoService>();
				services.AddSingleton<AccountManager>();
				services.AddSingleton<GameRoleService>();
				services.AddSingleton<MobileDeviceService>();
				services.AddSingleton<MiHoYoDeviceStore>();
				services.AddSingleton<DeviceFpService>();
				services.AddSingleton<AccountIdentityService>();
				services.AddSingleton<GameRecordWarmUpService>();
				services.AddSingleton<MiyousheShopClient>();
				services.AddSingleton<MiyousheShopPlans>();
				services.AddSingleton<MiyousheShopExecution>();
				services.AddSingleton<IBbsRequestBuilder, BbsRequestBuilder>();
				services.AddSingleton<GeetestService>();
				services.AddSingleton<PassportClient>();
				services.AddSingleton<OverseaPassportClient>();
				services.AddSingleton<OverseaRiskVerificationService>();
				services.AddLogging(delegate(ILoggingBuilder builder)
				{
					builder.ClearProviders();
					builder.AddDebug();
					builder.SetMinimumLevel(LogLevel.Information);
				});
				services.AddSingleton<GenshinApiClient>();
				services.AddSingleton<IGenshinService, GenshinService>();
				services.AddTransient<GenshinViewModel>();
				services.AddTransient<GenshinDataWindow>();
				services.AddSingleton<IFilePickerService, FilePickerService>();
				services.AddSingleton<INotificationService, NotificationService>();
				services.AddTransient<PluginViewModel>();
				services.AddTransient<PluginPage>();
				services.AddTransient<GachaViewModel>();
				services.AddSingleton<GachaService>();
				services.AddSingleton<IGameAnnouncementService, GameAnnouncementService>();
				services.AddSingleton<IGameAnnouncementImageService, GameAnnouncementImageService>();
				services.AddTransient<GameAnnouncementViewModel>();
				services.AddTransient<IPluginUpdateService, PluginUpdateService>();
				services.AddTransient<GachaAnalysisViewModel>();
				services.AddSingleton<PluginStoreService>();
				services.AddSingleton<LightweightPluginService>();
				services.AddSingleton<PluginGameVersionGuard>();
				services.AddSingleton<PluginConfigGuardService>();
				services.AddSingleton<PluginProvenanceStore>();
				services.AddSingleton<ConstraintService>();
				services.AddSingleton<LuaPluginInstaller>();
				services.AddSingleton<GameSessionService>();
				services.AddSingleton<McpInstallJobService>();
				services.AddSingleton<McpToolInvoker>();
				services.AddSingleton<McpHostService>();
				services.AddSingleton<McpAgentConfigService>();
				services.AddSingleton<MirrorSiteProvider>();
				services.AddSingleton<PluginMirrorDownloadService>();
				services.AddSingleton<PluginStoreViewModel>();
				services.AddTransient<PluginStorePage>();
				services.AddSingleton<GameServerHttpClientProvider>();
				services.AddSingleton<ChunkDownloader>();
				services.AddSingleton<SophonBuildClient>();
				services.AddSingleton<GameServerConfigurationService>();
				services.AddSingleton<GameChannelSdkService>();
				services.AddTransient<GameServerConverter>();
				services.AddSingleton<GameUpdateService>();
				services.AddSingleton<DeveloperAuthorizationService>();
				services.AddSingleton<CodeSigningTrustService>();
				services.AddSingleton<ModTrustGate>();
				services.AddSingleton<ICloudSyncService, CloudSyncService>();
				services.AddSingleton<IHutaoCloudService, HutaoCloudService>();
				services.Configure<LocalSettingsOptions>(context.Configuration.GetSection("LocalSettingsOptions"));
			})
			.Build();
	}

	protected override async void OnLaunched(LaunchActivatedEventArgs args)
	{
		_ = 11;
		try
		{
			base.OnLaunched(args);
			_mainDispatcherQueue = DispatcherQueue.GetForCurrentThread();
			GetService<ILocalSettingsService>().StartBackgroundLoad();
			await TelemetryOptIn.SaveUserChoiceAsync(GetService<ILocalSettingsService>(), enabled: false);
			await GetService<LightweightPluginService>().InitializeAsync();
			await GetService<ConstraintService>().InitializeAsync();
			await GetService<QuickFpsHotkeyService>().InitializeAsync();
			await VerifyResourceFilesAsync();
			await ApplyLanguageSettingAsync();
			await PluginContentTranslationService.Instance.InitializeAsync();
			bool flag = !AppPaths.IsFirstRun;
			if (flag)
			{
				flag = await LocalAgreementConsent.IsAcceptedAsync(GetService<ILocalSettingsService>());
			}
			if (flag)
			{
				await SetDefaultThemeAsync();
			}
			else
			{
				WeakReferenceMessenger.Default.Register(this, delegate(object r, AgreementAcceptedMessage m)
				{
					WeakReferenceMessenger.Default.Unregister<AgreementAcceptedMessage>(r);
					_mainDispatcherQueue.TryEnqueue(async delegate
					{
						await SetDefaultThemeAsync();
						await RefreshPluginConfigBaselineAsync();
						Task.Run((Func<Task?>)RegisterOrUpdateDeviceFingerprintAsync);
					});
				});
			}
			await GetService<AccountManager>().InitializeAsync();
			MainWindow = new MainWindow();
			_cpuUsageMonitor = new ProcessCpuUsageMonitor(_mainDispatcherQueue, GetService<ILocalSettingsService>());
			_cpuUsageMonitor.Start();
			if (MainWindow is MainWindow mainWindow)
			{
				await mainWindow.InitializeWindowSizeAsync();
			}
			await GetService<IActivationService>().ActivateAsync(args);
			GetService<PluginConfigGuardService>();
			try
			{
				GetService<McpHostService>();
			}
			catch (Exception)
			{
			}
			if (!AppPaths.IsFirstRun && (!(MainWindow is MainWindow mainWindow2) || !mainWindow2.IsAgreementShowing))
			{
				Task.Run((Func<Task?>)RegisterOrUpdateDeviceFingerprintAsync);
				Task.Run((Func<Task?>)RefreshPluginConfigBaselineAsync);
				if (!LocalProfile.Preview)
				{
					Task.Run((Func<Task?>)PlayStartupSoundDelayedAsync);
				}
				Task.Run(async delegate
				{
					await GetService<ConstraintService>().RefreshAsync();
				});
				Task.Run((Func<Task?>)CheckStoragePathsAsync);
				Task.Run((Func<Task?>)ReportAccountStorageWarningAsync);
				ProcessStartupLaunchArguments();
			}
			if (LocalProfile.Preview)
			{
				File.WriteAllText(Path.Combine(LocalProfile.Root, "preview.ready"), "Ready");
			}
		}
		catch (Exception ex2)
		{
			LogException(ex2, "OnLaunched (启动流程异常)");
			ShowCrashDialog("Crash_Source_AppStartup".GetLocalized(), ex2);
			Environment.Exit(-1);
		}
	}

	private static async Task RegisterOrUpdateDeviceFingerprintAsync()
	{
		try
		{
			DeviceFpService.FingerprintSyncResult fingerprintSyncResult = await GetService<DeviceFpService>().WaitStartupSyncAsync();
			if (fingerprintSyncResult.Outcome == DeviceFpService.FingerprintSyncOutcome.Failed)
			{
				INotificationService service = GetService<INotificationService>();
				if (fingerprintSyncResult.HadFingerprint)
				{
					service.Show("DeviceFp_UpdateFailedTitle".GetLocalized(), "DeviceFp_UpdateFailedMessage".GetLocalized(), NotificationType.Warning, 8000);
				}
				else
				{
					service.Show("DeviceFp_RegisterFailedTitle".GetLocalized(), "DeviceFp_RegisterFailedMessage".GetLocalized(), NotificationType.Error, 8000);
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private static async Task RefreshPluginConfigBaselineAsync()
	{
		try
		{
			await GetService<PluginConfigGuardService>().RefreshBaselineAsync();
		}
		catch (Exception)
		{
		}
	}

	private async Task ReportAccountStorageWarningAsync()
	{
		try
		{
			AccountStorageWarning storageWarning = GetService<AccountManager>().StorageWarning;
			if (!(storageWarning == null))
			{
				NotificationMessage notification = new NotificationMessage("AccountStorage_UnavailableTitle".GetLocalized(), string.Format("AccountStorage_UnavailableMessage".GetLocalized(), storageWarning.Path), NotificationType.Warning, 0);
				await Task.Delay(1200);
				_mainDispatcherQueue.TryEnqueue(delegate
				{
					WeakReferenceMessenger.Default.Send(notification);
				});
			}
		}
		catch (Exception)
		{
		}
	}

	private async Task SetDefaultThemeAsync()
	{
		_ = 2;
		try
		{
			ILocalSettingsService localSettings = GetService<ILocalSettingsService>();
			if (await localSettings.ReadSettingAsync("IsThemeInitialized") == null)
			{
				await GetService<IThemeSelectorService>().SetThemeAsync(ElementTheme.Dark);
				await localSettings.SaveSettingAsync("IsThemeInitialized", value: true);
			}
		}
		catch (Exception)
		{
		}
	}

	private static async Task SyncStartupRegistrationAsync()
	{
		try
		{
			object obj = await GetService<ILocalSettingsService>().ReadSettingAsync("IsStartupEnabled");
			bool flag = obj != null && Convert.ToBoolean(obj);
			if (flag || StartupManager.IsRegistered())
			{
				StartupManager.ResolveEnabledState(flag);
			}
		}
		catch (Exception)
		{
		}
	}

	private async Task VerifyResourceFilesAsync()
	{
		try
		{
			ResourceCandidate value = new ResourceManager().MainResourceMap.GetValue("Resources/AppDisplayName");
			if (value != null)
			{
				_ = value.ValueAsString;
			}
		}
		catch (Exception)
		{
		}
	}

	private async Task ApplyLanguageSettingAsync()
	{
		try
		{
			object obj = await GetService<ILocalSettingsService>().ReadSettingAsync("AppLanguage");
			ResourceExtensions.SetLanguage(LanguagePreferenceResolver.Resolve((obj != null && int.TryParse(obj.ToString(), out var result)) ? ((AppLanguage)result) : AppLanguage.Default, GlobalizationPreferences.Languages));
		}
		catch (Exception)
		{
		}
	}

	private void ApplyLanguageSetting()
	{
		try
		{
			object result = GetService<ILocalSettingsService>().ReadSettingAsync("AppLanguage").Result;
			if (result != null && int.TryParse(result.ToString(), out var result2))
			{
				ApplicationLanguages.PrimaryLanguageOverride = LanguagePreferenceResolver.Resolve((AppLanguage)result2, GlobalizationPreferences.Languages);
			}
		}
		catch (Exception)
		{
		}
	}

	public static T GetService<T>() where T : class
	{
		return ((Application.Current as App).Host.Services.GetService(typeof(T)) as T) ?? throw new ArgumentException($"{typeof(T)} needs to be registered in ConfigureServices within App.xaml.cs.");
	}

	public App()
	{
		AppPaths.EnsureDirectories();
		Settings.License = LicenseType.Community;
		string value = Path.Combine(AppPaths.CacheDir, "WebView2Data");
		Environment.SetEnvironmentVariable("WEBVIEW2_USER_DATA_FOLDER", value);
		AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
		base.UnhandledException += App_UnhandledException;
		TaskScheduler.UnobservedTaskException += TaskScheduler_UnobservedTaskException;
		InitializeComponent();
		try
		{
			string path = Path.Combine(AppContext.BaseDirectory, "resources.pri");
			if (File.Exists(path))
			{
				File.Delete(path);
			}
		}
		catch
		{
		}
		AppInstance.GetCurrent().Activated += App_Activated;
		try
		{
			Host = CreateHost();
			CleanupOldSettings();
			GameServerCacheMaintenance.CleanLegacyCaches();
		}
		catch (Exception ex)
		{
			LogException(ex, "App Constructor");
			ShowCrashDialog("Crash_Source_CoreInit".GetLocalized(), ex);
			Environment.Exit(-1);
		}
	}

	private void App_Activated(object sender, AppActivationArguments e)
	{
		LaunchTriggerAction trigger = ParseRedirectedTrigger(e);
		_mainDispatcherQueue?.TryEnqueue(delegate
		{
			MainWindow?.Activate();
			if (trigger != LaunchTriggerAction.None)
			{
				TriggerGameUpdateOperationAsync(trigger);
			}
		});
	}

	private void CleanupOldSettings()
	{
		try
		{
			string path = Path.Combine(LocalProfile.Root, "ApplicationData", "LocalSettings.json");
			if (File.Exists(path))
			{
				string text = File.ReadAllText(path);
				if (text.Contains("System.Private.CoreLib") || text.Contains("True") || text.Contains("False"))
				{
					File.Delete(path);
				}
			}
		}
		catch
		{
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///App.xaml");
			Application.LoadComponent(this, resourceLocator);
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public IXamlType GetXamlType(Type type)
	{
		return _AppProvider.GetXamlType(type);
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public IXamlType GetXamlType(string fullName)
	{
		return _AppProvider.GetXamlType(fullName);
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public XmlnsDefinition[] GetXmlnsDefinitions()
	{
		return _AppProvider.GetXmlnsDefinitions();
	}
}
