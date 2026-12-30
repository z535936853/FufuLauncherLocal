using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using FufuLauncher.Messages;
using FufuLauncher.Models;
using FufuLauncher.Services;
using FufuLauncher.Services.Background;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using Windows.Media.Core;
using Windows.Media.Playback;
using Windows.Storage.Pickers;
using Windows.Storage.Streams;

namespace FufuLauncher.ViewModels;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Data.INotifyPropertyChanged")]
[WinRTExposedType(typeof(FufuLauncher_Models_FufuCloudUigfUidItemWinRTTypeDetails))]
public class OfficialBackgroundViewModel : ObservableObject
{
	private static readonly HttpClient _httpClient;

	private static readonly string[] _videoExtensions;

	private static readonly string[] _imageExtensions;

	private readonly Window _ownerWindow;

	private readonly DispatcherQueue? _dispatcherQueue;

	private readonly ILocalSettingsService _localSettingsService;

	private readonly IHoyoverseBackgroundService _backgroundService;

	private DispatcherQueueTimer? _statusTimer;

	private InMemoryRandomAccessStream? _previewStream;

	private MediaSource? _previewSource;

	private string? _previewSourceUrl;

	[ObservableProperty]
	[NotifyPropertyChangedFor("LoadingVisibility")]
	[NotifyPropertyChangedFor("ContentVisibility")]
	[NotifyPropertyChangedFor("EmptyVisibility")]
	[NotifyPropertyChangedFor("ErrorVisibility")]
	private bool _isLoading;

	[ObservableProperty]
	[NotifyPropertyChangedFor("ContentVisibility")]
	[NotifyPropertyChangedFor("EmptyVisibility")]
	[NotifyPropertyChangedFor("ErrorVisibility")]
	private bool _hasLoadError;

	[ObservableProperty]
	[NotifyPropertyChangedFor("DetailVisibility")]
	[NotifyPropertyChangedFor("NoSelectionVisibility")]
	[NotifyPropertyChangedFor("PreviewImageVisibility")]
	[NotifyPropertyChangedFor("PreviewVideoVisibility")]
	[NotifyPropertyChangedFor("PlayPreviewVisibility")]
	[NotifyPropertyChangedFor("ApplyVisibility")]
	[NotifyPropertyChangedFor("VideoHintVisibility")]
	[NotifyPropertyChangedFor("PosterNoteVisibility")]
	[NotifyPropertyChangedFor("CurrentBadgeVisibility")]
	[NotifyPropertyChangedFor("SelectedUrl")]
	private OfficialBackgroundItem? _selectedItem;

	[ObservableProperty]
	[NotifyPropertyChangedFor("PreviewImageVisibility")]
	[NotifyPropertyChangedFor("PreviewVideoVisibility")]
	[NotifyPropertyChangedFor("PreviewButtonText")]
	private bool _isPreviewPlaying;

	[ObservableProperty]
	[NotifyPropertyChangedFor("PreviewLoadingVisibility")]
	private bool _isPreviewLoading;

	[ObservableProperty]
	private MediaPlayer? _previewPlayer;

	[ObservableProperty]
	private string _summaryText = string.Empty;

	[ObservableProperty]
	[NotifyPropertyChangedFor("CustomBackgroundHintVisibility")]
	private bool _isCustomBackgroundInEffect;

	[ObservableProperty]
	private bool _isStatusOpen;

	[ObservableProperty]
	private string _statusMessage = string.Empty;

	[ObservableProperty]
	private InfoBarSeverity _statusSeverity = InfoBarSeverity.Success;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? loadCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand<OfficialBackgroundItem?>? saveCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand<OfficialBackgroundItem?>? applyToHomepageCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? toggleVideoPreviewCommand;

	public ObservableCollection<OfficialBackgroundItem> Backgrounds { get; } = new ObservableCollection<OfficialBackgroundItem>();

	public Visibility LoadingVisibility
	{
		get
		{
			if (!IsLoading)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility ContentVisibility
	{
		get
		{
			if (IsLoading || HasLoadError || Backgrounds.Count <= 0)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility EmptyVisibility
	{
		get
		{
			if (IsLoading || HasLoadError || Backgrounds.Count != 0)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility ErrorVisibility
	{
		get
		{
			if (IsLoading || !HasLoadError)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility DetailVisibility
	{
		get
		{
			if (SelectedItem == null)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility NoSelectionVisibility
	{
		get
		{
			if (SelectedItem != null)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility PreviewImageVisibility
	{
		get
		{
			OfficialBackgroundItem selectedItem = SelectedItem;
			if (selectedItem == null || !selectedItem.IsVideo || !IsPreviewPlaying)
			{
				return Visibility.Visible;
			}
			return Visibility.Collapsed;
		}
	}

	public Visibility PreviewVideoVisibility
	{
		get
		{
			OfficialBackgroundItem selectedItem = SelectedItem;
			if (selectedItem == null || !selectedItem.IsVideo || !IsPreviewPlaying)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility PreviewLoadingVisibility
	{
		get
		{
			if (!IsPreviewLoading)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility PlayPreviewVisibility
	{
		get
		{
			OfficialBackgroundItem selectedItem = SelectedItem;
			if (selectedItem == null || !selectedItem.IsVideo)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility ApplyVisibility
	{
		get
		{
			OfficialBackgroundItem selectedItem = SelectedItem;
			if (selectedItem == null || selectedItem.IsVideo)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility VideoHintVisibility
	{
		get
		{
			OfficialBackgroundItem selectedItem = SelectedItem;
			if (selectedItem == null || !selectedItem.IsVideo)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility PosterNoteVisibility
	{
		get
		{
			OfficialBackgroundItem selectedItem = SelectedItem;
			if (selectedItem == null || selectedItem.IsVideo || !selectedItem.IsVideoPoster)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility CurrentBadgeVisibility
	{
		get
		{
			OfficialBackgroundItem selectedItem = SelectedItem;
			if (selectedItem == null || !selectedItem.IsCurrent)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility CustomBackgroundHintVisibility
	{
		get
		{
			if (!IsCustomBackgroundInEffect)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public string SelectedUrl => SelectedItem?.Url ?? string.Empty;

	public string PreviewButtonText
	{
		get
		{
			if (!IsPreviewPlaying)
			{
				return "OfficialBgWindow_PlayPreview".GetLocalized();
			}
			return "OfficialBgWindow_StopPreview".GetLocalized();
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
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.LoadingVisibility);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ContentVisibility);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.EmptyVisibility);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ErrorVisibility);
				_isLoading = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsLoading);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.LoadingVisibility);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ContentVisibility);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.EmptyVisibility);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ErrorVisibility);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool HasLoadError
	{
		get
		{
			return _hasLoadError;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_hasLoadError, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HasLoadError);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ContentVisibility);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.EmptyVisibility);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ErrorVisibility);
				_hasLoadError = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HasLoadError);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ContentVisibility);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.EmptyVisibility);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ErrorVisibility);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public OfficialBackgroundItem? SelectedItem
	{
		get
		{
			return _selectedItem;
		}
		set
		{
			if (!EqualityComparer<OfficialBackgroundItem>.Default.Equals(_selectedItem, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SelectedItem);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.DetailVisibility);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.NoSelectionVisibility);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.PreviewImageVisibility);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.PreviewVideoVisibility);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.PlayPreviewVisibility);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ApplyVisibility);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.VideoHintVisibility);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.PosterNoteVisibility);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CurrentBadgeVisibility);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SelectedUrl);
				_selectedItem = value;
				OnSelectedItemChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SelectedItem);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.DetailVisibility);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.NoSelectionVisibility);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.PreviewImageVisibility);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.PreviewVideoVisibility);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.PlayPreviewVisibility);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ApplyVisibility);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.VideoHintVisibility);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.PosterNoteVisibility);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CurrentBadgeVisibility);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SelectedUrl);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsPreviewPlaying
	{
		get
		{
			return _isPreviewPlaying;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isPreviewPlaying, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsPreviewPlaying);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.PreviewImageVisibility);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.PreviewVideoVisibility);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.PreviewButtonText);
				_isPreviewPlaying = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsPreviewPlaying);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.PreviewImageVisibility);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.PreviewVideoVisibility);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.PreviewButtonText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsPreviewLoading
	{
		get
		{
			return _isPreviewLoading;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isPreviewLoading, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsPreviewLoading);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.PreviewLoadingVisibility);
				_isPreviewLoading = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsPreviewLoading);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.PreviewLoadingVisibility);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public MediaPlayer? PreviewPlayer
	{
		get
		{
			return _previewPlayer;
		}
		set
		{
			if (!EqualityComparer<MediaPlayer>.Default.Equals(_previewPlayer, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.PreviewPlayer);
				_previewPlayer = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.PreviewPlayer);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string SummaryText
	{
		get
		{
			return _summaryText;
		}
		[MemberNotNull("_summaryText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_summaryText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SummaryText);
				_summaryText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SummaryText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsCustomBackgroundInEffect
	{
		get
		{
			return _isCustomBackgroundInEffect;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isCustomBackgroundInEffect, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsCustomBackgroundInEffect);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CustomBackgroundHintVisibility);
				_isCustomBackgroundInEffect = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsCustomBackgroundInEffect);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CustomBackgroundHintVisibility);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsStatusOpen
	{
		get
		{
			return _isStatusOpen;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isStatusOpen, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsStatusOpen);
				_isStatusOpen = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsStatusOpen);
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
	public InfoBarSeverity StatusSeverity
	{
		get
		{
			return _statusSeverity;
		}
		set
		{
			if (!EqualityComparer<InfoBarSeverity>.Default.Equals(_statusSeverity, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.StatusSeverity);
				_statusSeverity = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.StatusSeverity);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand LoadCommand => loadCommand ?? (loadCommand = new AsyncRelayCommand(LoadAsync));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand<OfficialBackgroundItem?> SaveCommand => saveCommand ?? (saveCommand = new AsyncRelayCommand<OfficialBackgroundItem>(SaveAsync));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand<OfficialBackgroundItem?> ApplyToHomepageCommand => applyToHomepageCommand ?? (applyToHomepageCommand = new AsyncRelayCommand<OfficialBackgroundItem>(ApplyToHomepageAsync));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand ToggleVideoPreviewCommand => toggleVideoPreviewCommand ?? (toggleVideoPreviewCommand = new AsyncRelayCommand(ToggleVideoPreviewAsync));

	static OfficialBackgroundViewModel()
	{
		_videoExtensions = new string[5] { ".mp4", ".webm", ".mkv", ".mov", ".avi" };
		_imageExtensions = new string[6] { ".png", ".jpg", ".jpeg", ".webp", ".bmp", ".gif" };
		_httpClient = new HttpClient
		{
			Timeout = TimeSpan.FromMinutes(5.0)
		};
		_httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/145.0.0.0 Safari/537.36");
	}

	public OfficialBackgroundViewModel(Window ownerWindow)
	{
		_ownerWindow = ownerWindow;
		_dispatcherQueue = ownerWindow.DispatcherQueue ?? DispatcherQueue.GetForCurrentThread();
		_localSettingsService = App.GetService<ILocalSettingsService>();
		_backgroundService = App.GetService<IHoyoverseBackgroundService>();
	}

	[RelayCommand]
	private async Task LoadAsync()
	{
		if (IsLoading)
		{
			return;
		}
		IsLoading = true;
		HasLoadError = false;
		StopVideoPreview();
		try
		{
			ServerType server = await GetServerAsync();
			List<BackgroundUrlInfo> backgrounds = await _backgroundService.GetAvailableBackgroundsAsync(server);
			string currentUrl = (await _localSettingsService.ReadSettingAsync("SelectedOnlineBackgroundUrl"))?.ToString() ?? string.Empty;
			bool isCustomBackgroundInEffect = await IsCustomBackgroundInEffectAsync();
			string previousSelectionUrl = SelectedItem?.Url;
			List<OfficialBackgroundItem> list = BuildItems(backgrounds, currentUrl);
			Backgrounds.Clear();
			foreach (OfficialBackgroundItem item in list)
			{
				Backgrounds.Add(item);
			}
			SelectedItem = Backgrounds.FirstOrDefault((OfficialBackgroundItem i) => i.IsCurrent) ?? Backgrounds.FirstOrDefault((OfficialBackgroundItem i) => i.Url == previousSelectionUrl) ?? Backgrounds.FirstOrDefault();
			string arg = ((server == ServerType.OS) ? "ServerGlobal".GetLocalized() : "ServerCN".GetLocalized());
			SummaryText = string.Format("OfficialBgWindow_SummaryFormat".GetLocalized(), arg, Backgrounds.Count);
			IsCustomBackgroundInEffect = isCustomBackgroundInEffect;
		}
		catch (Exception)
		{
			HasLoadError = true;
		}
		finally
		{
			IsLoading = false;
			OnPropertyChanged("ContentVisibility");
			OnPropertyChanged("EmptyVisibility");
		}
	}

	private async Task<ServerType> GetServerAsync()
	{
		try
		{
			object obj = await _localSettingsService.ReadSettingAsync("BackgroundServer");
			return (obj != null) ? ((ServerType)Convert.ToInt32(obj)) : ServerType.CN;
		}
		catch
		{
			return ServerType.CN;
		}
	}

	private async Task<bool> IsCustomBackgroundInEffectAsync()
	{
		_ = 3;
		try
		{
			object obj = await _localSettingsService.ReadSettingAsync("IsBackgroundEnabled");
			if (obj != null && !Convert.ToBoolean(obj))
			{
				return false;
			}
			object obj2 = await _localSettingsService.ReadSettingAsync("IsBackgroundSlideshowEnabled");
			if (obj2 != null && Convert.ToBoolean(obj2))
			{
				string text = (await _localSettingsService.ReadSettingAsync("BackgroundSlideshowFolder"))?.ToString();
				if (!string.IsNullOrEmpty(text) && Directory.Exists(text))
				{
					return true;
				}
			}
			string text2 = (await _localSettingsService.ReadSettingAsync("CustomBackgroundPath"))?.ToString();
			return !string.IsNullOrEmpty(text2) && File.Exists(text2);
		}
		catch
		{
			return false;
		}
	}

	private static List<OfficialBackgroundItem> BuildItems(List<BackgroundUrlInfo> backgrounds, string currentUrl)
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (BackgroundUrlInfo item in backgrounds.Where((BackgroundUrlInfo b) => b.IsVideo && !string.IsNullOrEmpty(b.ThumbnailUrl)))
		{
			hashSet.Add(item.ThumbnailUrl);
		}
		List<OfficialBackgroundItem> list = new List<OfficialBackgroundItem>();
		HashSet<string> hashSet2 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (BackgroundUrlInfo background in backgrounds)
		{
			if (!string.IsNullOrEmpty(background.Url) && hashSet2.Add(background.Url))
			{
				list.Add(new OfficialBackgroundItem
				{
					Url = background.Url,
					IsVideo = background.IsVideo,
					ThumbnailUrl = (string.IsNullOrEmpty(background.ThumbnailUrl) ? background.Url : background.ThumbnailUrl),
					IsVideoPoster = (!background.IsVideo && hashSet.Contains(background.Url)),
					IsCurrent = (!string.IsNullOrEmpty(currentUrl) && string.Equals(background.Url, currentUrl, StringComparison.OrdinalIgnoreCase))
				});
			}
		}
		return list;
	}

	[RelayCommand]
	private async Task SaveAsync(OfficialBackgroundItem? item)
	{
		if (item == null)
		{
			item = SelectedItem;
		}
		if (item == null || item.IsBusy || string.IsNullOrEmpty(item.Url))
		{
			return;
		}
		item.IsBusy = true;
		try
		{
			bool isVideo = item.IsVideo;
			string text = GuessExtension(item.Url, isVideo);
			IReadOnlyList<(string, string[])> filters = BuildSaveFilters(text, isVideo);
			string defaultFileName = $"FufuLauncher_{(isVideo ? "BackgroundVideo" : "BackgroundImage")}_{DateTime.Now:yyyyMMddHHmmss}{text}";
			PickerLocationId value = (isVideo ? PickerLocationId.VideosLibrary : PickerLocationId.PicturesLibrary);
			string path = await FilePickerService.PickSaveFileAsync(_ownerWindow, filters, defaultFileName, value, delegate(string message)
			{
				ShowStatus(message, InfoBarSeverity.Error);
			});
			if (string.IsNullOrEmpty(path))
			{
				return;
			}
			using HttpResponseMessage response = await _httpClient.GetAsync(item.Url, HttpCompletionOption.ResponseHeadersRead);
			response.EnsureSuccessStatusCode();
			await using Stream source = await response.Content.ReadAsStreamAsync();
			await using FileStream target = new FileStream(path, FileMode.Create, FileAccess.Write);
			await source.CopyToAsync(target);
			ShowStatus(string.Format("OfficialBgWindow_SaveSuccessFormat".GetLocalized(), Path.GetFileName(path)), InfoBarSeverity.Success);
		}
		catch (Exception ex)
		{
			ShowStatus(string.Format("OfficialBgWindow_SaveFailedFormat".GetLocalized(), ex.Message), InfoBarSeverity.Error);
		}
		finally
		{
			item.IsBusy = false;
		}
	}

	[RelayCommand]
	private async Task ApplyToHomepageAsync(OfficialBackgroundItem? item)
	{
		if (item == null)
		{
			item = SelectedItem;
		}
		if (item == null || item.IsVideo || string.IsNullOrEmpty(item.Url))
		{
			return;
		}
		try
		{
			await _localSettingsService.SaveSettingAsync("IsRandomBackgroundEnabled", value: false);
			await _localSettingsService.SaveSettingAsync("IsBingBackgroundEnabled", value: false);
			await _localSettingsService.SaveSettingAsync("IsBackgroundSlideshowEnabled", value: false);
			await _localSettingsService.SaveSettingAsync("IsBackgroundEnabled", value: false);
			RandomBackgroundService.ClearCache();
			await _localSettingsService.SaveSettingAsync("SelectedOnlineBackgroundUrl", item.Url);
			await _localSettingsService.SaveSettingAsync("SelectedOnlineBackgroundIsVideo", value: false);
			foreach (OfficialBackgroundItem background in Backgrounds)
			{
				background.IsCurrent = background == item;
			}
			OnPropertyChanged("CurrentBadgeVisibility");
			WeakReferenceMessenger.Default.Send(new BackgroundRefreshMessage());
			ShowStatus("OfficialBgWindow_ApplySuccess".GetLocalized(), InfoBarSeverity.Success);
		}
		catch (Exception ex)
		{
			ShowStatus(string.Format("OfficialBgWindow_SaveFailedFormat".GetLocalized(), ex.Message), InfoBarSeverity.Error);
		}
	}

	private static string GuessExtension(string url, bool isVideo)
	{
		string urlExtension = GetUrlExtension(url);
		if (urlExtension != null && ((ReadOnlySpan<string>)(isVideo ? _videoExtensions : _imageExtensions)).Contains(urlExtension))
		{
			return urlExtension;
		}
		if (!isVideo)
		{
			return ".png";
		}
		return ".mp4";
	}

	private static string? GetUrlExtension(string url)
	{
		try
		{
			string text = Path.GetExtension(new Uri(url).AbsolutePath).ToLowerInvariant();
			return string.IsNullOrEmpty(text) ? null : text;
		}
		catch
		{
			return null;
		}
	}

	private static IReadOnlyList<(string Label, string[] Extensions)> BuildSaveFilters(string extension, bool isVideo)
	{
		List<string> list = new List<string> { extension };
		foreach (string item2 in (isVideo ? _videoExtensions : _imageExtensions).Take(3))
		{
			if (!list.Contains(item2))
			{
				list.Add(item2);
			}
		}
		string item = (isVideo ? "OfficialBgWindow_VideoFilter".GetLocalized() : "OfficialBgWindow_ImageFilter".GetLocalized());
		return new(string, string[])[1] { (item, list.ToArray()) };
	}

	[RelayCommand]
	private async Task ToggleVideoPreviewAsync()
	{
		OfficialBackgroundItem selectedItem = SelectedItem;
		if (selectedItem == null || !selectedItem.IsVideo)
		{
			return;
		}
		if (IsPreviewPlaying)
		{
			StopVideoPreview();
			return;
		}
		IsPreviewLoading = true;
		try
		{
			MediaSource mediaSource = await GetOrCreatePreviewSourceAsync(selectedItem.Url);
			if (mediaSource == null)
			{
				ShowStatus("OfficialBgWindow_PreviewFailed".GetLocalized(), InfoBarSeverity.Warning);
				return;
			}
			if (PreviewPlayer == null)
			{
				MediaPlayer mediaPlayer = MediaPlayerHelper.CreateLoopingMutedPlayer();
				mediaPlayer.MediaFailed += OnPreviewMediaFailed;
				PreviewPlayer = mediaPlayer;
			}
			PreviewPlayer.Source = mediaSource;
			PreviewPlayer.Play();
			IsPreviewPlaying = true;
		}
		catch (Exception)
		{
			StopVideoPreview();
			ShowStatus("OfficialBgWindow_PreviewFailed".GetLocalized(), InfoBarSeverity.Warning);
		}
		finally
		{
			IsPreviewLoading = false;
		}
	}

	private async Task<MediaSource?> GetOrCreatePreviewSourceAsync(string url)
	{
		if (_previewSource != null && string.Equals(_previewSourceUrl, url, StringComparison.Ordinal))
		{
			return _previewSource;
		}
		ReleasePreviewSource();
		using HttpResponseMessage response = await _httpClient.GetAsync(url, HttpCompletionOption.ResponseHeadersRead);
		response.EnsureSuccessStatusCode();
		byte[] array = await response.Content.ReadAsByteArrayAsync();
		if (array.Length == 0)
		{
			return null;
		}
		InMemoryRandomAccessStream stream = new InMemoryRandomAccessStream();
		try
		{
			await stream.WriteAsync(array.AsBuffer());
			stream.Seek(0uL);
			string videoMimeType = GetVideoMimeType(url, response.Content.Headers.ContentType?.MediaType);
			MediaSource mediaSource = MediaSource.CreateFromStream(stream, videoMimeType);
			_previewStream = stream;
			_previewSource = mediaSource;
			_previewSourceUrl = url;
			return mediaSource;
		}
		catch
		{
			try
			{
				stream.Dispose();
			}
			catch
			{
			}
			throw;
		}
	}

	private static string GetVideoMimeType(string url, string? contentType)
	{
		if (!string.IsNullOrEmpty(contentType) && contentType.StartsWith("video/", StringComparison.OrdinalIgnoreCase))
		{
			return contentType;
		}
		return GetUrlExtension(url) switch
		{
			".webm" => "video/webm", 
			".mkv" => "video/x-matroska", 
			".mov" => "video/quicktime", 
			".avi" => "video/x-msvideo", 
			_ => "video/mp4", 
		};
	}

	private void OnPreviewMediaFailed(MediaPlayer sender, MediaPlayerFailedEventArgs args)
	{
		_dispatcherQueue?.TryEnqueue(delegate
		{
			StopVideoPreview();
			ShowStatus("OfficialBgWindow_PreviewFailed".GetLocalized(), InfoBarSeverity.Warning);
		});
	}

	public void StopVideoPreview()
	{
		MediaPlayer previewPlayer = PreviewPlayer;
		if (previewPlayer != null)
		{
			try
			{
				previewPlayer.Pause();
				previewPlayer.Source = null;
			}
			catch (Exception)
			{
			}
		}
		IsPreviewPlaying = false;
	}

	private void ReleasePreviewSource()
	{
		_previewSource = null;
		_previewSourceUrl = null;
		try
		{
			_previewStream?.Dispose();
		}
		catch
		{
		}
		_previewStream = null;
	}

	public void Cleanup()
	{
		try
		{
			StopVideoPreview();
			MediaPlayer previewPlayer = PreviewPlayer;
			PreviewPlayer = null;
			if (previewPlayer != null)
			{
				previewPlayer.MediaFailed -= OnPreviewMediaFailed;
				previewPlayer.Dispose();
			}
			ReleasePreviewSource();
			_statusTimer?.Stop();
		}
		catch (Exception)
		{
		}
	}

	private void ShowStatus(string message, InfoBarSeverity severity)
	{
		StatusMessage = message;
		StatusSeverity = severity;
		IsStatusOpen = true;
		try
		{
			if ((object)_statusTimer == null)
			{
				_statusTimer = CreateStatusTimer();
			}
			if (!(_statusTimer == null))
			{
				_statusTimer.Stop();
				_statusTimer.Interval = TimeSpan.FromSeconds((severity == InfoBarSeverity.Error) ? 10 : 4);
				_statusTimer.Start();
			}
		}
		catch (Exception)
		{
		}
	}

	private DispatcherQueueTimer? CreateStatusTimer()
	{
		DispatcherQueue dispatcherQueue = _dispatcherQueue ?? DispatcherQueue.GetForCurrentThread();
		if (dispatcherQueue == null)
		{
			return null;
		}
		DispatcherQueueTimer dispatcherQueueTimer = dispatcherQueue.CreateTimer();
		dispatcherQueueTimer.IsRepeating = false;
		dispatcherQueueTimer.Tick += delegate
		{
			IsStatusOpen = false;
		};
		return dispatcherQueueTimer;
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnSelectedItemChanged(OfficialBackgroundItem? value)
	{
		StopVideoPreview();
	}
}
