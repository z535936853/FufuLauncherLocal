using System;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Helpers;
using FufuLauncher.Models.Genshin;

namespace FufuLauncher.Services;

public class GenshinApiClient
{
	private readonly HttpClient _httpClient;

	private const string CnAppVersion = "2.90.1";

	private const string OsAppVersion = "3.13.0";

	private const string CnUserAgent = "Mozilla/5.0 (Linux; Android 13; Pixel 5 Build/TQ3A.230901.001; wv) AppleWebKit/537.36 (KHTML, like Gecko) Version/4.0 Chrome/118.0.0.0 Mobile Safari/537.36 miHoYoBBS/2.90.1";

	private const string OsUserAgent = "Mozilla/5.0 (Linux; Android 13; Pixel 5) AppleWebKit/537.36 (KHTML, like Gecko) Version/4.0 Chrome/118.0.0.0 Mobile Safari/537.36 miHoYoBBSOversea/3.13.0";

	private const string CnSalt = "xV8v4Qu54lUKrEYFZkJhB8cuOh9Asafs";

	private const string OsSalt = "h4c1d6ywfq5bsbnbhm1bzq7bxzzv6srt";

	private readonly string _deviceId = Guid.NewGuid().ToString("D");

	public GenshinApiClient(HttpClient? httpClient = null)
	{
		_httpClient = httpClient ?? new HttpClient();
	}

	public async Task<TravelersDiarySummary> GetTravelersDiarySummaryAsync(string uid, string cookie, string region, int month = 0, CancellationToken cancellationToken = default(CancellationToken))
	{
		bool flag = region.StartsWith("os_");
		HttpRequestMessage httpRequestMessage = CreateRequest(url: (!flag) ? $"{"https://hk4e-api.mihoyo.com/event/ys_ledger/monthInfo"}?month={month}&bind_uid={uid}&bind_region={region}&bbs_presentation_style=fullscreen&bbs_auth_required=true&utm_source=bbs&utm_medium=mys&utm_campaign=icon" : $"{"https://sg-hk4e-api.hoyolab.com/event/ysledgeros/month_info"}?month={month}&region={region}&uid={uid}&lang=zh-cn", method: HttpMethod.Get, cookie: cookie, isOs: flag);
		httpRequestMessage.Headers.Add("X-Requested-With", flag ? "com.mihoyo.hoyolab" : "com.mihoyo.hyperion");
		return await SendAsync<TravelersDiarySummary>(httpRequestMessage, cancellationToken);
	}

	private HttpRequestMessage CreateRequest(HttpMethod method, string url, string cookie, bool isOs)
	{
		HttpRequestMessage httpRequestMessage = new HttpRequestMessage(method, url);
		httpRequestMessage.Headers.Add("Cookie", cookie);
		httpRequestMessage.Headers.Add("x-rpc-app_version", isOs ? "3.13.0" : "2.90.1");
		httpRequestMessage.Headers.Add("x-rpc-client_type", "5");
		httpRequestMessage.Headers.Add("x-rpc-device_id", _deviceId);
		httpRequestMessage.Headers.Add("DS", CreateSecret2(url, isOs));
		httpRequestMessage.Headers.Add("Referer", isOs ? "https://act.hoyolab.com/" : "https://webstatic.mihoyo.com/");
		httpRequestMessage.Headers.UserAgent.ParseAdd(isOs ? "Mozilla/5.0 (Linux; Android 13; Pixel 5) AppleWebKit/537.36 (KHTML, like Gecko) Version/4.0 Chrome/118.0.0.0 Mobile Safari/537.36 miHoYoBBSOversea/3.13.0" : "Mozilla/5.0 (Linux; Android 13; Pixel 5 Build/TQ3A.230901.001; wv) AppleWebKit/537.36 (KHTML, like Gecko) Version/4.0 Chrome/118.0.0.0 Mobile Safari/537.36 miHoYoBBS/2.90.1");
		return httpRequestMessage;
	}

	private async Task<T> SendAsync<T>(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		string json = await (await _httpClient.SendAsync(request, cancellationToken)).Content.ReadAsStringAsync(cancellationToken);
		JsonSerializerOptions options = new JsonSerializerOptions
		{
			PropertyNameCaseInsensitive = true,
			NumberHandling = JsonNumberHandling.AllowReadingFromString
		};
		using JsonDocument jsonDocument = JsonDocument.Parse(json);
		JsonElement value2;
		if (jsonDocument.RootElement.TryGetProperty("retcode", out var value) && TryReadRetcode(value, out var retcode) && retcode != 0)
		{
			throw new InvalidOperationException((jsonDocument.RootElement.TryGetProperty("message", out value2) ? value2.GetString() : "Status_RequestFailed".GetLocalized()) ?? "Status_RequestFailed".GetLocalized());
		}
		T val = JsonSerializer.Deserialize<T>(json, options);
		return (val != null) ? val : Activator.CreateInstance<T>();
	}

	private static bool TryReadRetcode(JsonElement element, out int retcode)
	{
		if (element.ValueKind == JsonValueKind.Number)
		{
			return element.TryGetInt32(out retcode);
		}
		if (element.ValueKind == JsonValueKind.String)
		{
			return int.TryParse(element.GetString(), out retcode);
		}
		retcode = 0;
		return false;
	}

	private string CreateSecret2(string url, bool isOs)
	{
		string value = (isOs ? "h4c1d6ywfq5bsbnbhm1bzq7bxzzv6srt" : "xV8v4Qu54lUKrEYFZkJhB8cuOh9Asafs");
		string value2 = DateTimeOffset.Now.ToUnixTimeSeconds().ToString();
		string value3 = new Random().Next(100000, 200000).ToString();
		string s = $"salt={value}&t={value2}&r={value3}&b=&q=";
		using MD5 mD = MD5.Create();
		string value4 = Convert.ToHexString(mD.ComputeHash(Encoding.UTF8.GetBytes(s))).ToLower();
		return $"{value2},{value3},{value4}";
	}
}
