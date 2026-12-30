using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using FufuLauncher.Helpers;
using WinRT;
using WinRT.FufuLauncherVtableClasses;

namespace FufuLauncher.Models;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Data.INotifyPropertyChanged")]
[WinRTExposedType(typeof(FufuLauncher_Models_FufuCloudUigfUidItemWinRTTypeDetails))]
public sealed class HutaoGachaEntrySelectionItem : ObservableObject
{
	[ObservableProperty]
	private bool _isSelected = true;

	[ObservableProperty]
	private string _roleTitle = string.Empty;

	public string Uid { get; init; } = string.Empty;

	public int ItemCount { get; init; }

	public bool Excluded { get; init; }

	public string DisplayTitle
	{
		get
		{
			if (string.IsNullOrWhiteSpace(RoleTitle))
			{
				return "UID " + Uid;
			}
			return RoleTitle;
		}
	}

	public string CountSummary => string.Format("HutaoSync_GachaEntryCountFormat".GetLocalized(), ItemCount);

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
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsSelected);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string RoleTitle
	{
		get
		{
			return _roleTitle;
		}
		[MemberNotNull("_roleTitle")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_roleTitle, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.RoleTitle);
				_roleTitle = value;
				OnRoleTitleChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.RoleTitle);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnRoleTitleChanged(string value)
	{
		OnPropertyChanged("DisplayTitle");
	}
}
