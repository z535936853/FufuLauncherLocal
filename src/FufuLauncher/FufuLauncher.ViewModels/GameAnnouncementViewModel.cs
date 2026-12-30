using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using FufuLauncher.Models;
using FufuLauncher.Models.GameAnnouncement;
using FufuLauncher.Services.GameAnnouncement;
using WinRT;
using WinRT.FufuLauncherVtableClasses;

namespace FufuLauncher.ViewModels;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Data.INotifyPropertyChanged")]
[WinRTExposedType(typeof(FufuLauncher_Models_FufuCloudUigfUidItemWinRTTypeDetails))]
public class GameAnnouncementViewModel : ObservableObject
{
	private readonly IGameAnnouncementService _gameAnnouncementService;

	private readonly ILocalSettingsService _localSettingsService;

	private CancellationTokenSource? _loadCancellation;

	private CancellationTokenSource? _searchDebounceCancellation;

	private bool _regionInitialized;

	private bool _initialized;

	[ObservableProperty]
	private string _searchText = string.Empty;

	[ObservableProperty]
	private bool _isLoading;

	[ObservableProperty]
	private bool _hasError;

	[ObservableProperty]
	private bool _isEmpty;

	[ObservableProperty]
	private AnnouncementRegionOption? _selectedRegion;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? refreshCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? retryCommand;

	public ObservableCollection<GameAnnouncementTab> Tabs { get; } = new ObservableCollection<GameAnnouncementTab>();

	public ObservableCollection<AnnouncementRegionOption> Regions { get; } = new ObservableCollection<AnnouncementRegionOption>();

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
				OnSearchTextChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SearchText);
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
	public bool HasError
	{
		get
		{
			return _hasError;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_hasError, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HasError);
				_hasError = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HasError);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsEmpty
	{
		get
		{
			return _isEmpty;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isEmpty, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsEmpty);
				_isEmpty = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsEmpty);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public AnnouncementRegionOption? SelectedRegion
	{
		get
		{
			return _selectedRegion;
		}
		set
		{
			if (!EqualityComparer<AnnouncementRegionOption>.Default.Equals(_selectedRegion, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SelectedRegion);
				_selectedRegion = value;
				OnSelectedRegionChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SelectedRegion);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand RefreshCommand => refreshCommand ?? (refreshCommand = new AsyncRelayCommand(RefreshAsync));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand RetryCommand => retryCommand ?? (retryCommand = new AsyncRelayCommand(RetryAsync));

	public GameAnnouncementViewModel(IGameAnnouncementService gameAnnouncementService, ILocalSettingsService localSettingsService)
	{
		_gameAnnouncementService = gameAnnouncementService;
		_localSettingsService = localSettingsService;
		AnnouncementRegion[] values = Enum.GetValues<AnnouncementRegion>();
		foreach (AnnouncementRegion value in values)
		{
			Regions.Add(new AnnouncementRegionOption(value));
		}
	}

	public async Task InitializeAsync()
	{
		if (!_initialized)
		{
			AnnouncementRegion region = await ResolveInitialRegionAsync();
			SelectedRegion = Regions.First((AnnouncementRegionOption option) => option.Value == region);
			_regionInitialized = true;
			_initialized = true;
			await LoadAsync(forceRefresh: false);
		}
	}

	[RelayCommand]
	private async Task RefreshAsync()
	{
		await LoadAsync(forceRefresh: true);
	}

	[RelayCommand]
	private async Task RetryAsync()
	{
		await LoadAsync(forceRefresh: false);
	}

	private async Task ApplyFilterAfterDelayAsync(CancellationToken token)
	{
		try
		{
			await Task.Delay(250, token);
		}
		catch (TaskCanceledException)
		{
			return;
		}
		ApplyFilter();
	}

	private void ApplyFilter()
	{
		string text = SearchText?.Trim() ?? string.Empty;
		foreach (GameAnnouncementTab tab in Tabs)
		{
			tab.Items.Clear();
			foreach (GameAnnouncement allItem in tab.AllItems)
			{
				if (text.Length == 0 || allItem.Title.Contains(text, StringComparison.OrdinalIgnoreCase) || allItem.Subtitle.Contains(text, StringComparison.OrdinalIgnoreCase))
				{
					tab.Items.Add(allItem);
				}
			}
		}
	}

	private async Task LoadAsync(bool forceRefresh)
	{
		_loadCancellation?.Cancel();
		CancellationTokenSource cts = (_loadCancellation = new CancellationTokenSource());
		CancellationToken token = cts.Token;
		AnnouncementRegion region = SelectedRegion?.Value ?? AnnouncementRegion.CNGF01;
		IsLoading = true;
		HasError = false;
		try
		{
			AnnouncementWrapper announcementWrapper = await _gameAnnouncementService.GetAnnouncementsAsync(GetLanguageCode(), region, forceRefresh, token);
			token.ThrowIfCancellationRequested();
			if (announcementWrapper == null)
			{
				HasError = true;
				return;
			}
			RebuildTabs(announcementWrapper);
			ApplyFilter();
			IsEmpty = Tabs.All((GameAnnouncementTab tab) => tab.AllItems.Count == 0);
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception)
		{
			HasError = true;
		}
		finally
		{
			if (_loadCancellation == cts)
			{
				IsLoading = false;
			}
		}
	}

	private void RebuildTabs(AnnouncementWrapper wrapper)
	{
		Tabs.Clear();
		List<AnnouncementType> obj = wrapper.TypeList ?? new List<AnnouncementType>();
		List<AnnouncementListWrapper> list = wrapper.List ?? new List<AnnouncementListWrapper>();
		HashSet<int> hashSet = new HashSet<int>();
		foreach (AnnouncementType type in obj)
		{
			AnnouncementListWrapper announcementListWrapper = list.FirstOrDefault((AnnouncementListWrapper item) => item.TypeId == type.Id);
			if (announcementListWrapper?.List != null)
			{
				Tabs.Add(new GameAnnouncementTab(ResolveTabHeader(type, announcementListWrapper), announcementListWrapper.List));
				hashSet.Add(type.Id);
			}
		}
		foreach (AnnouncementListWrapper item in list)
		{
			if (!hashSet.Contains(item.TypeId) && item.List != null)
			{
				Tabs.Add(new GameAnnouncementTab(item.TypeLabel, item.List));
			}
		}
	}

	private static string ResolveTabHeader(AnnouncementType type, AnnouncementListWrapper wrapper)
	{
		if (!string.IsNullOrEmpty(type.Name))
		{
			return type.Name;
		}
		if (!string.IsNullOrEmpty(wrapper.TypeLabel))
		{
			return wrapper.TypeLabel;
		}
		return type.MI18NName;
	}

	private static string GetLanguageCode()
	{
		string currentCulture = ResourceExtensions.CurrentCulture;
		if (!string.IsNullOrEmpty(currentCulture))
		{
			return currentCulture.ToLowerInvariant();
		}
		return "zh-cn";
	}

	private async Task<AnnouncementRegion> ResolveInitialRegionAsync()
	{
		_ = 1;
		try
		{
			string text = (await _localSettingsService.ReadSettingAsync("AnnouncementRegion"))?.ToString();
			if (!string.IsNullOrEmpty(text) && AnnouncementRegionExtensions.TryParse(text, out var region))
			{
				return region;
			}
			object obj = await _localSettingsService.ReadSettingAsync("BackgroundServer");
			return AnnouncementRegionExtensions.GetDefaultRegion((obj != null && Convert.ToInt32(obj) == 1) ? ServerType.OS : ServerType.CN);
		}
		catch (Exception)
		{
			return AnnouncementRegion.CNGF01;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnSearchTextChanged(string value)
	{
		_searchDebounceCancellation?.Cancel();
		ApplyFilterAfterDelayAsync((_searchDebounceCancellation = new CancellationTokenSource()).Token);
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnSelectedRegionChanged(AnnouncementRegionOption? value)
	{
		if (_regionInitialized && value != null)
		{
			_localSettingsService.SaveSettingAsync("AnnouncementRegion", value.Value.ToCode());
			LoadAsync(forceRefresh: false);
		}
	}
}
