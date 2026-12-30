using System;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Helpers;
using FufuLauncher.Models.Miyoushe;
using FufuLauncher.Services.Miyoushe;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.Web.WebView2.Core;
using WinUIEx;

namespace FufuLauncher.Views;

internal sealed class MiyousheVerificationWindow : Window
{
	private const string DocumentSource = "about:blank";

	private readonly WebView2 _web = new WebView2();

	private readonly TaskCompletionSource<JsonElement?> _result = new TaskCompletionSource<JsonElement?>(TaskCreationOptions.RunContinuationsAsynchronously);

	private readonly JsonElement _parameters;

	private readonly string? _session;

	private readonly string _nonce = Guid.NewGuid().ToString("N");

	private readonly CancellationToken _cancellation;

	private CancellationTokenRegistration _registration;

	private MiyousheVerificationWindow(JsonElement parameters, string? session, CancellationToken ct)
	{
		_parameters = parameters;
		_session = session;
		_cancellation = ct;
		base.Title = "Miyoushe_Verify".GetLocalized();
		base.SystemBackdrop = new MicaBackdrop();
		Grid grid = new Grid
		{
			RowDefinitions = 
			{
				new RowDefinition
				{
					Height = GridLength.Auto
				},
				new RowDefinition
				{
					Height = new GridLength(1.0, GridUnitType.Star)
				}
			}
		};
		TextBlock item = new TextBlock
		{
			Text = "Miyoushe_VerifyHint".GetLocalized(),
			TextWrapping = TextWrapping.Wrap,
			Margin = new Thickness(20.0, 16.0, 20.0, 12.0)
		};
		grid.Children.Add(item);
		Grid.SetRow(_web, 1);
		grid.Children.Add(_web);
		base.Content = grid;
		WindowManagerHelper.ResizeWithDpi(base.AppWindow, this, 480, 550);
		WindowManagerHelper.CenterWindowOnScreen(base.AppWindow, 480.0, 550.0);
		_web.Loaded += OnLoaded;
		base.Closed += delegate
		{
			_registration.Dispose();
			_result.TrySetResult(null);
			_web.Close();
		};
	}

	public static async Task<JsonElement?> ShowAsync(JsonElement parameters, string? session, CancellationToken ct)
	{
		ct.ThrowIfCancellationRequested();
		MiyousheVerificationWindow window = new MiyousheVerificationWindow(parameters.Clone(), session, ct);
		window.Activate();
		window._registration = ct.Register(delegate
		{
			window.DispatcherQueue.TryEnqueue(delegate
			{
				window.Close();
			});
		});
		return await window._result.Task;
	}

	internal static Task<JsonElement?> ShowOnMainThreadAsync(JsonElement parameters, string? session)
	{
		TaskCompletionSource<JsonElement?> completion = new TaskCompletionSource<JsonElement?>(TaskCreationOptions.RunContinuationsAsynchronously);
		WindowEx mainWindow = App.MainWindow;
		if ((object)mainWindow == null || !mainWindow.DispatcherQueue.TryEnqueue(async delegate
		{
			try
			{
				TaskCompletionSource<JsonElement?> taskCompletionSource = completion;
				taskCompletionSource.TrySetResult(await ShowAsync(parameters, session, CancellationToken.None));
			}
			catch (Exception exception)
			{
				completion.TrySetException(exception);
			}
		}))
		{
			completion.TrySetException(new InvalidOperationException("Miyoushe_VerifyLoadError".GetLocalized()));
		}
		return completion.Task;
	}

	private async void OnLoaded(object sender, RoutedEventArgs args)
	{
		_web.Loaded -= OnLoaded;
		try
		{
			await _web.EnsureCoreWebView2Async();
			LocalWebPolicy.Attach(_web.CoreWebView2);
			if (_cancellation.IsCancellationRequested)
			{
				return;
			}
			CoreWebView2 core = _web.CoreWebView2;
			core.Settings.AreHostObjectsAllowed = false;
			core.Settings.AreDevToolsEnabled = false;
			core.Settings.AreDefaultContextMenusEnabled = false;
			core.Settings.AreDefaultScriptDialogsEnabled = false;
			core.NewWindowRequested += delegate(CoreWebView2 _, CoreWebView2NewWindowRequestedEventArgs e)
			{
				e.Handled = true;
			};
			core.PermissionRequested += delegate(CoreWebView2 _, CoreWebView2PermissionRequestedEventArgs e)
			{
				e.State = CoreWebView2PermissionState.Deny;
			};
			bool useV4 = _parameters.Flag("use_v4") || _parameters.Text("challenge").Length == 0;
			string text = CreateDocument(useV4);
			string documentUri = CommunityContent.ToDocumentUri(text);
			bool documentStarted = false;
			core.NavigationStarting += delegate(CoreWebView2 _, CoreWebView2NavigationStartingEventArgs e)
			{
				if (!documentStarted && (e.Uri == documentUri || e.Uri == "about:blank"))
				{
					documentStarted = true;
				}
				else
				{
					e.Cancel = true;
				}
			};
			core.WebMessageReceived += delegate(CoreWebView2 _, CoreWebView2WebMessageReceivedEventArgs e)
			{
				if (!documentStarted || e.Source != "about:blank" || core.Source != "about:blank")
				{
					return;
				}
				try
				{
					using JsonDocument jsonDocument = JsonDocument.Parse(e.WebMessageAsJson);
					if (jsonDocument.RootElement.Text("nonce") != _nonce)
					{
						return;
					}
					JsonElement element = jsonDocument.RootElement.Get("result");
					bool num;
					if (element.ValueKind == JsonValueKind.Object)
					{
						if (!useV4)
						{
							if (element.Text("geetest_challenge").Length > 0 && element.Text("geetest_validate").Length > 0)
							{
								num = element.Text("geetest_seccode").Length > 0;
								goto IL_010f;
							}
						}
						else if (element.Text("captcha_id").Length > 0 && element.Text("lot_number").Length > 0)
						{
							num = element.Text("pass_token").Length > 0;
							goto IL_010f;
						}
					}
					goto IL_013c;
					IL_013c:
					FailVerification("Miyoushe_VerifyResultError");
					return;
					IL_010f:
					if (num)
					{
						if (_result.TrySetResult(element.Clone()))
						{
							Close();
						}
						return;
					}
					goto IL_013c;
				}
				catch (JsonException)
				{
				}
			};
			core.NavigateToString(text);
		}
		catch (Exception)
		{
			FailVerification("Miyoushe_VerifyLoadError");
		}
	}

	private string CreateDocument(bool useV4)
	{
		string value = (useV4 ? JsonSerializer.Serialize(new
		{
			captchaId = _parameters.Text("gt"),
			riskType = _parameters.Text("risk_type"),
			product = "popup",
			nextWidth = "300px",
			lang = "zho",
			userInfo = JsonSerializer.Serialize(new
			{
				session_id = _session
			}),
			https = true,
			protocol = "https"
		}) : JsonSerializer.Serialize(new
		{
			gt = _parameters.Text("gt"),
			challenge = _parameters.Text("challenge"),
			offline = false,
			new_captcha = true,
			product = "embed",
			width = "300px",
			https = true
		}));
		return $"<!doctype html><html><head><meta charset=\"utf-8\"><meta name=\"referrer\" content=\"no-referrer\">\r\n<style>body{{margin:0;padding:24px;background:#f7f7f7;color:#333;font:14px 'Segoe UI','Microsoft YaHei UI',sans-serif;text-align:center}}#captcha{{display:flex;justify-content:center}}#error{{margin:20px;color:#a13030}}</style></head>\r\n<body><div id=\"captcha\"></div><p id=\"error\"></p><script>\r\nconst nonce = {JsonSerializer.Serialize(_nonce)};\r\nconst fail = () => document.getElementById('error').textContent = {JsonSerializer.Serialize("Miyoushe_VerifyLoadError".GetLocalized())};\r\nconst sdk = document.createElement('script');\r\nsdk.src = '{(useV4 ? "https://static.geetest.com/v4/gt4.js" : "https://static.geetest.com/static/js/gt.0.4.9.js")}';\r\nsdk.onerror = fail;\r\nsdk.onload = () => {{\r\n    try {{\r\n        {(useV4 ? "initGeetest4" : "initGeetest")}({value}, captcha => {{\r\n            let completed = false;\r\n            captcha.appendTo('#captcha');\r\n            captcha.onError(fail);\r\n            // The SDK can dismiss its widget before reporting success. The window owns cancellation.\r\n            captcha.onSuccess(() => {{\r\n                if (completed) return;\r\n                completed = true;\r\n                let result = null;\r\n                try {{ result = captcha.getValidate(); }} catch {{}}\r\n                window.chrome.webview.postMessage({{nonce, result}});\r\n            }});\r\n        }});\r\n    }} catch {{ fail(); }}\r\n}};\r\ndocument.head.appendChild(sdk);\r\nsetTimeout(() => {{ if (!document.querySelector('#captcha').children.length) fail(); }}, 25000);\r\n</script></body></html>";
	}

	private void FailVerification(string resourceKey)
	{
		if (_result.TrySetException(new InvalidOperationException(resourceKey.GetLocalized())))
		{
			Close();
		}
	}
}
