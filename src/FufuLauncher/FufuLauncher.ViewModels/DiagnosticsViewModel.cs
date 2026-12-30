using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;
using FufuLauncher.Helpers;
using FufuLauncher.Models;
using FufuLauncher.Services;
using Microsoft.UI.Xaml;
using WinRT;
using WinRT.FufuLauncherVtableClasses;

namespace FufuLauncher.ViewModels;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Data.INotifyPropertyChanged")]
[WinRTExposedType(typeof(FufuLauncher_Models_FufuCloudUigfUidItemWinRTTypeDetails))]
public class DiagnosticsViewModel : ObservableObject
{
	[ObservableProperty]
	private SystemDiagnosticsInfo _info = new SystemDiagnosticsInfo();

	[ObservableProperty]
	private bool _isLoading = true;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand<object>? closeWindowCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public SystemDiagnosticsInfo Info
	{
		get
		{
			return _info;
		}
		[MemberNotNull("_info")]
		set
		{
			if (!EqualityComparer<SystemDiagnosticsInfo>.Default.Equals(_info, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Info);
				_info = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Info);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsLoading
	{
		get
		{
			return _isLoading;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isLoading, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsLoading);
				_isLoading = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsLoading);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand<object> CloseWindowCommand => closeWindowCommand ?? (closeWindowCommand = new RelayCommand<object>(CloseWindow));

	public async void InitializeAsync()
	{
		IsLoading = true;
		try
		{
			Info = await new SystemDiagnosticsService().GetSystemInfoAsync();
		}
		catch
		{
			Info.Suggestion = "Diagnostics_InitServiceFailed".GetLocalized();
		}
		finally
		{
			IsLoading = false;
		}
	}

	[RelayCommand]
	private void CloseWindow(object window)
	{
		(window as Window)?.Close();
	}
}
