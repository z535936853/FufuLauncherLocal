using System;
using System.Buffers;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.IO.Hashing;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Helpers;

namespace FufuLauncher.Services.CycleChallenge;

public static class RemoteImageCache
{
	public static readonly TimeSpan CacheMaxAge = TimeSpan.FromDays(90.0);

	public const int MaxCachedImageCount = 500;

	private const int MaxRetryCount = 3;

	private static readonly TimeSpan DownloadTimeout = TimeSpan.FromSeconds(60.0);

	private const int CacheKeyByteCount = 24;

	private static readonly ConcurrentDictionary<string, Lazy<Task<string?>>> InFlight = new ConcurrentDictionary<string, Lazy<Task<string>>>(StringComparer.Ordinal);

	private static readonly HttpClient HttpClient = CreateHttpClient();

	public static string CacheFolder => Path.Combine(AppPaths.DataDir, "cyclechallenge", "images");

	private static HttpClient CreateHttpClient()
	{
		return new HttpClient(new SocketsHttpHandler
		{
			AutomaticDecompression = DecompressionMethods.All,
			EnableMultipleHttp2Connections = true,
			PooledConnectionLifetime = TimeSpan.FromMinutes(5.0),
			ConnectTimeout = TimeSpan.FromSeconds(15.0),
			AllowAutoRedirect = true,
			MaxAutomaticRedirections = 5
		})
		{
			DefaultVersionPolicy = HttpVersionPolicy.RequestVersionOrHigher,
			Timeout = Timeout.InfiniteTimeSpan
		};
	}

	public static async Task<string?> GetAsync(Uri? uri, CancellationToken cancellationToken = default(CancellationToken))
	{
		try
		{
			if ((object)uri == null || !uri.IsAbsoluteUri)
			{
				return null;
			}
			if (!IsHttpUri(uri))
			{
				return null;
			}
			if (cancellationToken.IsCancellationRequested)
			{
				return null;
			}
			string key = uri.ToString();
			Lazy<Task<string>> orAdd = InFlight.GetOrAdd(key, (string _) => new Lazy<Task<string>>(() => StartDownload(key, uri), LazyThreadSafetyMode.ExecutionAndPublication));
			Task<string?> shared = orAdd.Value;
			try
			{
				return await shared.WaitAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (OperationCanceledException)
			{
				return null;
			}
			catch (Exception)
			{
				return null;
			}
			finally
			{
				RemoveEntry(key, shared);
			}
		}
		catch (Exception)
		{
			return null;
		}
	}

	public static void Invalidate(Uri? uri)
	{
		try
		{
			if ((object)uri != null && uri.IsAbsoluteUri)
			{
				string text = Path.Combine(CacheFolder, GetCacheFileName(uri));
				DeleteFileIfExists(text);
				DeleteFileIfExists(text + ".tmp");
				string key = uri.ToString();
				if (InFlight.TryGetValue(key, out Lazy<Task<string>> value) && value.IsValueCreated && value.Value.IsCompleted)
				{
					InFlight.TryRemove(key, out Lazy<Task<string>> _);
				}
			}
		}
		catch (Exception)
		{
		}
	}

	public static async Task CleanupAsync(CancellationToken cancellationToken = default(CancellationToken))
	{
		try
		{
			await Task.Run(delegate
			{
				CleanupCore(cancellationToken);
			}, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception)
		{
		}
	}

	private static Task<string?> StartDownload(string key, Uri uri)
	{
		Task<string?> task = DownloadWithRetryAsync(uri);
		task.ContinueWith(delegate(Task<string?> completed)
		{
			RemoveEntry(key, completed);
		}, CancellationToken.None, TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
		return task;
	}

	private static void RemoveEntry(string key, Task<string?> task)
	{
		try
		{
			if (InFlight.TryGetValue(key, out Lazy<Task<string>> value) && value.IsValueCreated && value.Value == task)
			{
				InFlight.TryRemove(key, out Lazy<Task<string>> _);
			}
		}
		catch (Exception)
		{
		}
	}

	private static async Task<string?> DownloadWithRetryAsync(Uri uri)
	{
		string cacheFolder = CacheFolder;
		string filePath = Path.Combine(cacheFolder, GetCacheFileName(uri));
		try
		{
			Directory.CreateDirectory(cacheFolder);
			if (IsUsableCacheFile(filePath))
			{
				return filePath;
			}
			DeleteFileIfExists(filePath);
			for (int attempt = 0; attempt <= 3; attempt++)
			{
				if (IsUsableCacheFile(filePath))
				{
					return filePath;
				}
				try
				{
					await DownloadFileAsync(uri, filePath + ".tmp", filePath).ConfigureAwait(continueOnCapturedContext: false);
					if (IsUsableCacheFile(filePath))
					{
						return filePath;
					}
					throw new IOException("Cache_EmptyDownloadedFile".GetLocalized());
				}
				catch (Exception ex) when (((ex is HttpRequestException || ex is IOException || ex is TaskCanceledException || ex is OperationCanceledException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
				{
					if (attempt < 3)
					{
						try
						{
							await Task.Delay(TimeSpan.FromMilliseconds(200 * (attempt + 1))).ConfigureAwait(continueOnCapturedContext: false);
						}
						catch (Exception)
						{
							break;
						}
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

	private static async Task DownloadFileAsync(Uri uri, string tmpPath, string finalPath)
	{
		using CancellationTokenSource timeoutCts = new CancellationTokenSource(DownloadTimeout);
		CancellationToken token = timeoutCts.Token;
		using (FileStream fs = File.Open(tmpPath, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None))
		{
			using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, uri);
			if (fs.Length > 0)
			{
				request.Headers.Range = new RangeHeaderValue(fs.Length, null);
			}
			using HttpResponseMessage response = await HttpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, token).ConfigureAwait(continueOnCapturedContext: false);
			response.EnsureSuccessStatusCode();
			ContentRangeHeaderValue contentRange = response.Content.Headers.ContentRange;
			if (contentRange != null)
			{
				long? num = contentRange.From;
				if (num.HasValue && num.GetValueOrDefault() > 0)
				{
					fs.Position = contentRange.From.Value;
					goto IL_01b4;
				}
			}
			fs.Position = 0L;
			fs.SetLength(0L);
			goto IL_01b4;
			IL_01b4:
			using Stream body = await response.Content.ReadAsStreamAsync(token).ConfigureAwait(continueOnCapturedContext: false);
			await body.CopyToAsync(fs, token).ConfigureAwait(continueOnCapturedContext: false);
			await fs.FlushAsync(token).ConfigureAwait(continueOnCapturedContext: false);
		}
		File.Move(tmpPath, finalPath, overwrite: true);
	}

	private static bool IsUsableCacheFile(string path)
	{
		try
		{
			FileInfo fileInfo = new FileInfo(path);
			return fileInfo.Exists && fileInfo.Length > 0 && DateTime.UtcNow - fileInfo.LastWriteTimeUtc <= CacheMaxAge;
		}
		catch (Exception)
		{
			return false;
		}
	}

	private static string GetCacheFileName(Uri uri)
	{
		string text = uri.ToString();
		byte[] array = ArrayPool<byte>.Shared.Rent(Encoding.UTF8.GetMaxByteCount(text.Length));
		try
		{
			int bytes = Encoding.UTF8.GetBytes(text.AsSpan(), array);
			ReadOnlySpan<byte> source = array.AsSpan(0, bytes);
			Span<byte> span = stackalloc byte[24];
			XxHash64.Hash(source, span.Slice(0, 8), 0L);
			MD5.HashData(source, span.Slice(8));
			return Convert.ToHexString(span);
		}
		finally
		{
			ArrayPool<byte>.Shared.Return(array);
		}
	}

	private static void DeleteFileIfExists(string path)
	{
		try
		{
			if (File.Exists(path))
			{
				File.Delete(path);
			}
		}
		catch (Exception)
		{
		}
	}

	private static void CleanupCore(CancellationToken cancellationToken)
	{
		string cacheFolder = CacheFolder;
		if (!Directory.Exists(cacheFolder))
		{
			return;
		}
		DateTime utcNow = DateTime.UtcNow;
		DateTime dateTime = utcNow - TimeSpan.FromDays(1.0);
		List<FileInfo> list = new List<FileInfo>();
		foreach (string item in Directory.EnumerateFiles(cacheFolder))
		{
			if (cancellationToken.IsCancellationRequested)
			{
				return;
			}
			try
			{
				FileInfo fileInfo = new FileInfo(item);
				if (!fileInfo.Exists)
				{
					continue;
				}
				if (string.Equals(fileInfo.Extension, ".tmp", StringComparison.OrdinalIgnoreCase))
				{
					if (fileInfo.LastWriteTimeUtc < dateTime)
					{
						DeleteFileIfExists(item);
					}
				}
				else if (utcNow - fileInfo.LastWriteTimeUtc > CacheMaxAge)
				{
					DeleteFileIfExists(item);
				}
				else
				{
					list.Add(fileInfo);
				}
			}
			catch (Exception)
			{
			}
		}
		if (list.Count <= 500)
		{
			return;
		}
		int count = list.Count - 500;
		foreach (FileInfo item2 in list.OrderBy((FileInfo f) => f.LastWriteTimeUtc).Take(count))
		{
			if (cancellationToken.IsCancellationRequested)
			{
				break;
			}
			DeleteFileIfExists(item2.FullName);
		}
	}

	private static bool IsHttpUri(Uri uri)
	{
		if (!string.Equals(uri.Scheme, Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase))
		{
			return string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}
}
