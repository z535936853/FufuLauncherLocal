using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using FufuLauncher.Messages;
using FufuLauncher.Models;
using FufuLauncher.Services;
using FufuLauncher.Services.AuthTicket;
using Microsoft.UI.Dispatching;
using WinRT;
using WinRT.FufuLauncherVtableClasses;

namespace FufuLauncher.ViewModels;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Data.INotifyPropertyChanged")]
[WinRTExposedType(typeof(FufuLauncher_Models_FufuCloudUigfUidItemWinRTTypeDetails))]
public class LaunchConfigurationViewModel : ObservableObject
{
	public record MonitorItem(string DisplayName, int Index);

	public record PostLaunchBehaviorItem(string DisplayName, PostLaunchBehavior Value);

	public record InjectionModuleItem(string DisplayName, string Id);

	private readonly ILocalSettingsService _localSettingsService;

	private readonly IGameLauncherService _gameLauncherService;

	private readonly AccountManager _accountManager;

	private readonly IAuthTicketService _authTicketService;

	private readonly DispatcherQueue _dispatcherQueue;

	private bool _isInitializing = true;

	private bool _isLoadingLaunchParams;

	private Task? _loadTask;

	[ObservableProperty]
	private bool _isCustomLaunchParametersEnabled;

	[ObservableProperty]
	private string _customLaunchParameters = "";

	[ObservableProperty]
	private WindowModeType _launchArgsWindowMode;

	[ObservableProperty]
	private string _launchArgsWidth = "";

	[ObservableProperty]
	private string _launchArgsHeight = "";

	[ObservableProperty]
	private string _customGameExeName = "";

	[ObservableProperty]
	private ObservableCollection<MonitorItem> _availableMonitors = new ObservableCollection<MonitorItem>();

	[ObservableProperty]
	private MonitorItem? _selectedMonitor;

	[ObservableProperty]
	private int _launchArgsMonitorIndex;

	[ObservableProperty]
	private PostLaunchBehavior _postLaunchBehavior;

	[ObservableProperty]
	private PostLaunchBehaviorItem? _selectedPostLaunchBehaviorItem;

	[ObservableProperty]
	private InjectionModuleItem? _selectedInjectionModule;

	[ObservableProperty]
	private bool _isPluginConflictCheckEnabled = true;

	[ObservableProperty]
	private bool _isPluginConflictMainDllOnly = true;

	[ObservableProperty]
	private bool _isUsingHoyolabAccount;

	[ObservableProperty]
	private bool _isRedeemCodeNotificationEnabled = true;

	[ObservableProperty]
	private bool _isReady;

	public List<PostLaunchBehaviorItem> PostLaunchBehaviorItems { get; } = new List<PostLaunchBehaviorItem>
	{
		new PostLaunchBehaviorItem("LaunchConfig_PostLaunch_None".GetLocalized(), PostLaunchBehavior.None),
		new PostLaunchBehaviorItem("LaunchConfig_PostLaunch_MinimizeToTray".GetLocalized(), PostLaunchBehavior.MinimizeToTray),
		new PostLaunchBehaviorItem("LaunchConfig_PostLaunch_Exit".GetLocalized(), PostLaunchBehavior.Exit)
	};

	public List<InjectionModuleItem> InjectionModules { get; } = new List<InjectionModuleItem>
	{
		new InjectionModuleItem("InjectionBuiltIn".GetLocalized(), "DLL"),
		new InjectionModuleItem("InjectionStandalone".GetLocalized(), "EXE")
	};

	public IRelayCommand<string> SetResolutionPresetCommand { get; }

	public IAsyncRelayCommand ResetGameExeNameCommand { get; }

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsCustomLaunchParametersEnabled
	{
		get
		{
			return _isCustomLaunchParametersEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isCustomLaunchParametersEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsCustomLaunchParametersEnabled);
				_isCustomLaunchParametersEnabled = value;
				OnIsCustomLaunchParametersEnabledChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsCustomLaunchParametersEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string CustomLaunchParameters
	{
		get
		{
			return _customLaunchParameters;
		}
		[MemberNotNull("_customLaunchParameters")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_customLaunchParameters, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CustomLaunchParameters);
				_customLaunchParameters = value;
				OnCustomLaunchParametersChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CustomLaunchParameters);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public WindowModeType LaunchArgsWindowMode
	{
		get
		{
			return _launchArgsWindowMode;
		}
		set
		{
			if (!EqualityComparer<WindowModeType>.Default.Equals(_launchArgsWindowMode, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.LaunchArgsWindowMode);
				_launchArgsWindowMode = value;
				OnLaunchArgsWindowModeChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.LaunchArgsWindowMode);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string LaunchArgsWidth
	{
		get
		{
			return _launchArgsWidth;
		}
		[MemberNotNull("_launchArgsWidth")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_launchArgsWidth, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.LaunchArgsWidth);
				_launchArgsWidth = value;
				OnLaunchArgsWidthChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.LaunchArgsWidth);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string LaunchArgsHeight
	{
		get
		{
			return _launchArgsHeight;
		}
		[MemberNotNull("_launchArgsHeight")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_launchArgsHeight, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.LaunchArgsHeight);
				_launchArgsHeight = value;
				OnLaunchArgsHeightChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.LaunchArgsHeight);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string CustomGameExeName
	{
		get
		{
			return _customGameExeName;
		}
		[MemberNotNull("_customGameExeName")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_customGameExeName, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CustomGameExeName);
				_customGameExeName = value;
				OnCustomGameExeNameChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CustomGameExeName);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public ObservableCollection<MonitorItem> AvailableMonitors
	{
		get
		{
			return _availableMonitors;
		}
		[MemberNotNull("_availableMonitors")]
		set
		{
			if (!EqualityComparer<ObservableCollection<MonitorItem>>.Default.Equals(_availableMonitors, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AvailableMonitors);
				_availableMonitors = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AvailableMonitors);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public MonitorItem? SelectedMonitor
	{
		get
		{
			return _selectedMonitor;
		}
		set
		{
			if (!EqualityComparer<MonitorItem>.Default.Equals(_selectedMonitor, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SelectedMonitor);
				_selectedMonitor = value;
				OnSelectedMonitorChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SelectedMonitor);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public int LaunchArgsMonitorIndex
	{
		get
		{
			return _launchArgsMonitorIndex;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(_launchArgsMonitorIndex, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.LaunchArgsMonitorIndex);
				_launchArgsMonitorIndex = value;
				OnLaunchArgsMonitorIndexChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.LaunchArgsMonitorIndex);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public PostLaunchBehavior PostLaunchBehavior
	{
		get
		{
			return _postLaunchBehavior;
		}
		set
		{
			if (!EqualityComparer<PostLaunchBehavior>.Default.Equals(_postLaunchBehavior, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.PostLaunchBehavior);
				_postLaunchBehavior = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.PostLaunchBehavior);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public PostLaunchBehaviorItem? SelectedPostLaunchBehaviorItem
	{
		get
		{
			return _selectedPostLaunchBehaviorItem;
		}
		set
		{
			if (!EqualityComparer<PostLaunchBehaviorItem>.Default.Equals(_selectedPostLaunchBehaviorItem, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SelectedPostLaunchBehaviorItem);
				_selectedPostLaunchBehaviorItem = value;
				OnSelectedPostLaunchBehaviorItemChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SelectedPostLaunchBehaviorItem);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public InjectionModuleItem? SelectedInjectionModule
	{
		get
		{
			return _selectedInjectionModule;
		}
		set
		{
			if (!EqualityComparer<InjectionModuleItem>.Default.Equals(_selectedInjectionModule, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SelectedInjectionModule);
				_selectedInjectionModule = value;
				OnSelectedInjectionModuleChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SelectedInjectionModule);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsPluginConflictCheckEnabled
	{
		get
		{
			return _isPluginConflictCheckEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isPluginConflictCheckEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsPluginConflictCheckEnabled);
				_isPluginConflictCheckEnabled = value;
				OnIsPluginConflictCheckEnabledChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsPluginConflictCheckEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsPluginConflictMainDllOnly
	{
		get
		{
			return _isPluginConflictMainDllOnly;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isPluginConflictMainDllOnly, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsPluginConflictMainDllOnly);
				_isPluginConflictMainDllOnly = value;
				OnIsPluginConflictMainDllOnlyChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsPluginConflictMainDllOnly);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsUsingHoyolabAccount
	{
		get
		{
			return _isUsingHoyolabAccount;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isUsingHoyolabAccount, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsUsingHoyolabAccount);
				_isUsingHoyolabAccount = value;
				OnIsUsingHoyolabAccountChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsUsingHoyolabAccount);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsRedeemCodeNotificationEnabled
	{
		get
		{
			return _isRedeemCodeNotificationEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isRedeemCodeNotificationEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsRedeemCodeNotificationEnabled);
				_isRedeemCodeNotificationEnabled = value;
				OnIsRedeemCodeNotificationEnabledChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsRedeemCodeNotificationEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsReady
	{
		get
		{
			return _isReady;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isReady, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsReady);
				_isReady = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsReady);
			}
		}
	}

	public LaunchConfigurationViewModel(ILocalSettingsService localSettingsService, IGameLauncherService gameLauncherService, AccountManager accountManager, IAuthTicketService authTicketService)
	{
		_localSettingsService = localSettingsService;
		_gameLauncherService = gameLauncherService;
		_accountManager = accountManager;
		_authTicketService = authTicketService;
		_dispatcherQueue = App.MainWindow.DispatcherQueue;
		ResetGameExeNameCommand = new AsyncRelayCommand(ResetGameExeNameAsync);
		SetResolutionPresetCommand = new RelayCommand<string>(delegate(string? value)
		{
			string[] array = value?.Split(' ');
			if (array != null && array.Length == 2)
			{
				LaunchArgsWidth = array[0];
				LaunchArgsHeight = array[1];
			}
		});
	}

	public Task LoadAsync()
	{
		Task loadTask = _loadTask;
		if (loadTask != null && !loadTask.IsCompleted)
		{
			return _loadTask;
		}
		return _loadTask = LoadCoreAsync();
	}

	private async Task LoadCoreAsync()
	{
		IsReady = false;
		_isInitializing = true;
		_isLoadingLaunchParams = true;
		try
		{
			object obj = await _localSettingsService.ReadSettingAsync("IsCustomLaunchParametersEnabled");
			IsCustomLaunchParametersEnabled = obj != null && Convert.ToBoolean(obj);
			object obj2 = await _localSettingsService.ReadSettingAsync("CustomLaunchParameters");
			InitializeDefaultResolution();
			CustomLaunchParameters = obj2?.ToString() ?? "";
			LaunchArgsWindowMode = WindowModeType.Normal;
			LaunchArgsMonitorIndex = 0;
			ParseLaunchParameters(CustomLaunchParameters);
			CustomGameExeName = (await _localSettingsService.ReadSettingAsync("CustomGameExeName"))?.ToString() ?? "";
			PostLaunchBehavior = ((Enum.TryParse<PostLaunchBehavior>((await _localSettingsService.ReadSettingAsync("PostLaunchBehavior"))?.ToString(), out var parsed) && PostLaunchBehaviorItems.Any((PostLaunchBehaviorItem item) => item.Value == parsed)) ? parsed : PostLaunchBehavior.None);
			SelectedPostLaunchBehaviorItem = PostLaunchBehaviorItems.First((PostLaunchBehaviorItem item) => item.Value == PostLaunchBehavior);
			object module = await _localSettingsService.ReadSettingAsync("InjectionModule");
			SelectedInjectionModule = InjectionModules.FirstOrDefault((InjectionModuleItem item) => item.Id == module?.ToString()) ?? InjectionModules[0];
			object obj3 = await _localSettingsService.ReadSettingAsync("UsingHoyolabAccount");
			IsUsingHoyolabAccount = obj3 != null && Convert.ToBoolean(obj3);
			object obj4 = await _localSettingsService.ReadSettingAsync("IsRedeemCodeNotificationEnabled");
			IsRedeemCodeNotificationEnabled = obj4 == null || Convert.ToBoolean(obj4);
			object obj5 = await _localSettingsService.ReadSettingAsync("PluginConflictCheckEnabled");
			IsPluginConflictCheckEnabled = obj5 == null || Convert.ToBoolean(obj5);
			object obj6 = await _localSettingsService.ReadSettingAsync("PluginConflictMainDllOnly");
			IsPluginConflictMainDllOnly = obj6 == null || Convert.ToBoolean(obj6);
			LoadMonitors();
			IsReady = true;
		}
		finally
		{
			_isLoadingLaunchParams = false;
			_isInitializing = false;
		}
	}

	private async Task ValidateAndEnableHoyolabAccountAsync()
	{
		_ = 2;
		try
		{
			string activeId = _accountManager.ActiveAccountId;
			if (string.IsNullOrEmpty(activeId))
			{
				_dispatcherQueue.TryEnqueue(delegate
				{
					IsUsingHoyolabAccount = false;
					WeakReferenceMessenger.Default.Send(new NotificationMessage("HoyolabAccount_NoLoggedIn_Title".GetLocalized(), "HoyolabAccount_NoLoggedIn_Message".GetLocalized(), NotificationType.Warning));
				});
				return;
			}
			Dictionary<string, string> dictionary = await _accountManager.LoadCookiesAsync(activeId);
			if (dictionary == null || !dictionary.ContainsKey("stoken") || string.IsNullOrEmpty(dictionary["stoken"]))
			{
				_dispatcherQueue.TryEnqueue(delegate
				{
					IsUsingHoyolabAccount = false;
					WeakReferenceMessenger.Default.Send(new NotificationMessage("HoyolabAccount_LoginExpired_Title".GetLocalized(), "HoyolabAccount_LoginExpired_Message".GetLocalized(), NotificationType.Warning));
				});
			}
			else if (!_gameLauncherService.IsGamePathSelected())
			{
				_dispatcherQueue.TryEnqueue(delegate
				{
					IsUsingHoyolabAccount = false;
					WeakReferenceMessenger.Default.Send(new NotificationMessage("HoyolabAccount_NoGamePath_Title".GetLocalized(), "HoyolabAccount_NoGamePath_Message".GetLocalized(), NotificationType.Warning));
				});
			}
			else if ((await _authTicketService.CreateAuthTicketAsync(activeId)).Success)
			{
				await _localSettingsService.SaveSettingAsync("UsingHoyolabAccount", value: true);
				_dispatcherQueue.TryEnqueue(delegate
				{
					WeakReferenceMessenger.Default.Send(new NotificationMessage("HoyolabAccount_Enabled_Title".GetLocalized(), "HoyolabAccount_Enabled_Message".GetLocalized(), NotificationType.Success));
				});
			}
			else
			{
				_dispatcherQueue.TryEnqueue(delegate
				{
					IsUsingHoyolabAccount = false;
					WeakReferenceMessenger.Default.Send(new NotificationMessage("HoyolabAccount_EnableFailed_Title".GetLocalized(), "HoyolabAccount_EnableFailed_Message".GetLocalized(), NotificationType.Error));
				});
			}
		}
		catch (Exception)
		{
			_dispatcherQueue.TryEnqueue(delegate
			{
				IsUsingHoyolabAccount = false;
				WeakReferenceMessenger.Default.Send(new NotificationMessage("HoyolabAccount_TempUnavailable_Title".GetLocalized(), "HoyolabAccount_TempUnavailable_Message".GetLocalized(), NotificationType.Error));
			});
		}
	}

	private void LoadMonitors()
	{
		AvailableMonitors.Clear();
		AvailableMonitors.Add(new MonitorItem("LaunchConfig_Monitor_Default".GetLocalized(), 0));
		string localized = "MonitorPrimaryTag".GetLocalized();
		foreach (MonitorHelper.GameMonitor item in MonitorHelper.GetAll())
		{
			string text = (item.IsPrimary ? (" · " + localized) : "");
			AvailableMonitors.Add(new MonitorItem(string.Format("LaunchConfig_Monitor_Format".GetLocalized(), item.Index, text, item.Width, item.Height), item.Index));
		}
		SelectedMonitor = AvailableMonitors.FirstOrDefault((MonitorItem m) => m.Index == LaunchArgsMonitorIndex) ?? AvailableMonitors.FirstOrDefault();
	}

	private void InitializeDefaultResolution()
	{
		LaunchArgsWidth = "";
		LaunchArgsHeight = "";
	}

	private async Task ResetGameExeNameAsync()
	{
		CustomGameExeName = string.Empty;
		await _localSettingsService.SaveSettingAsync<string>("CustomGameExeName", null);
	}

	private void ParseLaunchParameters(string args)
	{
		if (string.IsNullOrWhiteSpace(args))
		{
			return;
		}
		try
		{
			if (args.Contains("-popupwindow"))
			{
				LaunchArgsWindowMode = WindowModeType.Popup;
			}
			else if (Regex.IsMatch(args, "-screen-fullscreen\\s+1\\b") || (Regex.IsMatch(args, "-screen-fullscreen\\b") && !Regex.IsMatch(args, "-screen-fullscreen\\s+0\\b")) || Regex.IsMatch(args, "\\b-fullscreen\\b"))
			{
				LaunchArgsWindowMode = WindowModeType.FullScreen;
			}
			else
			{
				LaunchArgsWindowMode = WindowModeType.Normal;
			}
			Match match = Regex.Match(args, "-monitor\\s+(\\d+)");
			if (match.Success && int.TryParse(match.Groups[1].Value, out var result))
			{
				LaunchArgsMonitorIndex = result;
			}
			else
			{
				LaunchArgsMonitorIndex = 0;
			}
			string[] array = args.Split(' ');
			for (int i = 0; i < array.Length - 1; i++)
			{
				if (array[i] == "-screen-width")
				{
					LaunchArgsWidth = array[i + 1];
				}
				if (array[i] == "-screen-height")
				{
					LaunchArgsHeight = array[i + 1];
				}
			}
		}
		catch
		{
		}
	}

	private void ApplyPresetsToText()
	{
		if (!_isLoadingLaunchParams)
		{
			StringBuilder stringBuilder = new StringBuilder(Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(CustomLaunchParameters ?? "", "-screen-width\\s+\\S+", ""), "-screen-height\\s+\\S+", ""), "-popupwindow", ""), "-screen-fullscreen\\s+\\S+", ""), "\\b-screen-fullscreen\\b", ""), "\\b-fullscreen\\b", ""), "-monitor\\s+\\d+", ""));
			if (!string.IsNullOrWhiteSpace(LaunchArgsWidth) && !string.IsNullOrWhiteSpace(LaunchArgsHeight))
			{
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder3 = stringBuilder2;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(31, 2, stringBuilder2);
				handler.AppendLiteral(" -screen-width ");
				handler.AppendFormatted(LaunchArgsWidth);
				handler.AppendLiteral(" -screen-height ");
				handler.AppendFormatted(LaunchArgsHeight);
				stringBuilder3.Append(ref handler);
			}
			if (LaunchArgsWindowMode == WindowModeType.Popup)
			{
				stringBuilder.Append(" -popupwindow");
			}
			else if (LaunchArgsWindowMode == WindowModeType.FullScreen)
			{
				stringBuilder.Append(" -screen-fullscreen 1");
			}
			if (LaunchArgsMonitorIndex > 0)
			{
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder4 = stringBuilder2;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(10, 1, stringBuilder2);
				handler.AppendLiteral(" -monitor ");
				handler.AppendFormatted(LaunchArgsMonitorIndex);
				stringBuilder4.Append(ref handler);
			}
			string text = Regex.Replace(stringBuilder.ToString(), "\\s+", " ").Trim();
			if (CustomLaunchParameters != text)
			{
				CustomLaunchParameters = text;
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsCustomLaunchParametersEnabledChanged(bool value)
	{
		if (!_isInitializing)
		{
			_localSettingsService.SaveSettingAsync("IsCustomLaunchParametersEnabled", value);
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnCustomLaunchParametersChanged(string value)
	{
		if (!_isInitializing)
		{
			_localSettingsService.SaveSettingAsync("CustomLaunchParameters", value);
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnLaunchArgsWindowModeChanged(WindowModeType value)
	{
		ApplyPresetsToText();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnLaunchArgsWidthChanged(string value)
	{
		ApplyPresetsToText();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnLaunchArgsHeightChanged(string value)
	{
		ApplyPresetsToText();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnCustomGameExeNameChanged(string value)
	{
		if (!_isInitializing)
		{
			_localSettingsService.SaveSettingAsync("CustomGameExeName", value);
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnSelectedMonitorChanged(MonitorItem? value)
	{
		if (value != null && LaunchArgsMonitorIndex != value.Index)
		{
			LaunchArgsMonitorIndex = value.Index;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnLaunchArgsMonitorIndexChanged(int value)
	{
		ApplyPresetsToText();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnSelectedPostLaunchBehaviorItemChanged(PostLaunchBehaviorItem? value)
	{
		if (!(value == null))
		{
			_postLaunchBehavior = value.Value;
			if (!_isInitializing)
			{
				_localSettingsService.SaveSettingAsync("PostLaunchBehavior", value.Value.ToString());
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnSelectedInjectionModuleChanged(InjectionModuleItem? value)
	{
		if (!_isInitializing && !(value == null))
		{
			_localSettingsService.SaveSettingAsync("InjectionModule", value.Id);
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsPluginConflictCheckEnabledChanged(bool value)
	{
		if (!_isInitializing)
		{
			_localSettingsService.SaveSettingAsync("PluginConflictCheckEnabled", value);
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsPluginConflictMainDllOnlyChanged(bool value)
	{
		if (!_isInitializing)
		{
			_localSettingsService.SaveSettingAsync("PluginConflictMainDllOnly", value);
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsUsingHoyolabAccountChanged(bool value)
	{
		if (!_isInitializing)
		{
			if (value)
			{
				ValidateAndEnableHoyolabAccountAsync();
			}
			else
			{
				_localSettingsService.SaveSettingAsync("UsingHoyolabAccount", value: false);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsRedeemCodeNotificationEnabledChanged(bool value)
	{
		if (!_isInitializing)
		{
			_localSettingsService.SaveSettingAsync("IsRedeemCodeNotificationEnabled", value);
		}
	}
}
