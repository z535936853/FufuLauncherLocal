using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Markup;
using Microsoft.Web.WebView2.Core;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using Windows.Foundation;
using Windows.UI;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
[WinRTExposedType(typeof(FufuLauncher_Views_PluginPageWinRTTypeDetails))]
public sealed class AnnouncementPage : Page, IComponentConnector
{
	private class WebDimensions
	{
		public double width { get; set; }

		public double height { get; set; }
	}

	private TypedEventHandler<CoreWebView2, CoreWebView2NavigationStartingEventArgs> _frameNavHandler;

	private TypedEventHandler<CoreWebView2, CoreWebView2NavigationStartingEventArgs> _navStartHandler;

	private TypedEventHandler<CoreWebView2, CoreWebView2NewWindowRequestedEventArgs> _newWindowHandler;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ProgressBar LoadingBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private WebView2 AnnouncementWebView;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	public event Action<double, double> ResizeRequested;

	public event Action CloseRequested;

	public AnnouncementPage()
	{
		InitializeComponent();
		base.Loaded += AnnouncementPage_Loaded;
		base.Unloaded += AnnouncementPage_Unloaded;
	}

	private async void AnnouncementPage_Loaded(object sender, RoutedEventArgs e)
	{
		try
		{
			await AnnouncementWebView.EnsureCoreWebView2Async();
			LocalWebPolicy.Attach(AnnouncementWebView.CoreWebView2);
			AnnouncementWebView.DefaultBackgroundColor = Color.FromArgb(0, 0, 0, 0);
			CoreWebView2 coreWebView = AnnouncementWebView.CoreWebView2;
			_frameNavHandler = delegate(CoreWebView2 s, CoreWebView2NavigationStartingEventArgs args)
			{
				if (HandleUniWebView(args.Uri))
				{
					args.Cancel = true;
				}
			};
			coreWebView.FrameNavigationStarting += _frameNavHandler;
			_navStartHandler = delegate(CoreWebView2 s, CoreWebView2NavigationStartingEventArgs args)
			{
				if (HandleUniWebView(args.Uri))
				{
					args.Cancel = true;
				}
			};
			coreWebView.NavigationStarting += _navStartHandler;
			_newWindowHandler = delegate(CoreWebView2 s, CoreWebView2NewWindowRequestedEventArgs args)
			{
				if (HandleUniWebView(args.Uri))
				{
					args.Handled = true;
				}
			};
			coreWebView.NewWindowRequested += _newWindowHandler;
			AnnouncementWebView.NavigationCompleted += AnnouncementWebView_NavigationCompleted;
			AnnouncementWebView.Source = new Uri("https://sdk.mihoyo.com/hk4e/announcement/index.html?auth_appid=announcement&authkey_ver=1&bundle_id=hk4e_cn&channel_id=1&game=hk4e&game_biz=hk4e_cn&lang=zh-cn&level=60&platform=pc&region=cn_gf01&sdk_presentation_style=fullscreen&sdk_screen_transparent=true&sign_type=2&uid=100000000");
		}
		catch (Exception)
		{
			LoadingBar.Visibility = Visibility.Collapsed;
		}
	}

	private bool HandleUniWebView(string uriString)
	{
		if (string.IsNullOrEmpty(uriString))
		{
			return false;
		}
		if (uriString.StartsWith("uniwebview://", StringComparison.OrdinalIgnoreCase))
		{
			if (uriString.Equals("uniwebview://close", StringComparison.OrdinalIgnoreCase) || uriString.StartsWith("uniwebview://close/", StringComparison.OrdinalIgnoreCase) || uriString.StartsWith("uniwebview://close?", StringComparison.OrdinalIgnoreCase))
			{
				base.DispatcherQueue.TryEnqueue(delegate
				{
					this.CloseRequested?.Invoke();
				});
			}
			return true;
		}
		return false;
	}

	private void AnnouncementPage_Unloaded(object sender, RoutedEventArgs e)
	{
		try
		{
			CoreWebView2 coreWebView = AnnouncementWebView.CoreWebView2;
			if (coreWebView != null)
			{
				coreWebView.FrameNavigationStarting -= _frameNavHandler;
				coreWebView.NavigationStarting -= _navStartHandler;
				coreWebView.NewWindowRequested -= _newWindowHandler;
			}
			AnnouncementWebView.NavigationCompleted -= AnnouncementWebView_NavigationCompleted;
			AnnouncementWebView.Close();
		}
		catch
		{
		}
	}

	private async void AnnouncementWebView_NavigationCompleted(WebView2 sender, CoreWebView2NavigationCompletedEventArgs args)
	{
		LoadingBar.Visibility = Visibility.Collapsed;
		if (args.IsSuccess)
		{
			await Task.Delay(300);
			await CalculateAndTriggerResize();
		}
	}

	private async Task CalculateAndTriggerResize()
	{
		try
		{
			string javascriptCode = "\r\n                    (function() {\r\n                        var root = document.getElementById('root');\r\n                        var target = root ? (root.firstElementChild || root) : document.body;\r\n                        return JSON.stringify({ \r\n                            width: target.scrollWidth, \r\n                            height: target.scrollHeight \r\n                        });\r\n                    })();\r\n                ";
			string text = await AnnouncementWebView.ExecuteScriptAsync(javascriptCode);
			if (!string.IsNullOrEmpty(text) && text != "null")
			{
				WebDimensions webDimensions = JsonSerializer.Deserialize<WebDimensions>(text);
				if (webDimensions != null && webDimensions.height > 0.0)
				{
					this.ResizeRequested?.Invoke(webDimensions.width, webDimensions.height);
				}
			}
		}
		catch
		{
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Pages/AnnouncementPage.xaml");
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
			LoadingBar = target.As<ProgressBar>();
			break;
		case 3:
			AnnouncementWebView = target.As<WebView2>();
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
