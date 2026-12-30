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
public class CheckinAccountItem : ObservableObject
{
	[ObservableProperty]
	private string _uid = string.Empty;

	[ObservableProperty]
	private string _nickname = string.Empty;

	[ObservableProperty]
	private bool _isSelected = true;

	[ObservableProperty]
	private bool _hasCloudCredential;

	[ObservableProperty]
	private bool _canMoveUp;

	[ObservableProperty]
	private bool _canMoveDown;

	public string AccountId { get; init; } = string.Empty;

	public CheckinOptions? Options { get; set; }

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string Uid
	{
		get
		{
			return _uid;
		}
		[MemberNotNull("_uid")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_uid, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Uid);
				_uid = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Uid);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string Nickname
	{
		get
		{
			return _nickname;
		}
		[MemberNotNull("_nickname")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_nickname, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Nickname);
				_nickname = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Nickname);
			}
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
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsSelected);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool HasCloudCredential
	{
		get
		{
			return _hasCloudCredential;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_hasCloudCredential, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HasCloudCredential);
				_hasCloudCredential = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HasCloudCredential);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool CanMoveUp
	{
		get
		{
			return _canMoveUp;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_canMoveUp, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CanMoveUp);
				_canMoveUp = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CanMoveUp);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool CanMoveDown
	{
		get
		{
			return _canMoveDown;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_canMoveDown, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CanMoveDown);
				_canMoveDown = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CanMoveDown);
			}
		}
	}
}
