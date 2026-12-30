using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using Microsoft.UI.Xaml;
using WinRT;
using WinRT.FufuLauncherVtableClasses;

namespace FufuLauncher.ViewModels;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Data.INotifyPropertyChanged")]
[WinRTExposedType(typeof(FufuLauncher_Models_FufuCloudUigfUidItemWinRTTypeDetails))]
public class LanguageOption : ObservableObject
{
	[ObservableProperty]
	private bool _isSelected;

	public string FlagImagePath { get; init; } = string.Empty;

	public string CountryName { get; init; } = string.Empty;

	public string NativeName { get; init; } = string.Empty;

	public string LanguageCode { get; init; } = string.Empty;

	public AppLanguage LanguageEnum { get; init; }

	public string CultureCode { get; init; } = string.Empty;

	public bool IsFontIcon { get; init; }

	public string Glyph { get; init; } = string.Empty;

	public Visibility FontIconVisibility
	{
		get
		{
			if (!IsFontIcon)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility FlagImageVisibility
	{
		get
		{
			if (IsFontIcon)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility NormalContentVisibility
	{
		get
		{
			if (!IsSelected)
			{
				return Visibility.Visible;
			}
			return Visibility.Collapsed;
		}
	}

	public Visibility SelectedContentVisibility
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

	public double NormalOpacity
	{
		get
		{
			if (!IsSelected)
			{
				return 1.0;
			}
			return 0.0;
		}
	}

	public double SelectedOpacity
	{
		get
		{
			if (!IsSelected)
			{
				return 0.0;
			}
			return 1.0;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsSelected
	{
		get
		{
			return _isSelected;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isSelected, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsSelected);
				_isSelected = value;
				OnIsSelectedChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsSelected);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsSelectedChanged(bool value)
	{
		OnPropertyChanged("NormalContentVisibility");
		OnPropertyChanged("SelectedContentVisibility");
		OnPropertyChanged("NormalOpacity");
		OnPropertyChanged("SelectedOpacity");
	}
}
