using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Security;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Constants;
using FufuLauncher.Helpers;

namespace FufuLauncher.Services.PluginMirror;

public class MirrorSiteProvider
{
	private const string BrowserUserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/151.0.0.0 Safari/537.36 Edg/151.0.0.0";

	private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
	{
		PropertyNameCaseInsensitive = true
	};

	private static readonly HttpClient SpeedTestClient = CreateClient(autoRedirect: true);

	private static readonly HttpClient RedirectProbeClient = CreateClient(autoRedirect: false);

	private static readonly string ConfigPath = Path.Combine(AppContext.BaseDirectory, "Assets", "mirrors.json");

	private static HttpClient CreateClient(bool autoRedirect)
	{
		HttpClient httpClient = new HttpClient(new HttpClientHandler
		{
			AllowAutoRedirect = autoRedirect,
			ServerCertificateCustomValidationCallback = (HttpRequestMessage sender, X509Certificate2? cert, X509Chain? chain, SslPolicyErrors sslPolicyErrors) => true
		});
		httpClient.Timeout = TimeSpan.FromSeconds(15.0);
		httpClient.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/151.0.0.0 Safari/537.36 Edg/151.0.0.0");
		return httpClient;
	}

	public MirrorSiteConfig LoadConfig()
	{
		try
		{
			if (!File.Exists(ConfigPath))
			{
				return new MirrorSiteConfig();
			}
			MirrorSiteConfig mirrorSiteConfig = JsonSerializer.Deserialize<MirrorSiteConfig>(File.ReadAllText(ConfigPath), JsonOptions);
			if (mirrorSiteConfig == null)
			{
				mirrorSiteConfig = new MirrorSiteConfig();
			}
			return mirrorSiteConfig;
		}
		catch (Exception)
		{
			return new MirrorSiteConfig();
		}
	}

	public static bool IsGitHubUrl(string url)
	{
		try
		{
			return ApiEndpoints.IsGitHubHost(new Uri(url).Host);
		}
		catch
		{
			return false;
		}
	}

	public static string BuildMirrorUrl(string domain, string originalUrl)
	{
		return ApiEndpoints.BuildMirrorUrl(domain, originalUrl);
	}

	public static async Task<string?> ResolveRedirectUrlAsync(string url)
	{
		try
		{
			string current = url;
			for (int hop = 0; hop < 5; hop++)
			{
				using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, current);
				using HttpResponseMessage httpResponseMessage = await RedirectProbeClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead);
				HttpStatusCode statusCode = httpResponseMessage.StatusCode;
				if (((uint)(statusCode - 301) <= 2u || (uint)(statusCode - 307) <= 1u) ? true : false)
				{
					Uri location = httpResponseMessage.Headers.Location;
					if ((object)location == null)
					{
						return null;
					}
					string text = (location.IsAbsoluteUri ? location.ToString() : new Uri(new Uri(current), location).ToString());
					if (IsGitHubUrl(text))
					{
						return text;
					}
					current = text;
					continue;
				}
				return current;
			}
			return null;
		}
		catch (Exception)
		{
			return null;
		}
	}

	public async Task<List<MirrorTestResult>> TestMirrorsAsync(MirrorSiteConfig config, IProgress<MirrorTestProgress>? progress = null, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (config.Mirrors.Count == 0)
		{
			return new List<MirrorTestResult>();
		}
		int completed = 0;
		return (from r in await Task.WhenAll(config.Mirrors.Select(async delegate(string domain)
			{
				cancellationToken.ThrowIfCancellationRequested();
				try
				{
					MirrorTestResult result = await TestSingleMirrorAsync(domain, config);
					int tested = Interlocked.Increment(ref completed);
					progress?.Report(new MirrorTestProgress(tested, config.Mirrors.Count));
					return result;
				}
				catch (OperationCanceledException)
				{
					throw;
				}
				catch
				{
					int tested2 = Interlocked.Increment(ref completed);
					progress?.Report(new MirrorTestProgress(tested2, config.Mirrors.Count));
					return new MirrorTestResult
					{
						Domain = domain,
						IsSuccess = false,
						ResponseTimeMs = long.MaxValue
					};
				}
			}).ToList())
			where r.IsSuccess
			orderby r.ResponseTimeMs
			select r).ToList();
	}

	private static async Task<MirrorTestResult> TestSingleMirrorAsync(string domain, MirrorSiteConfig config)
	{
		MirrorTestResult result = new MirrorTestResult
		{
			Domain = domain,
			IsSuccess = false,
			ResponseTimeMs = long.MaxValue
		};
		Stopwatch stopwatch = Stopwatch.StartNew();
		try
		{
			string requestUri = BuildMirrorUrl(domain, config.ProbeUrl);
			using HttpResponseMessage response = await SpeedTestClient.GetAsync(requestUri, HttpCompletionOption.ResponseContentRead);
			response.EnsureSuccessStatusCode();
			byte[] array = await response.Content.ReadAsByteArrayAsync();
			stopwatch.Stop();
			if (CalculateMd5(array).Equals(config.ProbeMd5, StringComparison.OrdinalIgnoreCase))
			{
				result.IsSuccess = true;
				result.ResponseTimeMs = stopwatch.ElapsedMilliseconds;
				string value = (((double)array.Length / 1024.0 / ((double)result.ResponseTimeMs / 1000.0) > 500.0) ? "PluginMirrorStatusExcellent".GetLocalized() : "PluginMirrorStatusNormal".GetLocalized());
				result.StatusDesc = $"{result.ResponseTimeMs} ms | {value}";
			}
		}
		catch
		{
			stopwatch.Stop();
			result.IsSuccess = false;
			result.ResponseTimeMs = long.MaxValue;
		}
		return result;
	}

	private static string CalculateMd5(byte[] data)
	{
		byte[] array = MD5.HashData(data);
		StringBuilder stringBuilder = new StringBuilder(array.Length * 2);
		byte[] array2 = array;
		foreach (byte b in array2)
		{
			stringBuilder.Append(b.ToString("x2"));
		}
		return stringBuilder.ToString();
	}
}
