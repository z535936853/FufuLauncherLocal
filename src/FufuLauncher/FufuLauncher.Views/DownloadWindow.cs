using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Controls;
using FufuLauncher.Helpers;
using FufuLauncher.Models.GameServer;
using FufuLauncher.Services;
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
public sealed class DownloadWindow : Window, IComponentConnector
{
	private readonly string _installPath;

	private CancellationTokenSource? _cts;

	private bool _isDownloading;

	private readonly GameServerDownloadMonitor _downloadMonitor = new GameServerDownloadMonitor();

	private DownloadSpeedChartController? _chartController;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid AppTitleBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ProgressBar MainProgressBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button StartButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button CancelButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock StatusText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock ProgressText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private SpeedGraph SpeedGraphChart;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBox PathBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ComboBox LanguageCombo;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ComboBox ServerCombo;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private CheckBox BaseGameCheck;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	public DownloadWindow(string installPath)
	{
		InitializeComponent();
		_installPath = installPath;
		PathBox.Text = _installPath;
		_chartController = new DownloadSpeedChartController(SpeedGraphChart, _downloadMonitor);
		SpeedGraphChart.NoDataText = "SpeedGraph_NoData".GetLocalized();
		ServerCombo.ItemsSource = GameServerScheme.Selectable;
		ServerCombo.SelectedItem = GameServerScheme.ChineseOfficialOfficial;
		base.ExtendsContentIntoTitleBar = true;
		SetTitleBar(AppTitleBar);
		AppWindow fromWindowId = AppWindow.GetFromWindowId(Win32Interop.GetWindowIdFromWindow(WindowNative.GetWindowHandle(this)));
		if (fromWindowId != null)
		{
			fromWindowId.Resize(new SizeInt32(900, 700));
		}
		base.Closed += delegate
		{
			if (_isDownloading)
			{
				_cts?.Cancel();
			}
		};
	}

	private async void StartButton_Click(object sender, RoutedEventArgs e)
	{
		_isDownloading = true;
		SetUIState(enabled: false);
		_chartController.Start();
		MainProgressBar.Value = 0.0;
		StatusText.Foreground = (SolidColorBrush)Application.Current.Resources["TextFillColorPrimaryBrush"];
		_cts = new CancellationTokenSource();
		GameServerScheme scheme = (ServerCombo.SelectedItem as GameServerScheme) ?? GameServerScheme.ChineseOfficialOfficial;
		GenshinDownloader downloader = new GenshinDownloader(App.GetService<SophonBuildClient>(), App.GetService<ChunkDownloader>(), scheme);
		downloader.ProgressChanged += delegate(long downloaded, long total, int doneFiles, int totalFiles)
		{
			base.DispatcherQueue.TryEnqueue(delegate
			{
				if (total > 0)
				{
					double num = (double)downloaded / (double)total * 100.0;
					_chartController.UpdateProgress(num);
					MainProgressBar.Value = num;
					StatusText.Text = string.Format("DownloadWindow_Processing".GetLocalized(), doneFiles, totalFiles);
					double value = (double)downloaded / 1024.0 / 1024.0;
					double value2 = (double)total / 1024.0 / 1024.0;
					ProgressText.Text = $"{value:F1} MB / {value2:F1} MB ({num:F1}%)";
				}
			});
		};
		try
		{
			string lang = ((ComboBoxItem)LanguageCombo.SelectedItem).Tag?.ToString() ?? "zh-cn";
			bool downloadBase = BaseGameCheck.IsChecked == true;
			await Task.Run(() => downloader.StartDownloadAsync(_installPath, lang, downloadBase, 16, _cts.Token, _downloadMonitor));
			_chartController.Stop();
			base.DispatcherQueue.TryEnqueue(async delegate
			{
				MainProgressBar.Value = 100.0;
				StatusText.Text = "DownloadWindow_Success".GetLocalized();
				StatusText.Foreground = new SolidColorBrush(Colors.Green);
				CancelButton.Content = "CloseBtn".GetLocalized();
				await new ContentDialog
				{
					Title = "DownloadWindow_Complete".GetLocalized(),
					Content = "DownloadWindow_AllDone".GetLocalized(),
					CloseButtonText = "OkBtn".GetLocalized(),
					XamlRoot = base.Content.XamlRoot
				}.ShowAsync();
			});
		}
		catch (OperationCanceledException)
		{
			_chartController.SetPaused();
			base.DispatcherQueue.TryEnqueue(delegate
			{
				StatusText.Text = "DownloadWindow_Cancelled".GetLocalized();
			});
		}
		catch (Exception ex2)
		{
			Exception ex3 = ex2;
			Exception ex4 = ex3;
			_chartController.SetFailed();
			base.DispatcherQueue.TryEnqueue(async delegate
			{
				StatusText.Text = "DownloadWindow_Error".GetLocalized();
				StatusText.Foreground = new SolidColorBrush(Colors.Red);
				await new ContentDialog
				{
					Title = "ErrorTitle".GetLocalized(),
					Content = ex4.Message,
					CloseButtonText = "CloseBtn".GetLocalized(),
					XamlRoot = base.Content.XamlRoot
				}.ShowAsync();
			});
		}
		finally
		{
			_isDownloading = false;
			_cts = null;
			SetUIState(enabled: true);
		}
	}

	private void CancelButton_Click(object sender, RoutedEventArgs e)
	{
		if (_isDownloading)
		{
			_cts?.Cancel();
		}
		else
		{
			Close();
		}
	}

	private void SetUIState(bool enabled)
	{
		StartButton.IsEnabled = enabled;
		LanguageCombo.IsEnabled = enabled;
		ServerCombo.IsEnabled = enabled;
		BaseGameCheck.IsEnabled = enabled;
		PathBox.IsEnabled = enabled;
		CancelButton.IsEnabled = !enabled;
		CancelButton.Content = (enabled ? "CloseBtn".GetLocalized() : "CancelBtn".GetLocalized());
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Windows/DownloadWindow.xaml");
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
			AppTitleBar = target.As<Grid>();
			break;
		case 3:
			MainProgressBar = target.As<ProgressBar>();
			break;
		case 4:
			StartButton = target.As<Button>();
			StartButton.Click += StartButton_Click;
			break;
		case 5:
			CancelButton = target.As<Button>();
			CancelButton.Click += CancelButton_Click;
			break;
		case 6:
			StatusText = target.As<TextBlock>();
			break;
		case 7:
			ProgressText = target.As<TextBlock>();
			break;
		case 8:
			SpeedGraphChart = target.As<SpeedGraph>();
			break;
		case 9:
			PathBox = target.As<TextBox>();
			break;
		case 10:
			LanguageCombo = target.As<ComboBox>();
			break;
		case 11:
			ServerCombo = target.As<ComboBox>();
			break;
		case 12:
			BaseGameCheck = target.As<CheckBox>();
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
