using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Controls;
using FufuLauncher.Helpers;
using FufuLauncher.Models.GameServer;
using FufuLauncher.Services.GameServer;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Navigation;
using WinRT;
using WinRT.FufuLauncherVtableClasses;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
[WinRTExposedType(typeof(FufuLauncher_Views_PluginPageWinRTTypeDetails))]
public sealed class VerifyGamePage : Page, IComponentConnector
{
	private string _gameDir = string.Empty;

	private Window? _parentWindow;

	private CancellationTokenSource? _cts;

	private readonly GameServerDownloadMonitor _downloadMonitor = new GameServerDownloadMonitor();

	private readonly RemainingChunksTracker _remainingChunksTracker = new RemainingChunksTracker();

	private DownloadSpeedChartController? _chartController;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button StartVerifyBtn;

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

	public VerifyGamePage()
	{
		InitializeComponent();
		_chartController = new DownloadSpeedChartController(SpeedGraphChart, _downloadMonitor);
		SpeedGraphChart.NoDataText = "SpeedGraph_NoData".GetLocalized();
		RemainingChunksList.ItemsSource = _remainingChunksTracker.Chunks;
	}

	protected override void OnNavigatedTo(NavigationEventArgs e)
	{
		base.OnNavigatedTo(e);
		if (e.Parameter is GameSettingsPage.SwitchPageParams switchPageParams)
		{
			_gameDir = switchPageParams.GameDir;
			_parentWindow = switchPageParams.ParentWindow;
		}
	}

	private async void StartVerifyBtn_Click(object sender, RoutedEventArgs e)
	{
		GameServerConfigurationService service = App.GetService<GameServerConfigurationService>();
		GameServerScheme currentScheme = service.TryDetectCurrentScheme(_gameDir);
		if (currentScheme == null)
		{
			await ShowMessageAsync("AdvancedServerSwitch_UnknownCurrent".GetLocalized());
			return;
		}
		StartVerifyBtn.IsEnabled = false;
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
			await Task.Run(() => App.GetService<GameServerConverter>().VerifyAndRepairAsync(_gameDir, currentScheme, progress, UpdateStatus, token, _downloadMonitor));
			_chartController.Stop();
			ProgressPanel.Visibility = Visibility.Collapsed;
			await new ContentDialog
			{
				Title = "AdvancedServerSwitch_Done".GetLocalized(),
				Content = "VerifyGame_Success".GetLocalized(),
				CloseButtonText = "OkBtn".GetLocalized(),
				XamlRoot = base.XamlRoot
			}.ShowAsync();
			_parentWindow?.Close();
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
			await ShowMessageAsync(ex2.Message, "VerifyGame_Failed".GetLocalized());
		}
		finally
		{
			_cts?.Dispose();
			_cts = null;
			StartVerifyBtn.IsEnabled = true;
			CancelBtn.IsEnabled = false;
		}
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
			XamlRoot = base.XamlRoot
		}.ShowAsync();
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Pages/VerifyGamePage.xaml");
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
			StartVerifyBtn = target.As<Button>();
			StartVerifyBtn.Click += StartVerifyBtn_Click;
			break;
		case 3:
			ProgressPanel = target.As<StackPanel>();
			break;
		case 4:
			StatusText = target.As<TextBlock>();
			break;
		case 5:
			ProgressBar = target.As<ProgressBar>();
			break;
		case 6:
			ProgressDetailText = target.As<TextBlock>();
			break;
		case 7:
			RemainingCountText = target.As<TextBlock>();
			break;
		case 8:
			CancelBtn = target.As<Button>();
			CancelBtn.Click += CancelBtn_Click;
			break;
		case 9:
			RemainingChunksList = target.As<ListView>();
			break;
		case 11:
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
