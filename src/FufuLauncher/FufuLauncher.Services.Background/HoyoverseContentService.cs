using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using FufuLauncher.Helpers;
using FufuLauncher.Models;

namespace FufuLauncher.Services.Background;

public class HoyoverseContentService : IHoyoverseContentService
{
	private static readonly HttpClient _httpClient;

	static HoyoverseContentService()
	{
		_httpClient = new HttpClient
		{
			Timeout = TimeSpan.FromSeconds(30.0)
		};
		_httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36");
	}

	private static string GetApiLanguage()
	{
		string currentCulture = ResourceExtensions.CurrentCulture;
		if (!string.IsNullOrEmpty(currentCulture))
		{
			return currentCulture.ToLowerInvariant();
		}
		return "zh-cn";
	}

	public async Task<ContentInfo> GetGameContentAsync(ServerType server)
	{
		try
		{
			string requestUri = server switch
			{
				ServerType.CN => "https://hyp-api.mihoyo.com/hyp/hyp-connect/api/getGameContent?launcher_id=jGHBHlcOq1&game_id=1Z8W5NHUQb&language=zh-cn", 
				ServerType.OS => "https://sg-hyp-api.hoyoverse.com/hyp/hyp-connect/api/getGameContent?launcher_id=VYTpXlbWo8&game_id=gopR6Cufr3&language=zh-cn".Replace("language=zh-cn", "language=" + GetApiLanguage()), 
				_ => "https://hyp-api.mihoyo.com/hyp/hyp-connect/api/getGameContent?launcher_id=jGHBHlcOq1&game_id=1Z8W5NHUQb&language=zh-cn", 
			};
			string json = await _httpClient.GetStringAsync(requestUri);
			JsonSerializerOptions options = new JsonSerializerOptions
			{
				PropertyNameCaseInsensitive = false,
				ReadCommentHandling = JsonCommentHandling.Skip
			};
			HoyoverseContentResponse hoyoverseContentResponse = JsonSerializer.Deserialize<HoyoverseContentResponse>(json, options);
			if (hoyoverseContentResponse == null || hoyoverseContentResponse.Retcode != 0)
			{
				return null;
			}
			return hoyoverseContentResponse.Data?.Content;
		}
		catch (Exception)
		{
			return null;
		}
	}
}
