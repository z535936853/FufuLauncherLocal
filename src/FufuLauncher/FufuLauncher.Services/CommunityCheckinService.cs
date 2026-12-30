using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using FufuLauncher.Models;
using FufuLauncher.Models.MiHoYo.Identity;
using FufuLauncher.Models.Miyoushe;
using FufuLauncher.Services.MiHoYo;
using FufuLauncher.Services.MiHoYo.Networking;
using FufuLauncher.Services.Miyoushe;
using FufuLauncher.Views;

namespace FufuLauncher.Services;

public class CommunityCheckinService : ICommunityCheckinService
{
	private sealed record SignResponse(int? Code, string? Message, string? Aigis = null);

	private const int AlreadySignedCode = 1008;

	private readonly AccountIdentityService _accountIdentityService;

	private readonly HttpClient _httpClient;

	private readonly ILocalSettingsService _settings;

	private readonly Func<JsonElement, string?, Task<JsonElement?>> _showCaptcha;

	public CommunityCheckinService(AccountIdentityService accountIdentityService, ILocalSettingsService settings)
		: this(accountIdentityService, new HttpClient(new HttpClientHandler
		{
			UseCookies = false,
			AllowAutoRedirect = false,
			AutomaticDecompression = (DecompressionMethods.GZip | DecompressionMethods.Deflate)
		})
		{
			Timeout = TimeSpan.FromSeconds(30.0)
		}, settings, MiyousheVerificationWindow.ShowOnMainThreadAsync)
	{
	}

	internal CommunityCheckinService(AccountIdentityService accountIdentityService, HttpClient httpClient, ILocalSettingsService settings, Func<JsonElement, string?, Task<JsonElement?>> showCaptcha)
	{
		_accountIdentityService = accountIdentityService;
		_httpClient = httpClient;
		_settings = settings;
		_showCaptcha = showCaptcha;
	}

	public async Task<CheckinTypeResult> ExecuteCheckinAsync(AccountCredentials account)
	{
		CheckinTypeResult result = new CheckinTypeResult
		{
			TypeName = "CheckinCommunity_Title".GetLocalized(),
			Executed = true
		};
		try
		{
			AccountContext identity = await _accountIdentityService.BuildAsync(account.ConfigPath);
			(bool?, string) tuple = await GetSignInStatusAsync(identity.Cookies);
			if (tuple.Item1 == true)
			{
				result.SkippedCount = 1;
				return result;
			}
			if (!tuple.Item1.HasValue)
			{
				result.FailCount = 1;
				result.Message = tuple.Item2 ?? "Checkin_GetStatusFailed".GetLocalized();
				return result;
			}
			string stoken = identity.Stoken;
			string mid = identity.Mid;
			if (string.IsNullOrWhiteSpace(stoken) || string.IsNullOrWhiteSpace(mid))
			{
				result.FailCount = 1;
				result.Message = "CheckinCommunity_LoginRequired".GetLocalized();
				return result;
			}
			string stokenCookie = $"stuid={account.Stuid};stoken={stoken};mid={mid}";
			SignResponse signResponse = await SignAsync(identity, stokenCookie);
			int? Code = signResponse.Code;
			bool flag;
			switch (Code)
			{
			case 1028:
			case 1034:
				flag = true;
				break;
			default:
				flag = false;
				break;
			}
			if (flag)
			{
				signResponse = await VerifyAndRetryAsync(identity, stokenCookie, signResponse.Aigis);
			}
			signResponse.Deconstruct(out Code, out string Message, out string Aigis);
			int? code = Code;
			string message = Message;
			int num;
			if (code.HasValue)
			{
				int valueOrDefault = code.GetValueOrDefault();
				num = (MiyousheCheckinGame.IsLoginExpired(valueOrDefault) ? 1 : 0);
			}
			else
			{
				num = 0;
			}
			flag = (byte)num != 0;
			if (flag)
			{
				flag = (await GetSignInStatusAsync(identity.Cookies)).Item1 == true;
			}
			if (flag)
			{
				code = 1008;
			}
			result.Success = code == 0;
			CheckinTypeResult checkinTypeResult = result;
			Code = code;
			if (Code.HasValue)
			{
				int valueOrDefault2 = Code.GetValueOrDefault();
				switch (valueOrDefault2)
				{
				case 0:
				case 1008:
					Aigis = "";
					break;
				case 1028:
				case 1034:
					Aigis = message ?? "CheckinCommunity_VerificationFailed".GetLocalized();
					break;
				default:
					Aigis = ((!MiyousheCheckinGame.IsLoginExpired(valueOrDefault2)) ? FormatSignFailure(valueOrDefault2, message) : FormatSignFailure(valueOrDefault2, "CheckinCommunity_LoginRequired".GetLocalized()));
					break;
				}
			}
			else
			{
				Aigis = "Status_RequestFailed".GetLocalized();
			}
			checkinTypeResult.Message = Aigis;
			if (code == 1008)
			{
				result.SkippedCount = 1;
			}
		}
		catch (Exception ex)
		{
			result.Message = ex.Message;
		}
		if (result.Success)
		{
			result.SuccessCount = 1;
		}
		else if (result.SkippedCount == 0)
		{
			result.FailCount = 1;
		}
		if (result.Message.Length > 0)
		{
			result.Details.Add(result.Message);
		}
		return result;
	}

	private static string FormatSignFailure(int code, string? message)
	{
		return $"[{code}] {message}".TrimEnd();
	}

	private async Task<(bool? IsSigned, string? Error)> GetSignInStatusAsync(IReadOnlyDictionary<string, string> cookies)
	{
		List<string> list = new List<string>();
		string[] array = new string[4] { "ltuid", "ltoken", "account_id", "cookie_token" };
		foreach (string text in array)
		{
			string valueOrDefault = cookies.GetValueOrDefault(text + "_v2");
			if (string.IsNullOrEmpty(valueOrDefault))
			{
				valueOrDefault = cookies.GetValueOrDefault(text);
			}
			if (!string.IsNullOrEmpty(valueOrDefault))
			{
				list.Add(text + "=" + valueOrDefault);
			}
		}
		if (list.Count == 0)
		{
			return (IsSigned: null, Error: "CheckinCommunity_LoginRequired".GetLocalized());
		}
		try
		{
			using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, "https://bbs-api.miyoushe.com/apihub/api/querySignInStatus?gids=2");
			request.Headers.Referrer = new Uri("https://www.miyoushe.com/ys/home/26");
			request.Headers.Add("Origin", "https://www.miyoushe.com");
			request.Headers.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64) miHoYoBBS/2.95.1");
			request.Headers.Add("x-rpc-client_type", "4");
			request.Headers.Add("Cookie", string.Join("; ", list));
			using HttpResponseMessage response = await _httpClient.SendAsync(request);
			if (!response.IsSuccessStatusCode)
			{
				return (IsSigned: null, Error: null);
			}
			using JsonDocument jsonDocument = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
			JsonElement rootElement = jsonDocument.RootElement;
			if (rootElement.ValueKind != JsonValueKind.Object || !rootElement.TryGetProperty("retcode", out var value) || value.ValueKind != JsonValueKind.Number || !value.TryGetInt32(out var value2))
			{
				return (IsSigned: null, Error: null);
			}
			if (MiyousheCheckinGame.IsLoginExpired(value2))
			{
				return (IsSigned: null, Error: "CheckinCommunity_LoginRequired".GetLocalized());
			}
			if (value2 != 0 || !rootElement.TryGetProperty("data", out var value3) || value3.ValueKind != JsonValueKind.Object || !value3.TryGetProperty("is_signed", out var value4))
			{
				return (IsSigned: null, Error: null);
			}
			return value4.ValueKind switch
			{
				JsonValueKind.True => (IsSigned: true, Error: null), 
				JsonValueKind.False => (IsSigned: false, Error: null), 
				_ => (IsSigned: null, Error: null), 
			};
		}
		catch (Exception ex) when (((ex is HttpRequestException || ex is TaskCanceledException || ex is JsonException) ? 1 : 0) != 0)
		{
			return (IsSigned: null, Error: null);
		}
	}

	private async Task<SignResponse> VerifyAndRetryAsync(AccountContext identity, string cookie, string? rawAigis)
	{
		if (bool.TryParse((await _settings.ReadSettingAsync("IsCaptchaPopupDisabled"))?.ToString(), out var result) && result)
		{
			return new SignResponse(1034, "CheckinCommunity_VerificationDisabled".GetLocalized());
		}
		try
		{
			string verificationHeader;
			string text;
			if (!string.IsNullOrEmpty(rawAigis))
			{
				MiyousheAigisChallenge aigis = MiyousheAigisChallenge.Parse(rawAigis);
				if (aigis == null)
				{
					return new SignResponse(1034, "CheckinCommunity_VerificationUnavailable".GetLocalized());
				}
				JsonElement? jsonElement = await _showCaptcha(aigis.Parameters, aigis.SessionId);
				if (!jsonElement.HasValue)
				{
					return new SignResponse(1034, "CheckinCommunity_VerificationCancelled".GetLocalized());
				}
				verificationHeader = "x-rpc-aigis";
				text = aigis.CreateProof(jsonElement.Value);
			}
			else
			{
				JsonElement jsonElement2 = await RequestVerificationAsync(identity, cookie, "https://bbs-api.miyoushe.com/misc/api/createVerification?is_high=true");
				if (jsonElement2.Text("gt").Length == 0)
				{
					return new SignResponse(1034, "CheckinCommunity_VerificationUnavailable".GetLocalized());
				}
				JsonElement? jsonElement3 = await _showCaptcha(jsonElement2, null);
				if (!jsonElement3.HasValue)
				{
					return new SignResponse(1034, "CheckinCommunity_VerificationCancelled".GetLocalized());
				}
				JsonElement element = await RequestVerificationAsync(identity, cookie, "https://bbs-api.miyoushe.com/misc/api/verifyVerification", jsonElement3.Value.GetRawText());
				verificationHeader = "x-rpc-challenge";
				text = element.Text("challenge");
				if (text.Length == 0)
				{
					return new SignResponse(1034, "CheckinCommunity_VerificationFailed".GetLocalized());
				}
			}
			return await SignAsync(identity, cookie, verificationHeader, text);
		}
		catch (Exception ex) when (((ex is HttpRequestException || ex is OperationCanceledException || ex is JsonException || ex is InvalidOperationException) ? 1 : 0) != 0)
		{
			return new SignResponse(1034, "CheckinCommunity_VerificationFailed".GetLocalized());
		}
	}

	private async Task<JsonElement> RequestVerificationAsync(AccountContext identity, string cookie, string url, string? body = null)
	{
		using HttpRequestMessage request = CreateAppRequest(identity, cookie, url, body);
		using HttpResponseMessage response = await _httpClient.SendAsync(request);
		response.EnsureSuccessStatusCode();
		using JsonDocument jsonDocument = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
		JsonElement jsonElement = jsonDocument.RootElement.Get("retcode");
		int value;
		return (jsonElement.ValueKind == JsonValueKind.Number && jsonElement.TryGetInt32(out value) && value == 0) ? jsonDocument.RootElement.Get("data").Clone() : default(JsonElement);
	}

	private static HttpRequestMessage CreateAppRequest(AccountContext identity, string cookie, string url, string? body)
	{
		Uri uri = new Uri(url);
		HttpRequestMessage httpRequestMessage = new HttpRequestMessage((body == null) ? HttpMethod.Get : HttpMethod.Post, uri);
		if (body != null)
		{
			httpRequestMessage.Content = new StringContent(body, Encoding.UTF8, "application/json");
		}
		httpRequestMessage.Headers.Referrer = new Uri("https://app.mihoyo.com");
		httpRequestMessage.Headers.UserAgent.ParseAdd(identity.UserAgent.OkHttp);
		httpRequestMessage.Headers.Add("Cookie", cookie);
		httpRequestMessage.Headers.Add("DS", SignatureHelper.GetDsX6(uri.Query.TrimStart('?'), body ?? ""));
		httpRequestMessage.Headers.Add("x-rpc-client_type", "2");
		httpRequestMessage.Headers.Add("x-rpc-app_version", "2.99.1");
		httpRequestMessage.Headers.Add("x-rpc-channel", "miyousheluodi");
		MiHoYoHeaderFactory.ApplyDeviceIdentityHeaders(httpRequestMessage, identity.Device, identity.Device.BbsDeviceId);
		httpRequestMessage.Headers.Add("x-rpc-h265_supported", "1");
		httpRequestMessage.Headers.Add("x-rpc-verify_key", "bll8iq97cem8");
		return httpRequestMessage;
	}

	private async Task<SignResponse> SignAsync(AccountContext identity, string cookie, string? verificationHeader = null, string? proof = null)
	{
		string body = JsonSerializer.Serialize(new
		{
			gids = 2
		});
		using HttpRequestMessage request = CreateAppRequest(identity, cookie, "https://bbs-api.miyoushe.com/apihub/app/api/signIn", body);
		request.Headers.Add("x-rpc-csm_source", "discussion");
		if (verificationHeader != null)
		{
			request.Headers.Add(verificationHeader, proof);
		}
		using HttpResponseMessage response = await _httpClient.SendAsync(request);
		if (response.Headers.TryGetValues("x-rpc-aigis", out IEnumerable<string> values))
		{
			return new SignResponse(1034, null, values.FirstOrDefault());
		}
		response.EnsureSuccessStatusCode();
		using JsonDocument jsonDocument = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
		JsonElement rootElement = jsonDocument.RootElement;
		if (rootElement.ValueKind != JsonValueKind.Object || !rootElement.TryGetProperty("retcode", out var value) || value.ValueKind != JsonValueKind.Number || !value.TryGetInt32(out var value2))
		{
			return new SignResponse(null, null);
		}
		JsonElement value3;
		string text = ((rootElement.TryGetProperty("message", out value3) && value3.ValueKind == JsonValueKind.String) ? value3.GetString() : null);
		int? code = value2;
		bool flag = ((value2 == 1028 || value2 == 1034) ? true : false);
		return new SignResponse(code, flag ? null : text);
	}
}
