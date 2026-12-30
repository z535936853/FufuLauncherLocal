using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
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
using Microsoft.UI.Xaml.Media;
using WinRT;
using WinRT.FufuLauncherVtableClasses;

namespace FufuLauncher.ViewModels;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Data.INotifyPropertyChanged")]
[WinRTExposedType(typeof(FufuLauncher_Models_FufuCloudUigfUidItemWinRTTypeDetails))]
public class ImageSourceViewModel : ObservableObject
{
	private sealed record ImageSourceSettingsSnapshot(ServerType Server, string CustomApiUrl, string CustomPathValue, string SlideshowFolderValue, int SlideshowIntervalValue, RandomBackgroundType RandomTypeValue, string BingCopyrightValue, bool BingChangeOnStartupValue, bool IsRandom, bool IsPinned, bool IsBing, bool IsBackgroundEnabled, bool IsSlideshow, int BingYear, bool IsBingOfficial);

	private readonly ILocalSettingsService _localSettingsService;

	private readonly IHoyoverseBackgroundService _hoyoverseBackgroundService;

	private readonly BingWallpaperService _bingWallpaperService;

	private readonly IFilePickerService _filePickerService;

	private readonly IDevBuildDetectionService _devBuildDetectionService;

	private readonly SemaphoreSlim _sourceFlagsGate = new SemaphoreSlim(1, 1);

	private bool _isLoadingSettings;

	private bool _isStepping;

	private bool _isUpdatingRandomPin;

	private int _requestVersion;

	[ObservableProperty]
	[NotifyPropertyChangedFor("IsOfficialSelected")]
	[NotifyPropertyChangedFor("IsRandomSelected")]
	[NotifyPropertyChangedFor("IsBingSelected")]
	[NotifyPropertyChangedFor("IsCustomSelected")]
	[NotifyPropertyChangedFor("IsSlideshowSelected")]
	[NotifyPropertyChangedFor("CanStep")]
	private ImageSourceTab _selectedTab;

	[ObservableProperty]
	private string _sourceTitle = string.Empty;

	[ObservableProperty]
	private string _sourceCaption = string.Empty;

	[ObservableProperty]
	[NotifyPropertyChangedFor("HasStatus")]
	private string _statusText = string.Empty;

	[ObservableProperty]
	private string _bingCopyright = string.Empty;

	[ObservableProperty]
	private bool _bingChangeOnStartup = true;

	private bool _isBingOfficial;

	private BingYearOption? _selectedBingYearOption;

	[ObservableProperty]
	private string _customBackgroundApiUrl = string.Empty;

	[ObservableProperty]
	private string _currentBackgroundApiUrl = string.Empty;

	[ObservableProperty]
	private string _customPath = string.Empty;

	[ObservableProperty]
	private string _slideshowFolder = string.Empty;

	[ObservableProperty]
	private int _slideshowInterval = 60;

	[ObservableProperty]
	private ServerType _selectedServer;

	[ObservableProperty]
	private RandomBackgroundType _randomType;

	private bool _isRandomBackgroundPinned;

	[ObservableProperty]
	private bool _hasCustomBackground;

	[ObservableProperty]
	private bool _hasSlideshowFolder;

	[ObservableProperty]
	private bool _isPreviewLoading;

	[ObservableProperty]
	private bool _isPreviewFallback;

	[ObservableProperty]
	private bool _isPreviewVideo;

	[ObservableProperty]
	private string _previewGlyph = "\ueb9f";

	[ObservableProperty]
	private ImageSource? _previewImage;

	public IReadOnlyList<BingYearOption> BingYearOptions { get; }

	public bool IsBingOfficial
	{
		get
		{
			return _isBingOfficial;
		}
		set
		{
			if (_isBingOfficial != value)
			{
				OnPropertyChanging("IsBingOfficial");
				_isBingOfficial = value;
				OnPropertyChanged("IsBingOfficial");
				OnIsBingOfficialChanged(value);
			}
		}
	}

	public BingYearOption? SelectedBingYearOption
	{
		get
		{
			return _selectedBingYearOption;
		}
		set
		{
			if (!object.Equals(_selectedBingYearOption, value))
			{
				OnPropertyChanging("SelectedBingYearOption");
				_selectedBingYearOption = value;
				OnPropertyChanged("SelectedBingYearOption");
				OnSelectedBingYearOptionChanged(value);
			}
		}
	}

	public bool IsRandomBackgroundPinned
	{
		get
		{
			return _isRandomBackgroundPinned;
		}
		set
		{
			if (_isRandomBackgroundPinned != value)
			{
				OnPropertyChanging("IsRandomBackgroundPinned");
				_isRandomBackgroundPinned = value;
				OnPropertyChanged("IsRandomBackgroundPinned");
				OnIsRandomBackgroundPinnedChanged(value);
			}
		}
	}

	public bool IsOfficialSelected => SelectedTab == ImageSourceTab.Official;

	public bool IsRandomSelected => SelectedTab == ImageSourceTab.RandomBlueArchive;

	public bool IsBingSelected => SelectedTab == ImageSourceTab.Bing;

	public bool IsCustomSelected => SelectedTab == ImageSourceTab.Custom;

	public bool IsSlideshowSelected => SelectedTab == ImageSourceTab.Slideshow;

	public bool CanStep => SelectedTab != ImageSourceTab.Custom;

	public bool IsBusy => _isStepping;

	public bool HasStatus => !string.IsNullOrWhiteSpace(StatusText);

	public IAsyncRelayCommand NextCommand { get; }

	public IAsyncRelayCommand PreviousCommand { get; }

	public IAsyncRelayCommand SelectCustomBackgroundCommand { get; }

	public IAsyncRelayCommand ClearCustomBackgroundCommand { get; }

	public IAsyncRelayCommand SelectSlideshowFolderCommand { get; }

	public IAsyncRelayCommand ClearSlideshowFolderCommand { get; }

	public IAsyncRelayCommand SaveBackgroundApiCommand { get; }

	public IAsyncRelayCommand ResetBackgroundApiCommand { get; }

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public ImageSourceTab SelectedTab
	{
		get
		{
			return _selectedTab;
		}
		set
		{
			if (!EqualityComparer<ImageSourceTab>.Default.Equals(_selectedTab, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SelectedTab);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsOfficialSelected);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsRandomSelected);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsBingSelected);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsCustomSelected);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsSlideshowSelected);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CanStep);
				_selectedTab = value;
				OnSelectedTabChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SelectedTab);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsOfficialSelected);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsRandomSelected);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsBingSelected);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsCustomSelected);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsSlideshowSelected);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CanStep);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string SourceTitle
	{
		get
		{
			return _sourceTitle;
		}
		[MemberNotNull("_sourceTitle")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_sourceTitle, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SourceTitle);
				_sourceTitle = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SourceTitle);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string SourceCaption
	{
		get
		{
			return _sourceCaption;
		}
		[MemberNotNull("_sourceCaption")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_sourceCaption, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SourceCaption);
				_sourceCaption = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SourceCaption);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string StatusText
	{
		get
		{
			return _statusText;
		}
		[MemberNotNull("_statusText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_statusText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.StatusText);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HasStatus);
				_statusText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.StatusText);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HasStatus);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string BingCopyright
	{
		get
		{
			return _bingCopyright;
		}
		[MemberNotNull("_bingCopyright")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_bingCopyright, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.BingCopyright);
				_bingCopyright = value;
				OnBingCopyrightChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.BingCopyright);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool BingChangeOnStartup
	{
		get
		{
			return _bingChangeOnStartup;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_bingChangeOnStartup, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.BingChangeOnStartup);
				_bingChangeOnStartup = value;
				OnBingChangeOnStartupChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.BingChangeOnStartup);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string CustomBackgroundApiUrl
	{
		get
		{
			return _customBackgroundApiUrl;
		}
		[MemberNotNull("_customBackgroundApiUrl")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_customBackgroundApiUrl, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CustomBackgroundApiUrl);
				_customBackgroundApiUrl = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CustomBackgroundApiUrl);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string CurrentBackgroundApiUrl
	{
		get
		{
			return _currentBackgroundApiUrl;
		}
		[MemberNotNull("_currentBackgroundApiUrl")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_currentBackgroundApiUrl, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CurrentBackgroundApiUrl);
				_currentBackgroundApiUrl = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CurrentBackgroundApiUrl);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string CustomPath
	{
		get
		{
			return _customPath;
		}
		[MemberNotNull("_customPath")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_customPath, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CustomPath);
				_customPath = value;
				OnCustomPathChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CustomPath);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string SlideshowFolder
	{
		get
		{
			return _slideshowFolder;
		}
		[MemberNotNull("_slideshowFolder")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_slideshowFolder, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SlideshowFolder);
				_slideshowFolder = value;
				OnSlideshowFolderChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SlideshowFolder);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public int SlideshowInterval
	{
		get
		{
			return _slideshowInterval;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(_slideshowInterval, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SlideshowInterval);
				_slideshowInterval = value;
				OnSlideshowIntervalChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SlideshowInterval);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public ServerType SelectedServer
	{
		get
		{
			return _selectedServer;
		}
		set
		{
			if (!EqualityComparer<ServerType>.Default.Equals(_selectedServer, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SelectedServer);
				_selectedServer = value;
				OnSelectedServerChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SelectedServer);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public RandomBackgroundType RandomType
	{
		get
		{
			return _randomType;
		}
		set
		{
			if (!EqualityComparer<RandomBackgroundType>.Default.Equals(_randomType, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.RandomType);
				_randomType = value;
				OnRandomTypeChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.RandomType);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool HasCustomBackground
	{
		get
		{
			return _hasCustomBackground;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_hasCustomBackground, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HasCustomBackground);
				_hasCustomBackground = value;
				OnHasCustomBackgroundChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HasCustomBackground);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool HasSlideshowFolder
	{
		get
		{
			return _hasSlideshowFolder;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_hasSlideshowFolder, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HasSlideshowFolder);
				_hasSlideshowFolder = value;
				OnHasSlideshowFolderChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HasSlideshowFolder);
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
				_isPreviewLoading = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsPreviewLoading);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsPreviewFallback
	{
		get
		{
			return _isPreviewFallback;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isPreviewFallback, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsPreviewFallback);
				_isPreviewFallback = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsPreviewFallback);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsPreviewVideo
	{
		get
		{
			return _isPreviewVideo;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isPreviewVideo, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsPreviewVideo);
				_isPreviewVideo = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsPreviewVideo);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string PreviewGlyph
	{
		get
		{
			return _previewGlyph;
		}
		[MemberNotNull("_previewGlyph")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_previewGlyph, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.PreviewGlyph);
				_previewGlyph = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.PreviewGlyph);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public ImageSource? PreviewImage
	{
		get
		{
			return _previewImage;
		}
		set
		{
			if (!EqualityComparer<ImageSource>.Default.Equals(_previewImage, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.PreviewImage);
				_previewImage = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.PreviewImage);
			}
		}
	}

	public ImageSourceViewModel(ILocalSettingsService localSettingsService, IHoyoverseBackgroundService hoyoverseBackgroundService, BingWallpaperService bingWallpaperService, IFilePickerService filePickerService, IDevBuildDetectionService devBuildDetectionService)
	{
		_localSettingsService = localSettingsService;
		_hoyoverseBackgroundService = hoyoverseBackgroundService;
		_bingWallpaperService = bingWallpaperService;
		_filePickerService = filePickerService;
		_devBuildDetectionService = devBuildDetectionService;
		NextCommand = new AsyncRelayCommand(() => StepAsync(1));
		PreviousCommand = new AsyncRelayCommand(() => StepAsync(-1));
		SelectCustomBackgroundCommand = new AsyncRelayCommand(SelectCustomBackgroundAsync);
		ClearCustomBackgroundCommand = new AsyncRelayCommand(ClearCustomBackgroundAsync);
		SelectSlideshowFolderCommand = new AsyncRelayCommand(SelectSlideshowFolderAsync);
		ClearSlideshowFolderCommand = new AsyncRelayCommand(ClearSlideshowFolderAsync);
		SaveBackgroundApiCommand = new AsyncRelayCommand(SaveBackgroundApiAsync);
		ResetBackgroundApiCommand = new AsyncRelayCommand(ResetBackgroundApiAsync);
		List<BingYearOption> list = new List<BingYearOption>
		{
			new BingYearOption(0, "ImageSource_BingYearAll".GetLocalized())
		};
		for (int num = DateTime.Now.Year; num >= 2019; num--)
		{
			list.Add(new BingYearOption(num, num.ToString(CultureInfo.InvariantCulture)));
		}
		BingYearOptions = list;
	}

	public async Task InitializeAsync()
	{
		_ = Environment.TickCount64;
		_isLoadingSettings = true;
		try
		{
			ImageSourceSettingsSnapshot snapshot = await Task.Run((Func<Task<ImageSourceSettingsSnapshot>?>)LoadSettingsSnapshotAsync);
			SelectedServer = snapshot.Server;
			CustomBackgroundApiUrl = snapshot.CustomApiUrl;
			CurrentBackgroundApiUrl = (string.IsNullOrWhiteSpace(CustomBackgroundApiUrl) ? GetDefaultBackgroundApiUrl(SelectedServer) : CustomBackgroundApiUrl);
			CustomPath = snapshot.CustomPathValue;
			HasCustomBackground = !string.IsNullOrWhiteSpace(CustomPath) && File.Exists(CustomPath);
			SlideshowFolder = snapshot.SlideshowFolderValue;
			HasSlideshowFolder = !string.IsNullOrWhiteSpace(SlideshowFolder) && Directory.Exists(SlideshowFolder);
			SlideshowInterval = snapshot.SlideshowIntervalValue;
			RandomType = snapshot.RandomTypeValue;
			IsRandomBackgroundPinned = snapshot.IsPinned;
			BingCopyright = snapshot.BingCopyrightValue;
			BingChangeOnStartup = snapshot.BingChangeOnStartupValue;
			SelectedBingYearOption = BingYearOptions.FirstOrDefault((BingYearOption option) => option.Year == snapshot.BingYear) ?? BingYearOptions[0];
			IsBingOfficial = snapshot.IsBingOfficial;
			SelectedTab = (snapshot.IsRandom ? ImageSourceTab.RandomBlueArchive : (snapshot.IsBing ? ImageSourceTab.Bing : ((snapshot.IsBackgroundEnabled && snapshot.IsSlideshow && HasSlideshowFolder) ? ImageSourceTab.Slideshow : ((snapshot.IsBackgroundEnabled && HasCustomBackground) ? ImageSourceTab.Custom : ImageSourceTab.Official))));
		}
		finally
		{
			_isLoadingSettings = false;
		}
		UpdateSourceInfo();
		IsPreviewLoading = false;
		if (SelectedTab == ImageSourceTab.Custom && !HasCustomBackground)
		{
			ClearPreview("ImageSource_CustomEmpty");
		}
		else if (SelectedTab == ImageSourceTab.Slideshow && !HasSlideshowFolder)
		{
			ClearPreview("ImageSource_SlideshowEmpty");
		}
	}

	private async Task<ImageSourceSettingsSnapshot> LoadSettingsSnapshotAsync()
	{
		_ = Environment.TickCount64;
		object obj = await _localSettingsService.ReadSettingAsync("BackgroundServer");
		ServerType server = ((obj != null) ? ((ServerType)Convert.ToInt32(obj)) : ServerType.CN);
		string customApiUrl = (await _localSettingsService.ReadSettingAsync("CustomBackgroundApiUrl"))?.ToString() ?? string.Empty;
		string customPath = (await _localSettingsService.ReadSettingAsync("CustomBackgroundPath"))?.ToString() ?? string.Empty;
		string slideshowFolder = (await _localSettingsService.ReadSettingAsync("BackgroundSlideshowFolder"))?.ToString() ?? string.Empty;
		object intervalJson = await _localSettingsService.ReadSettingAsync("BackgroundSlideshowInterval");
		object randomTypeJson = await _localSettingsService.ReadSettingAsync("RandomBackgroundType");
		string bingCopyright = (await _localSettingsService.ReadSettingAsync("BingWallpaperCopyright"))?.ToString() ?? string.Empty;
		bool bingChange = await ReadBoolSettingAsync("IsBingBackgroundChangeOnStartupEnabled", fallback: true);
		object obj2 = await _localSettingsService.ReadSettingAsync("BingWallpaperYear");
		int bingYear = 0;
		if (obj2 != null)
		{
			int.TryParse(obj2.ToString(), out bingYear);
		}
		bool isBingOfficial = await ReadBoolSettingAsync("IsBingWallpaperOfficial");
		bool isRandom = await ReadBoolSettingAsync("IsRandomBackgroundEnabled");
		bool isPinned = await ReadBoolSettingAsync("IsRandomBackgroundPinned");
		bool isBing = await ReadBoolSettingAsync("IsBingBackgroundEnabled");
		bool isBackgroundEnabled = await ReadBoolSettingAsync("IsBackgroundEnabled", fallback: true);
		bool isSlideshow = await ReadBoolSettingAsync("IsBackgroundSlideshowEnabled");
		return new ImageSourceSettingsSnapshot(server, customApiUrl, string.IsNullOrWhiteSpace(customPath) ? string.Empty : customPath, string.IsNullOrWhiteSpace(slideshowFolder) ? string.Empty : slideshowFolder, (intervalJson != null) ? Math.Max(1, Convert.ToInt32(intervalJson)) : 60, RandomBackgroundService.ParseType(randomTypeJson?.ToString()), bingCopyright, bingChange, isRandom, isPinned, isBing, isBackgroundEnabled, isSlideshow, bingYear, isBingOfficial);
	}

	private async Task<bool> ReadBoolSettingAsync(string key, bool fallback = false)
	{
		try
		{
			object obj = await _localSettingsService.ReadSettingAsync(key);
			if (obj is bool)
			{
				return (bool)obj;
			}
			if (obj is string value && bool.TryParse(value, out var result))
			{
				return result;
			}
			return (obj != null) ? Convert.ToBoolean(obj) : fallback;
		}
		catch
		{
			return fallback;
		}
	}

	private void OnIsBingOfficialChanged(bool value)
	{
		if (!_isLoadingSettings)
		{
			HandleBingOfficialChangedAsync(value);
		}
	}

	private void OnSelectedBingYearOptionChanged(BingYearOption? value)
	{
		if (!_isLoadingSettings)
		{
			HandleBingYearChangedAsync(value);
		}
	}

	private async Task HandleBingOfficialChangedAsync(bool value)
	{
		_ = 1;
		try
		{
			await _localSettingsService.SaveSettingAsync("IsBingWallpaperOfficial", value);
			if (SelectedTab == ImageSourceTab.Bing)
			{
				await ReloadBingImageAsync();
			}
		}
		catch (Exception ex)
		{
			StatusText = ex.Message;
		}
	}

	private async Task HandleBingYearChangedAsync(BingYearOption? option)
	{
		if (option == null)
		{
			return;
		}
		try
		{
			await _localSettingsService.SaveSettingAsync("BingWallpaperYear", option.Year);
			if (!IsBingOfficial && SelectedTab == ImageSourceTab.Bing)
			{
				await ReloadBingImageAsync();
			}
		}
		catch (Exception ex)
		{
			StatusText = ex.Message;
		}
	}

	private async Task ReloadBingImageAsync()
	{
		int requestVersion = ++_requestVersion;
		StartLoading(requestVersion);
		await PickBingImageAsync(requestVersion);
	}

	private void OnIsRandomBackgroundPinnedChanged(bool value)
	{
		if (!_isLoadingSettings && !_isUpdatingRandomPin)
		{
			HandleRandomPinnedChangedAsync(value);
		}
	}

	private async Task HandleRandomPinnedChangedAsync(bool value)
	{
		_ = 2;
		try
		{
			bool flag = value;
			if (flag)
			{
				flag = !(await RandomBackgroundService.PinCurrentImageAsync());
			}
			if (flag)
			{
				_isUpdatingRandomPin = true;
				IsRandomBackgroundPinned = false;
				_isUpdatingRandomPin = false;
				StatusText = "ImageSource_RandomPinFailed".GetLocalized();
				return;
			}
			await _localSettingsService.SaveSettingAsync("IsRandomBackgroundPinned", value);
			if (value)
			{
				StatusText = string.Empty;
			}
			if (App.MainWindow is MainWindow mainWindow)
			{
				await mainWindow.ReloadRandomBackgroundAsync(forceNewImage: true);
			}
			else
			{
				WeakReferenceMessenger.Default.Send(new BackgroundRefreshMessage());
			}
		}
		catch (Exception)
		{
			_isUpdatingRandomPin = true;
			IsRandomBackgroundPinned = !value;
			_isUpdatingRandomPin = false;
			StatusText = "ImageSource_RandomPinFailed".GetLocalized();
		}
	}

	private async Task HandleServerChangedAsync(ServerType server)
	{
		_ = 4;
		try
		{
			await _localSettingsService.SaveSettingAsync("BackgroundServer", (int)server);
			CurrentBackgroundApiUrl = (string.IsNullOrWhiteSpace(CustomBackgroundApiUrl) ? GetDefaultBackgroundApiUrl(server) : CustomBackgroundApiUrl);
			await _localSettingsService.SaveSettingAsync("SelectedOnlineBackgroundUrl", string.Empty);
			await _localSettingsService.SaveSettingAsync("SelectedOnlineBackgroundIsVideo", value: false);
			await _localSettingsService.SaveSettingAsync("BackgroundJsonHash", string.Empty);
			UpdateSourceInfo();
			if (SelectedTab == ImageSourceTab.Official)
			{
				int requestVersion = ++_requestVersion;
				StartLoading(requestVersion);
				await PickOfficialImageAsync(requestVersion);
			}
		}
		catch (Exception ex)
		{
			StatusText = ex.Message;
		}
	}

	private async Task HandleRandomTypeChangedAsync(RandomBackgroundType type)
	{
		_ = 1;
		try
		{
			await _localSettingsService.SaveSettingAsync("RandomBackgroundType", type.ToString());
			UpdateSourceInfo();
			if (SelectedTab == ImageSourceTab.RandomBlueArchive)
			{
				int requestVersion = ++_requestVersion;
				StartLoading(requestVersion);
				await ReloadRandomAsync(forceNewImage: true, requestVersion);
			}
		}
		catch (Exception ex)
		{
			StatusText = ex.Message;
		}
	}

	private async Task HandleSlideshowIntervalChangedAsync(int interval)
	{
		try
		{
			int num = Math.Max(1, interval);
			if (num != interval)
			{
				SlideshowInterval = num;
				return;
			}
			await _localSettingsService.SaveSettingAsync("BackgroundSlideshowInterval", num);
			if (SelectedTab == ImageSourceTab.Slideshow && HasSlideshowFolder)
			{
				StartLoading(++_requestVersion);
				RefreshBackground();
			}
		}
		catch (Exception ex)
		{
			StatusText = ex.Message;
		}
	}

	public void ApplyBackgroundResult(BackgroundRenderResult? result)
	{
		if ((SelectedTab != ImageSourceTab.Custom || HasCustomBackground) && (SelectedTab != ImageSourceTab.Slideshow || HasSlideshowFolder))
		{
			if (result == null || result.IsFallback || result.ImageSource == null)
			{
				PreviewImage = null;
				IsPreviewFallback = true;
				IsPreviewVideo = result?.IsVideo ?? false;
				PreviewGlyph = (IsPreviewVideo ? "\ue714" : "\ueb9f");
			}
			else
			{
				PreviewImage = result.ImageSource;
				IsPreviewFallback = false;
				IsPreviewVideo = false;
				PreviewGlyph = "\ueb9f";
			}
			if (result != null && !result.IsFallback)
			{
				StatusText = string.Empty;
			}
			IsPreviewLoading = false;
		}
	}

	public void SetPreviewFailure()
	{
		PreviewImage = null;
		IsPreviewFallback = true;
		IsPreviewVideo = false;
		PreviewGlyph = "\ueb9f";
		IsPreviewLoading = false;
	}

	private void RefreshBackground()
	{
		WeakReferenceMessenger.Default.Send(new BackgroundRefreshMessage());
	}

	private void StartLoading(int requestVersion)
	{
		IsPreviewLoading = true;
		ClearLoadingAfterDelayAsync(requestVersion);
	}

	private async Task ClearLoadingAfterDelayAsync(int requestVersion)
	{
		await Task.Delay(TimeSpan.FromSeconds(15.0));
		if (requestVersion == _requestVersion && IsPreviewLoading)
		{
			IsPreviewLoading = false;
		}
	}

	private void ClearPreview(string statusKey)
	{
		PreviewImage = null;
		IsPreviewFallback = true;
		IsPreviewVideo = false;
		PreviewGlyph = "\ueb9f";
		IsPreviewLoading = false;
		StatusText = statusKey.GetLocalized();
	}

	private void UpdateSourceInfo()
	{
		SourceTitle = SelectedTab switch
		{
			ImageSourceTab.Official => "ImageSource_SourceOfficial".GetLocalized(), 
			ImageSourceTab.RandomBlueArchive => "ImageSource_SourceRandom".GetLocalized(), 
			ImageSourceTab.Bing => "ImageSource_SourceBing".GetLocalized(), 
			ImageSourceTab.Custom => "ImageSource_SourceCustom".GetLocalized(), 
			ImageSourceTab.Slideshow => "ImageSource_SourceSlideshow".GetLocalized(), 
			_ => "ImageSource_Title".GetLocalized(), 
		};
		SourceCaption = SelectedTab switch
		{
			ImageSourceTab.Official => (SelectedServer == ServerType.OS) ? "ServerGlobal".GetLocalized() : "ServerCN".GetLocalized(), 
			ImageSourceTab.RandomBlueArchive => RandomType switch
			{
				RandomBackgroundType.Home => "BgSourceRandomModeHome".GetLocalized(), 
				RandomBackgroundType.Cg => "BgSourceRandomModeCg".GetLocalized(), 
				_ => "BgSourceRandomModeAll".GetLocalized(), 
			}, 
			ImageSourceTab.Bing => string.IsNullOrWhiteSpace(BingCopyright) ? "ImageSource_SourceBing".GetLocalized() : BingCopyright, 
			ImageSourceTab.Custom => HasCustomBackground ? CustomPath : "ImageSource_CustomEmpty".GetLocalized(), 
			ImageSourceTab.Slideshow => HasSlideshowFolder ? SlideshowFolder : "ImageSource_SlideshowEmpty".GetLocalized(), 
			_ => string.Empty, 
		};
	}

	public async Task SelectTabAsync(ImageSourceTab tab, bool forceNewImage = false)
	{
		_ = Environment.TickCount64;
		int requestVersion = ++_requestVersion;
		if (App.MainWindow is MainWindow mainWindow)
		{
			mainWindow.CancelPendingBackgroundLoad();
		}
		_isStepping = true;
		SelectedTab = tab;
		StatusText = string.Empty;
		try
		{
			switch (tab)
			{
			case ImageSourceTab.Official:
			{
				await SaveSourceFlagsAsync(ImageSourceTab.Official, requestVersion);
				if (requestVersion != _requestVersion)
				{
					break;
				}
				StartLoading(requestVersion);
				string value2 = (await _localSettingsService.ReadSettingAsync("SelectedOnlineBackgroundUrl"))?.ToString();
				if (requestVersion == _requestVersion)
				{
					if (forceNewImage || string.IsNullOrWhiteSpace(value2))
					{
						await PickOfficialImageAsync(requestVersion);
					}
					else
					{
						RefreshBackground();
					}
				}
				break;
			}
			case ImageSourceTab.RandomBlueArchive:
				await SaveSourceFlagsAsync(ImageSourceTab.RandomBlueArchive, requestVersion);
				if (requestVersion == _requestVersion)
				{
					StartLoading(requestVersion);
					await ReloadRandomAsync(forceNewImage, requestVersion);
				}
				break;
			case ImageSourceTab.Bing:
			{
				await SaveSourceFlagsAsync(ImageSourceTab.Bing, requestVersion);
				if (requestVersion != _requestVersion)
				{
					break;
				}
				StartLoading(requestVersion);
				string value = (await _localSettingsService.ReadSettingAsync("BingWallpaperUrl"))?.ToString();
				if (requestVersion == _requestVersion)
				{
					if (forceNewImage || string.IsNullOrWhiteSpace(value))
					{
						await PickBingImageAsync(requestVersion);
					}
					else
					{
						RefreshBackground();
					}
				}
				break;
			}
			case ImageSourceTab.Custom:
				if (!HasCustomBackground)
				{
					ClearPreview("ImageSource_CustomEmpty");
					break;
				}
				await SaveSourceFlagsAsync(ImageSourceTab.Custom, requestVersion);
				if (requestVersion == _requestVersion)
				{
					StartLoading(requestVersion);
					RefreshBackground();
				}
				break;
			case ImageSourceTab.Slideshow:
				if (!HasSlideshowFolder)
				{
					ClearPreview("ImageSource_SlideshowEmpty");
					break;
				}
				await SaveSourceFlagsAsync(ImageSourceTab.Slideshow, requestVersion);
				if (requestVersion == _requestVersion)
				{
					await _localSettingsService.SaveSettingAsync("BackgroundSlideshowInterval", SlideshowInterval);
					if (requestVersion == _requestVersion)
					{
						StartLoading(requestVersion);
						RefreshBackground();
					}
				}
				break;
			}
		}
		catch (Exception ex)
		{
			if (requestVersion == _requestVersion)
			{
				StatusText = ex.Message;
				IsPreviewLoading = false;
			}
		}
		finally
		{
			if (requestVersion == _requestVersion)
			{
				_isStepping = false;
			}
		}
	}

	private async Task StepAsync(int direction)
	{
		if (!CanStep || _isStepping)
		{
			return;
		}
		_isStepping = true;
		int requestVersion = ++_requestVersion;
		StatusText = string.Empty;
		try
		{
			switch (SelectedTab)
			{
			case ImageSourceTab.Official:
				StartLoading(requestVersion);
				await PickOfficialImageAsync(requestVersion);
				break;
			case ImageSourceTab.RandomBlueArchive:
				StartLoading(requestVersion);
				await ReloadRandomAsync(forceNewImage: true, requestVersion);
				break;
			case ImageSourceTab.Bing:
				StartLoading(requestVersion);
				await PickBingImageAsync(requestVersion);
				break;
			case ImageSourceTab.Slideshow:
				StartLoading(requestVersion);
				if (App.MainWindow is MainWindow mainWindow && !(await mainWindow.StepSlideshowAsync(direction)) && requestVersion == _requestVersion)
				{
					IsPreviewLoading = false;
				}
				break;
			case ImageSourceTab.Custom:
				break;
			}
		}
		catch (Exception ex)
		{
			if (requestVersion == _requestVersion)
			{
				StatusText = ex.Message;
				IsPreviewLoading = false;
			}
		}
		finally
		{
			if (requestVersion == _requestVersion)
			{
				_isStepping = false;
			}
		}
	}

	private async Task SaveSourceFlagsAsync(ImageSourceTab tab, int requestVersion)
	{
		await _sourceFlagsGate.WaitAsync();
		try
		{
			if (requestVersion == _requestVersion)
			{
				bool value = tab == ImageSourceTab.RandomBlueArchive;
				bool bing = tab == ImageSourceTab.Bing;
				bool slideshow = tab == ImageSourceTab.Slideshow;
				bool flag = (uint)(tab - 3) <= 1u;
				bool custom = flag;
				await _localSettingsService.SaveSettingAsync("IsRandomBackgroundEnabled", value);
				await _localSettingsService.SaveSettingAsync("IsBingBackgroundEnabled", bing);
				await _localSettingsService.SaveSettingAsync("IsBackgroundSlideshowEnabled", slideshow);
				await _localSettingsService.SaveSettingAsync("IsBackgroundEnabled", custom);
			}
		}
		finally
		{
			_sourceFlagsGate.Release();
		}
	}

	private async Task SelectCustomBackgroundAsync()
	{
		_ = 2;
		try
		{
			string text = await _filePickerService.PickImageOrVideoAsync();
			if (string.IsNullOrWhiteSpace(text))
			{
				return;
			}
			bool flag;
			switch (Path.GetExtension(text).ToLowerInvariant())
			{
			case ".mp4":
			case ".webm":
			case ".mkv":
			case ".avi":
			case ".mov":
				flag = true;
				break;
			default:
				flag = false;
				break;
			}
			if (flag && !_devBuildDetectionService.IsDevBuild)
			{
				StatusText = "Settings_LiveWallpaperDevOnly".GetLocalized();
				return;
			}
			int requestVersion = ++_requestVersion;
			if (App.MainWindow is MainWindow mainWindow)
			{
				mainWindow.CancelPendingBackgroundLoad();
			}
			CustomPath = text;
			HasCustomBackground = true;
			await _localSettingsService.SaveSettingAsync("CustomBackgroundPath", text);
			if (requestVersion == _requestVersion)
			{
				await SaveSourceFlagsAsync(ImageSourceTab.Custom, requestVersion);
				if (requestVersion == _requestVersion)
				{
					SelectedTab = ImageSourceTab.Custom;
					StartLoading(requestVersion);
					RefreshBackground();
				}
			}
		}
		catch (Exception ex)
		{
			StatusText = ex.Message;
			IsPreviewLoading = false;
		}
	}

	private async Task ClearCustomBackgroundAsync()
	{
		try
		{
			await _localSettingsService.SaveSettingAsync<string>("CustomBackgroundPath", null);
			CustomPath = string.Empty;
			HasCustomBackground = false;
			UpdateSourceInfo();
			if (SelectedTab == ImageSourceTab.Custom)
			{
				ClearPreview("ImageSource_CustomEmpty");
			}
		}
		catch (Exception ex)
		{
			StatusText = ex.Message;
		}
	}

	private async Task SelectSlideshowFolderAsync()
	{
		_ = 3;
		try
		{
			string text = await _filePickerService.PickFolderAsync();
			if (string.IsNullOrWhiteSpace(text))
			{
				return;
			}
			int requestVersion = ++_requestVersion;
			if (App.MainWindow is MainWindow mainWindow)
			{
				mainWindow.CancelPendingBackgroundLoad();
			}
			SlideshowFolder = text;
			HasSlideshowFolder = true;
			await _localSettingsService.SaveSettingAsync("BackgroundSlideshowFolder", text);
			if (requestVersion != _requestVersion)
			{
				return;
			}
			await SaveSourceFlagsAsync(ImageSourceTab.Slideshow, requestVersion);
			if (requestVersion == _requestVersion)
			{
				await _localSettingsService.SaveSettingAsync("BackgroundSlideshowInterval", SlideshowInterval);
				if (requestVersion == _requestVersion)
				{
					SelectedTab = ImageSourceTab.Slideshow;
					StartLoading(requestVersion);
					RefreshBackground();
				}
			}
		}
		catch (Exception ex)
		{
			StatusText = ex.Message;
			IsPreviewLoading = false;
		}
	}

	private async Task ClearSlideshowFolderAsync()
	{
		try
		{
			await _localSettingsService.SaveSettingAsync<string>("BackgroundSlideshowFolder", null);
			SlideshowFolder = string.Empty;
			HasSlideshowFolder = false;
			UpdateSourceInfo();
			if (SelectedTab == ImageSourceTab.Slideshow)
			{
				if (App.MainWindow is MainWindow mainWindow)
				{
					mainWindow.StopSlideshowBackground();
				}
				ClearPreview("ImageSource_SlideshowEmpty");
			}
		}
		catch (Exception ex)
		{
			StatusText = ex.Message;
		}
	}

	private async Task SaveBackgroundApiAsync()
	{
		_ = 4;
		try
		{
			string normalized = CustomBackgroundApiUrl.Trim();
			if (!string.IsNullOrEmpty(normalized) && (!Uri.TryCreate(normalized, UriKind.Absolute, out Uri result) || (result.Scheme != Uri.UriSchemeHttp && result.Scheme != Uri.UriSchemeHttps)))
			{
				StatusText = "ImageSource_InvalidApiUrl".GetLocalized();
				return;
			}
			CustomBackgroundApiUrl = normalized;
			await _localSettingsService.SaveSettingAsync("CustomBackgroundApiUrl", normalized);
			CurrentBackgroundApiUrl = (string.IsNullOrWhiteSpace(normalized) ? GetDefaultBackgroundApiUrl(SelectedServer) : normalized);
			await _localSettingsService.SaveSettingAsync("BackgroundJsonHash", string.Empty);
			await _localSettingsService.SaveSettingAsync("SelectedOnlineBackgroundUrl", string.Empty);
			await _localSettingsService.SaveSettingAsync("SelectedOnlineBackgroundIsVideo", value: false);
			StatusText = string.Empty;
			if (SelectedTab == ImageSourceTab.Official)
			{
				int requestVersion = ++_requestVersion;
				StartLoading(requestVersion);
				await PickOfficialImageAsync(requestVersion);
			}
		}
		catch (Exception ex)
		{
			StatusText = ex.Message;
		}
	}

	private async Task ResetBackgroundApiAsync()
	{
		CustomBackgroundApiUrl = string.Empty;
		await SaveBackgroundApiAsync();
	}

	private async Task PickOfficialImageAsync(int requestVersion)
	{
		_ = 3;
		try
		{
			ServerType selectedServer = SelectedServer;
			List<BackgroundUrlInfo> source = await _hoyoverseBackgroundService.GetAvailableBackgroundsAsync(selectedServer);
			if (requestVersion != _requestVersion || SelectedTab != ImageSourceTab.Official)
			{
				return;
			}
			List<BackgroundUrlInfo> images = source.Where((BackgroundUrlInfo item) => !item.IsVideo && !string.IsNullOrWhiteSpace(item.Url)).ToList();
			if (images.Count == 0)
			{
				StatusText = "OfficialBgWindow_Empty".GetLocalized();
				RefreshBackground();
				return;
			}
			string currentUrl = (await _localSettingsService.ReadSettingAsync("SelectedOnlineBackgroundUrl"))?.ToString();
			if (requestVersion == _requestVersion && SelectedTab == ImageSourceTab.Official)
			{
				List<BackgroundUrlInfo> list = (string.IsNullOrWhiteSpace(currentUrl) ? images : images.Where((BackgroundUrlInfo item) => !string.Equals(item.Url, currentUrl, StringComparison.OrdinalIgnoreCase)).ToList());
				if (list.Count == 0)
				{
					list = images;
				}
				BackgroundUrlInfo backgroundUrlInfo = list[Random.Shared.Next(list.Count)];
				await _localSettingsService.SaveSettingAsync("SelectedOnlineBackgroundUrl", backgroundUrlInfo.Url);
				await _localSettingsService.SaveSettingAsync("SelectedOnlineBackgroundIsVideo", value: false);
				if (requestVersion == _requestVersion && SelectedTab == ImageSourceTab.Official)
				{
					RefreshBackground();
				}
			}
		}
		catch (Exception ex)
		{
			if (requestVersion == _requestVersion && SelectedTab == ImageSourceTab.Official)
			{
				StatusText = ex.Message;
				IsPreviewLoading = false;
			}
		}
	}

	private async Task PickBingImageAsync(int requestVersion)
	{
		_ = 3;
		try
		{
			string excludedUrl = (await _localSettingsService.ReadSettingAsync("BingWallpaperUrl"))?.ToString();
			BingWallpaperItem wallpaper = await _bingWallpaperService.GetRandomWallpaperAsync(excludedUrl, SelectedBingYearOption?.Year ?? 0, IsBingOfficial);
			if (requestVersion != _requestVersion || SelectedTab != ImageSourceTab.Bing)
			{
				return;
			}
			if (wallpaper == null)
			{
				StatusText = "ImageSource_BingEmpty".GetLocalized();
				RefreshBackground();
				return;
			}
			await _localSettingsService.SaveSettingAsync("BingWallpaperUrl", wallpaper.Url);
			await _localSettingsService.SaveSettingAsync("BingWallpaperCopyright", wallpaper.Copyright);
			if (requestVersion == _requestVersion && SelectedTab == ImageSourceTab.Bing)
			{
				BingCopyright = wallpaper.Copyright;
				UpdateSourceInfo();
				RefreshBackground();
			}
		}
		catch (Exception ex)
		{
			if (requestVersion == _requestVersion && SelectedTab == ImageSourceTab.Bing)
			{
				StatusText = ex.Message;
				IsPreviewLoading = false;
			}
		}
	}

	private async Task ReloadRandomAsync(bool forceNewImage, int requestVersion)
	{
		if (requestVersion == _requestVersion)
		{
			if (App.MainWindow is MainWindow mainWindow)
			{
				await mainWindow.ReloadRandomBackgroundAsync(forceNewImage);
			}
			else
			{
				RefreshBackground();
			}
		}
	}

	private static string GetDefaultBackgroundApiUrl(ServerType server)
	{
		if (server == ServerType.OS)
		{
			return "https://sg-hyp-api.hoyoverse.com/hyp/hyp-connect/api/getAllGameBasicInfo?launcher_id=VYTpXlbWo8&game_id=gopR6Cufr3&language=zh-cn";
		}
		return "https://hyp-api.mihoyo.com/hyp/hyp-connect/api/getAllGameBasicInfo?launcher_id=jGHBHlcOq1&language=zh-cn&game_id=1Z8W5NHUQb";
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnSelectedTabChanged(ImageSourceTab value)
	{
		UpdateSourceInfo();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnBingCopyrightChanged(string value)
	{
		UpdateSourceInfo();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnBingChangeOnStartupChanged(bool value)
	{
		if (!_isLoadingSettings)
		{
			_localSettingsService.SaveSettingAsync("IsBingBackgroundChangeOnStartupEnabled", value);
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnCustomPathChanged(string value)
	{
		UpdateSourceInfo();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnSlideshowFolderChanged(string value)
	{
		UpdateSourceInfo();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnSlideshowIntervalChanged(int value)
	{
		if (!_isLoadingSettings)
		{
			HandleSlideshowIntervalChangedAsync(value);
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnSelectedServerChanged(ServerType value)
	{
		if (!_isLoadingSettings)
		{
			HandleServerChangedAsync(value);
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnRandomTypeChanged(RandomBackgroundType value)
	{
		if (!_isLoadingSettings)
		{
			HandleRandomTypeChangedAsync(value);
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnHasCustomBackgroundChanged(bool value)
	{
		UpdateSourceInfo();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnHasSlideshowFolderChanged(bool value)
	{
		UpdateSourceInfo();
	}
}
