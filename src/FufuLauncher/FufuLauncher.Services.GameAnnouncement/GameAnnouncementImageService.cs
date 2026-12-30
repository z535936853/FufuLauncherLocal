using System;
using System.Collections.Concurrent;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;

namespace FufuLauncher.Services.GameAnnouncement;

public class GameAnnouncementImageService : IGameAnnouncementImageService
{
	private sealed record CachedImage(byte[] Bytes, DateTimeOffset ExpiresAtUtc);

	private static readonly HttpClient HttpClient;

	private static readonly TimeSpan CacheLifetime;

	private readonly ConcurrentDictionary<string, CachedImage> _cache = new ConcurrentDictionary<string, CachedImage>();

	static GameAnnouncementImageService()
	{
		HttpClient = new HttpClient
		{
			Timeout = TimeSpan.FromSeconds(20.0)
		};
		CacheLifetime = TimeSpan.FromHours(1.0);
		HttpClient.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/151.0.0.0 Safari/537.36");
	}

	public async Task<byte[]?> GetImageBytesAsync(string? url, CancellationToken token = default(CancellationToken))
	{
		if (string.IsNullOrWhiteSpace(url))
		{
			return null;
		}
		if (_cache.TryGetValue(url, out CachedImage value) && value.ExpiresAtUtc > DateTimeOffset.UtcNow)
		{
			return value.Bytes;
		}
		try
		{
			using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, url);
			request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("image/*"));
			if (Uri.TryCreate(url, UriKind.Absolute, out Uri result))
			{
				request.Headers.Referrer = new Uri(result.GetLeftPart(UriPartial.Authority) + "/");
			}
			using HttpResponseMessage response = await HttpClient.SendAsync(request, HttpCompletionOption.ResponseContentRead, token).ConfigureAwait(continueOnCapturedContext: false);
			if (!response.IsSuccessStatusCode)
			{
				return null;
			}
			byte[] array = await response.Content.ReadAsByteArrayAsync(token).ConfigureAwait(continueOnCapturedContext: false);
			if (array.Length == 0)
			{
				return null;
			}
			_cache[url] = new CachedImage(array, DateTimeOffset.UtcNow + CacheLifetime);
			return array;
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
}
