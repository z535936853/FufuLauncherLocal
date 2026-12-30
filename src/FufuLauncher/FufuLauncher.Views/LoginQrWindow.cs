using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization.Metadata;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using FufuLauncher.Constants;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using FufuLauncher.Models.MiHoYo.Identity;
using FufuLauncher.Models.MiHoYo.Passport;
using FufuLauncher.Services.MiHoYo;
using FufuLauncher.Services.MiHoYo.Networking;
using FufuLauncher.Services.MiHoYo.Passport;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Media.Imaging;
using Microsoft.Web.WebView2.Core;
using QRCoder;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using Windows.System;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
public sealed class LoginQrWindow : Window, IComponentConnector
{
	private const string Salt = "dDIQHbKOdaPaLuvQKVzUzqdeCaxjtaPV";

	private const string SaltGame = "t0qEgfub6cvueAPgR5m9aQWWVciEer7v";

	private readonly string _gameDeviceId = Guid.NewGuid().ToString("N").Substring(0, 16)
		.ToUpperInvariant();

	private HttpClient _httpClient;

	private string _gameAppId = "7";

	private LoginSession _currentSession;

	private TaskCompletionSource<(Dictionary<string, string> Cookies, string ServerType)>? _loginTcs;

	private ContentDialog _statusDialog;

	private bool _isDialogOpen;

	private bool _isLoginCompleting;

	private static readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
	{
		Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
		TypeInfoResolver = new DefaultJsonTypeInfoResolver()
	};

	private static readonly TimeSpan QrAutoRefreshInterval = TimeSpan.FromSeconds(60.0);

	private const int MaxQrAutoRefreshCount = 5;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Storyboard QrCodeFadeInStoryboard;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	public Grid AppTitleBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ComboBox ServerComboBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel CnLoginPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel OsLoginPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button ManualCookieButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button ClearCacheButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button OverseaPasswordButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ComboBox LoginMethodComboBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel GameLoginPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel QrCodeContainer;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid PassportWebViewBorder;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock WebLoginWarningTextBlock;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private WebView2 PassportWebView;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock QrRefreshHintTextBlock;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button RefreshButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Image QrCodeImage;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBox GameAppIdTextBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	public bool IsLoginSuccessful { get; private set; }

	private async Task StartAppLoginFlowAsync(LoginSession session)
	{
		if (session.FlowStarted)
		{
			return;
		}
		session.FlowStarted = true;
		_isLoginCompleting = false;
		UpdateStatus("LoginQR_CreatingAppQr".GetLocalized(), isProgress: true);
		DeviceIdentity device;
		try
		{
			device = await App.GetService<AccountIdentityService>().GetDeviceAsync(session.Cts.Token);
		}
		catch (Exception ex)
		{
			if (IsSessionActive(session))
			{
				UpdateStatus(string.Format("LoginQR_CreateFailed_Format".GetLocalized(), ex.Message));
			}
			return;
		}
		int refreshCount = 0;
		while (true)
		{
			if (!IsSessionActive(session))
			{
				return;
			}
			(bool, string, string) tuple = await CreateAppQrCodeAsync(session, device);
			if (!IsSessionActive(session))
			{
				return;
			}
			if (!tuple.Item1)
			{
				UpdateStatus(string.Format("LoginQR_CreateFailed_Format".GetLocalized(), tuple.Item3));
				return;
			}
			session.QrCreatedAt = DateTimeOffset.UtcNow;
			RenderQrCode(tuple.Item2);
			UpdateStatus("LoginQR_ScanWithMiyoushe".GetLocalized(), isProgress: false, closeDialog: true);
			SetQrHint((refreshCount == 0) ? "LoginQR_AutoRefreshHint" : "LoginQR_AutoRefreshed");
			if (await PollAppLoginStatusAsync(session, device) != QrPollOutcome.Refresh || !IsSessionActive(session))
			{
				return;
			}
			if (refreshCount >= 5)
			{
				break;
			}
			refreshCount++;
		}
		SetQrHint("LoginQR_AutoRefreshPaused");
		UpdateStatus("LoginQR_QrExpiredMaxRefresh".GetLocalized());
	}

	private async Task<(bool Success, string Url, string Message)> CreateAppQrCodeAsync(LoginSession session, DeviceIdentity device)
	{
		string requestUri = "https://passport-api.mihoyo.com/account/ma-cn-passport/app/createQRLogin";
		string text = new JsonObject().ToJsonString(_jsonOptions);
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, requestUri);
		request.Content = new StringContent(text, Encoding.UTF8, "application/json");
		AddCommonHeaders(request, device, text, "", "3", "bll8iq97cem8", "2.90.1");
		try
		{
			using HttpResponseMessage response = await _httpClient.SendAsync(request, session.Cts.Token);
			JsonNode jsonNode = JsonNode.Parse(await response.Content.ReadAsStringAsync());
			JsonNode? jsonNode2 = jsonNode["retcode"];
			if (jsonNode2 != null && jsonNode2.GetValue<int>() == 0)
			{
				string item = jsonNode["data"]["url"]?.GetValue<string>();
				session.Ticket = jsonNode["data"]["ticket"]?.GetValue<string>();
				return (Success: true, Url: item, Message: "Success");
			}
			return (Success: false, Url: null, Message: jsonNode["message"]?.GetValue<string>());
		}
		catch (Exception ex)
		{
			return (Success: false, Url: null, Message: ex.Message);
		}
	}

	private async Task<QrPollOutcome> PollAppLoginStatusAsync(LoginSession session, DeviceIdentity device)
	{
		int consecutiveErrors = 0;
		bool scanned = false;
		using CancellationTokenSource timeoutCts = new CancellationTokenSource(TimeSpan.FromSeconds(180.0));
		using CancellationTokenSource linkedCts = CancellationTokenSource.CreateLinkedTokenSource(session.Cts.Token, timeoutCts.Token);
		CancellationToken ct = linkedCts.Token;
		string url = "https://passport-api.mihoyo.com/account/ma-cn-passport/app/queryQRLoginStatus";
		int pollInterval = 3000;
		JsonNode confirmedData = null;
		while (!ct.IsCancellationRequested)
		{
			if (!scanned && IsQrAutoRefreshDue(session))
			{
				return QrPollOutcome.Refresh;
			}
			string text = new JsonObject { ["ticket"] = session.Ticket }.ToJsonString(_jsonOptions);
			using (HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, url))
			{
				request.Content = new StringContent(text, Encoding.UTF8, "application/json");
				AddCommonHeaders(request, device, text, "", "3", "bll8iq97cem8", "2.90.1");
				try
				{
					using (HttpResponseMessage response = await _httpClient.SendAsync(request, ct))
					{
						JsonNode jsonNode = JsonNode.Parse(await response.Content.ReadAsStringAsync());
						switch (jsonNode?["retcode"]?.GetValue<int>() ?? (-1))
						{
						case -3501:
						case -106:
							return (!_isLoginCompleting) ? QrPollOutcome.Refresh : QrPollOutcome.Stopped;
						case 0:
						{
							string text2 = jsonNode["data"]["status"]?.GetValue<string>();
							if (text2?.ToLower() == "confirmed")
							{
								_isLoginCompleting = true;
								UpdateStatus("LoginQR_AppScanSuccessExchanging".GetLocalized(), isProgress: true);
								confirmedData = jsonNode["data"];
								goto end_IL_04b0;
							}
							if (text2?.ToLower() == "scanned")
							{
								scanned = true;
								UpdateStatus("LoginQR_ScannedConfirmPhone".GetLocalized(), isProgress: true);
							}
							consecutiveErrors = 0;
							break;
						}
						default:
							consecutiveErrors++;
							break;
						}
					}
					goto IL_03e5;
				}
				catch (OperationCanceledException)
				{
					return timeoutCts.IsCancellationRequested ? QrPollOutcome.Refresh : QrPollOutcome.Stopped;
				}
				catch (Exception)
				{
					consecutiveErrors++;
					goto IL_03e5;
				}
				IL_03e5:
				if (consecutiveErrors >= 5)
				{
					UpdateStatus("LoginQR_TooManyNetworkErrors".GetLocalized());
					return QrPollOutcome.Stopped;
				}
				try
				{
					await Task.Delay(pollInterval, ct);
				}
				catch (OperationCanceledException)
				{
					return timeoutCts.IsCancellationRequested ? QrPollOutcome.Refresh : QrPollOutcome.Stopped;
				}
				continue;
			}
			continue;
			end_IL_04b0:
			break;
		}
		if (confirmedData != null && IsSessionActive(session))
		{
			await ProcessAndExchangeV2TokensAsync(confirmedData, session, device);
			return QrPollOutcome.Confirmed;
		}
		return timeoutCts.IsCancellationRequested ? QrPollOutcome.Refresh : QrPollOutcome.Stopped;
	}

	private async void RefreshButton_Click(object sender, RoutedEventArgs e)
	{
		if (LoginMethodComboBox.SelectedIndex == 2)
		{
			await StartMobileCaptchaLoginAsync();
			return;
		}
		_currentSession?.Cancel();
		bool flag = GameLoginPanel != null && GameLoginPanel.Visibility == Visibility.Visible;
		LoginSession session = (_currentSession = new LoginSession
		{
			Type = (flag ? LoginType.GameQr : LoginType.AppQr),
			GameAppId = _gameAppId,
			GameDevice = Guid.NewGuid().ToString("N")
		});
		if (flag)
		{
			await StartGameLoginFlowAsync(session);
		}
		else
		{
			await StartAppLoginFlowAsync(session);
		}
	}

	private async void ManualCookieButton_Click(object sender, RoutedEventArgs e)
	{
		TextBox inputTextBox = new TextBox
		{
			AcceptsReturn = true,
			Height = 150.0,
			TextWrapping = TextWrapping.Wrap,
			PlaceholderText = "LoginQR_PasteCookiePlaceholder".GetLocalized()
		};
		TextBlock errorTextBlock = new TextBlock
		{
			Foreground = new SolidColorBrush(Colors.Red),
			Visibility = Visibility.Collapsed,
			Margin = new Thickness(0.0, 10.0, 0.0, 0.0),
			TextWrapping = TextWrapping.Wrap
		};
		StackPanel stackPanel = new StackPanel();
		stackPanel.Children.Add(inputTextBox);
		stackPanel.Children.Add(errorTextBlock);
		ContentDialog contentDialog = new ContentDialog();
		contentDialog.Title = "LoginQR_ManualCookie".GetLocalized();
		contentDialog.Content = stackPanel;
		contentDialog.PrimaryButtonText = "Common_Save".GetLocalized();
		contentDialog.CloseButtonText = "CancelBtn".GetLocalized();
		contentDialog.XamlRoot = base.Content?.XamlRoot;
		contentDialog.PrimaryButtonClick += async delegate(ContentDialog s, ContentDialogButtonClickEventArgs args)
		{
			string text = inputTextBox.Text.Trim();
			if (string.IsNullOrEmpty(text) || !text.Contains("="))
			{
				args.Cancel = true;
				errorTextBlock.Text = "LoginQR_InvalidCookie".GetLocalized();
				errorTextBlock.Visibility = Visibility.Visible;
				return;
			}
			ContentDialogButtonClickDeferral deferral = args.GetDeferral();
			try
			{
				Dictionary<string, string> dictionary = ParseCookieString(text);
				if (dictionary.Count == 0)
				{
					args.Cancel = true;
					errorTextBlock.Text = "LoginQR_InvalidCookieFormat".GetLocalized();
					errorTextBlock.Visibility = Visibility.Visible;
				}
				else
				{
					string serverType = ((ServerComboBox.SelectedIndex == 1) ? "os" : "cn");
					OnLoginSuccess(dictionary, serverType);
				}
			}
			catch (Exception ex)
			{
				args.Cancel = true;
				errorTextBlock.Text = string.Format("Common_SaveFailed_Format".GetLocalized(), ex.Message);
				errorTextBlock.Visibility = Visibility.Visible;
			}
			finally
			{
				deferral.Complete();
			}
		};
		errorTextBlock.Visibility = Visibility.Collapsed;
		inputTextBox.Text = string.Empty;
		await contentDialog.ShowAsync();
	}

	private async void LoginMethodComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		_currentSession?.Cancel();
		if (GameLoginPanel != null)
		{
			GameLoginPanel.Visibility = Visibility.Collapsed;
		}
		if (PassportWebViewBorder != null)
		{
			PassportWebViewBorder.Visibility = Visibility.Collapsed;
			PassportWebViewBorder.MinWidth = 420.0;
			PassportWebViewBorder.MinHeight = 480.0;
		}
		if (QrCodeContainer != null)
		{
			QrCodeContainer.Visibility = Visibility.Visible;
		}
		if (WebLoginWarningTextBlock != null)
		{
			WebLoginWarningTextBlock.Visibility = Visibility.Collapsed;
		}
		if (LoginMethodComboBox.SelectedIndex == 1)
		{
			if (QrCodeContainer != null)
			{
				QrCodeContainer.Visibility = Visibility.Collapsed;
			}
			if (PassportWebViewBorder != null)
			{
				PassportWebViewBorder.Visibility = Visibility.Visible;
			}
			if (WebLoginWarningTextBlock != null)
			{
				WebLoginWarningTextBlock.Visibility = Visibility.Visible;
			}
			await StartWebPassportLoginAsync();
		}
		else if (LoginMethodComboBox.SelectedIndex == 2)
		{
			if (QrCodeContainer != null)
			{
				QrCodeContainer.Visibility = Visibility.Collapsed;
			}
			await StartMobileCaptchaLoginAsync();
		}
		else
		{
			await StartAppLoginFlowAsync(_currentSession = new LoginSession
			{
				Type = LoginType.AppQr,
				GameAppId = _gameAppId,
				GameDevice = Guid.NewGuid().ToString("N")
			});
		}
	}

	private async void ServerComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (CnLoginPanel == null || OsLoginPanel == null)
		{
			return;
		}
		_currentSession?.Cancel();
		bool flag = ServerComboBox.SelectedIndex == 0;
		if (GameLoginPanel != null)
		{
			GameLoginPanel.Visibility = Visibility.Collapsed;
			if (LoginMethodComboBox != null)
			{
				LoginMethodComboBox.Visibility = Visibility.Visible;
			}
		}
		CnLoginPanel.Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
		OsLoginPanel.Visibility = (flag ? Visibility.Collapsed : Visibility.Visible);
		UpdateStatus("", isProgress: false, closeDialog: true);
		if (PassportWebView != null && PassportWebView.CoreWebView2 != null)
		{
			PassportWebView.CoreWebView2.WebResourceResponseReceived -= CoreWebView2_WebResourceResponseReceived;
			PassportWebView.CoreWebView2.NavigationCompleted -= CoreWebView2_NavigationCompleted;
			PassportWebView.CoreWebView2.Stop();
		}
		if (flag)
		{
			if (LoginMethodComboBox.SelectedIndex == 0)
			{
				await StartAppLoginFlowAsync(_currentSession = new LoginSession
				{
					Type = LoginType.AppQr,
					GameAppId = _gameAppId,
					GameDevice = Guid.NewGuid().ToString("N")
				});
			}
			else
			{
				LoginMethodComboBox.SelectedIndex = 0;
			}
		}
	}

	private async void GameSelectionComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (LoginMethodComboBox != null && LoginMethodComboBox.SelectedIndex == 1)
		{
			UpdateGameAppIdFromSelection();
			await RestartLoginFlowAsync();
		}
	}

	private void RootGrid_PreviewKeyDown(object sender, KeyRoutedEventArgs e)
	{
		if (CnLoginPanel == null || CnLoginPanel.Visibility != Visibility.Visible)
		{
			return;
		}
		bool flag = GameLoginPanel != null && GameLoginPanel.Visibility == Visibility.Visible;
		if (e.Key == VirtualKey.Tab)
		{
			e.Handled = true;
			if (flag)
			{
				ExitGameLoginMode();
			}
			else
			{
				EnterGameLoginMode();
			}
		}
		else if (e.Key == VirtualKey.Escape && flag)
		{
			e.Handled = true;
			CancelGameLoginPolling();
		}
	}

	private async void ClearCacheButton_Click(object sender, RoutedEventArgs e)
	{
		if (await new ContentDialog
		{
			Title = "Common_Warning".GetLocalized(),
			Content = "LoginQR_ConfirmClearHistory".GetLocalized(),
			PrimaryButtonText = "OkBtn".GetLocalized(),
			CloseButtonText = "CancelBtn".GetLocalized(),
			XamlRoot = base.Content?.XamlRoot
		}.ShowAsync() == ContentDialogResult.Primary)
		{
			try
			{
				UpdateStatus("LoginQR_ClearingDbCache".GetLocalized(), isProgress: true);
				ILocalSettingsService localSettingsService = App.GetService<ILocalSettingsService>();
				await localSettingsService.RemoveSettingAsync("AccountConfig");
				await localSettingsService.RemoveSettingAsync("LabAccountConfig");
				UpdateStatus("LoginQR_ClearDone".GetLocalized());
				await Task.Delay(1000);
				UpdateStatus("", isProgress: false, closeDialog: true);
			}
			catch (Exception ex)
			{
				UpdateStatus(string.Format("LoginQR_ClearFailed_Format".GetLocalized(), ex.Message));
				await Task.Delay(2000);
				UpdateStatus("", isProgress: false, closeDialog: true);
			}
		}
	}

	private void ExitGameLoginMode()
	{
		if (GameLoginPanel != null)
		{
			GameLoginPanel.Visibility = Visibility.Collapsed;
		}
		if (LoginMethodComboBox != null)
		{
			LoginMethodComboBox.Visibility = Visibility.Visible;
		}
		LoginMethodComboBox_SelectionChanged(LoginMethodComboBox, null);
	}

	private void CancelGameLoginPolling()
	{
		_currentSession?.Cancel();
		UpdateStatus("LoginQR_ForceStoppedScan".GetLocalized());
	}

	private async void EnterGameLoginMode()
	{
		_currentSession?.Cancel();
		if (LoginMethodComboBox != null)
		{
			LoginMethodComboBox.Visibility = Visibility.Collapsed;
		}
		if (GameLoginPanel != null)
		{
			GameLoginPanel.Visibility = Visibility.Visible;
		}
		if (PassportWebViewBorder != null)
		{
			PassportWebViewBorder.Visibility = Visibility.Collapsed;
		}
		if (WebLoginWarningTextBlock != null)
		{
			WebLoginWarningTextBlock.Visibility = Visibility.Collapsed;
		}
		if (QrCodeContainer != null)
		{
			QrCodeContainer.Visibility = Visibility.Visible;
		}
		UpdateGameAppIdFromSelection();
		await StartGameLoginFlowAsync(_currentSession = new LoginSession
		{
			Type = LoginType.GameQr,
			GameAppId = _gameAppId,
			GameDevice = Guid.NewGuid().ToString("N")
		});
	}

	private async void GameLoginButton_Click(object sender, RoutedEventArgs e)
	{
		UpdateGameAppIdFromSelection();
		await RestartLoginFlowAsync(isGameLogin: true);
	}

	private void UpdateGameAppIdFromSelection()
	{
		if (GameAppIdTextBox != null && !string.IsNullOrWhiteSpace(GameAppIdTextBox.Text))
		{
			_gameAppId = GameAppIdTextBox.Text.Trim();
		}
	}

	private async Task StartGameLoginFlowAsync(LoginSession session)
	{
		if (session.FlowStarted)
		{
			return;
		}
		session.FlowStarted = true;
		_isLoginCompleting = false;
		int refreshCount = 0;
		while (true)
		{
			if (!IsSessionActive(session))
			{
				return;
			}
			if (refreshCount == 0)
			{
				UpdateStatus("LoginQR_CreatingGameQr".GetLocalized(), isProgress: true);
			}
			(bool, string, string) tuple = await CreateGameQrCodeAsync(session);
			if (!tuple.Item1)
			{
				UpdateStatus(string.Format("LoginQR_CreateFailed_Format".GetLocalized(), tuple.Item3));
				return;
			}
			if (!IsSessionActive(session))
			{
				return;
			}
			session.QrCreatedAt = DateTimeOffset.UtcNow;
			RenderQrCode(tuple.Item2);
			UpdateStatus("LoginQR_ScanWithMiyousheOrGame".GetLocalized(), isProgress: false, closeDialog: true);
			SetQrHint((refreshCount == 0) ? "LoginQR_AutoRefreshHint" : "LoginQR_AutoRefreshed");
			if (await PollGameLoginStatusAsync(session) != QrPollOutcome.Refresh || !IsSessionActive(session))
			{
				return;
			}
			if (refreshCount >= 5)
			{
				break;
			}
			refreshCount++;
		}
		SetQrHint("LoginQR_AutoRefreshPaused");
		UpdateStatus("LoginQR_QrExpiredMaxRefresh".GetLocalized());
	}

	private async Task<(bool Success, string Url, string Message)> CreateGameQrCodeAsync(LoginSession session)
	{
		string requestUri = "https://hk4e-sdk.mihoyo.com/hk4e_cn/combo/panda/qrcode/fetch";
		string text = new JsonObject
		{
			["app_id"] = int.Parse(session.GameAppId),
			["device"] = session.GameDevice
		}.ToJsonString(_jsonOptions);
		HttpRequestMessage httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, requestUri);
		httpRequestMessage.Content = new StringContent(text, Encoding.UTF8, "application/json");
		AddGameHeaders(httpRequestMessage, text, "");
		try
		{
			JsonNode jsonNode = JsonNode.Parse(await (await _httpClient.SendAsync(httpRequestMessage)).Content.ReadAsStringAsync());
			JsonNode? jsonNode2 = jsonNode["retcode"];
			if (jsonNode2 != null && jsonNode2.GetValue<int>() == 0)
			{
				string text2 = jsonNode["data"]["url"]?.GetValue<string>();
				NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(new Uri(text2).Query);
				session.Ticket = nameValueCollection["ticket"];
				return (Success: true, Url: text2, Message: "Success");
			}
			return (Success: false, Url: null, Message: jsonNode["message"]?.GetValue<string>());
		}
		catch (Exception ex)
		{
			return (Success: false, Url: null, Message: ex.Message);
		}
	}

	private async Task<QrPollOutcome> PollGameLoginStatusAsync(LoginSession session)
	{
		int consecutiveErrors = 0;
		bool scanned = false;
		using CancellationTokenSource timeoutCts = new CancellationTokenSource(TimeSpan.FromSeconds(180.0));
		using CancellationTokenSource linkedCts = CancellationTokenSource.CreateLinkedTokenSource(session.Cts.Token, timeoutCts.Token);
		CancellationToken ct = linkedCts.Token;
		string url = "https://hk4e-sdk.mihoyo.com/hk4e_cn/combo/panda/qrcode/query";
		int pollInterval = 3000;
		while (!ct.IsCancellationRequested)
		{
			if (!scanned && IsQrAutoRefreshDue(session))
			{
				return QrPollOutcome.Refresh;
			}
			string text = new JsonObject
			{
				["app_id"] = int.Parse(session.GameAppId),
				["device"] = session.GameDevice,
				["ticket"] = session.Ticket
			}.ToJsonString(_jsonOptions);
			HttpRequestMessage httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, url);
			httpRequestMessage.Content = new StringContent(text, Encoding.UTF8, "application/json");
			AddGameHeaders(httpRequestMessage, text, "");
			try
			{
				JsonNode jsonNode = JsonNode.Parse(await (await _httpClient.SendAsync(httpRequestMessage, ct)).Content.ReadAsStringAsync());
				switch (jsonNode["retcode"]?.GetValue<int>() ?? (-1))
				{
				case 0:
				{
					string text2 = jsonNode["data"]["stat"]?.GetValue<string>();
					if (text2 == "Confirmed")
					{
						_isLoginCompleting = true;
						UpdateStatus("LoginQR_GameScanSuccessExchanging".GetLocalized(), isProgress: true);
						string text3 = jsonNode["data"]["payload"]?["raw"]?.GetValue<string>();
						if (string.IsNullOrEmpty(text3))
						{
							UpdateStatus("LoginQR_ScanMissingCredential".GetLocalized());
							return QrPollOutcome.Stopped;
						}
						JsonNode? jsonNode2 = JsonNode.Parse(text3);
						string accountId = jsonNode2["uid"]?.GetValue<string>();
						string gameToken = jsonNode2["token"]?.GetValue<string>();
						return (!(await GetSTokenByGameTokenAsync(accountId, gameToken, session))) ? QrPollOutcome.Stopped : QrPollOutcome.Confirmed;
					}
					if (text2 == "Scanned")
					{
						scanned = true;
						UpdateStatus("LoginQR_ScannedConfirmPhone".GetLocalized(), isProgress: true);
					}
					consecutiveErrors = 0;
					break;
				}
				case -3501:
				case -106:
					return (!_isLoginCompleting) ? QrPollOutcome.Refresh : QrPollOutcome.Stopped;
				default:
					consecutiveErrors++;
					break;
				}
			}
			catch (OperationCanceledException)
			{
				return timeoutCts.IsCancellationRequested ? QrPollOutcome.Refresh : QrPollOutcome.Stopped;
			}
			catch (Exception)
			{
				consecutiveErrors++;
			}
			if (consecutiveErrors >= 5)
			{
				UpdateStatus("LoginQR_TooManyNetworkErrors".GetLocalized());
				return QrPollOutcome.Stopped;
			}
			try
			{
				await Task.Delay(pollInterval, ct);
			}
			catch (OperationCanceledException)
			{
				return timeoutCts.IsCancellationRequested ? QrPollOutcome.Refresh : QrPollOutcome.Stopped;
			}
		}
		return timeoutCts.IsCancellationRequested ? QrPollOutcome.Refresh : QrPollOutcome.Stopped;
	}

	private async Task<bool> GetSTokenByGameTokenAsync(string accountId, string gameToken, LoginSession session)
	{
		string requestUri = "https://api-takumi.mihoyo.com/account/ma-cn-session/app/getTokenByGameToken";
		string text = new JsonObject
		{
			["account_id"] = int.Parse(accountId),
			["game_token"] = gameToken
		}.ToJsonString(_jsonOptions);
		HttpRequestMessage httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, requestUri);
		httpRequestMessage.Content = new StringContent(text, Encoding.UTF8, "application/json");
		httpRequestMessage.Headers.TryAddWithoutValidation("x-rpc-app_version", "2.71.1");
		httpRequestMessage.Headers.TryAddWithoutValidation("x-rpc-game_biz", "bbs_cn");
		httpRequestMessage.Headers.TryAddWithoutValidation("x-rpc-sys_version", "12");
		httpRequestMessage.Headers.TryAddWithoutValidation("x-rpc-device_id", _gameDeviceId);
		httpRequestMessage.Headers.TryAddWithoutValidation("x-rpc-device_name", "Xiaomi MI 6");
		httpRequestMessage.Headers.TryAddWithoutValidation("x-rpc-device_model", "MI 6");
		httpRequestMessage.Headers.TryAddWithoutValidation("x-rpc-app_id", "bll8iq97cem8");
		httpRequestMessage.Headers.TryAddWithoutValidation("x-rpc-client_type", "4");
		httpRequestMessage.Headers.TryAddWithoutValidation("User-Agent", "okhttp/4.9.3");
		httpRequestMessage.Headers.TryAddWithoutValidation("DS", GenerateGameDS2(text, ""));
		try
		{
			JsonNode jsonNode = JsonNode.Parse(await (await _httpClient.SendAsync(httpRequestMessage)).Content.ReadAsStringAsync());
			JsonNode? jsonNode2 = jsonNode["retcode"];
			if (jsonNode2 != null && jsonNode2.GetValue<int>() == 0)
			{
				string text2 = jsonNode["data"]["token"]?["token"]?.GetValue<string>();
				string text3 = jsonNode["data"]["user_info"]?["mid"]?.GetValue<string>();
				if (!string.IsNullOrEmpty(text2) && !string.IsNullOrEmpty(text3))
				{
					Dictionary<string, string> dictionary = await ExchangeV2TokensAsync(text2, text3, accountId, null, session.Cts.Token);
					if (dictionary == null || !IsSessionActive(session))
					{
						return false;
					}
					OnLoginSuccess(dictionary, "cn");
					return true;
				}
			}
			UpdateStatus(string.Format("LoginQR_StokenExchangeFailed_Format".GetLocalized(), jsonNode["message"]?.GetValue<string>()));
		}
		catch (Exception ex)
		{
			UpdateStatus(string.Format("LoginQR_StokenExchangeException_Format".GetLocalized(), ex.Message));
		}
		return false;
	}

	private void AddGameHeaders(HttpRequestMessage request, string body, string query)
	{
		request.Headers.TryAddWithoutValidation("x-rpc-app_version", "2.71.1");
		request.Headers.TryAddWithoutValidation("x-rpc-aigis", "");
		request.Headers.TryAddWithoutValidation("Accept", "application/json");
		request.Headers.TryAddWithoutValidation("x-rpc-game_biz", "bbs_cn");
		request.Headers.TryAddWithoutValidation("x-rpc-sys_version", "12");
		request.Headers.TryAddWithoutValidation("x-rpc-device_id", _gameDeviceId);
		request.Headers.TryAddWithoutValidation("x-rpc-device_name", "Xiaomi MI 6");
		request.Headers.TryAddWithoutValidation("x-rpc-device_model", "MI 6");
		request.Headers.TryAddWithoutValidation("x-rpc-client_type", "3");
		request.Headers.TryAddWithoutValidation("User-Agent", "okhttp/4.9.3");
	}

	private string GenerateGameDS2(string body, string query)
	{
		long value = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
		string value2 = new Random().Next(100001, 200000).ToString();
		string value3 = (string.IsNullOrEmpty(body) ? "" : body);
		string value4 = (string.IsNullOrEmpty(query) ? "" : query);
		string input = $"salt={"t0qEgfub6cvueAPgR5m9aQWWVciEer7v"}&t={value}&r={value2}&b={value3}&q={value4}";
		string value5 = CreateMD5(input);
		return $"{value},{value2},{value5}";
	}

	private async Task StartMobileCaptchaLoginAsync()
	{
		_isLoginCompleting = false;
		_currentSession?.Cancel();
		UpdateStatus("", isProgress: false, closeDialog: true);
		MobileCaptchaDialog dialog = new MobileCaptchaDialog
		{
			XamlRoot = base.Content?.XamlRoot
		};
		if (await dialog.ShowAsync() != ContentDialogResult.Primary)
		{
			return;
		}
		if (string.IsNullOrEmpty(dialog.ActionType) || string.IsNullOrEmpty(dialog.Mobile) || string.IsNullOrEmpty(dialog.Captcha))
		{
			UpdateStatus("LoginQR_GetSmsCodeFirst".GetLocalized());
			return;
		}
		UpdateStatus("LoginQR_LoggingIn".GetLocalized(), isProgress: true);
		PassportResponse<LoginResult> passportResponse = await App.GetService<PassportClient>().LoginByMobileCaptchaAsync(dialog.ActionType, dialog.Mobile, dialog.Captcha, dialog.Aigis);
		if (!passportResponse.IsSuccess || passportResponse.Data?.Token?.Token == null || passportResponse.Data.UserInfo == null)
		{
			UpdateStatus(string.Format("LoginQR_LoginFailedCode_Format".GetLocalized(), passportResponse.RetCode, passportResponse.Message));
			return;
		}
		string token = passportResponse.Data.Token.Token;
		string mid = passportResponse.Data.UserInfo.Mid;
		string aid = passportResponse.Data.UserInfo.Aid;
		if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(mid))
		{
			UpdateStatus("LoginQR_LoginMissingCredential".GetLocalized());
			return;
		}
		Dictionary<string, string> dictionary = await ExchangeV2TokensAsync(token, mid, aid);
		if (dictionary != null)
		{
			OnLoginSuccess(dictionary, "cn");
		}
	}

	private async void OverseaPasswordButton_Click(object sender, RoutedEventArgs e)
	{
		await StartOverseaPasswordLoginAsync();
	}

	private async void ThirdPartyLoginButton_Click(object sender, RoutedEventArgs e)
	{
		if (sender is FrameworkElement { Tag: string tag } && Enum.TryParse<OverseaThirdPartyKind>(tag, out var result))
		{
			await StartOverseaThirdPartyLoginAsync(result);
		}
	}

	private async Task StartOverseaPasswordLoginAsync()
	{
		_isLoginCompleting = false;
		_currentSession?.Cancel();
		UpdateStatus("", isProgress: false, closeDialog: true);
		var (loginResult, text) = await new OverseaPasswordLoginDialog().ShowAndLoginAsync(base.Content.XamlRoot);
		if (loginResult == null)
		{
			if (!string.IsNullOrEmpty(text))
			{
				UpdateStatus(string.Format("LoginQR_LoginFailedReason_Format".GetLocalized(), text));
			}
		}
		else
		{
			await CompleteOverseaLoginAsync(loginResult);
		}
	}

	private async Task StartOverseaThirdPartyLoginAsync(OverseaThirdPartyKind kind)
	{
		_isLoginCompleting = false;
		_currentSession?.Cancel();
		UpdateStatus("", isProgress: false, closeDialog: true);
		ThirdPartyToken token = await new OverseaOAuthWindow(kind).ShowAndWaitAsync();
		if (token == null)
		{
			return;
		}
		UpdateStatus("LoginQR_ExchangingLoginCredential".GetLocalized(), isProgress: true);
		OverseaPassportClient passportClient = App.GetService<OverseaPassportClient>();
		var (text, passportResponse) = await passportClient.LoginByThirdPartyAsync(token, null);
		if (!string.IsNullOrEmpty(text))
		{
			UpdateStatus("", isProgress: false, closeDialog: true);
			if (!(await App.GetService<OverseaRiskVerificationService>().TryVerifyAsync(token, text, base.Content?.XamlRoot)))
			{
				UpdateStatus("LoginQR_RiskVerifyIncomplete".GetLocalized());
				return;
			}
			passportResponse = (await passportClient.LoginByThirdPartyAsync(token, token.Verify)).Item2;
		}
		if (!passportResponse.IsSuccess || passportResponse.Data?.Token?.Token == null || passportResponse.Data.UserInfo == null)
		{
			UpdateStatus(string.Format("LoginQR_LoginFailedCode_Format".GetLocalized(), passportResponse.RetCode, passportResponse.Message));
		}
		else
		{
			await CompleteOverseaLoginAsync(passportResponse.Data);
		}
	}

	private async Task CompleteOverseaLoginAsync(LoginResult loginResult)
	{
		string stoken = loginResult.Token.Token;
		string mid = loginResult.UserInfo.Mid;
		string aid = loginResult.UserInfo.Aid;
		if (string.IsNullOrEmpty(stoken) || string.IsNullOrEmpty(mid) || string.IsNullOrEmpty(aid))
		{
			UpdateStatus("LoginQR_LoginMissingCredential".GetLocalized());
			return;
		}
		UpdateStatus("LoginQR_FetchingFullCredential".GetLocalized(), isProgress: true);
		Dictionary<string, string> cookies = new Dictionary<string, string>
		{
			["stoken"] = stoken,
			["mid"] = mid,
			["stuid"] = aid,
			["ltuid_v2"] = aid,
			["account_id_v2"] = aid
		};
		OverseaPassportClient passportClient = App.GetService<OverseaPassportClient>();
		string value = await passportClient.GetLTokenBySTokenAsync(stoken, mid, aid);
		if (!string.IsNullOrEmpty(value))
		{
			cookies["ltoken_v2"] = value;
		}
		string value2 = await passportClient.GetCookieAccountInfoBySTokenAsync(stoken, mid, aid);
		if (!string.IsNullOrEmpty(value2))
		{
			cookies["cookie_token_v2"] = value2;
		}
		OnLoginSuccess(cookies, "os");
	}

	private async Task<Dictionary<string, string>?> ExchangeV2TokensAsync(string stoken, string mid, string aid, DeviceIdentity? device = null, CancellationToken token = default(CancellationToken))
	{
		if (string.IsNullOrWhiteSpace(aid))
		{
			UpdateStatus("登录失败: 响应缺少账号 ID");
			return null;
		}
		try
		{
			UpdateStatus("LoginQR_FetchingFullCredential".GetLocalized(), isProgress: true);
			Dictionary<string, string> finalCookies = new Dictionary<string, string>
			{
				["stoken"] = stoken,
				["mid"] = mid,
				["stuid"] = aid
			};
			PassportClient passportClient = App.GetService<PassportClient>();
			if ((object)device == null)
			{
				device = await App.GetService<AccountIdentityService>().GetDeviceAsync(token);
			}
			Dictionary<string, string> dictionary = await passportClient.ExchangeWebCookiesAsync(stoken, mid, aid, device, token);
			if (dictionary != null)
			{
				foreach (var (key, value) in dictionary)
				{
					finalCookies[key] = value;
				}
				return finalCookies;
			}
			string webTicket = await CreateWebQrCodeAsync(device, token);
			if (string.IsNullOrEmpty(webTicket))
			{
				UpdateStatus("LoginQR_CannotCreateAuthToken".GetLocalized());
				return null;
			}
			string authCookie = "stoken=" + stoken + "; mid=" + mid;
			if (!(await SimulateAppActionAsync("https://passport-api.mihoyo.com/account/ma-cn-passport/app/scanQRLogin", webTicket, authCookie, device, token)))
			{
				UpdateStatus("LoginQR_ScanRejected".GetLocalized());
				return null;
			}
			await Task.Delay(1000, token);
			if (!(await SimulateAppActionAsync("https://passport-api.mihoyo.com/account/ma-cn-passport/app/confirmQRLogin", webTicket, authCookie, device, token)))
			{
				UpdateStatus("LoginQR_RequestRejected".GetLocalized());
				return null;
			}
			Dictionary<string, string> v2Cookies = await GetWebQrStatusAndExtractCookiesAsync(webTicket, device, token);
			if (v2Cookies != null)
			{
				bool num = CopyPair("ltoken_v2", "ltuid_v2", "ltmid_v2") | CopyPair("ltoken", "ltuid");
				bool flag = CopyPair("cookie_token_v2", "account_id_v2", "account_mid_v2") | CopyPair("cookie_token", "account_id");
				if (num && flag)
				{
					return finalCookies;
				}
			}
			UpdateStatus("LoginQR_ExtractCookieFromHeadersFailed".GetLocalized());
			return null;
			bool CopyPair(string tokenName, string uidName, string? midName = null)
			{
				string valueOrDefault = v2Cookies.GetValueOrDefault(tokenName);
				if (string.IsNullOrEmpty(valueOrDefault) || v2Cookies.GetValueOrDefault(uidName) != aid)
				{
					return false;
				}
				finalCookies[tokenName] = valueOrDefault;
				finalCookies[uidName] = aid;
				if (midName != null)
				{
					finalCookies[midName] = mid;
				}
				return true;
			}
		}
		catch (OperationCanceledException) when (token.IsCancellationRequested)
		{
			return null;
		}
		catch (Exception ex2)
		{
			UpdateStatus(string.Format("LoginQR_CredentialExchangeException_Format".GetLocalized(), ex2.Message));
			return null;
		}
	}

	private async Task ProcessAndExchangeV2TokensAsync(JsonNode dataNode, LoginSession session, DeviceIdentity device)
	{
		string text = "";
		string text2 = dataNode["user_info"]?["mid"]?.GetValue<string>() ?? "";
		string aid = dataNode["user_info"]?["aid"]?.GetValue<string>() ?? "";
		if (dataNode["tokens"] is JsonArray source)
		{
			text = (source.FirstOrDefault(delegate(JsonNode item)
			{
				string text3 = item?["name"]?.GetValue<string>();
				return (text3 == "stoken" || text3 == "stoken_v2") ? true : false;
			}) ?? source.FirstOrDefault((JsonNode item) => item?["token_type"] is JsonValue jsonValue && jsonValue.TryGetValue<int>(out var value) && value == 1))?["token"]?.GetValue<string>() ?? "";
		}
		if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text2))
		{
			UpdateStatus("LoginQR_ExtractRetry".GetLocalized());
			return;
		}
		Dictionary<string, string> dictionary = await ExchangeV2TokensAsync(text, text2, aid, device, session.Cts.Token);
		if (dictionary != null && IsSessionActive(session))
		{
			OnLoginSuccess(dictionary, "cn");
		}
	}

	private async Task<string?> CreateWebQrCodeAsync(DeviceIdentity device, CancellationToken token)
	{
		string requestUri = "https://passport-api.mihoyo.com/account/ma-cn-passport/web/createQRLogin";
		string text = new JsonObject().ToJsonString(_jsonOptions);
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, requestUri);
		request.Content = new StringContent(text, Encoding.UTF8, "application/json");
		AddCommonHeaders(request, device, text, "", "2", "bll8iq97cem8", "2.90.1");
		try
		{
			using HttpResponseMessage response = await _httpClient.SendAsync(request, token);
			JsonNode jsonNode = JsonNode.Parse(await response.Content.ReadAsStringAsync(token));
			if (jsonNode != null && jsonNode["retcode"]?.GetValue<int>() == 0)
			{
				return jsonNode["data"]?["ticket"]?.GetValue<string>();
			}
		}
		catch (Exception) when (!token.IsCancellationRequested)
		{
		}
		return null;
	}

	private async Task<bool> SimulateAppActionAsync(string url, string ticket, string authCookie, DeviceIdentity device, CancellationToken token)
	{
		JsonArray value = new JsonArray { "4" };
		string text = new JsonObject
		{
			["ticket"] = ticket,
			["token_types"] = value
		}.ToJsonString(_jsonOptions);
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, url);
		request.Content = new StringContent(text, Encoding.UTF8, "application/json");
		AddCommonHeaders(request, device, text, "", "2", "bll8iq97cem8", "2.90.1", authCookie);
		try
		{
			using HttpResponseMessage response = await _httpClient.SendAsync(request, token);
			JsonNode? jsonNode = JsonNode.Parse(await response.Content.ReadAsStringAsync(token));
			return jsonNode != null && jsonNode["retcode"]?.GetValue<int>() == 0;
		}
		catch (Exception) when (!token.IsCancellationRequested)
		{
		}
		return false;
	}

	private async Task<Dictionary<string, string>?> GetWebQrStatusAndExtractCookiesAsync(string ticket, DeviceIdentity device, CancellationToken token)
	{
		string url = "https://passport-api.mihoyo.com/account/ma-cn-passport/web/queryQRLoginStatus";
		JsonObject jsonObject = new JsonObject { ["ticket"] = ticket };
		string bodyStr = jsonObject.ToJsonString(_jsonOptions);
		for (int i = 0; i < 3; i++)
		{
			using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, url);
			request.Content = new StringContent(bodyStr, Encoding.UTF8, "application/json");
			AddCommonHeaders(request, device, bodyStr, "", "2", "bll8iq97cem8", "2.90.1");
			try
			{
				using HttpResponseMessage response = await _httpClient.SendAsync(request, token);
				JsonNode jsonNode = JsonNode.Parse(await response.Content.ReadAsStringAsync(token));
				if (jsonNode != null && jsonNode["retcode"]?.GetValue<int>() == 0)
				{
					string text = jsonNode["data"]?["status"]?.GetValue<string>();
					if (text == "Confirmed" || text == "confirmed")
					{
						Dictionary<string, string> dictionary = new Dictionary<string, string>();
						if (response.Headers.TryGetValues("Set-Cookie", out IEnumerable<string> values))
						{
							foreach (string item in values)
							{
								string[] array = item.Split(';')[0].Split('=', 2);
								if (array.Length == 2)
								{
									dictionary[array[0].Trim()] = array[1].Trim();
								}
							}
						}
						return dictionary;
					}
				}
			}
			catch (Exception) when (!token.IsCancellationRequested)
			{
			}
			await Task.Delay(1000, token);
		}
		return null;
	}

	private async Task StartWebPassportLoginAsync()
	{
		_currentSession?.Cancel();
		UpdateStatus("LoginQR_LoadingPassportPage".GetLocalized(), isProgress: true);
		try
		{
			await PassportWebView.EnsureCoreWebView2Async();
			LocalWebPolicy.Attach(PassportWebView.CoreWebView2);
			PassportWebView.DefaultBackgroundColor = Colors.Transparent;
			PassportWebView.CoreWebView2.Settings.AreDevToolsEnabled = false;
			PassportWebView.CoreWebView2.ContextMenuRequested -= CoreWebView2_ContextMenuRequested;
			PassportWebView.CoreWebView2.ContextMenuRequested += CoreWebView2_ContextMenuRequested;
			PassportWebView.CoreWebView2.Stop();
			PassportWebView.CoreWebView2.CookieManager.DeleteAllCookies();
			try
			{
				await PassportWebView.CoreWebView2.Profile.ClearBrowsingDataAsync();
			}
			catch
			{
			}
			PassportWebView.CoreWebView2.Navigate("about:blank");
			PassportWebView.CoreWebView2.WebResourceResponseReceived -= CoreWebView2_WebResourceResponseReceived;
			PassportWebView.CoreWebView2.WebResourceResponseReceived += CoreWebView2_WebResourceResponseReceived;
			PassportWebView.CoreWebView2.NavigationCompleted -= CoreWebView2_NavigationCompleted;
			PassportWebView.CoreWebView2.NavigationCompleted += CoreWebView2_NavigationCompleted;
			long timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
			string url = ApiEndpoints.GetWebPassportLoginUrl(timestamp);
			await Task.Delay(100);
			PassportWebView.CoreWebView2.Navigate(url);
			UpdateStatus("LoginQR_CompleteWebLogin".GetLocalized(), isProgress: false, closeDialog: true);
		}
		catch (Exception ex)
		{
			UpdateStatus(string.Format("LoginQR_LoadPassportFailed_Format".GetLocalized(), ex.Message));
		}
	}

	private void CoreWebView2_ContextMenuRequested(object sender, CoreWebView2ContextMenuRequestedEventArgs e)
	{
		HashSet<string> hashSet = new HashSet<string> { "selectAll", "copy", "cut", "paste" };
		for (int num = e.MenuItems.Count - 1; num >= 0; num--)
		{
			if (!hashSet.Contains(e.MenuItems[num].Name))
			{
				e.MenuItems.RemoveAt(num);
			}
		}
	}

	private async void CoreWebView2_NavigationCompleted(object sender, CoreWebView2NavigationCompletedEventArgs e)
	{
		string javaScript = "\r\n        document.body.style.overflow = 'hidden';\r\n        document.documentElement.style.overflow = 'hidden';\r\n        document.body.style.width = '100vw';\r\n        document.body.style.height = '100vh';\r\n        document.body.style.margin = '0';\r\n        document.body.style.padding = '0';\r\n    ";
		await PassportWebView.CoreWebView2.ExecuteScriptAsync(javaScript);
	}

	private async void CoreWebView2_WebResourceResponseReceived(object sender, CoreWebView2WebResourceResponseReceivedEventArgs e)
	{
		try
		{
			string uri = e.Request.Uri;
			if ((!uri.Contains("/ma-cn-passport/web/loginByPassword") && !uri.Contains("/ma-cn-passport/web/loginByMobileCaptcha") && !uri.Contains("/ma-cn-passport/web/queryQRLoginStatus")) || e.Response.StatusCode != 200)
			{
				return;
			}
			IReadOnlyList<CoreWebView2Cookie> obj = await PassportWebView.CoreWebView2.CookieManager.GetCookiesAsync("https://mihoyo.com");
			Dictionary<string, string> cookieDict = new Dictionary<string, string>();
			foreach (CoreWebView2Cookie item in obj)
			{
				cookieDict[item.Name] = item.Value;
			}
			bool flag = cookieDict.ContainsKey("cookie_token") || cookieDict.ContainsKey("cookie_token_v2");
			bool flag2 = AccountCookieIdentity.GetUid(cookieDict) != null;
			if (flag && flag2)
			{
				try
				{
					PassportWebView.CoreWebView2.WebResourceResponseReceived -= CoreWebView2_WebResourceResponseReceived;
				}
				catch (ObjectDisposedException)
				{
				}
				if (base.DispatcherQueue.TryEnqueue(delegate
				{
					try
					{
						UpdateStatus("LoginQR_ExtractSuccess".GetLocalized(), isProgress: true);
						OnLoginSuccess(cookieDict, "cn");
					}
					catch (Exception ex3)
					{
						UpdateStatus(string.Format("LoginQR_ProcessFailed_Format".GetLocalized(), ex3.Message));
					}
				}))
				{
				}
			}
			else if (!flag)
			{
			}
		}
		catch (Exception)
		{
		}
	}

	public bool DidLoginSucceed()
	{
		return IsLoginSuccessful;
	}

	public LoginQrWindow()
	{
		HttpClientHandler handler = new HttpClientHandler
		{
			UseCookies = false
		};
		_httpClient = new HttpClient(handler);
		InitializeComponent();
		base.ExtendsContentIntoTitleBar = true;
		SetTitleBar(AppTitleBar);
		if (base.Content is FrameworkElement frameworkElement)
		{
			frameworkElement.Loaded += RootContent_Loaded;
		}
		base.Closed += LoginQrWindow_Closed;
	}

	private async void RootContent_Loaded(object sender, RoutedEventArgs e)
	{
		if (sender is FrameworkElement frameworkElement)
		{
			frameworkElement.Loaded -= RootContent_Loaded;
		}
		await StartLoginFlowAsync();
	}

	private void LoginQrWindow_Closed(object sender, WindowEventArgs args)
	{
		_loginTcs?.TrySetCanceled();
		_currentSession?.Cancel();
		_httpClient?.Dispose();
		if (PassportWebView != null && PassportWebView.CoreWebView2 != null)
		{
			PassportWebView.CoreWebView2.WebResourceResponseReceived -= CoreWebView2_WebResourceResponseReceived;
			PassportWebView.CoreWebView2.NavigationCompleted -= CoreWebView2_NavigationCompleted;
			PassportWebView.CoreWebView2.Stop();
			PassportWebView.Close();
		}
	}

	private async Task RestartLoginFlowAsync(bool isGameLogin = false)
	{
		_currentSession?.Cancel();
		LoginSession session = (_currentSession = new LoginSession
		{
			Type = (isGameLogin ? LoginType.GameQr : LoginType.AppQr),
			GameAppId = _gameAppId,
			GameDevice = Guid.NewGuid().ToString("N")
		});
		if (isGameLogin)
		{
			await StartGameLoginFlowAsync(session);
		}
		else
		{
			await StartAppLoginFlowAsync(session);
		}
	}

	private async Task StartLoginFlowAsync(bool isGameLogin = false)
	{
		LoginSession loginSession = _currentSession;
		if (loginSession == null)
		{
			loginSession = (_currentSession = new LoginSession
			{
				Type = (isGameLogin ? LoginType.GameQr : LoginType.AppQr),
				GameAppId = _gameAppId,
				GameDevice = Guid.NewGuid().ToString("N")
			});
		}
		if (isGameLogin)
		{
			await StartGameLoginFlowAsync(loginSession);
		}
		else if (LoginMethodComboBox.SelectedIndex == 0)
		{
			await StartAppLoginFlowAsync(loginSession);
		}
	}

	private void OnLoginSuccess(Dictionary<string, string> cookies, string serverType)
	{
		_isLoginCompleting = true;
		IsLoginSuccessful = true;
		_currentSession?.Cancel();
		UpdateStatus("", isProgress: false, closeDialog: true);
		TaskCompletionSource<(Dictionary<string, string>, string)> loginTcs = _loginTcs;
		if (loginTcs != null)
		{
			loginTcs.TrySetResult((cookies, serverType));
			base.DispatcherQueue.TryEnqueue(delegate
			{
				Close();
			});
		}
	}

	private void OnLoginFailed(Exception? ex = null)
	{
		TaskCompletionSource<(Dictionary<string, string>, string)> loginTcs = _loginTcs;
		if (loginTcs != null)
		{
			if (ex != null)
			{
				loginTcs.TrySetException(ex);
			}
			else
			{
				loginTcs.TrySetCanceled();
			}
			base.DispatcherQueue.TryEnqueue(delegate
			{
				Close();
			});
		}
	}

	public Task<(Dictionary<string, string> Cookies, string ServerType)> ShowAndWaitAsync()
	{
		_loginTcs?.TrySetCanceled();
		_loginTcs = new TaskCompletionSource<(Dictionary<string, string>, string)>();
		Activate();
		return _loginTcs.Task;
	}

	private void AddCommonHeaders(HttpRequestMessage request, DeviceIdentity device, string body, string query, string clientType, string appId, string sdkVersion, string cookie = "", string referer = "")
	{
		request.Headers.TryAddWithoutValidation("User-Agent", "Mozilla/5.0 miHoYoBBS/2.90.1 Capture/2.2.0");
		request.Headers.TryAddWithoutValidation("Accept", "*/*");
		request.Headers.TryAddWithoutValidation("Accept-Language", "zh-cn");
		if (!string.IsNullOrEmpty(cookie))
		{
			request.Headers.TryAddWithoutValidation("Cookie", cookie);
		}
		if (!string.IsNullOrEmpty(referer))
		{
			request.Headers.TryAddWithoutValidation("Referer", referer);
		}
		request.Headers.TryAddWithoutValidation("x-rpc-client_type", clientType);
		request.Headers.TryAddWithoutValidation("x-rpc-app_version", "2.90.1");
		MiHoYoHeaderFactory.ApplyDeviceIdentityHeaders(request, device, device.DeviceId);
		request.Headers.TryAddWithoutValidation("x-rpc-game_biz", "bbs_cn");
		request.Headers.TryAddWithoutValidation("x-rpc-app_id", appId);
		request.Headers.TryAddWithoutValidation("x-rpc-sdk_version", sdkVersion);
		request.Headers.TryAddWithoutValidation("x-rpc-account_version", "2.90.1");
		request.Headers.TryAddWithoutValidation("DS", GenerateDS(body, query));
	}

	private string GenerateDS(string body, string query)
	{
		long value = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
		string value2 = GenerateRandomString(6, "abcdefghijklmnopqrstuvwxyz0123456789");
		string value3 = (string.IsNullOrEmpty(body) ? "" : body);
		string value4 = (string.IsNullOrEmpty(query) ? "" : query);
		string input = $"salt={"dDIQHbKOdaPaLuvQKVzUzqdeCaxjtaPV"}&t={value}&r={value2}&b={value3}&q={value4}";
		string value5 = CreateMD5(input);
		return $"{value},{value2},{value5}";
	}

	private string GenerateRandomString(int length, string chars)
	{
		Random random = new Random();
		char[] array = new char[length];
		for (int i = 0; i < length; i++)
		{
			array[i] = chars[random.Next(chars.Length)];
		}
		return new string(array);
	}

	private string CreateMD5(string input)
	{
		using MD5 mD = MD5.Create();
		byte[] bytes = Encoding.UTF8.GetBytes(input);
		byte[] array = mD.ComputeHash(bytes);
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < array.Length; i++)
		{
			stringBuilder.Append(array[i].ToString("x2"));
		}
		return stringBuilder.ToString();
	}

	private Dictionary<string, string> ParseCookieString(string cookieString)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		string[] array = cookieString.Split(';', StringSplitOptions.RemoveEmptyEntries);
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i].Trim();
			int num = text.IndexOf('=');
			if (num > 0)
			{
				string text2 = text.Substring(0, num).Trim();
				string value = text.Substring(num + 1).Trim();
				if (!string.IsNullOrEmpty(text2) && !dictionary.ContainsKey(text2))
				{
					dictionary[text2] = value;
				}
			}
		}
		return dictionary;
	}

	private void UpdateStatus(string message, bool isProgress = false, bool closeDialog = false)
	{
		if (closeDialog && base.DispatcherQueue.HasThreadAccess)
		{
			CloseStatusDialog();
			return;
		}
		base.DispatcherQueue.TryEnqueue(async delegate
		{
			if (closeDialog)
			{
				CloseStatusDialog();
			}
			else
			{
				if (_statusDialog == null)
				{
					if (base.Content?.XamlRoot == null)
					{
						return;
					}
					_statusDialog = new ContentDialog
					{
						XamlRoot = base.Content.XamlRoot
					};
					_statusDialog.Closed += delegate
					{
						_isDialogOpen = false;
					};
				}
				StackPanel stackPanel = new StackPanel
				{
					Orientation = Orientation.Horizontal,
					Spacing = 16.0
				};
				if (isProgress)
				{
					stackPanel.Children.Add(new ProgressRing
					{
						IsActive = true,
						Width = 24.0,
						Height = 24.0
					});
				}
				stackPanel.Children.Add(new TextBlock
				{
					Text = message,
					VerticalAlignment = VerticalAlignment.Center,
					TextWrapping = TextWrapping.Wrap
				});
				_statusDialog.Content = stackPanel;
				_statusDialog.CloseButtonText = (isProgress ? "" : "OkBtn".GetLocalized());
				if (!_isDialogOpen)
				{
					_isDialogOpen = true;
					try
					{
						await _statusDialog.ShowAsync();
					}
					catch
					{
						_isDialogOpen = false;
					}
				}
			}
		});
	}

	private void CloseStatusDialog()
	{
		if (_isDialogOpen && _statusDialog != null)
		{
			_statusDialog.Hide();
			_isDialogOpen = false;
		}
	}

	private void RenderQrCode(string url)
	{
		base.DispatcherQueue.TryEnqueue(delegate
		{
			using QRCodeGenerator qRCodeGenerator = new QRCodeGenerator();
			using MemoryStream memoryStream = new MemoryStream(new PngByteQRCode(qRCodeGenerator.CreateQrCode(url, QRCodeGenerator.ECCLevel.L)).GetGraphic(10));
			BitmapImage bitmapImage = new BitmapImage();
			memoryStream.Position = 0L;
			bitmapImage.SetSource(memoryStream.AsRandomAccessStream());
			QrCodeImage.Opacity = 0.0;
			QrCodeImage.Source = bitmapImage;
			QrCodeFadeInStoryboard.Begin();
		});
	}

	private bool IsSessionActive(LoginSession session)
	{
		if (_currentSession == session)
		{
			return !session.Cts.IsCancellationRequested;
		}
		return false;
	}

	private bool IsQrAutoRefreshDue(LoginSession session)
	{
		if (session.QrCreatedAt != default(DateTimeOffset))
		{
			return DateTimeOffset.UtcNow - session.QrCreatedAt >= QrAutoRefreshInterval;
		}
		return false;
	}

	private void SetQrHint(string resourceKey)
	{
		base.DispatcherQueue.TryEnqueue(delegate
		{
			if (!(QrRefreshHintTextBlock == null))
			{
				QrRefreshHintTextBlock.Text = resourceKey.GetLocalized();
			}
		});
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Windows/LoginQrWindow.xaml");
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
			target.As<Grid>().PreviewKeyDown += RootGrid_PreviewKeyDown;
			break;
		case 3:
			QrCodeFadeInStoryboard = target.As<Storyboard>();
			break;
		case 4:
			AppTitleBar = target.As<Grid>();
			break;
		case 5:
			ServerComboBox = target.As<ComboBox>();
			ServerComboBox.SelectionChanged += ServerComboBox_SelectionChanged;
			break;
		case 6:
			CnLoginPanel = target.As<StackPanel>();
			break;
		case 7:
			OsLoginPanel = target.As<StackPanel>();
			break;
		case 8:
			ManualCookieButton = target.As<Button>();
			ManualCookieButton.Click += ManualCookieButton_Click;
			break;
		case 9:
			ClearCacheButton = target.As<Button>();
			ClearCacheButton.Click += ClearCacheButton_Click;
			break;
		case 10:
			OverseaPasswordButton = target.As<Button>();
			OverseaPasswordButton.Click += OverseaPasswordButton_Click;
			break;
		case 11:
			target.As<Button>().Click += ThirdPartyLoginButton_Click;
			break;
		case 12:
			target.As<Button>().Click += ThirdPartyLoginButton_Click;
			break;
		case 13:
			target.As<Button>().Click += ThirdPartyLoginButton_Click;
			break;
		case 14:
			target.As<Button>().Click += ThirdPartyLoginButton_Click;
			break;
		case 15:
			LoginMethodComboBox = target.As<ComboBox>();
			LoginMethodComboBox.SelectionChanged += LoginMethodComboBox_SelectionChanged;
			break;
		case 16:
			GameLoginPanel = target.As<StackPanel>();
			break;
		case 17:
			QrCodeContainer = target.As<StackPanel>();
			break;
		case 18:
			PassportWebViewBorder = target.As<Grid>();
			break;
		case 19:
			WebLoginWarningTextBlock = target.As<TextBlock>();
			break;
		case 20:
			PassportWebView = target.As<WebView2>();
			break;
		case 21:
			QrRefreshHintTextBlock = target.As<TextBlock>();
			break;
		case 22:
			RefreshButton = target.As<Button>();
			RefreshButton.Click += RefreshButton_Click;
			break;
		case 23:
			QrCodeImage = target.As<Image>();
			break;
		case 24:
			GameAppIdTextBox = target.As<TextBox>();
			break;
		case 25:
			target.As<Button>().Click += GameLoginButton_Click;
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
