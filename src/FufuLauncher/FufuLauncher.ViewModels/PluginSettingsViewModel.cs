using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Messaging;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using FufuLauncher.Messages;
using FufuLauncher.Services;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using WinRT;
using WinRT.FufuLauncherVtableClasses;

namespace FufuLauncher.ViewModels;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Data.INotifyPropertyChanged")]
[WinRTExposedType(typeof(FufuLauncher_Models_FufuCloudUigfUidItemWinRTTypeDetails))]
public class PluginSettingsViewModel : ObservableObject
{
	private sealed record SettingTranslationRequest(PluginSettingItem Item, string RawName, string FallbackName);

	private sealed record ConfigurationPreferences(bool UseKeyListInput, bool AutoCreatePresets, bool DeveloperFeatures, Dictionary<string, List<string>> PinnedSections, Dictionary<string, List<string>> ConfirmedSettingDisables);

	private sealed record ConfigurationLoadRequest(IniFile IniFile, string IniPath, string DllPath, string PresetsDirectory, int PluginIndex, bool LightweightMode, bool DeveloperFeatures, bool AutoCreatePresets);

	private sealed record ConfigurationSetting(string Section, string RawName, string FallbackName, string Type, string Value, string Help);

	private sealed record ConfigurationLoadSnapshot(bool Exists, string Name, string Description, string? RawDescription, string Developer, string LastModified, IReadOnlyList<ConfigurationSetting> Settings, PresetLoadResult? PresetState);

	private sealed record PresetLoadResult(string Directory, IReadOnlyList<PresetModel> Presets, PresetModel CurrentPreset, IReadOnlyList<NotificationMessage> Notifications);

	private static bool _isHwidAuthorized = false;

	private static bool _hasCheckedHwid = false;

	private int _contentTranslationVersion;

	private string _iniPath;

	private string _pluginDir;

	private string _presetsDir;

	private string _dllPath;

	private IniFile _iniFile;

	private bool _useKeyListInput = true;

	private readonly LightweightPluginService _lightweightPlugin;

	[ObservableProperty]
	[NotifyPropertyChangedFor("IsDownloadSupported")]
	[NotifyPropertyChangedFor("ModeTabVisibility")]
	[NotifyPropertyChangedFor("SelectedPluginComboLabel")]
	private int selectedPluginIndex;

	[ObservableProperty]
	private string pluginName;

	[ObservableProperty]
	private string pluginDescription;

	[ObservableProperty]
	private string pluginDeveloper;

	[ObservableProperty]
	private string lastModifiedDate;

	[ObservableProperty]
	private ObservableCollection<PresetModel> availablePresets = new ObservableCollection<PresetModel>();

	[ObservableProperty]
	private PresetModel currentPreset;

	private bool _isAutoCreatePresetEnabled;

	private const string PinnedSettingsKey = "PluginSettingPinnedItems";

	private readonly List<string> _settingOrder = new List<string>();

	private readonly Dictionary<string, int> _settingOrderIndexes = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

	private Dictionary<string, List<string>> _pinnedSections = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);

	private bool _isDevFeaturesEnabled;

	private const string ConfirmedSettingDisablesKey = "PluginSettingDisableConfirmed";

	private Dictionary<string, List<string>> _confirmedSettingDisables = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);

	private const int ConfigurationBatchSize = 8;

	private readonly bool _deferConfigurationLoading;

	private readonly DispatcherQueue? _configurationDispatcher = DispatcherQueue.GetForCurrentThread();

	private CancellationTokenSource? _configurationCancellation;

	private Task<ConfigurationPreferences>? _configurationPreferences;

	private bool _presentationActive;

	private bool _preferencesApplied;

	[ObservableProperty]
	[NotifyPropertyChangedFor("ConfigurationLoadingVisibility")]
	[NotifyPropertyChangedFor("CanUseConfigurationFunctions")]
	[NotifyPropertyChangedFor("ConfigurationLoadingText")]
	private bool isLoadingConfiguration;

	[ObservableProperty]
	[NotifyPropertyChangedFor("IsSettingsInteractable")]
	[NotifyPropertyChangedFor("CanUseConfigurationFunctions")]
	private bool isConfigurationReady;

	[ObservableProperty]
	[NotifyPropertyChangedFor("CanUseConfigurationFunctions")]
	private bool areConfigurationPreferencesReady;

	[ObservableProperty]
	[NotifyPropertyChangedFor("ConfigurationLoadingText")]
	private int loadedSettingCount;

	[ObservableProperty]
	[NotifyPropertyChangedFor("ConfigurationLoadingText")]
	private int totalSettingCount;

	[ObservableProperty]
	private string configurationLoadError = string.Empty;

	[ObservableProperty]
	private bool hasConfigurationLoadError;

	[ObservableProperty]
	private string configurationFileLockProcesses = string.Empty;

	[ObservableProperty]
	private bool hasConfigurationFileLockProcesses;

	private bool _isMainPluginEnabled;

	private bool _mainPluginVersionBlocked;

	private string _mainPluginVersionBlockMessage = string.Empty;

	private bool _fpsPluginVersionBlocked;

	private string _fpsPluginVersionBlockMessage = string.Empty;

	private bool _isFpsPluginEnabled;

	private static readonly SemaphoreSlim ConfigurationPreparationGate = new SemaphoreSlim(1, 1);

	public bool IsDownloadSupported
	{
		get
		{
			if (SelectedPluginIndex == 0)
			{
				return !IsLightweightMode;
			}
			return false;
		}
	}

	public bool IsLightweightMode => _lightweightPlugin.IsLightweightMode;

	public bool IsStandardModeTab => !IsLightweightMode;

	public bool IsLightweightModeTab => IsLightweightMode;

	public bool IsLitePluginInstallSupported => IsLightweightMode;

	public Visibility ModeTabVisibility
	{
		get
		{
			if (SelectedPluginIndex != 0)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public string SelectedPluginComboLabel
	{
		get
		{
			if (!IsLightweightMode)
			{
				return "PluginFuFuMain".GetLocalized();
			}
			return "LightweightMode_PluginComboLabel".GetLocalized();
		}
	}

	public string PluginToggleLabel
	{
		get
		{
			if (!IsLightweightMode)
			{
				return "MainPluginEnabledLabel".GetLocalized();
			}
			return "LightweightMode_LiteEnabledLabel".GetLocalized();
		}
	}

	public bool IsAutoCreatePresetEnabled
	{
		get
		{
			return _isAutoCreatePresetEnabled;
		}
		set
		{
			if (SetProperty(ref _isAutoCreatePresetEnabled, value, "IsAutoCreatePresetEnabled"))
			{
				App.GetService<ILocalSettingsService>()?.SaveSettingAsync("IsAutoCreatePresetEnabled", value);
			}
		}
	}

	public ObservableCollection<PluginSettingItem> Settings { get; } = new ObservableCollection<PluginSettingItem>();

	public ObservableCollection<PluginSettingItem> PinnedSettings { get; } = new ObservableCollection<PluginSettingItem>();

	public Visibility PinnedSettingsVisibility
	{
		get
		{
			if (PinnedSettings.Count <= 0)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public bool UseKeyListInput
	{
		get
		{
			return _useKeyListInput;
		}
		set
		{
			if (!SetProperty(ref _useKeyListInput, value, "UseKeyListInput"))
			{
				return;
			}
			foreach (PluginSettingItem item in from s in Settings.Concat(PinnedSettings)
				where string.Equals(s.Type, "key", StringComparison.OrdinalIgnoreCase)
				select s)
			{
				item.SetKeyInputMode(value);
			}
			App.GetService<ILocalSettingsService>()?.SaveSettingAsync("UseKeyListInput", value);
		}
	}

	public bool IsDevFeaturesEnabled
	{
		get
		{
			return _isDevFeaturesEnabled;
		}
		set
		{
			if (_isDevFeaturesEnabled != value)
			{
				_isDevFeaturesEnabled = value;
				OnPropertyChanged("IsDevFeaturesEnabled");
				if (value)
				{
					VerifyAndApplyDevFeaturesAsync();
					return;
				}
				SaveDevFeaturesSetting(isEnabled: false);
				LoadConfiguration();
			}
		}
	}

	public IEnumerable<PluginSettingItem> SelectedSettings => from item in PinnedSettings.Concat(Settings)
		where item.IsSelected
		select item;

	public int SelectedSettingsCount => PinnedSettings.Count((PluginSettingItem item) => item.IsSelected) + Settings.Count((PluginSettingItem item) => item.IsSelected);

	public Visibility SelectionBarVisibility
	{
		get
		{
			if (SelectedSettingsCount <= 0)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public string SelectionSummary => string.Format("BatchActions_SelectedCount".GetLocalized(), SelectedSettingsCount);

	public ObservableCollection<PluginSettingsGroup> SettingGroups { get; }

	public bool CanUseConfigurationFunctions
	{
		get
		{
			if (AreConfigurationPreferencesReady)
			{
				if (IsLoadingConfiguration)
				{
					return IsConfigurationReady;
				}
				return true;
			}
			return false;
		}
	}

	public Visibility ConfigurationLoadingVisibility
	{
		get
		{
			if (!IsLoadingConfiguration)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public string ConfigurationLoadingText
	{
		get
		{
			if (TotalSettingCount != 0)
			{
				return $"{"PluginStoreLoading".GetLocalized()} {LoadedSettingCount} / {TotalSettingCount}";
			}
			return "PluginStoreLoading".GetLocalized();
		}
	}

	public bool IsMainPluginEnabled
	{
		get
		{
			return _isMainPluginEnabled;
		}
		set
		{
			if (_isMainPluginEnabled != value)
			{
				ChangeMainPluginState(value);
			}
		}
	}

	public bool IsFpsPluginEnabled
	{
		get
		{
			return _isFpsPluginEnabled;
		}
		set
		{
			if (_isFpsPluginEnabled != value)
			{
				ChangeFpsPluginState(value);
			}
		}
	}

	public bool HasLocalMainConfiguration
	{
		get
		{
			if (SelectedPluginIndex == 0 && !IsLightweightMode)
			{
				return File.Exists(Path.Combine(GetMainPluginDirectory(), "config.ini"));
			}
			return false;
		}
	}

	public Visibility SettingsOverlayVisibility
	{
		get
		{
			if ((SelectedPluginIndex != 0 || _isMainPluginEnabled || HasLocalMainConfiguration) && (SelectedPluginIndex != 1 || _isFpsPluginEnabled))
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public bool IsSettingsInteractable
	{
		get
		{
			if (!_deferConfigurationLoading || IsConfigurationReady)
			{
				if (!HasLocalMainConfiguration && (SelectedPluginIndex != 0 || !_isMainPluginEnabled))
				{
					if (SelectedPluginIndex == 1)
					{
						return _isFpsPluginEnabled;
					}
					return false;
				}
				return true;
			}
			return false;
		}
	}

	public string OverlayWarningText
	{
		get
		{
			if (SelectedPluginIndex == 0)
			{
				if (_mainPluginVersionBlocked)
				{
					return _mainPluginVersionBlockMessage;
				}
				if (!IsLightweightMode)
				{
					return "PluginSettings_MainPluginDisabledOverlay".GetLocalized();
				}
				return "LightweightMode_LiteDisabledOverlay".GetLocalized();
			}
			if (SelectedPluginIndex == 1)
			{
				if (_fpsPluginVersionBlocked)
				{
					return _fpsPluginVersionBlockMessage;
				}
				return "PluginSettings_FpsPluginDisabledOverlay".GetLocalized();
			}
			return string.Empty;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public int SelectedPluginIndex
	{
		get
		{
			return selectedPluginIndex;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(selectedPluginIndex, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SelectedPluginIndex);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsDownloadSupported);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ModeTabVisibility);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SelectedPluginComboLabel);
				selectedPluginIndex = value;
				OnSelectedPluginIndexChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SelectedPluginIndex);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsDownloadSupported);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ModeTabVisibility);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SelectedPluginComboLabel);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string PluginName
	{
		get
		{
			return pluginName;
		}
		[MemberNotNull("pluginName")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(pluginName, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.PluginName);
				pluginName = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.PluginName);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string PluginDescription
	{
		get
		{
			return pluginDescription;
		}
		[MemberNotNull("pluginDescription")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(pluginDescription, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.PluginDescription);
				pluginDescription = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.PluginDescription);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string PluginDeveloper
	{
		get
		{
			return pluginDeveloper;
		}
		[MemberNotNull("pluginDeveloper")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(pluginDeveloper, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.PluginDeveloper);
				pluginDeveloper = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.PluginDeveloper);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string LastModifiedDate
	{
		get
		{
			return lastModifiedDate;
		}
		[MemberNotNull("lastModifiedDate")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(lastModifiedDate, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.LastModifiedDate);
				lastModifiedDate = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.LastModifiedDate);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public ObservableCollection<PresetModel> AvailablePresets
	{
		get
		{
			return availablePresets;
		}
		[MemberNotNull("availablePresets")]
		set
		{
			if (!EqualityComparer<ObservableCollection<PresetModel>>.Default.Equals(availablePresets, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AvailablePresets);
				availablePresets = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AvailablePresets);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public PresetModel CurrentPreset
	{
		get
		{
			return currentPreset;
		}
		[MemberNotNull("currentPreset")]
		set
		{
			if (!EqualityComparer<PresetModel>.Default.Equals(currentPreset, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CurrentPreset);
				currentPreset = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CurrentPreset);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsLoadingConfiguration
	{
		get
		{
			return isLoadingConfiguration;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(isLoadingConfiguration, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsLoadingConfiguration);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ConfigurationLoadingVisibility);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CanUseConfigurationFunctions);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ConfigurationLoadingText);
				isLoadingConfiguration = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsLoadingConfiguration);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ConfigurationLoadingVisibility);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CanUseConfigurationFunctions);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ConfigurationLoadingText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsConfigurationReady
	{
		get
		{
			return isConfigurationReady;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(isConfigurationReady, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsConfigurationReady);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsSettingsInteractable);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CanUseConfigurationFunctions);
				isConfigurationReady = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsConfigurationReady);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsSettingsInteractable);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CanUseConfigurationFunctions);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool AreConfigurationPreferencesReady
	{
		get
		{
			return areConfigurationPreferencesReady;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(areConfigurationPreferencesReady, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AreConfigurationPreferencesReady);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CanUseConfigurationFunctions);
				areConfigurationPreferencesReady = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AreConfigurationPreferencesReady);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CanUseConfigurationFunctions);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public int LoadedSettingCount
	{
		get
		{
			return loadedSettingCount;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(loadedSettingCount, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.LoadedSettingCount);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ConfigurationLoadingText);
				loadedSettingCount = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.LoadedSettingCount);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ConfigurationLoadingText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public int TotalSettingCount
	{
		get
		{
			return totalSettingCount;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(totalSettingCount, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.TotalSettingCount);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ConfigurationLoadingText);
				totalSettingCount = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.TotalSettingCount);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ConfigurationLoadingText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string ConfigurationLoadError
	{
		get
		{
			return configurationLoadError;
		}
		[MemberNotNull("configurationLoadError")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(configurationLoadError, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ConfigurationLoadError);
				configurationLoadError = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ConfigurationLoadError);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool HasConfigurationLoadError
	{
		get
		{
			return hasConfigurationLoadError;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(hasConfigurationLoadError, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HasConfigurationLoadError);
				hasConfigurationLoadError = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HasConfigurationLoadError);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string ConfigurationFileLockProcesses
	{
		get
		{
			return configurationFileLockProcesses;
		}
		[MemberNotNull("configurationFileLockProcesses")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(configurationFileLockProcesses, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ConfigurationFileLockProcesses);
				configurationFileLockProcesses = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ConfigurationFileLockProcesses);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool HasConfigurationFileLockProcesses
	{
		get
		{
			return hasConfigurationFileLockProcesses;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(hasConfigurationFileLockProcesses, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HasConfigurationFileLockProcesses);
				hasConfigurationFileLockProcesses = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HasConfigurationFileLockProcesses);
			}
		}
	}

	private async Task<bool> CheckHwidAuthorizationAsync()
	{
		DeveloperAuthorizationService service = App.GetService<DeveloperAuthorizationService>();
		if (service != null && service.IsTemporaryAuthorized)
		{
			return true;
		}
		if (_hasCheckedHwid && _isHwidAuthorized)
		{
			return true;
		}
		bool flag = service != null;
		if (flag)
		{
			flag = await service.IsAuthorizedAsync();
		}
		_isHwidAuthorized = flag;
		_hasCheckedHwid = true;
		return _isHwidAuthorized;
	}

	public async Task TriggerBackgroundAuthCheckAsync()
	{
		if (_hasCheckedHwid && _isHwidAuthorized)
		{
			return;
		}
		bool num = await CheckHwidAuthorizationAsync();
		DispatcherQueue forCurrentThread = DispatcherQueue.GetForCurrentThread();
		if (!num)
		{
			return;
		}
		if (forCurrentThread != null)
		{
			forCurrentThread.TryEnqueue(delegate
			{
				LoadConfiguration();
			});
		}
		else
		{
			LoadConfiguration();
		}
	}

	private async Task InitializeAuthAndReloadAsync()
	{
		if (_hasCheckedHwid)
		{
			return;
		}
		await CheckHwidAuthorizationAsync();
		DispatcherQueue forCurrentThread = DispatcherQueue.GetForCurrentThread();
		if (forCurrentThread != null)
		{
			forCurrentThread.TryEnqueue(delegate
			{
				LoadConfiguration();
			});
		}
		else
		{
			LoadConfiguration();
		}
	}

	public async Task StartAsynchronousAuthAsync()
	{
		bool isAuthorized = await CheckHwidAuthorizationAsync();
		DispatcherQueue forCurrentThread = DispatcherQueue.GetForCurrentThread();
		if (forCurrentThread != null)
		{
			forCurrentThread.TryEnqueue(delegate
			{
				HandleAuthResult(isAuthorized);
			});
		}
		else
		{
			HandleAuthResult(isAuthorized);
		}
	}

	private void HandleAuthResult(bool isAuthorized)
	{
		if (isAuthorized)
		{
			LoadConfiguration();
		}
	}

	private async Task VerifyAndApplyDevFeaturesAsync()
	{
		bool isAuthorized = await CheckHwidAuthorizationAsync();
		DispatcherQueue forCurrentThread = DispatcherQueue.GetForCurrentThread();
		Action action = delegate
		{
			if (isAuthorized)
			{
				SaveDevFeaturesSetting(isEnabled: true);
				LoadConfiguration();
			}
			else
			{
				WeakReferenceMessenger.Default.Send(new NotificationMessage("PluginSettings_AuthFailedTitle".GetLocalized(), "PluginSettings_DevPermissionRequired".GetLocalized(), NotificationType.Error, 4000));
				_isDevFeaturesEnabled = false;
				OnPropertyChanged("IsDevFeaturesEnabled");
				SaveDevFeaturesSetting(isEnabled: false);
				LoadConfiguration();
			}
		};
		if (forCurrentThread != null)
		{
			forCurrentThread.TryEnqueue(delegate
			{
				action();
			});
		}
		else
		{
			action();
		}
	}

	private async Task VerifyAndApplyDevFeaturesOnStartupAsync()
	{
		if (await CheckHwidAuthorizationAsync())
		{
			return;
		}
		DispatcherQueue forCurrentThread = DispatcherQueue.GetForCurrentThread();
		Action action = delegate
		{
			_isDevFeaturesEnabled = false;
			OnPropertyChanged("IsDevFeaturesEnabled");
			SaveDevFeaturesSetting(isEnabled: false);
			LoadConfiguration();
		};
		if (forCurrentThread != null)
		{
			forCurrentThread.TryEnqueue(delegate
			{
				action();
			});
		}
		else
		{
			action();
		}
	}

	private void SaveDevFeaturesSetting(bool isEnabled)
	{
		App.GetService<ILocalSettingsService>()?.SaveSettingAsync("IsDevFeaturesEnabled", isEnabled);
	}

	public void LoadConfiguration()
	{
		if (_deferConfigurationLoading)
		{
			RequestConfigurationLoad();
		}
		else
		{
			LoadConfigurationSynchronously();
		}
	}

	private void LoadConfigurationSynchronously()
	{
		Settings.Clear();
		PinnedSettings.Clear();
		_settingOrder.Clear();
		_settingOrderIndexes.Clear();
		NotifySelectionChanged();
		Interlocked.Increment(ref _contentTranslationVersion);
		if (!File.Exists(_iniPath))
		{
			if (SelectedPluginIndex == 0)
			{
				PluginName = (IsLightweightMode ? "LightweightMode_LiteNotInstalled".GetLocalized() : "PluginSettings_FuFuPluginNotInstalled".GetLocalized());
			}
			else
			{
				PluginName = "PluginSettings_FpsUnlockNotInstalled".GetLocalized();
			}
			PluginDescription = "PluginSettings_EnsurePluginDirConfigHint".GetLocalized();
			AvailablePresets.Clear();
			CurrentPreset = null;
			return;
		}
		try
		{
			FileInfo fileInfo = new FileInfo(_iniPath);
			LastModifiedDate = fileInfo.LastWriteTime.ToString("yyyy-MM-dd HH:mm:ss");
			Dictionary<string, Dictionary<string, string>> dictionary = _iniFile.ReadAll();
			if (dictionary.TryGetValue("General", out var value))
			{
				PluginName = value.GetValueOrDefault("Name", "PluginSettings_UnknownPlugin".GetLocalized());
				PluginDescription = value.GetValueOrDefault("Description", "PluginSettings_NoDescription".GetLocalized());
				PluginDeveloper = value.GetValueOrDefault("Developer", "PluginSettings_UnknownDeveloper".GetLocalized());
			}
			ManagePresets(dictionary);
			List<string> list = new List<string>();
			bool flag = false;
			foreach (KeyValuePair<string, Dictionary<string, string>> item in _iniFile.ReadAll())
			{
				if (item.Key.Equals("General", StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}
				if (item.Key.Equals("DEV", StringComparison.OrdinalIgnoreCase))
				{
					flag = true;
				}
				else if (!flag || _isDevFeaturesEnabled)
				{
					Dictionary<string, string> value2 = item.Value;
					string displayName = ResolveLocalizedSettingName(iniName: value2.GetValueOrDefault("Name", item.Key), sectionKey: item.Key);
					string valueOrDefault = value2.GetValueOrDefault("Type", "string");
					string valueOrDefault2 = value2.GetValueOrDefault("Value", "");
					string valueOrDefault3 = value2.GetValueOrDefault("help", "");
					PluginSettingItem pluginSettingItem = new PluginSettingItem(_iniFile, item.Key, displayName, valueOrDefault, valueOrDefault2, valueOrDefault3, OnSettingValueChanged, UseKeyListInput);
					if (ApplySettingDisableGuard(pluginSettingItem))
					{
						list.Add(pluginSettingItem.DisplayName);
					}
					_settingOrderIndexes[item.Key] = _settingOrder.Count;
					_settingOrder.Add(item.Key);
					if (IsSettingPinned(item.Key))
					{
						pluginSettingItem.IsPinned = true;
						PinnedSettings.Add(pluginSettingItem);
					}
					else
					{
						Settings.Add(pluginSettingItem);
					}
				}
			}
			NotifySettingDisablesRestored(list);
		}
		catch (Exception ex)
		{
			WeakReferenceMessenger.Default.Send(new NotificationMessage("PluginSettings_ConfigReadFailedTitle".GetLocalized(), string.Format("PluginSettings_ReadConfigFailedDetail_Format".GetLocalized(), ex.Message), NotificationType.Error, 6000));
		}
	}

	private string ResolveLocalizedSettingName(string sectionKey, string iniName)
	{
		if (SelectedPluginIndex != 0)
		{
			return iniName;
		}
		string text = "Plugin_" + sectionKey;
		string localized = text.GetLocalized();
		if (!(localized != text))
		{
			return iniName;
		}
		return localized;
	}

	private void QueueContentTranslation(IReadOnlyList<SettingTranslationRequest> requests, string? rawDescription)
	{
		if (PluginContentTranslationService.Instance.ShouldTranslate && (requests.Count != 0 || !string.IsNullOrWhiteSpace(rawDescription)))
		{
			int version = Volatile.Read(in _contentTranslationVersion);
			RunContentTranslationAsync(version, requests, rawDescription);
		}
	}

	private async Task RunContentTranslationAsync(int version, IReadOnlyList<SettingTranslationRequest> requests, string? rawDescription)
	{
		PluginContentTranslationService translator = PluginContentTranslationService.Instance;
		try
		{
			if (!string.IsNullOrWhiteSpace(rawDescription) && !translator.TryGetCachedTranslation(rawDescription, out string _))
			{
				string translatedDescription = await translator.TranslateAsync(rawDescription, rawDescription);
				if (version != Volatile.Read(in _contentTranslationVersion))
				{
					return;
				}
				PluginContentTranslationService.RunOnUiThread(delegate
				{
					PluginDescription = translatedDescription;
				});
			}
			foreach (SettingTranslationRequest request in requests)
			{
				if (version != Volatile.Read(in _contentTranslationVersion))
				{
					return;
				}
				string translated2 = await translator.TranslateAsync(request.RawName, request.FallbackName);
				if (version != Volatile.Read(in _contentTranslationVersion))
				{
					return;
				}
				PluginContentTranslationService.RunOnUiThread(delegate
				{
					request.Item.ApplyTranslatedDisplayName(translated2);
				});
			}
		}
		catch (Exception)
		{
		}
	}

	private void ReloadConfigurationForCurrentTarget(string reason)
	{
		try
		{
			CheckPluginStates();
			UpdatePaths();
			LoadConfiguration();
			RefreshUIState();
		}
		catch (Exception exception)
		{
			ReportConfigurationLoadError(exception);
		}
	}

	public PluginSettingsViewModel(bool deferConfigurationLoading = false)
	{
		_deferConfigurationLoading = deferConfigurationLoading;
		SettingGroups = new ObservableCollection<PluginSettingsGroup>
		{
			new PluginSettingsGroup(PinnedSettings),
			new PluginSettingsGroup(Settings, PinnedSettings)
		};
		_lightweightPlugin = App.GetService<LightweightPluginService>();
		PinnedSettings.CollectionChanged += delegate
		{
			OnPropertyChanged("PinnedSettingsVisibility");
		};
		CheckPluginStates();
		UpdatePaths();
		if (_deferConfigurationLoading)
		{
			PluginName = SelectedPluginComboLabel;
			PluginDescription = string.Empty;
			PluginDeveloper = string.Empty;
			LastModifiedDate = string.Empty;
			return;
		}
		try
		{
			if (!Directory.Exists(_presetsDir))
			{
				Directory.CreateDirectory(_presetsDir);
			}
		}
		catch (UnauthorizedAccessException)
		{
			_presetsDir = PluginPresetStorage.GetFallbackDirectory(GetMainPluginFolderName());
			try
			{
				Directory.CreateDirectory(_presetsDir);
			}
			catch (Exception)
			{
			}
		}
		catch (Exception)
		{
		}
		ILocalSettingsService service = App.GetService<ILocalSettingsService>();
		if (service != null)
		{
			Task<object> task = service.ReadSettingAsync("UseKeyListInput");
			task.Wait();
			_useKeyListInput = task.Result == null || Convert.ToBoolean(task.Result);
			Task<object> task2 = service.ReadSettingAsync("IsAutoCreatePresetEnabled");
			task2.Wait();
			_isAutoCreatePresetEnabled = task2.Result != null && Convert.ToBoolean(task2.Result);
			Task<object> task3 = service.ReadSettingAsync("IsDevFeaturesEnabled");
			task3.Wait();
			bool num = task3.Result != null && Convert.ToBoolean(task3.Result);
			Task<object> task4 = service.ReadSettingAsync("PluginSettingPinnedItems");
			task4.Wait();
			_pinnedSections = DeserializePinnedSections(task4.Result);
			Task<object> task5 = service.ReadSettingAsync("PluginSettingDisableConfirmed");
			task5.Wait();
			_confirmedSettingDisables = DeserializeConfirmedSettingDisables(task5.Result);
			if (num)
			{
				_isDevFeaturesEnabled = true;
				VerifyAndApplyDevFeaturesOnStartupAsync();
			}
			else
			{
				_isDevFeaturesEnabled = false;
			}
		}
		LoadConfiguration();
	}

	public void RefreshModeState()
	{
		OnPropertyChanged("IsLightweightMode");
		OnPropertyChanged("IsStandardModeTab");
		OnPropertyChanged("IsLightweightModeTab");
		OnPropertyChanged("IsDownloadSupported");
		OnPropertyChanged("IsLitePluginInstallSupported");
		OnPropertyChanged("PluginToggleLabel");
		OnPropertyChanged("SelectedPluginComboLabel");
		ReloadConfigurationForCurrentTarget("switching install mode");
	}

	public void ToggleSettingPin(PluginSettingItem? item)
	{
		if (item != null)
		{
			PrepareSettingsPinChange((IReadOnlyCollection<PluginSettingItem>)(object)new PluginSettingItem[1] { item }, !item.IsPinned)?.Invoke();
		}
	}

	public Action? PrepareSettingsPinChange(IReadOnlyCollection<PluginSettingItem> items, bool pinned, bool clearSelection = false)
	{
		PluginSettingItem[] available = items.Distinct().Where(ContainsPluginSetting).ToArray();
		if (available.Length == 0)
		{
			return null;
		}
		string target = GetSettingsTargetKey();
		bool flag = false;
		PluginSettingItem[] array = available;
		foreach (PluginSettingItem pluginSettingItem in array)
		{
			if (pluginSettingItem.IsPinned != pinned)
			{
				UpdateSettingPinState(pluginSettingItem, pinned, target);
				flag = true;
			}
		}
		if (flag)
		{
			SavePinnedSections();
		}
		bool completed = false;
		return delegate
		{
			if (!completed)
			{
				completed = true;
				if (string.Equals(target, GetSettingsTargetKey(), StringComparison.OrdinalIgnoreCase))
				{
					PluginSettingItem[] array2 = available;
					foreach (PluginSettingItem pluginSettingItem2 in array2)
					{
						if (ContainsPluginSetting(pluginSettingItem2))
						{
							if (pluginSettingItem2.IsPinned == pinned)
							{
								MoveSettingToPinGroup(pluginSettingItem2, pinned);
							}
							if (clearSelection)
							{
								pluginSettingItem2.IsSelected = false;
							}
						}
					}
					if (clearSelection)
					{
						NotifySelectionChanged();
					}
				}
			}
		};
	}

	private bool ContainsPluginSetting(PluginSettingItem item)
	{
		if (!Settings.Contains(item))
		{
			return PinnedSettings.Contains(item);
		}
		return true;
	}

	private void UpdateSettingPinState(PluginSettingItem item, bool pinned, string target)
	{
		item.IsPinned = pinned;
		if (!_pinnedSections.TryGetValue(target, out List<string> value))
		{
			value = new List<string>();
			_pinnedSections[target] = value;
		}
		if (pinned)
		{
			if (!value.Any((string key) => string.Equals(key, item.SectionKey, StringComparison.OrdinalIgnoreCase)))
			{
				value.Add(item.SectionKey);
			}
		}
		else
		{
			value.RemoveAll((string key) => string.Equals(key, item.SectionKey, StringComparison.OrdinalIgnoreCase));
		}
	}

	private void MoveSettingToPinGroup(PluginSettingItem item, bool pinned)
	{
		ObservableCollection<PluginSettingItem> obj = (pinned ? Settings : PinnedSettings);
		ObservableCollection<PluginSettingItem> observableCollection = (pinned ? PinnedSettings : Settings);
		if (obj.Remove(item) && !observableCollection.Contains(item))
		{
			InsertBySettingOrder(observableCollection, item);
		}
	}

	public void NotifySelectionChanged()
	{
		OnPropertyChanged("SelectedSettingsCount");
		OnPropertyChanged("SelectionBarVisibility");
		OnPropertyChanged("SelectionSummary");
	}

	public void ClearSelection()
	{
		foreach (PluginSettingItem item in PinnedSettings.Concat(Settings))
		{
			item.IsSelected = false;
		}
		NotifySelectionChanged();
	}

	public void BatchSetBoolValue(bool value)
	{
		foreach (PluginSettingItem item in PinnedSettings.Concat(Settings))
		{
			if (item.IsSelected && string.Equals(item.Type, "bool", StringComparison.OrdinalIgnoreCase))
			{
				item.BoolValue = value;
			}
		}
		NotifySelectionChanged();
	}

	public void BatchSetPinned(bool pinned)
	{
		PrepareSettingsPinChange((IReadOnlyCollection<PluginSettingItem>)(object)SelectedSettings.ToArray(), pinned, clearSelection: true)?.Invoke();
	}

	public bool IsSettingPinned(string sectionKey)
	{
		if (!_pinnedSections.TryGetValue(GetSettingsTargetKey(), out List<string> value))
		{
			return false;
		}
		return value.Any((string key) => string.Equals(key, sectionKey, StringComparison.OrdinalIgnoreCase));
	}

	private string GetSettingsTargetKey()
	{
		string fileName = Path.GetFileName(_pluginDir);
		if (!string.IsNullOrEmpty(fileName))
		{
			return fileName;
		}
		return "default";
	}

	private int GetSettingOrderIndex(string sectionKey)
	{
		return _settingOrderIndexes.GetValueOrDefault(sectionKey, -1);
	}

	private void InsertBySettingOrder(ObservableCollection<PluginSettingItem> target, PluginSettingItem item)
	{
		int settingOrderIndex = GetSettingOrderIndex(item.SectionKey);
		if (settingOrderIndex >= 0 && target.Count != 0)
		{
			if (GetSettingOrderIndex(target[target.Count - 1].SectionKey) > settingOrderIndex)
			{
				int num = 0;
				int num2 = target.Count;
				while (num < num2)
				{
					int num3 = num + (num2 - num) / 2;
					if (GetSettingOrderIndex(target[num3].SectionKey) <= settingOrderIndex)
					{
						num = num3 + 1;
					}
					else
					{
						num2 = num3;
					}
				}
				target.Insert(num, item);
				return;
			}
		}
		target.Add(item);
	}

	private void SavePinnedSections()
	{
		App.GetService<ILocalSettingsService>()?.SaveSettingAsync("PluginSettingPinnedItems", JsonSerializer.Serialize(_pinnedSections));
	}

	private static Dictionary<string, List<string>> DeserializePinnedSections(object? stored)
	{
		Dictionary<string, List<string>> dictionary = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
		if (stored == null)
		{
			return dictionary;
		}
		try
		{
			Dictionary<string, List<string>> dictionary2 = JsonSerializer.Deserialize<Dictionary<string, List<string>>>(stored.ToString() ?? string.Empty);
			if (dictionary2 == null)
			{
				return dictionary;
			}
			foreach (KeyValuePair<string, List<string>> item in dictionary2)
			{
				dictionary[item.Key] = item.Value ?? new List<string>();
			}
		}
		catch (Exception)
		{
		}
		return dictionary;
	}

	public bool IsResinRewardSetting(PluginSettingItem item)
	{
		if (SelectedPluginIndex == 0 && string.Equals(item.Type, "bool", StringComparison.OrdinalIgnoreCase))
		{
			return item.SectionKey.StartsWith("ResinItem", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	public bool IsPreventDetectionPopupSetting(PluginSettingItem item)
	{
		if (SelectedPluginIndex == 0 && string.Equals(item.Type, "bool", StringComparison.OrdinalIgnoreCase))
		{
			return string.Equals(item.SectionKey, "PreventDetectionPopup", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	public bool RequiresSettingDisableWarning(PluginSettingItem item)
	{
		if (!IsResinRewardSetting(item))
		{
			return IsPreventDetectionPopupSetting(item);
		}
		return true;
	}

	public void ConfirmSettingDisables(IEnumerable<PluginSettingItem> items)
	{
		string settingsTargetKey = GetSettingsTargetKey();
		if (!_confirmedSettingDisables.TryGetValue(settingsTargetKey, out List<string> value))
		{
			value = new List<string>();
			_confirmedSettingDisables[settingsTargetKey] = value;
		}
		bool flag = false;
		foreach (PluginSettingItem item in items.Where(RequiresSettingDisableWarning))
		{
			if (!value.Any((string key) => string.Equals(key, item.SectionKey, StringComparison.OrdinalIgnoreCase)))
			{
				value.Add(item.SectionKey);
				flag = true;
			}
		}
		if (flag)
		{
			SaveConfirmedSettingDisables();
		}
	}

	private bool HasConfirmedSettingDisable(string sectionKey)
	{
		if (_confirmedSettingDisables.TryGetValue(GetSettingsTargetKey(), out List<string> value))
		{
			return value.Any((string key) => string.Equals(key, sectionKey, StringComparison.OrdinalIgnoreCase));
		}
		return false;
	}

	private bool ApplySettingDisableGuard(PluginSettingItem item)
	{
		if (item.BoolValue || !RequiresSettingDisableWarning(item) || HasConfirmedSettingDisable(item.SectionKey))
		{
			return false;
		}
		item.BoolValue = true;
		return item.BoolValue;
	}

	private void NotifySettingDisablesRestored(IReadOnlyCollection<string> restoredNames)
	{
		if (restoredNames.Count != 0)
		{
			WeakReferenceMessenger.Default.Send(new NotificationMessage("Plugin_SettingDisableRestore_Title".GetLocalized(), string.Format("Plugin_SettingDisableRestore_Content".GetLocalized(), string.Join(Environment.NewLine, restoredNames)), NotificationType.Warning, 8000));
		}
	}

	private void SaveConfirmedSettingDisables()
	{
		App.GetService<ILocalSettingsService>()?.SaveSettingAsync("PluginSettingDisableConfirmed", JsonSerializer.Serialize(_confirmedSettingDisables));
	}

	private static Dictionary<string, List<string>> DeserializeConfirmedSettingDisables(object? stored)
	{
		Dictionary<string, List<string>> dictionary = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
		if (stored == null)
		{
			return dictionary;
		}
		try
		{
			Dictionary<string, List<string>> dictionary2 = JsonSerializer.Deserialize<Dictionary<string, List<string>>>(stored.ToString() ?? string.Empty);
			if (dictionary2 == null)
			{
				return dictionary;
			}
			foreach (KeyValuePair<string, List<string>> item in dictionary2)
			{
				dictionary[item.Key] = item.Value ?? new List<string>();
			}
		}
		catch (Exception)
		{
		}
		return dictionary;
	}

	public void ActivateConfigurationLoading()
	{
		if (!_deferConfigurationLoading || _presentationActive)
		{
			return;
		}
		_presentationActive = true;
		try
		{
			CheckPluginStates();
			UpdatePaths();
			LoadConfiguration();
		}
		catch (Exception exception)
		{
			ReportConfigurationLoadError(exception);
		}
	}

	public void RetryConfigurationLoad()
	{
		if (!_deferConfigurationLoading)
		{
			LoadConfigurationSynchronously();
		}
		else if (_presentationActive)
		{
			ReloadConfigurationForCurrentTarget("retrying configuration load");
		}
	}

	public void SuspendConfigurationLoading()
	{
		if (_deferConfigurationLoading)
		{
			_presentationActive = false;
			CancelConfigurationLoad();
			IsLoadingConfiguration = false;
			IsConfigurationReady = false;
		}
	}

	private void CancelConfigurationLoad()
	{
		CancellationTokenSource configurationCancellation = _configurationCancellation;
		_configurationCancellation = null;
		if (configurationCancellation != null)
		{
			configurationCancellation.Cancel();
			configurationCancellation.Dispose();
		}
	}

	private void RequestConfigurationLoad()
	{
		if (_configurationDispatcher != null && !_configurationDispatcher.HasThreadAccess)
		{
			_configurationDispatcher.TryEnqueue(RequestConfigurationLoad);
			return;
		}
		CancelConfigurationLoad();
		if (_presentationActive)
		{
			CancellationTokenSource cancellation = (_configurationCancellation = new CancellationTokenSource());
			IsConfigurationReady = false;
			IsLoadingConfiguration = true;
			LoadedSettingCount = 0;
			TotalSettingCount = 0;
			ConfigurationLoadError = string.Empty;
			HasConfigurationLoadError = false;
			ConfigurationFileLockProcesses = string.Empty;
			HasConfigurationFileLockProcesses = false;
			Settings.Clear();
			PinnedSettings.Clear();
			_settingOrder.Clear();
			_settingOrderIndexes.Clear();
			AvailablePresets.Clear();
			CurrentPreset = null;
			NotifySelectionChanged();
			PluginName = ((SelectedPluginIndex == 1) ? "PluginFPS".GetLocalized() : SelectedPluginComboLabel);
			PluginDescription = string.Empty;
			PluginDeveloper = string.Empty;
			LastModifiedDate = string.Empty;
			LoadConfigurationProgressivelyAsync(cancellation);
		}
	}

	private bool IsCurrentConfiguration(CancellationTokenSource cancellation, CancellationToken token)
	{
		if (_presentationActive && !token.IsCancellationRequested)
		{
			return _configurationCancellation == cancellation;
		}
		return false;
	}

	private async Task LoadConfigurationProgressivelyAsync(CancellationTokenSource cancellation)
	{
		CancellationToken token = cancellation.Token;
		Interlocked.Increment(ref _contentTranslationVersion);
		try
		{
			await YieldConfigurationPresentationAsync(token);
			if (_configurationPreferences == null)
			{
				_configurationPreferences = ReadConfigurationPreferencesAsync();
			}
			ConfigurationPreferences configurationPreferences = await _configurationPreferences.WaitAsync(token);
			token.ThrowIfCancellationRequested();
			if (!IsCurrentConfiguration(cancellation, token))
			{
				return;
			}
			if (!_preferencesApplied)
			{
				_useKeyListInput = configurationPreferences.UseKeyListInput;
				_isAutoCreatePresetEnabled = configurationPreferences.AutoCreatePresets;
				_pinnedSections = configurationPreferences.PinnedSections;
				_confirmedSettingDisables = configurationPreferences.ConfirmedSettingDisables;
				_isDevFeaturesEnabled = configurationPreferences.DeveloperFeatures;
				_preferencesApplied = true;
				AreConfigurationPreferencesReady = true;
				OnPropertyChanged("UseKeyListInput");
				OnPropertyChanged("IsAutoCreatePresetEnabled");
				OnPropertyChanged("IsDevFeaturesEnabled");
			}
			ConfigurationLoadRequest request = new ConfigurationLoadRequest(_iniFile, _iniPath, _dllPath, _presetsDir, SelectedPluginIndex, IsLightweightMode, _isDevFeaturesEnabled, IsAutoCreatePresetEnabled);
			ConfigurationLoadSnapshot snapshot = await Task.Run(delegate
			{
				ConfigurationPreparationGate.Wait(token);
				try
				{
					return ReadConfigurationSnapshot(request, token);
				}
				finally
				{
					ConfigurationPreparationGate.Release();
				}
			}, token);
			if (!IsCurrentConfiguration(cancellation, token))
			{
				return;
			}
			if (!snapshot.Exists)
			{
				PluginName = ((request.PluginIndex == 1) ? "PluginSettings_FpsUnlockNotInstalled".GetLocalized() : (request.LightweightMode ? "LightweightMode_LiteNotInstalled".GetLocalized() : "PluginSettings_FuFuPluginNotInstalled".GetLocalized()));
				PluginDescription = "PluginSettings_EnsurePluginDirConfigHint".GetLocalized();
				return;
			}
			PluginName = snapshot.Name;
			PluginDescription = snapshot.Description;
			PluginDeveloper = snapshot.Developer;
			LastModifiedDate = snapshot.LastModified;
			if (PluginContentTranslationService.Instance.TryGetCachedTranslation(snapshot.RawDescription, out string translated))
			{
				PluginDescription = translated;
			}
			_presetsDir = snapshot.PresetState.Directory;
			CurrentPreset = snapshot.PresetState.CurrentPreset;
			foreach (NotificationMessage notification in snapshot.PresetState.Notifications)
			{
				WeakReferenceMessenger.Default.Send(notification);
			}
			for (int index = 0; index < snapshot.PresetState.Presets.Count; index++)
			{
				token.ThrowIfCancellationRequested();
				AvailablePresets.Add(snapshot.PresetState.Presets[index]);
				if ((index + 1) % 8 == 0)
				{
					await YieldConfigurationPresentationAsync(token);
				}
			}
			TotalSettingCount = snapshot.Settings.Count;
			for (int num = 0; num < snapshot.Settings.Count; num++)
			{
				_settingOrder.Add(snapshot.Settings[num].Section);
				_settingOrderIndexes[snapshot.Settings[num].Section] = num;
			}
			IsConfigurationReady = true;
			PresetModel currentPreset = CurrentPreset;
			ConfigurationSetting[] array = snapshot.Settings.Where((ConfigurationSetting setting) => IsSettingPinned(setting.Section)).Concat(snapshot.Settings.Where((ConfigurationSetting setting) => !IsSettingPinned(setting.Section))).ToArray();
			bool useTranslation = PluginContentTranslationService.Instance.ShouldTranslate;
			List<SettingTranslationRequest> translationRequests = new List<SettingTranslationRequest>();
			List<string> restoredSettingNames = new List<string>();
			Stopwatch budget = Stopwatch.StartNew();
			int num2 = 0;
			ConfigurationSetting[] array2 = array;
			foreach (ConfigurationSetting configurationSetting in array2)
			{
				token.ThrowIfCancellationRequested();
				if (!IsCurrentConfiguration(cancellation, token))
				{
					return;
				}
				string translated2;
				bool flag = PluginContentTranslationService.Instance.TryGetCachedTranslation(configurationSetting.RawName, out translated2);
				PluginSettingItem pluginSettingItem = new PluginSettingItem(request.IniFile, configurationSetting.Section, flag ? translated2 : configurationSetting.FallbackName, configurationSetting.Type, configurationSetting.Value, configurationSetting.Help, delegate(string section, string key, string value)
				{
					if (IsCurrentConfiguration(cancellation, token) && CurrentPreset == currentPreset)
					{
						OnSettingValueChanged(section, key, value);
					}
				}, UseKeyListInput, () => IsCurrentConfiguration(cancellation, token) && IsConfigurationReady);
				if (useTranslation && !flag)
				{
					translationRequests.Add(new SettingTranslationRequest(pluginSettingItem, configurationSetting.RawName, configurationSetting.FallbackName));
				}
				if (ApplySettingDisableGuard(pluginSettingItem))
				{
					restoredSettingNames.Add(pluginSettingItem.DisplayName);
				}
				if (IsSettingPinned(configurationSetting.Section))
				{
					pluginSettingItem.IsPinned = true;
					InsertBySettingOrder(PinnedSettings, pluginSettingItem);
				}
				else
				{
					InsertBySettingOrder(Settings, pluginSettingItem);
				}
				LoadedSettingCount++;
				num2++;
				if (num2 >= 8 || budget.ElapsedMilliseconds >= 4)
				{
					await YieldConfigurationPresentationAsync(token);
					num2 = 0;
					budget.Restart();
				}
			}
			NotifySettingDisablesRestored(restoredSettingNames);
			QueueContentTranslation(translationRequests, snapshot.RawDescription);
		}
		catch (OperationCanceledException) when (token.IsCancellationRequested)
		{
		}
		catch (Exception exception)
		{
			if (IsCurrentConfiguration(cancellation, token))
			{
				_configurationPreferences = (_preferencesApplied ? _configurationPreferences : null);
				ReportConfigurationLoadError(exception);
			}
		}
		finally
		{
			if (IsCurrentConfiguration(cancellation, token))
			{
				IsLoadingConfiguration = false;
				NotifySelectionChanged();
			}
		}
	}

	private async Task<ConfigurationPreferences> ReadConfigurationPreferencesAsync()
	{
		ILocalSettingsService service = App.GetService<ILocalSettingsService>();
		object keyInput = await service.ReadSettingAsync("UseKeyListInput");
		object autoPresets = await service.ReadSettingAsync("IsAutoCreatePresetEnabled");
		object devFeatures = await service.ReadSettingAsync("IsDevFeaturesEnabled");
		object pinned = await service.ReadSettingAsync("PluginSettingPinnedItems");
		object confirmedDisables = await service.ReadSettingAsync("PluginSettingDisableConfirmed");
		bool flag = devFeatures != null && Convert.ToBoolean(devFeatures);
		if (flag)
		{
			flag = await CheckHwidAuthorizationAsync();
			if (!flag)
			{
				SaveDevFeaturesSetting(isEnabled: false);
			}
		}
		return new ConfigurationPreferences(keyInput == null || Convert.ToBoolean(keyInput), autoPresets != null && Convert.ToBoolean(autoPresets), flag, DeserializePinnedSections(pinned), DeserializeConfirmedSettingDisables(confirmedDisables));
	}

	private async Task YieldConfigurationPresentationAsync(CancellationToken token)
	{
		token.ThrowIfCancellationRequested();
		TaskCompletionSource<bool> completion = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
		using (token.Register(delegate
		{
			completion.TrySetCanceled(token);
		}))
		{
			if (_configurationDispatcher == null || !_configurationDispatcher.TryEnqueue(DispatcherQueuePriority.Low, delegate
			{
				completion.TrySetResult(result: true);
			}))
			{
				throw new OperationCanceledException("The configuration dispatcher is unavailable.", token);
			}
			await completion.Task;
			await Task.Delay(16, token);
		}
	}

	private void ReportConfigurationLoadError(Exception exception)
	{
		string arg = (string.IsNullOrWhiteSpace(exception.Message) ? exception.GetType().Name : exception.Message);
		string message = string.Format("PluginSettings_ReadConfigFailedDetail_Format".GetLocalized(), arg);
		Settings.Clear();
		PinnedSettings.Clear();
		AvailablePresets.Clear();
		CurrentPreset = null;
		IsConfigurationReady = false;
		LoadedSettingCount = 0;
		TotalSettingCount = 0;
		_settingOrder.Clear();
		_settingOrderIndexes.Clear();
		NotifySelectionChanged();
		string text = FileLockHelper.DescribeFileUsers(_iniPath);
		ConfigurationFileLockProcesses = text ?? string.Empty;
		HasConfigurationFileLockProcesses = text != null;
		ConfigurationLoadError = message;
		HasConfigurationLoadError = true;
		WeakReferenceMessenger.Default.Send(new NotificationMessage("PluginSettings_ConfigReadFailedTitle".GetLocalized(), message, NotificationType.Error, 6000));
	}

	private static bool ConfigurationFileExists(string path)
	{
		try
		{
			File.GetAttributes(path);
			return true;
		}
		catch (FileNotFoundException)
		{
			return false;
		}
		catch (DirectoryNotFoundException)
		{
			return false;
		}
	}

	private static ConfigurationLoadSnapshot ReadConfigurationSnapshot(ConfigurationLoadRequest request, CancellationToken token)
	{
		token.ThrowIfCancellationRequested();
		if (!ConfigurationFileExists(request.IniPath))
		{
			return new ConfigurationLoadSnapshot(Exists: false, string.Empty, string.Empty, null, string.Empty, string.Empty, Array.Empty<ConfigurationSetting>(), null);
		}
		Dictionary<string, Dictionary<string, string>> currentData = request.IniFile.ReadAll(token);
		PresetLoadResult presetState = PreparePresetState(request, currentData, token);
		token.ThrowIfCancellationRequested();
		Dictionary<string, Dictionary<string, string>> dictionary = request.IniFile.ReadAll(token);
		Dictionary<string, string> valueOrDefault = dictionary.GetValueOrDefault("General", new Dictionary<string, string>());
		List<ConfigurationSetting> list = new List<ConfigurationSetting>();
		bool flag = false;
		foreach (KeyValuePair<string, Dictionary<string, string>> item in dictionary)
		{
			token.ThrowIfCancellationRequested();
			if (item.Key.Equals("General", StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			if (item.Key.Equals("DEV", StringComparison.OrdinalIgnoreCase))
			{
				flag = true;
			}
			else if (!flag || request.DeveloperFeatures)
			{
				string valueOrDefault2 = item.Value.GetValueOrDefault("Name", item.Key);
				string fallbackName = valueOrDefault2;
				if (request.PluginIndex == 0)
				{
					string text = "Plugin_" + item.Key;
					string localized = text.GetLocalized();
					fallbackName = ((localized != text) ? localized : valueOrDefault2);
				}
				list.Add(new ConfigurationSetting(item.Key, valueOrDefault2, fallbackName, item.Value.GetValueOrDefault("Type", "string"), item.Value.GetValueOrDefault("Value", string.Empty), item.Value.GetValueOrDefault("help", string.Empty)));
			}
		}
		string valueOrDefault3 = valueOrDefault.GetValueOrDefault("Description");
		return new ConfigurationLoadSnapshot(Exists: true, valueOrDefault.GetValueOrDefault("Name", "PluginSettings_UnknownPlugin".GetLocalized()), string.IsNullOrWhiteSpace(valueOrDefault3) ? "PluginSettings_NoDescription".GetLocalized() : valueOrDefault3, valueOrDefault3, valueOrDefault.GetValueOrDefault("Developer", "PluginSettings_UnknownDeveloper".GetLocalized()), File.GetLastWriteTime(request.IniPath).ToString("yyyy-MM-dd HH:mm:ss"), list, presetState);
	}

	private string GetMainPluginFolderName()
	{
		if (!IsLightweightMode)
		{
			return "FuFuPlugin";
		}
		return "YuanShen-UnlockerLite";
	}

	private string GetMainPluginDirectory()
	{
		if (!IsLightweightMode)
		{
			return LightweightPluginService.MainPluginDir;
		}
		return LightweightPluginService.LitePluginDir;
	}

	private string GetMainPluginEnabledPath()
	{
		if (!IsLightweightMode)
		{
			return LightweightPluginService.MainPluginDllPath;
		}
		return LightweightPluginService.LitePluginDllPath;
	}

	private string GetMainPluginDisabledPath()
	{
		object obj;
		if (!IsLightweightMode)
		{
			obj = LightweightPluginService.FindMainPluginDisabledPath();
			if (obj == null)
			{
				return LightweightPluginService.MainPluginDisabledPath;
			}
		}
		else
		{
			obj = LightweightPluginService.FindLitePluginDisabledPath() ?? LightweightPluginService.LitePluginDisabledPath;
		}
		return (string)obj;
	}

	private static string GetFpsPluginDirectory()
	{
		return Path.Combine(AppContext.BaseDirectory, "Plugins", "FPS");
	}

	private static string GetFpsPluginEnabledPath()
	{
		return Path.Combine(AppContext.BaseDirectory, "Plugins", "FPS", "FPS.dll");
	}

	private static string GetFpsPluginDisabledPath()
	{
		string text = Path.Combine(AppContext.BaseDirectory, "Plugins", "FPS", "FPS.dll.disabled");
		if (File.Exists(text))
		{
			return text;
		}
		return Path.Combine(AppContext.BaseDirectory, "Plugins", "FPS", "FPS.disabled");
	}

	private void CheckPluginStates()
	{
		RefreshGameVersionBlockState();
		string fpsPluginEnabledPath = GetFpsPluginEnabledPath();
		string fpsPluginDisabledPath = GetFpsPluginDisabledPath();
		string mainPluginEnabledPath = GetMainPluginEnabledPath();
		string mainPluginDisabledPath = GetMainPluginDisabledPath();
		if (File.Exists(mainPluginEnabledPath) && File.Exists(mainPluginDisabledPath))
		{
			try
			{
				File.Delete(mainPluginDisabledPath);
			}
			catch
			{
			}
		}
		_isMainPluginEnabled = File.Exists(mainPluginEnabledPath);
		OnPropertyChanged("IsMainPluginEnabled");
		if (File.Exists(fpsPluginEnabledPath) && File.Exists(fpsPluginDisabledPath))
		{
			try
			{
				File.Delete(fpsPluginDisabledPath);
			}
			catch
			{
			}
		}
		bool flag = File.Exists(fpsPluginEnabledPath);
		if (_isFpsPluginEnabled != flag)
		{
			_isFpsPluginEnabled = flag;
			OnPropertyChanged("IsFpsPluginEnabled");
		}
		RefreshUIState();
	}

	private void RefreshGameVersionBlockState()
	{
		PluginGameVersionGuard service = App.GetService<PluginGameVersionGuard>();
		PluginGameVersionStatus pluginGameVersionStatus = service.Inspect(GetMainPluginDirectory());
		string disabledPath;
		if (pluginGameVersionStatus.IsBlocked && File.Exists(GetMainPluginEnabledPath()))
		{
			service.TryDisablePlugin(GetMainPluginDirectory(), null, out disabledPath);
		}
		PluginGameVersionStatus pluginGameVersionStatus2 = service.Inspect(GetFpsPluginDirectory());
		if (pluginGameVersionStatus2.IsBlocked && File.Exists(GetFpsPluginEnabledPath()))
		{
			service.TryDisablePlugin(GetFpsPluginDirectory(), null, out disabledPath);
		}
		_mainPluginVersionBlocked = pluginGameVersionStatus.IsBlocked;
		_mainPluginVersionBlockMessage = pluginGameVersionStatus.BlockMessage;
		_fpsPluginVersionBlocked = pluginGameVersionStatus2.IsBlocked;
		_fpsPluginVersionBlockMessage = pluginGameVersionStatus2.BlockMessage;
		OnPropertyChanged("OverlayWarningText");
	}

	private void ChangeMainPluginState(bool enable)
	{
		if (enable && ApplyGameVersionBlock(mainPlugin: true))
		{
			OnPropertyChanged("IsMainPluginEnabled");
			NotifyGameVersionBlocked(_mainPluginVersionBlockMessage);
			return;
		}
		if (enable && App.GetService<ConstraintService>().IsRestricted)
		{
			OnPropertyChanged("IsMainPluginEnabled");
			return;
		}
		if (enable && IsMainPluginDllMissing())
		{
			OnPropertyChanged("IsMainPluginEnabled");
			NotifyMainPluginDllMissing();
			return;
		}
		string mainPluginDirectory = GetMainPluginDirectory();
		string mainPluginEnabledPath = GetMainPluginEnabledPath();
		string mainPluginDisabledPath = GetMainPluginDisabledPath();
		if (!Directory.Exists(mainPluginDirectory))
		{
			Directory.CreateDirectory(mainPluginDirectory);
		}
		try
		{
			if (enable && File.Exists(mainPluginDisabledPath))
			{
				File.Move(mainPluginDisabledPath, mainPluginEnabledPath);
			}
			else if (!enable && File.Exists(mainPluginEnabledPath))
			{
				File.Move(mainPluginEnabledPath, mainPluginDisabledPath);
			}
			SetProperty(ref _isMainPluginEnabled, enable, "IsMainPluginEnabled");
			RefreshUIState();
		}
		catch (Exception ex)
		{
			OnPropertyChanged("IsMainPluginEnabled");
			string text = FileLockHelper.FindLockedFile(mainPluginEnabledPath, mainPluginDisabledPath);
			if (text != null)
			{
				NotifyLockedPluginFile(text);
			}
			else
			{
				WeakReferenceMessenger.Default.Send(new NotificationMessage("PluginSettings_StateSwitchFailedTitle".GetLocalized(), string.Format("PluginSettings_ModifyExtensionFailedDetail_Format".GetLocalized(), ex.Message), NotificationType.Error, 6000));
			}
		}
	}

	private void ChangeFpsPluginState(bool enable)
	{
		string fpsPluginEnabledPath = GetFpsPluginEnabledPath();
		string fpsPluginDisabledPath = GetFpsPluginDisabledPath();
		if (enable && ApplyGameVersionBlock(mainPlugin: false))
		{
			OnPropertyChanged("IsFpsPluginEnabled");
			NotifyGameVersionBlocked(_fpsPluginVersionBlockMessage);
			return;
		}
		if (enable && IsFpsPluginDllMissing())
		{
			OnPropertyChanged("IsFpsPluginEnabled");
			NotifyFpsPluginDllMissing();
			return;
		}
		try
		{
			if (enable && File.Exists(fpsPluginDisabledPath))
			{
				File.Move(fpsPluginDisabledPath, fpsPluginEnabledPath);
			}
			else if (!enable && File.Exists(fpsPluginEnabledPath))
			{
				File.Move(fpsPluginEnabledPath, fpsPluginDisabledPath);
			}
			SetProperty(ref _isFpsPluginEnabled, enable, "IsFpsPluginEnabled");
			RefreshUIState();
		}
		catch (Exception ex)
		{
			string text = FileLockHelper.FindLockedFile(fpsPluginEnabledPath, fpsPluginDisabledPath);
			if (text != null)
			{
				NotifyLockedPluginFile(text);
			}
			else
			{
				WeakReferenceMessenger.Default.Send(new NotificationMessage("PluginSettings_StateSwitchFailedTitle".GetLocalized(), string.Format("PluginSettings_ModifyExtensionFailedDetail_Format".GetLocalized(), ex.Message), NotificationType.Error, 6000));
			}
		}
	}

	private bool ApplyGameVersionBlock(bool mainPlugin)
	{
		PluginGameVersionGuard service = App.GetService<PluginGameVersionGuard>();
		PluginGameVersionStatus pluginGameVersionStatus = (mainPlugin ? service.Inspect(GetMainPluginDirectory()) : service.Inspect(GetFpsPluginDirectory()));
		if (mainPlugin)
		{
			_mainPluginVersionBlocked = pluginGameVersionStatus.IsBlocked;
			_mainPluginVersionBlockMessage = pluginGameVersionStatus.BlockMessage;
		}
		else
		{
			_fpsPluginVersionBlocked = pluginGameVersionStatus.IsBlocked;
			_fpsPluginVersionBlockMessage = pluginGameVersionStatus.BlockMessage;
		}
		OnPropertyChanged("OverlayWarningText");
		return pluginGameVersionStatus.IsBlocked;
	}

	private static void NotifyGameVersionBlocked(string message)
	{
		if (!string.IsNullOrEmpty(message))
		{
			WeakReferenceMessenger.Default.Send(new NotificationMessage("PluginGameVersion_BlockedTitle".GetLocalized(), message, NotificationType.Warning, 6000));
		}
	}

	private static void NotifyLockedPluginFile(string lockedFilePath)
	{
		WeakReferenceMessenger.Default.Send(new NotificationMessage(FileLockHelper.GetLockedFileTitle(), FileLockHelper.GetLockedFileMessage(lockedFilePath), NotificationType.Error, 8000));
	}

	private void NotifyMainPluginDllMissing()
	{
		bool isLightweightMode = IsLightweightMode;
		WeakReferenceMessenger.Default.Send(new NotificationMessage(isLightweightMode ? "LightweightMode_LiteMissing_Title".GetLocalized() : "Plugin_MainMissing_Title".GetLocalized(), isLightweightMode ? "LightweightMode_LiteMissing_Content".GetLocalized() : "Plugin_MainMissing_Content".GetLocalized(), NotificationType.Error, 6000));
	}

	private static void NotifyFpsPluginDllMissing()
	{
		WeakReferenceMessenger.Default.Send(new NotificationMessage("Fps_Missing_Title".GetLocalized(), "Fps_Missing_Content".GetLocalized(), NotificationType.Error, 6000));
	}

	public void RefreshPluginStates()
	{
		CheckPluginStates();
	}

	private void RefreshUIState()
	{
		OnPropertyChanged("SettingsOverlayVisibility");
		OnPropertyChanged("IsSettingsInteractable");
		OnPropertyChanged("OverlayWarningText");
		UpdatePaths();
	}

	private void UpdatePaths()
	{
		bool num = SelectedPluginIndex == 0 && IsLightweightMode;
		string text = ((SelectedPluginIndex == 0) ? GetMainPluginFolderName() : "FPS");
		_pluginDir = Path.Combine(AppContext.BaseDirectory, "Plugins", text);
		if (num)
		{
			_iniPath = LightweightPluginService.LitePluginConfigPath;
			_dllPath = LightweightPluginService.FindLitePluginDisabledPath() ?? LightweightPluginService.LitePluginDllPath;
		}
		else
		{
			_iniPath = Path.Combine(_pluginDir, "config.ini");
			if (SelectedPluginIndex == 0)
			{
				string text2 = Path.Combine(_pluginDir, "FufuLauncher.UnlockerIsland.dll");
				string text3 = Path.Combine(_pluginDir, "FufuLauncher.UnlockerIsland.disabled");
				_dllPath = (File.Exists(text3) ? text3 : text2);
			}
			else
			{
				string text4 = Path.Combine(_pluginDir, "FPS.dll");
				string fpsPluginDisabledPath = GetFpsPluginDisabledPath();
				_dllPath = (File.Exists(fpsPluginDisabledPath) ? fpsPluginDisabledPath : text4);
			}
		}
		_presetsDir = PluginPresetStorage.GetDirectory(text);
		if (!string.IsNullOrEmpty(_iniPath))
		{
			_iniFile = new IniFile(_iniPath);
		}
		else
		{
			_iniFile = null;
		}
		if (!Directory.Exists(_presetsDir))
		{
			try
			{
				Directory.CreateDirectory(_presetsDir);
			}
			catch (UnauthorizedAccessException)
			{
				_presetsDir = PluginPresetStorage.GetFallbackDirectory(text);
				Directory.CreateDirectory(_presetsDir);
			}
		}
	}

	public bool IsMainPluginDllMissing()
	{
		if (!File.Exists(GetMainPluginEnabledPath()))
		{
			return !File.Exists(GetMainPluginDisabledPath());
		}
		return false;
	}

	public bool IsFpsPluginDllMissing()
	{
		if (!File.Exists(GetFpsPluginEnabledPath()))
		{
			return !File.Exists(GetFpsPluginDisabledPath());
		}
		return false;
	}

	public bool IsPluginCorrupted()
	{
		if (File.Exists(_dllPath))
		{
			return new FileInfo(_dllPath).Length < 10240;
		}
		return false;
	}

	private static PresetLoadResult PreparePresetState(ConfigurationLoadRequest request, Dictionary<string, Dictionary<string, string>> currentData, CancellationToken cancellationToken)
	{
		List<PresetModel> list = new List<PresetModel>();
		List<NotificationMessage> list2 = new List<NotificationMessage>();
		string text = request.PresetsDirectory;
		bool includeLegacyMain = request.PluginIndex == 0 && !request.LightweightMode;
		string pluginFolderName = ((request.PluginIndex == 1) ? "FPS" : (request.LightweightMode ? "YuanShen-UnlockerLite" : "FuFuPlugin"));
		try
		{
			Directory.CreateDirectory(text);
		}
		catch (UnauthorizedAccessException)
		{
			text = PluginPresetStorage.GetFallbackDirectory(pluginFolderName);
			Directory.CreateDirectory(text);
		}
		cancellationToken.ThrowIfCancellationRequested();
		string text2 = string.Empty;
		if (File.Exists(request.DllPath))
		{
			try
			{
				using FileStream fileStream = File.OpenRead(request.DllPath);
				using SHA256 sHA = SHA256.Create();
				byte[] array = new byte[81920];
				int inputCount;
				while ((inputCount = fileStream.Read(array, 0, array.Length)) > 0)
				{
					cancellationToken.ThrowIfCancellationRequested();
					sHA.TransformBlock(array, 0, inputCount, null, 0);
				}
				sHA.TransformFinalBlock(Array.Empty<byte>(), 0, 0);
				text2 = Convert.ToHexString(sHA.Hash).ToLowerInvariant();
			}
			catch (OperationCanceledException)
			{
				throw;
			}
			catch
			{
			}
		}
		string path = Path.Combine(text, "active_state.json");
		string text3 = PluginPresetStorage.ReadActivePresetId(text, includeLegacyMain);
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		PresetModel presetModel = null;
		foreach (string item in PluginPresetStorage.EnumerateFiles(text, includeLegacyMain))
		{
			cancellationToken.ThrowIfCancellationRequested();
			if (Path.GetFileName(item).Equals("active_state.json", StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			try
			{
				PresetModel presetModel2 = JsonSerializer.Deserialize<PresetModel>(File.ReadAllText(item));
				if (presetModel2 == null || string.IsNullOrWhiteSpace(presetModel2.Id) || presetModel2.ConfigData == null || !hashSet.Add(presetModel2.Id))
				{
					continue;
				}
				presetModel2.FilePath = item;
				presetModel2.ConfigData = new Dictionary<string, Dictionary<string, string>>(presetModel2.ConfigData, StringComparer.OrdinalIgnoreCase);
				bool flag = presetModel2.ConfigData.Remove("General");
				string[] array2 = presetModel2.ConfigData.Keys.ToArray();
				foreach (string key in array2)
				{
					cancellationToken.ThrowIfCancellationRequested();
					Dictionary<string, string> value;
					if (presetModel2.ConfigData[key] == null)
					{
						presetModel2.ConfigData.Remove(key);
						flag = true;
					}
					else if (currentData.TryGetValue(key, out value) && presetModel2.ConfigData[key].GetValueOrDefault("Name") != value.GetValueOrDefault("Name"))
					{
						presetModel2.ConfigData[key] = new Dictionary<string, string>(value, StringComparer.OrdinalIgnoreCase);
						flag = true;
					}
				}
				if (presetModel2.DllHash != text2)
				{
					presetModel2.IsLocked = request.AutoCreatePresets;
					if (!presetModel2.IsLocked)
					{
						presetModel2.DllHash = text2;
						flag = true;
					}
				}
				else
				{
					presetModel2.IsLocked = false;
				}
				if (flag && !presetModel2.IsLocked)
				{
					WritePreparedPreset(presetModel2, list2, cancellationToken);
				}
				list.Add(presetModel2);
				if (presetModel2.Id == text3)
				{
					presetModel = presetModel2;
				}
			}
			catch (OperationCanceledException)
			{
				throw;
			}
			catch (Exception)
			{
			}
		}
		if (presetModel != null && presetModel.IsLocked)
		{
			list2.Add(new NotificationMessage("PluginSettings_PluginChangedTitle".GetLocalized(), "PluginSettings_PluginChangedPresetAutoCreated".GetLocalized(), NotificationType.Warning));
			presetModel = null;
		}
		if (presetModel == null)
		{
			Dictionary<string, Dictionary<string, string>> configData = currentData.Where<KeyValuePair<string, Dictionary<string, string>>>((KeyValuePair<string, Dictionary<string, string>> pair) => !pair.Key.Equals("General", StringComparison.OrdinalIgnoreCase)).ToDictionary<KeyValuePair<string, Dictionary<string, string>>, string, Dictionary<string, string>>((KeyValuePair<string, Dictionary<string, string>> pair) => pair.Key, (KeyValuePair<string, Dictionary<string, string>> pair) => new Dictionary<string, string>(pair.Value, StringComparer.OrdinalIgnoreCase), StringComparer.OrdinalIgnoreCase);
			presetModel = new PresetModel
			{
				Id = Guid.NewGuid().ToString(),
				Name = "PluginSettings_DefaultPreset".GetLocalized(),
				DllHash = text2,
				ConfigData = configData
			};
			presetModel.FilePath = Path.Combine(text, presetModel.Id + ".json");
			WritePreparedPreset(presetModel, list2, cancellationToken);
			list.Add(presetModel);
		}
		cancellationToken.ThrowIfCancellationRequested();
		try
		{
			File.WriteAllText(path, JsonSerializer.Serialize(new Dictionary<string, string> { ["ActiveId"] = presetModel.Id }));
		}
		catch (Exception ex5)
		{
			list2.Add(new NotificationMessage("PluginSettings_StateSaveFailedTitle".GetLocalized(), string.Format("PluginSettings_StateSaveFailedDetail_Format".GetLocalized(), ex5.Message), NotificationType.Error, 6000));
		}
		cancellationToken.ThrowIfCancellationRequested();
		try
		{
			Dictionary<string, Dictionary<string, string>> dictionary = new Dictionary<string, Dictionary<string, string>>(presetModel.ConfigData, StringComparer.OrdinalIgnoreCase);
			dictionary.Remove("General");
			request.IniFile.UpdateMultiple(dictionary, cancellationToken);
		}
		catch (OperationCanceledException)
		{
			throw;
		}
		catch (Exception ex7)
		{
			list2.Add(new NotificationMessage("PluginSettings_ConfigApplyFailedTitle".GetLocalized(), string.Format("PluginSettings_ConfigApplyFailedDetail_Format".GetLocalized(), ex7.Message), NotificationType.Error, 6000));
		}
		return new PresetLoadResult(text, list, presetModel, list2);
	}

	private static void WritePreparedPreset(PresetModel preset, List<NotificationMessage> notifications, CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();
		try
		{
			string contents = JsonSerializer.Serialize(preset, new JsonSerializerOptions
			{
				WriteIndented = true
			});
			cancellationToken.ThrowIfCancellationRequested();
			File.WriteAllText(preset.FilePath, contents);
		}
		catch (OperationCanceledException)
		{
			throw;
		}
		catch (Exception ex2)
		{
			notifications.Add(new NotificationMessage("PluginSettings_PresetSaveFailedTitle".GetLocalized(), string.Format("PluginSettings_PresetSaveFailedDetail_Format".GetLocalized(), ex2.Message), NotificationType.Error, 6000));
		}
	}

	private string GetTargetDllHash()
	{
		if (!File.Exists(_dllPath))
		{
			return string.Empty;
		}
		try
		{
			using SHA256 sHA = SHA256.Create();
			using FileStream inputStream = File.OpenRead(_dllPath);
			return BitConverter.ToString(sHA.ComputeHash(inputStream)).Replace("-", "").ToLowerInvariant();
		}
		catch
		{
			return string.Empty;
		}
	}

	private void ManagePresets(Dictionary<string, Dictionary<string, string>> currentIniData)
	{
		ConfigurationLoadRequest request = new ConfigurationLoadRequest(_iniFile, _iniPath, _dllPath, _presetsDir, SelectedPluginIndex, IsLightweightMode, _isDevFeaturesEnabled, IsAutoCreatePresetEnabled);
		ConfigurationPreparationGate.Wait();
		PresetLoadResult presetLoadResult;
		try
		{
			presetLoadResult = PreparePresetState(request, currentIniData, CancellationToken.None);
		}
		finally
		{
			ConfigurationPreparationGate.Release();
		}
		_presetsDir = presetLoadResult.Directory;
		AvailablePresets.Clear();
		foreach (PresetModel preset in presetLoadResult.Presets)
		{
			AvailablePresets.Add(preset);
		}
		CurrentPreset = presetLoadResult.CurrentPreset;
		foreach (NotificationMessage notification in presetLoadResult.Notifications)
		{
			WeakReferenceMessenger.Default.Send(notification);
		}
	}

	public void RestoreLocalDefaults()
	{
		if (HasLocalMainConfiguration && IsSettingsInteractable)
		{
			Dictionary<string, Dictionary<string, string>> dictionary = new IniFile(LocalFiles.Resolve("config.ini")).ReadAll();
			if (!dictionary.ContainsKey("General") || !dictionary.ContainsKey("TargetFps"))
			{
				throw new InvalidDataException("请从离线发布包恢复 LocalFiles/config.ini。");
			}
			PresetModel presetModel = CreateNewPreset($"本地默认 {DateTime.Now:yyyyMMdd-HHmmss}", dictionary, GetTargetDllHash());
			if (File.Exists(presetModel.FilePath))
			{
				SwitchPreset(presetModel);
			}
		}
	}

	public void ClearAllPresets()
	{
		try
		{
			bool flag = SelectedPluginIndex == 0 && !IsLightweightMode;
			string[] array = PluginPresetStorage.EnumerateFiles(_presetsDir, flag).ToArray();
			for (int i = 0; i < array.Length; i++)
			{
				File.Delete(array[i]);
			}
			string path = Path.Combine(_presetsDir, "active_state.json");
			if (File.Exists(path))
			{
				File.Delete(path);
			}
			if (flag)
			{
				string path2 = Path.Combine(_presetsDir, "FuFuPlugin", "active_state.json");
				if (File.Exists(path2))
				{
					File.Delete(path2);
				}
			}
			AvailablePresets.Clear();
			CurrentPreset = null;
		}
		catch (Exception ex)
		{
			WeakReferenceMessenger.Default.Send(new NotificationMessage("PluginSettings_ClearFailedTitle".GetLocalized(), string.Format("PluginSettings_ClearPresetFailedDetail_Format".GetLocalized(), ex.Message), NotificationType.Error, 6000));
		}
	}

	public PresetModel CreateNewPreset(string name, Dictionary<string, Dictionary<string, string>> data, string hash)
	{
		Dictionary<string, Dictionary<string, string>> dictionary = new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);
		foreach (KeyValuePair<string, Dictionary<string, string>> datum in data)
		{
			if (!datum.Key.Equals("General", StringComparison.OrdinalIgnoreCase))
			{
				dictionary[datum.Key] = new Dictionary<string, string>(datum.Value, StringComparer.OrdinalIgnoreCase);
			}
		}
		PresetModel presetModel = new PresetModel
		{
			Id = Guid.NewGuid().ToString(),
			Name = name,
			DllHash = hash,
			ConfigData = dictionary
		};
		presetModel.FilePath = Path.Combine(_presetsDir, presetModel.Id + ".json");
		SavePresetToFile(presetModel);
		AvailablePresets.Add(presetModel);
		return presetModel;
	}

	public bool RenamePreset(PresetModel preset, string name)
	{
		if (preset == null || string.IsNullOrWhiteSpace(name))
		{
			return false;
		}
		string text = name.Trim();
		if (preset.Name == text)
		{
			return true;
		}
		string name2 = preset.Name;
		preset.Name = text;
		if (SavePresetToFile(preset))
		{
			return true;
		}
		preset.Name = name2;
		return false;
	}

	private bool SavePresetToFile(PresetModel preset)
	{
		if (string.IsNullOrEmpty(preset.FilePath))
		{
			return false;
		}
		try
		{
			JsonSerializerOptions options = new JsonSerializerOptions
			{
				WriteIndented = true
			};
			File.WriteAllText(preset.FilePath, JsonSerializer.Serialize(preset, options));
			return true;
		}
		catch (Exception ex)
		{
			WeakReferenceMessenger.Default.Send(new NotificationMessage("PluginSettings_PresetSaveFailedTitle".GetLocalized(), string.Format("PluginSettings_PresetSaveFailedDetail_Format".GetLocalized(), ex.Message), NotificationType.Error, 6000));
			return false;
		}
	}

	private void SaveActiveState()
	{
		if (CurrentPreset == null)
		{
			return;
		}
		try
		{
			string path = Path.Combine(_presetsDir, "active_state.json");
			Dictionary<string, string> value = new Dictionary<string, string> { { "ActiveId", CurrentPreset.Id } };
			File.WriteAllText(path, JsonSerializer.Serialize(value));
		}
		catch (Exception ex)
		{
			WeakReferenceMessenger.Default.Send(new NotificationMessage("PluginSettings_StateSaveFailedTitle".GetLocalized(), string.Format("PluginSettings_StateSaveFailedDetail_Format".GetLocalized(), ex.Message), NotificationType.Error, 6000));
		}
	}

	private void ApplyPresetConfigToIni(PresetModel preset)
	{
		if (preset == null)
		{
			return;
		}
		Dictionary<string, Dictionary<string, string>> dictionary = new Dictionary<string, Dictionary<string, string>>(preset.ConfigData, StringComparer.OrdinalIgnoreCase);
		dictionary.Remove("General");
		ConfigurationPreparationGate.Wait();
		try
		{
			_iniFile.UpdateMultiple(dictionary);
		}
		finally
		{
			ConfigurationPreparationGate.Release();
		}
	}

	public void ApplyQuickFpsTargetFps(int fps)
	{
		if (SelectedPluginIndex != 0 || IsLightweightMode)
		{
			return;
		}
		PresetModel presetModel = CurrentPreset;
		if (presetModel?.ConfigData != null)
		{
			Dictionary<string, string> dictionary = presetModel.ConfigData.FirstOrDefault<KeyValuePair<string, Dictionary<string, string>>>((KeyValuePair<string, Dictionary<string, string>> item) => item.Key.Equals("TargetFps", StringComparison.OrdinalIgnoreCase)).Value;
			if (dictionary == null)
			{
				dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
				presetModel.ConfigData["TargetFps"] = dictionary;
			}
			string key = dictionary.Keys.FirstOrDefault((string text) => text.Equals("Value", StringComparison.OrdinalIgnoreCase)) ?? "Value";
			dictionary[key] = fps.ToString(CultureInfo.InvariantCulture);
		}
	}

	private void OnSettingValueChanged(string section, string key, string value)
	{
		if (CurrentPreset != null && !section.Equals("General", StringComparison.OrdinalIgnoreCase))
		{
			if (!CurrentPreset.ConfigData.ContainsKey(section))
			{
				CurrentPreset.ConfigData[section] = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			}
			CurrentPreset.ConfigData[section][key] = value;
			SavePresetToFile(CurrentPreset);
		}
	}

	public string GetPresetLockReason(PresetModel preset)
	{
		if (preset == null || !preset.IsLocked)
		{
			return string.Empty;
		}
		string targetDllHash = GetTargetDllHash();
		if (string.IsNullOrEmpty(preset.DllHash))
		{
			return "PluginSettings_PresetNoHashHint".GetLocalized();
		}
		if (string.IsNullOrEmpty(targetDllHash))
		{
			return "PluginSettings_PresetNoPluginHashHint".GetLocalized();
		}
		if (!string.Equals(preset.DllHash, targetDllHash, StringComparison.OrdinalIgnoreCase))
		{
			return "PluginSettings_PresetHashMismatchHint".GetLocalized();
		}
		return "PluginSettings_PresetLockedHint".GetLocalized();
	}

	public void ForceUnlockAndSwitchPreset(PresetModel targetPreset)
	{
		if (targetPreset != null)
		{
			targetPreset.DllHash = GetTargetDllHash();
			targetPreset.IsLocked = false;
			SavePresetToFile(targetPreset);
			SwitchPreset(targetPreset);
		}
	}

	public void SwitchPreset(PresetModel targetPreset)
	{
		if (targetPreset != null && !targetPreset.IsLocked)
		{
			CurrentPreset = targetPreset;
			SaveActiveState();
			try
			{
				ApplyPresetConfigToIni(CurrentPreset);
			}
			catch (Exception ex)
			{
				WeakReferenceMessenger.Default.Send(new NotificationMessage("PluginSettings_ConfigUpdateFailedTitle".GetLocalized(), string.Format("PluginSettings_SwitchPresetWriteFailedDetail_Format".GetLocalized(), ex.Message), NotificationType.Error, 6000));
			}
			LoadConfiguration();
			WeakReferenceMessenger.Default.Send(new NotificationMessage("PluginSettings_PresetSwitchedTitle".GetLocalized(), string.Format("PluginSettings_CurrentPresetDetail_Format".GetLocalized(), targetPreset.Name), NotificationType.Success, 3000));
		}
	}

	public void DeletePreset(PresetModel targetPreset)
	{
		if (targetPreset == null || string.IsNullOrEmpty(targetPreset.FilePath))
		{
			return;
		}
		try
		{
			if (File.Exists(targetPreset.FilePath))
			{
				File.Delete(targetPreset.FilePath);
			}
			AvailablePresets.Remove(targetPreset);
			if (CurrentPreset?.Id == targetPreset.Id)
			{
				LoadConfiguration();
			}
		}
		catch (Exception ex)
		{
			WeakReferenceMessenger.Default.Send(new NotificationMessage("PluginSettings_PresetDeleteFailedTitle".GetLocalized(), string.Format("PluginSettings_PresetDeleteFailedDetail_Format".GetLocalized(), ex.Message), NotificationType.Error, 6000));
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnSelectedPluginIndexChanged(int value)
	{
		ReloadConfigurationForCurrentTarget("switching target");
	}
}
