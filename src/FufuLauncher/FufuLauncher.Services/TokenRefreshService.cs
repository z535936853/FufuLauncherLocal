using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Messaging;
using FufuLauncher.Helpers;
using FufuLauncher.Messages;
using FufuLauncher.Models;
using FufuLauncher.Models.MiHoYo.Identity;
using FufuLauncher.Services.MiHoYo.Networking;
using FufuLauncher.Services.MiHoYo.Passport;

namespace FufuLauncher.Services;

public class TokenRefreshService : IDisposable
{
	private readonly HttpClient _httpClient;

	private readonly PassportClient _passportClient;

	private readonly OverseaPassportClient _overseaPassportClient;

	public TokenRefreshService()
		: this(new HttpClient(new HttpClientHandler
		{
			UseCookies = false
		})
		{
			Timeout = TimeSpan.FromSeconds(30.0)
		}, App.GetService<PassportClient>(), App.GetService<OverseaPassportClient>())
	{
	}

	internal TokenRefreshService(HttpClient httpClient, PassportClient passportClient, OverseaPassportClient overseaPassportClient)
	{
		_httpClient = httpClient;
		_passportClient = passportClient;
		_overseaPassportClient = overseaPassportClient;
	}

	public async Task<Dictionary<string, string>?> RefreshCookieAsync(Dictionary<string, string> currentCookies, FufuLauncher.Models.MiHoYo.Identity.ServerType serverType, bool isManual = false, bool forceRefresh = false)
	{
		_ = 3;
		try
		{
			if ((uint)serverType > 1u)
			{
				return null;
			}
			if (currentCookies == null || currentCookies.Count == 0)
			{
				if (isManual)
				{
					SendErrorNotification("Token_InvalidCookie".GetLocalized());
				}
				return null;
			}
			string stoken = ReadCookie(currentCookies, "stoken", "stoken_v2");
			string mid = ReadCookie(currentCookies, "mid", "account_mid_v2", "ltmid_v2");
			if (stoken == null || mid == null)
			{
				if (isManual)
				{
					SendErrorNotification("Token_MissingStokenOrMid".GetLocalized());
				}
				return null;
			}
			string uid = ReadCookie(currentCookies, "stuid", "ltuid", "ltuid_v2", "account_id", "account_id_v2");
			if (uid == null)
			{
				if (isManual)
				{
					SendErrorNotification("Token_InvalidCookie".GetLocalized());
				}
				return null;
			}
			DeviceIdentity device = null;
			if (serverType == FufuLauncher.Models.MiHoYo.Identity.ServerType.Cn)
			{
				device = await _passportClient.GetDeviceAsync();
				if (!isManual && !forceRefresh && await CheckCookieValidAsync(currentCookies, device) != false)
				{
					return null;
				}
			}
			if (isManual)
			{
				WeakReferenceMessenger.Default.Send(new NotificationMessage("Token_RefreshTitle".GetLocalized(), "Token_ManualRefreshProgress".GetLocalized(), NotificationType.Warning, 3000));
			}
			Dictionary<string, string> dictionary = ((serverType != FufuLauncher.Models.MiHoYo.Identity.ServerType.Os) ? (await _passportClient.ExchangeWebCookiesAsync(stoken, mid, uid, device)) : (await _overseaPassportClient.ExchangeWebCookiesAsync(stoken, mid, uid)));
			Dictionary<string, string> dictionary2 = dictionary;
			if (dictionary2 == null)
			{
				if (isManual)
				{
					SendErrorNotification("Token_GetNewCookieFailed".GetLocalized());
				}
				return null;
			}
			Dictionary<string, string> dictionary3 = new Dictionary<string, string>(currentCookies);
			string[] array = new string[10] { "ltoken", "ltuid", "ltoken_v2", "ltuid_v2", "ltmid_v2", "cookie_token", "account_id", "cookie_token_v2", "account_id_v2", "account_mid_v2" };
			foreach (string key in array)
			{
				dictionary3.Remove(key);
			}
			foreach (KeyValuePair<string, string> item in dictionary2)
			{
				item.Deconstruct(out var key2, out var value);
				string key3 = key2;
				string value2 = value;
				dictionary3[key3] = value2;
			}
			dictionary3["stuid"] = uid;
			dictionary3["mid"] = mid;
			if (isManual)
			{
				WeakReferenceMessenger.Default.Send(new NotificationMessage("Token_RefreshTitle".GetLocalized(), "Token_ManualRefreshDone".GetLocalized(), NotificationType.Success, 3000));
			}
			return dictionary3;
		}
		catch (Exception ex)
		{
			if (isManual)
			{
				SendErrorNotification(string.Format("Token_RefreshException".GetLocalized(), ex.Message));
			}
			return null;
		}
	}

	private void SendErrorNotification(string message)
	{
		WeakReferenceMessenger.Default.Send(new NotificationMessage("Token_RefreshFailed".GetLocalized(), message, NotificationType.Error, 4000));
	}

	private async Task<bool?> CheckCookieValidAsync(IReadOnlyDictionary<string, string> cookies, DeviceIdentity device)
	{
		string text = BuildCredentialCookie(cookies, "ltoken", "ltuid", "ltmid_v2");
		string cookieTokenCookie = BuildCredentialCookie(cookies, "cookie_token", "account_id", "account_mid_v2");
		if (text == null || cookieTokenCookie == null)
		{
			return false;
		}
		bool? ltokenValid = await CheckCredentialValidAsync("https://api-takumi.mihoyo.com/binding/api/getUserGameRolesByCookie", text, device);
		if (ltokenValid == false)
		{
			return false;
		}
		bool? flag = await CheckCredentialValidAsync("https://passport-api.mihoyo.com/binding/api/getUserGameRolesByCookieToken", cookieTokenCookie, device);
		if (flag == false)
		{
			return false;
		}
		return (ltokenValid == true && flag == true) ? new bool?(true) : ((bool?)null);
	}

	private static string? BuildCredentialCookie(IReadOnlyDictionary<string, string> cookies, string tokenName, string uidName, string midName)
	{
		string text = ReadCookie(cookies, tokenName);
		string text2 = ReadCookie(cookies, uidName);
		if (text != null && text2 != null)
		{
			return $"{tokenName}={text}; {uidName}={text2}";
		}
		text = ReadCookie(cookies, tokenName + "_v2");
		text2 = ReadCookie(cookies, uidName + "_v2");
		if (text == null || text2 == null)
		{
			return null;
		}
		string text3 = $"{tokenName}_v2={text}; {uidName}_v2={text2}";
		string text4 = ReadCookie(cookies, midName, "mid");
		if (text4 != null)
		{
			return $"{text3}; {midName}={text4}";
		}
		return text3;
	}

	private async Task<bool?> CheckCredentialValidAsync(string url, string cookie, DeviceIdentity device)
	{
		_ = 1;
		try
		{
			using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, url);
			request.Headers.TryAddWithoutValidation("Accept", "application/json, text/plain, */*");
			request.Headers.TryAddWithoutValidation("DS", MiHoYoHeaderFactory.CalculateDs2("xV8v4Qu54lUKrEYFZkJhB8cuOh9Asafs"));
			request.Headers.TryAddWithoutValidation("x-rpc-channel", "miyousheluodi");
			request.Headers.TryAddWithoutValidation("Origin", "https://act.mihoyo.com");
			request.Headers.TryAddWithoutValidation("x-rpc-app_version", "2.93.1");
			request.Headers.TryAddWithoutValidation("x-rpc-client_type", "5");
			request.Headers.TryAddWithoutValidation("Referer", "https://act.mihoyo.com/");
			request.Headers.TryAddWithoutValidation("Cookie", cookie);
			MiHoYoHeaderFactory.ApplyDeviceIdentityHeaders(request, device, device.BbsDeviceId);
			request.Headers.TryAddWithoutValidation("User-Agent", "Mozilla/5.0 (Linux; Android 12; Unspecified Device) AppleWebKit/537.36 (KHTML, like Gecko) Version/4.0 Chrome/103.0.5060.129 Mobile Safari/537.36 miHoYoBBS/2.93.1");
			using HttpResponseMessage response = await _httpClient.SendAsync(request);
			if (!response.IsSuccessStatusCode)
			{
				return null;
			}
			using JsonDocument jsonDocument = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
			if (jsonDocument.RootElement.ValueKind != JsonValueKind.Object || !jsonDocument.RootElement.TryGetProperty("retcode", out var value) || value.ValueKind != JsonValueKind.Number || !value.TryGetInt32(out var value2))
			{
				return null;
			}
			if (MiyousheCheckinGame.IsLoginExpired(value2))
			{
				return false;
			}
			if (value2 == 0 && jsonDocument.RootElement.TryGetProperty("data", out var value3) && value3.ValueKind == JsonValueKind.Object && value3.TryGetProperty("list", out var value4) && value4.ValueKind == JsonValueKind.Array)
			{
				return true;
			}
		}
		catch (Exception)
		{
		}
		return null;
	}

	private static string? ReadCookie(IReadOnlyDictionary<string, string> cookies, params string[] names)
	{
		foreach (string key in names)
		{
			if (cookies.TryGetValue(key, out string value) && !string.IsNullOrWhiteSpace(value))
			{
				return value;
			}
		}
		return null;
	}

	public void Dispose()
	{
		_httpClient.Dispose();
	}
}
