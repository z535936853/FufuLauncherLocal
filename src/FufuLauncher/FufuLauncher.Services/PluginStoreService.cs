using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Sockets;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using FufuLauncher.Helpers;
using FufuLauncher.Models;
using FufuLauncher.Services.PluginMirror;

namespace FufuLauncher.Services;

public class PluginStoreService
{
	private readonly HttpClient _httpClient;

	private readonly PluginMirrorDownloadService _mirrorDownloadService;

	private static readonly string ClientVersion = Assembly.GetEntryAssembly()?.GetName().Version?.ToString() ?? "1.0.0.0";

	private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
	{
		PropertyNameCaseInsensitive = true,
		DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
	};

	public PluginStoreService(PluginMirrorDownloadService mirrorDownloadService)
	{
		_mirrorDownloadService = mirrorDownloadService;
		HttpClientHandler handler = new HttpClientHandler
		{
			AllowAutoRedirect = true,
			MaxAutomaticRedirections = 5,
			UseCookies = false
		};
		_httpClient = new HttpClient(handler)
		{
			Timeout = TimeSpan.FromSeconds(30.0),
			DefaultRequestHeaders = 
			{
				UserAgent = 
				{
					new ProductInfoHeaderValue("Fufu-Launcher", ClientVersion)
				},
				Accept = 
				{
					new MediaTypeWithQualityHeaderValue("application/json")
				}
			}
		};
	}

	private static string GetCurrentLang()
	{
		string currentCulture = ResourceExtensions.CurrentCulture;
		if (!string.IsNullOrEmpty(currentCulture))
		{
			return currentCulture;
		}
		return "";
	}

	private static string AppendTokens(string url, string? dlToken, string? accessToken)
	{
		UriBuilder uriBuilder = new UriBuilder(url);
		NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(uriBuilder.Query);
		if (!string.IsNullOrWhiteSpace(dlToken))
		{
			nameValueCollection["dl_token"] = dlToken;
		}
		if (!string.IsNullOrWhiteSpace(accessToken))
		{
			nameValueCollection["access_token"] = accessToken;
		}
		uriBuilder.Query = nameValueCollection.ToString();
		return uriBuilder.ToString();
	}

	private static string NormalizePluginUrl(string? url)
	{
		if (string.IsNullOrWhiteSpace(url))
		{
			return string.Empty;
		}
		string text = "offline://desktop";
		if (!text.Contains("localhost") && !text.Contains("127.0.0.1"))
		{
			return url;
		}
		try
		{
			Uri uri = new Uri(url);
			Uri uri2 = new Uri(text);
			return new UriBuilder(uri)
			{
				Scheme = uri2.Scheme,
				Host = uri2.Host,
				Port = uri2.Port
			}.ToString();
		}
		catch
		{
			return url;
		}
	}

	private static void NormalizePluginUrls(PluginStoreItem item)
	{
		if (item != null)
		{
			item.LuaInstallUrl = NormalizePluginUrl(item.LuaInstallUrl);
			item.LuaUninstallUrl = NormalizePluginUrl(item.LuaUninstallUrl);
			item.DownloadUrl = NormalizePluginUrl(item.DownloadUrl);
		}
	}

	private static void CheckBodyForErrorGate(string body, string pluginId)
	{
		if (string.IsNullOrWhiteSpace(body) || !body.TrimStart().StartsWith("{"))
		{
			return;
		}
		try
		{
			GateErrorResponse gateErrorResponse = JsonSerializer.Deserialize<GateErrorResponse>(body, JsonOptions);
			if (gateErrorResponse == null || gateErrorResponse.Retcode == 0)
			{
				return;
			}
			if (gateErrorResponse.Retcode == 403)
			{
				if (gateErrorResponse.Data?.VerifyUrl != null)
				{
					throw new CaptchaRequiredException(gateErrorResponse.Data.VerifyUrl, pluginId);
				}
				throw new InvalidOperationException(gateErrorResponse.Message ?? "PluginStoreAccessDenied".GetLocalized());
			}
			if (gateErrorResponse.Retcode == 404)
			{
				throw new PrivatePluginAccessException(pluginId, gateErrorResponse.Message ?? "PluginStorePrivateAccessRequired".GetLocalized());
			}
			throw new InvalidOperationException(gateErrorResponse.Message ?? $"Server error (retcode={gateErrorResponse.Retcode})");
		}
		catch (JsonException)
		{
		}
		catch (CaptchaRequiredException)
		{
			throw;
		}
		catch (PrivatePluginAccessException)
		{
			throw;
		}
		catch (InvalidOperationException)
		{
			throw;
		}
	}

	public async Task<PluginListData> GetPluginListAsync(string? category = null, string? search = null, string sort = "popular", int page = 1, int pageSize = 20)
	{
		if (!LocalFiles.HasOnlineStore)
		{
			return new PluginListData
			{
				Page = Math.Max(1, page)
			};
		}
		List<string> list = new List<string>
		{
			"sort=" + Uri.EscapeDataString(sort),
			$"page={page}",
			$"page_size={pageSize}"
		};
		string currentLang = GetCurrentLang();
		if (!string.IsNullOrEmpty(currentLang))
		{
			list.Add("lang=" + Uri.EscapeDataString(currentLang));
		}
		if (!string.IsNullOrWhiteSpace(category))
		{
			list.Add("category=" + Uri.EscapeDataString(category));
		}
		if (!string.IsNullOrWhiteSpace(search))
		{
			list.Add("search=" + Uri.EscapeDataString(search));
		}
		string requestUri = "offline://desktop/api/v1/plugins/list?" + string.Join("&", list);
		try
		{
			PluginListData pluginListData = DeserializeResponse<PluginListData>(await _httpClient.GetStringAsync(requestUri))?.Data ?? new PluginListData();
			if (pluginListData.Plugins != null)
			{
				foreach (PluginStoreItem plugin in pluginListData.Plugins)
				{
					NormalizePluginUrls(plugin);
				}
			}
			return pluginListData;
		}
		catch (HttpRequestException ex) when (ex.InnerException is SocketException)
		{
			throw new InvalidOperationException("PluginStoreServerUnreachable".GetLocalized(), ex);
		}
		catch (TaskCanceledException)
		{
			throw new InvalidOperationException("PluginStoreServerTimeout".GetLocalized());
		}
		catch (Exception ex3)
		{
			throw new InvalidOperationException(string.Format("PluginStoreLoadListFailed".GetLocalized(), ex3.Message), ex3);
		}
	}

	public async Task<PluginStoreItem?> GetPluginDetailAsync(string pluginId, string? accessToken = null)
	{
		if (!LocalFiles.HasOnlineStore)
		{
			return null;
		}
		string text = "offline://desktop/api/v1/plugins/detail?id=" + Uri.EscapeDataString(pluginId);
		string currentLang = GetCurrentLang();
		if (!string.IsNullOrEmpty(currentLang))
		{
			text = text + "&lang=" + Uri.EscapeDataString(currentLang);
		}
		if (!string.IsNullOrWhiteSpace(accessToken))
		{
			text = text + "&access_token=" + Uri.EscapeDataString(accessToken);
		}
		try
		{
			PluginStoreItem pluginStoreItem = DeserializeResponse<PluginStoreItem>(await _httpClient.GetStringAsync(text))?.Data;
			if (pluginStoreItem != null)
			{
				NormalizePluginUrls(pluginStoreItem);
			}
			return pluginStoreItem;
		}
		catch (HttpRequestException ex) when (ex.InnerException is SocketException)
		{
			throw new InvalidOperationException("PluginStoreServerUnreachable".GetLocalized(), ex);
		}
		catch (TaskCanceledException)
		{
			throw new InvalidOperationException("PluginStoreServerTimeout".GetLocalized());
		}
		catch (Exception)
		{
			throw;
		}
	}

	public async Task<List<PluginStoreCategory>> GetCategoriesAsync()
	{
		if (!LocalFiles.HasOnlineStore)
		{
			return new List<PluginStoreCategory>();
		}
		try
		{
			string text = "offline://desktop/api/v1/plugins/categories";
			string currentLang = GetCurrentLang();
			if (!string.IsNullOrEmpty(currentLang))
			{
				text = text + "?lang=" + Uri.EscapeDataString(currentLang);
			}
			return DeserializeResponse<CategoriesData>(await _httpClient.GetStringAsync(text))?.Data?.Categories ?? new List<PluginStoreCategory>();
		}
		catch (HttpRequestException ex) when (ex.InnerException is SocketException)
		{
			return new List<PluginStoreCategory>();
		}
		catch (TaskCanceledException)
		{
			return new List<PluginStoreCategory>();
		}
		catch (Exception)
		{
			throw;
		}
	}

	public async Task<PluginStatsData> GetPluginStatsAsync(string pluginId, string? accessToken = null)
	{
		if (!LocalFiles.HasOnlineStore)
		{
			return new PluginStatsData();
		}
		string text = "offline://desktop/api/v1/plugins/stats?id=" + Uri.EscapeDataString(pluginId);
		if (!string.IsNullOrWhiteSpace(accessToken))
		{
			text = text + "&access_token=" + Uri.EscapeDataString(accessToken);
		}
		try
		{
			return DeserializeResponse<PluginStatsData>(await _httpClient.GetStringAsync(text))?.Data ?? new PluginStatsData();
		}
		catch (Exception)
		{
			return new PluginStatsData();
		}
	}

	public async Task<LeaderboardData> GetLeaderboardAsync(int limit = 20)
	{
		if (!LocalFiles.HasOnlineStore)
		{
			return new LeaderboardData();
		}
		string requestUri = $"{"offline://desktop/api/v1/plugins/leaderboard"}?limit={limit}";
		try
		{
			return DeserializeResponse<LeaderboardData>(await _httpClient.GetStringAsync(requestUri))?.Data ?? new LeaderboardData();
		}
		catch (Exception)
		{
			return new LeaderboardData();
		}
	}

	public async Task<DownloadTokenResponse> GetDownloadTokenAsync(string pluginId, string geetestCaptchaId, string lotNumber, string passToken, string genTime, string captchaOutput)
	{
		string requestUri = "offline://desktop/api/v1/plugins/download-token";
		var value = new
		{
			id = pluginId,
			geetest_captcha_id = geetestCaptchaId,
			geetest_lot_number = lotNumber,
			geetest_pass_token = passToken,
			geetest_gen_time = genTime,
			geetest_captcha_output = captchaOutput
		};
		try
		{
			StringContent content = new StringContent(JsonSerializer.Serialize(value, JsonOptions), Encoding.UTF8, "application/json");
			PluginStoreResponse<DownloadTokenResponse> pluginStoreResponse = DeserializeResponse<DownloadTokenResponse>(await (await _httpClient.PostAsync(requestUri, content)).Content.ReadAsStringAsync());
			if (pluginStoreResponse != null && pluginStoreResponse.Retcode == 0 && pluginStoreResponse.Data != null)
			{
				return pluginStoreResponse.Data;
			}
			throw new InvalidOperationException(pluginStoreResponse?.Message ?? "PluginStoreCaptchaFailed".GetLocalized());
		}
		catch (CaptchaRequiredException)
		{
			throw;
		}
		catch (Exception ex2)
		{
			throw new InvalidOperationException(string.Format("PluginStoreCaptchaFailed".GetLocalized(), ex2.Message), ex2);
		}
	}

	public async Task<PrivateAccessResponse> GetPrivateAccessAsync(string pluginId, string accessKey)
	{
		string requestUri = "offline://desktop/api/v1/plugins/private-access";
		var value = new
		{
			id = pluginId,
			access_key = accessKey
		};
		try
		{
			StringContent content = new StringContent(JsonSerializer.Serialize(value, JsonOptions), Encoding.UTF8, "application/json");
			PluginStoreResponse<PrivateAccessResponse> pluginStoreResponse = DeserializeResponse<PrivateAccessResponse>(await (await _httpClient.PostAsync(requestUri, content)).Content.ReadAsStringAsync());
			if (pluginStoreResponse != null && pluginStoreResponse.Retcode == 0 && pluginStoreResponse.Data != null)
			{
				if (pluginStoreResponse.Data.Plugin != null)
				{
					NormalizePluginUrls(pluginStoreResponse.Data.Plugin);
				}
				return pluginStoreResponse.Data;
			}
			throw new InvalidOperationException(pluginStoreResponse?.Message ?? "PluginStorePrivateAccessDenied".GetLocalized());
		}
		catch (Exception ex) when (!(ex is InvalidOperationException))
		{
			throw new InvalidOperationException(string.Format("PluginStorePrivateAccessDenied".GetLocalized(), ex.Message), ex);
		}
	}

	public async Task<string> DownloadLuaScriptAsync(string luaUrl, string? expectedHash = null, string? dlToken = null, string? accessToken = null)
	{
		string requestUri = AppendTokens(luaUrl, dlToken, accessToken);
		try
		{
			using HttpResponseMessage response = await _httpClient.GetAsync(requestUri, HttpCompletionOption.ResponseContentRead);
			string text = await response.Content.ReadAsStringAsync();
			CheckBodyForErrorGate(text, ExtractPluginIdFromUrl(luaUrl));
			if (!string.IsNullOrWhiteSpace(expectedHash))
			{
				PluginVerifier.VerifyLuaHash(text, expectedHash);
			}
			return text;
		}
		catch (CaptchaRequiredException)
		{
			throw;
		}
		catch (PrivatePluginAccessException)
		{
			throw;
		}
		catch (HashMismatchException)
		{
			throw;
		}
		catch (HttpRequestException ex4) when (ex4.InnerException is SocketException)
		{
			throw new InvalidOperationException("PluginStoreDownloadLuaFailed".GetLocalized(), ex4);
		}
		catch (Exception ex5)
		{
			throw new InvalidOperationException(string.Format("PluginStoreDownloadLuaError".GetLocalized(), ex5.Message), ex5);
		}
	}

	public async Task DownloadFileAsync(string fileUrl, string destinationPath, IProgress<DownloadProgressInfo>? progress = null, string? expectedHash = null, string? dlToken = null, string? accessToken = null, CancellationToken cancellationToken = default(CancellationToken))
	{
		string url = AppendTokens(fileUrl, dlToken, accessToken);
		if (!(await _mirrorDownloadService.TryDownloadViaMirrorAsync(this, url, destinationPath, progress, expectedHash, cancellationToken)))
		{
			await DownloadFileCoreAsync(url, destinationPath, progress, expectedHash, checkErrorGate: true, cancellationToken);
		}
	}

	internal async Task DownloadFileCoreAsync(string url, string destinationPath, IProgress<DownloadProgressInfo>? progress, string? expectedHash, bool checkErrorGate, CancellationToken cancellationToken)
	{
		_ = 8;
		try
		{
			using HttpResponseMessage response = await _httpClient.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
			if ((response.Content.Headers.ContentType?.MediaType ?? "").Contains("json"))
			{
				string text = await response.Content.ReadAsStringAsync();
				if (checkErrorGate)
				{
					CheckBodyForErrorGate(text, ExtractPluginIdFromUrl(url));
				}
				throw new InvalidOperationException(string.Format("PluginStoreHttpError".GetLocalized(), (int)response.StatusCode, (text.Length > 200) ? text.Substring(0, 200) : text));
			}
			long totalBytes = response.Content.Headers.ContentLength ?? (-1);
			await using Stream contentStream = await response.Content.ReadAsStreamAsync();
			await using FileStream fileStream = new FileStream(destinationPath, FileMode.Create, FileAccess.Write, FileShare.None, 8192, useAsync: true);
			using SHA256 sha256 = SHA256.Create();
			byte[] buffer = new byte[8192];
			long totalRead = 0L;
			Stopwatch stopwatch = Stopwatch.StartNew();
			long lastReportBytes = 0L;
			long lastReportMs = 0L;
			while (true)
			{
				int num;
				int bytesRead = (num = await contentStream.ReadAsync(buffer, 0, buffer.Length, cancellationToken));
				if (num <= 0)
				{
					break;
				}
				await fileStream.WriteAsync(buffer, 0, bytesRead, cancellationToken);
				if (!string.IsNullOrWhiteSpace(expectedHash))
				{
					sha256.TransformBlock(buffer, 0, bytesRead, null, 0);
				}
				totalRead += bytesRead;
				long elapsedMilliseconds = stopwatch.ElapsedMilliseconds;
				if (progress != null && (elapsedMilliseconds - lastReportMs >= 200 || totalRead == totalBytes))
				{
					long num2 = totalRead - lastReportBytes;
					long num3 = elapsedMilliseconds - lastReportMs;
					long speedBytesPerSecond = ((num3 > 0) ? ((long)((double)num2 * 1000.0 / (double)num3)) : 0);
					double num4 = ((totalBytes > 0) ? ((double)totalRead / (double)totalBytes * 100.0) : 0.0);
					progress.Report(new DownloadProgressInfo
					{
						Percent = Math.Round(num4, 1),
						BytesDownloaded = totalRead,
						TotalBytes = totalBytes,
						SpeedBytesPerSecond = speedBytesPerSecond,
						StatusText = string.Format("PluginStoreDownloading".GetLocalized(), (int)num4)
					});
					lastReportBytes = totalRead;
					lastReportMs = elapsedMilliseconds;
				}
			}
			await fileStream.FlushAsync();
			if (string.IsNullOrWhiteSpace(expectedHash))
			{
				return;
			}
			sha256.TransformFinalBlock(Array.Empty<byte>(), 0, 0);
			if (!string.Equals(PluginVerifier.BytesToHex(sha256.Hash), expectedHash, StringComparison.OrdinalIgnoreCase))
			{
				await fileStream.DisposeAsync();
				try
				{
					File.Delete(destinationPath);
				}
				catch (Exception)
				{
				}
				throw new HashMismatchException("PluginStoreHashMismatch".GetLocalized());
			}
		}
		catch (CaptchaRequiredException)
		{
			throw;
		}
		catch (PrivatePluginAccessException)
		{
			throw;
		}
		catch (HashMismatchException)
		{
			throw;
		}
		catch (OperationCanceledException)
		{
			try
			{
				File.Delete(destinationPath);
			}
			catch (Exception)
			{
			}
			throw;
		}
		catch (HttpRequestException ex7) when (ex7.InnerException is SocketException)
		{
			throw new InvalidOperationException("PluginStoreDownloadFileFailed".GetLocalized(), ex7);
		}
		catch (Exception ex8)
		{
			throw new InvalidOperationException(string.Format("PluginStoreDownloadFileError".GetLocalized(), ex8.Message), ex8);
		}
	}

	private static string ExtractPluginIdFromUrl(string url)
	{
		try
		{
			string[] array = new Uri(url).AbsolutePath.Trim('/').Split('/');
			if (array.Length >= 3)
			{
				string text = array[^1];
				int num = text.LastIndexOf('.');
				return (num > 0) ? text.Substring(0, num) : text;
			}
		}
		catch
		{
		}
		return "unknown";
	}

	private static PluginStoreResponse<T>? DeserializeResponse<T>(string json)
	{
		return JsonSerializer.Deserialize<PluginStoreResponse<T>>(json, JsonOptions);
	}
}
