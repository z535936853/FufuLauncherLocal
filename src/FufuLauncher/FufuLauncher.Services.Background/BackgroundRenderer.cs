using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Messaging;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using FufuLauncher.Messages;
using FufuLauncher.Models;
using Microsoft.UI.Xaml.Media;
using Windows.Media.Core;
using Windows.Storage.Streams;

namespace FufuLauncher.Services.Background;

public class BackgroundRenderer : IBackgroundRenderer
{
	private static readonly HttpClient _httpClient;

	private readonly IDevBuildDetectionService _devBuildDetectionService;

	private readonly SemaphoreSlim _downloadLock = new SemaphoreSlim(1, 1);

	private BackgroundRenderResult _cachedBackground;

	private string _currentBackgroundUrl;

	private byte[] _videoBytes;

	private string _videoBytesUrl;

	private string _videoMimeType;

	private BackgroundRenderResult _cachedCustomBackground;

	private BackgroundRenderResult _cachedFallbackBackground;

	private string _customBackgroundPath;

	private static readonly string[] VideoExtensions;

	private string _cacheFolderPath => Path.Combine(AppPaths.CacheDir, "BackgroundCache");

	private bool AllowVideoBackground => _devBuildDetectionService.IsDevBuild;

	static BackgroundRenderer()
	{
		VideoExtensions = new string[5] { ".webm", ".mp4", ".mkv", ".avi", ".mov" };
		_httpClient = new HttpClient
		{
			Timeout = TimeSpan.FromSeconds(30.0)
		};
		_httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/145.0.0.0 Safari/537.36");
	}

	public BackgroundRenderer(IDevBuildDetectionService devBuildDetectionService)
	{
		_devBuildDetectionService = devBuildDetectionService;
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

	public async Task<BackgroundRenderResult> GetBackgroundAsync(ServerType server, bool preferVideo)
	{
		try
		{
			preferVideo = preferVideo && AllowVideoBackground;
			string text = await TryRequestBackgroundApiAsync(server);
			bool apiRequested = !string.IsNullOrEmpty(text);
			if (apiRequested)
			{
				BackgroundRenderResult backgroundRenderResult = await LoadFromApiResponseAsync(server, text, preferVideo);
				if (backgroundRenderResult != null)
				{
					return backgroundRenderResult;
				}
			}
			BackgroundRenderResult backgroundRenderResult2 = await TryLoadSelectedFromCacheAsync();
			if (backgroundRenderResult2 != null)
			{
				if (!apiRequested)
				{
					ScheduleBackgroundRefresh(server, preferVideo);
				}
				return backgroundRenderResult2;
			}
			BackgroundRenderResult backgroundRenderResult3 = await TryLoadFromDiskCacheAsync(server, preferVideo);
			if (backgroundRenderResult3 != null)
			{
				if (!apiRequested)
				{
					ScheduleBackgroundRefresh(server, preferVideo);
				}
				return backgroundRenderResult3;
			}
			return await GetFallbackBackgroundAsync();
		}
		catch (Exception ex)
		{
			_ = ex;
			return await GetFallbackBackgroundAsync();
		}
	}

	private async Task<BackgroundRenderResult> TryLoadFromDiskCacheAsync(ServerType server, bool preferVideo)
	{
		string apiCachePath = GetApiCachePath(server);
		if (!File.Exists(apiCachePath))
		{
			return null;
		}
		try
		{
			foreach (BackgroundUrlInfo item in ParseBackgroundCandidates(await File.ReadAllTextAsync(apiCachePath), preferVideo))
			{
				BackgroundRenderResult backgroundRenderResult = await LoadFromCacheOrNull(item.Url, item.IsVideo);
				if (backgroundRenderResult != null)
				{
					return backgroundRenderResult;
				}
			}
			return null;
		}
		catch
		{
			return null;
		}
	}

	private async Task<BackgroundRenderResult> LoadFromCacheOrNull(string url, bool isVideo)
	{
		if (!isVideo && url == _currentBackgroundUrl)
		{
			BackgroundRenderResult cachedBackground = _cachedBackground;
			if (cachedBackground != null && !cachedBackground.IsVideo)
			{
				return _cachedBackground;
			}
		}
		if (isVideo)
		{
			BackgroundRenderResult backgroundRenderResult = await LoadVideoFromMemoryOrNull(url);
			if (backgroundRenderResult != null)
			{
				return backgroundRenderResult;
			}
		}
		string cachedFilePath = null;
		try
		{
			cachedFilePath = FindCachedFilePath(url, isVideo ? GetVideoExtension(url) : ".img");
			if (cachedFilePath == null)
			{
				return null;
			}
			BackgroundRenderResult backgroundRenderResult2;
			if (isVideo)
			{
				backgroundRenderResult2 = await LoadVideoIntoMemoryAsync(url, cachedFilePath);
			}
			else
			{
				ImageSource imageSource = await BackgroundImageLoader.LoadFileAsync(cachedFilePath);
				backgroundRenderResult2 = new BackgroundRenderResult
				{
					ImageSource = imageSource,
					IsVideo = false
				};
			}
			_cachedBackground = backgroundRenderResult2;
			_currentBackgroundUrl = url;
			return backgroundRenderResult2;
		}
		catch (Exception)
		{
			try
			{
				File.Delete(cachedFilePath);
			}
			catch
			{
			}
			return null;
		}
	}

	private async Task<BackgroundRenderResult> LoadVideoFromMemoryOrNull(string url)
	{
		if (_videoBytes == null || !string.Equals(_videoBytesUrl, url, StringComparison.Ordinal))
		{
			return null;
		}
		try
		{
			MediaSource mediaSource = await CreateMediaSourceFromBytesAsync(_videoBytes, _videoMimeType);
			if (mediaSource == null)
			{
				return null;
			}
			return new BackgroundRenderResult
			{
				VideoSource = mediaSource,
				VideoStream = null,
				IsVideo = true
			};
		}
		catch (Exception)
		{
			ReleaseVideoCache();
			return null;
		}
	}

	private async Task<BackgroundRenderResult> LoadVideoIntoMemoryAsync(string url, string filePath)
	{
		_ = 1;
		try
		{
			string mimeType = GetMimeType(filePath);
			byte[] bytes = await File.ReadAllBytesAsync(filePath);
			MediaSource mediaSource = await CreateMediaSourceFromBytesAsync(bytes, mimeType);
			if (mediaSource == null)
			{
				return null;
			}
			_videoBytes = bytes;
			_videoBytesUrl = url;
			_videoMimeType = mimeType;
			return new BackgroundRenderResult
			{
				VideoSource = mediaSource,
				VideoStream = null,
				IsVideo = true
			};
		}
		catch (Exception)
		{
			ReleaseVideoCache();
			return null;
		}
	}

	private static async Task<MediaSource> CreateMediaSourceFromBytesAsync(byte[] bytes, string contentType)
	{
		try
		{
			InMemoryRandomAccessStream stream = new InMemoryRandomAccessStream();
			await stream.WriteAsync(bytes.AsBuffer());
			stream.Seek(0uL);
			return MediaSource.CreateFromStream(stream, contentType);
		}
		catch (Exception)
		{
			return null;
		}
	}

	private static string GetMimeType(string filePath)
	{
		return Path.GetExtension(filePath).ToLowerInvariant() switch
		{
			".webm" => "video/webm", 
			".mp4" => "video/mp4", 
			".mkv" => "video/x-matroska", 
			".avi" => "video/x-msvideo", 
			".mov" => "video/quicktime", 
			_ => "video/mp4", 
		};
	}

	private void ReleaseVideoCache()
	{
		_videoBytes = null;
		_videoBytesUrl = null;
		_videoMimeType = null;
	}

	private string? FindCachedFilePath(string url, string defaultExtension)
	{
		string text = Path.Combine(_cacheFolderPath, GetCacheFileName(url, defaultExtension));
		if (File.Exists(text))
		{
			return text;
		}
		try
		{
			if (Directory.Exists(_cacheFolderPath))
			{
				string text2 = ComputeUrlHash(url);
				string[] files = Directory.GetFiles(_cacheFolderPath, text2 + ".*");
				foreach (string text3 in files)
				{
					if (!text3.EndsWith(".tmp", StringComparison.OrdinalIgnoreCase))
					{
						return text3;
					}
				}
			}
		}
		catch
		{
		}
		return null;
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

	private async Task<string?> TryRequestBackgroundApiAsync(ServerType server)
	{
		_ = 1;
		try
		{
			string requestUri = await ResolveBackgroundApiUrlAsync(server);
			return await _httpClient.GetStringAsync(requestUri);
		}
		catch (Exception)
		{
			return null;
		}
	}

	private async Task<BackgroundRenderResult?> LoadFromApiResponseAsync(ServerType server, string response, bool preferVideo)
	{
		BackgroundRenderResult result = null;
		try
		{
			await SaveApiCacheAsync(server, response);
			ILocalSettingsService localSettings = App.GetService<ILocalSettingsService>();
			string currentHash = ComputeMD5(response);
			string text = (await localSettings.ReadSettingAsync("BackgroundJsonHash"))?.ToString();
			if (!string.IsNullOrEmpty(text) && text != currentHash)
			{
				await localSettings.SaveSettingAsync("SelectedOnlineBackgroundUrl", "");
				await localSettings.SaveSettingAsync("SelectedOnlineBackgroundIsVideo", value: false);
			}
			await localSettings.SaveSettingAsync("BackgroundJsonHash", currentHash);
			BackgroundUrlInfo selected = await GetSelectedOnlineBackgroundAsync();
			if (selected != null)
			{
				result = await GetSpecificOnlineBackgroundAsync(selected.Url, selected.IsVideo);
			}
			if (result == null)
			{
				List<BackgroundUrlInfo> candidates = ParseBackgroundCandidates(response, preferVideo);
				if (selected != null)
				{
					candidates = candidates.Where((BackgroundUrlInfo c) => !string.Equals(c.Url, selected.Url, StringComparison.Ordinal)).ToList();
				}
				foreach (BackgroundUrlInfo item in candidates)
				{
					result = await LoadFromCacheOrNull(item.Url, item.IsVideo);
					if (result != null)
					{
						break;
					}
				}
				if (result == null)
				{
					foreach (BackgroundUrlInfo item2 in candidates)
					{
						result = await GetSpecificOnlineBackgroundAsync(item2.Url, item2.IsVideo);
						if (result != null)
						{
							break;
						}
					}
				}
			}
		}
		catch (Exception)
		{
		}
		QueueBackgroundPreload(response);
		return result;
	}

	private async Task<BackgroundUrlInfo?> GetSelectedOnlineBackgroundAsync()
	{
		ILocalSettingsService localSettings = App.GetService<ILocalSettingsService>();
		string specificUrl = (await localSettings.ReadSettingAsync("SelectedOnlineBackgroundUrl"))?.ToString();
		if (string.IsNullOrEmpty(specificUrl))
		{
			return null;
		}
		object obj = await localSettings.ReadSettingAsync("SelectedOnlineBackgroundIsVideo");
		bool flag = obj != null && Convert.ToBoolean(obj);
		if (flag && !AllowVideoBackground)
		{
			return null;
		}
		return new BackgroundUrlInfo
		{
			Url = specificUrl,
			IsVideo = flag
		};
	}

	private async Task<BackgroundRenderResult?> TryLoadSelectedFromCacheAsync()
	{
		BackgroundUrlInfo backgroundUrlInfo = await GetSelectedOnlineBackgroundAsync();
		if (backgroundUrlInfo == null)
		{
			return null;
		}
		return await LoadFromCacheOrNull(backgroundUrlInfo.Url, backgroundUrlInfo.IsVideo);
	}

	private void QueueBackgroundPreload(string response)
	{
		Task.Run(async delegate
		{
			try
			{
				await PreloadAllFromResponse(response);
				CleanupStaleCacheFiles(response);
			}
			catch
			{
			}
		});
	}

	private void ScheduleBackgroundRefresh(ServerType server, bool preferVideo)
	{
		Task.Run(async delegate
		{
			_ = 9;
			try
			{
				string requestUri = await ResolveBackgroundApiUrlAsync(server);
				string response = await _httpClient.GetStringAsync(requestUri);
				string newHash = ComputeMD5(response);
				string apiCachePath = GetApiCachePath(server);
				string oldHash = null;
				if (File.Exists(apiCachePath))
				{
					try
					{
						oldHash = ComputeMD5(await File.ReadAllTextAsync(apiCachePath));
					}
					catch
					{
					}
				}
				await SaveApiCacheAsync(server, response);
				ILocalSettingsService localSettings = App.GetService<ILocalSettingsService>();
				string text = (await localSettings.ReadSettingAsync("BackgroundJsonHash"))?.ToString();
				if (!string.IsNullOrEmpty(text) && text != newHash)
				{
					await localSettings.SaveSettingAsync("SelectedOnlineBackgroundUrl", "");
					await localSettings.SaveSettingAsync("SelectedOnlineBackgroundIsVideo", value: false);
				}
				await localSettings.SaveSettingAsync("BackgroundJsonHash", newHash);
				bool dataChanged = oldHash != null && oldHash != newHash;
				BackgroundUrlInfo backgroundUrlInfo = ParseTargetBackground(response, preferVideo);
				if (backgroundUrlInfo != null)
				{
					await DownloadToCache(backgroundUrlInfo.Url, backgroundUrlInfo.IsVideo ? GetVideoExtension(backgroundUrlInfo.Url) : ".img");
				}
				await PreloadAllFromResponse(response);
				CleanupStaleCacheFiles(response);
				if (dataChanged)
				{
					_cachedBackground = null;
					_currentBackgroundUrl = null;
					WeakReferenceMessenger.Default.Send(new BackgroundRefreshMessage());
				}
			}
			catch (Exception)
			{
			}
		});
	}

	private BackgroundUrlInfo ParseTargetBackground(string apiResponse, bool preferVideo)
	{
		return ParseBackgroundCandidates(apiResponse, preferVideo).FirstOrDefault();
	}

	private List<BackgroundUrlInfo> ParseBackgroundCandidates(string apiResponse, bool preferVideo)
	{
		try
		{
			preferVideo = preferVideo && AllowVideoBackground;
			JsonSerializerOptions options = new JsonSerializerOptions
			{
				PropertyNameCaseInsensitive = false,
				ReadCommentHandling = JsonCommentHandling.Skip
			};
			HoyoverseBackgroundResponse hoyoverseBackgroundResponse = JsonSerializer.Deserialize<HoyoverseBackgroundResponse>(apiResponse, options);
			if (hoyoverseBackgroundResponse == null || hoyoverseBackgroundResponse.Retcode != 0 || hoyoverseBackgroundResponse.Data?.GameInfoList == null || hoyoverseBackgroundResponse.Data.GameInfoList.Length == 0)
			{
				return new List<BackgroundUrlInfo>();
			}
			FufuLauncher.Models.BackgroundItem[] backgrounds = hoyoverseBackgroundResponse.Data.GameInfoList[0].Backgrounds;
			if (backgrounds == null || backgrounds.Length == 0)
			{
				return new List<BackgroundUrlInfo>();
			}
			List<BackgroundUrlInfo> list = new List<BackgroundUrlInfo>();
			if (preferVideo)
			{
				list.AddRange(from b in backgrounds
					where b != null && b.Type == "BACKGROUND_TYPE_VIDEO" && !string.IsNullOrEmpty(b.Video?.Url)
					select new BackgroundUrlInfo
					{
						Url = b.Video.Url,
						IsVideo = true
					});
			}
			list.AddRange(from b in backgrounds
				where b != null && !string.IsNullOrEmpty(b.Background?.Url)
				select new BackgroundUrlInfo
				{
					Url = b.Background.Url,
					IsVideo = false
				});
			return list.DistinctBy((BackgroundUrlInfo b) => b.Url).ToList();
		}
		catch
		{
			return new List<BackgroundUrlInfo>();
		}
	}

	private List<string> ParseAllUrls(string apiResponse, bool includeVideos = true)
	{
		List<string> list = new List<string>();
		try
		{
			JsonSerializerOptions options = new JsonSerializerOptions
			{
				PropertyNameCaseInsensitive = false,
				ReadCommentHandling = JsonCommentHandling.Skip
			};
			HoyoverseBackgroundResponse hoyoverseBackgroundResponse = JsonSerializer.Deserialize<HoyoverseBackgroundResponse>(apiResponse, options);
			if (hoyoverseBackgroundResponse == null || hoyoverseBackgroundResponse.Retcode != 0 || hoyoverseBackgroundResponse.Data?.GameInfoList == null || hoyoverseBackgroundResponse.Data.GameInfoList.Length == 0)
			{
				return list;
			}
			FufuLauncher.Models.BackgroundItem[] backgrounds = hoyoverseBackgroundResponse.Data.GameInfoList[0].Backgrounds;
			if (backgrounds == null)
			{
				return list;
			}
			FufuLauncher.Models.BackgroundItem[] array = backgrounds;
			foreach (FufuLauncher.Models.BackgroundItem backgroundItem in array)
			{
				if (includeVideos && backgroundItem.Type == "BACKGROUND_TYPE_VIDEO" && !string.IsNullOrEmpty(backgroundItem.Video?.Url))
				{
					list.Add(backgroundItem.Video.Url);
				}
				if (!string.IsNullOrEmpty(backgroundItem.Background?.Url))
				{
					list.Add(backgroundItem.Background.Url);
				}
			}
		}
		catch
		{
		}
		return list;
	}

	private async Task PreloadAllFromResponse(string apiResponse)
	{
		List<string> list = ParseAllUrls(apiResponse, AllowVideoBackground);
		foreach (string item in list)
		{
			try
			{
				string urlPathExtension = GetUrlPathExtension(item);
				string defaultExtension = ((urlPathExtension != null && ((ReadOnlySpan<string>)VideoExtensions).Contains(urlPathExtension)) ? urlPathExtension : ".img");
				await DownloadToCache(item, defaultExtension);
			}
			catch (Exception)
			{
			}
		}
	}

	private void CleanupStaleCacheFiles(string apiResponse)
	{
		try
		{
			if (!Directory.Exists(_cacheFolderPath))
			{
				return;
			}
			HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			List<string> list = ParseAllUrls(apiResponse, AllowVideoBackground);
			if (list.Count == 0)
			{
				return;
			}
			foreach (string item in list)
			{
				hashSet.Add(ComputeUrlHash(item));
			}
			string[] files = Directory.GetFiles(_cacheFolderPath);
			foreach (string path in files)
			{
				string fileName = Path.GetFileName(path);
				bool flag = ((fileName == "api_cn.json" || fileName == "api_os.json") ? true : false);
				if (!flag && !fileName.EndsWith(".tmp", StringComparison.OrdinalIgnoreCase) && !hashSet.Contains(Path.GetFileNameWithoutExtension(fileName)))
				{
					try
					{
						File.Delete(path);
					}
					catch
					{
					}
				}
			}
		}
		catch
		{
		}
	}

	public async Task<BackgroundRenderResult> GetSpecificOnlineBackgroundAsync(string url, bool isVideo)
	{
		if (isVideo && !AllowVideoBackground)
		{
			return null;
		}
		try
		{
			BackgroundRenderResult backgroundRenderResult = await LoadFromCacheOrNull(url, isVideo);
			if (backgroundRenderResult != null)
			{
				return backgroundRenderResult;
			}
			string defaultExtension = (isVideo ? GetVideoExtension(url) : ".img");
			await DownloadToCache(url, defaultExtension);
			return await LoadFromCacheOrNull(url, isVideo);
		}
		catch (Exception)
		{
			return null;
		}
	}

	public async Task<BackgroundRenderResult> GetCustomBackgroundAsync(string filePath)
	{
		if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath))
		{
			return null;
		}
		if (_cachedCustomBackground != null && filePath == _customBackgroundPath)
		{
			return _cachedCustomBackground;
		}
		try
		{
			bool flag;
			switch (Path.GetExtension(filePath).ToLowerInvariant())
			{
			case ".mp4":
			case ".webm":
			case ".mkv":
			case ".avi":
			case ".mov":
				flag = true;
				break;
			default:
				flag = false;
				break;
			}
			bool flag2 = flag;
			if (flag2 && !AllowVideoBackground)
			{
				return null;
			}
			BackgroundRenderResult backgroundRenderResult;
			if (flag2)
			{
				MediaSource videoSource = MediaSource.CreateFromUri(new Uri(filePath));
				backgroundRenderResult = new BackgroundRenderResult
				{
					VideoSource = videoSource,
					IsVideo = true
				};
			}
			else
			{
				ImageSource imageSource = await BackgroundImageLoader.LoadFileAsync(filePath);
				backgroundRenderResult = new BackgroundRenderResult
				{
					ImageSource = imageSource,
					IsVideo = false
				};
			}
			_cachedCustomBackground = backgroundRenderResult;
			_customBackgroundPath = filePath;
			return backgroundRenderResult;
		}
		catch (Exception)
		{
			return null;
		}
	}

	public async Task PreloadImageBackgroundsAsync(IEnumerable<string> imageUrls)
	{
		foreach (string imageUrl in imageUrls)
		{
			try
			{
				await DownloadToCache(imageUrl, ".img");
			}
			catch (Exception)
			{
			}
		}
	}

	public async Task CacheAllBackgroundsAsync(ServerType server)
	{
		_ = 1;
		try
		{
			string apiCachePath = GetApiCachePath(server);
			if (File.Exists(apiCachePath))
			{
				string json = await File.ReadAllTextAsync(apiCachePath);
				await PreloadAllFromResponse(json);
				CleanupStaleCacheFiles(json);
			}
		}
		catch (Exception)
		{
		}
	}

	public void ClearBackground()
	{
		if (Directory.Exists(_cacheFolderPath))
		{
			try
			{
				string[] files = Directory.GetFiles(_cacheFolderPath);
				for (int i = 0; i < files.Length; i++)
				{
					File.Delete(files[i]);
				}
			}
			catch
			{
			}
		}
		_cachedBackground = null;
		_currentBackgroundUrl = null;
		ReleaseVideoCache();
	}

	public void ClearCustomBackground()
	{
		_customBackgroundPath = null;
		_cachedCustomBackground = null;
		ReleaseVideoCache();
	}

	public void ClearImageCaches()
	{
		_cachedBackground = null;
		_currentBackgroundUrl = null;
		_cachedCustomBackground = null;
		_customBackgroundPath = null;
		_cachedFallbackBackground = null;
	}

	private async Task DownloadToCache(string url, string defaultExtension)
	{
		await _downloadLock.WaitAsync();
		try
		{
			await DownloadToCacheCoreAsync(url, defaultExtension);
		}
		finally
		{
			_downloadLock.Release();
		}
	}

	private async Task DownloadToCacheCoreAsync(string url, string defaultExtension)
	{
		string urlPathExtension = GetUrlPathExtension(url);
		if (((urlPathExtension != null && ((ReadOnlySpan<string>)VideoExtensions).Contains(urlPathExtension)) || (urlPathExtension == null && ((ReadOnlySpan<string>)VideoExtensions).Contains(defaultExtension))) && !AllowVideoBackground)
		{
			return;
		}
		string fileName = GetCacheFileName(url, defaultExtension);
		string cachedFilePath = Path.Combine(_cacheFolderPath, fileName);
		if (File.Exists(cachedFilePath) && new FileInfo(cachedFilePath).Length > 0)
		{
			return;
		}
		Directory.CreateDirectory(_cacheFolderPath);
		using CancellationTokenSource timeout = new CancellationTokenSource(TimeSpan.FromSeconds(30.0));
		using HttpResponseMessage response = await _httpClient.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, timeout.Token);
		response.EnsureSuccessStatusCode();
		if (GetUrlPathExtension(url) == null)
		{
			string extensionFromContentType = GetExtensionFromContentType(response.Content.Headers.ContentType?.MediaType, defaultExtension);
			if (!string.Equals(extensionFromContentType, defaultExtension, StringComparison.OrdinalIgnoreCase))
			{
				fileName = GetCacheFileName(url, extensionFromContentType);
				cachedFilePath = Path.Combine(_cacheFolderPath, fileName);
				if (File.Exists(cachedFilePath) && new FileInfo(cachedFilePath).Length > 0)
				{
					return;
				}
			}
		}
		string tempFile = Path.Combine(_cacheFolderPath, $"{fileName}.{Guid.NewGuid():N}.tmp");
		try
		{
			await using Stream contentStream = await response.Content.ReadAsStreamAsync(timeout.Token);
			await using (FileStream fileStream = new FileStream(tempFile, FileMode.CreateNew, FileAccess.Write))
			{
				await contentStream.CopyToAsync(fileStream, timeout.Token);
				if (fileStream.Length == 0L)
				{
					throw new InvalidDataException("Background_EmptyDownload".GetLocalized());
				}
			}
			File.Move(tempFile, cachedFilePath, overwrite: true);
		}
		finally
		{
			try
			{
				File.Delete(tempFile);
			}
			catch (Exception)
			{
			}
		}
	}

	private static string GetExtensionFromContentType(string? mediaType, string defaultExtension)
	{
		if (string.IsNullOrEmpty(mediaType))
		{
			return defaultExtension;
		}
		string text = mediaType.ToLowerInvariant();
		if (text.Contains("webm"))
		{
			return ".webm";
		}
		if (text.Contains("mp4"))
		{
			return ".mp4";
		}
		if (text.Contains("matroska"))
		{
			return ".mkv";
		}
		if (text.Contains("quicktime"))
		{
			return ".mov";
		}
		if (text.StartsWith("image/"))
		{
			return ".img";
		}
		return defaultExtension;
	}

	private string GetApiCachePath(ServerType server)
	{
		string path = ((server == ServerType.OS) ? "api_os.json" : "api_cn.json");
		return Path.Combine(_cacheFolderPath, path);
	}

	private async Task SaveApiCacheAsync(ServerType server, string json)
	{
		try
		{
			Directory.CreateDirectory(_cacheFolderPath);
			await File.WriteAllTextAsync(GetApiCachePath(server), json);
		}
		catch (Exception)
		{
		}
	}

	private static string ComputeUrlHash(string url)
	{
		return Convert.ToHexString(MD5.HashData(Encoding.UTF8.GetBytes(url))).ToLower();
	}

	private static string? GetUrlPathExtension(string url)
	{
		try
		{
			string text = Path.GetExtension(new Uri(url).AbsolutePath)?.ToLowerInvariant();
			return string.IsNullOrEmpty(text) ? null : text;
		}
		catch
		{
			return null;
		}
	}

	private static string GetVideoExtension(string url)
	{
		string urlPathExtension = GetUrlPathExtension(url);
		if (urlPathExtension == null || !((ReadOnlySpan<string>)VideoExtensions).Contains(urlPathExtension))
		{
			return ".mp4";
		}
		return urlPathExtension;
	}

	private string GetCacheFileName(string url, string defaultExtension = ".mp4")
	{
		string text = GetUrlPathExtension(url) ?? defaultExtension;
		return ComputeUrlHash(url) + text;
	}

	private static string ComputeMD5(string input)
	{
		return Convert.ToHexString(MD5.HashData(Encoding.UTF8.GetBytes(input))).ToLower();
	}

	public async Task<BackgroundRenderResult> GetFallbackBackgroundAsync()
	{
		if (_cachedFallbackBackground != null)
		{
			return _cachedFallbackBackground;
		}
		try
		{
			ImageSource imageSource = await BackgroundImageLoader.LoadFallbackAsync();
			BackgroundRenderer backgroundRenderer = this;
			BackgroundRenderResult obj = new BackgroundRenderResult
			{
				ImageSource = imageSource,
				IsVideo = false,
				IsFallback = true
			};
			BackgroundRenderResult result = obj;
			backgroundRenderer._cachedFallbackBackground = obj;
			return result;
		}
		catch (Exception)
		{
			return null;
		}
	}
}
