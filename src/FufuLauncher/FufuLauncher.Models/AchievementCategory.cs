using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text.Json.Serialization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using WinRT;
using WinRT.FufuLauncherVtableClasses;

namespace FufuLauncher.Models;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Data.INotifyPropertyChanged")]
[WinRTExposedType(typeof(FufuLauncher_Models_FufuCloudUigfUidItemWinRTTypeDetails))]
public class AchievementCategory : ObservableObject
{
	private string _name;

	private string _iconUrl;

	[ObservableProperty]
	[NotifyPropertyChangedFor("ProgressDisplay")]
	[NotifyPropertyChangedFor("ProgressPercent")]
	[NotifyPropertyChangedFor("ProgressPercentText")]
	private int _completedCount;

	[JsonPropertyName("title")]
	public string Name
	{
		get
		{
			return _name;
		}
		set
		{
			SetProperty(ref _name, value, "Name");
		}
	}

	[JsonPropertyName("icon_url")]
	public string IconUrl
	{
		get
		{
			return _iconUrl;
		}
		set
		{
			if (SetProperty(ref _iconUrl, value, "IconUrl"))
			{
				OnPropertyChanged("SafeIconUrl");
			}
		}
	}

	public string SafeIconUrl
	{
		get
		{
			if (!string.IsNullOrEmpty(IconUrl))
			{
				return IconUrl;
			}
			return "ms-appx:///Assets/WindowIcon.ico";
		}
	}

	[JsonPropertyName("achievements")]
	public ObservableCollection<AchievementItem> Achievements { get; set; } = new ObservableCollection<AchievementItem>();

	public int TotalCount => Achievements?.Sum((AchievementItem x) => (!x.IsGroup) ? 1 : x.Children.Count) ?? 0;

	public string ProgressDisplay => $"{CompletedCount}/{TotalCount}";

	public string ProgressPercentText => $"{(int)ProgressPercent}%";

	public double ProgressPercent
	{
		get
		{
			if (TotalCount != 0)
			{
				return (double)CompletedCount / (double)TotalCount * 100.0;
			}
			return 0.0;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public int CompletedCount
	{
		get
		{
			return _completedCount;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(_completedCount, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CompletedCount);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ProgressDisplay);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ProgressPercent);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ProgressPercentText);
				_completedCount = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CompletedCount);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ProgressDisplay);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ProgressPercent);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ProgressPercentText);
			}
		}
	}

	public void RefreshProgress()
	{
		if (Achievements == null)
		{
			return;
		}
		int num = 0;
		foreach (AchievementItem achievement in Achievements)
		{
			if (achievement.IsGroup)
			{
				achievement.RefreshGroupStatus();
				num += achievement.Children.Count((AchievementItem c) => c.IsCompleted);
			}
			else if (achievement.IsCompleted)
			{
				num++;
			}
		}
		CompletedCount = num;
	}
}
