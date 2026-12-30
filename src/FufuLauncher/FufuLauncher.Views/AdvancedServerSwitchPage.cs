using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Linq;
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
public sealed class AdvancedServerSwitchPage : Page, IComponentConnector
{
	private string _gameDir = string.Empty;

	private Window? _parentWindow;

	private string _targetServer = string.Empty;

	private CancellationTokenSource? _cts;

	private GameServerScheme? _currentScheme;

	private readonly GameServerDownloadMonitor _downloadMonitor = new GameServerDownloadMonitor();

	private readonly RemainingChunksTracker _remainingChunksTracker = new RemainingChunksTracker();

	private DownloadSpeedChartController? _chartController;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock CurrentServerText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ComboBox TargetServerCombo;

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

	public AdvancedServerSwitchPage()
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
			_targetServer = switchPageParams.TargetServer ?? string.Empty;
			_parentWindow.Closed += ParentWindow_Closed;
		}
		InitializeServerSelector();
	}

	private void InitializeServerSelector()
	{
		GameServerConfigurationService service = App.GetService<GameServerConfigurationService>();
		_currentScheme = (string.IsNullOrEmpty(_gameDir) ? null : service.TryDetectCurrentScheme(_gameDir));
		CurrentServerText.Text = ((_currentScheme == null) ? "AdvancedServerSwitch_UnknownCurrent".GetLocalized() : string.Format("AdvancedServerSwitch_CurrentServer".GetLocalized(), _currentScheme.DisplayName));
		TargetServerCombo.ItemsSource = GameServerScheme.Selectable;
		TargetServerCombo.SelectedItem = ResolvePreferredTarget();
	}

	private GameServerScheme? ResolvePreferredTarget()
	{
		if (!string.IsNullOrEmpty(_targetServer))
		{
			GameServerScheme gameServerScheme = GameServerScheme.FromPreset(_targetServer);
			if (gameServerScheme.IsNotCompatOnly)
			{
				return gameServerScheme;
			}
		}
		return GameServerScheme.Selectable.FirstOrDefault((GameServerScheme scheme) => _currentScheme == null || !scheme.Equals(_currentScheme)) ?? GameServerScheme.Selectable.FirstOrDefault();
	}

	private async void StartBtn_Click(object sender, RoutedEventArgs e)
	{
		object selectedItem = TargetServerCombo.SelectedItem;
		GameServerScheme target = selectedItem as GameServerScheme;
		if (target == null || _currentScheme == null || string.IsNullOrEmpty(_gameDir))
		{
			await ShowMessageAsync("AdvancedServerSwitch_SelectTarget".GetLocalized());
		}
		else
		{
			if (_cts != null)
			{
				return;
			}
			StartBtn.IsEnabled = false;
			TargetServerCombo.IsEnabled = false;
			ProgressPanel.Visibility = Visibility.Visible;
			ProgressBar.IsIndeterminate = true;
			ProgressDetailText.Text = string.Empty;
			CancelBtn.IsEnabled = true;
			_chartController.Start();
			_remainingChunksTracker.Reset();
			RemainingCountText.Text = string.Format("AdvancedServerSwitch_RemainingChunks".GetLocalized(), 0);
			_cts = new CancellationTokenSource();
			CancellationToken token = _cts.Token;
			GameServerConverter converter = App.GetService<GameServerConverter>();
			Progress<GameServerConversionProgress> progress = new Progress<GameServerConversionProgress>(delegate(GameServerConversionProgress p)
			{
				base.DispatcherQueue.TryEnqueue(delegate
				{
					UpdateProgress(p);
				});
			});
			try
			{
				await Task.Run(() => converter.ConvertAsync(_gameDir, _currentScheme, target, progress, AppendStatus, token, _downloadMonitor));
				_chartController.Stop();
				ProgressPanel.Visibility = Visibility.Collapsed;
				await new ContentDialog
				{
					Title = "AdvancedServerSwitch_Done".GetLocalized(),
					Content = string.Format("AdvancedServerSwitch_DoneMsg".GetLocalized(), target.DisplayName),
					CloseButtonText = "OkBtn".GetLocalized(),
					XamlRoot = base.XamlRoot
				}.ShowAsync();
				_parentWindow?.Close();
			}
			catch (OperationCanceledException)
			{
				_chartController.SetPaused();
				ProgressPanel.Visibility = Visibility.Collapsed;
				AppendStatus("AdvancedServerSwitch_Cancelled".GetLocalized());
			}
			catch (Exception ex2)
			{
				_chartController.SetFailed();
				ProgressPanel.Visibility = Visibility.Collapsed;
				await ShowMessageAsync(string.Format("AdvancedServerSwitch_FailedMsg".GetLocalized(), ex2.Message), "AdvancedServerSwitch_FailedTitle".GetLocalized());
			}
			finally
			{
				_cts?.Dispose();
				_cts = null;
				StartBtn.IsEnabled = true;
				TargetServerCombo.IsEnabled = true;
				CancelBtn.IsEnabled = false;
			}
		}
	}

	private void CancelBtn_Click(object sender, RoutedEventArgs e)
	{
		CancelBtn.IsEnabled = false;
		_cts?.Cancel();
	}

	private void ParentWindow_Closed(object sender, WindowEventArgs args)
	{
		_cts?.Cancel();
		_chartController?.Stop();
		if ((object)_parentWindow != null)
		{
			_parentWindow.Closed -= ParentWindow_Closed;
		}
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

	private void AppendStatus(string message)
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
			Uri resourceLocator = new Uri("ms-appx:///Views/Pages/AdvancedServerSwitchPage.xaml");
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
			CurrentServerText = target.As<TextBlock>();
			break;
		case 3:
			TargetServerCombo = target.As<ComboBox>();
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
