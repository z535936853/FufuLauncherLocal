using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Constants;
using FufuLauncher.Helpers;
using Microsoft.UI.Xaml.Media;

namespace FufuLauncher.Services.Background;

public class BingWallpaperService
{
	private sealed class BingArchiveResponse
	{
		public List<BingImage>? Images { get; set; }
	}

	private sealed class BingHistoricalImage
	{
		public string? StartDate { get; set; }

		public string? Copyright { get; set; }

		public string? Title { get; set; }

		public string? UrlBase { get; set; }

		public string? Url { get; set; }
	}

	private sealed class BingImage
	{
		public string? Url { get; set; }

		public string? UrlBase { get; set; }

		public string? Copyright { get; set; }

		public string? Title { get; set; }

		public string? StartDate { get; set; }

		public string? EndDate { get; set; }

		public string? Hsh { get; set; }
	}

	private const string ApiHost = "https://www.bing.com";

	private const string HistoricalApiUrl = "https://bingw.jasonzeng.dev/?index=random&format=json";

	private const int ArchiveCount = 8;

	private const int MaxDownloadBytes = 31457280;

	private static readonly HttpClient HttpClient;

	private static readonly JsonSerializerOptions JsonOptions;

	private static readonly TimeSpan CacheDuration;

	private static readonly HashSet<string> SupportedMarkets;

	private readonly object _cacheLock = new object();

	private IReadOnlyList<BingWallpaperItem> _cachedWallpapers = Array.Empty<BingWallpaperItem>();

	private DateTime _cachedAtUtc = DateTime.MinValue;

	private string _cachedMarket = string.Empty;

	private static string CacheDirectory => Path.Combine(AppPaths.CacheDir, "BingBackground");

	private static string CacheImagePath => Path.Combine(CacheDirectory, "next.img");

	private static string CacheMetadataPath => Path.Combine(CacheDirectory, "next.json");

	static BingWallpaperService()
	{
		JsonOptions = new JsonSerializerOptions
		{
			PropertyNameCaseInsensitive = true
		};
		CacheDuration = TimeSpan.FromMinutes(30.0);
		SupportedMarkets = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
		{
			"zh-CN", "zh-TW", "en-US", "en-GB", "ja-JP", "ko-KR", "de-DE", "fr-FR", "es-ES", "es-MX",
			"pt-BR", "ru-RU", "it-IT", "id-ID", "hi-IN"
		};
		HttpClient = new HttpClient
		{
			Timeout = TimeSpan.FromSeconds(30.0)
		};
		HttpClient.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/145.0.0.0 Safari/537.36");
	}

	public async Task<IReadOnlyList<BingWallpaperItem>> GetWallpapersAsync(bool forceRefresh = false)
	{
		string market = ResolveMarket();
		if (!forceRefresh)
		{
			lock (_cacheLock)
			{
				if (_cachedWallpapers.Count > 0 && string.Equals(_cachedMarket, market, StringComparison.OrdinalIgnoreCase) && DateTime.UtcNow - _cachedAtUtc < CacheDuration)
				{
					return _cachedWallpapers;
				}
			}
		}
		try
		{
			IReadOnlyList<BingWallpaperItem> readOnlyList = await DownloadWallpapersAsync(market);
			if (readOnlyList.Count > 0)
			{
				lock (_cacheLock)
				{
					_cachedWallpapers = readOnlyList;
					_cachedMarket = market;
					_cachedAtUtc = DateTime.UtcNow;
				}
				return readOnlyList;
			}
		}
		catch (Exception)
		{
		}
		lock (_cacheLock)
		{
			return _cachedWallpapers;
		}
	}

	public async Task<BingWallpaperItem?> GetRandomWallpaperAsync(string? excludedUrl = null, int year = 0, bool officialOnly = false)
	{
		if (!officialOnly)
		{
			BingWallpaperItem bingWallpaperItem = await GetHistoricalRandomWallpaperAsync(year, excludedUrl);
			if (bingWallpaperItem != null)
			{
				return bingWallpaperItem;
			}
		}
		IReadOnlyList<BingWallpaperItem> readOnlyList = await GetWallpapersAsync();
		if (readOnlyList.Count == 0)
		{
			return null;
		}
		IReadOnlyList<BingWallpaperItem> readOnlyList2 = readOnlyList;
		if (!string.IsNullOrWhiteSpace(excludedUrl))
		{
			List<BingWallpaperItem> list = readOnlyList.Where((BingWallpaperItem item) => !string.Equals(item.Url, excludedUrl, StringComparison.OrdinalIgnoreCase)).ToList();
			if (list.Count > 0)
			{
				readOnlyList2 = list;
			}
		}
		return readOnlyList2[Random.Shared.Next(readOnlyList2.Count)];
	}

	public async Task<BingWallpaperLoadResult?> LoadCachedAsync()
	{
		_ = 1;
		try
		{
			if (!File.Exists(CacheImagePath) || !File.Exists(CacheMetadataPath))
			{
				return null;
			}
			BingWallpaperItem wallpaper = JsonSerializer.Deserialize<BingWallpaperItem>(await File.ReadAllTextAsync(CacheMetadataPath));
			if (wallpaper == null || string.IsNullOrWhiteSpace(wallpaper.Url))
			{
				return null;
			}
			ImageSource imageSource = await BackgroundImageLoader.LoadFileAsync(CacheImagePath);
			return new BingWallpaperLoadResult
			{
				Wallpaper = wallpaper,
				Result = new BackgroundRenderResult
				{
					ImageSource = imageSource,
					IsVideo = false
				}
			};
		}
		catch (Exception)
		{
			TryDelete(CacheImagePath);
			TryDelete(CacheMetadataPath);
			return null;
		}
	}

	public async Task<BingWallpaperLoadResult?> FetchAndCacheAsync(string? excludedUrl = null, int year = 0, bool officialOnly = false)
	{
		try
		{
			IReadOnlyList<BingWallpaperItem> wallpapers = await GetWallpapersAsync();
			BingWallpaperItem[] source = ((!officialOnly) ? (await Task.WhenAll(from _ in Enumerable.Range(0, 2)
				select GetHistoricalRandomWallpaperAsync(year, excludedUrl))) : Array.Empty<BingWallpaperItem>());
			List<BingWallpaperItem> list = (from result2 in source
				where result2 != null
				select (result2)).ToList();
			List<BingWallpaperItem> list2 = (from @group in wallpapers.Concat(list).GroupBy<BingWallpaperItem, string>((BingWallpaperItem bingWallpaperItem) => bingWallpaperItem.Url, StringComparer.OrdinalIgnoreCase)
				select @group.First()).ToList();
			if (list2.Count == 0)
			{
				return null;
			}
			HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			if (!string.IsNullOrWhiteSpace(excludedUrl))
			{
				hashSet.Add(excludedUrl);
			}
			TryAddCachedUrl(hashSet);
			List<BingWallpaperItem> list3 = new List<BingWallpaperItem>();
			foreach (BingWallpaperItem item in list)
			{
				if (list3.Count < 2)
				{
					if (!hashSet.Contains(item.Url) && !list3.Any((BingWallpaperItem existing) => string.Equals(existing.Url, item.Url, StringComparison.OrdinalIgnoreCase)))
					{
						list3.Add(item);
					}
					continue;
				}
				break;
			}
			foreach (BingWallpaperItem item2 in list2.OrderBy((BingWallpaperItem _) => Random.Shared.Next()))
			{
				if (list3.Count < 2)
				{
					if (!hashSet.Contains(item2.Url) && !list3.Any((BingWallpaperItem existing) => string.Equals(existing.Url, item2.Url, StringComparison.OrdinalIgnoreCase)))
					{
						list3.Add(item2);
					}
					continue;
				}
				break;
			}
			if (list3.Count == 0)
			{
				list3 = list2.OrderBy((BingWallpaperItem _) => Random.Shared.Next()).Take(2).ToList();
			}
			List<(BingWallpaperItem Item, byte[] Bytes)> successful = (await Task.WhenAll(list3.Select(async (BingWallpaperItem bingWallpaperItem) => (Item: bingWallpaperItem, Bytes: await DownloadImageAsync(bingWallpaperItem.Url))))).Where(delegate((BingWallpaperItem Item, byte[] Bytes) x)
			{
				byte[] item3 = x.Bytes;
				return item3 != null && item3.Length > 0;
			}).ToList();
			if (successful.Count == 0)
			{
				return null;
			}
			int displayIndex = 0;
			BackgroundRenderResult result = await CreateResultAsync(successful[0].Bytes);
			if (result == null && successful.Count > 1)
			{
				displayIndex = 1;
				result = await CreateResultAsync(successful[1].Bytes);
			}
			if (result == null)
			{
				return null;
			}
			if (displayIndex == 0 && successful.Count > 1)
			{
				await SaveCacheAsync(successful[1].Bytes, successful[1].Item);
			}
			return new BingWallpaperLoadResult
			{
				Wallpaper = successful[displayIndex].Item,
				Result = result
			};
		}
		catch (Exception)
		{
			return null;
		}
	}

	private static void TryAddCachedUrl(HashSet<string> excluded)
	{
		try
		{
			if (File.Exists(CacheMetadataPath))
			{
				BingWallpaperItem bingWallpaperItem = JsonSerializer.Deserialize<BingWallpaperItem>(File.ReadAllText(CacheMetadataPath));
				if (!string.IsNullOrWhiteSpace(bingWallpaperItem?.Url))
				{
					excluded.Add(bingWallpaperItem.Url);
				}
			}
		}
		catch
		{
		}
	}

	private static async Task<byte[]?> DownloadImageAsync(string url)
	{
		_ = 1;
		try
		{
			using HttpResponseMessage response = await HttpClient.GetAsync(url, HttpCompletionOption.ResponseHeadersRead);
			response.EnsureSuccessStatusCode();
			string text = response.Content.Headers.ContentType?.MediaType;
			if (string.IsNullOrEmpty(text) || !text.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
			{
				return null;
			}
			long? contentLength = response.Content.Headers.ContentLength;
			if (contentLength.HasValue && contentLength.GetValueOrDefault() > 31457280)
			{
				return null;
			}
			byte[] array = await response.Content.ReadAsByteArrayAsync();
			int num = array.Length;
			return (num > 0 && num <= 31457280) ? array : null;
		}
		catch (Exception)
		{
			return null;
		}
	}

	private static async Task<BackgroundRenderResult?> CreateResultAsync(byte[] bytes)
	{
		string temp = Path.Combine(Path.GetTempPath(), $"bing_display_{Guid.NewGuid():N}.img");
		try
		{
			await File.WriteAllBytesAsync(temp, bytes);
			ImageSource imageSource = await BackgroundImageLoader.LoadFileAsync(temp);
			return new BackgroundRenderResult
			{
				ImageSource = imageSource,
				IsVideo = false
			};
		}
		catch (Exception)
		{
			return null;
		}
		finally
		{
			TryDelete(temp);
		}
	}

	private static async Task SaveCacheAsync(byte[] bytes, BingWallpaperItem wallpaper)
	{
		_ = 1;
		try
		{
			Directory.CreateDirectory(CacheDirectory);
			string imageTemp = Path.Combine(CacheDirectory, $"next_{Guid.NewGuid():N}.tmp");
			await File.WriteAllBytesAsync(imageTemp, bytes);
			File.Move(imageTemp, CacheImagePath, overwrite: true);
			string metadataTemp = Path.Combine(CacheDirectory, $"next_{Guid.NewGuid():N}.json.tmp");
			await File.WriteAllTextAsync(metadataTemp, JsonSerializer.Serialize(wallpaper));
			File.Move(metadataTemp, CacheMetadataPath, overwrite: true);
		}
		catch (Exception)
		{
		}
	}

	private static void TryDelete(string path)
	{
		try
		{
			if (File.Exists(path))
			{
				File.Delete(path);
			}
		}
		catch
		{
		}
	}

	private static async Task<BingWallpaperItem?> GetHistoricalRandomWallpaperAsync(int year, string? excludedUrl)
	{
		for (int attempt = 0; attempt < 2; attempt++)
		{
			string text = BuildHistoricalApiUrl(year);
			if (string.IsNullOrEmpty(text))
			{
				return null;
			}
			try
			{
				BingHistoricalImage bingHistoricalImage = JsonSerializer.Deserialize<BingHistoricalImage>(await HttpClient.GetStringAsync(text), JsonOptions);
				if (bingHistoricalImage == null)
				{
					return null;
				}
				string url = bingHistoricalImage.Url;
				if (string.IsNullOrWhiteSpace(url))
				{
					return null;
				}
				string text2 = (url.StartsWith("http", StringComparison.OrdinalIgnoreCase) ? url : (url.StartsWith("//", StringComparison.Ordinal) ? ("https:" + url) : ("https://www.bing.com" + url)));
				if ((!string.IsNullOrWhiteSpace(excludedUrl) && string.Equals(text2, excludedUrl, StringComparison.OrdinalIgnoreCase)) || (year > 0 && !string.IsNullOrWhiteSpace(bingHistoricalImage.StartDate) && !bingHistoricalImage.StartDate.StartsWith(year.ToString(CultureInfo.InvariantCulture), StringComparison.Ordinal)))
				{
					continue;
				}
				string thumbnailUrl = text2;
				if (!string.IsNullOrWhiteSpace(bingHistoricalImage.UrlBase))
				{
					thumbnailUrl = (bingHistoricalImage.UrlBase.StartsWith("http", StringComparison.OrdinalIgnoreCase) ? bingHistoricalImage.UrlBase : ("https://www.bing.com" + bingHistoricalImage.UrlBase)) + "_400x240.jpg";
				}
				return new BingWallpaperItem
				{
					Url = text2,
					ThumbnailUrl = thumbnailUrl,
					Copyright = (bingHistoricalImage.Copyright?.Trim() ?? string.Empty),
					Title = (bingHistoricalImage.Title?.Trim() ?? string.Empty),
					StartDate = (bingHistoricalImage.StartDate ?? string.Empty),
					EndDate = string.Empty,
					Hash = (bingHistoricalImage.UrlBase ?? string.Empty),
					Market = "en-US"
				};
			}
			catch (Exception)
			{
				return null;
			}
		}
		return null;
	}

	private static string? BuildHistoricalApiUrl(int year)
	{
		if (year <= 0)
		{
			return "https://bingw.jasonzeng.dev/?index=random&format=json";
		}
		if (year < 2019 || year > DateTime.Today.Year)
		{
			return null;
		}
		DateTime today = DateTime.Today;
		DateTime dateTime = new DateTime(year, 1, 1);
		DateTime dateTime2 = new DateTime(2019, 3, 9);
		if (dateTime < dateTime2)
		{
			dateTime = dateTime2;
		}
		DateTime dateTime3 = ((year == today.Year) ? today : new DateTime(year, 12, 31));
		if (dateTime > dateTime3)
		{
			return null;
		}
		return ApiEndpoints.GetBingWallpaperHistoricalDateUrl(dateTime.AddDays(Random.Shared.Next((dateTime3 - dateTime).Days + 1)).ToString("yyyyMMdd", CultureInfo.InvariantCulture));
	}

	private static async Task<IReadOnlyList<BingWallpaperItem>> DownloadWallpapersAsync(string market)
	{
		string bingWallpaperArchiveUrl = ApiEndpoints.GetBingWallpaperArchiveUrl(8, market);
		BingArchiveResponse bingArchiveResponse = JsonSerializer.Deserialize<BingArchiveResponse>(await HttpClient.GetStringAsync(bingWallpaperArchiveUrl), JsonOptions);
		List<BingImage> list = bingArchiveResponse?.Images;
		if (list == null || list.Count <= 0)
		{
			return Array.Empty<BingWallpaperItem>();
		}
		List<BingWallpaperItem> list2 = new List<BingWallpaperItem>(bingArchiveResponse.Images.Count);
		foreach (BingImage image in bingArchiveResponse.Images)
		{
			if (!string.IsNullOrWhiteSpace(image.Url))
			{
				string text = (image.Url.StartsWith("http", StringComparison.OrdinalIgnoreCase) ? image.Url : ("https://www.bing.com" + image.Url));
				string thumbnailUrl = ((!string.IsNullOrWhiteSpace(image.UrlBase)) ? ("https://www.bing.com" + image.UrlBase + "_400x240.jpg") : text);
				list2.Add(new BingWallpaperItem
				{
					Url = text,
					ThumbnailUrl = thumbnailUrl,
					Copyright = (image.Copyright?.Trim() ?? string.Empty),
					Title = (image.Title?.Trim() ?? string.Empty),
					StartDate = (image.StartDate ?? string.Empty),
					EndDate = (image.EndDate ?? string.Empty),
					Hash = (image.Hsh ?? string.Empty),
					Market = market
				});
			}
		}
		return list2;
	}

	private static string ResolveMarket()
	{
		string text = ResourceExtensions.CurrentCulture;
		if (string.IsNullOrWhiteSpace(text))
		{
			text = Thread.CurrentThread.CurrentUICulture.Name;
		}
		if (SupportedMarkets.Contains(text))
		{
			return text;
		}
		foreach (string supportedMarket in SupportedMarkets)
		{
			if (text.StartsWith(supportedMarket.Substring(0, 2), StringComparison.OrdinalIgnoreCase))
			{
				return supportedMarket;
			}
		}
		return "en-US";
	}
}
