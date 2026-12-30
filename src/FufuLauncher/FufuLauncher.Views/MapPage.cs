using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using FufuLauncher.Helpers;
using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Navigation;
using Microsoft.Web.WebView2.Core;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using WinRT.Interop;
using Windows.Graphics;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
[WinRTExposedType(typeof(FufuLauncher_Views_PluginPageWinRTTypeDetails))]
public sealed class MapPage : Page, IComponentConnector
{
	private Window _hostWindow;

	private bool _mapInitialized;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid AppTitleBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private WebView2 MapWebView;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button RefreshMapToggle;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ToggleButton LockMapToggle;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ToggleButton TopMostToggle;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	public MapPage()
	{
		InitializeComponent();
	}

	private async void InitializeMap()
	{
		if (_mapInitialized)
		{
			return;
		}
		_mapInitialized = true;
		try
		{
			await MapWebView.EnsureCoreWebView2Async();
			LocalWebPolicy.Attach(MapWebView.CoreWebView2);
			if (MapWebView.CoreWebView2 == null)
			{
				_mapInitialized = false;
				return;
			}
			await MapWebView.CoreWebView2.AddScriptToExecuteOnDocumentCreatedAsync("    if (window.location.hostname === 'act.mihoyo.com') {\r\n        localStorage.setItem('user-guide-passed', 'true');\r\n        localStorage.setItem('async-announcement-hidden-ts', Date.now().toString());\r\n    }");
			MapWebView.NavigationStarting += MapWebView_NavigationStarting;
			MapWebView.NavigationCompleted += MapWebView_NavigationCompleted;
			MapWebView.Source = new Uri("https://act.mihoyo.com/ys/app/interactive-map/index.html");
		}
		catch (Exception)
		{
			_mapInitialized = false;
		}
	}

	private async void MapWebView_NavigationStarting(WebView2 sender, CoreWebView2NavigationStartingEventArgs args)
	{
		if (args.Uri.Contains("act.mihoyo.com"))
		{
			string javascriptCode = "\r\n                    localStorage.setItem('user-guide-passed', 'true');\r\n                    localStorage.setItem('async-announcement-hidden-ts', Date.now().toString());  \r\n                }";
			try
			{
				await sender.ExecuteScriptAsync(javascriptCode);
			}
			catch (Exception)
			{
			}
		}
	}

	private async void MapWebView_NavigationCompleted(WebView2 sender, CoreWebView2NavigationCompletedEventArgs args)
	{
		if (args.IsSuccess)
		{
			string javascriptCode = "\r\n                    (function() {\r\n                    const viewport = document.querySelector('meta[name=\"viewport\"]');\r\n                    if (viewport) {\r\n                        viewport.content = 'width=device-width, initial-scale=1.0, minimum-scale=1.0, maximum-scale=5.0';\r\n                    }\r\n                    function removeQrCode() {\r\n                        const targetUrlPart = 'e8d52e7e0f4842ec70e9c7b1a22a2ad5_3623455812133914954.png';\r\n                        document.querySelectorAll('.bbs-qr').forEach(el => el?.remove());\r\n                        document.querySelectorAll('div, img, span').forEach(el => {\r\n                            const style = el?.getAttribute('style');\r\n                            if (style && style.includes(targetUrlPart)) {\r\n                                el.remove();\r\n                            }\r\n                        });\r\n                    }\r\n                    removeQrCode();\r\n                    setTimeout(removeQrCode, 1000);\r\n                    if (!document.getElementById('custom-zoom-style')) {\r\n                        const styleEl = document.createElement('style');\r\n                        styleEl.id = 'custom-zoom-style';\r\n                        styleEl.textContent = `\r\n                            .leaflet-control-zoomslider.leaflet-bar.leaflet-control {\r\n                                margin-bottom: -150px !important;\r\n                            }\r\n                            .leaflet-bottom .leaflet-control {\r\n                                margin-bottom: -150px !important;\r\n                            }\r\n                        `;\r\n                        document.head.appendChild(styleEl);\r\n                    }\r\n                    const zoomSlider = document.querySelector('.leaflet-control-zoomslider.leaflet-bar.leaflet-control');\r\n                    if (zoomSlider) {\r\n                        zoomSlider.setAttribute('style', `margin-bottom: -150px !important; ${zoomSlider.getAttribute('style') || ''}`);\r\n                    }\r\n                    const observer = new MutationObserver(() => {\r\n                        if (zoomSlider) zoomSlider.style.marginBottom = '-150px !important';\r\n                        removeQrCode();\r\n                    });\r\n                    observer.observe(document.body, { \r\n                        childList: true, \r\n                        subtree: true,\r\n                        attributes: true,\r\n                        attributeFilter: ['style', 'class']\r\n                    });\r\n                })();\r\n                ";
			try
			{
				await sender.ExecuteScriptAsync(javascriptCode);
			}
			catch (Exception)
			{
			}
		}
	}

	protected override void OnNavigatedTo(NavigationEventArgs e)
	{
		base.OnNavigatedTo(e);
		InitializeMap();
		if (e.Parameter is Window hostWindow)
		{
			_hostWindow = hostWindow;
			_hostWindow.ExtendsContentIntoTitleBar = true;
			_hostWindow.SetTitleBar(AppTitleBar);
			ResizeWindowBasedOnResolution(0.85);
			_hostWindow.Closed += delegate
			{
				MapWebView.Close();
			};
		}
	}

	private void ResizeWindowBasedOnResolution(double scaleFactor)
	{
		if (!(_hostWindow == null))
		{
			WindowId windowIdFromWindow = Win32Interop.GetWindowIdFromWindow(WindowNative.GetWindowHandle(_hostWindow));
			AppWindow fromWindowId = AppWindow.GetFromWindowId(windowIdFromWindow);
			if (fromWindowId != null)
			{
				DisplayArea fromWindowId2 = DisplayArea.GetFromWindowId(windowIdFromWindow, DisplayAreaFallback.Primary);
				int width = fromWindowId2.WorkArea.Width;
				int height = fromWindowId2.WorkArea.Height;
				int val = (int)((double)width * scaleFactor);
				int val2 = (int)((double)height * scaleFactor);
				val = Math.Max(val, 800);
				val2 = Math.Max(val2, 600);
				int x = (width - val) / 2 + fromWindowId2.WorkArea.X;
				int y = (height - val2) / 2 + fromWindowId2.WorkArea.Y;
				fromWindowId.MoveAndResize(new RectInt32(x, y, val, val2));
			}
		}
	}

	private void RefreshMapToggle_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			MapWebView.Reload();
		}
		catch (Exception)
		{
		}
	}

	private void TopMostToggle_Click(object sender, RoutedEventArgs e)
	{
		if (!(_hostWindow == null) && AppWindow.GetFromWindowId(Win32Interop.GetWindowIdFromWindow(WindowNative.GetWindowHandle(_hostWindow))).Presenter is OverlappedPresenter overlappedPresenter)
		{
			bool flag = (overlappedPresenter.IsAlwaysOnTop = TopMostToggle.IsChecked == true);
			TopMostToggle.Content = (flag ? "MapPage_TopMostOn".GetLocalized() : "MapPage_TopMostOff".GetLocalized());
		}
	}

	private void LockMapToggle_Click(object sender, RoutedEventArgs e)
	{
		bool valueOrDefault = LockMapToggle.IsChecked == true;
		MapWebView.IsHitTestVisible = !valueOrDefault;
		LockMapToggle.Content = (valueOrDefault ? "MapPage_LockMapOn".GetLocalized() : "MapPage_LockMapOff".GetLocalized());
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Pages/MapPage.xaml");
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
			MapWebView = target.As<WebView2>();
			break;
		case 4:
			RefreshMapToggle = target.As<Button>();
			RefreshMapToggle.Click += RefreshMapToggle_Click;
			break;
		case 5:
			LockMapToggle = target.As<ToggleButton>();
			LockMapToggle.Click += LockMapToggle_Click;
			break;
		case 6:
			TopMostToggle = target.As<ToggleButton>();
			TopMostToggle.Click += TopMostToggle_Click;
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
