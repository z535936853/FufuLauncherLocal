using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using FufuLauncher.Models.MiHoYo.Identity;
using FufuLauncher.Models.MiHoYo.Passport;
using FufuLauncher.Services.MiHoYo.Networking;
using FufuLauncher.Services.MiHoYo.Transport;
using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Microsoft.Web.WebView2.Core;
using Windows.Graphics;

namespace FufuLauncher.Services;

public sealed class GeetestService
{
	private sealed class GeetestWebResponse
	{
		[JsonPropertyName("geetest_challenge")]
		public string Challenge { get; set; }

		[JsonPropertyName("geetest_validate")]
		public string Validate { get; set; }

		[JsonPropertyName("geetest_seccode")]
		public string Seccode { get; set; }
	}

	private const string CreateVerificationUrl = "https://api-takumi-record.mihoyo.com/game_record/app/card/wapi/createVerification?is_high=true";

	private const string VerifyVerificationUrl = "https://api-takumi-record.mihoyo.com/game_record/app/card/wapi/verifyVerification";

	private const string DailyNoteChallengePath = "/game_record/app/genshin/api/dailyNote";

	private static readonly HttpClient _httpClient = new HttpClient
	{
		Timeout = TimeSpan.FromSeconds(15.0)
	};

	public async Task<string> TryVerifyForDailyNoteAsync(AccountContext ctx, string? challengePath = null)
	{
		string path = (string.IsNullOrWhiteSpace(challengePath) ? "/game_record/app/genshin/api/dailyNote" : challengePath);
		bool showNotice = await ReadCaptchaNoticeSettingAsync();
		string json = await CallCreateVerificationAsync(ctx, path);
		string text = null;
		string text2 = null;
		using (JsonDocument jsonDocument = JsonDocument.Parse(json))
		{
			if ((jsonDocument.RootElement.TryGetProperty("retcode", out var value) ? ((byte)value.GetInt32() != 0) : true) || !jsonDocument.RootElement.TryGetProperty("data", out var value2))
			{
				return null;
			}
			text = (value2.TryGetProperty("gt", out var value3) ? value3.GetString() : null);
			text2 = (value2.TryGetProperty("challenge", out var value4) ? value4.GetString() : null);
		}
		if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text2))
		{
			return null;
		}
		GeetestResult geetestResult = await ShowGeetestWebViewAsync(text, text2, isOversea: false, null, showNotice);
		if (geetestResult == null || string.IsNullOrEmpty(geetestResult.Validate))
		{
			return null;
		}
		using JsonDocument jsonDocument2 = JsonDocument.Parse(await CallVerifyVerificationAsync(ctx, geetestResult.Challenge, geetestResult.Validate, path));
		if ((jsonDocument2.RootElement.TryGetProperty("retcode", out var value5) ? ((byte)value5.GetInt32() != 0) : true) || !jsonDocument2.RootElement.TryGetProperty("data", out var value6))
		{
			return null;
		}
		JsonElement value7;
		return value6.TryGetProperty("challenge", out value7) ? value7.GetString() : null;
	}

	private static async Task<bool> ReadCaptchaNoticeSettingAsync()
	{
		try
		{
			object obj = await App.GetService<ILocalSettingsService>().ReadSettingAsync("IsCaptchaNoticeEnabled");
			return obj == null || Convert.ToBoolean(obj);
		}
		catch (Exception)
		{
			return true;
		}
	}

	private async Task<string> CallCreateVerificationAsync(AccountContext ctx, string challengePath)
	{
		string value = BbsRequestBuilder.BuildCookieString(ctx.Cookies, BbsRequestBuilder.CookieMode.CnWeb);
		string value2 = MiHoYoHeaderFactory.CalculateDs2("xV8v4Qu54lUKrEYFZkJhB8cuOh9Asafs", "is_high=true");
		using HttpRequestMessage req = new HttpRequestMessage(HttpMethod.Get, "https://api-takumi-record.mihoyo.com/game_record/app/card/wapi/createVerification?is_high=true");
		req.Headers.Add("Cookie", value);
		req.Headers.Add("x-rpc-app_version", "2.112.0");
		req.Headers.Add("x-rpc-client_type", "5");
		req.Headers.Add("x-rpc-device_id", ctx.Device.BbsDeviceId);
		req.Headers.Add("x-rpc-device_fp", ctx.Device.DeviceFp);
		req.Headers.Add("x-rpc-device_name", Uri.EscapeDataString(ctx.Device.DeviceName));
		req.Headers.Add("x-rpc-sys_version", ctx.Device.SysVersion);
		req.Headers.Add("x-rpc-challenge_game", "2");
		req.Headers.Add("x-rpc-challenge_path", challengePath);
		req.Headers.Add("DS", value2);
		req.Headers.Add("Referer", "https://webstatic.mihoyo.com");
		req.Headers.UserAgent.ParseAdd(ctx.UserAgent.Mobile);
		using HttpResponseMessage resp = await _httpClient.SendAsync(req);
		return await resp.Content.ReadAsStringAsync();
	}

	private async Task<string> CallVerifyVerificationAsync(AccountContext ctx, string challenge, string validate, string challengePath)
	{
		string value = BbsRequestBuilder.BuildCookieString(ctx.Cookies, BbsRequestBuilder.CookieMode.CnWeb);
		string text = JsonSerializer.Serialize(new GeetestWebResponse
		{
			Challenge = challenge,
			Validate = validate,
			Seccode = validate + "|jordan"
		});
		string value2 = MiHoYoHeaderFactory.CalculateDs2("xV8v4Qu54lUKrEYFZkJhB8cuOh9Asafs", "", text);
		using HttpRequestMessage req = new HttpRequestMessage(HttpMethod.Post, "https://api-takumi-record.mihoyo.com/game_record/app/card/wapi/verifyVerification");
		req.Content = new StringContent(text, Encoding.UTF8, "application/json");
		req.Headers.Add("Cookie", value);
		req.Headers.Add("x-rpc-app_version", "2.112.0");
		req.Headers.Add("x-rpc-client_type", "5");
		req.Headers.Add("x-rpc-device_id", ctx.Device.BbsDeviceId);
		req.Headers.Add("x-rpc-device_fp", ctx.Device.DeviceFp);
		req.Headers.Add("x-rpc-device_name", Uri.EscapeDataString(ctx.Device.DeviceName));
		req.Headers.Add("x-rpc-sys_version", ctx.Device.SysVersion);
		req.Headers.Add("x-rpc-challenge_game", "2");
		req.Headers.Add("x-rpc-challenge_path", challengePath);
		req.Headers.Add("DS", value2);
		req.Headers.Add("Referer", "https://webstatic.mihoyo.com");
		req.Headers.UserAgent.ParseAdd(ctx.UserAgent.Mobile);
		using HttpResponseMessage resp = await _httpClient.SendAsync(req);
		return await resp.Content.ReadAsStringAsync();
	}

	private static async Task<GeetestResult> ShowGeetestWebViewAsync(string gt, string challenge, bool isOversea, string? apiServerOverride = null, bool showNotice = false)
	{
		string apiServer = apiServerOverride ?? (isOversea ? "api-na.geetest.com" : "api.geetest.com");
		TaskCompletionSource<GeetestResult> tcs = new TaskCompletionSource<GeetestResult>();
		if (App.MainWindow == null)
		{
			tcs.TrySetResult(null);
			return await tcs.Task;
		}
		App.MainWindow.DispatcherQueue.TryEnqueue(async delegate
		{
			try
			{
				Window geetestWindow = new Window();
				geetestWindow.SystemBackdrop = new MicaBackdrop();
				geetestWindow.Title = "Geetest_CaptchaTitle".GetLocalized();
				Grid grid = new Grid
				{
					Background = new SolidColorBrush(Colors.Transparent)
				};
				grid.RowDefinitions.Add(new RowDefinition
				{
					Height = new GridLength(32.0)
				});
				grid.RowDefinitions.Add(new RowDefinition
				{
					Height = new GridLength(1.0, GridUnitType.Star)
				});
				Grid grid2 = new Grid
				{
					Height = 32.0
				};
				grid2.ColumnDefinitions.Add(new ColumnDefinition
				{
					Width = GridLength.Auto
				});
				grid2.ColumnDefinitions.Add(new ColumnDefinition
				{
					Width = new GridLength(1.0, GridUnitType.Star)
				});
				Image image = new Image
				{
					Source = new BitmapImage(new Uri("ms-appx:///Assets/WindowIcon.ico")),
					Height = 16.0,
					Width = 16.0,
					Margin = new Thickness(16.0, 0.0, 12.0, 0.0)
				};
				Grid.SetColumn(image, 0);
				grid2.Children.Add(image);
				TextBlock textBlock = new TextBlock
				{
					Text = "Geetest_CaptchaTitle".GetLocalized(),
					VerticalAlignment = VerticalAlignment.Center,
					Style = (Style)Application.Current.Resources["CaptionTextBlockStyle"]
				};
				Grid.SetColumn(textBlock, 1);
				grid2.Children.Add(textBlock);
				Grid.SetRow(grid2, 0);
				grid.Children.Add(grid2);
				WebView2 webView = new WebView2
				{
					HorizontalAlignment = HorizontalAlignment.Stretch,
					VerticalAlignment = VerticalAlignment.Stretch
				};
				Grid.SetRow(webView, 1);
				grid.Children.Add(webView);
				geetestWindow.Content = grid;
				AppWindow appWindow = geetestWindow.AppWindow;
				if (appWindow != null)
				{
					appWindow.TitleBar.ExtendsContentIntoTitleBar = true;
					appWindow.TitleBar.ButtonBackgroundColor = Colors.Transparent;
					appWindow.TitleBar.ButtonInactiveBackgroundColor = Colors.Transparent;
					appWindow.Resize(new SizeInt32(1270, 720));
					AppWindow appWindow2 = App.MainWindow.AppWindow;
					if (appWindow2 != null)
					{
						PointInt32 position = appWindow2.Position;
						SizeInt32 size = appWindow2.Size;
						appWindow.Move(new PointInt32(position.X + (size.Width - 400) / 2, position.Y + (size.Height - 450) / 2));
					}
				}
				geetestWindow.SetTitleBar(grid2);
				await webView.EnsureCoreWebView2Async();
				LocalWebPolicy.Attach(webView.CoreWebView2);
				webView.CoreWebView2.Settings.AreDefaultContextMenusEnabled = false;
				webView.CoreWebView2.Settings.IsStatusBarEnabled = false;
				webView.CoreWebView2.WebMessageReceived += delegate(CoreWebView2 s, CoreWebView2WebMessageReceivedEventArgs e)
				{
					try
					{
						GeetestResult result = JsonSerializer.Deserialize<GeetestResult>(e.WebMessageAsJson);
						tcs.TrySetResult(result);
						geetestWindow.Close();
					}
					catch
					{
						tcs.TrySetResult(null);
					}
				};
				geetestWindow.Closed += delegate
				{
					tcs.TrySetResult(null);
				};
				string geetestHtml = GetGeetestHtml(gt, challenge, apiServer, showNotice);
				webView.NavigateToString(geetestHtml);
				geetestWindow.Activate();
				try
				{
					geetestWindow.AppWindow.MoveInZOrderAtTop();
				}
				catch (Exception)
				{
				}
			}
			catch (Exception)
			{
				tcs.TrySetResult(null);
			}
		});
		return await tcs.Task;
	}

	private static string GetGeetestHtml(string gt, string challenge, string apiServer, bool showNotice)
	{
		string localized = "Geetest_CaptchaTitle".GetLocalized();
		string value = string.Empty;
		string value2 = string.Empty;
		if (showNotice)
		{
			value = "    .captcha-notice, .captcha-notice * {\r\n        pointer-events: none;\r\n        user-select: none;\r\n        -webkit-user-select: none;\r\n    }\r\n    .captcha-notice {\r\n        position: fixed;\r\n        inset: 0;\r\n        z-index: -1;\r\n        overflow: hidden;\r\n        display: flex;\r\n        align-items: center;\r\n        justify-content: center;\r\n    }\r\n    .captcha-notice .notice-watermark {\r\n        font-size: clamp(44px, 7.5vw, 118px);\r\n        font-weight: 900;\r\n        letter-spacing: .06em;\r\n        white-space: nowrap;\r\n        color: transparent;\r\n        -webkit-text-stroke: 2px rgba(128, 128, 128, .35);\r\n    }\r\n    .captcha-notice .notice-card {\r\n        position: fixed;\r\n        top: 16px;\r\n        left: 50%;\r\n        transform: translateX(-50%);\r\n        width: min(1080px, 94vw);\r\n        padding: 12px 26px 14px;\r\n        border: 1px solid rgba(150, 150, 150, .55);\r\n        border-radius: 14px;\r\n        background: rgba(28, 28, 30, .82);\r\n        text-align: center;\r\n        color: #ffffff;\r\n    }\r\n    .captcha-notice .notice-card-title {\r\n        font-size: clamp(20px, 1.9vw, 30px);\r\n        font-weight: 800;\r\n        letter-spacing: .02em;\r\n        color: #ffffff;\r\n        margin-bottom: 6px;\r\n    }\r\n    .captcha-notice .notice-card-line {\r\n        font-size: clamp(14px, 1.15vw, 19px);\r\n        line-height: 1.6;\r\n        color: rgba(255, 255, 255, .88);\r\n    }";
			string localized2 = "CaptchaNoticeWatermark".GetLocalized();
			string localized3 = "CaptchaNoticeTitle".GetLocalized();
			string localized4 = "CaptchaNoticeLine1".GetLocalized();
			string localized5 = "CaptchaNoticeLine2".GetLocalized();
			value2 = $"    <div class=\"captcha-notice\">\r\n        <div class=\"notice-watermark\">{localized2}</div>\r\n        <div class=\"notice-card\">\r\n            <div class=\"notice-card-title\">{localized3}</div>\r\n            <div class=\"notice-card-line\">{localized4}</div>\r\n            <div class=\"notice-card-line\">{localized5}</div>\r\n        </div>\r\n    </div>";
		}
		return $"<html>\r\n    <head>\r\n        <meta charset=\"utf-8\"/>\r\n        <title>{localized}</title>\r\n        <style>\r\n            * {{ margin:0; padding:0; box-sizing:border-box; }}\r\n            body {{\r\n                background: transparent;\r\n                display: flex;\r\n                align-items: center;\r\n                justify-content: center;\r\n                height: 100vh;\r\n                overflow: hidden;\r\n                font-family: 'Segoe UI', 'Microsoft YaHei UI', sans-serif;\r\n            }}\r\n            #geetest-div {{ }}\r\n{value}\r\n        </style>\r\n    </head>\r\n    <body>\r\n{value2}\r\n        <div id=\"geetest-div\"></div>\r\n    </body>\r\n    <script src=\"{"https://static.geetest.com/static/js/gt.0.5.2.js"}\"></script>\r\n    <script>\r\n        initGeetest(\r\n            {{\r\n                protocol: \"https://\",\r\n                gt: \"{gt}\",\r\n                challenge: \"{challenge}\",\r\n                new_captcha: true,\r\n                product: 'bind',\r\n                api_server: '{apiServer}'\r\n            }},\r\n            function (captchaObj) {{\r\n                captchaObj.onReady(function () {{\r\n                    captchaObj.verify();\r\n                }});\r\n                captchaObj.onSuccess(function () {{\r\n                    var result = captchaObj.getValidate();\r\n                    chrome.webview.postMessage(result);\r\n                }});\r\n                captchaObj.onError(function () {{\r\n                    chrome.webview.postMessage('{{\"geetest_error\":1}}');\r\n                }});\r\n            }}\r\n        );\r\n    </script>\r\n</html>";
	}

	public async Task<bool> TryVerifyAigisSessionAsync(IAigisProvider provider, string? rawSession, bool isOversea)
	{
		if (string.IsNullOrEmpty(rawSession))
		{
			return false;
		}
		AigisSession session = Deserialize<AigisSession>(rawSession);
		if (session == null || string.IsNullOrEmpty(session.SessionId))
		{
			return false;
		}
		GeetestVerification verification = session.Data.ValueKind switch
		{
			JsonValueKind.String => Deserialize<GeetestVerification>(session.Data.GetString() ?? string.Empty), 
			JsonValueKind.Object => DeserializeElement<GeetestVerification>(session.Data), 
			_ => null, 
		};
		if (verification == null || string.IsNullOrEmpty(verification.Gt) || string.IsNullOrEmpty(verification.Challenge))
		{
			return false;
		}
		GeetestResult geetestResult = await ShowGeetestWebViewAsync(verification.Gt, verification.Challenge, isOversea);
		if (isOversea && (geetestResult == null || (geetestResult.Error == 1 && string.IsNullOrEmpty(geetestResult.Validate))))
		{
			geetestResult = await ShowGeetestWebViewAsync(verification.Gt, verification.Challenge, isOversea, "api.geetest.com");
		}
		if (geetestResult == null || string.IsNullOrEmpty(geetestResult.Validate))
		{
			return false;
		}
		GeetestWebResponse value = new GeetestWebResponse
		{
			Challenge = geetestResult.Challenge,
			Validate = geetestResult.Validate,
			Seccode = (string.IsNullOrEmpty(geetestResult.Seccode) ? (geetestResult.Validate + "|jordan") : geetestResult.Seccode)
		};
		provider.Aigis = session.SessionId + ";" + Convert.ToBase64String(JsonSerializer.SerializeToUtf8Bytes(value));
		return true;
	}

	private static string Truncate(string value, int maxLength)
	{
		if (value.Length > maxLength)
		{
			return value.Substring(0, maxLength);
		}
		return value;
	}

	private static T? Deserialize<T>(string json)
	{
		try
		{
			return JsonSerializer.Deserialize<T>(json);
		}
		catch (JsonException)
		{
			return default(T);
		}
	}

	private static T? DeserializeElement<T>(JsonElement element)
	{
		try
		{
			return element.Deserialize<T>();
		}
		catch (JsonException)
		{
			return default(T);
		}
	}
}
