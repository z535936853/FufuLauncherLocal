using System;
using System.Buffers.Binary;
using System.Collections.Concurrent;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace FufuLauncher.Helpers;

public static class AccountAvatarPendantCache
{
	private const int MinImageBytes = 32;

	private const int DownloadAttempts = 3;

	private const int MaxCacheAgeDays = 30;

	private const string CacheFolderName = "AccountPendants";

	private const string TempSuffix = ".tmp";

	private static readonly TimeSpan FailureCooldown = TimeSpan.FromMinutes(1.0);

	private static readonly TimeSpan TempFileMaxAge = TimeSpan.FromHours(1.0);

	private static readonly byte[] PngSignature = new byte[8] { 137, 80, 78, 71, 13, 10, 26, 10 };

	private static readonly byte[] PngEndMark = new byte[12]
	{
		0, 0, 0, 0, 73, 69, 78, 68, 174, 66,
		96, 130
	};

	private static readonly HttpClient Http = CreateClient();

	private static readonly SemaphoreSlim Gate = new SemaphoreSlim(4, 4);

	private static readonly ConcurrentDictionary<string, Task<string?>> Pending = new ConcurrentDictionary<string, Task<string>>(StringComparer.Ordinal);

	private static readonly ConcurrentDictionary<string, DateTime> Failures = new ConcurrentDictionary<string, DateTime>(StringComparer.Ordinal);

	public static string CacheDirectory => Path.Combine(AppPaths.CacheDir, "AccountPendants");

	public static bool TryGetCachedFile(string? url, out string path)
	{
		path = string.Empty;
		if (!TryResolveUri(url, out Uri uri))
		{
			return false;
		}
		string text = ResolveCachePath(uri);
		if (!File.Exists(text))
		{
			return false;
		}
		path = text;
		return true;
	}

	public static Task<string?> EnsureCachedAsync(string? url, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!TryResolveUri(url, out Uri uri))
		{
			return Task.FromResult<string>(null);
		}
		Task<string> task = Start(uri.AbsoluteUri, forceRefresh: false);
		if (!cancellationToken.CanBeCanceled)
		{
			return task;
		}
		return task.WaitAsync(cancellationToken);
	}

	public static Task<bool> RefreshAsync(string? url, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!TryResolveUri(url, out Uri uri))
		{
			return Task.FromResult(result: false);
		}
		Task<bool> task = HasFileAsync(Start(uri.AbsoluteUri, forceRefresh: true));
		if (!cancellationToken.CanBeCanceled)
		{
			return task;
		}
		return task.WaitAsync(cancellationToken);
	}

	public static bool Invalidate(string? url)
	{
		if (!TryResolveUri(url, out Uri uri))
		{
			return false;
		}
		return TryDelete(ResolveCachePath(uri));
	}

	public static async Task PruneAsync(CancellationToken cancellationToken = default(CancellationToken))
	{
		try
		{
			if (!Directory.Exists(CacheDirectory))
			{
				return;
			}
			DateTime expireBefore = DateTime.UtcNow.AddDays(-30.0);
			foreach (string item in Directory.EnumerateFiles(CacheDirectory, "*", SearchOption.TopDirectoryOnly))
			{
				if (cancellationToken.IsCancellationRequested)
				{
					return;
				}
				try
				{
					FileInfo info = new FileInfo(item);
					if (info.Exists)
					{
						if (info.LastWriteTimeUtc < expireBefore || info.Length < 32)
						{
							info.Delete();
						}
						else if (info.Name.EndsWith(".tmp", StringComparison.OrdinalIgnoreCase) && info.LastWriteTimeUtc < DateTime.UtcNow - TempFileMaxAge)
						{
							info.Delete();
						}
						else if (!IsValidPayload(await File.ReadAllBytesAsync(item, cancellationToken).ConfigureAwait(continueOnCapturedContext: false)))
						{
							info.Delete();
						}
					}
				}
				catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
				{
				}
			}
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception)
		{
		}
	}

	private static Task<string?> Start(string url, bool forceRefresh)
	{
		string key = (forceRefresh ? "refresh:" : "ensure:") + url;
		if (Pending.TryGetValue(key, out Task<string> value))
		{
			return value;
		}
		Task<string> task = RunAsync(url, forceRefresh);
		Pending[key] = task;
		task.ContinueWith((Task<string?> t) => Pending.TryRemove(key, out Task<string> _), CancellationToken.None, TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
		return task;
	}

	private static async Task<bool> HasFileAsync(Task<string?> task)
	{
		return !string.IsNullOrEmpty(await task.ConfigureAwait(continueOnCapturedContext: false));
	}

	private static async Task<string?> RunAsync(string url, bool forceRefresh)
	{
		_ = 2;
		try
		{
			Uri uri = new Uri(url, UriKind.Absolute);
			string path = ResolveCachePath(uri);
			bool exists = File.Exists(path);
			bool flag = exists;
			if (flag)
			{
				flag = IsValidPayload(await File.ReadAllBytesAsync(path).ConfigureAwait(continueOnCapturedContext: false));
			}
			bool existingValid = flag;
			if (exists && !existingValid)
			{
				TryDelete(path);
			}
			if (existingValid && !forceRefresh)
			{
				return path;
			}
			if (!forceRefresh && IsInFailureCooldown(url))
			{
				return null;
			}
			byte[] array = await DownloadAsync(url).ConfigureAwait(continueOnCapturedContext: false);
			if (array != null && IsValidPayload(array))
			{
				Failures.TryRemove(url, out var _);
				await WriteAtomicallyAsync(path, array).ConfigureAwait(continueOnCapturedContext: false);
				return path;
			}
			Failures[url] = DateTime.UtcNow + FailureCooldown;
			return existingValid ? path : null;
		}
		catch (Exception)
		{
			return null;
		}
	}

	private static async Task<byte[]?> DownloadAsync(string url)
	{
		for (int attempt = 0; attempt < 3; attempt++)
		{
			if (attempt > 0)
			{
				await Task.Delay(TimeSpan.FromMilliseconds(250 * attempt)).ConfigureAwait(continueOnCapturedContext: false);
			}
			await Gate.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
			try
			{
				using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, url);
				using HttpResponseMessage response = await Http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead).ConfigureAwait(continueOnCapturedContext: false);
				if (!response.IsSuccessStatusCode)
				{
					int statusCode = (int)response.StatusCode;
					if (statusCode >= 400 && statusCode < 500 && statusCode != 408 && statusCode != 429)
					{
						return null;
					}
					continue;
				}
				byte[] array = await response.Content.ReadAsByteArrayAsync().ConfigureAwait(continueOnCapturedContext: false);
				if (array.Length != 0)
				{
					string text = response.Content.Headers.ContentType?.MediaType;
					if (text == null || text.StartsWith("image/", StringComparison.OrdinalIgnoreCase) || IsKnownImageFormat(array))
					{
						return array;
					}
				}
			}
			catch (Exception ex) when (((ex is HttpRequestException || ex is IOException || ex is TaskCanceledException) ? 1 : 0) != 0)
			{
			}
			finally
			{
				Gate.Release();
			}
		}
		return null;
	}

	private static async Task WriteAtomicallyAsync(string path, byte[] bytes)
	{
		string temp = path + "." + Path.GetRandomFileName() + ".tmp";
		try
		{
			Directory.CreateDirectory(CacheDirectory);
			await File.WriteAllBytesAsync(temp, bytes).ConfigureAwait(continueOnCapturedContext: false);
			File.Move(temp, path, overwrite: true);
		}
		catch
		{
			TryDelete(temp);
			throw;
		}
	}

	private static bool IsValidPayload(ReadOnlySpan<byte> bytes)
	{
		if (bytes.Length < 32)
		{
			return false;
		}
		if (bytes.StartsWith(PngSignature))
		{
			if (bytes.Length > PngEndMark.Length)
			{
				int num = PngEndMark.Length;
				return bytes.Slice(bytes.Length - num).SequenceEqual(PngEndMark);
			}
			return false;
		}
		if (bytes[0] == byte.MaxValue && bytes[1] == 216 && bytes[2] == byte.MaxValue)
		{
			if (bytes[bytes.Length - 2] == byte.MaxValue)
			{
				return bytes[bytes.Length - 1] == 217;
			}
			return false;
		}
		if (bytes.StartsWith("GIF8"u8))
		{
			return bytes[bytes.Length - 1] == 59;
		}
		if (bytes.Length > 12 && bytes.StartsWith("RIFF"u8) && bytes.Slice(8, 4).SequenceEqual("WEBP"u8))
		{
			uint num2 = BinaryPrimitives.ReadUInt32LittleEndian(bytes.Slice(4, 4));
			if (num2 != 0)
			{
				return num2 + 8 <= (uint)bytes.Length;
			}
			return true;
		}
		if (bytes.Length > 14 && bytes.StartsWith("BM"u8))
		{
			uint num3 = BinaryPrimitives.ReadUInt32LittleEndian(bytes.Slice(2, 4));
			if (num3 != 0)
			{
				return num3 <= (uint)bytes.Length;
			}
			return true;
		}
		return true;
	}

	private static bool IsInFailureCooldown(string url)
	{
		if (Failures.TryGetValue(url, out var value))
		{
			return DateTime.UtcNow < value;
		}
		return false;
	}

	private static bool IsKnownImageFormat(ReadOnlySpan<byte> bytes)
	{
		if (bytes.Length >= 12)
		{
			if (!bytes.StartsWith(PngSignature) && (bytes[0] != byte.MaxValue || bytes[1] != 216 || bytes[2] != byte.MaxValue) && !bytes.StartsWith("GIF8"u8) && !bytes.StartsWith("RIFF"u8))
			{
				return bytes.StartsWith("BM"u8);
			}
			return true;
		}
		return false;
	}

	private static bool TryResolveUri(string? url, out Uri uri)
	{
		string text = AccountAvatarPendant.NormalizeUrl(url);
		if (text != null && Uri.TryCreate(text, UriKind.Absolute, out Uri result))
		{
			uri = result;
			return true;
		}
		uri = null;
		return false;
	}

	private static string ResolveCachePath(Uri uri)
	{
		Span<byte> destination = stackalloc byte[32];
		SHA256.HashData(Encoding.UTF8.GetBytes(uri.AbsoluteUri), destination);
		return Path.Combine(CacheDirectory, Convert.ToHexString(destination.Slice(0, 16)).ToLowerInvariant() + ResolveExtension(uri));
	}

	private static string ResolveExtension(Uri uri)
	{
		switch (Path.GetExtension(uri.AbsolutePath).ToLowerInvariant())
		{
		case ".png":
			return ".png";
		case ".jpg":
		case ".jpeg":
			return ".jpg";
		case ".gif":
			return ".gif";
		case ".webp":
			return ".webp";
		case ".bmp":
			return ".bmp";
		default:
			return ".img";
		}
	}

	private static bool TryDelete(string path)
	{
		try
		{
			if (!File.Exists(path))
			{
				return false;
			}
			File.Delete(path);
			return true;
		}
		catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
		{
			return false;
		}
	}

	private static HttpClient CreateClient()
	{
		HttpClient httpClient = new HttpClient(new HttpClientHandler
		{
			AutomaticDecompression = DecompressionMethods.All
		});
		httpClient.Timeout = TimeSpan.FromSeconds(20.0);
		httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/151.0.0.0 Safari/537.36");
		httpClient.DefaultRequestHeaders.Referrer = new Uri("https://www.miyoushe.com/");
		return httpClient;
	}
}
