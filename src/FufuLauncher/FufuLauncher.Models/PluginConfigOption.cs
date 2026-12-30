using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json;
using FufuLauncher.Helpers;
using FufuLauncher.ViewModels;

namespace FufuLauncher.Models;

public sealed class PluginConfigOption : PinnablePluginSetting
{
	private sealed record ChoiceMetadata(string? Value, string? Label);

	private string _value;

	private readonly IReadOnlyList<PluginConfigChoice> _staticChoices = Array.Empty<PluginConfigChoice>();

	private IReadOnlyList<PluginConfigChoice> _choices = Array.Empty<PluginConfigChoice>();

	private GamepadFamilies _gamepadFamilies;

	private bool _refreshingChoices;

	private bool _useKeyListInput = true;

	private string _displayName;

	private string _description;

	public string SectionName { get; }

	public string RawDisplayName { get; }

	public string RawDescription { get; }

	public string DisplayName
	{
		get
		{
			return _displayName;
		}
		private set
		{
			if (SetProperty(ref _displayName, value, "DisplayName"))
			{
				OnPropertyChanged("ToolTipText");
			}
		}
	}

	public string Description
	{
		get
		{
			return _description;
		}
		private set
		{
			if (SetProperty(ref _description, value, "Description"))
			{
				OnPropertyChanged("HasDescription");
				OnPropertyChanged("HeaderTextMaxWidth");
			}
		}
	}

	public string ToolTipText
	{
		get
		{
			if (!(DisplayName == SectionName))
			{
				return DisplayName + "\n" + SectionName;
			}
			return DisplayName;
		}
	}

	public PluginConfigValueKind Kind { get; }

	public bool HasDescription => !string.IsNullOrWhiteSpace(Description);

	public double HeaderTextMaxWidth => HasDescription ? 192 : 216;

	public bool UsesGamepadChoices { get; }

	public IReadOnlyList<PluginConfigChoice> Choices => _choices;

	public bool ShowChoiceList
	{
		get
		{
			if (Kind == PluginConfigValueKind.Key)
			{
				return _useKeyListInput;
			}
			return true;
		}
	}

	public bool ShowKeyNumber
	{
		get
		{
			if (Kind == PluginConfigValueKind.Key)
			{
				return !_useKeyListInput;
			}
			return false;
		}
	}

	public PluginConfigChoice? SelectedChoice
	{
		get
		{
			return _choices.FirstOrDefault((PluginConfigChoice choice) => Identity(choice.Value) == Identity(Value));
		}
		set
		{
			if (!_refreshingChoices && !(value == null) && _choices.Contains<PluginConfigChoice>(value) && !(Identity(value.Value) == Identity(Value)))
			{
				Value = value.Value;
			}
		}
	}

	public double KeyNumberValue
	{
		get
		{
			if (!int.TryParse(Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
			{
				return double.NaN;
			}
			return result;
		}
		set
		{
			if (double.IsFinite(value) && !(value < -2147483648.0) && !(value > 2147483647.0))
			{
				int num = (int)Math.Round(value);
				if ((double)num != KeyNumberValue)
				{
					Value = num.ToString(CultureInfo.InvariantCulture);
				}
			}
		}
	}

	public double Minimum
	{
		get
		{
			if (Kind != PluginConfigValueKind.Integer)
			{
				return double.MinValue;
			}
			return -2147483648.0;
		}
	}

	public double Maximum
	{
		get
		{
			if (Kind != PluginConfigValueKind.Integer)
			{
				return double.MaxValue;
			}
			return 2147483647.0;
		}
	}

	public double SmallChange
	{
		get
		{
			if (Kind != PluginConfigValueKind.Number)
			{
				return 1.0;
			}
			return 0.1;
		}
	}

	public string Value
	{
		get
		{
			return _value;
		}
		set
		{
			if (!SetProperty(ref _value, value, "Value"))
			{
				return;
			}
			OnPropertyChanged("BooleanValue");
			OnPropertyChanged("NumberValue");
			OnPropertyChanged("KeyNumberValue");
			PluginConfigValueKind kind = Kind;
			if ((uint)(kind - 4) <= 1u)
			{
				if (_choices.Any((PluginConfigChoice choice) => Identity(choice.Value) == Identity(Value)))
				{
					OnPropertyChanged("SelectedChoice");
				}
				else
				{
					RefreshChoices();
				}
			}
		}
	}

	public bool BooleanValue
	{
		get
		{
			switch (Value.Trim().ToLowerInvariant())
			{
			case "1":
			case "true":
			case "yes":
			case "on":
				return true;
			default:
				return false;
			}
		}
		set
		{
			if (value != BooleanValue)
			{
				Value = (value ? "1" : "0");
			}
		}
	}

	public double NumberValue
	{
		get
		{
			if (!double.TryParse(Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var result) && !double.TryParse(Value, NumberStyles.Float, CultureInfo.CurrentCulture, out result))
			{
				return double.NaN;
			}
			if (!double.IsFinite(result) || !(result >= Minimum) || !(result <= Maximum))
			{
				return double.NaN;
			}
			return result;
		}
		set
		{
			if (double.IsFinite(value) && !(value < Minimum) && !(value > Maximum) && value != NumberValue)
			{
				Value = ((Kind == PluginConfigValueKind.Integer) ? Math.Truncate(value).ToString("0", CultureInfo.InvariantCulture) : value.ToString("G", CultureInfo.InvariantCulture));
				if (Kind == PluginConfigValueKind.Integer && value != NumberValue)
				{
					OnPropertyChanged("NumberValue");
				}
			}
		}
	}

	internal PluginConfigOption(string sectionName, string name, string type, string description, string value, string optionsSource = "", string optionsJson = "")
	{
		SectionName = sectionName;
		RawDisplayName = (string.IsNullOrWhiteSpace(name) ? sectionName : name);
		RawDescription = description ?? string.Empty;
		_displayName = RawDisplayName;
		_description = RawDescription;
		PluginConfigValueKind pluginConfigValueKind;
		switch (type.Trim().ToLowerInvariant())
		{
		case "bool":
		case "boolean":
			pluginConfigValueKind = PluginConfigValueKind.Boolean;
			break;
		case "integer":
		case "int":
			pluginConfigValueKind = PluginConfigValueKind.Integer;
			break;
		case "decimal":
		case "double":
		case "number":
		case "float":
			pluginConfigValueKind = PluginConfigValueKind.Number;
			break;
		case "key":
			pluginConfigValueKind = PluginConfigValueKind.Key;
			break;
		case "enum":
			pluginConfigValueKind = PluginConfigValueKind.Enumeration;
			break;
		default:
			pluginConfigValueKind = PluginConfigValueKind.Text;
			break;
		}
		Kind = pluginConfigValueKind;
		_value = value;
		UsesGamepadChoices = Kind == PluginConfigValueKind.Enumeration && optionsSource.Trim().Equals("gamepad", StringComparison.OrdinalIgnoreCase);
		if (Kind == PluginConfigValueKind.Enumeration && !UsesGamepadChoices)
		{
			_staticChoices = ParseChoices(optionsJson);
			if (!string.IsNullOrWhiteSpace(optionsSource) || _staticChoices.Count == 0)
			{
				Kind = PluginConfigValueKind.Text;
			}
		}
		pluginConfigValueKind = Kind;
		if ((uint)(pluginConfigValueKind - 4) <= 1u)
		{
			RefreshChoices();
		}
	}

	public void ApplyTranslatedText(string? displayName, string? description)
	{
		DisplayName = (string.IsNullOrWhiteSpace(displayName) ? RawDisplayName : displayName.Trim());
		Description = (string.IsNullOrWhiteSpace(description) ? RawDescription : description.Trim());
	}

	public void SetKeyInputMode(bool useList)
	{
		if (_useKeyListInput != useList)
		{
			_useKeyListInput = useList;
			OnPropertyChanged("ShowChoiceList");
			OnPropertyChanged("ShowKeyNumber");
		}
	}

	public void SetConnectedGamepads(GamepadFamilies families)
	{
		if (UsesGamepadChoices && _gamepadFamilies != families)
		{
			_gamepadFamilies = families;
			RefreshChoices();
		}
	}

	private string Identity(string value)
	{
		if (!UsesGamepadChoices)
		{
			if (Kind != PluginConfigValueKind.Key || !int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
			{
				return value;
			}
			return result.ToString(CultureInfo.InvariantCulture);
		}
		return GamepadButtonCatalog.Role(value).ToUpperInvariant();
	}

	private void RefreshChoices()
	{
		_refreshingChoices = true;
		try
		{
			List<PluginConfigChoice> list = ((Kind == PluginConfigValueKind.Key) ? VirtualKeyCatalog.Keys.Select((VirtualKeyOption key) => new PluginConfigChoice(key.KeyCode.ToString(CultureInfo.InvariantCulture), key.KeyName)).ToList() : (UsesGamepadChoices ? GamepadButtonCatalog.Create(_gamepadFamilies) : _staticChoices).ToList());
			if (!list.Any((PluginConfigChoice choice) => Identity(choice.Value) == Identity(Value)))
			{
				list.Add(new PluginConfigChoice(Value, (Kind == PluginConfigValueKind.Key) ? ("Custom(" + Value + ")") : Value));
			}
			_choices = list;
			OnPropertyChanged("Choices");
			OnPropertyChanged("SelectedChoice");
		}
		finally
		{
			_refreshingChoices = false;
		}
	}

	private static IReadOnlyList<PluginConfigChoice> ParseChoices(string json)
	{
		try
		{
			return (from entry in JsonSerializer.Deserialize<List<ChoiceMetadata>>(json, new JsonSerializerOptions
				{
					PropertyNameCaseInsensitive = true
				})?.Where((ChoiceMetadata entry) => (object)entry != null && entry.Value != null && !entry.Value.Contains('\r') && !entry.Value.Contains('\n'))
				select new PluginConfigChoice(entry.Value, string.IsNullOrEmpty(entry.Label) ? entry.Value : entry.Label)).DistinctBy<PluginConfigChoice, string>((PluginConfigChoice entry) => entry.Value, StringComparer.Ordinal).ToArray() ?? Array.Empty<PluginConfigChoice>();
		}
		catch (JsonException)
		{
			return Array.Empty<PluginConfigChoice>();
		}
	}
}
