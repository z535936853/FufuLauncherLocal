using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Controls;
using FufuLauncher.Helpers;
using FufuLauncher.Models.GameServer;
using FufuLauncher.Services.GameServer;
using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using WinRT.Interop;
using Windows.Graphics;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
public sealed class GameUpdateWindow : Window, IComponentConnector
{
	private readonly string _gameDir;

	private readonly GameUpdateOperationKind _kind;

	private readonly bool _autoStart;

	private readonly GameServerScheme? _schemeOverride;

	private string _descriptionText = string.Empty;

	private CancellationTokenSource? _cts;

	private readonly GameServerDownloadMonitor _downloadMonitor = new GameServerDownloadMonitor();

	private readonly RemainingChunksTracker _remainingChunksTracker = new RemainingChunksTracker();

	private DownloadSpeedChartController? _chartController;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock TitleTextBlock;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock DescriptionTextBlock;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button StartBtn;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel ProgressPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock StatusText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ProgressBar ProgressBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock ProgressDetailText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock RemainingCountText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button CancelBtn;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ListView RemainingChunksList;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private SpeedGraph SpeedGraphChart;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	public event EventHandler<GameUpdateResult>? OperationCompleted;

	public GameUpdateWindow(string gameDir, GameUpdateOperationKind kind, bool autoStart = false, GameServerScheme? schemeOverride = null)
	{
		InitializeComponent();
		_gameDir = gameDir;
		_kind = kind;
		_autoStart = autoStart;
		_schemeOverride = schemeOverride;
		if (autoStart)
		{
			base.Activated += OnAutoStartActivated;
		}
		_chartController = new DownloadSpeedChartController(SpeedGraphChart, _downloadMonitor);
		SpeedGraphChart.NoDataText = "SpeedGraph_NoData".GetLocalized();
		RemainingChunksList.ItemsSource = _remainingChunksTracker.Chunks;
		ApplyKindTexts();
		base.SystemBackdrop = new MicaBackdrop();
		base.ExtendsContentIntoTitleBar = true;
		AppWindow.GetFromWindowId(Win32Interop.GetWindowIdFromWindow(WindowNative.GetWindowHandle(this))).Resize(new SizeInt32(600, 640));
	}

	private void OnAutoStartActivated(object sender, WindowActivatedEventArgs args)
	{
		base.Activated -= OnAutoStartActivated;
		if (StartBtn.IsEnabled)
		{
			BeginOperation();
		}
	}

	private unsafe void ApplyKindTexts()
	{
		object obj = _kind switch
		{
			GameUpdateOperationKind.Predownload => ("PreDownload_Title", "PreDownload_Description", "PreDownload_Start"), 
			GameUpdateOperationKind.Update => ("GameUpdate_UpdateTitle", "GameUpdate_UpdateDescription", "GameUpdate_UpdateStart"), 
			_ => ("GameUpdate_ApplyPredownloadTitle", "GameUpdate_ApplyPredownloadDescription", "GameUpdate_ApplyPredownloadStart"), 
		};
		string item = ((ValueTuple<string, string, string>*)(&obj))->Item1;
		string item2 = ((ValueTuple<string, string, string>*)(&obj))->Item2;
		string item3 = ((ValueTuple<string, string, string>*)(&obj))->Item3;
		base.Title = item.GetLocalized();
		TitleTextBlock.Text = item.GetLocalized();
		_descriptionText = item2.GetLocalized();
		DescriptionTextBlock.Text = _descriptionText;
		StartBtn.Content = item3.GetLocalized();
	}

	private void StartBtn_Click(object sender, RoutedEventArgs e)
	{
		BeginOperation();
	}

	private async void BeginOperation()
	{
		GameServerConfigurationService service = App.GetService<GameServerConfigurationService>();
		GameServerScheme currentScheme = _schemeOverride ?? service.TryDetectCurrentScheme(_gameDir);
		if (currentScheme == null)
		{
			await ShowMessageAsync("AdvancedServerSwitch_UnknownCurrent".GetLocalized());
			return;
		}
		DescriptionTextBlock.Text = _descriptionText + " · " + currentScheme.DisplayName;
		StartBtn.IsEnabled = false;
		ProgressPanel.Visibility = Visibility.Visible;
		ProgressBar.IsIndeterminate = true;
		ProgressDetailText.Text = string.Empty;
		CancelBtn.IsEnabled = true;
		_chartController.Start();
		_remainingChunksTracker.Reset();
		RemainingCountText.Text = string.Format("AdvancedServerSwitch_RemainingChunks".GetLocalized(), 0);
		_cts = new CancellationTokenSource();
		CancellationToken token = _cts.Token;
		Progress<GameServerConversionProgress> progress = new Progress<GameServerConversionProgress>(delegate(GameServerConversionProgress p)
		{
			base.DispatcherQueue.TryEnqueue(delegate
			{
				UpdateProgress(p);
			});
		});
		try
		{
			GameUpdateService updateService = App.GetService<GameUpdateService>();
			GameUpdateResult gameUpdateResult = await Task.Run(() => _kind switch
			{
				GameUpdateOperationKind.Predownload => updateService.PredownloadAsync(_gameDir, currentScheme, progress, UpdateStatus, token, _downloadMonitor, ShowConfirmAsync), 
				GameUpdateOperationKind.Update => updateService.UpdateAsync(_gameDir, currentScheme, usePredownloadAsTarget: false, progress, UpdateStatus, token, _downloadMonitor, ShowConfirmAsync), 
				_ => updateService.UpdateAsync(_gameDir, currentScheme, usePredownloadAsTarget: true, progress, UpdateStatus, token, _downloadMonitor, ShowConfirmAsync), 
			});
			_chartController.Stop();
			ProgressPanel.Visibility = Visibility.Collapsed;
			if ((uint)gameUpdateResult <= 1u)
			{
				this.OperationCompleted?.Invoke(this, gameUpdateResult);
			}
			switch (gameUpdateResult)
			{
			case GameUpdateResult.Completed:
				await ShowMessageAsync((_kind switch
				{
					GameUpdateOperationKind.Predownload => "PreDownload_Success", 
					GameUpdateOperationKind.Update => "GameUpdate_UpdateSuccess", 
					_ => "GameUpdate_ApplyPredownloadSuccess", 
				}).GetLocalized(), "AdvancedServerSwitch_Done".GetLocalized());
				break;
			case GameUpdateResult.NothingToDo:
			{
				string resourceKey2 = ((_kind == GameUpdateOperationKind.Predownload) ? "GameUpdate_NoPredownloadNeeded" : "GameUpdate_AlreadyLatest");
				await ShowMessageAsync(resourceKey2.GetLocalized(), base.Title);
				break;
			}
			case GameUpdateResult.Cancelled:
				UpdateStatus("AdvancedServerSwitch_Cancelled".GetLocalized());
				break;
			case GameUpdateResult.Failed:
			{
				_chartController.SetFailed();
				string resourceKey = ((_kind == GameUpdateOperationKind.Predownload) ? "PreDownload_Failed" : "GameUpdate_UpdateFailed");
				string message = (string.IsNullOrWhiteSpace(StatusText.Text) ? resourceKey.GetLocalized() : StatusText.Text);
				await ShowMessageAsync(message, resourceKey.GetLocalized());
				break;
			}
			}
		}
		catch (OperationCanceledException)
		{
			_chartController.SetPaused();
			ProgressPanel.Visibility = Visibility.Collapsed;
			UpdateStatus("AdvancedServerSwitch_Cancelled".GetLocalized());
		}
		catch (Exception ex2)
		{
			_chartController.SetFailed();
			ProgressPanel.Visibility = Visibility.Collapsed;
			string resourceKey3 = ((_kind == GameUpdateOperationKind.Predownload) ? "PreDownload_Failed" : "GameUpdate_UpdateFailed");
			await ShowMessageAsync(ex2.Message, resourceKey3.GetLocalized());
		}
		finally
		{
			_cts?.Dispose();
			_cts = null;
			StartBtn.IsEnabled = true;
			CancelBtn.IsEnabled = false;
		}
	}

	private Task<bool> ShowConfirmAsync(GameUpdatePlan plan)
	{
		TaskCompletionSource<bool> tcs = new TaskCompletionSource<bool>();
		base.DispatcherQueue.TryEnqueue(async delegate
		{
			try
			{
				string resourceKey = plan.Kind switch
				{
					GameUpdateOperationKind.Predownload => "GameUpdate_ConfirmPredownloadTitle", 
					GameUpdateOperationKind.Update => "GameUpdate_ConfirmUpdateTitle", 
					_ => "GameUpdate_ConfirmApplyPredownloadTitle", 
				};
				ContentDialogResult contentDialogResult = await new ContentDialog
				{
					Title = resourceKey.GetLocalized(),
					Content = string.Format("GameUpdate_ConfirmMessage".GetLocalized(), ToSizeString(plan.DownloadTotalBytes), ToSizeString(plan.InstallTotalBytes), plan.TargetTag),
					PrimaryButtonText = "OkBtn".GetLocalized(),
					CloseButtonText = "CloseBtn".GetLocalized(),
					DefaultButton = ContentDialogButton.Primary,
					XamlRoot = base.Content.XamlRoot
				}.ShowAsync();
				tcs.TrySetResult(contentDialogResult == ContentDialogResult.Primary);
			}
			catch
			{
				tcs.TrySetResult(result: false);
			}
		});
		return tcs.Task;
	}

	private void CancelBtn_Click(object sender, RoutedEventArgs e)
	{
		CancelBtn.IsEnabled = false;
		_cts?.Cancel();
	}

	private void UpdateProgress(GameServerConversionProgress p)
	{
		_chartController?.UpdateProgress(p);
		_remainingChunksTracker.Update(p);
		RemainingCountText.Text = string.Format("AdvancedServerSwitch_RemainingChunks".GetLocalized(), _remainingChunksTracker.Chunks.Count);
		StatusText.Text = ((p.ChunkName == null) ? p.Stage : string.Format("AdvancedServerSwitch_Progress".GetLocalized(), p.DoneChunks, p.TotalChunks, p.ChunkName));
		if (p.TotalChunks > 0)
		{
			ProgressBar.IsIndeterminate = false;
			ProgressBar.Maximum = p.TotalChunks;
			ProgressBar.Value = p.DoneChunks;
			ProgressDetailText.Text = ((p.TotalBytes > 0) ? $"{(double)p.DoneBytes / 1048576.0:F1} MB / {(double)p.TotalBytes / 1048576.0:F1} MB ({p.Percent:F1}%)" : $"{p.Percent:F1}%");
		}
		else
		{
			ProgressBar.IsIndeterminate = true;
			ProgressDetailText.Text = string.Empty;
		}
	}

	private void UpdateStatus(string message)
	{
		base.DispatcherQueue.TryEnqueue(delegate
		{
			StatusText.Text = message;
		});
	}

	private async Task ShowMessageAsync(string message, string? title = null)
	{
		await new ContentDialog
		{
			Title = (title ?? "ErrorTitle".GetLocalized()),
			Content = message,
			CloseButtonText = "OkBtn".GetLocalized(),
			XamlRoot = base.Content.XamlRoot
		}.ShowAsync();
	}

	private static string ToSizeString(long bytes)
	{
		if (bytes < 1073741824)
		{
			if (bytes < 1048576)
			{
				return $"{(double)bytes / 1024.0:F1} KB";
			}
			return $"{(double)bytes / 1048576.0:F1} MB";
		}
		return $"{(double)bytes / 1073741824.0:F1} GB";
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Windows/GameUpdateWindow.xaml");
			Application.LoadComponent(this, resourceLocator, ComponentResourceLocation.Application);
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void Connect(int connectionId, object target)
	{
		switch (connectionId)
		{
		case 2:
			TitleTextBlock = target.As<TextBlock>();
			break;
		case 3:
			DescriptionTextBlock = target.As<TextBlock>();
			break;
		case 4:
			StartBtn = target.As<Button>();
			StartBtn.Click += StartBtn_Click;
			break;
		case 5:
			ProgressPanel = target.As<StackPanel>();
			break;
		case 6:
			StatusText = target.As<TextBlock>();
			break;
		case 7:
			ProgressBar = target.As<ProgressBar>();
			break;
		case 8:
			ProgressDetailText = target.As<TextBlock>();
			break;
		case 9:
			RemainingCountText = target.As<TextBlock>();
			break;
		case 10:
			CancelBtn = target.As<Button>();
			CancelBtn.Click += CancelBtn_Click;
			break;
		case 11:
			RemainingChunksList = target.As<ListView>();
			break;
		case 13:
			SpeedGraphChart = target.As<SpeedGraph>();
			break;
		}
		_contentLoaded = true;
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public IComponentConnector GetBindingConnector(int connectionId, object target)
	{
		return null;
	}
}
