using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;

namespace FufuLauncher.Services;

public class LightweightPluginService
{
	public const string SettingKey = "IsLightweightMode";

	public const string LitePluginFolderName = "YuanShen-UnlockerLite";

	public const string LitePluginDllName = "YuanShen-UnlockerLite.dll";

	public const string LitePluginConfigName = "Config.ini";

	public const string MainPluginFolderName = "FuFuPlugin";

	public const string MainPluginDllName = "FufuLauncher.UnlockerIsland.dll";

	private const string ReleaseApiUrl = "https://api.github.com/repos/FufuLauncher/YuanShen-UnlockerLite/releases/latest";

	private const string ReleaseZipDirectUrl = "https://github.com/FufuLauncher/YuanShen-UnlockerLite/releases/latest/download/YuanShen-UnlockerLite.zip";

	private const string ReleaseZipCdnUrl = "offline://cdn/dll/YuanShen-UnlockerLite.zip";

	private const string ZipAssetName = "YuanShen-UnlockerLite.zip";

	private const string ProxyPrefix = "https://gh-proxy.org/";

	private readonly ILocalSettingsService _localSettings;

	private readonly object _stateLock = new object();

	private bool _initialized;

	private bool _isLightweightMode;

	public static string PluginsDir => Path.Combine(AppContext.BaseDirectory, "Plugins");

	public static string LitePluginDir => Path.Combine(PluginsDir, "YuanShen-UnlockerLite");

	public static string LitePluginDllPath => Path.Combine(LitePluginDir, "YuanShen-UnlockerLite.dll");

	public static string LitePluginDisabledPath => LitePluginDllPath + ".disabled";

	public static string LitePluginShortDisabledPath => Path.Combine(LitePluginDir, Path.GetFileNameWithoutExtension("YuanShen-UnlockerLite.dll") + ".disabled");

	public static string LitePluginConfigPath => Path.Combine(LitePluginDir, "Config.ini");

	public static string MainPluginDir => Path.Combine(PluginsDir, "FuFuPlugin");

	public static string MainPluginDllPath => Path.Combine(MainPluginDir, "FufuLauncher.UnlockerIsland.dll");

	public static string MainPluginDisabledPath => MainPluginDllPath + ".disabled";

	public static string MainPluginShortDisabledPath => Path.Combine(MainPluginDir, Path.GetFileNameWithoutExtension("FufuLauncher.UnlockerIsland.dll") + ".disabled");

	public static bool IsLitePluginInstalled
	{
		get
		{
			if (!File.Exists(LitePluginDllPath))
			{
				return FindLitePluginDisabledPath() != null;
			}
			return true;
		}
	}

	public bool IsLightweightMode
	{
		get
		{
			EnsureInitialized();
			lock (_stateLock)
			{
				return _isLightweightMode;
			}
		}
	}

	public LightweightPluginService(ILocalSettingsService localSettings)
	{
		_localSettings = localSettings;
	}

	public static string? FindLitePluginDisabledPath()
	{
		if (File.Exists(LitePluginDisabledPath))
		{
			return LitePluginDisabledPath;
		}
		if (File.Exists(LitePluginShortDisabledPath))
		{
			return LitePluginShortDisabledPath;
		}
		return null;
	}

	public static string? FindMainPluginDisabledPath()
	{
		if (File.Exists(MainPluginDisabledPath))
		{
			return MainPluginDisabledPath;
		}
		if (File.Exists(MainPluginShortDisabledPath))
		{
			return MainPluginShortDisabledPath;
		}
		return null;
	}

	public async Task InitializeAsync()
	{
		if (_initialized)
		{
			return;
		}
		bool value = false;
		try
		{
			object obj = await _localSettings.ReadSettingAsync("IsLightweightMode");
			value = obj != null && Convert.ToBoolean(obj);
		}
		catch (Exception)
		{
		}
		lock (_stateLock)
		{
			_isLightweightMode = value;
			_initialized = true;
		}
	}

	private void EnsureInitialized()
	{
		if (_initialized)
		{
			return;
		}
		try
		{
			InitializeAsync().GetAwaiter().GetResult();
		}
		catch (Exception)
		{
			lock (_stateLock)
			{
				_initialized = true;
			}
		}
	}

	public async Task SetLightweightModeAsync(bool enabled)
	{
		lock (_stateLock)
		{
			_isLightweightMode = enabled;
			_initialized = true;
		}
		await _localSettings.SaveSettingAsync("IsLightweightMode", enabled);
	}

	public static void DisableMainPluginIfPresent()
	{
		try
		{
			if (File.Exists(MainPluginDllPath))
			{
				File.Move(MainPluginDllPath, MainPluginDisabledPath, overwrite: true);
			}
		}
		catch (Exception)
		{
		}
	}

	public static bool TryEnableMainPlugin()
	{
		try
		{
			if (File.Exists(MainPluginDllPath))
			{
				return true;
			}
			string text = FindMainPluginDisabledPath();
			if (text != null && PluginGameVersionGuard.IsPluginUsable(MainPluginDllPath))
			{
				File.Move(text, MainPluginDllPath, overwrite: true);
				return true;
			}
		}
		catch (Exception)
		{
		}
		return false;
	}

	public static bool TryEnableLitePlugin()
	{
		try
		{
			if (File.Exists(LitePluginDllPath))
			{
				return true;
			}
			string text = FindLitePluginDisabledPath();
			if (text != null && PluginGameVersionGuard.IsPluginUsable(LitePluginDllPath))
			{
				File.Move(text, LitePluginDllPath, overwrite: true);
				return true;
			}
		}
		catch (Exception)
		{
		}
		return false;
	}

	public static bool DisableLitePluginIfPresent()
	{
		try
		{
			if (File.Exists(LitePluginDllPath))
			{
				File.Move(LitePluginDllPath, LitePluginDisabledPath, overwrite: true);
				return true;
			}
		}
		catch (Exception)
		{
		}
		return false;
	}

	public static void RemoveOrDisableLitePlugin()
	{
		try
		{
			if (Directory.Exists(LitePluginDir))
			{
				Directory.Delete(LitePluginDir, recursive: true);
			}
		}
		catch (Exception)
		{
		}
		if (Directory.Exists(LitePluginDir))
		{
			DisableLitePluginIfPresent();
		}
	}

	public string? GetInstallBlockReason(string? folderName, string? dllName)
	{
		if (IsMainPluginPackage(folderName, dllName))
		{
			if (!IsLightweightMode)
			{
				return null;
			}
			return "LightweightMode_BlockMainInstall".GetLocalized();
		}
		if (IsLitePluginPackage(folderName, dllName))
		{
			if (!IsLightweightMode)
			{
				return "LightweightMode_BlockLiteInstall".GetLocalized();
			}
			return null;
		}
		return null;
	}

	public static bool IsMainPluginPackage(string? folderName, string? dllName)
	{
		if (!string.IsNullOrEmpty(folderName) && folderName.Contains("FuFuPlugin", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		return MatchesDllName(dllName, "FufuLauncher.UnlockerIsland.dll");
	}

	private static bool IsLitePluginPackage(string? folderName, string? dllName)
	{
		if (!string.IsNullOrEmpty(folderName) && folderName.Contains("YuanShen-UnlockerLite", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		return MatchesDllName(dllName, "YuanShen-UnlockerLite.dll");
	}

	private static bool MatchesDllName(string? fileName, string expectedDllName)
	{
		if (string.IsNullOrEmpty(fileName))
		{
			return false;
		}
		if (!fileName.Equals(expectedDllName, StringComparison.OrdinalIgnoreCase))
		{
			return fileName.Equals(expectedDllName + ".disabled", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	public bool EnforceModeAtLaunch(bool lightweight)
	{
		if (lightweight)
		{
			bool result = File.Exists(MainPluginDllPath);
			DisableMainPluginIfPresent();
			return result;
		}
		if (!IsLitePluginInstalled)
		{
			return false;
		}
		try
		{
			if (Directory.Exists(LitePluginDir))
			{
				Directory.Delete(LitePluginDir, recursive: true);
			}
		}
		catch (Exception)
		{
		}
		if (Directory.Exists(LitePluginDir))
		{
			DisableLitePluginIfPresent();
		}
		return true;
	}

	public async Task InstallOrUpdateLitePluginAsync(IProgress<double>? progress = null, Action<string>? status = null, CancellationToken cancellationToken = default(CancellationToken))
	{
		string tempZip = Path.Combine(Path.GetTempPath(), $"YuanShen-UnlockerLite_{Guid.NewGuid():N}.zip");
		string extractDir = Path.Combine(Path.GetTempPath(), $"YuanShen-UnlockerLite_Extract_{Guid.NewGuid():N}");
		string configBackup = Path.Combine(Path.GetTempPath(), $"YuanShen-UnlockerLite_Config_{Guid.NewGuid():N}.ini");
		try
		{
			status?.Invoke("LightweightMode_StatusResolving".GetLocalized());
			HttpClient client = new HttpClient
			{
				Timeout = TimeSpan.FromMinutes(5.0)
			};
			Exception lastError;
			try
			{
				lastError = null;
				bool flag = await TryDownloadAllAsync(GetStaticDownloadUrls());
				if (!flag)
				{
					status?.Invoke("LightweightMode_StatusResolving".GetLocalized());
					flag = await TryDownloadAllAsync(await GetReleaseApiDownloadUrlsAsync(client));
				}
				if (!flag)
				{
					throw new IOException(string.Format("LightweightMode_DownloadFailed".GetLocalized(), lastError?.Message ?? string.Empty), lastError);
				}
				cancellationToken.ThrowIfCancellationRequested();
				status?.Invoke("LightweightMode_StatusInstalling".GetLocalized());
				progress?.Report(0.0);
				if (Directory.Exists(extractDir))
				{
					Directory.Delete(extractDir, recursive: true);
				}
				Directory.CreateDirectory(extractDir);
				await Task.Run(delegate
				{
					ZipFile.ExtractToDirectory(tempZip, extractDir);
				});
				string packageRoot = FindPackageRoot(extractDir);
				if (packageRoot == null)
				{
					throw new InvalidDataException("LightweightMode_InvalidPackage".GetLocalized());
				}
				cancellationToken.ThrowIfCancellationRequested();
				if (File.Exists(LitePluginConfigPath))
				{
					File.Copy(LitePluginConfigPath, configBackup, overwrite: true);
				}
				if (Directory.Exists(LitePluginDir))
				{
					Directory.Delete(LitePluginDir, recursive: true);
				}
				await Task.Run(delegate
				{
					CopyDirectory(packageRoot, LitePluginDir);
				});
				if (File.Exists(configBackup))
				{
					File.Copy(configBackup, LitePluginConfigPath, overwrite: true);
				}
				try
				{
					File.Delete(tempZip);
				}
				catch
				{
				}
				if (PluginGameVersionGuard.IsPluginUsable(LitePluginDllPath))
				{
					TryEnableLitePlugin();
				}
				else
				{
					DisableLitePluginIfPresent();
				}
			}
			finally
			{
				if (client != null)
				{
					((IDisposable)client).Dispose();
				}
			}
			async Task<bool> TryDownloadAllAsync(IEnumerable<string> urls)
			{
				foreach (string url in urls)
				{
					cancellationToken.ThrowIfCancellationRequested();
					try
					{
						if (File.Exists(tempZip))
						{
							File.Delete(tempZip);
						}
						status?.Invoke("LightweightMode_StatusDownloading".GetLocalized());
						await DownloadAsync(client, url, tempZip, progress, cancellationToken);
						return true;
					}
					catch (Exception ex2) when (!cancellationToken.IsCancellationRequested)
					{
						lastError = ex2;
					}
				}
				return false;
			}
		}
		finally
		{
			try
			{
				if (File.Exists(tempZip))
				{
					File.Delete(tempZip);
				}
				if (Directory.Exists(extractDir))
				{
					Directory.Delete(extractDir, recursive: true);
				}
				if (File.Exists(configBackup))
				{
					File.Delete(configBackup);
				}
			}
			catch (Exception)
			{
			}
		}
	}

	private static List<string> GetStaticDownloadUrls()
	{
		return new List<string> { "offline://cdn/dll/YuanShen-UnlockerLite.zip", "https://gh-proxy.org/https://github.com/FufuLauncher/YuanShen-UnlockerLite/releases/latest/download/YuanShen-UnlockerLite.zip", "https://github.com/FufuLauncher/YuanShen-UnlockerLite/releases/latest/download/YuanShen-UnlockerLite.zip" };
	}

	private static async Task<List<string>> GetReleaseApiDownloadUrlsAsync(HttpClient client)
	{
		List<string> urls = new List<string>();
		string text = await ResolveLatestZipAssetUrlAsync(client);
		if (!string.IsNullOrEmpty(text))
		{
			urls.Add("https://gh-proxy.org/" + text);
			urls.Add(text);
		}
		return urls;
	}

	private static async Task<string?> ResolveLatestZipAssetUrlAsync(HttpClient client)
	{
		_ = 1;
		try
		{
			using CancellationTokenSource timeout = new CancellationTokenSource(TimeSpan.FromSeconds(20.0));
			using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, "https://api.github.com/repos/FufuLauncher/YuanShen-UnlockerLite/releases/latest");
			request.Headers.UserAgent.ParseAdd("FufuLauncher");
			request.Headers.Accept.ParseAdd("application/vnd.github+json");
			using HttpResponseMessage response = await client.SendAsync(request, timeout.Token);
			if (!response.IsSuccessStatusCode)
			{
				return null;
			}
			using JsonDocument jsonDocument = JsonDocument.Parse(await response.Content.ReadAsStringAsync(timeout.Token));
			if (!jsonDocument.RootElement.TryGetProperty("assets", out var value))
			{
				return null;
			}
			foreach (JsonElement item in value.EnumerateArray())
			{
				JsonElement value3;
				if (string.Equals(item.TryGetProperty("name", out var value2) ? value2.GetString() : null, "YuanShen-UnlockerLite.zip", StringComparison.OrdinalIgnoreCase))
				{
					return item.TryGetProperty("browser_download_url", out value3) ? value3.GetString() : null;
				}
			}
		}
		catch (Exception)
		{
		}
		return null;
	}

	private static async Task DownloadAsync(HttpClient client, string url, string destination, IProgress<double>? progress, CancellationToken cancellationToken)
	{
		using HttpResponseMessage response = await client.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
		response.EnsureSuccessStatusCode();
		long totalBytes = response.Content.Headers.ContentLength ?? (-1);
		long totalRead = 0L;
		byte[] buffer = new byte[81920];
		await using Stream source = await response.Content.ReadAsStreamAsync(cancellationToken);
		await using FileStream target = new FileStream(destination, FileMode.Create, FileAccess.Write, FileShare.None, 81920, useAsync: true);
		while (true)
		{
			int num;
			int read = (num = await source.ReadAsync(buffer, cancellationToken));
			if (num <= 0)
			{
				break;
			}
			await target.WriteAsync(buffer.AsMemory(0, read), cancellationToken);
			totalRead += read;
			if (totalBytes > 0)
			{
				progress?.Report(Math.Round((double)totalRead / (double)totalBytes * 100.0, 1));
			}
		}
	}

	private static string? FindPackageRoot(string extractDir)
	{
		if (File.Exists(Path.Combine(extractDir, "YuanShen-UnlockerLite.dll")))
		{
			return extractDir;
		}
		string[] directories = Directory.GetDirectories(extractDir, "*", SearchOption.AllDirectories);
		foreach (string text in directories)
		{
			if (File.Exists(Path.Combine(text, "YuanShen-UnlockerLite.dll")))
			{
				return text;
			}
		}
		return null;
	}

	private static void CopyDirectory(string sourceDir, string destDir)
	{
		Directory.CreateDirectory(destDir);
		string[] files = Directory.GetFiles(sourceDir);
		foreach (string text in files)
		{
			File.Copy(text, Path.Combine(destDir, Path.GetFileName(text)), overwrite: true);
		}
		files = Directory.GetDirectories(sourceDir);
		foreach (string text2 in files)
		{
			CopyDirectory(text2, Path.Combine(destDir, Path.GetFileName(text2)));
		}
	}
}
