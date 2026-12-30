using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using FufuLauncher.Services;
using Microsoft.UI.Xaml;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using Windows.Storage.Pickers;
using Windows.System;
using Windows.System.UserProfile;

namespace FufuLauncher.ViewModels;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Data.INotifyPropertyChanged")]
[WinRTExposedType(typeof(FufuLauncher_Models_FufuCloudUigfUidItemWinRTTypeDetails))]
public class AgreementViewModel : ObservableObject
{
	private readonly ILocalSettingsService _localSettingsService;

	[ObservableProperty]
	[NotifyPropertyChangedFor("AgreementVisibility")]
	[NotifyPropertyChangedFor("IconCheckVisibility")]
	[NotifyPropertyChangedFor("DataDirVisibility")]
	private bool _isAgreementChecked;

	[ObservableProperty]
	[NotifyPropertyChangedFor("HintVisibility")]
	[NotifyPropertyChangedFor("CanAcceptAgreement")]
	private bool _hasReadAgreement;

	[ObservableProperty]
	[NotifyPropertyChangedFor("AgreementVisibility")]
	[NotifyPropertyChangedFor("IconCheckVisibility")]
	[NotifyPropertyChangedFor("DataDirVisibility")]
	[NotifyPropertyChangedFor("CompleteVisibility")]
	private bool _isIconCheckMode;

	[ObservableProperty]
	[NotifyPropertyChangedFor("AgreementVisibility")]
	[NotifyPropertyChangedFor("IconCheckVisibility")]
	[NotifyPropertyChangedFor("DataDirVisibility")]
	[NotifyPropertyChangedFor("TrustVisibility")]
	[NotifyPropertyChangedFor("CompleteVisibility")]
	private bool _isDataDirMode;

	[ObservableProperty]
	[NotifyPropertyChangedFor("AgreementVisibility")]
	[NotifyPropertyChangedFor("IconCheckVisibility")]
	[NotifyPropertyChangedFor("DataDirVisibility")]
	[NotifyPropertyChangedFor("TrustVisibility")]
	[NotifyPropertyChangedFor("CompleteVisibility")]
	private bool _isTrustMode;

	[ObservableProperty]
	[NotifyPropertyChangedFor("AgreementVisibility")]
	[NotifyPropertyChangedFor("IconCheckVisibility")]
	[NotifyPropertyChangedFor("DataDirVisibility")]
	[NotifyPropertyChangedFor("TrustVisibility")]
	[NotifyPropertyChangedFor("CompleteVisibility")]
	private bool _isCompleteMode;

	[ObservableProperty]
	private string _dataPath = AppPaths.DataDir;

	[ObservableProperty]
	private string _cachePath = AppPaths.CacheDir;

	[ObservableProperty]
	private bool _isTelemetryEnabled;

	[ObservableProperty]
	private string _agreementText = string.Empty;

	[ObservableProperty]
	[NotifyPropertyChangedFor("LoadingVisibility")]
	[NotifyPropertyChangedFor("HintVisibility")]
	[NotifyPropertyChangedFor("CanAcceptAgreement")]
	private bool _isAgreementLoading;

	[ObservableProperty]
	[NotifyPropertyChangedFor("AgreementErrorVisibility")]
	[NotifyPropertyChangedFor("HintVisibility")]
	[NotifyPropertyChangedFor("SkipHintVisibility")]
	[NotifyPropertyChangedFor("CanAcceptAgreement")]
	private bool _hasAgreementLoadFailed;

	[ObservableProperty]
	[NotifyPropertyChangedFor("PathErrorVisibility")]
	private string _pathError = string.Empty;

	public Visibility AgreementVisibility
	{
		get
		{
			if (IsIconCheckMode || IsDataDirMode || IsTrustMode || IsCompleteMode)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility IconCheckVisibility
	{
		get
		{
			if (!IsIconCheckMode || IsDataDirMode || IsTrustMode || IsCompleteMode)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility DataDirVisibility
	{
		get
		{
			if (!IsDataDirMode || IsTrustMode || IsCompleteMode)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility TrustVisibility
	{
		get
		{
			if (!IsTrustMode || IsCompleteMode)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility CompleteVisibility
	{
		get
		{
			if (!IsCompleteMode)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility HintVisibility
	{
		get
		{
			if (!HasReadAgreement && !HasAgreementLoadFailed && !IsAgreementLoading)
			{
				return Visibility.Visible;
			}
			return Visibility.Collapsed;
		}
	}

	public Visibility LoadingVisibility
	{
		get
		{
			if (!IsAgreementLoading)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility AgreementErrorVisibility
	{
		get
		{
			if (!HasAgreementLoadFailed)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility SkipHintVisibility => Visibility.Collapsed;

	public bool CanAcceptAgreement
	{
		get
		{
			if (HasReadAgreement && !HasAgreementLoadFailed)
			{
				return !IsAgreementLoading;
			}
			return false;
		}
	}

	private static bool IsSimplifiedChinese
	{
		get
		{
			string text = ResourceExtensions.CurrentCulture;
			if (string.IsNullOrWhiteSpace(text))
			{
				text = GlobalizationPreferences.Languages.FirstOrDefault();
			}
			return text?.StartsWith("zh", StringComparison.OrdinalIgnoreCase) ?? false;
		}
	}

	public IAsyncRelayCommand TroubleshootIconsCommand { get; }

	public IAsyncRelayCommand BrowseDataPathCommand { get; }

	public IAsyncRelayCommand BrowseCachePathCommand { get; }

	public Visibility PathErrorVisibility
	{
		get
		{
			if (!string.IsNullOrEmpty(PathError))
			{
				return Visibility.Visible;
			}
			return Visibility.Collapsed;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsAgreementChecked
	{
		get
		{
			return _isAgreementChecked;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isAgreementChecked, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsAgreementChecked);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AgreementVisibility);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IconCheckVisibility);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.DataDirVisibility);
				_isAgreementChecked = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsAgreementChecked);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AgreementVisibility);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IconCheckVisibility);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.DataDirVisibility);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool HasReadAgreement
	{
		get
		{
			return _hasReadAgreement;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_hasReadAgreement, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HasReadAgreement);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HintVisibility);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CanAcceptAgreement);
				_hasReadAgreement = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HasReadAgreement);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HintVisibility);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CanAcceptAgreement);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsIconCheckMode
	{
		get
		{
			return _isIconCheckMode;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isIconCheckMode, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsIconCheckMode);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AgreementVisibility);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IconCheckVisibility);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.DataDirVisibility);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CompleteVisibility);
				_isIconCheckMode = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsIconCheckMode);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AgreementVisibility);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IconCheckVisibility);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.DataDirVisibility);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CompleteVisibility);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsDataDirMode
	{
		get
		{
			return _isDataDirMode;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isDataDirMode, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsDataDirMode);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AgreementVisibility);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IconCheckVisibility);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.DataDirVisibility);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.TrustVisibility);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CompleteVisibility);
				_isDataDirMode = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsDataDirMode);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AgreementVisibility);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IconCheckVisibility);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.DataDirVisibility);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.TrustVisibility);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CompleteVisibility);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsTrustMode
	{
		get
		{
			return _isTrustMode;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isTrustMode, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsTrustMode);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AgreementVisibility);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IconCheckVisibility);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.DataDirVisibility);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.TrustVisibility);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CompleteVisibility);
				_isTrustMode = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsTrustMode);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AgreementVisibility);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IconCheckVisibility);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.DataDirVisibility);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.TrustVisibility);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CompleteVisibility);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsCompleteMode
	{
		get
		{
			return _isCompleteMode;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isCompleteMode, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsCompleteMode);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AgreementVisibility);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IconCheckVisibility);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.DataDirVisibility);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.TrustVisibility);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CompleteVisibility);
				_isCompleteMode = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsCompleteMode);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AgreementVisibility);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IconCheckVisibility);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.DataDirVisibility);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.TrustVisibility);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CompleteVisibility);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string DataPath
	{
		get
		{
			return _dataPath;
		}
		[MemberNotNull("_dataPath")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_dataPath, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.DataPath);
				_dataPath = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.DataPath);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string CachePath
	{
		get
		{
			return _cachePath;
		}
		[MemberNotNull("_cachePath")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_cachePath, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CachePath);
				_cachePath = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CachePath);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsTelemetryEnabled
	{
		get
		{
			return _isTelemetryEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isTelemetryEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsTelemetryEnabled);
				_isTelemetryEnabled = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsTelemetryEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string AgreementText
	{
		get
		{
			return _agreementText;
		}
		[MemberNotNull("_agreementText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_agreementText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AgreementText);
				_agreementText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AgreementText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsAgreementLoading
	{
		get
		{
			return _isAgreementLoading;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isAgreementLoading, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsAgreementLoading);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.LoadingVisibility);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HintVisibility);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CanAcceptAgreement);
				_isAgreementLoading = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsAgreementLoading);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.LoadingVisibility);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HintVisibility);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CanAcceptAgreement);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool HasAgreementLoadFailed
	{
		get
		{
			return _hasAgreementLoadFailed;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_hasAgreementLoadFailed, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HasAgreementLoadFailed);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AgreementErrorVisibility);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HintVisibility);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SkipHintVisibility);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CanAcceptAgreement);
				_hasAgreementLoadFailed = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HasAgreementLoadFailed);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AgreementErrorVisibility);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HintVisibility);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SkipHintVisibility);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CanAcceptAgreement);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string PathError
	{
		get
		{
			return _pathError;
		}
		[MemberNotNull("_pathError")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_pathError, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.PathError);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.PathErrorVisibility);
				_pathError = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.PathError);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.PathErrorVisibility);
			}
		}
	}

	public async Task InitializeAgreementTextAsync()
	{
		if (!string.IsNullOrEmpty(AgreementText))
		{
			return;
		}
		bool wasLoadFailed = HasAgreementLoadFailed;
		IsAgreementLoading = true;
		HasAgreementLoadFailed = false;
		try
		{
			string text = await FetchAgreementTextAsync(IsSimplifiedChinese ? "offline://desktop/CN-UserAgreement.txt" : "offline://desktop/EN-UserAgreement.txt");
			if (IsUsableAgreement(text))
			{
				if (wasLoadFailed)
				{
					IsAgreementChecked = false;
				}
				AgreementText = text;
			}
			else
			{
				HasAgreementLoadFailed = true;
			}
		}
		catch (Exception)
		{
			HasAgreementLoadFailed = true;
		}
		finally
		{
			IsAgreementLoading = false;
		}
	}

	private static bool IsUsableAgreement(string text)
	{
		if (string.IsNullOrWhiteSpace(text) || text.Length < 80)
		{
			return false;
		}
		string text2 = text.Substring(0, Math.Min(200, text.Length));
		if (!text2.Contains("<html", StringComparison.OrdinalIgnoreCase))
		{
			return !text2.Contains("<!DOCTYPE", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	private static async Task<string> FetchAgreementTextAsync(string url)
	{
		byte[] bytes = await File.ReadAllBytesAsync(LocalFiles.Resolve((url == "offline://desktop/CN-UserAgreement.txt") ? "CN-UserAgreement.txt" : "EN-UserAgreement.txt"));
		return Encoding.UTF8.GetString(bytes).TrimStart('\ufeff').Replace("\r\n", "\n")
			.Replace('\r', '\n')
			.Trim();
	}

	public AgreementViewModel(ILocalSettingsService localSettingsService)
	{
		_localSettingsService = localSettingsService;
		TroubleshootIconsCommand = new AsyncRelayCommand(OnIconsMissingAsync);
		BrowseDataPathCommand = new AsyncRelayCommand(PickDataPathAsync);
		BrowseCachePathCommand = new AsyncRelayCommand(PickCachePathAsync);
	}

	public void EnterIconCheckStep()
	{
		IsIconCheckMode = true;
	}

	public void EnterDataDirStep()
	{
		IsDataDirMode = true;
	}

	public async Task InitTelemetryChoiceAsync()
	{
		IsTelemetryEnabled = await TelemetryOptIn.ResolveEnabledAsync(_localSettingsService);
	}

	public async Task<bool> TryPrepareDataDirStepAsync()
	{
		try
		{
			string text = AppPaths.ValidateCustomPaths(DataPath, CachePath);
			if (text != null)
			{
				PathError = text;
				return false;
			}
			AppPaths.SaveCustomPaths(DataPath, CachePath);
			AppPaths.FinalizeFirstRun();
			await TelemetryOptIn.SaveUserChoiceAsync(_localSettingsService, IsTelemetryEnabled);
			PathError = string.Empty;
			return true;
		}
		catch (Exception ex)
		{
			PathError = string.Format("StoragePath_Error_SaveFailed".GetLocalized(), ex.Message);
			return false;
		}
	}

	public void EnterTrustStep()
	{
		IsTrustMode = true;
	}

	public void EnterCompleteStep()
	{
		IsCompleteMode = true;
	}

	public async Task<bool> SaveAgreementAcceptedAsync()
	{
		_ = 1;
		try
		{
			if (!IsAgreementChecked || !CanAcceptAgreement)
			{
				return false;
			}
			bool flag = await _localSettingsService.TrySaveSettingAsync("UserAgreementAccepted", value: true);
			if (flag)
			{
				flag = await LocalAgreementConsent.SaveAcceptedAsync(_localSettingsService);
			}
			if (flag)
			{
				return true;
			}
			PathError = string.Format("StoragePath_Error_SaveFailed".GetLocalized(), "UserAgreementAccepted");
			return false;
		}
		catch (Exception ex)
		{
			PathError = string.Format("StoragePath_Error_SaveFailed".GetLocalized(), ex.Message);
			return false;
		}
	}

	public bool TryRestart()
	{
		if (AppRestartHelper.TryRestart())
		{
			return true;
		}
		return false;
	}

	private async Task OnIconsMissingAsync()
	{
		string text = "https://wwaoi.lanzouu.com/ig75f3hedlaj";
		if (!string.IsNullOrEmpty(text) && Uri.TryCreate(text, UriKind.Absolute, out Uri result))
		{
			await Launcher.LaunchUriAsync(result);
		}
	}

	private async Task PickDataPathAsync()
	{
		string text = await PickFolderAsync();
		if (text != null)
		{
			PathError = string.Empty;
			DataPath = text;
		}
	}

	private async Task PickCachePathAsync()
	{
		string text = await PickFolderAsync();
		if (text != null)
		{
			PathError = string.Empty;
			CachePath = text;
		}
	}

	private static async Task<string?> PickFolderAsync()
	{
		return await FilePickerService.PickFolderAsync(null, PickerLocationId.ComputerFolder);
	}
}
