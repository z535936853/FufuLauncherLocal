using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Models.DataCenter;

namespace FufuLauncher.Services;

public sealed class GameStatsService
{
	private sealed record CacheEntry(string Payload, DateTimeOffset FetchedAt);

	private static readonly TimeSpan CacheTtl = TimeSpan.FromMinutes(20.0);

	private static readonly HttpClient Http = CreateClient();

	private readonly Dictionary<string, CacheEntry> _cache = new Dictionary<string, CacheEntry>(StringComparer.Ordinal);

	private readonly SemaphoreSlim _gate = new SemaphoreSlim(1, 1);

	public bool HasAnyCache
	{
		get
		{
			lock (_cache)
			{
				return _cache.Count > 0;
			}
		}
	}

	private static HttpClient CreateClient()
	{
		HttpClient httpClient = new HttpClient(new HttpClientHandler
		{
			AutomaticDecompression = (DecompressionMethods.GZip | DecompressionMethods.Deflate)
		});
		httpClient.Timeout = TimeSpan.FromSeconds(25.0);
		httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/150.0.0.0 Safari/537.36");
		httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
		return httpClient;
	}

	public void ClearCache()
	{
		lock (_cache)
		{
			_cache.Clear();
		}
	}

	public Task<RoleAvgResponse?> GetRoleAveragesAsync(bool forceRefresh, CancellationToken token)
	{
		return GetAsync<RoleAvgResponse>("https://api.lelaer.com/ys/getRoleAvg.php?star=all&lang=zh-Hans", forceRefresh, token);
	}

	public Task<AbyssStatsBundle?> GetSpiralAbyssAsync(string? version, string? role, bool forceRefresh, CancellationToken token)
	{
		return GetAbyssAsync("https://api.yshelper.com/ys/getAbyssRank.php?star=all&role=all&lang=zh-Hans", version, role, forceRefresh, token);
	}

	public Task<AbyssStatsBundle?> GetStygianAsync(string? version, string? role, bool forceRefresh, CancellationToken token)
	{
		return GetAbyssAsync("https://api.lelaer.com/ys/getAbyssRank2.php?star=all&role=all&lang=zh-Hans", version, role, forceRefresh, token);
	}

	public Task<WishHistoryResponse?> GetWishHistoryAsync(bool forceRefresh, CancellationToken token)
	{
		return GetAsync<WishHistoryResponse>("https://api.yshelper.com/ys/getWishHistory.php?lang=zh-Hans", forceRefresh, token);
	}

	public Task<RerunResponse?> GetRerunListAsync(bool forceRefresh, CancellationToken token)
	{
		return GetAsync<RerunResponse>("https://api.yshelper.com/ys/getRerunList.php?star=5&role=all&lang=zh-Hans", forceRefresh, token);
	}

	private async Task<AbyssStatsBundle?> GetAbyssAsync(string baseUrl, string? version, string? role, bool forceRefresh, CancellationToken token)
	{
		string url = BuildQuery(baseUrl, version, role);
		AbyssStatsResponse abyssStatsResponse = await GetAsync<AbyssStatsResponse>(url, forceRefresh, token).ConfigureAwait(continueOnCapturedContext: false);
		return (abyssStatsResponse == null) ? null : new AbyssStatsBundle(abyssStatsResponse);
	}

	private static string BuildQuery(string baseUrl, string? version, string? role)
	{
		string text = baseUrl;
		if (!string.IsNullOrWhiteSpace(role) && !string.Equals(role, "all", StringComparison.OrdinalIgnoreCase))
		{
			text = text.Replace("role=all", "role=" + Uri.EscapeDataString(role), StringComparison.Ordinal);
		}
		if (!string.IsNullOrWhiteSpace(version))
		{
			text = text + (text.Contains('?', StringComparison.Ordinal) ? "&" : "?") + "version=" + Uri.EscapeDataString(version);
		}
		return text;
	}

	private async Task<T?> GetAsync<T>(string url, bool forceRefresh, CancellationToken token) where T : class
	{
		string text = await GetPayloadAsync(url, forceRefresh, token).ConfigureAwait(continueOnCapturedContext: false);
		if (string.IsNullOrWhiteSpace(text))
		{
			return null;
		}
		try
		{
			return JsonSerializer.Deserialize<T>(text, DataCenterJson.Options);
		}
		catch (JsonException)
		{
			lock (_cache)
			{
				_cache.Remove(url);
			}
			return null;
		}
	}

	private async Task<string?> GetPayloadAsync(string url, bool forceRefresh, CancellationToken token)
	{
		if (!forceRefresh)
		{
			lock (_cache)
			{
				if (_cache.TryGetValue(url, out CacheEntry value) && DateTimeOffset.UtcNow - value.FetchedAt < CacheTtl)
				{
					return value.Payload;
				}
			}
		}
		await _gate.WaitAsync(token).ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			if (!forceRefresh)
			{
				lock (_cache)
				{
					if (_cache.TryGetValue(url, out CacheEntry value2) && DateTimeOffset.UtcNow - value2.FetchedAt < CacheTtl)
					{
						return value2.Payload;
					}
				}
			}
			string text = await Http.GetStringAsync(url, token).ConfigureAwait(continueOnCapturedContext: false);
			lock (_cache)
			{
				_cache[url] = new CacheEntry(text, DateTimeOffset.UtcNow);
			}
			return text;
		}
		catch (OperationCanceledException)
		{
			throw;
		}
		catch (Exception)
		{
			lock (_cache)
			{
				if (_cache.TryGetValue(url, out CacheEntry value3))
				{
					return value3.Payload;
				}
			}
			return null;
		}
		finally
		{
			_gate.Release();
		}
	}
}
