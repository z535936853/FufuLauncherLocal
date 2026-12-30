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
public class SystemDiagnosticsInfo : ObservableObject
{
	[ObservableProperty]
	private string _osVersion = "Status_Unknown".GetLocalized();

	[ObservableProperty]
	private string _cpuName = "Status_Unknown".GetLocalized();

	[ObservableProperty]
	private string _gpuName = "Status_Unknown".GetLocalized();

	[ObservableProperty]
	private string _totalMemory = "Status_Unknown".GetLocalized();

	[ObservableProperty]
	private string _screenResolution = "Status_Unknown".GetLocalized();

	[ObservableProperty]
	private string _currentRefreshRate = "Status_Unknown".GetLocalized();

	[ObservableProperty]
	private string _maxRefreshRate = "Status_Unknown".GetLocalized();

	[ObservableProperty]
	private string _suggestion = "Status_Unknown".GetLocalized();

	[ObservableProperty]
	private string _networkStatus = "Status_Unknown".GetLocalized();

	[ObservableProperty]
	private string _networkRegion = "Status_Unknown".GetLocalized();

	[ObservableProperty]
	private string _diskSpace = "Status_Unknown".GetLocalized();

	[ObservableProperty]
	private string _securityCenterStatus = "Status_Unknown".GetLocalized();

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string OsVersion
	{
		get
		{
			return _osVersion;
		}
		[MemberNotNull("_osVersion")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_osVersion, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.OsVersion);
				_osVersion = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.OsVersion);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string CpuName
	{
		get
		{
			return _cpuName;
		}
		[MemberNotNull("_cpuName")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_cpuName, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CpuName);
				_cpuName = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CpuName);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string GpuName
	{
		get
		{
			return _gpuName;
		}
		[MemberNotNull("_gpuName")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_gpuName, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.GpuName);
				_gpuName = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.GpuName);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string TotalMemory
	{
		get
		{
			return _totalMemory;
		}
		[MemberNotNull("_totalMemory")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_totalMemory, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.TotalMemory);
				_totalMemory = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.TotalMemory);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string ScreenResolution
	{
		get
		{
			return _screenResolution;
		}
		[MemberNotNull("_screenResolution")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_screenResolution, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ScreenResolution);
				_screenResolution = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ScreenResolution);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string CurrentRefreshRate
	{
		get
		{
			return _currentRefreshRate;
		}
		[MemberNotNull("_currentRefreshRate")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_currentRefreshRate, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CurrentRefreshRate);
				_currentRefreshRate = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CurrentRefreshRate);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string MaxRefreshRate
	{
		get
		{
			return _maxRefreshRate;
		}
		[MemberNotNull("_maxRefreshRate")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_maxRefreshRate, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.MaxRefreshRate);
				_maxRefreshRate = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.MaxRefreshRate);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string Suggestion
	{
		get
		{
			return _suggestion;
		}
		[MemberNotNull("_suggestion")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_suggestion, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Suggestion);
				_suggestion = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Suggestion);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string NetworkStatus
	{
		get
		{
			return _networkStatus;
		}
		[MemberNotNull("_networkStatus")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_networkStatus, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.NetworkStatus);
				_networkStatus = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.NetworkStatus);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string NetworkRegion
	{
		get
		{
			return _networkRegion;
		}
		[MemberNotNull("_networkRegion")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_networkRegion, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.NetworkRegion);
				_networkRegion = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.NetworkRegion);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string DiskSpace
	{
		get
		{
			return _diskSpace;
		}
		[MemberNotNull("_diskSpace")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_diskSpace, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.DiskSpace);
				_diskSpace = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.DiskSpace);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string SecurityCenterStatus
	{
		get
		{
			return _securityCenterStatus;
		}
		[MemberNotNull("_securityCenterStatus")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_securityCenterStatus, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SecurityCenterStatus);
				_securityCenterStatus = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SecurityCenterStatus);
			}
		}
	}
}
