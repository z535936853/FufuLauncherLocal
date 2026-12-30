using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using FufuLauncher.Models;

namespace FufuLauncher.Services.Background;

public class HoyoverseBackgroundService : IHoyoverseBackgroundService
{
	private static readonly HttpClient _httpClient;

	static HoyoverseBackgroundService()
	{
		_httpClient = new HttpClient();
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

	private string ComputeMD5(string input)
	{
		using MD5 mD = MD5.Create();
		byte[] bytes = Encoding.UTF8.GetBytes(input);
		return BitConverter.ToString(mD.ComputeHash(bytes)).Replace("-", "").ToLower();
	}

	private async Task<string> ResolveBackgroundApiUrlAsync(ServerType server)
	{
		string text = (await App.GetService<ILocalSettingsService>().ReadSettingAsync("CustomBackgroundApiUrl"))?.ToString()?.Trim();
		if (!string.IsNullOrEmpty(text) && Uri.TryCreate(text, UriKind.Absolute, out Uri result) && (result.Scheme == Uri.UriSchemeHttp || result.Scheme == Uri.UriSchemeHttps))
		{
			return text;
		}
		return server switch
		{
			ServerType.CN => "https://hyp-api.mihoyo.com/hyp/hyp-connect/api/getAllGameBasicInfo?launcher_id=jGHBHlcOq1&language=zh-cn&game_id=1Z8W5NHUQb", 
			ServerType.OS => "https://sg-hyp-api.hoyoverse.com/hyp/hyp-connect/api/getAllGameBasicInfo?launcher_id=VYTpXlbWo8&game_id=gopR6Cufr3&language=zh-cn".Replace("language=zh-cn", "language=" + GetApiLanguage()), 
			_ => "https://hyp-api.mihoyo.com/hyp/hyp-connect/api/getAllGameBasicInfo?launcher_id=jGHBHlcOq1&language=zh-cn&game_id=1Z8W5NHUQb", 
		};
	}

	public async Task<BackgroundUrlInfo> GetBackgroundUrlAsync(ServerType server, bool preferVideo)
	{
		_ = 7;
		try
		{
			string requestUri = await ResolveBackgroundApiUrlAsync(server);
			string response = await _httpClient.GetStringAsync(requestUri);
			string currentHash = ComputeMD5(response);
			ILocalSettingsService localSettings = App.GetService<ILocalSettingsService>();
			string text = (await localSettings.ReadSettingAsync("BackgroundJsonHash"))?.ToString();
			if (!string.IsNullOrEmpty(text) && text != currentHash)
			{
				await localSettings.SaveSettingAsync("SelectedOnlineBackgroundUrl", "");
				await localSettings.SaveSettingAsync("SelectedOnlineBackgroundIsVideo", value: false);
			}
			await localSettings.SaveSettingAsync("BackgroundJsonHash", currentHash);
			string specificUrl = (await localSettings.ReadSettingAsync("SelectedOnlineBackgroundUrl"))?.ToString();
			if (!string.IsNullOrEmpty(specificUrl))
			{
				object obj = await localSettings.ReadSettingAsync("SelectedOnlineBackgroundIsVideo");
				bool isVideo = obj != null && Convert.ToBoolean(obj);
				return new BackgroundUrlInfo
				{
					Url = specificUrl,
					IsVideo = isVideo
				};
			}
			JsonSerializerOptions options = new JsonSerializerOptions
			{
				PropertyNameCaseInsensitive = false,
				ReadCommentHandling = JsonCommentHandling.Skip
			};
			HoyoverseBackgroundResponse hoyoverseBackgroundResponse = JsonSerializer.Deserialize<HoyoverseBackgroundResponse>(response, options);
			if (hoyoverseBackgroundResponse == null || hoyoverseBackgroundResponse.Retcode != 0)
			{
				return null;
			}
			BackgroundData data = hoyoverseBackgroundResponse.Data;
			if (data != null && data.GameInfoList?.Length > 0)
			{
				FufuLauncher.Models.BackgroundItem[] backgrounds = hoyoverseBackgroundResponse.Data.GameInfoList[0].Backgrounds;
				if (backgrounds != null && backgrounds.Length != 0)
				{
					if (preferVideo)
					{
						List<FufuLauncher.Models.BackgroundItem> list = backgrounds.Where((FufuLauncher.Models.BackgroundItem b) => b.Type == "BACKGROUND_TYPE_VIDEO" && !string.IsNullOrEmpty(b.Video?.Url)).ToList();
						if (list.Count > 0)
						{
							Random random = new Random();
							FufuLauncher.Models.BackgroundItem backgroundItem = list[random.Next(list.Count)];
							return new BackgroundUrlInfo
							{
								Url = backgroundItem.Video.Url,
								IsVideo = true
							};
						}
					}
					List<FufuLauncher.Models.BackgroundItem> list2 = backgrounds.Where((FufuLauncher.Models.BackgroundItem b) => b.Type != "BACKGROUND_TYPE_VIDEO" && !string.IsNullOrEmpty(b.Background?.Url)).ToList();
					if (list2.Count > 0)
					{
						Random random2 = new Random();
						FufuLauncher.Models.BackgroundItem backgroundItem2 = list2[random2.Next(list2.Count)];
						return new BackgroundUrlInfo
						{
							Url = backgroundItem2.Background.Url,
							IsVideo = false
						};
					}
				}
			}
			return null;
		}
		catch (Exception)
		{
			return null;
		}
	}

	public async Task<List<BackgroundUrlInfo>> GetAvailableBackgroundsAsync(ServerType server)
	{
		_ = 2;
		try
		{
			string requestUri = await ResolveBackgroundApiUrlAsync(server);
			string response = await _httpClient.GetStringAsync(requestUri);
			string value = ComputeMD5(response);
			await App.GetService<ILocalSettingsService>().SaveSettingAsync("BackgroundJsonHash", value);
			JsonSerializerOptions options = new JsonSerializerOptions
			{
				PropertyNameCaseInsensitive = false,
				ReadCommentHandling = JsonCommentHandling.Skip
			};
			HoyoverseBackgroundResponse hoyoverseBackgroundResponse = JsonSerializer.Deserialize<HoyoverseBackgroundResponse>(response, options);
			List<BackgroundUrlInfo> list = new List<BackgroundUrlInfo>();
			if (hoyoverseBackgroundResponse != null && hoyoverseBackgroundResponse.Retcode == 0)
			{
				BackgroundData data = hoyoverseBackgroundResponse.Data;
				if (data != null && data.GameInfoList?.Length > 0)
				{
					FufuLauncher.Models.BackgroundItem[] backgrounds = hoyoverseBackgroundResponse.Data.GameInfoList[0].Backgrounds;
					if (backgrounds != null)
					{
						FufuLauncher.Models.BackgroundItem[] array = backgrounds;
						foreach (FufuLauncher.Models.BackgroundItem backgroundItem in array)
						{
							if (backgroundItem.Type == "BACKGROUND_TYPE_VIDEO" && !string.IsNullOrEmpty(backgroundItem.Video?.Url))
							{
								list.Add(new BackgroundUrlInfo
								{
									Url = backgroundItem.Video.Url,
									IsVideo = true,
									ThumbnailUrl = (backgroundItem.Background?.Url ?? "")
								});
							}
							if (!string.IsNullOrEmpty(backgroundItem.Background?.Url))
							{
								list.Add(new BackgroundUrlInfo
								{
									Url = backgroundItem.Background.Url,
									IsVideo = false,
									ThumbnailUrl = backgroundItem.Background.Url
								});
							}
						}
					}
				}
			}
			return list;
		}
		catch (Exception)
		{
			return new List<BackgroundUrlInfo>();
		}
	}

	public async Task<(string ImageUrl, string VideoUrl)> GetLatestBackgroundUrlsAsync(ServerType server)
	{
		_ = 1;
		try
		{
			string requestUri = await ResolveBackgroundApiUrlAsync(server);
			string json = await _httpClient.GetStringAsync(requestUri);
			JsonSerializerOptions options = new JsonSerializerOptions
			{
				PropertyNameCaseInsensitive = false,
				ReadCommentHandling = JsonCommentHandling.Skip
			};
			HoyoverseBackgroundResponse hoyoverseBackgroundResponse = JsonSerializer.Deserialize<HoyoverseBackgroundResponse>(json, options);
			if (hoyoverseBackgroundResponse == null || hoyoverseBackgroundResponse.Retcode != 0)
			{
				return (ImageUrl: null, VideoUrl: null);
			}
			BackgroundData data = hoyoverseBackgroundResponse.Data;
			if (data != null && data.GameInfoList?.Length > 0)
			{
				FufuLauncher.Models.BackgroundItem[] backgrounds = hoyoverseBackgroundResponse.Data.GameInfoList[0].Backgrounds;
				if (backgrounds != null && backgrounds.Length != 0)
				{
					string item = backgrounds.FirstOrDefault((FufuLauncher.Models.BackgroundItem b) => b.Type != "BACKGROUND_TYPE_VIDEO" && !string.IsNullOrEmpty(b.Background?.Url))?.Background?.Url;
					string item2 = backgrounds.FirstOrDefault((FufuLauncher.Models.BackgroundItem b) => b.Type == "BACKGROUND_TYPE_VIDEO" && !string.IsNullOrEmpty(b.Video?.Url))?.Video?.Url;
					return (ImageUrl: item, VideoUrl: item2);
				}
			}
			return (ImageUrl: null, VideoUrl: null);
		}
		catch (Exception)
		{
			return (ImageUrl: null, VideoUrl: null);
		}
	}
}
