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
public class CheckinGameItem : ObservableObject
{
	[ObservableProperty]
	private bool _isSelected = true;

	public string GameBiz { get; } = game.GameBiz;

	public string SettingKey { get; } = game.SettingKey;

	public string DisplayName { get; } = ("Checkin_Game_" + game.GameBiz).GetLocalized();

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

	public CheckinGameItem(MiyousheCheckinGame game)
	{
	}
}
