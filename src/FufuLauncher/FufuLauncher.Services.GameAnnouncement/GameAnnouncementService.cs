using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Models.GameAnnouncement;

namespace FufuLauncher.Services.GameAnnouncement;

public class GameAnnouncementService : IGameAnnouncementService
{
	private sealed record CachedAnnouncements(AnnouncementWrapper Data, DateTimeOffset ExpiresAtUtc);

	private static readonly HttpClient HttpClient;

	private static readonly JsonSerializerOptions JsonOptions;

	private static readonly TimeSpan CacheLifetime;

	private readonly ConcurrentDictionary<string, CachedAnnouncements> _cache = new ConcurrentDictionary<string, CachedAnnouncements>();

	static GameAnnouncementService()
	{
		HttpClient = new HttpClient
		{
			Timeout = TimeSpan.FromSeconds(30.0)
		};
		JsonOptions = new JsonSerializerOptions
		{
			PropertyNameCaseInsensitive = false,
			ReadCommentHandling = JsonCommentHandling.Skip
		};
		CacheLifetime = TimeSpan.FromMinutes(30.0);
		HttpClient.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/151.0.0.0 Safari/537.36");
	}

	public async Task<AnnouncementWrapper?> GetAnnouncementsAsync(string languageCode, AnnouncementRegion region, bool forceRefresh, CancellationToken token = default(CancellationToken))
	{
		string cacheKey = $"{languageCode}|{region}";
		if (!forceRefresh && _cache.TryGetValue(cacheKey, out CachedAnnouncements value) && value.ExpiresAtUtc > DateTimeOffset.UtcNow)
		{
			return value.Data;
		}
		AnnouncementWrapper announcementWrapper = await FetchAnnouncementsAsync(languageCode, region, token).ConfigureAwait(continueOnCapturedContext: false);
		if (announcementWrapper != null)
		{
			_cache[cacheKey] = new CachedAnnouncements(announcementWrapper, DateTimeOffset.UtcNow + CacheLifetime);
		}
		return announcementWrapper;
	}

	private async Task<AnnouncementWrapper?> FetchAnnouncementsAsync(string languageCode, AnnouncementRegion region, CancellationToken token)
	{
		_ = 1;
		try
		{
			bool isOversea = region.IsOversea();
			string requestUri = string.Format(isOversea ? "https://sg-hk4e-api.hoyoverse.com/common/hk4e_global/announcement/api/getAnnList?game=hk4e&game_biz=hk4e_global&lang={0}&bundle_id=hk4e_global&platform=pc&region={1}&level=55&uid=100000000" : "https://hk4e-ann-api.mihoyo.com/common/hk4e_cn/announcement/api/getAnnList?game=hk4e&game_biz=hk4e_cn&lang={0}&bundle_id=hk4e_cn&platform=pc&region={1}&level=55&uid=100000000", languageCode, region.ToCode());
			GameAnnouncementListResponse gameAnnouncementListResponse = JsonSerializer.Deserialize<GameAnnouncementListResponse>(await HttpClient.GetStringAsync(requestUri, token).ConfigureAwait(continueOnCapturedContext: false), JsonOptions);
			if (gameAnnouncementListResponse == null || gameAnnouncementListResponse.Retcode != 0 || gameAnnouncementListResponse.Data == null)
			{
				return null;
			}
			AnnouncementWrapper wrapper = gameAnnouncementListResponse.Data;
			Dictionary<int, string> contentMap = new Dictionary<int, string>();
			if (wrapper.List != null && wrapper.List.Any((AnnouncementListWrapper item) => item.List?.Any((FufuLauncher.Models.GameAnnouncement.GameAnnouncement announcement) => announcement.HasContent) ?? false))
			{
				string requestUri2 = string.Format(isOversea ? "https://sg-hk4e-api.hoyoverse.com/common/hk4e_global/announcement/api/getAnnContent?game=hk4e&game_biz=hk4e_global&lang={0}&bundle_id=hk4e_global&platform=pc&region={1}&level=55&uid=100000000" : "https://hk4e-ann-api.mihoyo.com/common/hk4e_cn/announcement/api/getAnnContent?game=hk4e&game_biz=hk4e_cn&lang={0}&bundle_id=hk4e_cn&platform=pc&region={1}&level=55&uid=100000000", languageCode, region.ToCode());
				GameAnnouncementContentResponse gameAnnouncementContentResponse = JsonSerializer.Deserialize<GameAnnouncementContentResponse>(await HttpClient.GetStringAsync(requestUri2, token).ConfigureAwait(continueOnCapturedContext: false), JsonOptions);
				if (gameAnnouncementContentResponse != null && gameAnnouncementContentResponse.Retcode == 0 && gameAnnouncementContentResponse.Data?.List != null)
				{
					foreach (AnnouncementContent item in gameAnnouncementContentResponse.Data.List)
					{
						contentMap.TryAdd(item.AnnId, item.Content);
					}
				}
			}
			PreprocessAnnouncements(contentMap, wrapper.List);
			return wrapper;
		}
		catch (OperationCanceledException)
		{
			throw;
		}
		catch (Exception)
		{
			return null;
		}
	}

	private static void PreprocessAnnouncements(Dictionary<int, string> contentMap, List<AnnouncementListWrapper>? wrappers)
	{
		if (wrappers == null)
		{
			return;
		}
		foreach (AnnouncementListWrapper wrapper in wrappers)
		{
			if (wrapper.List == null)
			{
				continue;
			}
			foreach (FufuLauncher.Models.GameAnnouncement.GameAnnouncement item in wrapper.List)
			{
				item.Subtitle = new StringBuilder(item.Subtitle).Replace("\r<br>", string.Empty).Replace("<br />", string.Empty).ToString();
				item.Content = GameAnnouncementRegex.XmlTimeTagRegex.Replace(contentMap.GetValueOrDefault(item.AnnId, string.Empty), (Match match) => match.Groups[1].Value);
			}
		}
	}
}
