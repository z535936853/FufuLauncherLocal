using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Services.MiHoYo.Networking;
using FufuLauncher.Services.MiHoYo.Transport;

namespace FufuLauncher.Services.MiHoYo.DailyNote;

public sealed class OverseaGameRecordClient
{
	private static readonly HttpClient _httpClient = new HttpClient(new HttpClientHandler
	{
		UseCookies = false
	})
	{
		Timeout = TimeSpan.FromSeconds(15.0)
	};

	private readonly string _deviceId = Guid.NewGuid().ToString();

	public async Task<DailyNoteCardData> GetDailyNoteAsync(string uid, string region, IReadOnlyDictionary<string, string> cookies, CancellationToken token = default(CancellationToken))
	{
		string roleQuery = "role_id=" + Uri.EscapeDataString(uid) + "&server=" + Uri.EscapeDataString(region);
		await GetAsync("https://bbs-api-os.hoyolab.com/game_record/app/genshin/api/index?" + roleQuery, roleQuery, cookies, token).ConfigureAwait(continueOnCapturedContext: false);
		return DailyNoteParser.Parse(await GetAsync("https://bbs-api-os.hoyolab.com/game_record/app/genshin/api/dailyNote?" + roleQuery, roleQuery, cookies, token).ConfigureAwait(continueOnCapturedContext: false));
	}

	private async Task<string> GetAsync(string url, string sortedQuery, IReadOnlyDictionary<string, string> cookies, CancellationToken token)
	{
		string value = BbsRequestBuilder.BuildCookieString(cookies, BbsRequestBuilder.CookieMode.Cookie);
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, url);
		request.Headers.TryAddWithoutValidation("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) miHoYoBBSOversea/2.54.0");
		request.Headers.TryAddWithoutValidation("Accept", "application/json");
		request.Headers.TryAddWithoutValidation("x-rpc-app_version", "2.54.0");
		request.Headers.TryAddWithoutValidation("x-rpc-client_type", "5");
		request.Headers.TryAddWithoutValidation("x-rpc-language", "zh-cn");
		request.Headers.TryAddWithoutValidation("x-rpc-device_id", _deviceId);
		if (!string.IsNullOrEmpty(value))
		{
			request.Headers.TryAddWithoutValidation("Cookie", value);
		}
		request.Headers.TryAddWithoutValidation("DS", MiHoYoHeaderFactory.CalculateDs2("h4c1d6ywfq5bsbnbhm1bzq7bxzzv6srt", sortedQuery));
		using HttpResponseMessage response = await _httpClient.SendAsync(request, token).ConfigureAwait(continueOnCapturedContext: false);
		return await response.Content.ReadAsStringAsync(token).ConfigureAwait(continueOnCapturedContext: false);
	}
}
