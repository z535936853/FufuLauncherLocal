using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Constants;
using FufuLauncher.Services.MiHoYo.Networking;

namespace FufuLauncher.Services;

internal sealed class MiyousheQrLoginService : IDisposable
{
	private readonly HttpClient _http;

	private readonly string _deviceId = Guid.NewGuid().ToString("N").Substring(0, 16)
		.ToUpperInvariant();

	private readonly string _deviceFp;

	internal MiyousheQrLoginService(HttpMessageHandler? handler = null)
	{
		_http = new HttpClient(handler ?? new HttpClientHandler
		{
			UseCookies = false,
			AllowAutoRedirect = false
		})
		{
			Timeout = TimeSpan.FromSeconds(20.0)
		};
		_deviceFp = Convert.ToHexString(MD5.HashData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(new
		{
			device_id = _deviceId,
			seed_id = Guid.NewGuid().ToString("N").Substring(0, 16),
			seed_time = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
			platform = "2",
			device_fp = "",
			app_name = "bbs_cn"
		})))).ToLowerInvariant();
	}

	internal async Task<MiyousheLoginQr> PrepareAsync(MiyousheLoginQr qr, CancellationToken cancellationToken)
	{
		if (qr.IsExpired)
		{
			throw new MiyousheQrException("MiyousheQr_Expired");
		}
		if (qr.GameBiz == null)
		{
			return qr;
		}
		string gameQrCodeScanUrl = ApiEndpoints.GetGameQrCodeScanUrl(qr.GameBiz);
		JsonElement value;
		JsonElement value2;
		string text = (((await PostAsync(gameQrCodeScanUrl, new
		{
			passport_app_id = "bll8iq97cem8",
			ticket = qr.Ticket,
			app_id = qr.AppId,
			device = _deviceId,
			ts = DateTimeOffset.UtcNow.ToUnixTimeSeconds()
		}, null, cancellationToken)).TryGetProperty("data", out value) && value.ValueKind == JsonValueKind.Object && value.TryGetProperty("passport_qr_url", out value2) && value2.ValueKind == JsonValueKind.String) ? value2.GetString() : null);
		if (text == null || !MiyousheLoginQr.TryParse(text, out MiyousheLoginQr qr2) || qr2.GameBiz != null)
		{
			throw new MiyousheQrException("MiyousheQr_Unsupported");
		}
		return qr2;
	}

	internal async Task ConfirmAsync(MiyousheLoginQr passport, IReadOnlyDictionary<string, string> cookies, Func<bool> isCurrentAccount, CancellationToken cancellationToken)
	{
		if (passport.GameBiz != null)
		{
			throw new MiyousheQrException("MiyousheQr_Unsupported");
		}
		string text = FindCookie(cookies, "stoken", "stoken_v2");
		string text2 = FindCookie(cookies, "mid", "account_mid_v2", "ltmid_v2");
		if (text.Length == 0 || text2.Length == 0 || !IsCookieValue(text) || !IsCookieValue(text2))
		{
			throw new MiyousheQrException("MiyousheQr_CredentialsMissing");
		}
		string cookie = "stoken=" + text + "; mid=" + text2;
		var body = new
		{
			ticket = passport.Ticket,
			token_types = new string[1] { passport.TokenTypes }
		};
		CheckAccountAndExpiry();
		await PostAsync("https://passport-api.mihoyo.com/account/ma-cn-passport/app/scanQRLogin", body, cookie, cancellationToken);
		CheckAccountAndExpiry();
		await PostAsync("https://passport-api.mihoyo.com/account/ma-cn-passport/app/confirmQRLogin", body, cookie, cancellationToken);
		void CheckAccountAndExpiry()
		{
			cancellationToken.ThrowIfCancellationRequested();
			if (!isCurrentAccount())
			{
				throw new MiyousheQrException("MiyousheQr_AccountChanged");
			}
			if (passport.IsExpired)
			{
				throw new MiyousheQrException("MiyousheQr_Expired");
			}
		}
	}

	private async Task<JsonElement> PostAsync(string url, object body, string? cookie, CancellationToken cancellationToken)
	{
		string text = JsonSerializer.Serialize(body);
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, url)
		{
			Content = new StringContent(text, Encoding.UTF8, "application/json")
		};
		request.Headers.TryAddWithoutValidation("x-rpc-app_id", "bll8iq97cem8");
		request.Headers.TryAddWithoutValidation("x-rpc-device_id", _deviceId);
		if (cookie != null)
		{
			request.Headers.TryAddWithoutValidation("Cookie", cookie);
			request.Headers.TryAddWithoutValidation("User-Agent", "Mozilla/5.0 miHoYoBBS/2.90.1 Capture/2.2.0");
			request.Headers.TryAddWithoutValidation("Accept", "*/*");
			request.Headers.TryAddWithoutValidation("Accept-Language", "zh-cn");
			request.Headers.TryAddWithoutValidation("x-rpc-client_type", "2");
			request.Headers.TryAddWithoutValidation("x-rpc-app_version", "2.90.1");
			request.Headers.TryAddWithoutValidation("x-rpc-device_fp", _deviceFp);
			request.Headers.TryAddWithoutValidation("x-rpc-game_biz", "bbs_cn");
			request.Headers.TryAddWithoutValidation("x-rpc-sdk_version", "2.90.1");
			request.Headers.TryAddWithoutValidation("x-rpc-account_version", "2.90.1");
			request.Headers.TryAddWithoutValidation("x-rpc-device_model", "Mi 14");
			request.Headers.TryAddWithoutValidation("x-rpc-device_name", "Mihoyo Capture");
			request.Headers.TryAddWithoutValidation("DS", MiHoYoHeaderFactory.CalculateDsGen2("dDIQHbKOdaPaLuvQKVzUzqdeCaxjtaPV", text));
		}
		using HttpResponseMessage response = await _http.SendAsync(request, cancellationToken);
		if (!response.IsSuccessStatusCode)
		{
			throw new MiyousheQrException("MiyousheQr_HttpError", (int)response.StatusCode);
		}
		using JsonDocument jsonDocument = JsonDocument.Parse(await response.Content.ReadAsStringAsync(cancellationToken));
		if (!jsonDocument.RootElement.TryGetProperty("retcode", out var value) || !value.TryGetInt32(out var value2))
		{
			throw new MiyousheQrException("MiyousheQr_ResponseError");
		}
		if (value2 != 0)
		{
			throw new MiyousheQrException("MiyousheQr_Rejected", value2);
		}
		return jsonDocument.RootElement.Clone();
	}

	private static string FindCookie(IReadOnlyDictionary<string, string> cookies, params string[] keys)
	{
		string value;
		return keys.Select((string k) => (!cookies.TryGetValue(k, out value)) ? "" : value).FirstOrDefault((string v) => !string.IsNullOrWhiteSpace(v)) ?? "";
	}

	private static bool IsCookieValue(string value)
	{
		return value.All((char c) => c >= '!' && c <= '~' && c != ';');
	}

	public void Dispose()
	{
		_http.Dispose();
	}
}
