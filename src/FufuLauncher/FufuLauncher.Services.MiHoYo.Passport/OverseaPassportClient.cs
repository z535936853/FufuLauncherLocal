using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Models.MiHoYo.Passport;

namespace FufuLauncher.Services.MiHoYo.Passport;

public sealed class OverseaPassportClient
{
	private const string AigisHeader = "X-Rpc-Aigis";

	private const string VerifyHeader = "X-Rpc-Verify";

	private static readonly HttpClient SharedHttpClient = new HttpClient(new HttpClientHandler
	{
		UseCookies = false
	})
	{
		Timeout = TimeSpan.FromSeconds(30.0)
	};

	private readonly HttpClient _httpClient;

	private readonly string _deviceId53 = PassportDeviceId.Generate53();

	private readonly string _deviceId36 = Guid.NewGuid().ToString();

	public OverseaPassportClient()
		: this(SharedHttpClient)
	{
	}

	internal OverseaPassportClient(HttpClient httpClient)
	{
		_httpClient = httpClient;
	}

	public async Task<(string? Aigis, string? Risk, PassportResponse<LoginResult> Response)> LoginByPasswordAsync(string account, string password, string? aigis, string? verify, CancellationToken token = default(CancellationToken))
	{
		Dictionary<string, object> value = new Dictionary<string, object>
		{
			["account"] = PassportRsaCrypto.EncryptOversea(account),
			["password"] = PassportRsaCrypto.EncryptOversea(password),
			["token_type"] = 2
		};
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "https://sg-public-api.hoyoverse.com/account/ma-passport/api/appLoginByPassword");
		request.Content = new StringContent(JsonSerializer.Serialize(value), Encoding.UTF8, "application/json");
		ApplyHoyoPlayHeaders(request, aigis, verify);
		using HttpResponseMessage response = await _httpClient.SendAsync(request, token).ConfigureAwait(continueOnCapturedContext: false);
		PassportResponse<LoginResult> item = await PassportHttpUtil.DeserializeAsync<LoginResult>(response, token).ConfigureAwait(continueOnCapturedContext: false);
		string? singleHeader = PassportHttpUtil.GetSingleHeader(response, "X-Rpc-Aigis");
		string singleHeader2 = PassportHttpUtil.GetSingleHeader(response, "X-Rpc-Verify");
		return (Aigis: singleHeader, Risk: singleHeader2, Response: item);
	}

	public async Task<(string? Risk, PassportResponse<LoginResult> Response)> LoginByThirdPartyAsync(ThirdPartyToken thirdPartyToken, string? verify, CancellationToken token = default(CancellationToken))
	{
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "https://sg-public-api.hoyoverse.com/account/ma-passport/api/appLoginByThirdParty");
		request.Content = new StringContent(JsonSerializer.Serialize(thirdPartyToken), Encoding.UTF8, "application/json");
		ApplyHoyoPlayHeaders(request, null, verify);
		using HttpResponseMessage response = await _httpClient.SendAsync(request, token).ConfigureAwait(continueOnCapturedContext: false);
		PassportResponse<LoginResult> item = await PassportHttpUtil.DeserializeAsync<LoginResult>(response, token).ConfigureAwait(continueOnCapturedContext: false);
		return (Risk: PassportHttpUtil.GetSingleHeader(response, "X-Rpc-Verify"), Response: item);
	}

	public async Task<PassportResponse<ActionTicketInfo>> GetActionTicketInfoAsync(string ticket, CancellationToken token = default(CancellationToken))
	{
		ActionTicketInfoRequest data = new ActionTicketInfoRequest
		{
			ActionTicket = ticket
		};
		using HttpRequestMessage request = CreateMaVerifierRequest("https://sg-public-api.hoyoverse.com/account/ma-verifier/api/getActionTicketInfo", data, null);
		using HttpResponseMessage response = await _httpClient.SendAsync(request, token).ConfigureAwait(continueOnCapturedContext: false);
		return await PassportHttpUtil.DeserializeAsync<ActionTicketInfo>(response, token).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task<(string? Aigis, PassportResponse Response)> CreateEmailCaptchaByActionTicketAsync(string ticket, string? aigis, CancellationToken token = default(CancellationToken))
	{
		ActionTicketInfoRequest data = new ActionTicketInfoRequest
		{
			ActionTicket = ticket
		};
		using HttpRequestMessage request = CreateMaVerifierRequest("https://sg-public-api.hoyoverse.com/account/ma-verifier/api/createEmailCaptchaByActionTicket", data, aigis);
		using HttpResponseMessage response = await _httpClient.SendAsync(request, token).ConfigureAwait(continueOnCapturedContext: false);
		PassportResponse item = await PassportHttpUtil.DeserializeAsync(response, token).ConfigureAwait(continueOnCapturedContext: false);
		return (Aigis: PassportHttpUtil.GetSingleHeader(response, "X-Rpc-Aigis"), Response: item);
	}

	public async Task<PassportResponse> VerifyActionTicketPartlyAsync(string ticket, string captcha, CancellationToken token = default(CancellationToken))
	{
		ActionTicketInfoRequest data = new ActionTicketInfoRequest
		{
			ActionTicket = ticket,
			EmailCaptcha = captcha,
			VerifyMethod = 2
		};
		using HttpRequestMessage request = CreateMaVerifierRequest("https://sg-public-api.hoyoverse.com/account/ma-verifier/api/verifyActionTicketPartly", data, null);
		using HttpResponseMessage response = await _httpClient.SendAsync(request, token).ConfigureAwait(continueOnCapturedContext: false);
		return await PassportHttpUtil.DeserializeAsync(response, token).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task<string> GetLTokenBySTokenAsync(string stoken, string mid, string aid, CancellationToken token = default(CancellationToken))
	{
		LTokenWrapper lTokenWrapper = await ExchangeAsync<LTokenWrapper>("https://api-account-os.hoyoverse.com/account/auth/api/getLTokenBySToken", stoken, mid, aid, token).ConfigureAwait(continueOnCapturedContext: false);
		return string.IsNullOrWhiteSpace(lTokenWrapper?.LToken) ? string.Empty : lTokenWrapper.LToken;
	}

	public async Task<string> GetCookieAccountInfoBySTokenAsync(string stoken, string mid, string aid, CancellationToken token = default(CancellationToken))
	{
		UidCookieToken uidCookieToken = await ExchangeAsync<UidCookieToken>("https://api-account-os.hoyoverse.com/account/auth/api/getCookieAccountInfoBySToken", stoken, mid, aid, token).ConfigureAwait(continueOnCapturedContext: false);
		if (uidCookieToken == null || string.IsNullOrWhiteSpace(uidCookieToken.CookieToken))
		{
			return string.Empty;
		}
		if (!string.IsNullOrEmpty(uidCookieToken.Uid) && uidCookieToken.Uid != aid)
		{
			return string.Empty;
		}
		return uidCookieToken.CookieToken;
	}

	internal async Task<Dictionary<string, string>?> ExchangeWebCookiesAsync(string stoken, string mid, string aid, CancellationToken token = default(CancellationToken))
	{
		string cookieToken = await GetCookieAccountInfoBySTokenAsync(stoken, mid, aid, token).ConfigureAwait(continueOnCapturedContext: false);
		if (cookieToken.Length == 0)
		{
			return null;
		}
		string text = await GetLTokenBySTokenAsync(stoken, mid, aid, token).ConfigureAwait(continueOnCapturedContext: false);
		if (text.Length == 0)
		{
			return null;
		}
		return new Dictionary<string, string>
		{
			["cookie_token_v2"] = cookieToken,
			["account_id_v2"] = aid,
			["account_mid_v2"] = mid,
			["ltoken_v2"] = text,
			["ltuid_v2"] = aid,
			["ltmid_v2"] = mid
		};
	}

	private async Task<T?> ExchangeAsync<T>(string url, string stoken, string mid, string aid, CancellationToken token) where T : class
	{
		using HttpRequestMessage request = CreateStokenExchangeRequest(url, stoken, mid, aid);
		using HttpResponseMessage response = await _httpClient.SendAsync(request, token).ConfigureAwait(continueOnCapturedContext: false);
		bool flag = response.Headers.Contains("X-Rpc-Aigis");
		bool flag2 = response.Headers.Contains("X-Rpc-Verify");
		if (!response.IsSuccessStatusCode || flag || flag2)
		{
			return null;
		}
		return await PassportHttpUtil.DeserializeExchangeAsync<T>(response, token).ConfigureAwait(continueOnCapturedContext: false);
	}

	private HttpRequestMessage CreateMaVerifierRequest(string url, ActionTicketInfoRequest data, string? aigis)
	{
		HttpRequestMessage httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, url);
		httpRequestMessage.Content = new StringContent(JsonSerializer.Serialize(data), Encoding.UTF8, "application/json");
		ApplyOverseaBbsHeaders(httpRequestMessage, aigis);
		return httpRequestMessage;
	}

	private HttpRequestMessage CreateStokenExchangeRequest(string url, string stoken, string mid, string aid)
	{
		HttpRequestMessage httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, url);
		httpRequestMessage.Content = new StringContent(JsonSerializer.Serialize(new STokenWrapper(stoken, aid)), Encoding.UTF8, "application/json");
		ApplyOverseaBbsHeaders(httpRequestMessage, null);
		httpRequestMessage.Headers.TryAddWithoutValidation("Cookie", $"stoken={stoken}; mid={mid}; stuid={aid}");
		return httpRequestMessage;
	}

	private void ApplyHoyoPlayHeaders(HttpRequestMessage request, string? aigis, string? verify)
	{
		request.Headers.TryAddWithoutValidation("User-Agent", "HYPContainer/1.1.4.133");
		request.Headers.TryAddWithoutValidation("Accept", "application/json");
		request.Headers.TryAddWithoutValidation("x-rpc-app_id", "ddxf6vlr1reo");
		request.Headers.TryAddWithoutValidation("x-rpc-client_type", "3");
		request.Headers.TryAddWithoutValidation("x-rpc-device_id", _deviceId53);
		if (!string.IsNullOrEmpty(aigis))
		{
			request.Headers.TryAddWithoutValidation("x-rpc-aigis", aigis);
		}
		if (!string.IsNullOrEmpty(verify))
		{
			request.Headers.TryAddWithoutValidation("x-rpc-verify", verify);
		}
	}

	private void ApplyOverseaBbsHeaders(HttpRequestMessage request, string? aigis)
	{
		request.Headers.TryAddWithoutValidation("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) miHoYoBBSOversea/2.54.0");
		request.Headers.TryAddWithoutValidation("Accept", "application/json");
		request.Headers.TryAddWithoutValidation("x-rpc-app_version", "2.54.0");
		request.Headers.TryAddWithoutValidation("x-rpc-client_type", "5");
		request.Headers.TryAddWithoutValidation("x-rpc-language", "zh-cn");
		request.Headers.TryAddWithoutValidation("x-rpc-device_id", _deviceId36);
		if (!string.IsNullOrEmpty(aigis))
		{
			request.Headers.TryAddWithoutValidation("x-rpc-aigis", aigis);
		}
	}

	private static string Truncate(string value, int maxLength)
	{
		if (value.Length > maxLength)
		{
			return value.Substring(0, maxLength);
		}
		return value;
	}
}
