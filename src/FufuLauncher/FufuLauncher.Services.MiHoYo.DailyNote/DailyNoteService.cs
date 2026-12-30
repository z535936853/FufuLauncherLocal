using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using FufuLauncher.Models;
using FufuLauncher.Models.MiHoYo;
using FufuLauncher.Models.MiHoYo.Identity;
using FufuLauncher.Services.MiHoYo.Networking;
using FufuLauncher.Services.MiHoYo.Record;
using FufuLauncher.Services.MiHoYo.Transport;

namespace FufuLauncher.Services.MiHoYo.DailyNote;

public sealed class DailyNoteService
{
	private const string RecordApiBase = "https://api-takumi-record.mihoyo.com/game_record/app/genshin";

	private const string DailyNotePath = "/api/dailyNote";

	private const string WidgetPath = "/aapi/widget/v2?game_id=2";

	private const string Page = "v6.6.1-gr-cn_#/ys";

	private static readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

	private static readonly HttpClient SharedHttpClient = new HttpClient(new HttpClientHandler
	{
		UseCookies = false
	})
	{
		Timeout = TimeSpan.FromSeconds(15.0)
	};

	private readonly HttpClient _httpClient;

	private readonly Func<TokenRefreshService> _createTokenRefreshService;

	private readonly AccountIdentityService _identityService;

	private readonly OverseaGameRecordClient _overseaGameRecordClient = new OverseaGameRecordClient();

	private readonly GameRecordWarmUpService _warmUpService = App.GetService<GameRecordWarmUpService>();

	public DailyNoteService()
		: this(SharedHttpClient, () => new TokenRefreshService())
	{
	}

	internal DailyNoteService(HttpClient httpClient, Func<TokenRefreshService> createTokenRefreshService)
	{
		_httpClient = httpClient;
		_createTokenRefreshService = createTokenRefreshService;
		_identityService = App.GetService<AccountIdentityService>() ?? throw new InvalidOperationException("DailyNote_NoIdentityService".GetLocalized());
	}

	public async Task<DailyNoteCardData> GetDailyNoteAsync(string roleId, string server, string? accountId = null)
	{
		await _semaphore.WaitAsync();
		AccountManager accountManager;
		string activeId;
		AccountContext ctx;
		bool refreshAttempted;
		try
		{
			accountManager = App.GetService<AccountManager>();
			activeId = accountId ?? accountManager.ActiveAccountId ?? throw new InvalidOperationException("DailyNote_NoActiveAccount".GetLocalized());
			ctx = await _identityService.BuildAsync(activeId);
			if (ctx.Cookies.Count == 0)
			{
				throw new InvalidOperationException("DailyNote_CannotLoadCookie".GetLocalized());
			}
			if (ServerRegion.IsOversea(server))
			{
				return await _overseaGameRecordClient.GetDailyNoteAsync(roleId, server, ctx.Cookies);
			}
			string playerQuery = "role_id=" + Uri.EscapeDataString(roleId) + "&server=" + Uri.EscapeDataString(server);
			refreshAttempted = false;
			await _warmUpService.TryWarmUpAsync(ctx, roleId, server);
			string json = await RequestWithRefreshAsync((AccountContext context) => RequestAsync("https://api-takumi-record.mihoyo.com/game_record/app/genshin/api/dailyNote?" + playerQuery, context, null));
			var (retcode, message) = ParseResponse(json);
			if (retcode == 1034)
			{
				string text = await RequestWithRefreshAsync((AccountContext context) => TrySolveChallengeAsync(playerQuery, context, json));
				var (num, text2) = ParseResponse(text);
				if (num == 0)
				{
					json = text;
					int num2 = num;
					string text3 = text2;
					message = text3;
					retcode = num2;
				}
			}
			if (retcode == 5003 || retcode == 1034)
			{
				json = await RequestWithRefreshAsync(RequestWidgetAsync);
				(retcode, message) = ParseResponse(json);
				if (retcode == 0 && !GameRoleResponseValidator.MatchesWidget(json, roleId, server))
				{
					throw new InvalidOperationException("GameRole_WidgetMismatch".GetLocalized());
				}
			}
			if (retcode != 0)
			{
				throw new DailyNoteApiException(retcode, string.Format("DailyNote_FetchFailed".GetLocalized(), message, retcode));
			}
			return DailyNoteParser.Parse(json);
		}
		finally
		{
			_semaphore.Release();
		}
		async Task<string> RequestWithRefreshAsync(Func<AccountContext, Task<string>> send)
		{
			string response = await send(ctx);
			if (refreshAttempted || !MiyousheCheckinGame.IsLoginExpired(ParseResponse(response).Retcode))
			{
				return response;
			}
			refreshAttempted = true;
			AccountContext accountContext = await RefreshCookiesAsync(accountManager, activeId);
			if (accountContext == null)
			{
				return response;
			}
			ctx = accountContext;
			return await send(ctx);
		}
	}

	private async Task<AccountContext?> RefreshCookiesAsync(AccountManager accountManager, string activeId)
	{
		Dictionary<string, string> currentCookies = await accountManager.LoadCookiesAsync(activeId);
		if (currentCookies == null || currentCookies.Count == 0)
		{
			return null;
		}
		using TokenRefreshService refreshService = _createTokenRefreshService();
		Dictionary<string, string> dictionary = await refreshService.RefreshCookieAsync(currentCookies, FufuLauncher.Models.MiHoYo.Identity.ServerType.Cn, isManual: false, forceRefresh: true);
		if (dictionary == null || dictionary.Count == 0)
		{
			return null;
		}
		await accountManager.UpdateCookiesAsync(activeId, currentCookies, dictionary);
		return await _identityService.BuildAsync(activeId);
	}

	private async Task<string> TrySolveChallengeAsync(string playerQuery, AccountContext ctx, string fallback)
	{
		object obj = await App.GetService<ILocalSettingsService>().ReadSettingAsync("IsCaptchaPopupDisabled");
		if (obj != null && Convert.ToBoolean(obj))
		{
			return fallback;
		}
		string text = await new GeetestService().TryVerifyForDailyNoteAsync(ctx);
		if (string.IsNullOrEmpty(text))
		{
			return fallback;
		}
		return await RequestAsync("https://api-takumi-record.mihoyo.com/game_record/app/genshin/api/dailyNote?" + playerQuery, ctx, text);
	}

	private async Task<string> RequestWidgetAsync(AccountContext ctx)
	{
		string text = "https://api-takumi-record.mihoyo.com/game_record/app/genshin/aapi/widget/v2?game_id=2";
		string cookie = BbsRequestBuilder.BuildCookieString(ctx.Cookies, BbsRequestBuilder.CookieMode.SToken);
		using HttpRequestMessage req = new HttpRequestMessage(HttpMethod.Get, text);
		MiHoYoHeaderFactory.ApplyGameRecordHeaders(req, new GameRecordHeaderOptions("2.112.0", ctx.UserAgent.Mobile, ctx.Device.BbsDeviceId, ctx.Device.DeviceFp, Uri.EscapeDataString(ctx.Device.DeviceName), ctx.Device.SysVersion, cookie, "t0qEgfub6cvueAPgR5m9aQWWVciEer7v", SortedQuery(text), "", null, null, null, null, "v6.6.1-gr-cn_#/ys"));
		req.Headers.Add("Accept-Language", "zh-CN,zh;q=0.9,en-US;q=0.8,en;q=0.7");
		using HttpResponseMessage resp = await _httpClient.SendAsync(req);
		return await resp.Content.ReadAsStringAsync();
	}

	private async Task<string> RequestAsync(string apiUrl, AccountContext ctx, string? challenge)
	{
		string cookie = BbsRequestBuilder.BuildCookieString(ctx.Cookies, BbsRequestBuilder.CookieMode.CnWeb);
		using HttpRequestMessage req = new HttpRequestMessage(HttpMethod.Get, apiUrl);
		MiHoYoHeaderFactory.ApplyGameRecordHeaders(req, new GameRecordHeaderOptions("2.112.0", ctx.UserAgent.Mobile, ctx.Device.BbsDeviceId, ctx.Device.DeviceFp, Uri.EscapeDataString(ctx.Device.DeviceName), ctx.Device.SysVersion, cookie, "xV8v4Qu54lUKrEYFZkJhB8cuOh9Asafs", SortedQuery(apiUrl), "", challenge, null, null, "v6.6.1-gr-cn", "v6.6.1-gr-cn_#/ys"));
		req.Headers.Add("Accept-Language", "zh-CN,zh;q=0.9,en-US;q=0.8,en;q=0.7");
		using HttpResponseMessage resp = await _httpClient.SendAsync(req);
		return await resp.Content.ReadAsStringAsync();
	}

	private static string SortedQuery(string url)
	{
		return string.Join("&", new Uri(url).Query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries).OrderBy<string, string>((string s) => s, StringComparer.Ordinal));
	}

	private static (int Retcode, string Message) ParseResponse(string json)
	{
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(json);
			JsonElement rootElement = jsonDocument.RootElement;
			JsonElement value;
			int item = (rootElement.TryGetProperty("retcode", out value) ? value.GetInt32() : (-1));
			JsonElement value2;
			string item2 = (rootElement.TryGetProperty("message", out value2) ? (value2.GetString() ?? "Status_UnknownError".GetLocalized()) : "Status_UnknownError".GetLocalized());
			return (Retcode: item, Message: item2);
		}
		catch (JsonException)
		{
			return (Retcode: -1, Message: "Status_UnknownError".GetLocalized());
		}
	}
}
