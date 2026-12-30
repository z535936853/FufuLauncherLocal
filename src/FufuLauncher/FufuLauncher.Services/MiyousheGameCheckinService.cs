using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Helpers;
using FufuLauncher.Models;
using MihoyoBBS;

namespace FufuLauncher.Services;

public sealed class MiyousheGameCheckinService : IDisposable
{
	private sealed class CheckinSession
	{
		private readonly object _refreshLock;

		private string _cookie;

		private Task<bool>? _refreshTask;

		public string DeviceId { get; }

		public CheckinSession(string cookie, Func<Task<string?>> refreshCookie)
		{
			_003CrefreshCookie_003EP = refreshCookie;
			_refreshLock = new object();
			_cookie = cookie;
			DeviceId = Tools.GetDeviceId(cookie);
			base._002Ector();
		}

		public async Task<string> GetCookieAsync()
		{
			Task<bool> refreshTask;
			lock (_refreshLock)
			{
				refreshTask = _refreshTask;
			}
			if (refreshTask != null)
			{
				await refreshTask;
			}
			lock (_refreshLock)
			{
				return _cookie;
			}
		}

		public Task<bool> RefreshAsync(string rejectedCookie)
		{
			TaskCompletionSource<bool> taskCompletionSource = null;
			Task<bool> refreshTask;
			lock (_refreshLock)
			{
				if (_cookie != rejectedCookie)
				{
					return Task.FromResult(result: true);
				}
				if (_refreshTask == null)
				{
					taskCompletionSource = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
					_refreshTask = taskCompletionSource.Task;
				}
				refreshTask = _refreshTask;
			}
			if (taskCompletionSource != null)
			{
				CompleteRefreshAsync(taskCompletionSource);
			}
			return refreshTask;
		}

		private async Task CompleteRefreshAsync(TaskCompletionSource<bool> completion)
		{
			try
			{
				string text = await _003CrefreshCookie_003EP();
				bool flag = !string.IsNullOrWhiteSpace(text);
				if (flag)
				{
					lock (_refreshLock)
					{
						_cookie = text;
					}
				}
				completion.SetResult(flag);
			}
			catch (Exception exception)
			{
				completion.SetException(exception);
			}
		}
	}

	private sealed record CheckinResponse<T>(int RetCode, string Message, T? Data, bool RateLimited = false, TimeSpan? RetryAfter = null);

	private const int MaxConcurrentGames = 3;

	private const int MaxRateLimitRetries = 2;

	private readonly HttpClient _httpClient;

	private readonly Func<Task> _delay;

	private readonly Func<TimeSpan, Task> _requestDelay;

	private readonly TimeProvider _clock;

	public MiyousheGameCheckinService()
		: this(new HttpClient(new HttpClientHandler
		{
			UseCookies = false,
			AutomaticDecompression = (DecompressionMethods.GZip | DecompressionMethods.Deflate)
		})
		{
			Timeout = TimeSpan.FromSeconds(30.0)
		}, () => Task.Delay(Random.Shared.Next(2000, 5000)))
	{
	}

	internal MiyousheGameCheckinService(HttpClient httpClient, Func<Task> delay, Func<TimeSpan, Task>? requestDelay = null, TimeProvider? clock = null)
	{
		_httpClient = httpClient;
		_delay = delay;
		_requestDelay = requestDelay ?? ((Func<TimeSpan, Task>)((TimeSpan duration) => Task.Delay(duration)));
		_clock = clock ?? TimeProvider.System;
	}

	public async Task<List<MiyousheRoleCheckinResult>> ExecuteAsync(AccountCredentials account, ISet<string> disabledUids, Func<Task<string?>> refreshCookie, IProgress<string>? progress = null, ISet<string>? enabledGames = null)
	{
		MiyousheRequestPacer pacer = new MiyousheRequestPacer(_clock, _requestDelay);
		try
		{
			CheckinSession session = new CheckinSession(account.Cookie, refreshCookie);
			List<MiyousheRoleCheckinResult> results = new List<MiyousheRoleCheckinResult>();
			CheckinResponse<AccountInfoData> checkinResponse = await RequestAsync<AccountInfoData>(session, pacer, "https://api-takumi.mihoyo.com/binding/api/getUserGameRolesByCookie");
			if (checkinResponse.RetCode != 0 || checkinResponse.Data?.List == null)
			{
				results.Add(new MiyousheRoleCheckinResult("", "Checkin_GameCheckin".GetLocalized(), "", false, checkinResponse.Message));
				return results;
			}
			List<AccountItem> list = checkinResponse.Data.List.Where((AccountItem r) => !string.IsNullOrWhiteSpace(r.GameUid) && !string.IsNullOrWhiteSpace(r.Region)).DistinctBy((AccountItem r) => (GameBiz: r.GameBiz, Region: r.Region, GameUid: r.GameUid)).ToList();
			if (list.Count == 0)
			{
				results.Add(new MiyousheRoleCheckinResult("", "Checkin_GameCheckin".GetLocalized(), "", false, "Checkin_NoBoundAccount".GetLocalized()));
				return results;
			}
			if (enabledGames != null)
			{
				list = list.Where((AccountItem r) => enabledGames.Contains(r.GameBiz)).ToList();
			}
			if (list.Count == 0)
			{
				return new List<MiyousheRoleCheckinResult>(1)
				{
					new MiyousheRoleCheckinResult("", "Checkin_GameCheckin".GetLocalized(), "", null, "Status_Skipped".GetLocalized())
				};
			}
			MiyousheRoleCheckinResult[] roleResults = new MiyousheRoleCheckinResult[list.Count];
			SemaphoreSlim concurrency = new SemaphoreSlim(3);
			try
			{
				await Task.WhenAll((from item in list.Select((AccountItem role, int index) => (Role: role, Index: index))
					group item by item.Role.GameBiz).Select<IGrouping<string, (AccountItem, int)>, Task>((Func<IGrouping<string, (AccountItem, int)>, Task>)async delegate(IGrouping<string, (AccountItem Role, int Index)> group)
				{
					MiyousheCheckinGame game = MiyousheCheckinGame.SupportedGames.FirstOrDefault((MiyousheCheckinGame g) => g.GameBiz == group.Key);
					bool attemptedRole = false;
					foreach (var (role, index) in group)
					{
						if (game == null)
						{
							roleResults[index] = new MiyousheRoleCheckinResult(role.GameBiz, role.GameBiz, role.GameUid, null, "Checkin_UnsupportedGame".GetLocalized());
						}
						else if (disabledUids.Contains(role.GameUid))
						{
							roleResults[index] = new MiyousheRoleCheckinResult(game.GameBiz, game.LocalizedName, role.GameUid, null, "Status_Skipped".GetLocalized());
						}
						else
						{
							if (attemptedRole)
							{
								await _delay();
							}
							attemptedRole = true;
							await concurrency.WaitAsync();
							try
							{
								progress?.Report($"[{account.Nickname}] {game.LocalizedName} ({role.GameUid}) — {"Checkin_GameCheckinProgress".GetLocalized()}");
								MiyousheRoleCheckinResult[] array = roleResults;
								int num = index;
								array[num] = await SignRoleAsync(session, pacer, game, role);
							}
							catch (Exception ex)
							{
								roleResults[index] = new MiyousheRoleCheckinResult(game.GameBiz, game.LocalizedName, role.GameUid, false, string.Format("Checkin_NetworkRequestException".GetLocalized(), ex.Message));
							}
							finally
							{
								concurrency.Release();
							}
						}
					}
				}));
				return roleResults.ToList();
			}
			finally
			{
				if (concurrency != null)
				{
					((IDisposable)concurrency).Dispose();
				}
			}
		}
		finally
		{
			if (pacer != null)
			{
				((IDisposable)pacer).Dispose();
			}
		}
	}

	private async Task<MiyousheRoleCheckinResult> SignRoleAsync(CheckinSession session, MiyousheRequestPacer pacer, MiyousheCheckinGame game, AccountItem role)
	{
		string infoUrl = $"{game.ApiBase}{"/info"}?lang=zh-cn&act_id={game.ActId}&region={Uri.EscapeDataString(role.Region)}&uid={Uri.EscapeDataString(role.GameUid)}";
		CheckinResponse<IsSignData> checkinResponse = await RequestAsync<IsSignData>(session, pacer, infoUrl, game);
		if (checkinResponse.RetCode != 0 || checkinResponse.Data == null)
		{
			return new MiyousheRoleCheckinResult(game.GameBiz, game.LocalizedName, role.GameUid, false, checkinResponse.Message);
		}
		if (checkinResponse.Data.FirstBind)
		{
			return new MiyousheRoleCheckinResult(game.GameBiz, game.LocalizedName, role.GameUid, false, "Checkin_FirstBindWarning".GetLocalized());
		}
		bool? isSign = checkinResponse.Data.IsSign;
		if (isSign.HasValue)
		{
			bool alreadySigned = isSign == true;
			if (!alreadySigned)
			{
				string body = JsonSerializer.Serialize(new
				{
					act_id = game.ActId,
					region = role.Region,
					uid = role.GameUid
				});
				CheckinResponse<SignResponseData> checkinResponse2 = await RequestAsync<SignResponseData>(session, pacer, game.ApiBase + "/sign", game, body);
				alreadySigned = checkinResponse2.RetCode == -5003;
				if (checkinResponse2.RetCode != 0 && !alreadySigned)
				{
					return new MiyousheRoleCheckinResult(game.GameBiz, game.LocalizedName, role.GameUid, false, checkinResponse2.Message);
				}
				if (checkinResponse2.RetCode == 0)
				{
					SignResponseData data = checkinResponse2.Data;
					if (data != null && data.Success != 0)
					{
						return new MiyousheRoleCheckinResult(game.GameBiz, game.LocalizedName, role.GameUid, false, "Checkin_GameCaptcha".GetLocalized());
					}
				}
				checkinResponse = await RequestAsync<IsSignData>(session, pacer, infoUrl, game);
				if (checkinResponse.RetCode != 0 || checkinResponse.Data == null)
				{
					return new MiyousheRoleCheckinResult(game.GameBiz, game.LocalizedName, role.GameUid, false, checkinResponse.Message);
				}
				if (checkinResponse.Data.IsSign != true)
				{
					return new MiyousheRoleCheckinResult(game.GameBiz, game.LocalizedName, role.GameUid, false, "Checkin_SignNotConfirmed".GetLocalized());
				}
			}
			int days = checkinResponse.Data.TotalSignDay;
			string rewardItem = "";
			if (!alreadySigned)
			{
				CheckinResponse<CheckinRewardsData> checkinResponse3 = await RequestAsync<CheckinRewardsData>(session, pacer, game.ApiBase + "/home?lang=zh-cn&act_id=" + game.ActId, game);
				if (checkinResponse3.RetCode == 0)
				{
					List<RewardItem> list = checkinResponse3.Data?.Awards;
					if (list != null && days > 0 && days <= list.Count)
					{
						rewardItem = Tools.GetItem(list[days - 1]);
					}
				}
			}
			string text = (alreadySigned ? "Checkin_AlreadySignedToday".GetLocalized() : "Checkin_SignSuccess".GetLocalized());
			text = text + " | " + string.Format("Checkin_SignedDays".GetLocalized(), days);
			if (rewardItem.Length > 0)
			{
				text = text + " | " + string.Format("Checkin_RewardIs".GetLocalized(), rewardItem);
			}
			return new MiyousheRoleCheckinResult(game.GameBiz, game.LocalizedName, role.GameUid, true, text, days, rewardItem, !alreadySigned);
		}
		return new MiyousheRoleCheckinResult(game.GameBiz, game.LocalizedName, role.GameUid, false, "Checkin_GetStatusFailed".GetLocalized());
	}

	private async Task<CheckinResponse<T>> RequestAsync<T>(CheckinSession session, MiyousheRequestPacer pacer, string url, MiyousheCheckinGame? game = null, string? body = null) where T : class
	{
		bool authRetried = false;
		int rateLimitRetries = 0;
		CheckinResponse<T> result;
		while (true)
		{
			string cookie = await session.GetCookieAsync();
			if (!(await pacer.WaitAsync()))
			{
				return new CheckinResponse<T>(-500004, "Checkin_RequestTooFrequent".GetLocalized(), null, RateLimited: true);
			}
			result = await SendAsync<T>(session, cookie, url, game, body);
			if (MiyousheCheckinGame.IsLoginExpired(result.RetCode))
			{
				bool flag = authRetried;
				if (!flag)
				{
					flag = !(await session.RefreshAsync(cookie));
				}
				if (flag)
				{
					return result with
					{
						Message = "Checkin_LoginExpired".GetLocalized()
					};
				}
				authRetried = true;
			}
			else
			{
				if (!result.RateLimited)
				{
					return result;
				}
				if (!pacer.Defer(result.RetryAfter, rateLimitRetries) || rateLimitRetries >= 2)
				{
					break;
				}
				rateLimitRetries++;
			}
		}
		return result;
	}

	private async Task<CheckinResponse<T>> SendAsync<T>(CheckinSession session, string cookie, string url, MiyousheCheckinGame? game, string? body) where T : class
	{
		_ = 1;
		try
		{
			using HttpRequestMessage request = new HttpRequestMessage((body == null) ? HttpMethod.Get : HttpMethod.Post, url);
			request.Headers.TryAddWithoutValidation("Cookie", cookie);
			request.Headers.TryAddWithoutValidation("DS", Tools.GetDs());
			request.Headers.TryAddWithoutValidation("x-rpc-device_id", session.DeviceId);
			request.Headers.TryAddWithoutValidation("x-rpc-client_type", "5");
			request.Headers.TryAddWithoutValidation("x-rpc-app_version", "2.93.1");
			request.Headers.TryAddWithoutValidation("x-rpc-channel", "miyousheluodi");
			request.Headers.TryAddWithoutValidation("User-Agent", Tools.GetUserAgent(""));
			request.Headers.TryAddWithoutValidation("X-Requested-With", "com.mihoyo.hyperion");
			request.Headers.Referrer = new Uri(game?.Referer ?? "https://act.mihoyo.com/");
			request.Headers.TryAddWithoutValidation("Origin", (game?.Referer.StartsWith("https://webstatic.") ?? false) ? "https://webstatic.mihoyo.com" : "https://act.mihoyo.com");
			if (game?.SignGame != null)
			{
				request.Headers.TryAddWithoutValidation("x-rpc-signgame", game.SignGame);
			}
			if (body != null)
			{
				request.Content = new StringContent(body, Encoding.UTF8, "application/json");
			}
			using HttpResponseMessage response = await _httpClient.SendAsync(request);
			if (!response.IsSuccessStatusCode)
			{
				bool flag = response.StatusCode == HttpStatusCode.TooManyRequests;
				RetryConditionHeaderValue retryAfter = response.Headers.RetryAfter;
				TimeSpan? retryAfter2 = retryAfter?.Delta ?? (retryAfter?.Date - _clock.GetUtcNow());
				return new CheckinResponse<T>(-1, flag ? "Checkin_RequestTooFrequent".GetLocalized() : $"{"Checkin_SignRequestFailed".GetLocalized()} (HTTP {response.StatusCode})", null, flag, retryAfter2);
			}
			using JsonDocument jsonDocument = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
			if (!jsonDocument.RootElement.TryGetProperty("retcode", out var value) || !value.TryGetInt32(out var value2))
			{
				return new CheckinResponse<T>(-1, "Checkin_ParseResultFailed".GetLocalized(), null);
			}
			JsonElement value3;
			string text = ((jsonDocument.RootElement.TryGetProperty("message", out value3) && value3.ValueKind == JsonValueKind.String) ? (value3.GetString() ?? "") : "Checkin_ParseResultFailed".GetLocalized());
			T val = null;
			if (value2 == 0 && jsonDocument.RootElement.TryGetProperty("data", out var value4) && value4.ValueKind == JsonValueKind.Object)
			{
				val = value4.Deserialize<T>();
			}
			return new CheckinResponse<T>(value2, (val == null && value2 == 0) ? "Checkin_ParseResultFailed".GetLocalized() : text, val, value2 == -500004);
		}
		catch (Exception ex) when (((ex is HttpRequestException || ex is TaskCanceledException || ex is JsonException) ? 1 : 0) != 0)
		{
			return new CheckinResponse<T>(-1, string.Format("Checkin_NetworkRequestException".GetLocalized(), ex.Message), null);
		}
	}

	public void Dispose()
	{
		_httpClient.Dispose();
	}
}
