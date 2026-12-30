using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;
using FufuLauncher.Helpers;
using FufuLauncher.Models;
using FufuLauncher.Services;
using Microsoft.UI.Dispatching;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using Windows.ApplicationModel.DataTransfer;

namespace FufuLauncher.ViewModels;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Data.INotifyPropertyChanged")]
[WinRTExposedType(typeof(FufuLauncher_Models_FufuCloudUigfUidItemWinRTTypeDetails))]
public class GachaViewModel : ObservableRecipient
{
	private readonly GachaService _gachaService;

	private Process? _captureProcess;

	private readonly DispatcherQueue _dispatcherQueue;

	private bool _isManualStop;

	private List<dynamic> _allGachaLogs = new List<object>();

	private readonly string _configPath = Path.Combine(AppPaths.DataDir, "gacha_config.json");

	[ObservableProperty]
	private string _inputUrl;

	[ObservableProperty]
	private string _statusMessage = "Common_Ready".GetLocalized();

	[ObservableProperty]
	[NotifyPropertyChangedFor("CanExport")]
	private bool _isAnalyzing;

	[ObservableProperty]
	private bool _isCapturing;

	[ObservableProperty]
	[NotifyPropertyChangedFor("CaptureButtonText")]
	private ObservableCollection<GachaStatistic> _statistics = new ObservableCollection<GachaStatistic>();

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? viewLoadedCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? startAnalysisCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? exportUigfCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? toggleCaptureCommand;

	public string CaptureButtonText
	{
		get
		{
			if (!IsCapturing)
			{
				return "Gacha_StartCaptureApp".GetLocalized();
			}
			return "Gacha_StopCapture".GetLocalized();
		}
	}

	public bool CanExport
	{
		get
		{
			if (!IsAnalyzing)
			{
				return Statistics.Count > 0;
			}
			return false;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string InputUrl
	{
		get
		{
			return _inputUrl;
		}
		[MemberNotNull("_inputUrl")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_inputUrl, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.InputUrl);
				_inputUrl = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.InputUrl);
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
	public bool IsAnalyzing
	{
		get
		{
			return _isAnalyzing;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isAnalyzing, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsAnalyzing);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CanExport);
				_isAnalyzing = value;
				OnIsAnalyzingChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsAnalyzing);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CanExport);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsCapturing
	{
		get
		{
			return _isCapturing;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isCapturing, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsCapturing);
				_isCapturing = value;
				OnIsCapturingChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsCapturing);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public ObservableCollection<GachaStatistic> Statistics
	{
		get
		{
			return _statistics;
		}
		[MemberNotNull("_statistics")]
		set
		{
			if (!EqualityComparer<ObservableCollection<GachaStatistic>>.Default.Equals(_statistics, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Statistics);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CaptureButtonText);
				_statistics = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Statistics);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CaptureButtonText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand ViewLoadedCommand => viewLoadedCommand ?? (viewLoadedCommand = new AsyncRelayCommand(OnViewLoadedAsync));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand StartAnalysisCommand => startAnalysisCommand ?? (startAnalysisCommand = new AsyncRelayCommand(StartAnalysisAsync));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand ExportUigfCommand => exportUigfCommand ?? (exportUigfCommand = new AsyncRelayCommand(ExportUigfAsync));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand ToggleCaptureCommand => toggleCaptureCommand ?? (toggleCaptureCommand = new AsyncRelayCommand(ToggleCaptureAsync));

	public GachaViewModel(GachaService gachaService)
	{
		_gachaService = gachaService;
		_dispatcherQueue = DispatcherQueue.GetForCurrentThread();
	}

	[RelayCommand]
	public async Task OnViewLoadedAsync()
	{
		await LoadConfigAndAutoRunAsync();
	}

	[RelayCommand]
	private async Task StartAnalysisAsync()
	{
		if (string.IsNullOrWhiteSpace(InputUrl))
		{
			StatusMessage = "Gacha_PleaseEnterValidUrl".GetLocalized();
			return;
		}
		string cleanUrl = _gachaService.ExtractBaseUrl(InputUrl);
		if (cleanUrl == null)
		{
			StatusMessage = "Gacha_InvalidUrlFormat".GetLocalized();
			return;
		}
		await SaveConfigAsync(InputUrl);
		IsAnalyzing = true;
		StatusMessage = "Gacha_WaitingForData".GetLocalized();
		Statistics.Clear();
		_allGachaLogs.Clear();
		try
		{
			foreach (string typeCode in GachaService.GachaTypes.Keys)
			{
				StatusMessage = string.Format("Gacha_FetchingType_Format".GetLocalized(), GachaService.GetPoolName(typeCode));
				List<GachaLogItem> list = await _gachaService.FetchGachaLogAsync(cleanUrl, typeCode, null, 0L);
				if (list.Count <= 0)
				{
					continue;
				}
				GachaStatistic item = _gachaService.AnalyzePool(typeCode, list);
				Statistics.Add(item);
				foreach (GachaLogItem item2 in list)
				{
					_allGachaLogs.Add(new
					{
						TypeCode = typeCode,
						Data = item2
					});
				}
			}
			StatusMessage = "Gacha_AnalysisCompleted".GetLocalized();
			OnPropertyChanged("CanExport");
		}
		catch (Exception ex)
		{
			StatusMessage = string.Format("Common_Error_Format".GetLocalized(), ex.Message);
		}
		finally
		{
			IsAnalyzing = false;
		}
	}

	[RelayCommand]
	private async Task ExportUigfAsync()
	{
		if (_allGachaLogs.Count == 0)
		{
			StatusMessage = "Gacha_NoDataToExport".GetLocalized();
			return;
		}
		try
		{
			StatusMessage = "Gacha_ExportingUigf".GetLocalized();
			string text = "";
			if (_allGachaLogs.Count > 0)
			{
				dynamic val = _allGachaLogs[0].Data;
				dynamic property = val.GetType().GetProperty("Uid");
				if (property != null)
				{
					text = property.GetValue(val)?.ToString() ?? "";
				}
			}
			string export_time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
			var info = new
			{
				uid = text,
				lang = "zh-cn",
				export_time = export_time,
				export_app = "FufuLauncher",
				export_app_version = "v1.0",
				uigf_version = "v2.2",
				export_timestamp = DateTimeOffset.Now.ToUnixTimeSeconds()
			};
			List<Dictionary<string, object>> list = new List<Dictionary<string, object>>();
			long num = 1000000000000000000L;
			foreach (dynamic allGachaLog in _allGachaLogs)
			{
				string text2 = (string)allGachaLog.TypeCode;
				dynamic val2 = allGachaLog.Data;
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary["uigf_gacha_type"] = text2;
				dictionary["gacha_type"] = (object)(GetPropValue(val2, "GachaType") ?? text2);
				dictionary["item_id"] = (object)(GetPropValue(val2, "ItemId") ?? "");
				dictionary["count"] = (object)(GetPropValue(val2, "Count") ?? "1");
				dictionary["time"] = (object)(GetPropValue(val2, "Time") ?? "");
				dictionary["name"] = (object)(GetPropValue(val2, "Name") ?? "");
				dictionary["item_type"] = (object)(GetPropValue(val2, "ItemType") ?? "");
				dictionary["rank_type"] = (object)(GetPropValue(val2, "RankType") ?? "");
				dictionary["id"] = (object)(GetPropValue(val2, "Id") ?? "");
				dictionary["uid"] = text;
				dictionary["lang"] = "zh-cn";
				if (string.IsNullOrEmpty(dictionary["id"]?.ToString()))
				{
					num++;
					dictionary["id"] = num.ToString();
				}
				list.Add(dictionary);
			}
			list.Sort(delegate(Dictionary<string, object> a, Dictionary<string, object> b)
			{
				long num2 = long.Parse(a["id"].ToString() ?? "0");
				long value2 = long.Parse(b["id"].ToString() ?? "0");
				return num2.CompareTo(value2);
			});
			var value = new { info, list };
			string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
			string fileName = (string.IsNullOrEmpty(text) ? "uigf_export.json" : (text + "_uigf.json"));
			string path = Path.Combine(folderPath, fileName);
			JsonSerializerOptions options = new JsonSerializerOptions
			{
				WriteIndented = true,
				Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
			};
			string contents = JsonSerializer.Serialize(value, options);
			await File.WriteAllTextAsync(path, contents);
			StatusMessage = string.Format("Gacha_ExportSuccess_Format".GetLocalized(), fileName);
		}
		catch (Exception ex)
		{
			StatusMessage = string.Format("Gacha_ExportFailed_Format".GetLocalized(), ex.Message);
		}
	}

	private object? GetPropValue(object obj, string propName)
	{
		return obj.GetType().GetProperty(propName)?.GetValue(obj);
	}

	[RelayCommand]
	private async Task ToggleCaptureAsync()
	{
		if (IsCapturing)
		{
			try
			{
				if (_captureProcess != null && !_captureProcess.HasExited)
				{
					_isManualStop = true;
					_captureProcess.Kill();
					StatusMessage = "Gacha_CaptureStoppedByUser".GetLocalized();
				}
				return;
			}
			catch (Exception ex)
			{
				StatusMessage = string.Format("Gacha_StopFailed_Format".GetLocalized(), ex.Message);
				return;
			}
		}
		try
		{
			_isManualStop = false;
			if (!(await HashValidationService.ValidateFilesAsync()))
			{
				StatusMessage = "祈愿记录组件未通过完整性校验，请从完整发布包恢复组件和校验文件。";
				return;
			}
			ProcessStartInfo startInfo = new ProcessStartInfo
			{
				FileName = HashValidationService.CapturePath,
				WorkingDirectory = AppContext.BaseDirectory,
				Arguments = "-run",
				UseShellExecute = true
			};
			_captureProcess = Process.Start(startInfo);
			if (_captureProcess != null)
			{
				IsCapturing = true;
				StatusMessage = "Gacha_CapturingOpenRecordInGame".GetLocalized();
				await _captureProcess.WaitForExitAsync();
				IsCapturing = false;
				if (!_isManualStop)
				{
					StatusMessage = "Gacha_CapturingReadingData".GetLocalized();
					await CheckClipboardAndRunAsync();
				}
			}
		}
		catch (Win32Exception)
		{
			IsCapturing = false;
			StatusMessage = "Gacha_CaptureAppNotFound".GetLocalized();
		}
		catch (Exception ex3)
		{
			IsCapturing = false;
			StatusMessage = string.Format("Common_Error_Format".GetLocalized(), ex3.Message);
		}
	}

	private async Task CheckClipboardAndRunAsync()
	{
		_dispatcherQueue.TryEnqueue(async delegate
		{
			_ = 1;
			try
			{
				DataPackageView content = Clipboard.GetContent();
				if (content.Contains(StandardDataFormats.Text))
				{
					string text = await content.GetTextAsync();
					if (!string.IsNullOrWhiteSpace(text) && text.Contains("authkey") && text.StartsWith("http"))
					{
						InputUrl = text;
						StatusMessage = "Gacha_UrlObtainedAutoLoading".GetLocalized();
						await StartAnalysisAsync();
					}
					else
					{
						StatusMessage = "Gacha_InvalidClipboardContent".GetLocalized();
					}
				}
			}
			catch
			{
				StatusMessage = "Gacha_ReadClipboardFailed".GetLocalized();
			}
		});
	}

	private async Task LoadConfigAndAutoRunAsync()
	{
		try
		{
			if (File.Exists(_configPath))
			{
				GachaConfig config = JsonSerializer.Deserialize<GachaConfig>(await File.ReadAllTextAsync(_configPath));
				if (config != null && !string.IsNullOrWhiteSpace(config.Url))
				{
					_dispatcherQueue.TryEnqueue(async delegate
					{
						InputUrl = config.Url;
						StatusMessage = "Gacha_HistoryLoadedAutoFetching".GetLocalized();
						await Task.Delay(500);
						await StartAnalysisAsync();
					});
				}
			}
			else
			{
				StatusMessage = "Gacha_NoHistoryFoundTryCapture".GetLocalized();
			}
		}
		catch (Exception ex)
		{
			StatusMessage = string.Format("Gacha_ReadConfigFailed_Format".GetLocalized(), ex.Message);
		}
	}

	private async Task SaveConfigAsync(string url)
	{
		try
		{
			string contents = JsonSerializer.Serialize(new GachaConfig
			{
				Url = url
			}, new JsonSerializerOptions
			{
				WriteIndented = true
			});
			await File.WriteAllTextAsync(_configPath, contents);
		}
		catch (Exception ex)
		{
			StatusMessage = string.Format("Common_SaveFailed_Format".GetLocalized(), ex.Message);
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsAnalyzingChanged(bool value)
	{
		OnPropertyChanged("CanExport");
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsCapturingChanged(bool value)
	{
		OnPropertyChanged("CaptureButtonText");
	}
}
