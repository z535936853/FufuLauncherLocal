using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Threading.Tasks;
using FufuLauncher.Helpers;
using FufuLauncher.Models.MiHoYo.Passport;
using FufuLauncher.Services.MiHoYo.Passport;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Markup;
using Microsoft.Web.WebView2.Core;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using Windows.Graphics;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
public sealed class OverseaOAuthWindow : Window, IComponentConnector
{
	private const int CallbackPrefixLength = 18;

	private readonly OverseaThirdPartyKind _kind;

	private readonly TaskCompletionSource<ThirdPartyToken?> _resultTcs = new TaskCompletionSource<ThirdPartyToken>();

	private ThirdPartyToken? _result;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid AppTitleBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private WebView2 OAuthWebView;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	public OverseaOAuthWindow(OverseaThirdPartyKind kind)
	{
		_kind = kind;
		InitializeComponent();
		base.ExtendsContentIntoTitleBar = true;
		SetTitleBar(AppTitleBar);
		base.AppWindow.Resize(new SizeInt32(480, 700));
		base.Closed += OverseaOAuthWindow_Closed;
		if (base.Content is FrameworkElement frameworkElement)
		{
			frameworkElement.Loaded += RootContent_Loaded;
		}
	}

	public Task<ThirdPartyToken?> ShowAndWaitAsync()
	{
		Activate();
		return _resultTcs.Task;
	}

	private async void RootContent_Loaded(object sender, RoutedEventArgs e)
	{
		if (sender is FrameworkElement frameworkElement)
		{
			frameworkElement.Loaded -= RootContent_Loaded;
		}
		await StartOAuthAsync();
	}

	private async Task StartOAuthAsync()
	{
		_ = 1;
		try
		{
			await OAuthWebView.EnsureCoreWebView2Async();
			LocalWebPolicy.Attach(OAuthWebView.CoreWebView2);
			CoreWebView2Settings settings = OAuthWebView.CoreWebView2.Settings;
			settings.AreDevToolsEnabled = false;
			settings.IsStatusBarEnabled = false;
			settings.AreDefaultContextMenusEnabled = false;
			settings.IsPasswordAutosaveEnabled = false;
			settings.IsGeneralAutofillEnabled = false;
			CoreWebView2CookieManager cookieManager = OAuthWebView.CoreWebView2.CookieManager;
			foreach (CoreWebView2Cookie item in await cookieManager.GetCookiesAsync("https://account.hoyoverse.com"))
			{
				cookieManager.DeleteCookie(item);
			}
			OAuthWebView.CoreWebView2.NavigationStarting -= OnNavigationStarting;
			OAuthWebView.CoreWebView2.NavigationStarting += OnNavigationStarting;
			string languageCode = (ResourceExtensions.CurrentCulture ?? "zh-cn").ToLowerInvariant();
			OAuthWebView.CoreWebView2.Navigate(OverseaThirdPartyOAuth.BuildLoginUrl(_kind, languageCode));
		}
		catch (Exception)
		{
			_resultTcs.TrySetResult(null);
			base.DispatcherQueue.TryEnqueue(base.Close);
		}
	}

	private void OnNavigationStarting(CoreWebView2 sender, CoreWebView2NavigationStartingEventArgs e)
	{
		if (e.Uri.StartsWith("about:blank", StringComparison.OrdinalIgnoreCase))
		{
			e.Cancel = true;
			ReadOnlySpan<char> readOnlySpan = e.Uri.AsSpan().Slice(18);
			int num = readOnlySpan.IndexOf('&');
			ReadOnlySpan<char> readOnlySpan2 = ((num >= 0) ? readOnlySpan.Slice(0, num) : readOnlySpan);
			_result = new ThirdPartyToken(OverseaThirdPartyOAuth.GetTypeCode(_kind), Uri.UnescapeDataString(readOnlySpan2.ToString()));
			_resultTcs.TrySetResult(_result);
			base.DispatcherQueue.TryEnqueue(base.Close);
		}
	}

	private void OverseaOAuthWindow_Closed(object sender, WindowEventArgs args)
	{
		_resultTcs.TrySetResult(_result);
		try
		{
			if ((object)OAuthWebView.CoreWebView2 != null)
			{
				OAuthWebView.CoreWebView2.NavigationStarting -= OnNavigationStarting;
				OAuthWebView.CoreWebView2.Stop();
				OAuthWebView.Close();
			}
		}
		catch (Exception)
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
			Uri resourceLocator = new Uri("ms-appx:///Views/Windows/OverseaOAuthWindow.xaml");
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
			OAuthWebView = target.As<WebView2>();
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
