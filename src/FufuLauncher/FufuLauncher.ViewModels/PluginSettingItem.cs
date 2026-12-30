using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using CommunityToolkit.Mvvm.Messaging;
using FufuLauncher.Helpers;
using FufuLauncher.Messages;
using FufuLauncher.Models;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;

namespace FufuLauncher.ViewModels;

public class PluginSettingItem : PinnablePluginSetting
{
	private readonly IniFile _iniFile;

	private readonly Action<string, string, string> _onValueChanged;

	private readonly Func<bool>? _canChangeValue;

	private string _displayName;

	private bool _isSelected;

	private string _rawValue;

	private static readonly ObservableCollection<VirtualKeyOption> _availableKeys = VirtualKeyCatalog.Keys;

	private bool _useKeyListInput;

	public string SectionKey { get; }

	public string RawDisplayName { get; }

	public string DisplayName
	{
		get
		{
			return _displayName;
		}
		private set
		{
			SetProperty(ref _displayName, value, "DisplayName");
		}
	}

	public string Type { get; }

	public string HelpUrl { get; }

	public Visibility HelpVisibility
	{
		get
		{
			if (string.IsNullOrEmpty(HelpUrl))
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility GifImageVisibility
	{
		get
		{
			if (string.IsNullOrEmpty(HelpUrl))
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility GifErrorVisibility => Visibility.Collapsed;

	public bool IsSelected
	{
		get
		{
			return _isSelected;
		}
		set
		{
			if (SetProperty(ref _isSelected, value, "IsSelected"))
			{
				OnPropertyChanged("SelectionMarkVisibility");
			}
		}
	}

	public Visibility SelectionMarkVisibility
	{
		get
		{
			if (!IsSelected)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public ObservableCollection<VirtualKeyOption> AvailableKeys => _availableKeys;

	public ImageSource HelpImageSource
	{
		get
		{
			if (string.IsNullOrEmpty(HelpUrl))
			{
				return null;
			}
			try
			{
				string uriString = HelpUrl;
				if (!Uri.IsWellFormedUriString(HelpUrl, UriKind.Absolute) && !Path.IsPathRooted(HelpUrl))
				{
					uriString = Path.Combine(AppContext.BaseDirectory, HelpUrl);
				}
				return new BitmapImage(new Uri(uriString));
			}
			catch
			{
				return null;
			}
		}
	}

	public int? KeyValue
	{
		get
		{
			int result;
			return int.TryParse(_rawValue, out result) ? result : 0;
		}
		set
		{
			if (!value.HasValue)
			{
				return;
			}
			Func<bool>? canChangeValue = _canChangeValue;
			if ((canChangeValue != null && !canChangeValue()) || value == KeyValue)
			{
				return;
			}
			string text = value.Value.ToString();
			if (!(_rawValue != text))
			{
				return;
			}
			string rawValue = _rawValue;
			_rawValue = text;
			if (EnsureKeyOption(value.Value))
			{
				WeakReferenceMessenger.Default.Send(new NotificationMessage("PluginSettings_InternalViewRefreshed".GetLocalized(), string.Format("PluginSettings_AddedUnknownKey_Format".GetLocalized(), value), NotificationType.Success, 3000));
				DispatcherQueue forCurrentThread = DispatcherQueue.GetForCurrentThread();
				if (forCurrentThread != null)
				{
					forCurrentThread.TryEnqueue(delegate
					{
						OnPropertyChanged("KeyValue");
						OnPropertyChanged("KeyNumberValue");
					});
				}
				else
				{
					OnPropertyChanged("KeyValue");
					OnPropertyChanged("KeyNumberValue");
				}
			}
			else
			{
				OnPropertyChanged("KeyValue");
				OnPropertyChanged("KeyNumberValue");
			}
			UpdatePhysicalConfig(text, rawValue, "KeyValue");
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
			if (SetProperty(ref _useKeyListInput, value, "UseKeyListInput"))
			{
				OnPropertyChanged("KeyListVisibility");
				OnPropertyChanged("KeyNumberVisibility");
			}
		}
	}

	public Visibility KeyListVisibility
	{
		get
		{
			if (!UseKeyListInput)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility KeyNumberVisibility
	{
		get
		{
			if (!UseKeyListInput)
			{
				return Visibility.Visible;
			}
			return Visibility.Collapsed;
		}
	}

	public double KeyNumberValue
	{
		get
		{
			return KeyValue.GetValueOrDefault();
		}
		set
		{
			if (double.IsFinite(value) && !(value < -2147483648.0) && !(value > 2147483647.0))
			{
				KeyValue = (int)Math.Round(value);
			}
		}
	}

	public bool BoolValue
	{
		get
		{
			if (!(_rawValue == "1"))
			{
				return _rawValue.Equals("true", StringComparison.OrdinalIgnoreCase);
			}
			return true;
		}
		set
		{
			Func<bool>? canChangeValue = _canChangeValue;
			if ((canChangeValue == null || canChangeValue()) && value != BoolValue)
			{
				string text = (value ? "1" : "0");
				if (_rawValue != text)
				{
					string rawValue = _rawValue;
					_rawValue = text;
					OnPropertyChanged("BoolValue");
					UpdatePhysicalConfig(text, rawValue, "BoolValue");
				}
			}
		}
	}

	public double FloatValue
	{
		get
		{
			if (!double.TryParse(_rawValue, out var result))
			{
				return 0.0;
			}
			return result;
		}
		set
		{
			Func<bool>? canChangeValue = _canChangeValue;
			if ((canChangeValue == null || canChangeValue()) && double.IsFinite(value) && value != FloatValue)
			{
				string text = value.ToString("G");
				if (_rawValue != text)
				{
					string rawValue = _rawValue;
					_rawValue = text;
					OnPropertyChanged("FloatValue");
					UpdatePhysicalConfig(text, rawValue, "FloatValue");
				}
			}
		}
	}

	public string StringValue
	{
		get
		{
			return _rawValue;
		}
		set
		{
			Func<bool>? canChangeValue = _canChangeValue;
			if ((canChangeValue == null || canChangeValue()) && _rawValue != value)
			{
				string rawValue = _rawValue;
				_rawValue = value;
				OnPropertyChanged("StringValue");
				UpdatePhysicalConfig(value, rawValue, "StringValue");
			}
		}
	}

	public void ApplyTranslatedDisplayName(string? displayName)
	{
		DisplayName = (string.IsNullOrWhiteSpace(displayName) ? RawDisplayName : displayName.Trim());
	}

	public PluginSettingItem(IniFile iniFile, string sectionKey, string displayName, string type, string value, string helpUrl, Action<string, string, string> onValueChanged, bool useKeyListInput, Func<bool>? canChangeValue = null)
	{
		_iniFile = iniFile;
		SectionKey = sectionKey;
		RawDisplayName = displayName ?? string.Empty;
		_displayName = RawDisplayName;
		Type = type;
		_rawValue = value;
		HelpUrl = helpUrl;
		_onValueChanged = onValueChanged;
		_canChangeValue = canChangeValue;
		_useKeyListInput = useKeyListInput;
		if (string.Equals(Type, "key", StringComparison.OrdinalIgnoreCase) && int.TryParse(_rawValue, out var result))
		{
			EnsureKeyOption(result);
		}
	}

	public PluginSettingItem(IniFile iniFile, string sectionKey, string displayName, string type, string value, Action<string, string, string> onValueChanged, bool useKeyListInput, Func<bool>? canChangeValue = null)
	{
		_iniFile = iniFile;
		SectionKey = sectionKey;
		RawDisplayName = displayName ?? string.Empty;
		_displayName = RawDisplayName;
		Type = type;
		_rawValue = value;
		_onValueChanged = onValueChanged;
		_canChangeValue = canChangeValue;
		_useKeyListInput = useKeyListInput;
		if (string.Equals(Type, "key", StringComparison.OrdinalIgnoreCase) && int.TryParse(_rawValue, out var result))
		{
			EnsureKeyOption(result);
		}
	}

	public void SetKeyInputMode(bool useKeyListInput)
	{
		UseKeyListInput = useKeyListInput;
	}

	private void UpdatePhysicalConfig(string newValue, string previousValue, string propertyName)
	{
		try
		{
			_iniFile.WriteValue(SectionKey, "Value", newValue);
			_onValueChanged?.Invoke(SectionKey, "Value", newValue);
		}
		catch (Exception ex)
		{
			_rawValue = previousValue;
			OnPropertyChanged(propertyName);
			WeakReferenceMessenger.Default.Send(new NotificationMessage("PluginSettings_SaveFailedTitle".GetLocalized(), string.Format("PluginSettings_ApplyFailedDetail_Format".GetLocalized(), ex.Message), NotificationType.Error, 6000));
		}
	}

	private static bool EnsureKeyOption(int keyCode)
	{
		if (keyCode <= 0)
		{
			return false;
		}
		if (_availableKeys.Any((VirtualKeyOption k) => k.KeyCode == keyCode))
		{
			return false;
		}
		_availableKeys.Add(new VirtualKeyOption
		{
			KeyCode = keyCode,
			KeyName = $"Custom({keyCode})"
		});
		return true;
	}
}
