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
using Microsoft.Web.WebView2.Core;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using WinRT.Interop;
using Windows.Graphics;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
public sealed class ServiceOverviewWebWindow : Window, IComponentConnector
{
	public const string StatusUrl = "offline://status/";

	private static ServiceOverviewWebWindow? _current;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid AppTitleBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private WebView2 StatusWebView;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid LoadingOverlay;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	public static void ShowOrActivate()
	{
		if ((object)_current != null)
		{
			_current.Activate();
			return;
		}
		ServiceOverviewWebWindow? serviceOverviewWebWindow = (_current = new ServiceOverviewWebWindow());
		serviceOverviewWebWindow.Closed += delegate
		{
			_current = null;
		};
		serviceOverviewWebWindow.Activate();
	}

	public ServiceOverviewWebWindow()
	{
		InitializeComponent();
		base.Title = "ServiceOverview_Title".GetLocalized();
		base.ExtendsContentIntoTitleBar = true;
		SetTitleBar(AppTitleBar);
		SetWindowSizeAndCenter();
		StatusWebView.Source = new Uri("offline://status/");
	}

	private void RefreshButton_Click(object sender, RoutedEventArgs e)
	{
		CoreWebView2 coreWebView = StatusWebView.CoreWebView2;
		if ((object)coreWebView != null)
		{
			coreWebView.Reload();
		}
		else
		{
			StatusWebView.Source = new Uri("offline://status/");
		}
	}

	private void OpenInEdgeButton_Click(object sender, RoutedEventArgs e)
	{
		AnnouncementLauncher.Open(StatusWebView.Source?.AbsoluteUri ?? "offline://status/");
	}

	private void SetWindowSizeAndCenter()
	{
		WindowId windowIdFromWindow = Win32Interop.GetWindowIdFromWindow(WindowNative.GetWindowHandle(this));
		AppWindow fromWindowId = AppWindow.GetFromWindowId(windowIdFromWindow);
		if (fromWindowId != null)
		{
			DisplayArea fromWindowId2 = DisplayArea.GetFromWindowId(windowIdFromWindow, DisplayAreaFallback.Primary);
			int num = Math.Max((int)((double)fromWindowId2.WorkArea.Width * 0.6), 800);
			int num2 = Math.Max((int)((double)fromWindowId2.WorkArea.Height * 0.75), 600);
			int x = (fromWindowId2.WorkArea.Width - num) / 2;
			int y = (fromWindowId2.WorkArea.Height - num2) / 2;
			fromWindowId.MoveAndResize(new RectInt32(x, y, num, num2));
		}
	}

	private void StatusWebView_NavigationStarting(WebView2 sender, CoreWebView2NavigationStartingEventArgs args)
	{
		LoadingOverlay.Visibility = Visibility.Visible;
	}

	private void StatusWebView_NavigationCompleted(WebView2 sender, CoreWebView2NavigationCompletedEventArgs args)
	{
		LoadingOverlay.Visibility = Visibility.Collapsed;
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Windows/ServiceOverviewWebWindow.xaml");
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
			StatusWebView = target.As<WebView2>();
			StatusWebView.NavigationStarting += StatusWebView_NavigationStarting;
			StatusWebView.NavigationCompleted += StatusWebView_NavigationCompleted;
			break;
		case 4:
			LoadingOverlay = target.As<Grid>();
			break;
		case 5:
			target.As<Button>().Click += RefreshButton_Click;
			break;
		case 6:
			target.As<Button>().Click += OpenInEdgeButton_Click;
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
