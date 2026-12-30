using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using WinRT;
using WinRT.FufuLauncherVtableClasses;

namespace FufuLauncher.Models;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Data.INotifyPropertyChanged")]
[WinRTExposedType(typeof(FufuLauncher_Models_FufuCloudUigfUidItemWinRTTypeDetails))]
public class DeviceExtFieldItem : ObservableObject
{
	[ObservableProperty]
	private string _key = "";

	[ObservableProperty]
	private string _value = "";

	public JsonValueKind Kind { get; set; } = JsonValueKind.String;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string Key
	{
		get
		{
			return _key;
		}
		[MemberNotNull("_key")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_key, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Key);
				_key = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Key);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string Value
	{
		get
		{
			return _value;
		}
		[MemberNotNull("_value")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_value, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Value);
				_value = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Value);
			}
		}
	}
}
