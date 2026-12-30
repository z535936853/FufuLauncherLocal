using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using FufuLauncher.Helpers;
using WinRT;
using WinRT.FufuLauncherVtableClasses;

namespace FufuLauncher.ViewModels;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Data.INotifyPropertyChanged")]
[WinRTExposedType(typeof(FufuLauncher_Models_FufuCloudUigfUidItemWinRTTypeDetails))]
public class QuickFpsSlotItem : ObservableObject
{
	[ObservableProperty]
	private double _fps;

	[ObservableProperty]
	private VirtualKeyOption? _selectedKey;

	public int Index { get; }

	public string Label { get; }

	public ObservableCollection<VirtualKeyOption> KeyChoices { get; }

	public string FpsAutomationName { get; }

	public string KeyAutomationName { get; }

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public double Fps
	{
		get
		{
			return _fps;
		}
		set
		{
			if (!EqualityComparer<double>.Default.Equals(_fps, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Fps);
				_fps = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Fps);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public VirtualKeyOption? SelectedKey
	{
		get
		{
			return _selectedKey;
		}
		set
		{
			if (!EqualityComparer<VirtualKeyOption>.Default.Equals(_selectedKey, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SelectedKey);
				_selectedKey = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SelectedKey);
			}
		}
	}

	public QuickFpsSlotItem(int index, ObservableCollection<VirtualKeyOption> keyChoices)
	{
		Index = index;
		KeyChoices = keyChoices;
		Label = string.Format(CultureInfo.CurrentCulture, "QuickFpsSlotFormat".GetLocalized(), index);
		FpsAutomationName = string.Format(CultureInfo.CurrentCulture, "{0} {1}", Label, "QuickFpsFps".GetLocalized());
		KeyAutomationName = string.Format(CultureInfo.CurrentCulture, "{0} {1}", Label, "QuickFpsKey".GetLocalized());
	}
}
