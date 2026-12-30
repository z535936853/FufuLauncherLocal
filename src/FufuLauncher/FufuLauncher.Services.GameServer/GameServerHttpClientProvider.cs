using System;
using System.Net;
using System.Net.Http;
using System.Threading;

namespace FufuLauncher.Services.GameServer;

public sealed class GameServerHttpClientProvider
{
	private const string BrowserUserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/151.0.0.0 Safari/537.36";

	private HttpClient? _apiClient;

	private HttpClient? _chunkClient;

	public HttpClient ApiClient => _apiClient ?? (_apiClient = CreateApiClientCore());

	public HttpClient ChunkClient => _chunkClient ?? (_chunkClient = CreateChunkClientCore());

	private static HttpClient CreateApiClientCore()
	{
		HttpClient httpClient = new HttpClient(new SocketsHttpHandler
		{
			ConnectTimeout = TimeSpan.FromSeconds(30.0)
		});
		httpClient.Timeout = TimeSpan.FromMinutes(2.0);
		httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/151.0.0.0 Safari/537.36");
		return httpClient;
	}

	private static HttpClient CreateChunkClientCore()
	{
		HttpClient httpClient = new HttpClient(new SocketsHttpHandler
		{
			ConnectTimeout = TimeSpan.FromSeconds(30.0),
			MaxConnectionsPerServer = 8
		});
		httpClient.DefaultRequestVersion = HttpVersion.Version20;
		httpClient.Timeout = Timeout.InfiniteTimeSpan;
		httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/151.0.0.0 Safari/537.36");
		return httpClient;
	}
}
