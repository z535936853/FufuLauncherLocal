using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using WinRT;
using WinRT.FufuLauncherVtableClasses;

namespace FufuLauncher.Models;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Data.INotifyPropertyChanged")]
[WinRTExposedType(typeof(FufuLauncher_Models_FufuCloudUigfUidItemWinRTTypeDetails))]
public sealed class FufuCloudChallengeItem : ObservableObject
{
	[ObservableProperty]
	private bool _isSelected;

	[ObservableProperty]
	private string _roleDisplayName = string.Empty;

	public string Uid { get; init; } = string.Empty;

	public int Mode { get; init; }

	public string ScheduleId { get; init; } = string.Empty;

	public bool IsLikelyCurrent { get; init; }

	public bool CanUpload { get; init; }

	public string ModeLabel { get; init; } = string.Empty;

	public string TitleText
	{
		get
		{
			if (string.IsNullOrWhiteSpace(RoleDisplayName))
			{
				return ModeLabel + " · UID " + Uid;
			}
			return ModeLabel + " · " + RoleDisplayName;
		}
	}

	public string PeriodText { get; init; } = string.Empty;

	public string SummaryText { get; init; } = string.Empty;

	public string StatusBadgeText { get; init; } = string.Empty;

	public string Payload { get; init; } = string.Empty;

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
	public string RoleDisplayName
	{
		get
		{
			return _roleDisplayName;
		}
		[MemberNotNull("_roleDisplayName")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_roleDisplayName, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.RoleDisplayName);
				_roleDisplayName = value;
				OnRoleDisplayNameChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.RoleDisplayName);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnRoleDisplayNameChanged(string value)
	{
		OnPropertyChanged("TitleText");
	}
}
