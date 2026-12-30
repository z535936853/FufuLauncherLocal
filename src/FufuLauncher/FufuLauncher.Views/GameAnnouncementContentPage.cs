using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Models.GameAnnouncement;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Navigation;
using Microsoft.Web.WebView2.Core;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using Windows.System;
using Windows.UI;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
[WinRTExposedType(typeof(FufuLauncher_Views_PluginPageWinRTTypeDetails))]
public sealed class GameAnnouncementContentPage : Page, IComponentConnector
{
	private const string MihoyoSDKDefinition = "window.miHoYoGameJSSDK = {\r\n    openInBrowser: function(url){ window.chrome.webview.postMessage(url); },\r\n    openInWebview: function(url){ location.href = url }\r\n}";

	private static readonly IReadOnlyDictionary<string, string> DarkLightReverts = new Dictionary<string, string>
	{
		["color:rgba(0,0,0,1)"] = "color:rgba(255,255,255,1)",
		["color:rgba(17,17,17,1)"] = "color:rgba(238,238,238,1)",
		["color:rgba(51,51,51,1)"] = "color:rgba(204,204,204,1)",
		["color:rgba(57,59,64,1)"] = "color:rgba(198,196,191,1)",
		["color:rgba(73,73,73,1)"] = "color:rgba(182,182,182,1)",
		["color:rgba(85,85,85,1)"] = "color:rgba(170,170,170,1)",
		["background-color: rgb(255, 215, 185)"] = "background-color: rgb(0,40,70)",
		["background-color: rgb(254, 245, 231)"] = "background-color: rgb(1,40,70)",
		["background-color:rgb(244, 244, 245)"] = "background-color:rgba(11, 11, 10)"
	};

	private static readonly Regex VerticalAlignStyleRegex = new Regex(" style=\"(?!\")*?vertical-align:middle;\"");

	private static readonly Regex RemRegex = new Regex("[0-9]+\\.[0-9]+rem");

	private GameAnnouncement? _announcement;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private WebView2 ContentWebView;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ProgressBar LoadingBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel NoContentPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock ContentTitleText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	public GameAnnouncementContentPage()
	{
		InitializeComponent();
		base.Loaded += GameAnnouncementContentPage_Loaded;
		base.Unloaded += GameAnnouncementContentPage_Unloaded;
	}

	protected override void OnNavigatedTo(NavigationEventArgs e)
	{
		base.OnNavigatedTo(e);
		_announcement = e.Parameter as GameAnnouncement;
		if (_announcement != null)
		{
			ContentTitleText.Text = _announcement.Title;
		}
	}

	private async void GameAnnouncementContentPage_Loaded(object sender, RoutedEventArgs e)
	{
		_ = 1;
		try
		{
			string html = ((_announcement == null) ? null : GenerateHtml(_announcement, IsDarkMode()));
			if (string.IsNullOrEmpty(html))
			{
				LoadingBar.Visibility = Visibility.Collapsed;
				NoContentPanel.Visibility = Visibility.Visible;
				return;
			}
			await ContentWebView.EnsureCoreWebView2Async();
			LocalWebPolicy.Attach(ContentWebView.CoreWebView2);
			ContentWebView.DefaultBackgroundColor = Color.FromArgb(0, 0, 0, 0);
			CoreWebView2 core = ContentWebView.CoreWebView2;
			await core.AddScriptToExecuteOnDocumentCreatedAsync("window.miHoYoGameJSSDK = {\r\n    openInBrowser: function(url){ window.chrome.webview.postMessage(url); },\r\n    openInWebview: function(url){ location.href = url }\r\n}");
			core.WebMessageReceived += Core_WebMessageReceived;
			core.NavigationStarting += Core_NavigationStarting;
			core.NewWindowRequested += Core_NewWindowRequested;
			ContentWebView.NavigationCompleted += ContentWebView_NavigationCompleted;
			ContentWebView.NavigateToString(html);
		}
		catch (Exception)
		{
			LoadingBar.Visibility = Visibility.Collapsed;
		}
	}

	private void GameAnnouncementContentPage_Unloaded(object sender, RoutedEventArgs e)
	{
		try
		{
			CoreWebView2 coreWebView = ContentWebView.CoreWebView2;
			if ((object)coreWebView != null)
			{
				coreWebView.WebMessageReceived -= Core_WebMessageReceived;
				coreWebView.NavigationStarting -= Core_NavigationStarting;
				coreWebView.NewWindowRequested -= Core_NewWindowRequested;
			}
			ContentWebView.NavigationCompleted -= ContentWebView_NavigationCompleted;
			ContentWebView.Close();
		}
		catch
		{
		}
	}

	private void BackButton_Click(object sender, RoutedEventArgs e)
	{
		if (base.Frame.CanGoBack)
		{
			base.Frame.GoBack();
		}
	}

	private void ContentWebView_NavigationCompleted(WebView2 sender, CoreWebView2NavigationCompletedEventArgs args)
	{
		LoadingBar.Visibility = Visibility.Collapsed;
	}

	private void Core_WebMessageReceived(CoreWebView2 sender, CoreWebView2WebMessageReceivedEventArgs args)
	{
		if (Uri.TryCreate(args.TryGetWebMessageAsString(), UriKind.RelativeOrAbsolute, out Uri result))
		{
			Launcher.LaunchUriAsync(result);
		}
	}

	private void Core_NavigationStarting(CoreWebView2 sender, CoreWebView2NavigationStartingEventArgs args)
	{
		if (!(args.Uri == "about:blank") && !args.Uri.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
		{
			args.Cancel = true;
			if (Uri.TryCreate(args.Uri, UriKind.Absolute, out Uri result))
			{
				Launcher.LaunchUriAsync(result);
			}
		}
	}

	private void Core_NewWindowRequested(CoreWebView2 sender, CoreWebView2NewWindowRequestedEventArgs args)
	{
		args.Handled = true;
		if (Uri.TryCreate(args.Uri, UriKind.Absolute, out Uri result))
		{
			Launcher.LaunchUriAsync(result);
		}
	}

	private static bool IsDarkMode()
	{
		ElementTheme elementTheme = App.GetService<IThemeSelectorService>().Theme;
		if (elementTheme == ElementTheme.Default)
		{
			elementTheme = ((Application.Current.RequestedTheme == ApplicationTheme.Light) ? ElementTheme.Light : ElementTheme.Dark);
		}
		return elementTheme == ElementTheme.Dark;
	}

	private static string? GenerateHtml(GameAnnouncement announcement, bool isDarkMode)
	{
		string text = announcement.Content ?? string.Empty;
		if (string.IsNullOrWhiteSpace(text))
		{
			return null;
		}
		text = VerticalAlignStyleRegex.Replace(text, string.Empty);
		text = RemRegex.Replace(text, "calc($0 * 10)");
		if (isDarkMode)
		{
			StringBuilder stringBuilder = new StringBuilder(text);
			foreach (var (oldValue, newValue) in DarkLightReverts)
			{
				stringBuilder.Replace(oldValue, newValue);
			}
			text = stringBuilder.ToString();
		}
		string text4 = WebUtility.HtmlEncode(announcement.Title);
		string value = WebUtility.HtmlEncode(announcement.Subtitle);
		string text5 = WebUtility.HtmlEncode(announcement.Banner);
		string text6 = (isDarkMode ? "rgba(255,255,255,1)" : "rgba(0,0,0,1)");
		return "<!DOCTYPE html><html><head>" + $"<title>{value} - {text4}</title>" + "<style>body::-webkit-scrollbar{display:none}img{border:none;vertical-align:middle;width:100%}</style></head><body style=\"color:" + text6 + "; background-color: transparent;\"><h3>" + text4 + "</h3><img src=\"" + text5 + "\"/><br>" + text + "</body></html>";
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Pages/GameAnnouncementContentPage.xaml");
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
			ContentWebView = target.As<WebView2>();
			break;
		case 3:
			LoadingBar = target.As<ProgressBar>();
			break;
		case 4:
			NoContentPanel = target.As<StackPanel>();
			break;
		case 5:
			target.As<Button>().Click += BackButton_Click;
			break;
		case 6:
			ContentTitleText = target.As<TextBlock>();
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
