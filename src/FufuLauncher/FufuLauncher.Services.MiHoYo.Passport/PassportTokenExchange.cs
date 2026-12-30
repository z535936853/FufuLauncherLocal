using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Models.MiHoYo.Identity;
using FufuLauncher.Models.MiHoYo.Passport;
using FufuLauncher.Services.MiHoYo.Networking;

namespace FufuLauncher.Services.MiHoYo.Passport;

internal sealed class PassportTokenExchange
{
	private const int LTokenType = 2;

	private const int CookieTokenType = 4;

	private readonly HttpClient _httpClient;

	private readonly string _lifecycleId = Convert.ToHexString(RandomNumberGenerator.GetBytes(5)).ToLowerInvariant();

	internal PassportTokenExchange(HttpClient httpClient)
	{
		_httpClient = httpClient;
	}

	internal async Task<Dictionary<string, string>?> ExchangeWebCookiesAsync(string stoken, string mid, string aid, DeviceIdentity device, CancellationToken token = default(CancellationToken))
	{
		string cookieToken = await GetCookieTokenAsync(stoken, mid, aid, device, token).ConfigureAwait(continueOnCapturedContext: false);
		if (cookieToken.Length == 0)
		{
			return null;
		}
		string text = await GetLTokenAsync(stoken, mid, aid, device, token).ConfigureAwait(continueOnCapturedContext: false);
		if (text.Length == 0)
		{
			return null;
		}
		Dictionary<string, string> cookies = new Dictionary<string, string>();
		AddToken(text, "ltoken", "ltuid", "ltmid_v2");
		AddToken(cookieToken, "cookie_token", "account_id", "account_mid_v2");
		return cookies;
		void AddToken(string value, string tokenName, string uidName, string midName)
		{
			string text2 = (value.StartsWith("v2_", StringComparison.Ordinal) ? "_v2" : "");
			cookies[tokenName + text2] = value;
			cookies[uidName + text2] = aid;
			if (text2.Length > 0)
			{
				cookies[midName] = mid;
			}
		}
	}

	internal async Task<string> GetLTokenAsync(string stoken, string mid, string aid, DeviceIdentity device, CancellationToken token = default(CancellationToken))
	{
		if (stoken.StartsWith("v2_", StringComparison.Ordinal))
		{
			return await ExchangeSessionTokenAsync(stoken, mid, aid, 2, device, token).ConfigureAwait(continueOnCapturedContext: false);
		}
		using HttpRequestMessage request = CreateLegacyRequest("https://passport-api.mihoyo.com/account/auth/api/getLTokenBySToken", stoken, mid, aid, device);
		LTokenWrapper lTokenWrapper = await SendAsync<LTokenWrapper>(request, "getLTokenBySToken", token).ConfigureAwait(continueOnCapturedContext: false);
		if (lTokenWrapper != null)
		{
			string.IsNullOrEmpty(lTokenWrapper.LToken);
		}
		return lTokenWrapper?.LToken ?? string.Empty;
	}

	internal async Task<string> GetCookieTokenAsync(string stoken, string mid, string aid, DeviceIdentity device, CancellationToken token = default(CancellationToken))
	{
		if (stoken.StartsWith("v2_", StringComparison.Ordinal))
		{
			return await ExchangeSessionTokenAsync(stoken, mid, aid, 4, device, token).ConfigureAwait(continueOnCapturedContext: false);
		}
		using HttpRequestMessage request = CreateLegacyRequest("https://passport-api.mihoyo.com/account/auth/api/getCookieAccountInfoBySToken", stoken, mid, aid, device);
		UidCookieToken uidCookieToken = await SendAsync<UidCookieToken>(request, "getCookieAccountInfoBySToken", token).ConfigureAwait(continueOnCapturedContext: false);
		if (uidCookieToken == null)
		{
			return string.Empty;
		}
		if (!string.IsNullOrEmpty(uidCookieToken.Uid) && uidCookieToken.Uid != aid)
		{
			return string.Empty;
		}
		string.IsNullOrEmpty(uidCookieToken.CookieToken);
		return uidCookieToken.CookieToken ?? string.Empty;
	}

	private async Task<string> ExchangeSessionTokenAsync(string stoken, string mid, string aid, int tokenType, DeviceIdentity device, CancellationToken token)
	{
		string step = ((tokenType == 2) ? "session_exchange_ltoken" : "session_exchange_cookie_token");
		string text = JsonSerializer.Serialize(new
		{
			dst_token_type = tokenType,
			src_token = new
			{
				token = stoken,
				token_type = 1
			},
			mid = mid
		});
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "https://passport-api.mihoyo.com/account/ma-cn-session/app/exchange")
		{
			Content = new StringContent(text, Encoding.UTF8, "application/json")
		};
		ApplySessionHeaders(request, text, device);
		LoginResult loginResult = await SendAsync<LoginResult>(request, step, token).ConfigureAwait(continueOnCapturedContext: false);
		if (loginResult == null)
		{
			return string.Empty;
		}
		if (loginResult.Token == null || string.IsNullOrWhiteSpace(loginResult.Token.Token))
		{
			return string.Empty;
		}
		if (loginResult.Token.TokenType != tokenType || !loginResult.Token.Token.StartsWith("v2_", StringComparison.Ordinal))
		{
			return string.Empty;
		}
		if (loginResult.UserInfo != null && ((!string.IsNullOrEmpty(loginResult.UserInfo.Aid) && loginResult.UserInfo.Aid != aid) || (!string.IsNullOrEmpty(loginResult.UserInfo.Mid) && loginResult.UserInfo.Mid != mid)))
		{
			return string.Empty;
		}
		return loginResult.Token.Token;
	}

	private void ApplySessionHeaders(HttpRequestMessage request, string body, DeviceIdentity device)
	{
		request.Headers.TryAddWithoutValidation("Accept", "application/json");
		request.Headers.TryAddWithoutValidation("User-Agent", "Mozilla/5.0 (Linux; Android 12; Unspecified Device) AppleWebKit/537.36 (KHTML, like Gecko) Version/4.0 Chrome/103.0.5060.129 Mobile Safari/537.36 miHoYoBBS/2.106.2");
		request.Headers.TryAddWithoutValidation("x-rpc-app_id", "bll8iq97cem8");
		request.Headers.TryAddWithoutValidation("x-rpc-app_version", "2.106.2");
		request.Headers.TryAddWithoutValidation("x-rpc-client_type", "2");
		request.Headers.TryAddWithoutValidation("x-rpc-game_biz", "bbs_cn");
		request.Headers.TryAddWithoutValidation("x-rpc-sdk_version", "2.44.0");
		request.Headers.TryAddWithoutValidation("x-rpc-account_version", "2.44.0");
		request.Headers.TryAddWithoutValidation("x-rpc-lifecycle_id", _lifecycleId);
		MiHoYoHeaderFactory.ApplyDeviceIdentityHeaders(request, device, device.DeviceId);
		request.Headers.TryAddWithoutValidation("DS", MiHoYoHeaderFactory.CalculateDs2("JwYDpKvLj6MrMqqYU6jTKF17KNO2PXoS", "", body));
	}

	private static HttpRequestMessage CreateLegacyRequest(string url, string stoken, string mid, string aid, DeviceIdentity device)
	{
		HttpRequestMessage httpRequestMessage = new HttpRequestMessage(HttpMethod.Get, url);
		MiHoYoHeaderFactory.ApplyCnPassportHeaders(httpRequestMessage, string.Empty, null, $"mid={mid}; stoken={stoken}; stuid={aid}", device);
		return httpRequestMessage;
	}

	private async Task<T?> SendAsync<T>(HttpRequestMessage request, string step, CancellationToken token) where T : class
	{
		using HttpResponseMessage response = await _httpClient.SendAsync(request, token).ConfigureAwait(continueOnCapturedContext: false);
		bool flag = response.Headers.Contains("x-rpc-aigis");
		if (!response.IsSuccessStatusCode || flag)
		{
			return null;
		}
		return await PassportHttpUtil.DeserializeExchangeAsync<T>(response, token).ConfigureAwait(continueOnCapturedContext: false);
	}
}
