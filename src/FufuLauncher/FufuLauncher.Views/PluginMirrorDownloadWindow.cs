using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Helpers;
using FufuLauncher.Models;
using FufuLauncher.Services;
using FufuLauncher.Services.PluginMirror;
using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Markup;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using WinRT.Interop;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
public sealed class PluginMirrorDownloadWindow : Window, IComponentConnector
{
	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private interface IPluginMirrorDownloadWindow_Bindings
	{
		void Initialize();

		void Update();

		void StopTracking();

		void DisconnectUnloadedObject(int connectionId);
	}

	private interface IPluginMirrorDownloadWindow_BindingsScopeConnector
	{
		WeakReference Parent { get; set; }

		bool ContainsElement(int connectionId);

		void RegisterForElementConnection(int connectionId, IComponentConnector connector);
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	private static class XamlBindingSetters
	{
		public static void Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(TextBlock obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.Text = value ?? string.Empty;
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class PluginMirrorDownloadWindow_obj18_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IPluginMirrorDownloadWindow_Bindings
	{
		private MirrorTestResult dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj18;

		private TextBlock obj19;

		private TextBlock obj20;

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 18:
				obj18 = new WeakReference(target.As<Grid>());
				break;
			case 19:
				obj19 = target.As<TextBlock>();
				break;
			case 20:
				obj20 = target.As<TextBlock>();
				break;
			}
		}

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		public IComponentConnector GetBindingConnector(int connectionId, object target)
		{
			return null;
		}

		public void DataContextChangedHandler(FrameworkElement sender, DataContextChangedEventArgs args)
		{
			if (SetDataRoot(args.NewValue))
			{
				Update();
			}
		}

		public bool ProcessBinding(uint phase)
		{
			throw new NotImplementedException();
		}

		public int ProcessBindings(ContainerContentChangingEventArgs args)
		{
			int nextPhase = -1;
			ProcessBindings(args.Item, args.ItemIndex, (int)args.Phase, out nextPhase);
			return nextPhase;
		}

		public void ResetTemplate()
		{
			Recycle();
		}

		public void ProcessBindings(object item, int itemIndex, int phase, out int nextPhase)
		{
			nextPhase = -1;
			if (phase == 0)
			{
				nextPhase = -1;
				SetDataRoot(item);
				if (!removedDataContextHandler)
				{
					removedDataContextHandler = true;
					Grid grid = obj18.Target as Grid;
					if (grid != null)
					{
						grid.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<MirrorTestResult>(), 1 << phase);
		}

		public void Recycle()
		{
		}

		public void Initialize()
		{
			if (!initialized)
			{
				Update();
			}
		}

		public void Update()
		{
			Update_(dataRoot, int.MinValue);
			initialized = true;
		}

		public void StopTracking()
		{
		}

		public void DisconnectUnloadedObject(int connectionId)
		{
			throw new ArgumentException("No unloadable elements to disconnect.");
		}

		public bool SetDataRoot(object newDataRoot)
		{
			if (newDataRoot != null)
			{
				dataRoot = newDataRoot.As<MirrorTestResult>();
				return true;
			}
			return false;
		}

		private void Update_(MirrorTestResult obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_Domain(obj.Domain, phase);
				Update_StatusDesc(obj.StatusDesc, phase);
			}
		}

		private void Update_Domain(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj19, obj, null);
			}
		}

		private void Update_StatusDesc(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj20, obj, null);
			}
		}
	}

	private readonly PluginStoreService _storeService;

	private readonly MirrorSiteProvider _mirrorProvider;

	private readonly string _fileUrl;

	private readonly string _destinationPath;

	private readonly IProgress<DownloadProgressInfo>? _progress;

	private readonly string? _expectedHash;

	private readonly CancellationToken _outerToken;

	private readonly TaskCompletionSource<bool> _completionTcs = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);

	private readonly CancellationTokenSource _windowCts = new CancellationTokenSource();

	private MirrorSiteConfig _config = new MirrorSiteConfig();

	private CancellationTokenSource? _attemptCts;

	private bool _userInitiatedStop;

	private bool _completed;

	private bool _isDownloading;

	private bool _isTesting;

	private long _currentReceivedBytes;

	private readonly DispatcherTimer _stuckTimer = new DispatcherTimer
	{
		Interval = TimeSpan.FromSeconds(2.0)
	};

	private long _lastTickBytes;

	private int _stuckTicks;

	private bool _stuckDialogOpen;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid AppTitleBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel TestingPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid SelectionPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid DownloadPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ProgressBar DownloadProgressBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock DetailText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button StopButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button SwitchButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock DownloadStatusText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock PercentText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock SelectionHintText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ListView MirrorListView;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button RetestButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button DirectButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button StartDownloadButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock TestStatusText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private IPluginMirrorDownloadWindow_Bindings Bindings;

	public Task<bool> CompletionTask => _completionTcs.Task;

	public PluginMirrorDownloadWindow(PluginStoreService storeService, MirrorSiteProvider mirrorProvider, string fileUrl, string destinationPath, IProgress<DownloadProgressInfo>? progress, string? expectedHash, CancellationToken cancellationToken)
	{
		InitializeComponent();
		_storeService = storeService;
		_mirrorProvider = mirrorProvider;
		_fileUrl = fileUrl;
		_destinationPath = destinationPath;
		_progress = progress;
		_expectedHash = expectedHash;
		_outerToken = cancellationToken;
		base.ExtendsContentIntoTitleBar = true;
		SetTitleBar(AppTitleBar);
		AppWindow fromWindowId = AppWindow.GetFromWindowId(Win32Interop.GetWindowIdFromWindow(WindowNative.GetWindowHandle(this)));
		if (fromWindowId != null)
		{
			WindowManagerHelper.ResizeWithDpi(fromWindowId, this, 560, 640);
			WindowManagerHelper.CenterWindowOnScreen(fromWindowId, 560.0, 640.0);
		}
		base.Closed += OnWindowClosed;
		_stuckTimer.Tick += OnStuckTimerTick;
		RunSpeedTestAsync();
	}

	private async Task RunSpeedTestAsync()
	{
		if (_isTesting)
		{
			return;
		}
		_isTesting = true;
		try
		{
			ShowTestingPhase();
			TestStatusText.Text = "PluginMirrorTesting".GetLocalized();
			_config = _mirrorProvider.LoadConfig();
			if (_config.Mirrors.Count == 0)
			{
				CompleteWithAbort();
				return;
			}
			Progress<MirrorTestProgress> progress = new Progress<MirrorTestProgress>(delegate(MirrorTestProgress p)
			{
				base.DispatcherQueue.TryEnqueue(delegate
				{
					if (!_completed)
					{
						TestStatusText.Text = string.Format("PluginMirrorTestingCount".GetLocalized(), p.Tested, p.Total);
					}
				});
			});
			List<MirrorTestResult> list = await _mirrorProvider.TestMirrorsAsync(_config, progress, _windowCts.Token);
			if (!_completed)
			{
				MirrorListView.ItemsSource = list;
				MirrorListView.SelectedIndex = ((list.Count <= 0) ? (-1) : 0);
				StartDownloadButton.IsEnabled = list.Count > 0;
				ShowSelectionPhase();
				if (list.Count == 0)
				{
					SelectionHintText.Text = "PluginMirrorAllFailedMessage".GetLocalized();
					await ShowAllMirrorsFailedDialogAsync();
				}
			}
		}
		catch (Exception)
		{
			if (!_completed)
			{
				CompleteWithAbort();
			}
		}
		finally
		{
			_isTesting = false;
		}
	}

	private void OnRetestClick(object sender, RoutedEventArgs e)
	{
		RunSpeedTestAsync();
	}

	private async void OnStartDownloadClick(object sender, RoutedEventArgs e)
	{
		if (!(MirrorListView.SelectedItem is MirrorTestResult mirrorTestResult))
		{
			await ShowChoiceDialogAsync("PluginMirrorWindowTitle", "PluginMirrorSelectSourceFirst".GetLocalized());
		}
		else
		{
			await StartDownloadAsync(MirrorSiteProvider.BuildMirrorUrl(mirrorTestResult.Domain, _fileUrl));
		}
	}

	private async void OnDirectClick(object sender, RoutedEventArgs e)
	{
		await StartDownloadAsync(_fileUrl);
	}

	private void OnStopClick(object sender, RoutedEventArgs e)
	{
		if (_isDownloading)
		{
			_userInitiatedStop = true;
			_attemptCts?.Cancel();
		}
	}

	private void OnSwitchSourceClick(object sender, RoutedEventArgs e)
	{
		OnStopClick(sender, e);
	}

	private async Task StartDownloadAsync(string url)
	{
		if (_isDownloading)
		{
			return;
		}
		_isDownloading = true;
		_userInitiatedStop = false;
		_stuckDialogOpen = false;
		_stuckTicks = 0;
		_lastTickBytes = 0L;
		_currentReceivedBytes = 0L;
		DownloadProgressBar.Value = 0.0;
		DownloadStatusText.Text = "PluginMirrorDownloading".GetLocalized();
		PercentText.Text = "0%";
		DetailText.Text = string.Empty;
		ShowDownloadPhase();
		StartStuckTimer();
		_attemptCts?.Dispose();
		_attemptCts = CancellationTokenSource.CreateLinkedTokenSource(_outerToken, _windowCts.Token);
		Progress<DownloadProgressInfo> downloadProgress = new Progress<DownloadProgressInfo>(OnDownloadProgress);
		try
		{
			await Task.Run(() => _storeService.DownloadFileCoreAsync(url, _destinationPath, downloadProgress, _expectedHash, checkErrorGate: false, _attemptCts.Token));
			StopStuckTimer();
			DownloadProgressBar.Value = 100.0;
			DownloadStatusText.Text = "PluginMirrorDownloadComplete".GetLocalized();
			PercentText.Text = "100%";
			_isDownloading = false;
			CompleteWithSuccess();
		}
		catch (OperationCanceledException)
		{
			StopStuckTimer();
			_isDownloading = false;
			if (_userInitiatedStop)
			{
				ShowSelectionPhase();
			}
			else
			{
				CompleteWithCancel();
			}
		}
		catch (HashMismatchException)
		{
			StopStuckTimer();
			_isDownloading = false;
			await HandleHashMismatchAsync();
		}
		catch (Exception ex3)
		{
			StopStuckTimer();
			_isDownloading = false;
			await HandleDownloadFailedAsync(ex3);
		}
		finally
		{
			_attemptCts?.Dispose();
			_attemptCts = null;
		}
	}

	private void OnDownloadProgress(DownloadProgressInfo info)
	{
		base.DispatcherQueue.TryEnqueue(delegate
		{
			if (!_completed)
			{
				_currentReceivedBytes = info.BytesDownloaded;
				DownloadProgressBar.Value = Math.Min(100.0, info.Percent);
				PercentText.Text = $"{info.Percent:F1}%";
				double value = (double)info.BytesDownloaded / 1024.0 / 1024.0;
				double value2 = (double)info.TotalBytes / 1024.0 / 1024.0;
				double value3 = (double)info.SpeedBytesPerSecond / 1024.0 / 1024.0;
				DetailText.Text = $"{value:F2} MB / {value2:F2} MB • {value3:F2} MB/s";
				_progress?.Report(info);
			}
		});
	}

	private void StartStuckTimer()
	{
		_lastTickBytes = _currentReceivedBytes;
		_stuckTicks = 0;
		_stuckTimer.Start();
	}

	private void StopStuckTimer()
	{
		_stuckTimer.Stop();
	}

	private void OnStuckTimerTick(object? sender, object e)
	{
		if (_isDownloading && !_stuckDialogOpen)
		{
			long num = _currentReceivedBytes - _lastTickBytes;
			_lastTickBytes = _currentReceivedBytes;
			if (num < 20480)
			{
				_stuckTicks++;
			}
			else
			{
				_stuckTicks = 0;
			}
			if (_stuckTicks >= 10)
			{
				_stuckDialogOpen = true;
				_stuckTimer.Stop();
				PromptStuckAsync();
			}
		}
	}

	private async Task PromptStuckAsync()
	{
		ContentDialogResult num = await ShowChoiceDialogAsync("PluginMirrorStuckTitle", "PluginMirrorStuckMessage".GetLocalized(), "PluginMirrorStuckSwitch", null, "PluginMirrorStuckContinue", ContentDialogButton.Primary);
		_stuckDialogOpen = false;
		if (num == ContentDialogResult.Primary)
		{
			_userInitiatedStop = true;
			_attemptCts?.Cancel();
		}
		else
		{
			_stuckTicks = 0;
			_lastTickBytes = _currentReceivedBytes;
			_stuckTimer.Start();
		}
	}

	private async Task HandleHashMismatchAsync()
	{
		switch (await ShowChoiceDialogAsync("PluginMirrorHashFailedTitle", "PluginMirrorHashFailedMessage".GetLocalized(), "PluginMirrorRetrySwitch", "PluginMirrorDirectOfficial", "PluginMirrorCancelInstall", ContentDialogButton.Primary))
		{
		case ContentDialogResult.Primary:
			ShowSelectionPhase();
			break;
		case ContentDialogResult.Secondary:
			await StartDownloadAsync(_fileUrl);
			break;
		default:
			CompleteWithAbort();
			break;
		}
	}

	private async Task HandleDownloadFailedAsync(Exception ex)
	{
		switch (await ShowChoiceDialogAsync("PluginMirrorDownloadFailedTitle", string.Format("PluginMirrorDownloadFailedMessage".GetLocalized(), ex.Message), "PluginMirrorRetrySwitch", "PluginMirrorDirectOfficial", "PluginMirrorCancelInstall", ContentDialogButton.Primary))
		{
		case ContentDialogResult.Primary:
			ShowSelectionPhase();
			break;
		case ContentDialogResult.Secondary:
			await StartDownloadAsync(_fileUrl);
			break;
		default:
			CompleteWithAbort();
			break;
		}
	}

	private async Task ShowAllMirrorsFailedDialogAsync()
	{
		if (await ShowChoiceDialogAsync("PluginMirrorAllFailedTitle", "PluginMirrorAllFailedMessage".GetLocalized(), "PluginMirrorDirectOfficial", null, "PluginMirrorCancelInstall", ContentDialogButton.Primary) == ContentDialogResult.Primary)
		{
			await StartDownloadAsync(_fileUrl);
		}
		else
		{
			CompleteWithAbort();
		}
	}

	private async Task<ContentDialogResult> ShowChoiceDialogAsync(string titleKey, string message, string? primaryKey = null, string? secondaryKey = null, string? closeKey = null, ContentDialogButton defaultButton = ContentDialogButton.Close)
	{
		try
		{
			if (base.Content?.XamlRoot == null)
			{
				return ContentDialogResult.None;
			}
			ContentDialog contentDialog = new ContentDialog
			{
				Title = titleKey.GetLocalized(),
				Content = message,
				XamlRoot = base.Content.XamlRoot
			};
			if (!string.IsNullOrEmpty(primaryKey))
			{
				contentDialog.PrimaryButtonText = primaryKey.GetLocalized();
			}
			if (!string.IsNullOrEmpty(secondaryKey))
			{
				contentDialog.SecondaryButtonText = secondaryKey.GetLocalized();
			}
			contentDialog.CloseButtonText = (closeKey ?? "CloseBtn").GetLocalized();
			contentDialog.DefaultButton = defaultButton;
			return await contentDialog.ShowAsync();
		}
		catch (Exception)
		{
			return ContentDialogResult.None;
		}
	}

	private void CompleteWithSuccess()
	{
		if (_completionTcs.TrySetResult(result: true))
		{
			_completed = true;
			AutoCloseAsync();
		}
	}

	private void CompleteWithCancel()
	{
		if (!_completed)
		{
			_completed = true;
			_completionTcs.TrySetException(new OperationCanceledException("PluginStoreCancelled".GetLocalized()));
			Close();
		}
	}

	private void CompleteWithAbort()
	{
		if (!_completed)
		{
			_completed = true;
			_completionTcs.TrySetException(new InvalidOperationException("PluginMirrorAbortedMessage".GetLocalized()));
			Close();
		}
	}

	private async Task AutoCloseAsync()
	{
		await Task.Delay(1200);
		Close();
	}

	private void OnWindowClosed(object sender, WindowEventArgs args)
	{
		_stuckTimer.Stop();
		_windowCts.Cancel();
		if (!_completed)
		{
			_completed = true;
			_attemptCts?.Cancel();
			_completionTcs.TrySetException(new OperationCanceledException("PluginStoreCancelled".GetLocalized()));
		}
	}

	private void ShowTestingPhase()
	{
		TestingPanel.Visibility = Visibility.Visible;
		SelectionPanel.Visibility = Visibility.Collapsed;
		DownloadPanel.Visibility = Visibility.Collapsed;
	}

	private void ShowSelectionPhase()
	{
		TestingPanel.Visibility = Visibility.Collapsed;
		SelectionPanel.Visibility = Visibility.Visible;
		DownloadPanel.Visibility = Visibility.Collapsed;
		SelectionHintText.Text = "PluginMirrorSelectSourceHint".GetLocalized();
	}

	private void ShowDownloadPhase()
	{
		TestingPanel.Visibility = Visibility.Collapsed;
		SelectionPanel.Visibility = Visibility.Collapsed;
		DownloadPanel.Visibility = Visibility.Visible;
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Windows/PluginMirrorDownloadWindow.xaml");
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
			TestingPanel = target.As<StackPanel>();
			break;
		case 4:
			SelectionPanel = target.As<Grid>();
			break;
		case 5:
			DownloadPanel = target.As<Grid>();
			break;
		case 6:
			DownloadProgressBar = target.As<ProgressBar>();
			break;
		case 7:
			DetailText = target.As<TextBlock>();
			break;
		case 8:
			StopButton = target.As<Button>();
			StopButton.Click += OnStopClick;
			break;
		case 9:
			SwitchButton = target.As<Button>();
			SwitchButton.Click += OnSwitchSourceClick;
			break;
		case 10:
			DownloadStatusText = target.As<TextBlock>();
			break;
		case 11:
			PercentText = target.As<TextBlock>();
			break;
		case 12:
			SelectionHintText = target.As<TextBlock>();
			break;
		case 13:
			MirrorListView = target.As<ListView>();
			break;
		case 14:
			RetestButton = target.As<Button>();
			RetestButton.Click += OnRetestClick;
			break;
		case 15:
			DirectButton = target.As<Button>();
			DirectButton.Click += OnDirectClick;
			break;
		case 16:
			StartDownloadButton = target.As<Button>();
			StartDownloadButton.Click += OnStartDownloadClick;
			break;
		case 21:
			TestStatusText = target.As<TextBlock>();
			break;
		}
		_contentLoaded = true;
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public IComponentConnector GetBindingConnector(int connectionId, object target)
	{
		IComponentConnector result = null;
		if (connectionId == 18)
		{
			Grid grid = (Grid)target;
			PluginMirrorDownloadWindow_obj18_Bindings pluginMirrorDownloadWindow_obj18_Bindings = new PluginMirrorDownloadWindow_obj18_Bindings();
			result = pluginMirrorDownloadWindow_obj18_Bindings;
			pluginMirrorDownloadWindow_obj18_Bindings.SetDataRoot(grid.DataContext);
			grid.DataContextChanged += pluginMirrorDownloadWindow_obj18_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(grid, pluginMirrorDownloadWindow_obj18_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(grid, pluginMirrorDownloadWindow_obj18_Bindings);
		}
		return result;
	}
}
