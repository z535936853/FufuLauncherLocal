using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Messaging;
using FufuLauncher.Helpers;
using FufuLauncher.Messages;
using FufuLauncher.Services;
using FufuLauncher.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using Microsoft.Web.WebView2.Core;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using Windows.Graphics;
using Windows.Storage.Streams;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
public sealed class CloudCredentialWindow : Window, IComponentConnector
{
	private readonly string _uid;

	private bool _captured;

	private bool _isCapturing;

	private bool _isClosed;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid RootGrid;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Border AppTitleBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private InfoBar CredentialInfoBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private WebView2 CloudWebView;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock TitleText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	public CloudCredentialWindow(string uid)
	{
		_uid = uid;
		InitializeComponent();
		base.ExtendsContentIntoTitleBar = true;
		SetTitleBar(AppTitleBar);
		base.SystemBackdrop = new MicaBackdrop();
		base.AppWindow.Resize(new SizeInt32(1280, 720));
		TitleText.Text = string.Format("CloudCredential_AddUidTitle_Format".GetLocalized(), _uid);
		base.Closed += OnWindowClosed;
		InitializeWebViewAsync();
	}

	private async void InitializeWebViewAsync()
	{
		_ = 1;
		try
		{
			CoreWebView2Environment coreWebView2Environment = await CoreWebView2Environment.CreateAsync();
			if (!_isClosed)
			{
				CoreWebView2ControllerOptions coreWebView2ControllerOptions = coreWebView2Environment.CreateCoreWebView2ControllerOptions();
				coreWebView2ControllerOptions.ProfileName = CloudCredentialIdentity.CreateProfileName(_uid);
				coreWebView2ControllerOptions.IsInPrivateModeEnabled = true;
				await CloudWebView.EnsureCoreWebView2Async(coreWebView2Environment, coreWebView2ControllerOptions);
				LocalWebPolicy.Attach(CloudWebView.CoreWebView2);
				if (!_isClosed)
				{
					CloudWebView.CoreWebView2.Settings.AreDevToolsEnabled = false;
					CloudWebView.CoreWebView2.ContextMenuRequested += CoreWebView2_ContextMenuRequested;
					CloudWebView.CoreWebView2.WebResourceResponseReceived += CoreWebView2_WebResourceResponseReceived;
					CloudWebView.CoreWebView2.Navigate("https://ys.mihoyo.com/cloud/#/");
				}
			}
		}
		catch (Exception)
		{
			ShowCredentialError("CloudCredential_InitFailed".GetLocalized());
		}
	}

	private async void CoreWebView2_WebResourceResponseReceived(CoreWebView2 sender, CoreWebView2WebResourceResponseReceivedEventArgs args)
	{
		if (_captured || _isCapturing || _isClosed || !Uri.TryCreate(args.Request.Uri, UriKind.Absolute, out Uri result) || result.Scheme != Uri.UriSchemeHttps || !result.IsDefaultPort || result.Host != "api-cloudgame.mihoyo.com" || result.AbsolutePath != "/hk4e_cg_cn/wallet/wallet/get" || args.Response.StatusCode != 200 || !args.Request.Headers.Contains("x-rpc-combo_token"))
		{
			return;
		}
		string comboToken = args.Request.Headers.GetHeader("x-rpc-combo_token");
		if (string.IsNullOrWhiteSpace(comboToken))
		{
			return;
		}
		_isCapturing = true;
		try
		{
			using IRandomAccessStream content = await args.Response.GetContentAsync();
			if (_isClosed || content == null)
			{
				return;
			}
			using Stream stream = content.AsStreamForRead();
			using JsonDocument body = await JsonDocument.ParseAsync(stream);
			if (_isClosed)
			{
				return;
			}
			if (!CloudGameCheckinService.TryReadInt(body.RootElement, "retcode", out var value) || value != 0 || !body.RootElement.TryGetProperty("data", out var value2) || value2.ValueKind != JsonValueKind.Object)
			{
				ShowCredentialError((value == -100) ? "CheckinCloud_TokenExpired".GetLocalized() : "Status_RequestFailed".GetLocalized());
				return;
			}
			IReadOnlyList<CoreWebView2Cookie> source = await sender.CookieManager.GetCookiesAsync("https://ys.mihoyo.com/cloud/#/");
			if (_isClosed)
			{
				return;
			}
			string accountUid = CloudCredentialIdentity.GetAccountUid(source.Select((CoreWebView2Cookie cookie) => new KeyValuePair<string, string>(cookie.Name, cookie.Value)));
			if (accountUid == null)
			{
				ShowCredentialError("CloudCredential_IdentityUnavailable".GetLocalized());
				return;
			}
			if (!string.Equals(accountUid, _uid, StringComparison.Ordinal))
			{
				ShowCredentialError(string.Format("CloudCredential_AccountMismatch".GetLocalized(), accountUid, _uid));
				return;
			}
			if (!(await SettingsViewModel.SaveCloudCredentialAsync(_uid, comboToken, accountUid)))
			{
				ShowCredentialError("CloudCredential_SaveFailed".GetLocalized());
				return;
			}
			_captured = true;
			if (_isClosed)
			{
				return;
			}
			TitleText.Text = string.Format("CloudCredential_AddUidCapturedTitle_Format".GetLocalized(), _uid);
			CredentialInfoBar.IsOpen = false;
			WeakReferenceMessenger.Default.Send(new NotificationMessage("CloudCredential_Title".GetLocalized(), "CloudCredential_FetchSuccess".GetLocalized(), NotificationType.Success, 2000));
			await Task.Delay(1500);
			if (!_isClosed)
			{
				Close();
			}
		}
		catch (Exception)
		{
			ShowCredentialError("CloudCredential_SaveFailed".GetLocalized());
		}
		finally
		{
			_isCapturing = false;
		}
	}

	private void ShowCredentialError(string message)
	{
		if (!_isClosed)
		{
			CredentialInfoBar.Message = message;
			CredentialInfoBar.IsOpen = true;
		}
	}

	private void CoreWebView2_ContextMenuRequested(object sender, CoreWebView2ContextMenuRequestedEventArgs e)
	{
		e.Handled = true;
	}

	private void OnWindowClosed(object sender, WindowEventArgs args)
	{
		_isClosed = true;
		try
		{
			if (CloudWebView.CoreWebView2 != null)
			{
				CloudWebView.CoreWebView2.ContextMenuRequested -= CoreWebView2_ContextMenuRequested;
				CloudWebView.CoreWebView2.WebResourceResponseReceived -= CoreWebView2_WebResourceResponseReceived;
			}
			CloudWebView.Close();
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
			Uri resourceLocator = new Uri("ms-appx:///Views/Windows/CloudCredentialWindow.xaml");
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
			AppTitleBar = target.As<Border>();
			break;
		case 4:
			CredentialInfoBar = target.As<InfoBar>();
			break;
		case 5:
			CloudWebView = target.As<WebView2>();
			break;
		case 6:
			TitleText = target.As<TextBlock>();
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
