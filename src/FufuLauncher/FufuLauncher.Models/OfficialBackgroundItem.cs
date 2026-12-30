using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using FufuLauncher.Helpers;
using Microsoft.UI.Xaml;
using WinRT;
using WinRT.FufuLauncherVtableClasses;

namespace FufuLauncher.Models;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Data.INotifyPropertyChanged")]
[WinRTExposedType(typeof(FufuLauncher_Models_FufuCloudUigfUidItemWinRTTypeDetails))]
public class OfficialBackgroundItem : ObservableObject
{
	[ObservableProperty]
	[NotifyPropertyChangedFor("CurrentBadgeVisibility")]
	private bool _isCurrent;

	[ObservableProperty]
	[NotifyPropertyChangedFor("BusyVisibility")]
	private bool _isBusy;

	public string Url { get; set; } = string.Empty;

	public string ThumbnailUrl { get; set; } = string.Empty;

	public bool IsVideo { get; set; }

	public bool IsVideoPoster { get; set; }

	public string TypeText
	{
		get
		{
			if (!IsVideo)
			{
				if (!IsVideoPoster)
				{
					return "OfficialBgWindow_TypeImage".GetLocalized();
				}
				return "OfficialBgWindow_TypePoster".GetLocalized();
			}
			return "OfficialBgWindow_TypeVideo".GetLocalized();
		}
	}

	public Visibility CurrentBadgeVisibility
	{
		get
		{
			if (!IsCurrent)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility BusyVisibility
	{
		get
		{
			if (!IsBusy)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsCurrent
	{
		get
		{
			return _isCurrent;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isCurrent, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsCurrent);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CurrentBadgeVisibility);
				_isCurrent = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsCurrent);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CurrentBadgeVisibility);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsBusy
	{
		get
		{
			return _isBusy;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isBusy, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsBusy);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.BusyVisibility);
				_isBusy = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsBusy);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.BusyVisibility);
			}
		}
	}
}
