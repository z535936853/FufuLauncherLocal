using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text.Json.Serialization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using Microsoft.UI.Xaml;
using WinRT;
using WinRT.FufuLauncherVtableClasses;

namespace FufuLauncher.Models;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Data.INotifyPropertyChanged")]
[WinRTExposedType(typeof(FufuLauncher_Models_FufuCloudUigfUidItemWinRTTypeDetails))]
public class AchievementItem : ObservableObject
{
	private string _title;

	private string _description;

	private string _rewardCount;

	private string _primogemIcon;

	private int _currentProgress;

	private int _maxProgress;

	private string _version;

	private string _itemIconUrl;

	private bool _isCompleted;

	private long _completionTimestamp;

	[ObservableProperty]
	[JsonIgnore]
	private string _groupProgressText;

	[JsonPropertyName("title")]
	public string Title
	{
		get
		{
			return _title;
		}
		set
		{
			SetProperty(ref _title, value, "Title");
		}
	}

	[JsonPropertyName("description")]
	public string Description
	{
		get
		{
			return _description;
		}
		set
		{
			SetProperty(ref _description, value, "Description");
		}
	}

	public int RewardValue
	{
		get
		{
			if (!int.TryParse(RewardCount, out var result))
			{
				return 0;
			}
			return result;
		}
	}

	[JsonPropertyName("reward")]
	public string RewardCount
	{
		get
		{
			return _rewardCount;
		}
		set
		{
			SetProperty(ref _rewardCount, value, "RewardCount");
		}
	}

	[JsonPropertyName("primogem_icon")]
	public string PrimogemIcon
	{
		get
		{
			return _primogemIcon;
		}
		set
		{
			if (SetProperty(ref _primogemIcon, value, "PrimogemIcon"))
			{
				OnPropertyChanged("SafePrimogemUrl");
			}
		}
	}

	[JsonPropertyName("current")]
	public int CurrentProgress
	{
		get
		{
			return _currentProgress;
		}
		set
		{
			if (SetProperty(ref _currentProgress, value, "CurrentProgress"))
			{
				OnPropertyChanged("ProgressText");
				OnPropertyChanged("ProgressVisibility");
			}
		}
	}

	[JsonPropertyName("total")]
	public int MaxProgress
	{
		get
		{
			return _maxProgress;
		}
		set
		{
			if (SetProperty(ref _maxProgress, value, "MaxProgress"))
			{
				OnPropertyChanged("ProgressText");
				OnPropertyChanged("ProgressVisibility");
			}
		}
	}

	[JsonIgnore]
	public string ProgressText => $"{CurrentProgress} / {MaxProgress}";

	[JsonIgnore]
	public Visibility ProgressVisibility
	{
		get
		{
			if (MaxProgress <= 1)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	[JsonPropertyName("version")]
	public string Version
	{
		get
		{
			return _version;
		}
		set
		{
			SetProperty(ref _version, value, "Version");
		}
	}

	[JsonPropertyName("icon_url")]
	public string ItemIconUrl
	{
		get
		{
			return _itemIconUrl;
		}
		set
		{
			if (SetProperty(ref _itemIconUrl, value, "ItemIconUrl"))
			{
				OnPropertyChanged("SafeItemIconUrl");
			}
		}
	}

	[JsonPropertyName("series_id")]
	public string SeriesId { get; set; }

	[JsonPropertyName("series_master_title")]
	public string SeriesMasterTitle { get; set; }

	[JsonPropertyName("stage_index")]
	public int StageIndex { get; set; } = 1;

	[JsonPropertyName("stage_total")]
	public int StageTotal { get; set; } = 1;

	public string SafeItemIconUrl
	{
		get
		{
			if (!string.IsNullOrEmpty(ItemIconUrl))
			{
				return ItemIconUrl;
			}
			return "ms-appx:///Assets/WindowIcon.ico";
		}
	}

	public string SafePrimogemUrl
	{
		get
		{
			if (!string.IsNullOrEmpty(PrimogemIcon))
			{
				return PrimogemIcon;
			}
			return "ms-appx:///Assets/WindowIcon.ico";
		}
	}

	[JsonPropertyName("is_completed")]
	public bool IsCompleted
	{
		get
		{
			return _isCompleted;
		}
		set
		{
			if (SetProperty(ref _isCompleted, value, "IsCompleted"))
			{
				OnPropertyChanged("Opacity");
				OnPropertyChanged("CompletionTimeVisibility");
			}
		}
	}

	[JsonPropertyName("completion_timestamp")]
	public long CompletionTimestamp
	{
		get
		{
			return _completionTimestamp;
		}
		set
		{
			if (SetProperty(ref _completionTimestamp, value, "CompletionTimestamp"))
			{
				OnPropertyChanged("CompletionTimeText");
				OnPropertyChanged("CompletionTimeVisibility");
			}
		}
	}

	[JsonIgnore]
	public string CompletionTimeText
	{
		get
		{
			if (CompletionTimestamp <= 0)
			{
				return string.Empty;
			}
			return DateTimeOffset.FromUnixTimeSeconds(CompletionTimestamp).LocalDateTime.ToString("yyyy-MM-dd HH:mm:ss");
		}
	}

	[JsonIgnore]
	public Visibility CompletionTimeVisibility
	{
		get
		{
			if (!IsCompleted || CompletionTimestamp <= 0)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	[JsonIgnore]
	public ObservableCollection<AchievementItem> Children { get; set; } = new ObservableCollection<AchievementItem>();

	[JsonPropertyName("id")]
	public int Id { get; set; }

	[JsonIgnore]
	public bool IsGroup
	{
		get
		{
			if (Children != null)
			{
				return Children.Count > 0;
			}
			return false;
		}
	}

	[JsonIgnore]
	public Visibility SingleItemVisibility
	{
		get
		{
			if (!IsGroup)
			{
				return Visibility.Visible;
			}
			return Visibility.Collapsed;
		}
	}

	[JsonIgnore]
	public Visibility GroupVisibility
	{
		get
		{
			if (!IsGroup)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public double Opacity
	{
		get
		{
			if (IsGroup)
			{
				if (Children.Count <= 0 || !Children.All((AchievementItem x) => x.IsCompleted))
				{
					return 1.0;
				}
				return 0.6;
			}
			if (!IsCompleted)
			{
				return 1.0;
			}
			return 0.6;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string GroupProgressText
	{
		get
		{
			return _groupProgressText;
		}
		[MemberNotNull("_groupProgressText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_groupProgressText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.GroupProgressText);
				_groupProgressText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.GroupProgressText);
			}
		}
	}

	public void RefreshGroupStatus()
	{
		if (IsGroup)
		{
			int num = Children.Count((AchievementItem c) => c.IsCompleted);
			int count = Children.Count;
			GroupProgressText = $"{num}/{count}";
			AchievementItem achievementItem = Children.FirstOrDefault((AchievementItem c) => !c.IsCompleted) ?? Children.LastOrDefault();
			if (achievementItem != null)
			{
				CurrentProgress = achievementItem.CurrentProgress;
				MaxProgress = achievementItem.MaxProgress;
				Description = achievementItem.Description;
				Version = achievementItem.Version;
			}
			OnPropertyChanged("Description");
			OnPropertyChanged("CurrentProgress");
			OnPropertyChanged("MaxProgress");
			OnPropertyChanged("ProgressVisibility");
			if (num == count)
			{
				OnPropertyChanged("Opacity");
			}
		}
	}
}
