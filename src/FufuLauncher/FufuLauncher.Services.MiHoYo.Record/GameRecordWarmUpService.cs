using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Models.MiHoYo.Identity;
using FufuLauncher.Services.MiHoYo.Networking;
using FufuLauncher.Services.MiHoYo.Transport;

namespace FufuLauncher.Services.MiHoYo.Record;

public sealed class GameRecordWarmUpService
{
	private sealed class WarmUpState
	{
		private long _completedAtMs;

		public TaskCompletionSource<bool> Completion { get; } = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);

		public DateTimeOffset? CompletedAt
		{
			get
			{
				long num = Interlocked.Read(in _completedAtMs);
				if (num != 0L)
				{
					return DateTimeOffset.FromUnixTimeMilliseconds(num);
				}
				return null;
			}
		}

		public void MarkCompleted()
		{
			Interlocked.Exchange(ref _completedAtMs, DateTimeOffset.UtcNow.ToUnixTimeMilliseconds());
		}
	}

	private const string RecordApiBase = "https://api-takumi-record.mihoyo.com/game_record/app/genshin";

	private const string IndexPath = "/api/index";

	private const string Page = "v6.6.1-gr-cn_#/ys";

	private static readonly TimeSpan FreshWindow = TimeSpan.FromMinutes(5.0);

	private static readonly HttpClient SharedHttpClient = new HttpClient(new HttpClientHandler
	{
		UseCookies = false
	})
	{
		Timeout = TimeSpan.FromSeconds(15.0)
	};

	private readonly HttpClient _httpClient;

	private readonly ConcurrentDictionary<string, WarmUpState> _states = new ConcurrentDictionary<string, WarmUpState>(StringComparer.Ordinal);

	public GameRecordWarmUpService()
		: this(SharedHttpClient)
	{
	}

	internal GameRecordWarmUpService(HttpClient httpClient)
	{
		_httpClient = httpClient;
	}

	public async Task TryWarmUpAsync(AccountIdentityService identityService, string accountId, string roleId, string server, CancellationToken token = default(CancellationToken))
	{
		string key = Key(accountId, roleId, server);
		if (IsFresh(key))
		{
			LogSkipped(key);
			return;
		}
		try
		{
			await WarmUpAsync(key, await identityService.BuildAsync(accountId, token).ConfigureAwait(continueOnCapturedContext: false), roleId, server, token).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (OperationCanceledException) when (token.IsCancellationRequested)
		{
			throw;
		}
		catch (Exception)
		{
		}
	}

	public async Task TryWarmUpAsync(AccountContext context, string roleId, string server, CancellationToken token = default(CancellationToken))
	{
		string key = Key(context.AccountId, roleId, server);
		if (IsFresh(key))
		{
			LogSkipped(key);
			return;
		}
		try
		{
			await WarmUpAsync(key, context, roleId, server, token).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (OperationCanceledException) when (token.IsCancellationRequested)
		{
			throw;
		}
		catch (Exception)
		{
		}
	}

	public Task RefreshAsync(AccountContext context, string roleId, string server, CancellationToken token = default(CancellationToken))
	{
		_states.TryRemove(Key(context.AccountId, roleId, server), out WarmUpState _);
		return TryWarmUpAsync(context, roleId, server, token);
	}

	private async Task WarmUpAsync(string key, AccountContext context, string roleId, string server, CancellationToken token)
	{
		WarmUpState state;
		while (true)
		{
			if (_states.TryGetValue(key, out WarmUpState value))
			{
				DateTimeOffset? completedAt = value.CompletedAt;
				if (!completedAt.HasValue)
				{
					await value.Completion.Task.WaitAsync(token).ConfigureAwait(continueOnCapturedContext: false);
					return;
				}
				DateTimeOffset valueOrDefault = completedAt.GetValueOrDefault();
				if (DateTimeOffset.UtcNow - valueOrDefault < FreshWindow)
				{
					LogSkipped(key);
					return;
				}
				_states.TryRemove(new KeyValuePair<string, WarmUpState>(key, value));
			}
			else
			{
				state = new WarmUpState();
				if (_states.TryAdd(key, state))
				{
					break;
				}
			}
		}
		try
		{
			await SendAsync(context, roleId, server, token).ConfigureAwait(continueOnCapturedContext: false);
			state.MarkCompleted();
		}
		catch
		{
			_states.TryRemove(new KeyValuePair<string, WarmUpState>(key, state));
			throw;
		}
		finally
		{
			state.Completion.TrySetResult(result: true);
		}
	}

	private bool IsFresh(string key)
	{
		if (_states.TryGetValue(key, out WarmUpState value))
		{
			DateTimeOffset? completedAt = value.CompletedAt;
			if (completedAt.HasValue)
			{
				DateTimeOffset valueOrDefault = completedAt.GetValueOrDefault();
				return DateTimeOffset.UtcNow - valueOrDefault < FreshWindow;
			}
		}
		return false;
	}

	private static void LogSkipped(string key)
	{
	}

	private async Task SendAsync(AccountContext context, string roleId, string server, CancellationToken token)
	{
		string text = "role_id=" + Uri.EscapeDataString(roleId) + "&server=" + Uri.EscapeDataString(server);
		string text2 = "avatar_list_type=1&" + text;
		string text3 = "https://api-takumi-record.mihoyo.com/game_record/app/genshin/api/index?" + text2;
		string cookie = BbsRequestBuilder.BuildCookieString(context.Cookies, BbsRequestBuilder.CookieMode.CnWeb);
		using HttpRequestMessage req = new HttpRequestMessage(HttpMethod.Get, text3);
		MiHoYoHeaderFactory.ApplyGameRecordHeaders(req, new GameRecordHeaderOptions("2.112.0", context.UserAgent.Mobile, context.Device.BbsDeviceId, context.Device.DeviceFp, Uri.EscapeDataString(context.Device.DeviceName), context.Device.SysVersion, cookie, "xV8v4Qu54lUKrEYFZkJhB8cuOh9Asafs", SortedQuery(text3), "", null, null, null, "v6.6.1-gr-cn", "v6.6.1-gr-cn_#/ys"));
		req.Headers.Add("Accept-Language", "zh-CN,zh;q=0.9,en-US;q=0.8,en;q=0.7");
		using HttpResponseMessage resp = await _httpClient.SendAsync(req, token).ConfigureAwait(continueOnCapturedContext: false);
		int num = ReadRetcode(await resp.Content.ReadAsStringAsync(token).ConfigureAwait(continueOnCapturedContext: false));
		if (!resp.IsSuccessStatusCode || num != 0)
		{
			throw new InvalidOperationException($"Warm-up failed: status={resp.StatusCode}, retcode={num}.");
		}
	}

	private static string Key(string accountId, string roleId, string server)
	{
		return $"{accountId}|{roleId}|{server}";
	}

	private static int ReadRetcode(string json)
	{
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(json);
			JsonElement value;
			return jsonDocument.RootElement.TryGetProperty("retcode", out value) ? value.GetInt32() : (-1);
		}
		catch (JsonException)
		{
			return -1;
		}
	}

	private static string SortedQuery(string url)
	{
		return string.Join("&", new Uri(url).Query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries).OrderBy<string, string>((string s) => s, StringComparer.Ordinal));
	}
}
