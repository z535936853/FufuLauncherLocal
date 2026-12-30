using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using FufuLauncher.Helpers;
using Microsoft.UI.Xaml;
using WinRT;
using WinRT.FufuLauncherVtableClasses;

namespace FufuLauncher.Models;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Data.INotifyPropertyChanged")]
[WinRTExposedType(typeof(FufuLauncher_Models_FufuCloudUigfUidItemWinRTTypeDetails))]
public class AchievementViewModel : ObservableObject
{
	[ObservableProperty]
	private ObservableCollection<AchievementCategory> _categories = new ObservableCollection<AchievementCategory>();

	[ObservableProperty]
	private ObservableCollection<AchievementItem> _filteredAchievements = new ObservableCollection<AchievementItem>();

	[ObservableProperty]
	private AchievementCategory _selectedCategory;

	[ObservableProperty]
	private bool _isLoading;

	[ObservableProperty]
	private string _statusMessage;

	[ObservableProperty]
	private string _serverStatusText = "AchievementWindow_ServerNotStarted".GetLocalized();

	[ObservableProperty]
	[NotifyPropertyChangedFor("CategoryGridVisibility")]
	[NotifyPropertyChangedFor("DetailListVisibility")]
	[NotifyPropertyChangedFor("ViewToggleIcon")]
	private bool _isCategoryGridMode = true;

	[ObservableProperty]
	private string _primogemStatText = "0/0";

	[ObservableProperty]
	private string _progressStatText = "0/0 (0%)";

	[ObservableProperty]
	private double _globalProgressPercent;

	[ObservableProperty]
	private string _searchText = "";

	[ObservableProperty]
	private bool _hideCompleted;

	[ObservableProperty]
	private string _selectedVersion = "AchievementWindow_AllVersions".GetLocalized();

	[ObservableProperty]
	private ObservableCollection<string> _availableVersions = new ObservableCollection<string> { "AchievementWindow_AllVersions".GetLocalized() };

	public Visibility CategoryGridVisibility
	{
		get
		{
			if (!IsCategoryGridMode)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility DetailListVisibility
	{
		get
		{
			if (!IsCategoryGridMode)
			{
				return Visibility.Visible;
			}
			return Visibility.Collapsed;
		}
	}

	public string ViewToggleIcon
	{
		get
		{
			if (!IsCategoryGridMode)
			{
				return "\ue80a";
			}
			return "\ue8fd";
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public ObservableCollection<AchievementCategory> Categories
	{
		get
		{
			return _categories;
		}
		[MemberNotNull("_categories")]
		set
		{
			if (!EqualityComparer<ObservableCollection<AchievementCategory>>.Default.Equals(_categories, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Categories);
				_categories = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Categories);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public ObservableCollection<AchievementItem> FilteredAchievements
	{
		get
		{
			return _filteredAchievements;
		}
		[MemberNotNull("_filteredAchievements")]
		set
		{
			if (!EqualityComparer<ObservableCollection<AchievementItem>>.Default.Equals(_filteredAchievements, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.FilteredAchievements);
				_filteredAchievements = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.FilteredAchievements);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public AchievementCategory SelectedCategory
	{
		get
		{
			return _selectedCategory;
		}
		[MemberNotNull("_selectedCategory")]
		set
		{
			if (!EqualityComparer<AchievementCategory>.Default.Equals(_selectedCategory, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SelectedCategory);
				_selectedCategory = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SelectedCategory);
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

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string StatusMessage
	{
		get
		{
			return _statusMessage;
		}
		[MemberNotNull("_statusMessage")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_statusMessage, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.StatusMessage);
				_statusMessage = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.StatusMessage);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string ServerStatusText
	{
		get
		{
			return _serverStatusText;
		}
		[MemberNotNull("_serverStatusText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_serverStatusText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ServerStatusText);
				_serverStatusText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ServerStatusText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsCategoryGridMode
	{
		get
		{
			return _isCategoryGridMode;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isCategoryGridMode, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsCategoryGridMode);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CategoryGridVisibility);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.DetailListVisibility);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ViewToggleIcon);
				_isCategoryGridMode = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsCategoryGridMode);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CategoryGridVisibility);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.DetailListVisibility);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ViewToggleIcon);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string PrimogemStatText
	{
		get
		{
			return _primogemStatText;
		}
		[MemberNotNull("_primogemStatText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_primogemStatText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.PrimogemStatText);
				_primogemStatText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.PrimogemStatText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string ProgressStatText
	{
		get
		{
			return _progressStatText;
		}
		[MemberNotNull("_progressStatText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_progressStatText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ProgressStatText);
				_progressStatText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ProgressStatText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public double GlobalProgressPercent
	{
		get
		{
			return _globalProgressPercent;
		}
		set
		{
			if (!EqualityComparer<double>.Default.Equals(_globalProgressPercent, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.GlobalProgressPercent);
				_globalProgressPercent = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.GlobalProgressPercent);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string SearchText
	{
		get
		{
			return _searchText;
		}
		[MemberNotNull("_searchText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_searchText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SearchText);
				_searchText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SearchText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool HideCompleted
	{
		get
		{
			return _hideCompleted;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_hideCompleted, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HideCompleted);
				_hideCompleted = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HideCompleted);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string SelectedVersion
	{
		get
		{
			return _selectedVersion;
		}
		[MemberNotNull("_selectedVersion")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_selectedVersion, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SelectedVersion);
				_selectedVersion = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SelectedVersion);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public ObservableCollection<string> AvailableVersions
	{
		get
		{
			return _availableVersions;
		}
		[MemberNotNull("_availableVersions")]
		set
		{
			if (!EqualityComparer<ObservableCollection<string>>.Default.Equals(_availableVersions, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AvailableVersions);
				_availableVersions = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AvailableVersions);
			}
		}
	}

	public void RefreshAvailableVersions(string allVersions)
	{
		string selectedVersion = SelectedVersion;
		Version result;
		List<string> list = (from version in (from item in Categories.SelectMany((AchievementCategory category) => category.Achievements).SelectMany((AchievementItem item) => (!item.IsGroup) ? Enumerable.Repeat(item, 1) : item.Children.AsEnumerable())
				select item.Version into version
				where !string.IsNullOrWhiteSpace(version) && version != allVersions
				select version).Distinct<string>(StringComparer.Ordinal)
			orderby (!Version.TryParse(version, out result)) ? null : result
			select version).ThenBy<string, string>((string version) => version, StringComparer.Ordinal).Prepend(allVersions).ToList();
		AvailableVersions = new ObservableCollection<string>(list);
		SelectedVersion = (list.Contains<string>(selectedVersion, StringComparer.Ordinal) ? selectedVersion : allVersions);
	}
}
