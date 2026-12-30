using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Timers;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Services;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Markup;
using Microsoft.Web.WebView2.Core;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using Windows.Graphics;
using Windows.UI;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
public sealed class CalculatorWindow : Window, IComponentConnector
{
	private Timer? _loadingTimeoutTimer;

	private Timer? _minDisplayTimer;

	private bool _isNavigationEventsSubscribed;

	private bool _isPageLoaded;

	private bool _isMinDisplayElapsed;

	private bool _isClosed;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid RootGrid;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid AppTitleBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private WebView2 CalculatorWebView;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ProgressBar LoadingBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button RefreshButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	public CalculatorWindow()
	{
		InitializeComponent();
		RootGrid.RequestedTheme = App.GetService<IThemeSelectorService>().Theme;
		base.ExtendsContentIntoTitleBar = true;
		SetTitleBar(AppTitleBar);
		ResizeWindowBasedOnResolution(0.85);
		base.Closed += OnWindowClosed;
		InitializeWebViewAsync();
	}

	private void ResizeWindowBasedOnResolution(double scaleFactor)
	{
		DisplayArea fromWindowId = DisplayArea.GetFromWindowId(base.AppWindow.Id, DisplayAreaFallback.Primary);
		if (!(fromWindowId == null))
		{
			RectInt32 workArea = fromWindowId.WorkArea;
			int num = Math.Max((int)((double)workArea.Width * scaleFactor), 800);
			int num2 = Math.Max((int)((double)workArea.Height * scaleFactor), 600);
			int x = workArea.X + (workArea.Width - num) / 2;
			int y = workArea.Y + (workArea.Height - num2) / 2;
			base.AppWindow.MoveAndResize(new RectInt32(x, y, num, num2));
		}
	}

	private void OnWindowClosed(object sender, WindowEventArgs args)
	{
		_isClosed = true;
		StopLoadingTimeout();
		StopMinDisplayTimer();
		try
		{
			CalculatorWebView.Close();
		}
		catch (Exception)
		{
		}
	}

	private async Task InitializeWebViewAsync()
	{
		_ = 1;
		try
		{
			_isPageLoaded = false;
			SetLoadingState(isLoading: true);
			StartLoadingTimeout();
			await CalculatorWebView.EnsureCoreWebView2Async();
			LocalWebPolicy.Attach(CalculatorWebView.CoreWebView2);
			if (_isClosed)
			{
				return;
			}
			if (CalculatorWebView.CoreWebView2 == null)
			{
				ClearLoading();
				return;
			}
			CalculatorWebView.DefaultBackgroundColor = Color.FromArgb(0, 0, 0, 0);
			CalculatorWebView.CoreWebView2.Settings.AreDefaultContextMenusEnabled = false;
			CalculatorWebView.CoreWebView2.Settings.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36";
			if (!_isNavigationEventsSubscribed)
			{
				CalculatorWebView.CoreWebView2.NavigationStarting += OnWebViewNavigationStarting;
				CalculatorWebView.CoreWebView2.FrameNavigationStarting += OnWebViewFrameNavigationStarting;
				CalculatorWebView.CoreWebView2.NewWindowRequested += OnNewWindowRequested;
				CalculatorWebView.CoreWebView2.DOMContentLoaded += OnDOMContentLoaded;
				CalculatorWebView.CoreWebView2.NavigationCompleted += OnNavigationCompleted;
				_isNavigationEventsSubscribed = true;
			}
			await LoadCalculatorAsync();
		}
		catch (Exception)
		{
			if (!_isClosed)
			{
				ClearLoading();
			}
		}
	}

	private async Task InjectCurrentCookiesAsync(CoreWebView2 coreWebView)
	{
		string cookieStr = await GetCurrentCookieAsync();
		if (_isClosed || string.IsNullOrWhiteSpace(cookieStr))
		{
			return;
		}
		CoreWebView2CookieManager manager = coreWebView.CookieManager;
		foreach (CoreWebView2Cookie item in await manager.GetCookiesAsync("https://act.mihoyo.com"))
		{
			manager.DeleteCookie(item);
		}
		string[] array = cookieStr.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('=', 2);
			if (array2.Length == 2)
			{
				CoreWebView2Cookie cookie = manager.CreateCookie(array2[0].Trim(), array2[1].Trim(), ".mihoyo.com", "/");
				manager.AddOrUpdateCookie(cookie);
			}
		}
	}

	private async Task<string?> GetCurrentCookieAsync()
	{
		AccountManager service = App.GetService<AccountManager>();
		string activeAccountId = service.ActiveAccountId;
		if (activeAccountId == null)
		{
			return null;
		}
		Dictionary<string, string> dictionary = await service.LoadCookiesAsync(activeAccountId);
		if (dictionary == null || dictionary.Count == 0)
		{
			return null;
		}
		return string.Join("; ", dictionary.Select((KeyValuePair<string, string> kv) => kv.Key + "=" + kv.Value));
	}

	private async Task LoadCalculatorAsync()
	{
		try
		{
			_isPageLoaded = false;
			SetLoadingState(isLoading: true);
			CoreWebView2 coreWebView = CalculatorWebView.CoreWebView2;
			if (coreWebView == null)
			{
				ClearLoading();
				return;
			}
			await InjectCurrentCookiesAsync(coreWebView);
			if (!_isClosed)
			{
				StartLoadingTimeout();
				StartMinDisplayTimer();
				coreWebView.Navigate("https://act.mihoyo.com/ys/event/calculator/index.html");
			}
		}
		catch (Exception)
		{
			if (!_isClosed)
			{
				ClearLoading();
			}
		}
	}

	private async void RefreshButton_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			CoreWebView2 coreWebView = CalculatorWebView.CoreWebView2;
			if (coreWebView == null)
			{
				InitializeWebViewAsync();
				return;
			}
			_isPageLoaded = false;
			SetLoadingState(isLoading: true);
			StartLoadingTimeout();
			await InjectCurrentCookiesAsync(coreWebView);
			if (!_isClosed)
			{
				StartMinDisplayTimer();
				CalculatorWebView.Reload();
			}
		}
		catch (Exception)
		{
			if (!_isClosed)
			{
				ClearLoading();
			}
		}
	}

	private void SetLoadingState(bool isLoading)
	{
		LoadingBar.Visibility = ((!isLoading) ? Visibility.Collapsed : Visibility.Visible);
	}

	private void ClearLoading()
	{
		StopLoadingTimeout();
		StopMinDisplayTimer();
		SetLoadingState(isLoading: false);
	}

	private void StartLoadingTimeout()
	{
		StopLoadingTimeout();
		_loadingTimeoutTimer = new Timer(15000.0);
		_loadingTimeoutTimer.Elapsed += OnLoadingTimeout;
		_loadingTimeoutTimer.Start();
	}

	private void StopLoadingTimeout()
	{
		if (_loadingTimeoutTimer != null)
		{
			_loadingTimeoutTimer.Stop();
			_loadingTimeoutTimer.Dispose();
			_loadingTimeoutTimer = null;
		}
	}

	private void OnLoadingTimeout(object? sender, ElapsedEventArgs e)
	{
		base.DispatcherQueue.TryEnqueue(delegate
		{
			if (!_isClosed && !_isPageLoaded)
			{
				ClearLoading();
			}
		});
	}

	private void StartMinDisplayTimer()
	{
		StopMinDisplayTimer();
		_isMinDisplayElapsed = false;
		_minDisplayTimer = new Timer(800.0);
		_minDisplayTimer.Elapsed += OnMinDisplayTimeComplete;
		_minDisplayTimer.Start();
	}

	private void StopMinDisplayTimer()
	{
		if (_minDisplayTimer != null)
		{
			_minDisplayTimer.Stop();
			_minDisplayTimer.Dispose();
			_minDisplayTimer = null;
		}
	}

	private void OnMinDisplayTimeComplete(object? sender, ElapsedEventArgs e)
	{
		_isMinDisplayElapsed = true;
		StopMinDisplayTimer();
		base.DispatcherQueue.TryEnqueue(delegate
		{
			if (_isPageLoaded && !_isClosed)
			{
				SetLoadingState(isLoading: false);
			}
		});
	}

	private void OnDOMContentLoaded(CoreWebView2 sender, CoreWebView2DOMContentLoadedEventArgs args)
	{
		_isPageLoaded = true;
		StopLoadingTimeout();
		base.DispatcherQueue.TryEnqueue(delegate
		{
			if (_isMinDisplayElapsed && !_isClosed)
			{
				SetLoadingState(isLoading: false);
			}
		});
	}

	private void OnNavigationCompleted(CoreWebView2 sender, CoreWebView2NavigationCompletedEventArgs args)
	{
		if (args.IsSuccess)
		{
			return;
		}
		base.DispatcherQueue.TryEnqueue(delegate
		{
			if (!_isClosed && !_isPageLoaded)
			{
				ClearLoading();
			}
		});
	}

	private void OnWebViewNavigationStarting(CoreWebView2 sender, CoreWebView2NavigationStartingEventArgs args)
	{
		CheckAndBlockNavigation(args);
	}

	private void OnWebViewFrameNavigationStarting(CoreWebView2 sender, CoreWebView2NavigationStartingEventArgs args)
	{
		CheckAndBlockNavigation(args);
	}

	private void OnNewWindowRequested(CoreWebView2 sender, CoreWebView2NewWindowRequestedEventArgs args)
	{
		args.Handled = true;
	}

	private void CheckAndBlockNavigation(CoreWebView2NavigationStartingEventArgs args)
	{
		try
		{
			if (!new Uri(args.Uri).Host.EndsWith("mihoyo.com", StringComparison.OrdinalIgnoreCase))
			{
				args.Cancel = true;
			}
		}
		catch
		{
			args.Cancel = true;
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Windows/CalculatorWindow.xaml");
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
			RootGrid = target.As<Grid>();
			break;
		case 3:
			AppTitleBar = target.As<Grid>();
			break;
		case 4:
			CalculatorWebView = target.As<WebView2>();
			break;
		case 5:
			LoadingBar = target.As<ProgressBar>();
			break;
		case 6:
			RefreshButton = target.As<Button>();
			RefreshButton.Click += RefreshButton_Click;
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
