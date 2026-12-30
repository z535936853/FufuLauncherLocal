using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;

namespace FufuLauncher.Services;

public class UpdateService : IUpdateService
{
	private class UpdateInfo
	{
		[JsonPropertyName("Version")]
		public string Version { get; set; } = string.Empty;

		[JsonPropertyName("updateInfoUrl")]
		public string UpdateInfoUrl { get; set; } = string.Empty;

		[JsonPropertyName("PreReleaseVersion")]
		public string PreReleaseVersion { get; set; } = string.Empty;

		[JsonPropertyName("PreReleaseUpdateInfoUrl")]
		public string PreReleaseUpdateInfoUrl { get; set; } = string.Empty;
	}

	private readonly ILocalSettingsService _localSettingsService;

	private readonly IDevBuildDetectionService _devBuildDetectionService;

	private readonly HttpClient _httpClient;

	private static readonly string CurrentVersion = AppVersionHelper.NumericVersion;

	public UpdateService(ILocalSettingsService localSettingsService, IDevBuildDetectionService devBuildDetectionService)
	{
		_localSettingsService = localSettingsService;
		_devBuildDetectionService = devBuildDetectionService;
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
					new ProductInfoHeaderValue("Fufu-Launcher", CurrentVersion)
				},
				Accept = 
				{
					new MediaTypeWithQualityHeaderValue("application/json")
				}
			}
		};
	}

	public async Task<UpdateCheckResult> CheckUpdateAsync()
	{
		_ = 6;
		try
		{
			UpdateInfo updateInfo = await FetchManifestAsync();
			if (updateInfo == null)
			{
				return new UpdateCheckResult
				{
					ShouldShowUpdate = false
				};
			}
			string serverVersion = updateInfo.Version ?? CurrentVersion;
			string updateInfoUrl = updateInfo?.UpdateInfoUrl ?? "offline://desktop/Update.html";
			string previewVersion = updateInfo?.PreReleaseVersion ?? string.Empty;
			string previewUpdateInfoUrl = (string.IsNullOrEmpty(updateInfo?.PreReleaseUpdateInfoUrl) ? "offline://desktop/UpdatePre.html" : updateInfo.PreReleaseUpdateInfoUrl);
			bool isDevBuild = await _devBuildDetectionService.DetectAsync(serverVersion);
			string text = (await _localSettingsService.ReadSettingAsync("LastAnnouncedVersion"))?.ToString() ?? string.Empty;
			if (AppVersionHelper.IsNewerVersion(serverVersion, CurrentVersion) && serverVersion != text)
			{
				await _localSettingsService.SaveSettingAsync("LastAnnouncedVersion", serverVersion);
				return new UpdateCheckResult
				{
					ShouldShowUpdate = true,
					IsDevBuild = isDevBuild,
					ServerVersion = serverVersion,
					UpdateInfoUrl = updateInfoUrl
				};
			}
			object obj = await _localSettingsService.ReadSettingAsync("IsPreviewUpdateAnnouncementEnabled");
			if ((obj == null || Convert.ToBoolean(obj)) && AppVersionHelper.IsNewerVersion(previewVersion, serverVersion) && AppVersionHelper.IsNewerVersion(previewVersion, CurrentVersion))
			{
				string text2 = (await _localSettingsService.ReadSettingAsync("LastAnnouncedPreviewVersion"))?.ToString() ?? string.Empty;
				if (previewVersion != text2)
				{
					await _localSettingsService.SaveSettingAsync("LastAnnouncedPreviewVersion", previewVersion);
					return new UpdateCheckResult
					{
						ShouldShowUpdate = true,
						IsPreview = true,
						IsDevBuild = isDevBuild,
						ServerVersion = previewVersion,
						UpdateInfoUrl = previewUpdateInfoUrl
					};
				}
			}
			return new UpdateCheckResult
			{
				ShouldShowUpdate = false,
				IsDevBuild = isDevBuild
			};
		}
		catch (Exception)
		{
			return new UpdateCheckResult
			{
				ShouldShowUpdate = false
			};
		}
	}

	public async Task<UpdateProbeResult> ProbeUpdateAsync(CancellationToken cancellationToken = default(CancellationToken))
	{
		string currentVersion = AppVersionHelper.NumericVersion;
		UpdateProbeResult result = new UpdateProbeResult
		{
			CurrentVersion = currentVersion,
			IsPreviewBuild = AppVersionHelper.IsPreviewBuild,
			UpdateInfoUrl = "offline://desktop/Update.html",
			PreviewUpdateInfoUrl = "offline://desktop/UpdatePre.html"
		};
		try
		{
			UpdateInfo updateInfo = await FetchManifestAsync().WaitAsync(TimeSpan.FromSeconds(40.0), cancellationToken);
			if (updateInfo == null)
			{
				result.Message = "UpdateService_Unreachable".GetLocalized();
				return result;
			}
			result.Succeeded = true;
			result.ServerVersion = updateInfo.Version ?? string.Empty;
			result.PreviewVersion = updateInfo.PreReleaseVersion ?? string.Empty;
			if (!string.IsNullOrWhiteSpace(updateInfo.UpdateInfoUrl))
			{
				result.UpdateInfoUrl = updateInfo.UpdateInfoUrl;
			}
			if (!string.IsNullOrWhiteSpace(updateInfo.PreReleaseUpdateInfoUrl))
			{
				result.PreviewUpdateInfoUrl = updateInfo.PreReleaseUpdateInfoUrl;
			}
			UpdateProbeResult updateProbeResult = result;
			updateProbeResult.IsDevBuild = await _devBuildDetectionService.DetectAsync(result.ServerVersion);
			result.HasUpdate = AppVersionHelper.IsNewerVersion(result.ServerVersion, currentVersion);
			result.HasPreviewUpdate = AppVersionHelper.IsNewerVersion(result.PreviewVersion, currentVersion);
			result.Message = (result.HasUpdate ? "UpdateService_NewVersionFound".GetLocalized() : "UpdateService_UpToDate".GetLocalized());
		}
		catch (OperationCanceledException)
		{
			result.Message = "UpdateService_CancelledOrTimeout".GetLocalized();
		}
		catch (Exception ex2)
		{
			result.Message = string.Format("UpdateService_CheckFailed_Format".GetLocalized(), ex2.Message);
		}
		return result;
	}

	private async Task<UpdateInfo?> FetchManifestAsync()
	{
		return JsonSerializer.Deserialize<UpdateInfo>(await LocalFiles.ReadAsync("Update.json"));
	}

	public async Task<string> GetUpdateAnnouncementUrlAsync()
	{
		try
		{
			UpdateInfo updateInfo = JsonSerializer.Deserialize<UpdateInfo>(await LocalFiles.ReadAsync("Update.json"));
			string text = updateInfo?.PreReleaseUpdateInfoUrl;
			string text2 = ((AppVersionHelper.IsPreviewBuild && !string.IsNullOrWhiteSpace(text)) ? text : updateInfo?.UpdateInfoUrl);
			if (!string.IsNullOrWhiteSpace(text2))
			{
				text2 = text2.Trim();
				Uri result;
				bool flag = Uri.TryCreate(text2, UriKind.Absolute, out result);
				if (flag)
				{
					string scheme = result.Scheme;
					bool flag2 = ((scheme == "http" || scheme == "https") ? true : false);
					flag = flag2;
				}
				if (flag)
				{
					return text2;
				}
			}
		}
		catch (Exception)
		{
		}
		return string.Empty;
	}

	private async Task<bool> IsServerReachableAsync()
	{
		try
		{
			using CancellationTokenSource cts = new CancellationTokenSource(TimeSpan.FromSeconds(10.0));
			if ((await _httpClient.GetAsync("offline://desktop/", HttpCompletionOption.ResponseHeadersRead, cts.Token)).IsSuccessStatusCode)
			{
				return true;
			}
		}
		catch
		{
		}
		try
		{
			using CancellationTokenSource cts = new CancellationTokenSource(TimeSpan.FromSeconds(10.0));
			return (await _httpClient.GetAsync("offline://desktop/", HttpCompletionOption.ResponseHeadersRead, cts.Token)).IsSuccessStatusCode;
		}
		catch
		{
			return false;
		}
	}

	private async Task<string> GetWithRetryAsync(string url, int maxRetries)
	{
		return await GetWithRetryAsync(url, null, maxRetries);
	}

	private async Task<string> GetWithRetryAsync(string url, string? fallbackUrl, int maxRetries)
	{
		Exception lastException = null;
		for (int i = 0; i < maxRetries; i++)
		{
			try
			{
				return await _httpClient.GetStringAsync(url);
			}
			catch (Exception ex)
			{
				lastException = ex;
				if (i == 0 && fallbackUrl != null)
				{
					url = fallbackUrl;
					fallbackUrl = null;
				}
				else if (i < maxRetries - 1)
				{
					await Task.Delay(TimeSpan.FromSeconds(Math.Pow(2.0, i)));
				}
			}
		}
		throw lastException ?? new Exception("Update_AllRetriesFailed".GetLocalized());
	}
}
