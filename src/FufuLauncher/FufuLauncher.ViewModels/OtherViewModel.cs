using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Security.Principal;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;
using FufuLauncher.Activation;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using FufuLauncher.Services;
using FufuLauncher.Views;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml.Controls;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using Windows.Storage.Pickers;
using Windows.System;

namespace FufuLauncher.ViewModels;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Data.INotifyPropertyChanged")]
[WinRTExposedType(typeof(FufuLauncher_Models_FufuCloudUigfUidItemWinRTTypeDetails))]
public class OtherViewModel : ObservableObject
{
	private readonly ILocalSettingsService _localSettingsService;

	private readonly IAutoClickerService _autoClickerService;

	private readonly Microsoft.UI.Dispatching.DispatcherQueue _dispatcherQueue;

	private bool _isInitializing;

	private bool _isReverting;

	[ObservableProperty]
	private bool _isAdditionalProgramEnabled;

	[ObservableProperty]
	private string _additionalProgramPath = string.Empty;

	[ObservableProperty]
	private string _statusMessage = string.Empty;

	[ObservableProperty]
	private bool _isAutoClickerEnabled;

	[ObservableProperty]
	private bool _isMouseLeftClickerEnabled;

	[ObservableProperty]
	private bool _isMouseRightClickerEnabled;

	[ObservableProperty]
	private string _triggerKey = "F";

	[ObservableProperty]
	private string _clickKey = "F";

	[ObservableProperty]
	private string _stopKey = string.Empty;

	[ObservableProperty]
	private bool _isRecordingTriggerKey;

	[ObservableProperty]
	private bool _isRecordingClickKey;

	[ObservableProperty]
	private bool _isRecordingStopKey;

	[ObservableProperty]
	private bool _isApplyButtonEnabled;

	public IRelayCommand OpenBrowserCommand { get; }

	public IAsyncRelayCommand BrowseProgramCommand { get; }

	public IAsyncRelayCommand SaveSettingsCommand { get; }

	public IRelayCommand RecordTriggerKeyCommand { get; }

	public IRelayCommand RecordClickKeyCommand { get; }

	public IRelayCommand RecordStopKeyCommand { get; }

	public IAsyncRelayCommand ApplyProgramPathCommand { get; }

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsAdditionalProgramEnabled
	{
		get
		{
			return _isAdditionalProgramEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isAdditionalProgramEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsAdditionalProgramEnabled);
				_isAdditionalProgramEnabled = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsAdditionalProgramEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string AdditionalProgramPath
	{
		get
		{
			return _additionalProgramPath;
		}
		[MemberNotNull("_additionalProgramPath")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_additionalProgramPath, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AdditionalProgramPath);
				_additionalProgramPath = value;
				OnAdditionalProgramPathChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AdditionalProgramPath);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string StatusMessage
	{
		get
		{
			return _statusMessage;
		}
		[MemberNotNull("_statusMessage")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_statusMessage, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.StatusMessage);
				_statusMessage = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.StatusMessage);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsAutoClickerEnabled
	{
		get
		{
			return _isAutoClickerEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isAutoClickerEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsAutoClickerEnabled);
				_isAutoClickerEnabled = value;
				OnIsAutoClickerEnabledChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsAutoClickerEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsMouseLeftClickerEnabled
	{
		get
		{
			return _isMouseLeftClickerEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isMouseLeftClickerEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsMouseLeftClickerEnabled);
				_isMouseLeftClickerEnabled = value;
				OnIsMouseLeftClickerEnabledChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsMouseLeftClickerEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsMouseRightClickerEnabled
	{
		get
		{
			return _isMouseRightClickerEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isMouseRightClickerEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsMouseRightClickerEnabled);
				_isMouseRightClickerEnabled = value;
				OnIsMouseRightClickerEnabledChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsMouseRightClickerEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string TriggerKey
	{
		get
		{
			return _triggerKey;
		}
		[MemberNotNull("_triggerKey")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_triggerKey, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.TriggerKey);
				_triggerKey = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.TriggerKey);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string ClickKey
	{
		get
		{
			return _clickKey;
		}
		[MemberNotNull("_clickKey")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_clickKey, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ClickKey);
				_clickKey = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ClickKey);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string StopKey
	{
		get
		{
			return _stopKey;
		}
		[MemberNotNull("_stopKey")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_stopKey, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.StopKey);
				_stopKey = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.StopKey);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsRecordingTriggerKey
	{
		get
		{
			return _isRecordingTriggerKey;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isRecordingTriggerKey, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsRecordingTriggerKey);
				_isRecordingTriggerKey = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsRecordingTriggerKey);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsRecordingClickKey
	{
		get
		{
			return _isRecordingClickKey;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isRecordingClickKey, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsRecordingClickKey);
				_isRecordingClickKey = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsRecordingClickKey);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsRecordingStopKey
	{
		get
		{
			return _isRecordingStopKey;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isRecordingStopKey, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsRecordingStopKey);
				_isRecordingStopKey = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsRecordingStopKey);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsApplyButtonEnabled
	{
		get
		{
			return _isApplyButtonEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isApplyButtonEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsApplyButtonEnabled);
				_isApplyButtonEnabled = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsApplyButtonEnabled);
			}
		}
	}

	private async Task ApplyProgramPathAsync()
	{
		_ = 1;
		try
		{
			if (string.IsNullOrWhiteSpace(AdditionalProgramPath))
			{
				StatusMessage = "AdditionalProgram_PathEmpty".GetLocalized();
				return;
			}
			string path = AdditionalProgramPath.Trim('"');
			if (File.Exists(path) && Path.GetExtension(path).Equals(".exe", StringComparison.OrdinalIgnoreCase))
			{
				StatusMessage = "AdditionalProgram_PathApplied".GetLocalized();
				await SaveSettingsAsync();
				Task.Delay(2000).ContinueWith((Task _) => _dispatcherQueue?.TryEnqueue(delegate
				{
					StatusMessage = string.Empty;
				}));
			}
			else
			{
				StatusMessage = "AdditionalProgram_InvalidPathCheckExe".GetLocalized();
				object obj = await _localSettingsService.ReadSettingAsync("AdditionalProgramPath");
				if (obj != null)
				{
					AdditionalProgramPath = obj.ToString().Trim('"');
				}
			}
		}
		catch (Exception ex)
		{
			StatusMessage = string.Format("AdditionalProgram_ApplyFailed_Format".GetLocalized(), ex.Message);
		}
	}

	private async Task BrowseProgramAsync()
	{
		try
		{
			if (!_dispatcherQueue.HasThreadAccess)
			{
				return;
			}
			string text = await FilePickerService.PickOpenFileAsync(null, new(string, string[])[1] { ("Common_ExecutableFiles".GetLocalized(), new string[1] { ".exe" }) }, PickerLocationId.Desktop, async delegate(string msg)
			{
				StatusMessage = msg;
				await ShowErrorAsync(msg);
			});
			if (!string.IsNullOrEmpty(text))
			{
				text = text.Trim('"');
				if (!File.Exists(text))
				{
					await ShowErrorAsync("AdditionalProgram_FileNotFoundOrInaccessible".GetLocalized());
				}
				else
				{
					AdditionalProgramPath = text;
				}
			}
		}
		catch (UnauthorizedAccessException)
		{
			await ShowErrorAsync("AdditionalProgram_PermissionOrOccupied".GetLocalized());
		}
		catch (Exception ex2)
		{
			await ShowErrorAsync(string.Format("AdditionalProgram_SelectFailed_Format".GetLocalized(), ex2.Message));
		}
	}

	private void StartRecordingTriggerKey()
	{
		IsRecordingTriggerKey = true;
		IsRecordingClickKey = false;
		IsRecordingStopKey = false;
	}

	private void StartRecordingClickKey()
	{
		IsRecordingClickKey = true;
		IsRecordingTriggerKey = false;
		IsRecordingStopKey = false;
	}

	private void StartRecordingStopKey()
	{
		IsRecordingStopKey = true;
		IsRecordingTriggerKey = false;
		IsRecordingClickKey = false;
	}

	private async Task HandleAutoClickerEnableRequestAsync()
	{
		if (!(await ShowLatencyWarningDialogAsync()))
		{
			RevertAutoClickerToggle(value: false);
		}
		else if (!IsAdministrator())
		{
			RevertAutoClickerToggle(value: false);
			ShowAdminRequiredDialogAsync();
		}
		else
		{
			_autoClickerService.Mode = GetCurrentMode();
			_autoClickerService.IsEnabled = true;
			SaveSettingsAsync();
		}
	}

	public void UpdateKey(string keyType, VirtualKey key)
	{
		string text = key.ToString();
		switch (keyType)
		{
		case "Trigger":
			TriggerKey = text;
			_autoClickerService.TriggerKey = key;
			break;
		case "Click":
			ClickKey = text;
			_autoClickerService.ClickKey = key;
			break;
		case "Stop":
			StopKey = text;
			_autoClickerService.StopKey = key;
			break;
		}
		IsRecordingTriggerKey = false;
		IsRecordingClickKey = false;
		IsRecordingStopKey = false;
		SaveSettingsAsync();
	}

	private void ApplyClickerModeFromSelection()
	{
		AutoClickerMode currentMode = GetCurrentMode();
		if (currentMode != AutoClickerMode.Keyboard && !HasStopKey())
		{
			StatusMessage = "AutoClicker_SetStopKeyBeforeMouse".GetLocalized();
			RevertMouseClickerToggles();
		}
		else
		{
			_autoClickerService.Mode = currentMode;
			SaveSettingsAsync();
		}
	}

	private AutoClickerMode GetCurrentMode()
	{
		if (IsMouseLeftClickerEnabled)
		{
			return AutoClickerMode.MouseLeft;
		}
		if (IsMouseRightClickerEnabled)
		{
			return AutoClickerMode.MouseRight;
		}
		return AutoClickerMode.Keyboard;
	}

	private bool IsMouseModeEnabled()
	{
		if (!IsMouseLeftClickerEnabled)
		{
			return IsMouseRightClickerEnabled;
		}
		return true;
	}

	private bool HasStopKey()
	{
		if (!string.IsNullOrWhiteSpace(StopKey) && Enum.TryParse<VirtualKey>(StopKey, out var result))
		{
			return result != VirtualKey.None;
		}
		return false;
	}

	private void RevertAutoClickerToggle(bool value)
	{
		_isReverting = true;
		_dispatcherQueue.TryEnqueue(delegate
		{
			IsAutoClickerEnabled = value;
			_isReverting = false;
		});
	}

	private void RevertMouseClickerToggles()
	{
		_isReverting = true;
		IsMouseLeftClickerEnabled = false;
		IsMouseRightClickerEnabled = false;
		_autoClickerService.Mode = AutoClickerMode.Keyboard;
		_isReverting = false;
		SaveSettingsAsync();
	}

	private void AutoClickerService_IsEnabledChanged(object sender, bool value)
	{
		if (_isInitializing || _isReverting)
		{
			return;
		}
		_dispatcherQueue.TryEnqueue(delegate
		{
			if (IsAutoClickerEnabled != value)
			{
				_isReverting = true;
				IsAutoClickerEnabled = value;
				_isReverting = false;
				if (!value)
				{
					StatusMessage = "AutoClicker_StoppedByHotkey".GetLocalized();
				}
			}
		});
	}

	private void OpenBrowserWindow()
	{
		try
		{
			if (_dispatcherQueue.HasThreadAccess)
			{
				new BrowserWindow().Activate();
				return;
			}
			_dispatcherQueue.TryEnqueue(delegate
			{
				new BrowserWindow().Activate();
			});
		}
		catch (Exception ex)
		{
			StatusMessage = string.Format("Other_OpenBrowserFailed_Format".GetLocalized(), ex.Message);
		}
	}

	public OtherViewModel(ILocalSettingsService localSettingsService, IAutoClickerService autoClickerService)
	{
		_localSettingsService = localSettingsService;
		_autoClickerService = autoClickerService;
		_dispatcherQueue = App.MainWindow.DispatcherQueue;
		BrowseProgramCommand = new AsyncRelayCommand(BrowseProgramAsync);
		SaveSettingsCommand = new AsyncRelayCommand(SaveSettingsAsync);
		RecordTriggerKeyCommand = new RelayCommand(StartRecordingTriggerKey);
		RecordClickKeyCommand = new RelayCommand(StartRecordingClickKey);
		RecordStopKeyCommand = new RelayCommand(StartRecordingStopKey);
		ApplyProgramPathCommand = new AsyncRelayCommand(ApplyProgramPathAsync);
		OpenBrowserCommand = new RelayCommand(OpenBrowserWindow);
		_autoClickerService.IsEnabledChanged += AutoClickerService_IsEnabledChanged;
		LoadSettings();
	}

	private bool IsAdministrator()
	{
		using WindowsIdentity ntIdentity = WindowsIdentity.GetCurrent();
		return new WindowsPrincipal(ntIdentity).IsInRole(WindowsBuiltInRole.Administrator);
	}

	private async Task ShowAdminRequiredDialogAsync()
	{
		try
		{
			await _dispatcherQueue.EnqueueAsync(async delegate
			{
				await new ContentDialog
				{
					Title = "AutoClicker_AdminRequiredTitle".GetLocalized(),
					Content = "AutoClicker_AdminRequiredMessage".GetLocalized(),
					CloseButtonText = "Common_GotIt".GetLocalized(),
					XamlRoot = App.MainWindow.Content.XamlRoot
				}.ShowAsync();
			});
		}
		catch (Exception)
		{
			StatusMessage = "AutoClicker_MissingAdminError".GetLocalized();
		}
	}

	private async Task ShowErrorAsync(string message)
	{
		try
		{
			await _dispatcherQueue.EnqueueAsync(async delegate
			{
				await new ContentDialog
				{
					Title = "Common_OperationFailed".GetLocalized(),
					Content = message,
					CloseButtonText = "Common_Confirm".GetLocalized(),
					XamlRoot = App.MainWindow.Content.XamlRoot
				}.ShowAsync();
			});
		}
		catch (Exception)
		{
			StatusMessage = string.Format("Common_Error_Format".GetLocalized(), message);
		}
	}

	private async Task<bool> ShowLatencyWarningDialogAsync()
	{
		bool result = false;
		try
		{
			await _dispatcherQueue.EnqueueAsync(async delegate
			{
				result = await new ContentDialog
				{
					Title = "Common_RiskWarning".GetLocalized(),
					Content = "AutoClicker_SecurityWarningMessage".GetLocalized(),
					PrimaryButtonText = "AutoClicker_ConfirmEnable".GetLocalized(),
					CloseButtonText = "Common_Cancel".GetLocalized(),
					DefaultButton = ContentDialogButton.Close,
					XamlRoot = App.MainWindow.Content.XamlRoot
				}.ShowAsync() == ContentDialogResult.Primary;
			});
		}
		catch (Exception)
		{
		}
		return result;
	}

	private void LoadSettings()
	{
		try
		{
			object result = _localSettingsService.ReadSettingAsync("AdditionalProgramEnabled").Result;
			object result2 = _localSettingsService.ReadSettingAsync("AdditionalProgramPath").Result;
			IsAdditionalProgramEnabled = result != null && Convert.ToBoolean(result);
			AdditionalProgramPath = result2?.ToString()?.Trim('"') ?? string.Empty;
			object result3 = _localSettingsService.ReadSettingAsync("AutoClickerEnabled").Result;
			object result4 = _localSettingsService.ReadSettingAsync("AutoClickerTriggerKey").Result;
			object result5 = _localSettingsService.ReadSettingAsync("AutoClickerClickKey").Result;
			object result6 = _localSettingsService.ReadSettingAsync("AutoClickerStopKey").Result;
			object? result7 = _localSettingsService.ReadSettingAsync("AutoClickerMode").Result;
			_isInitializing = true;
			TriggerKey = result4?.ToString()?.Trim('"') ?? "F";
			ClickKey = result5?.ToString()?.Trim('"') ?? "F";
			StopKey = result6?.ToString()?.Trim('"') ?? string.Empty;
			if (!Enum.TryParse<AutoClickerMode>(result7?.ToString()?.Trim('"') ?? AutoClickerMode.Keyboard.ToString(), out var result8))
			{
				result8 = AutoClickerMode.Keyboard;
			}
			IsMouseLeftClickerEnabled = result8 == AutoClickerMode.MouseLeft;
			IsMouseRightClickerEnabled = result8 == AutoClickerMode.MouseRight;
			IsAutoClickerEnabled = result3 != null && Convert.ToBoolean(result3);
			if (Enum.TryParse<VirtualKey>(TriggerKey, out var result9))
			{
				_autoClickerService.TriggerKey = result9;
			}
			if (Enum.TryParse<VirtualKey>(ClickKey, out var result10))
			{
				_autoClickerService.ClickKey = result10;
			}
			if (!string.IsNullOrWhiteSpace(StopKey) && Enum.TryParse<VirtualKey>(StopKey, out var result11))
			{
				_autoClickerService.StopKey = result11;
			}
			else
			{
				_autoClickerService.StopKey = VirtualKey.None;
			}
			_autoClickerService.Mode = result8;
			_isInitializing = false;
			if (IsMouseModeEnabled() && !HasStopKey())
			{
				IsAutoClickerEnabled = false;
				IsMouseLeftClickerEnabled = false;
				IsMouseRightClickerEnabled = false;
				_autoClickerService.Mode = AutoClickerMode.Keyboard;
				StatusMessage = "AutoClicker_MouseRequiresStopKey".GetLocalized();
				SaveSettingsAsync();
			}
			else
			{
				_autoClickerService.IsEnabled = IsAutoClickerEnabled;
			}
		}
		catch (Exception)
		{
			_isInitializing = false;
		}
	}

	private async Task SaveSettingsAsync()
	{
		_ = 6;
		try
		{
			string cleanPath = AdditionalProgramPath.Trim('"');
			await _localSettingsService.SaveSettingAsync("AdditionalProgramEnabled", IsAdditionalProgramEnabled);
			await _localSettingsService.SaveSettingAsync("AdditionalProgramPath", cleanPath);
			await _localSettingsService.SaveSettingAsync("AutoClickerEnabled", IsAutoClickerEnabled);
			await _localSettingsService.SaveSettingAsync("AutoClickerTriggerKey", TriggerKey);
			await _localSettingsService.SaveSettingAsync("AutoClickerClickKey", ClickKey);
			await _localSettingsService.SaveSettingAsync("AutoClickerStopKey", StopKey);
			await _localSettingsService.SaveSettingAsync("AutoClickerMode", GetCurrentMode().ToString());
			Task.Delay(2000).ContinueWith((Task _) => _dispatcherQueue?.TryEnqueue(delegate
			{
				StatusMessage = string.Empty;
			}));
			AdditionalProgramPath = cleanPath;
		}
		catch (Exception ex)
		{
			StatusMessage = string.Format("Common_SaveFailed_Format".GetLocalized(), ex.Message);
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnAdditionalProgramPathChanged(string value)
	{
		IsApplyButtonEnabled = !string.IsNullOrWhiteSpace(value);
		if (!string.IsNullOrWhiteSpace(value))
		{
			string path = value.Trim('"');
			if (File.Exists(path) && Path.GetExtension(path).Equals(".exe", StringComparison.OrdinalIgnoreCase))
			{
				StatusMessage = "AdditionalProgram_PathValid".GetLocalized();
			}
			else
			{
				StatusMessage = "AdditionalProgram_ExeNotFoundOrInvalid".GetLocalized();
			}
		}
		else
		{
			StatusMessage = string.Empty;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsAutoClickerEnabledChanged(bool value)
	{
		if (_isInitializing || _isReverting)
		{
			return;
		}
		if (value)
		{
			if (IsMouseModeEnabled() && !HasStopKey())
			{
				StatusMessage = "AutoClicker_SetStopKeyBeforeMouse".GetLocalized();
				RevertAutoClickerToggle(value: false);
				RevertMouseClickerToggles();
			}
			else
			{
				HandleAutoClickerEnableRequestAsync();
			}
		}
		else
		{
			_autoClickerService.IsEnabled = false;
			SaveSettingsAsync();
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsMouseLeftClickerEnabledChanged(bool value)
	{
		if (!_isInitializing && !_isReverting)
		{
			if (value)
			{
				_isReverting = true;
				IsMouseRightClickerEnabled = false;
				_isReverting = false;
			}
			ApplyClickerModeFromSelection();
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsMouseRightClickerEnabledChanged(bool value)
	{
		if (!_isInitializing && !_isReverting)
		{
			if (value)
			{
				_isReverting = true;
				IsMouseLeftClickerEnabled = false;
				_isReverting = false;
			}
			ApplyClickerModeFromSelection();
		}
	}
}
