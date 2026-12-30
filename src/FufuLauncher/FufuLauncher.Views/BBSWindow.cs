using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Web;
using FufuLauncher.Models.MiHoYo.Identity;
using FufuLauncher.Services;
using FufuLauncher.Services.Device;
using FufuLauncher.Services.MiHoYo.Fingerprint;
using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media.Imaging;
using Microsoft.Web.WebView2.Core;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using Windows.ApplicationModel.DataTransfer;
using Windows.Foundation;
using Windows.Graphics;
using Windows.Storage.Pickers;
using Windows.Storage.Streams;
using Windows.System;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
public sealed class BBSWindow : Window, IComponentConnector
{
	private class JsParam
	{
		[JsonPropertyName("method")]
		public string Method { get; set; } = "";

		[JsonPropertyName("payload")]
		public JsonNode? Payload { get; set; }

		[JsonPropertyName("callback")]
		public string? Callback { get; set; }
	}

	private class JsResult
	{
		[JsonPropertyName("retcode")]
		public int Code { get; set; }

		[JsonPropertyName("message")]
		public string Message { get; set; } = "";

		[JsonPropertyName("data")]
		public Dictionary<string, object> Data { get; set; } = new Dictionary<string, object>();
	}

	private class ClientConfig
	{
		public string ClientType { get; set; }

		public string AppVersion { get; set; }

		public string Salt { get; set; }

		public string UserAgent { get; set; }

		public bool UseDS2 { get; set; }
	}

	public class AppConfig
	{
		public AccountConfig Account { get; set; }
	}

	public class AccountConfig
	{
		public string Cookie { get; set; }
	}

	private Dictionary<string, string> cookieDic = new Dictionary<string, string>();

	private string _activeDeviceFp = string.Empty;

	private const string CNVersion = "2.109.0";

	private const string CNK2 = "lX8m5VO5at5JG7hR8hzqFwzyL5aB1tYo";

	private const string CNLK2 = "yBh10ikxtLPoIhgwgPZSv5dmfaOTSJ6a";

	private const string CNX4 = "xV8v4Qu54lUKrEYFZkJhB8cuOh9Asafs";

	private const string CNX6 = "t0qEgfub6cvueAPgR5m9aQWWVciEer7v";

	private const string ToolVersion = "v6.6.1-gr-cn";

	private const string Page = "v6.6.1-gr-cn_#/ys";

	private readonly Dictionary<string, ClientConfig> _clientConfigs = new Dictionary<string, ClientConfig>
	{
		["2"] = new ClientConfig
		{
			ClientType = "2",
			AppVersion = "2.109.0",
			Salt = "yBh10ikxtLPoIhgwgPZSv5dmfaOTSJ6a",
			UserAgent = "",
			UseDS2 = false
		},
		["5"] = new ClientConfig
		{
			ClientType = "5",
			AppVersion = "2.109.0",
			Salt = "xV8v4Qu54lUKrEYFZkJhB8cuOh9Asafs",
			UserAgent = "",
			UseDS2 = true
		}
	};

	private static readonly (string prefix, string clientType)[] ApiRouteMap = new(string, string)[5]
	{
		("/game_record/app/genshin/api/", "5"),
		("/record/", "5"),
		("/game_record/", "5"),
		("/event/", "2"),
		("/community/", "2")
	};

	private ClientConfig _currentConfig;

	private byte[] _screenshotBytes;

	private const string DefaultUrl = "https://webstatic.mihoyo.com/app/community-game-records/index.html?bbs_presentation_style=fullscreen&game_id=2";

	private const string HideScrollBarScript = "let hideStyle = document.createElement('style');\r\nhideStyle.innerHTML = '::-webkit-scrollbar{ display:none }';\r\ndocument.querySelector('body').appendChild(hideStyle);";

	private const string MiHoYoJSInterfaceScript = "if (typeof window.MiHoYoJSInterface === 'undefined') {\r\n    window.MiHoYoJSInterface = {\r\n        postMessage: function(arg) { window.chrome.webview.postMessage(arg) },\r\n        closePage: function() { this.postMessage('{\"method\":\"closePage\"}') }\r\n    };\r\n}";

	private const string ConvertMouseToTouchScript = "function mouseListener (e, event) {\r\n    let touch = new Touch({ identifier: Date.now(), target: e.target, clientX: e.clientX, clientY: e.clientY, screenX: e.screenX, screenY: e.screenY, pageX: e.pageX, pageY: e.pageY });\r\n    let touchEvent = new TouchEvent(event, { cancelable: true, bubbles: true, touches: [touch], targetTouches: [touch], changedTouches: [touch] });\r\n    e.target.dispatchEvent(touchEvent);\r\n}\r\nlet mouseMoveListener = (e) => { mouseListener(e, 'touchmove'); };\r\nlet mouseUpListener = (e) => { mouseListener(e, 'touchend'); document.removeEventListener('mousemove', mouseMoveListener); document.removeEventListener('mouseup', mouseUpListener); };\r\nlet mouseDownListener = (e) => { mouseListener(e, 'touchstart'); document.addEventListener('mousemove', mouseMoveListener); document.addEventListener('mouseup', mouseUpListener); };\r\ndocument.addEventListener('mousedown', mouseDownListener);";

	private const string HideWebViewTracesScript = "Object.defineProperty(navigator, 'webdriver', { get: () => false });\r\nObject.defineProperty(navigator, 'plugins', { get: () => [1, 2, 3, 4, 5] });";

	private const string TabKeyInterceptorScript = "window.addEventListener('keydown', function(e) {\r\n    if (e.key === 'Tab') {\r\n        e.preventDefault();\r\n        window.chrome.webview.postMessage('{\"method\":\"toggleTopBar\"}');\r\n    }\r\n});";

	private AppWindow m_AppWindow;

	private readonly DeviceFpService _deviceFpService;

	private string _deviceId = "";

	private string _deviceName = "";

	private string _sysVersion = "";

	private string _deviceUserAgent = "";

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid RootGrid;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid AppTitleBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid TopBarGrid;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private WebView2 BBSWebView;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid ScreenshotGrid;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Image ScreenshotImage;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ComboBox ClientTypeComboBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBox UrlTextBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	private async Task EnsureDeviceFpAsync()
	{
		try
		{
			MiHoYoDeviceIdentity miHoYoDeviceIdentity = await _deviceFpService.GetOrRegisterAsync();
			_deviceId = miHoYoDeviceIdentity.BbsDeviceId;
			_activeDeviceFp = miHoYoDeviceIdentity.DeviceFp;
			if (!string.IsNullOrEmpty(_activeDeviceFp))
			{
				cookieDic["DEVICEFP"] = _activeDeviceFp;
			}
		}
		catch (Exception)
		{
		}
	}

	private async Task LoadPageAsync(string url)
	{
		await LoadActiveAccountCookiesAsync();
		CoreWebView2CookieManager manager = BBSWebView.CoreWebView2.CookieManager;
		if (BBSWebView.Source == null || BBSWebView.Source.ToString() == "about:blank")
		{
			foreach (CoreWebView2Cookie item in await manager.GetCookiesAsync("https://webstatic.mihoyo.com"))
			{
				manager.DeleteCookie(item);
			}
		}
		foreach (KeyValuePair<string, string> item2 in cookieDic)
		{
			CoreWebView2Cookie cookie = manager.CreateCookie(item2.Key, item2.Value, ".mihoyo.com", "/");
			manager.AddOrUpdateCookie(cookie);
		}
		BBSWebView.CoreWebView2.Navigate(url);
	}

	private async Task LoadActiveAccountCookiesAsync()
	{
		cookieDic.Clear();
		AccountManager service = App.GetService<AccountManager>();
		string activeAccountId = service.ActiveAccountId;
		if (activeAccountId == null)
		{
			return;
		}
		Dictionary<string, string> dictionary = await service.LoadCookiesAsync(activeAccountId);
		if (dictionary == null || dictionary.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<string, string> item in dictionary)
		{
			if (!string.IsNullOrWhiteSpace(item.Key) && !string.IsNullOrWhiteSpace(item.Value))
			{
				cookieDic[item.Key] = item.Value;
			}
		}
	}

	private void ParseCookie(string cookieStr)
	{
		cookieDic.Clear();
		if (string.IsNullOrWhiteSpace(cookieStr))
		{
			return;
		}
		string[] array = cookieStr.Split(';', StringSplitOptions.RemoveEmptyEntries);
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('=', 2);
			if (array2.Length == 2)
			{
				cookieDic[array2[0].Trim()] = array2[1].Trim();
			}
		}
	}

	private async Task<JsResult?> HandleJsMessageAsync(JsParam param)
	{
		if (param.Method == "getDS" || param.Method == "getDS2")
		{
			string value;
			if (_currentConfig.UseDS2)
			{
				string query = "";
				string body = "";
				if (param.Payload != null)
				{
					if (param.Payload["query"] is JsonObject queryObj)
					{
						query = GetSortedQueryFromJson(queryObj);
					}
					if (param.Payload["body"] is JsonObject jsonObj)
					{
						body = SortJson(jsonObj);
					}
					else if (param.Payload["body"] != null)
					{
						body = param.Payload["body"].ToString();
					}
				}
				value = CalculateDS2(_currentConfig.Salt, query, body);
			}
			else
			{
				value = CalculateDS1(_currentConfig.Salt);
			}
			return new JsResult
			{
				Data = new Dictionary<string, object> { ["DS"] = value }
			};
		}
		return param.Method switch
		{
			"closePage" => HandleClosePage(), 
			"getHTTPRequestHeaders" => GetHttpRequestHeader(), 
			"getCookieInfo" => GetCookieInfoMinimal(), 
			"getCookieToken" => new JsResult
			{
				Data = new Dictionary<string, object> { ["cookie_token"] = cookieDic.GetValueOrDefault("cookie_token") ?? cookieDic.GetValueOrDefault("cookie_token_v2") ?? "" }
			}, 
			"getStatusBarHeight" => new JsResult
			{
				Data = new Dictionary<string, object> { ["statusBarHeight"] = 0 }
			}, 
			"getUserInfo" => GetUserInfo(), 
			"getCurrentLocale" => new JsResult
			{
				Data = new Dictionary<string, object>
				{
					["language"] = "zh-cn",
					["timeZone"] = "GMT+8"
				}
			}, 
			"pushPage" => HandlePushPage(param), 
			"share" => await HandleShareAsync(param), 
			"toggleTopBar" => HandleToggleTopBar(), 
			_ => null, 
		};
	}

	private JsResult? HandleToggleTopBar()
	{
		base.DispatcherQueue.TryEnqueue(delegate
		{
			ToggleTopBar();
		});
		return null;
	}

	private async void CoreWebView2_WebMessageReceived(CoreWebView2 sender, CoreWebView2WebMessageReceivedEventArgs args)
	{
		_ = 1;
		try
		{
			string text = args.TryGetWebMessageAsString();
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			JsParam param = JsonSerializer.Deserialize<JsParam>(text, new JsonSerializerOptions
			{
				PropertyNameCaseInsensitive = true
			});
			if (param != null)
			{
				JsResult jsResult = await HandleJsMessageAsync(param);
				if (jsResult != null && !string.IsNullOrEmpty(param.Callback))
				{
					await ExecuteCallback(param.Callback, jsResult);
				}
			}
		}
		catch
		{
		}
	}

	private JsResult? HandleClosePage()
	{
		if (BBSWebView.CoreWebView2.CanGoBack)
		{
			BBSWebView.CoreWebView2.GoBack();
		}
		else
		{
			Close();
		}
		return null;
	}

	private JsResult? HandlePushPage(JsParam param)
	{
		string text = param.Payload?["page"]?.ToString();
		if (!string.IsNullOrWhiteSpace(text))
		{
			if (text.StartsWith("mihoyobbs://article/"))
			{
				text = text.Replace("mihoyobbs://article/", "https://m.miyoushe.com/ys/#/article/");
			}
			else if (text.StartsWith("mihoyobbs://webview?link="))
			{
				text = Uri.UnescapeDataString(text.Replace("mihoyobbs://webview?link=", ""));
			}
			BBSWebView.CoreWebView2.Navigate(text);
		}
		return null;
	}

	private JsResult GetUserInfo()
	{
		string value = cookieDic.GetValueOrDefault("ltuid_v2") ?? cookieDic.GetValueOrDefault("ltuid") ?? "";
		return new JsResult
		{
			Data = new Dictionary<string, object>
			{
				["id"] = value,
				["gender"] = 0,
				["nickname"] = "",
				["introduce"] = "",
				["avatar_url"] = ""
			}
		};
	}

	private async Task ExecuteCallback(string callback, JsResult result)
	{
		string value = JsonSerializer.Serialize(result, new JsonSerializerOptions
		{
			PropertyNamingPolicy = JsonNamingPolicy.CamelCase
		});
		string javaScript = $"javascript:mhyWebBridge(\"{callback}\", {value})";
		await BBSWebView.CoreWebView2.ExecuteScriptAsync(javaScript);
	}

	private void ToggleTopBar()
	{
		TopBarGrid.Visibility = ((TopBarGrid.Visibility == Visibility.Visible) ? Visibility.Collapsed : Visibility.Visible);
	}

	private void RootGrid_PreviewKeyDown(object sender, KeyRoutedEventArgs e)
	{
		if (e.Key == VirtualKey.Tab)
		{
			ToggleTopBar();
			e.Handled = true;
		}
	}

	private void GoButton_Click(object sender, RoutedEventArgs e)
	{
		NavigateToUrl();
	}

	private void UrlTextBox_KeyDown(object sender, KeyRoutedEventArgs e)
	{
		if (e.Key == VirtualKey.Enter)
		{
			NavigateToUrl();
		}
	}

	private void NavigateToUrl()
	{
		string text = UrlTextBox.Text;
		if (!string.IsNullOrEmpty(text) && !text.StartsWith("http"))
		{
			text = "https://" + text;
		}
		if (!string.IsNullOrEmpty(text))
		{
			BBSWebView.CoreWebView2.Navigate(text);
		}
	}

	private void ClientTypeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (!(BBSWebView == null) && sender is ComboBox { SelectedItem: ComboBoxItem { Tag: string tag } } && _clientConfigs.TryGetValue(tag, out ClientConfig value))
		{
			_currentConfig = value;
			UpdateWebViewSettings();
			BBSWebView.Reload();
		}
	}

	private ClientConfig SelectConfig(string uri)
	{
		(string, string)[] apiRouteMap = ApiRouteMap;
		for (int i = 0; i < apiRouteMap.Length; i++)
		{
			var (value, key) = apiRouteMap[i];
			if (uri.Contains(value))
			{
				return _clientConfigs[key];
			}
		}
		return _clientConfigs["2"];
	}

	private async void CoreWebView2_WebResourceRequested(CoreWebView2 sender, CoreWebView2WebResourceRequestedEventArgs args)
	{
		Deferral deferral = args.GetDeferral();
		try
		{
			if (args.Request.Method.Equals("OPTIONS", StringComparison.OrdinalIgnoreCase))
			{
				return;
			}
			string uri = args.Request.Uri;
			if ((!uri.Contains("/api/") && !uri.Contains("/community/") && !uri.Contains("/record/") && !uri.Contains("/event/")) || (!uri.Contains("mihoyo.com") && !uri.Contains("hoyolab.com")))
			{
				return;
			}
			CoreWebView2HttpRequestHeaders headers = args.Request.Headers;
			ClientConfig config = SelectConfig(uri);
			headers.RemoveHeader("x-rpc-client_type");
			headers.RemoveHeader("x-rpc-app_version");
			headers.RemoveHeader("DS");
			headers.RemoveHeader("x-rpc-device_id");
			headers.RemoveHeader("x-rpc-device_fp");
			headers.RemoveHeader("x-rpc-device_name");
			headers.RemoveHeader("x-rpc-sys_version");
			headers.RemoveHeader("x-rpc-tool_verison");
			headers.RemoveHeader("x-rpc-page");
			headers.RemoveHeader("x-rpc-sdk_version");
			headers.RemoveHeader("X-Requested-With");
			headers.SetHeader("x-rpc-client_type", config.ClientType);
			headers.SetHeader("x-rpc-app_version", config.AppVersion);
			headers.SetHeader("x-rpc-device_id", _deviceId);
			headers.SetHeader("x-rpc-device_name", _deviceName);
			headers.SetHeader("x-rpc-sys_version", _sysVersion);
			headers.SetHeader("x-rpc-tool_verison", "v6.6.1-gr-cn");
			headers.SetHeader("x-rpc-page", "v6.6.1-gr-cn_#/ys");
			headers.SetHeader("x-rpc-app_id", "bll8iq97cem8");
			headers.SetHeader("x-rpc-sdk_version", "2.16.0");
			headers.SetHeader("X-Requested-With", "com.mihoyo.hyperion");
			string value = _activeDeviceFp;
			if (string.IsNullOrEmpty(value))
			{
				value = Convert.ToHexString(RandomNumberGenerator.GetBytes(7)).ToLowerInvariant();
			}
			headers.SetHeader("x-rpc-device_fp", value);
			string value2;
			if (config.UseDS2)
			{
				string query = GetSortedQuery(uri);
				string body = "";
				if (args.Request.Method == "POST" && args.Request.Content != null)
				{
					body = await GetJsonBodyAsync(args.Request.Content);
				}
				value2 = CalculateDS2(config.Salt, query, body);
			}
			else
			{
				value2 = CalculateDS1(config.Salt);
			}
			headers.SetHeader("DS", value2);
			headers.SetHeader("Origin", "https://webstatic.mihoyo.com");
			headers.SetHeader("Referer", "https://webstatic.mihoyo.com/");
			headers.SetHeader("Accept", "application/json, text/plain, */*");
			headers.SetHeader("Accept-Language", "zh-CN,zh;q=0.9,en-US;q=0.8,en;q=0.7");
		}
		finally
		{
			deferral.Complete();
		}
	}

	private JsResult GetHttpRequestHeader()
	{
		string value = _activeDeviceFp;
		if (string.IsNullOrEmpty(value))
		{
			value = Convert.ToHexString(RandomNumberGenerator.GetBytes(7)).ToLowerInvariant();
		}
		Dictionary<string, object> data = new Dictionary<string, object>
		{
			["x-rpc-app_id"] = "bll8iq97cem8",
			["x-rpc-client_type"] = _currentConfig.ClientType,
			["x-rpc-app_version"] = _currentConfig.AppVersion,
			["x-rpc-device_id"] = _deviceId,
			["x-rpc-sdk_version"] = "2.16.0",
			["x-rpc-device_fp"] = value
		};
		return new JsResult
		{
			Data = data
		};
	}

	private JsResult GetCookieInfoMinimal()
	{
		string value = _activeDeviceFp;
		if (string.IsNullOrEmpty(value))
		{
			value = Convert.ToHexString(RandomNumberGenerator.GetBytes(7)).ToLowerInvariant();
		}
		return new JsResult
		{
			Data = new Dictionary<string, object>
			{
				["ltuid"] = cookieDic.GetValueOrDefault("ltuid") ?? "",
				["ltoken"] = cookieDic.GetValueOrDefault("ltoken") ?? "",
				["cookie_token"] = cookieDic.GetValueOrDefault("cookie_token") ?? "",
				["account_id"] = cookieDic.GetValueOrDefault("account_id") ?? "",
				["ltuid_v2"] = cookieDic.GetValueOrDefault("ltuid_v2") ?? "",
				["ltoken_v2"] = cookieDic.GetValueOrDefault("ltoken_v2") ?? "",
				["ltmid_v2"] = cookieDic.GetValueOrDefault("ltmid_v2") ?? "",
				["account_id_v2"] = cookieDic.GetValueOrDefault("account_id_v2") ?? "",
				["account_mid_v2"] = cookieDic.GetValueOrDefault("account_mid_v2") ?? "",
				["cookie_token_v2"] = cookieDic.GetValueOrDefault("cookie_token_v2") ?? "",
				["DEVICEFP"] = value
			}
		};
	}

	private async Task<string> GetJsonBodyAsync(IRandomAccessStream stream)
	{
		try
		{
			using DataReader reader = new DataReader(stream.GetInputStreamAt(0uL));
			await reader.LoadAsync((uint)stream.Size);
			string text = reader.ReadString(reader.UnconsumedBufferLength);
			if (string.IsNullOrWhiteSpace(text))
			{
				return "";
			}
			JsonNode jsonNode = JsonNode.Parse(text);
			if (jsonNode is JsonObject jsonObj)
			{
				return SortJson(jsonObj);
			}
			return jsonNode?.ToJsonString(new JsonSerializerOptions
			{
				WriteIndented = false
			}) ?? "";
		}
		catch
		{
			return "";
		}
	}

	private string SortJson(JsonObject jsonObj)
	{
		List<string> list = jsonObj.Select<KeyValuePair<string, JsonNode>, string>((KeyValuePair<string, JsonNode> k) => k.Key).OrderBy<string, string>((string k) => k, StringComparer.Ordinal).ToList();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append('{');
		for (int num = 0; num < list.Count; num++)
		{
			string text = list[num];
			JsonNode jsonNode = jsonObj[text];
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(3, 1, stringBuilder2);
			handler.AppendLiteral("\"");
			handler.AppendFormatted(text);
			handler.AppendLiteral("\":");
			stringBuilder2.Append(ref handler);
			if (jsonNode is JsonObject jsonObj2)
			{
				stringBuilder.Append(SortJson(jsonObj2));
			}
			else
			{
				stringBuilder.Append(jsonNode?.ToJsonString(new JsonSerializerOptions
				{
					WriteIndented = false,
					Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
				}));
			}
			if (num < list.Count - 1)
			{
				stringBuilder.Append(',');
			}
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	private string GetSortedQueryFromJson(JsonObject queryObj)
	{
		List<string> list = queryObj.Select<KeyValuePair<string, JsonNode>, string>((KeyValuePair<string, JsonNode> k) => k.Key).OrderBy<string, string>((string k) => k, StringComparer.Ordinal).ToList();
		List<string> list2 = new List<string>();
		foreach (string item in list)
		{
			list2.Add(item + "=" + queryObj[item]);
		}
		return string.Join("&", list2);
	}

	private string CalculateDS1(string salt)
	{
		int value = (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds();
		string randomString = GetRandomString(6);
		string md = GetMd5($"salt={salt}&t={value}&r={randomString}");
		return $"{value},{randomString},{md}";
	}

	private string CalculateDS2(string salt, string query, string body)
	{
		int value = (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds();
		string value2 = new Random().Next(100000, 200000).ToString();
		string md = GetMd5($"salt={salt}&t={value}&r={value2}&b={body}&q={query}");
		return $"{value},{value2},{md}";
	}

	private string GetSortedQuery(string url)
	{
		try
		{
			string text = new Uri(url).Query.TrimStart('?');
			if (string.IsNullOrEmpty(text))
			{
				return "";
			}
			NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(text);
			List<string> list = nameValueCollection.AllKeys.Where((string k) => k != null).OrderBy<string, string>((string k) => k, StringComparer.Ordinal).ToList();
			List<string> list2 = new List<string>();
			foreach (string item in list)
			{
				list2.Add(item + "=" + nameValueCollection[item]);
			}
			return string.Join("&", list2);
		}
		catch
		{
			return "";
		}
	}

	private static string GetRandomString(int length)
	{
		Random random = new Random();
		return new string((from s in Enumerable.Repeat("abcdefghijklmnopqrstuvwxyz0123456789", length)
			select s[random.Next(s.Length)]).ToArray());
	}

	private string GetMd5(string input)
	{
		return Convert.ToHexString(MD5.HashData(Encoding.UTF8.GetBytes(input))).ToLowerInvariant();
	}

	private async Task<JsResult?> HandleShareAsync(JsParam param)
	{
		string type = param.Payload?["type"]?.ToString();
		if (type == "screenshot")
		{
			try
			{
				string text = JsonNode.Parse(await BBSWebView.CoreWebView2.CallDevToolsProtocolMethodAsync("Page.captureScreenshot", "{\"format\":\"png\",\"captureBeyondViewport\":true}"))?["data"]?.ToString();
				if (!string.IsNullOrEmpty(text))
				{
					await ShowScreenshotAsync(text);
				}
			}
			catch
			{
			}
		}
		else if (type == "image")
		{
			string text2 = param.Payload?["content"]?["image_base64"]?.ToString();
			if (!string.IsNullOrEmpty(text2))
			{
				await ShowScreenshotAsync(text2);
			}
		}
		return new JsResult
		{
			Data = new Dictionary<string, object> { ["type"] = type }
		};
	}

	private async Task ShowScreenshotAsync(string base64)
	{
		_ = 1;
		try
		{
			_screenshotBytes = Convert.FromBase64String(base64);
			using InMemoryRandomAccessStream stream = new InMemoryRandomAccessStream();
			await stream.WriteAsync(_screenshotBytes.AsBuffer());
			stream.Seek(0uL);
			BitmapImage bitmap = new BitmapImage();
			await bitmap.SetSourceAsync(stream);
			ScreenshotImage.Source = bitmap;
			ScreenshotGrid.Visibility = Visibility.Visible;
		}
		catch
		{
		}
	}

	private async void SaveScreenshot_Click(object sender, RoutedEventArgs e)
	{
		if (_screenshotBytes == null)
		{
			return;
		}
		try
		{
			string text = await FilePickerService.PickSaveFileAsync(this, new(string, string[])[1] { ("PNG Image", new string[1] { ".png" }) }, $"mihoyo_bbs_{DateTime.Now:yyyyMMddHHmmss}", PickerLocationId.PicturesLibrary);
			if (!string.IsNullOrEmpty(text))
			{
				await File.WriteAllBytesAsync(text, _screenshotBytes);
				CloseScreenshot_Click(null, null);
			}
		}
		catch (Exception)
		{
		}
	}

	private async void CopyScreenshot_Click(object sender, RoutedEventArgs e)
	{
		if (_screenshotBytes == null)
		{
			return;
		}
		try
		{
			DataPackage dataPackage = new DataPackage
			{
				RequestedOperation = DataPackageOperation.Copy
			};
			using InMemoryRandomAccessStream stream = new InMemoryRandomAccessStream();
			await stream.WriteAsync(_screenshotBytes.AsBuffer());
			stream.Seek(0uL);
			dataPackage.SetBitmap(RandomAccessStreamReference.CreateFromStream(stream));
			Clipboard.SetContent(dataPackage);
			CloseScreenshot_Click(null, null);
		}
		catch
		{
		}
	}

	private void CloseScreenshot_Click(object sender, RoutedEventArgs e)
	{
		ScreenshotGrid.Visibility = Visibility.Collapsed;
		_screenshotBytes = null;
		ScreenshotImage.Source = null;
	}

	private async Task InitializeWebViewAsync()
	{
		_ = 5;
		try
		{
			await EnsureDeviceFpAsync();
			await BBSWebView.EnsureCoreWebView2Async();
			LocalWebPolicy.Attach(BBSWebView.CoreWebView2);
			UpdateWebViewSettings();
			BBSWebView.CoreWebView2.AddWebResourceRequestedFilter("*://*.mihoyo.com/*", CoreWebView2WebResourceContext.All);
			BBSWebView.CoreWebView2.AddWebResourceRequestedFilter("*://*.hoyolab.com/*", CoreWebView2WebResourceContext.All);
			BBSWebView.CoreWebView2.WebResourceRequested += CoreWebView2_WebResourceRequested;
			BBSWebView.CoreWebView2.WebMessageReceived += CoreWebView2_WebMessageReceived;
			BBSWebView.CoreWebView2.DOMContentLoaded += CoreWebView2_DOMContentLoaded;
			BBSWebView.CoreWebView2.SourceChanged += CoreWebView2_SourceChanged;
			await BBSWebView.CoreWebView2.AddScriptToExecuteOnDocumentCreatedAsync("if (typeof window.MiHoYoJSInterface === 'undefined') {\r\n    window.MiHoYoJSInterface = {\r\n        postMessage: function(arg) { window.chrome.webview.postMessage(arg) },\r\n        closePage: function() { this.postMessage('{\"method\":\"closePage\"}') }\r\n    };\r\n}");
			await BBSWebView.CoreWebView2.AddScriptToExecuteOnDocumentCreatedAsync("window.addEventListener('keydown', function(e) {\r\n    if (e.key === 'Tab') {\r\n        e.preventDefault();\r\n        window.chrome.webview.postMessage('{\"method\":\"toggleTopBar\"}');\r\n    }\r\n});");
			await BBSWebView.CoreWebView2.AddScriptToExecuteOnDocumentCreatedAsync("Object.defineProperty(navigator, 'webdriver', { get: () => false });\r\nObject.defineProperty(navigator, 'plugins', { get: () => [1, 2, 3, 4, 5] });");
			await LoadPageAsync("https://webstatic.mihoyo.com/app/community-game-records/index.html?bbs_presentation_style=fullscreen&game_id=2");
		}
		catch (Exception)
		{
		}
	}

	private void UpdateWebViewSettings()
	{
		if (BBSWebView?.CoreWebView2 != null)
		{
			BBSWebView.CoreWebView2.Settings.UserAgent = _currentConfig.UserAgent;
			BBSWebView.CoreWebView2.Settings.AreDefaultContextMenusEnabled = false;
			BBSWebView.CoreWebView2.Settings.IsStatusBarEnabled = false;
			BBSWebView.CoreWebView2.Settings.AreDevToolsEnabled = false;
		}
	}

	private async void CoreWebView2_DOMContentLoaded(CoreWebView2 sender, CoreWebView2DOMContentLoadedEventArgs args)
	{
		await sender.ExecuteScriptAsync("let hideStyle = document.createElement('style');\r\nhideStyle.innerHTML = '::-webkit-scrollbar{ display:none }';\r\ndocument.querySelector('body').appendChild(hideStyle);");
		await sender.ExecuteScriptAsync("function mouseListener (e, event) {\r\n    let touch = new Touch({ identifier: Date.now(), target: e.target, clientX: e.clientX, clientY: e.clientY, screenX: e.screenX, screenY: e.screenY, pageX: e.pageX, pageY: e.pageY });\r\n    let touchEvent = new TouchEvent(event, { cancelable: true, bubbles: true, touches: [touch], targetTouches: [touch], changedTouches: [touch] });\r\n    e.target.dispatchEvent(touchEvent);\r\n}\r\nlet mouseMoveListener = (e) => { mouseListener(e, 'touchmove'); };\r\nlet mouseUpListener = (e) => { mouseListener(e, 'touchend'); document.removeEventListener('mousemove', mouseMoveListener); document.removeEventListener('mouseup', mouseUpListener); };\r\nlet mouseDownListener = (e) => { mouseListener(e, 'touchstart'); document.addEventListener('mousemove', mouseMoveListener); document.addEventListener('mouseup', mouseUpListener); };\r\ndocument.addEventListener('mousedown', mouseDownListener);");
	}

	private void CoreWebView2_SourceChanged(CoreWebView2 sender, CoreWebView2SourceChangedEventArgs args)
	{
		if (UrlTextBox != null)
		{
			UrlTextBox.Text = sender.Source;
		}
	}

	public BBSWindow()
		: this(autoInitialize: true)
	{
	}

	private BBSWindow(bool autoInitialize)
	{
		InitializeComponent();
		_deviceFpService = App.GetService<DeviceFpService>();
		MobileDeviceDefinition device = App.GetService<MobileDeviceService>().Device;
		_deviceName = Uri.EscapeDataString(device.ResolvedDisplayName);
		_sysVersion = device.OsVersion;
		_deviceUserAgent = string.Format("Mozilla/5.0 (Linux; Android {0}; {1} Build/{2}; wv) AppleWebKit/537.36 (KHTML, like Gecko) Version/4.0 Chrome/110.0.5481.154 Safari/537.36 miHoYoBBS/{3}", device.OsVersion, device.Model, device.BuildId, "2.109.0");
		foreach (ClientConfig value in _clientConfigs.Values)
		{
			value.UserAgent = _deviceUserAgent;
		}
		_currentConfig = _clientConfigs["2"];
		InitializeWindowStyle();
		UrlTextBox.Text = "https://webstatic.mihoyo.com/app/community-game-records/index.html?bbs_presentation_style=fullscreen&game_id=2";
		if (autoInitialize)
		{
			InitializeWebViewAsync();
		}
	}

	private void InitializeWindowStyle()
	{
		m_AppWindow = base.AppWindow;
		DisplayArea fromWindowId = DisplayArea.GetFromWindowId(m_AppWindow.Id, DisplayAreaFallback.Primary);
		if (fromWindowId != null)
		{
			int num = (int)((double)fromWindowId.WorkArea.Height * 0.8);
			int num2 = (int)((double)num * 9.0 / 16.0);
			m_AppWindow.Resize(new SizeInt32(num2, num));
			m_AppWindow.Move(new PointInt32((fromWindowId.WorkArea.Width - num2) / 2 + fromWindowId.WorkArea.X, (fromWindowId.WorkArea.Height - num) / 2 + fromWindowId.WorkArea.Y));
		}
		if (AppTitleBar != null)
		{
			m_AppWindow.TitleBar.ExtendsContentIntoTitleBar = true;
			m_AppWindow.TitleBar.ButtonBackgroundColor = Colors.Transparent;
			m_AppWindow.TitleBar.ButtonInactiveBackgroundColor = Colors.Transparent;
			SetTitleBar(AppTitleBar);
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Windows/BBSWindow.xaml");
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
			RootGrid.PreviewKeyDown += RootGrid_PreviewKeyDown;
			break;
		case 3:
			AppTitleBar = target.As<Grid>();
			break;
		case 4:
			TopBarGrid = target.As<Grid>();
			break;
		case 5:
			BBSWebView = target.As<WebView2>();
			break;
		case 6:
			ScreenshotGrid = target.As<Grid>();
			break;
		case 7:
			target.As<Button>().Click += CloseScreenshot_Click;
			break;
		case 8:
			target.As<Button>().Click += SaveScreenshot_Click;
			break;
		case 9:
			target.As<Button>().Click += CopyScreenshot_Click;
			break;
		case 10:
			ScreenshotImage = target.As<Image>();
			break;
		case 11:
			ClientTypeComboBox = target.As<ComboBox>();
			ClientTypeComboBox.SelectionChanged += ClientTypeComboBox_SelectionChanged;
			break;
		case 12:
			UrlTextBox = target.As<TextBox>();
			UrlTextBox.KeyDown += UrlTextBox_KeyDown;
			break;
		case 13:
			target.As<Button>().Click += GoButton_Click;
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
