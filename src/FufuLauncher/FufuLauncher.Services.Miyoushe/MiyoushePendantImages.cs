using System;
using System.Collections.Concurrent;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace FufuLauncher.Services.Miyoushe;

internal static class MiyoushePendantImages
{
	private const int Concurrency = 8;

	private const int Attempts = 3;

	private const string ResizableHost = "bbs-static.miyoushe.com";

	private static readonly HttpClient Http = CreateClient();

	private static readonly SemaphoreSlim Gate = new SemaphoreSlim(8, 8);

	private static readonly ConcurrentDictionary<string, Lazy<Task<byte[]?>>> Cache = new ConcurrentDictionary<string, Lazy<Task<byte[]>>>(StringComparer.Ordinal);

	internal static string Thumbnail(string url, int width)
	{
		if (!Uri.TryCreate(url, UriKind.Absolute, out Uri result) || result.Host != "bbs-static.miyoushe.com")
		{
			return url;
		}
		return url + (url.Contains('?') ? "&" : "?") + "x-oss-process=image/resize,w_" + width;
	}

	internal static Task<byte[]?> GetAsync(string url, CancellationToken ct)
	{
		return Cache.GetOrAdd(url, (string key) => new Lazy<Task<byte[]>>(() => DownloadAsync(key))).Value.WaitAsync(ct);
	}

	private static async Task<byte[]?> DownloadAsync(string url)
	{
		for (int attempt = 0; attempt < 3; attempt++)
		{
			if (attempt > 0)
			{
				await Task.Delay(250 * attempt).ConfigureAwait(continueOnCapturedContext: false);
			}
			await Gate.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
			try
			{
				using HttpResponseMessage response = await Http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead).ConfigureAwait(continueOnCapturedContext: false);
				if (response.IsSuccessStatusCode)
				{
					byte[] array = await response.Content.ReadAsByteArrayAsync().ConfigureAwait(continueOnCapturedContext: false);
					if (array.Length != 0)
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
		Cache.TryRemove(url, out Lazy<Task<byte[]>> _);
		return null;
	}

	private static HttpClient CreateClient()
	{
		HttpClient httpClient = new HttpClient(new HttpClientHandler
		{
			AutomaticDecompression = DecompressionMethods.All
		});
		httpClient.Timeout = TimeSpan.FromSeconds(20.0);
		httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/151.0.0.0 Safari/537.36");
		return httpClient;
	}
}
