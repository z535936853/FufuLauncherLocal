using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Messaging;
using FufuLauncher.Helpers;
using FufuLauncher.Messages;
using FufuLauncher.Models;
using FufuLauncher.Services;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using WinRT;
using WinRT.FufuLauncherVtableClasses;

namespace FufuLauncher.ViewModels;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Data.INotifyPropertyChanged")]
[WinRTExposedType(typeof(FufuLauncher_Models_FufuCloudUigfUidItemWinRTTypeDetails))]
public class QuickFpsConfigurationViewModel : ObservableObject
{
	private readonly QuickFpsHotkeyService _quickFpsService;

	private bool _isApplyingSettings = true;

	[ObservableProperty]
	[NotifyPropertyChangedFor("IsAdminWarningVisible")]
	[NotifyPropertyChangedFor("AdminWarningVisibility")]
	private bool _isEnabled;

	[ObservableProperty]
	private bool _listenOnlyWhileGameRunning = true;

	[ObservableProperty]
	private bool _switchPresetsEnabled = true;

	[ObservableProperty]
	private bool _adjustEnabled = true;

	[ObservableProperty]
	private double _adjustStep = 10.0;

	[ObservableProperty]
	private VirtualKeyOption? _selectedIncreaseKey;

	[ObservableProperty]
	private VirtualKeyOption? _selectedDecreaseKey;

	[ObservableProperty]
	private bool _isReady;

	public ObservableCollection<VirtualKeyOption> KeyChoices { get; } = VirtualKeyCatalog.CreateQuickFpsOptions();

	public ObservableCollection<QuickFpsSlotItem> Slots { get; } = new ObservableCollection<QuickFpsSlotItem>();

	public QuickFpsSlotItem Slot1 => Slots[0];

	public QuickFpsSlotItem Slot2 => Slots[1];

	public QuickFpsSlotItem Slot3 => Slots[2];

	public QuickFpsSlotItem Slot4 => Slots[3];

	public QuickFpsSlotItem Slot5 => Slots[4];

	public bool IsAdminWarningVisible
	{
		get
		{
			if (IsEnabled)
			{
				return !SystemEnvironmentHelper.IsRunningAsAdministrator();
			}
			return false;
		}
	}

	public Visibility AdminWarningVisibility
	{
		get
		{
			if (!IsAdminWarningVisible)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsEnabled
	{
		get
		{
			return _isEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsEnabled);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsAdminWarningVisible);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AdminWarningVisibility);
				_isEnabled = value;
				OnIsEnabledChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsEnabled);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsAdminWarningVisible);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AdminWarningVisibility);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool ListenOnlyWhileGameRunning
	{
		get
		{
			return _listenOnlyWhileGameRunning;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_listenOnlyWhileGameRunning, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ListenOnlyWhileGameRunning);
				_listenOnlyWhileGameRunning = value;
				OnListenOnlyWhileGameRunningChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ListenOnlyWhileGameRunning);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool SwitchPresetsEnabled
	{
		get
		{
			return _switchPresetsEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_switchPresetsEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SwitchPresetsEnabled);
				_switchPresetsEnabled = value;
				OnSwitchPresetsEnabledChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SwitchPresetsEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool AdjustEnabled
	{
		get
		{
			return _adjustEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_adjustEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AdjustEnabled);
				_adjustEnabled = value;
				OnAdjustEnabledChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AdjustEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public double AdjustStep
	{
		get
		{
			return _adjustStep;
		}
		set
		{
			if (!EqualityComparer<double>.Default.Equals(_adjustStep, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AdjustStep);
				_adjustStep = value;
				OnAdjustStepChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AdjustStep);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public VirtualKeyOption? SelectedIncreaseKey
	{
		get
		{
			return _selectedIncreaseKey;
		}
		set
		{
			if (!EqualityComparer<VirtualKeyOption>.Default.Equals(_selectedIncreaseKey, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SelectedIncreaseKey);
				_selectedIncreaseKey = value;
				OnSelectedIncreaseKeyChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SelectedIncreaseKey);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public VirtualKeyOption? SelectedDecreaseKey
	{
		get
		{
			return _selectedDecreaseKey;
		}
		set
		{
			if (!EqualityComparer<VirtualKeyOption>.Default.Equals(_selectedDecreaseKey, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SelectedDecreaseKey);
				_selectedDecreaseKey = value;
				OnSelectedDecreaseKeyChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SelectedDecreaseKey);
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

	public QuickFpsConfigurationViewModel(QuickFpsHotkeyService quickFpsService)
	{
		_quickFpsService = quickFpsService;
		for (int i = 0; i < 5; i++)
		{
			QuickFpsSlotItem quickFpsSlotItem = new QuickFpsSlotItem(i + 1, KeyChoices);
			quickFpsSlotItem.PropertyChanged += OnSlotPropertyChanged;
			Slots.Add(quickFpsSlotItem);
		}
		WeakReferenceMessenger.Default.Register(this, delegate(object _, QuickFpsSettingsChangedMessage message)
		{
			Dispatch(delegate
			{
				ApplySettings(message.Value);
			});
		});
	}

	public void Load()
	{
		ApplySettings(_quickFpsService.Settings);
	}

	private void ApplySettings(QuickFpsSettings settings)
	{
		_isApplyingSettings = true;
		try
		{
			IsEnabled = settings.Enabled;
			ListenOnlyWhileGameRunning = settings.ListenOnlyWhileGameRunning;
			SwitchPresetsEnabled = settings.SwitchPresetsEnabled;
			AdjustEnabled = settings.AdjustEnabled;
			AdjustStep = settings.AdjustStep;
			SelectedIncreaseKey = FindKeyOption(settings.IncreaseKey);
			SelectedDecreaseKey = FindKeyOption(settings.DecreaseKey);
			for (int i = 0; i < Slots.Count && i < 5; i++)
			{
				Slots[i].Fps = settings.SlotFps[i];
				Slots[i].SelectedKey = FindKeyOption(settings.SlotKeys[i]);
			}
		}
		finally
		{
			_isApplyingSettings = false;
		}
		IsReady = true;
		OnPropertyChanged("IsAdminWarningVisible");
		OnPropertyChanged("AdminWarningVisibility");
	}

	private VirtualKeyOption? FindKeyOption(int keyCode)
	{
		return KeyChoices.FirstOrDefault((VirtualKeyOption option) => option.KeyCode == keyCode);
	}

	private void OnSlotPropertyChanged(object? sender, PropertyChangedEventArgs e)
	{
		string propertyName = e.PropertyName;
		if ((propertyName == "Fps" || propertyName == "SelectedKey") ? true : false)
		{
			if (e.PropertyName == "Fps" && sender is QuickFpsSlotItem quickFpsSlotItem && !double.IsFinite(quickFpsSlotItem.Fps))
			{
				RevertToStoredSettings();
			}
			else if (!(e.PropertyName == "SelectedKey") || !(sender is QuickFpsSlotItem { SelectedKey: null }))
			{
				SaveAsync();
			}
		}
	}

	private void RevertToStoredSettings()
	{
		if (!_isApplyingSettings)
		{
			ApplySettings(_quickFpsService.Settings);
		}
	}

	private async Task SaveAsync()
	{
		if (_isApplyingSettings || !IsReady)
		{
			return;
		}
		QuickFpsSettings quickFpsSettings = new QuickFpsSettings
		{
			Enabled = IsEnabled,
			ListenOnlyWhileGameRunning = ListenOnlyWhileGameRunning,
			SwitchPresetsEnabled = SwitchPresetsEnabled,
			AdjustEnabled = AdjustEnabled,
			AdjustStep = ToInt(AdjustStep, 10, 1),
			IncreaseKey = ToKey(SelectedIncreaseKey, 38),
			DecreaseKey = ToKey(SelectedDecreaseKey, 40),
			SlotFps = new int[5],
			SlotKeys = new int[5]
		};
		for (int i = 0; i < 5 && i < Slots.Count; i++)
		{
			quickFpsSettings.SlotFps[i] = ToInt(Slots[i].Fps, 60, 1);
			quickFpsSettings.SlotKeys[i] = Slots[i].SelectedKey?.KeyCode ?? 0;
		}
		try
		{
			await _quickFpsService.UpdateSettingsAsync(quickFpsSettings);
		}
		catch (Exception)
		{
		}
	}

	private static int ToInt(double value, int fallback, int minimum)
	{
		if (!double.IsFinite(value))
		{
			return fallback;
		}
		return (int)Math.Clamp(Math.Round(value), minimum, 100000.0);
	}

	private static int ToKey(VirtualKeyOption? option, int fallback)
	{
		int num = option?.KeyCode ?? (-1);
		if (num < 0 || num >= 256)
		{
			return fallback;
		}
		return num;
	}

	private static void Dispatch(Action action)
	{
		DispatcherQueue dispatcherQueue = App.MainWindow?.DispatcherQueue;
		if (dispatcherQueue == null || dispatcherQueue.HasThreadAccess)
		{
			action();
			return;
		}
		dispatcherQueue.TryEnqueue(delegate
		{
			action();
		});
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsEnabledChanged(bool value)
	{
		SaveAsync();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnListenOnlyWhileGameRunningChanged(bool value)
	{
		SaveAsync();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnSwitchPresetsEnabledChanged(bool value)
	{
		SaveAsync();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnAdjustEnabledChanged(bool value)
	{
		SaveAsync();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnAdjustStepChanged(double value)
	{
		if (!double.IsFinite(value))
		{
			RevertToStoredSettings();
		}
		else
		{
			SaveAsync();
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnSelectedIncreaseKeyChanged(VirtualKeyOption? value)
	{
		SaveAsync();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnSelectedDecreaseKeyChanged(VirtualKeyOption? value)
	{
		SaveAsync();
	}
}
