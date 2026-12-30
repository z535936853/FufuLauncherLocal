using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Models.MiHoYo.Identity;
using FufuLauncher.Models.MiHoYo.Passport;
using FufuLauncher.Services.MiHoYo.Networking;

namespace FufuLauncher.Services.MiHoYo.Passport;

public sealed class PassportClient
{
	private const string AigisHeader = "X-Rpc-Aigis";

	private static readonly HttpClient SharedHttpClient = new HttpClient(new HttpClientHandler
	{
		UseCookies = false
	})
	{
		Timeout = TimeSpan.FromSeconds(30.0)
	};

	private readonly HttpClient _httpClient;

	private readonly PassportTokenExchange _tokenExchange;

	private readonly Func<CancellationToken, Task<DeviceIdentity>> _getDevice;

	public PassportClient(AccountIdentityService identity)
		: this(SharedHttpClient, identity.GetDeviceAsync)
	{
	}

	internal PassportClient(HttpClient httpClient, Func<CancellationToken, Task<DeviceIdentity>> getDevice)
	{
		_httpClient = httpClient;
		_tokenExchange = new PassportTokenExchange(httpClient);
		_getDevice = getDevice;
	}

	internal Task<DeviceIdentity> GetDeviceAsync(CancellationToken token = default(CancellationToken))
	{
		return _getDevice(token);
	}

	public async Task<(string? Aigis, PassportResponse<MobileCaptcha> Response)> CreateLoginCaptchaAsync(string mobile, string? aigis, CancellationToken token = default(CancellationToken))
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>
		{
			["area_code"] = PassportRsaCrypto.EncryptCn("+86"),
			["mobile"] = PassportRsaCrypto.EncryptCn(mobile)
		};
		HttpMethod post = HttpMethod.Post;
		Dictionary<string, string> data = dictionary;
		using HttpRequestMessage request = CreateCnJsonRequest(post, "https://passport-api.mihoyo.com/account/ma-cn-verifier/verifier/createLoginCaptcha", data, aigis, await GetDeviceAsync(token).ConfigureAwait(continueOnCapturedContext: false));
		using HttpResponseMessage response = await _httpClient.SendAsync(request, token).ConfigureAwait(continueOnCapturedContext: false);
		PassportResponse<MobileCaptcha> item = await PassportHttpUtil.DeserializeAsync<MobileCaptcha>(response, token).ConfigureAwait(continueOnCapturedContext: false);
		return (Aigis: PassportHttpUtil.GetSingleHeader(response, "X-Rpc-Aigis"), Response: item);
	}

	public async Task<PassportResponse<LoginResult>> LoginByMobileCaptchaAsync(string actionType, string mobile, string captcha, string? aigis, CancellationToken token = default(CancellationToken))
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>
		{
			["area_code"] = PassportRsaCrypto.EncryptCn("+86"),
			["action_type"] = actionType,
			["captcha"] = captcha,
			["mobile"] = PassportRsaCrypto.EncryptCn(mobile)
		};
		HttpMethod post = HttpMethod.Post;
		Dictionary<string, string> data = dictionary;
		using HttpRequestMessage request = CreateCnJsonRequest(post, "https://passport-api.mihoyo.com/account/ma-cn-passport/app/loginByMobileCaptcha", data, aigis, await GetDeviceAsync(token).ConfigureAwait(continueOnCapturedContext: false));
		using HttpResponseMessage response = await _httpClient.SendAsync(request, token).ConfigureAwait(continueOnCapturedContext: false);
		return await PassportHttpUtil.DeserializeAsync<LoginResult>(response, token).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task<string> GetLTokenBySTokenAsync(string stoken, string mid, string aid, CancellationToken token = default(CancellationToken))
	{
		DeviceIdentity device = await GetDeviceAsync(token).ConfigureAwait(continueOnCapturedContext: false);
		return await _tokenExchange.GetLTokenAsync(stoken, mid, aid, device, token).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task<string> GetCookieAccountInfoBySTokenAsync(string stoken, string mid, string aid, CancellationToken token = default(CancellationToken))
	{
		DeviceIdentity device = await GetDeviceAsync(token).ConfigureAwait(continueOnCapturedContext: false);
		return await _tokenExchange.GetCookieTokenAsync(stoken, mid, aid, device, token).ConfigureAwait(continueOnCapturedContext: false);
	}

	internal Task<Dictionary<string, string>?> ExchangeWebCookiesAsync(string stoken, string mid, string aid, DeviceIdentity device, CancellationToken token = default(CancellationToken))
	{
		return _tokenExchange.ExchangeWebCookiesAsync(stoken, mid, aid, device, token);
	}

	private static HttpRequestMessage CreateCnJsonRequest(HttpMethod method, string url, Dictionary<string, string> data, string? aigis, DeviceIdentity device)
	{
		string text = JsonSerializer.Serialize(data);
		HttpRequestMessage obj = new HttpRequestMessage(method, url)
		{
			Content = new StringContent(text, Encoding.UTF8, "application/json")
		};
		MiHoYoHeaderFactory.ApplyCnPassportHeaders(obj, text, aigis, null, device);
		return obj;
	}
}
