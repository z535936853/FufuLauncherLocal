using System.ComponentModel;

namespace FufuLauncher.Models;

public sealed class PluginConfigInfoItem : INotifyPropertyChanged
{
	private string _value;

	public string Key { get; }

	public string RawValue { get; }

	public string Value
	{
		get
		{
			return _value;
		}
		private set
		{
			if (!(_value == value))
			{
				_value = value;
				this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Value"));
			}
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	public PluginConfigInfoItem(string key, string value)
	{
		_value = value;
		Key = key;
		RawValue = value;
		base._002Ector();
	}

	public void ApplyTranslatedValue(string? translatedValue)
	{
		Value = (string.IsNullOrWhiteSpace(translatedValue) ? RawValue : translatedValue.Trim());
	}
}
