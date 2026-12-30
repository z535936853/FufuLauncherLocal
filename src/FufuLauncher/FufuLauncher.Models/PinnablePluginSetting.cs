using CommunityToolkit.Mvvm.ComponentModel;
using FufuLauncher.Helpers;

namespace FufuLauncher.Models;

public abstract class PinnablePluginSetting : ObservableObject
{
	private bool _isPinned;

	public bool IsPinned
	{
		get
		{
			return _isPinned;
		}
		set
		{
			if (SetProperty(ref _isPinned, value, "IsPinned"))
			{
				OnPropertyChanged("PinGlyph");
				OnPropertyChanged("PinOpacity");
				OnPropertyChanged("PinTooltip");
			}
		}
	}

	public string PinGlyph
	{
		get
		{
			if (!IsPinned)
			{
				return "\ue734";
			}
			return "\ue735";
		}
	}

	public double PinOpacity
	{
		get
		{
			if (!IsPinned)
			{
				return 0.5;
			}
			return 0.95;
		}
	}

	public string PinTooltip
	{
		get
		{
			if (!IsPinned)
			{
				return "PinSettingTooltip".GetLocalized();
			}
			return "UnpinSettingTooltip".GetLocalized();
		}
	}
}
