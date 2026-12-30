using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using AsyncKeyedLock;
using FufuLauncher.Constants;
using FufuLauncher.Helpers;
using FufuLauncher.Models.GameServer;

namespace FufuLauncher.Services.GameServer;

public sealed class GameChannelSdkService
{
	private sealed record SdkPackage(string Url, long Size, string Md5);

	private sealed record InstalledSdkState(string GameId, int Channel, int SubChannel, bool IsOversea, string PackageMd5, long PackageSize, string ManifestMd5);

	private const string SdkVersionFileName = "sdk_pkg_version";

	private const string InstalledSdkStateFileName = ".fufu-channel-sdk.json";

	private static readonly AsyncKeyedLocker<string> CacheLocks = new AsyncKeyedLocker<string>();

	private static readonly JsonSerializerOptions VersionJsonOptions = new JsonSerializerOptions
	{
		NumberHandling = JsonNumberHandling.AllowReadingFromString
	};

	private static readonly string[] LegacySdkPaths = new string[7] { "YuanShen_Data/Plugins/PCGameSDK.dll", "GenshinImpact_Data/Plugins/PCGameSDK.dll", "YuanShen_Data/Plugins/EOSSDK-Win64-Shipping.dll", "GenshinImpact_Data/Plugins/EOSSDK-Win64-Shipping.dll", "YuanShen_Data/Plugins/PluginEOSSDK.dll", "GenshinImpact_Data/Plugins/PluginEOSSDK.dll", "sdk_pkg_version" };

	private readonly ChunkDownloader _chunkDownloader;

	private readonly SophonBuildClient _sophonBuildClient;

	public GameChannelSdkService(ChunkDownloader chunkDownloader, SophonBuildClient sophonBuildClient)
	{
		_chunkDownloader = chunkDownloader;
		_sophonBuildClient = sophonBuildClient;
	}

	public async Task SwitchSchemeAsync(string gameDir, GameServerScheme scheme, Action<string>? print = null, CancellationToken token = default(CancellationToken), Action<long>? onBytesTransferred = null)
	{
		gameDir = Path.GetFullPath(gameDir);
		using (await GameServerOperation.EnterAsync(gameDir, token).ConfigureAwait(continueOnCapturedContext: false))
		{
			GameServerConfigurationService configuration = new GameServerConfigurationService();
			if ((configuration.TryDetectCurrentScheme(gameDir) ?? throw new DirectoryNotFoundException("Home_ErrNoGamePath".GetLocalized())).IsOversea != scheme.IsOversea)
			{
				throw new InvalidOperationException("GameServer_ClientConversionRequired".GetLocalized());
			}
			Dictionary<string, string> value;
			string value2;
			string value3;
			string value4;
			bool flag = new IniFile(Path.Combine(gameDir, "config.ini")).ReadAll(token).TryGetValue("General", out value) && value.TryGetValue("channel", out value2) && value2 == ((int)scheme.Channel).ToString() && value.TryGetValue("sub_channel", out value3) && value3 == ((int)scheme.SubChannel).ToString() && value.TryGetValue("cps", out value4) && value4.Equals(scheme.Cps, StringComparison.OrdinalIgnoreCase);
			await PrepareAndInstallAsync(gameDir, scheme, cleanLegacy: true, flag ? null : ((Action)delegate
			{
				configuration.ApplyScheme(gameDir, scheme);
			}), print, token, onBytesTransferred).ConfigureAwait(continueOnCapturedContext: false);
			configuration.BackupConfig(gameDir, scheme.IsOversea);
		}
	}

	public Task EnsureSdkAndDeprecatedFilesAsync(string gameDir, GameServerScheme scheme, Action<string>? print = null, CancellationToken token = default(CancellationToken), Action<long>? onBytesTransferred = null)
	{
		return PrepareAndInstallAsync(gameDir, scheme, cleanLegacy: true, null, print, token, onBytesTransferred);
	}

	public Task EnsureChannelSdkAsync(string gameDir, GameServerScheme scheme, Action<string>? print = null, CancellationToken token = default(CancellationToken), Action<long>? onBytesTransferred = null)
	{
		return PrepareAndInstallAsync(gameDir, scheme, cleanLegacy: false, null, print, token, onBytesTransferred);
	}

	public Task VerifyAndRepairChannelSdkAsync(string gameDir, GameServerScheme scheme, Action<string>? print = null, CancellationToken token = default(CancellationToken), Action<long>? onBytesTransferred = null)
	{
		return PrepareAndInstallAsync(gameDir, scheme, cleanLegacy: true, null, print, token, onBytesTransferred);
	}

	private async Task PrepareAndInstallAsync(string gameDir, GameServerScheme scheme, bool cleanLegacy, Action? commitConfiguration, Action<string>? print, CancellationToken token, Action<long>? onBytesTransferred)
	{
		gameDir = Path.GetFullPath(gameDir);
		print?.Invoke("GameServer_FetchingChannelSdk".GetLocalized());
		Task<SdkPackage?> sdkTask = GetChannelSdkPackageAsync(scheme, token);
		Task<List<string>> deprecatedTask = (Task<List<string>>)(cleanLegacy ? ((Task)GetDeprecatedFilesAsync(scheme, token)) : ((Task)Task.FromResult(new List<string>())));
		await Task.WhenAll(sdkTask, deprecatedTask).ConfigureAwait(continueOnCapturedContext: false);
		SdkPackage package = await sdkTask.ConfigureAwait(continueOnCapturedContext: false);
		List<string> deprecated = await deprecatedTask.ConfigureAwait(continueOnCapturedContext: false);
		bool sdkCurrent = await IsInstalledSdkCurrentAsync(gameDir, scheme, package, token).ConfigureAwait(continueOnCapturedContext: false);
		List<string> deprecatedPaths = deprecated.Select((string name) => GameServerFileTransaction.ResolvePath(gameDir, name)).ToList();
		string installedStatePath = GameServerFileTransaction.ResolvePath(gameDir, ".fufu-channel-sdk.json");
		token.ThrowIfCancellationRequested();
		if (sdkCurrent && commitConfiguration == null && deprecatedPaths.All((string path2) => !File.Exists(path2)))
		{
			return;
		}
		using GameServerFileTransaction transaction = new GameServerFileTransaction(gameDir);
		Dictionary<string, string> staged = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		string stagedStatePath = null;
		if ((object)package != null && !sdkCurrent)
		{
			string archiveFileName = await GetCachedPackageAsync(package, print, token, onBytesTransferred).ConfigureAwait(continueOnCapturedContext: false);
			print?.Invoke("GameServer_ExtractingChannelSdk".GetLocalized());
			string stagingDir = Path.Combine(transaction.WorkDir, "sdk");
			using ZipArchive archive = ZipFile.OpenRead(archiveFileName);
			foreach (ZipArchiveEntry entry in archive.Entries)
			{
				token.ThrowIfCancellationRequested();
				string relativePath = entry.FullName.Replace('/', Path.DirectorySeparatorChar);
				string text = GameServerFileTransaction.ResolvePath(gameDir, relativePath);
				string text2 = GameServerFileTransaction.ResolvePath(stagingDir, relativePath);
				if (entry.Name.Length == 0)
				{
					continue;
				}
				if (text.Equals(Path.Combine(gameDir, "config.ini"), StringComparison.OrdinalIgnoreCase) || text.Equals(installedStatePath, StringComparison.OrdinalIgnoreCase) || !staged.TryAdd(text, text2))
				{
					throw new InvalidDataException("Invalid channel SDK entry: " + entry.FullName);
				}
				Directory.CreateDirectory(Path.GetDirectoryName(text2));
				await using Stream input = entry.Open();
				await using FileStream output = new FileStream(text2, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, useAsync: true);
				await input.CopyToAsync(output, token).ConfigureAwait(continueOnCapturedContext: false);
			}
			if (!(await IsInstalledSdkValidAsync(stagingDir, scheme, token).ConfigureAwait(continueOnCapturedContext: false)))
			{
				throw new InvalidDataException("GameServer_ChannelSdkConflict".GetLocalized());
			}
			string manifestMd = await HashUtility.Md5FileAsync(Path.Combine(stagingDir, "sdk_pkg_version"), token).ConfigureAwait(continueOnCapturedContext: false);
			InstalledSdkState value = new InstalledSdkState(scheme.GameId, (int)scheme.Channel, (int)scheme.SubChannel, scheme.IsOversea, package.Md5, package.Size, manifestMd);
			stagedStatePath = Path.Combine(transaction.WorkDir, "installed-sdk.json");
			await File.WriteAllTextAsync(stagedStatePath, JsonSerializer.Serialize(value), token).ConfigureAwait(continueOnCapturedContext: false);
		}
		HashSet<string> sdkPaths = new HashSet<string>(staged.Keys, StringComparer.OrdinalIgnoreCase);
		if (sdkCurrent && (object)package != null)
		{
			foreach (string item in File.ReadLines(Path.Combine(gameDir, "sdk_pkg_version")))
			{
				token.ThrowIfCancellationRequested();
				if (!string.IsNullOrWhiteSpace(item))
				{
					ChannelSdkVersionItem channelSdkVersionItem = JsonSerializer.Deserialize<ChannelSdkVersionItem>(item, VersionJsonOptions) ?? throw new InvalidDataException("GameServer_ChannelSdkConflict".GetLocalized());
					sdkPaths.Add(GameServerFileTransaction.ResolvePath(gameDir, channelSdkVersionItem.RelativePath));
				}
			}
		}
		if (deprecatedPaths.Any((string text5) => sdkPaths.Contains(text5) || ((object)package != null && text5.Equals(Path.Combine(gameDir, "sdk_pkg_version"), StringComparison.OrdinalIgnoreCase)) || text5.Equals(installedStatePath, StringComparison.OrdinalIgnoreCase) || text5.Equals(Path.Combine(gameDir, "config.ini"), StringComparison.OrdinalIgnoreCase)))
		{
			throw new InvalidDataException("Channel SDK and deprecated file indexes conflict.");
		}
		token.ThrowIfCancellationRequested();
		await GameServerOperation.EnsureGameClosedAsync().ConfigureAwait(continueOnCapturedContext: false);
		token.ThrowIfCancellationRequested();
		try
		{
			if (cleanLegacy && !sdkCurrent)
			{
				print?.Invoke("GameServer_CleaningLegacySdk".GetLocalized());
				string[] legacySdkPaths = LegacySdkPaths;
				foreach (string relativePath2 in legacySdkPaths)
				{
					transaction.Remove(GameServerFileTransaction.ResolvePath(gameDir, relativePath2));
				}
			}
			foreach (var (destination, source) in staged)
			{
				transaction.Install(source, destination);
			}
			print?.Invoke("GameServer_ProcessingDeprecatedFiles".GetLocalized());
			foreach (string item2 in deprecatedPaths)
			{
				transaction.BackupDeprecated(item2);
			}
			if (commitConfiguration != null)
			{
				string path = Path.Combine(gameDir, "config.ini");
				transaction.Capture(path);
				commitConfiguration();
				transaction.MarkChanged(path);
			}
			if (!sdkCurrent)
			{
				if (stagedStatePath != null)
				{
					transaction.Install(stagedStatePath, installedStatePath);
				}
				else
				{
					transaction.Remove(installedStatePath);
				}
			}
		}
		catch (Exception ex)
		{
			try
			{
				transaction.Rollback();
			}
			catch (Exception ex2)
			{
				throw new AggregateException(ex, ex2);
			}
			throw;
		}
	}

	private async Task<string> GetCachedPackageAsync(SdkPackage package, Action<string>? print, CancellationToken token, Action<long>? onBytesTransferred)
	{
		string text = Path.Combine(AppPaths.ServerCacheDir, "channel-sdk");
		Directory.CreateDirectory(text);
		string path = Path.Combine(text, package.Md5.ToLowerInvariant() + ".zip");
		using (await CacheLocks.LockAsync(path, token).ConfigureAwait(continueOnCapturedContext: false))
		{
			bool flag = File.Exists(path) && new FileInfo(path).Length == package.Size;
			if (flag)
			{
				flag = (await HashUtility.Md5FileAsync(path, token).ConfigureAwait(continueOnCapturedContext: false)).Equals(package.Md5, StringComparison.OrdinalIgnoreCase);
			}
			if (flag)
			{
				return path;
			}
			print?.Invoke("GameServer_DownloadingChannelSdk".GetLocalized());
			string temporary = path + $".{Guid.NewGuid():N}.tmp";
			try
			{
				await _chunkDownloader.DownloadFileAsync(package.Url, temporary, package.Size, package.Md5, token, onBytesTransferred).ConfigureAwait(continueOnCapturedContext: false);
				token.ThrowIfCancellationRequested();
				flag = !File.Exists(temporary) || new FileInfo(temporary).Length != package.Size;
				if (!flag)
				{
					flag = !(await HashUtility.Md5FileAsync(temporary, token).ConfigureAwait(continueOnCapturedContext: false)).Equals(package.Md5, StringComparison.OrdinalIgnoreCase);
				}
				if (flag)
				{
					throw new InvalidDataException("GameServer_ChannelSdkConflict".GetLocalized());
				}
				File.Move(temporary, path, overwrite: true);
				return path;
			}
			finally
			{
				if (File.Exists(temporary))
				{
					File.Delete(temporary);
				}
			}
		}
	}

	private static async Task<bool> IsInstalledSdkCurrentAsync(string gameDir, GameServerScheme scheme, SdkPackage? package, CancellationToken token)
	{
		string path = GameServerFileTransaction.ResolvePath(gameDir, ".fufu-channel-sdk.json");
		if ((object)package == null)
		{
			return !File.Exists(path) && !LegacySdkPaths.Any((string relative) => File.Exists(Path.Combine(gameDir, relative)));
		}
		if (!File.Exists(path))
		{
			return false;
		}
		try
		{
			InstalledSdkState state = JsonSerializer.Deserialize<InstalledSdkState>(await File.ReadAllTextAsync(path, token).ConfigureAwait(continueOnCapturedContext: false));
			if ((object)state == null || state.GameId != scheme.GameId || state.Channel != (int)scheme.Channel || state.SubChannel != (int)scheme.SubChannel || state.IsOversea != scheme.IsOversea || !package.Md5.Equals(state.PackageMd5, StringComparison.OrdinalIgnoreCase) || state.PackageSize != package.Size || !IsMd5(state.ManifestMd5))
			{
				return false;
			}
			string text = GameServerFileTransaction.ResolvePath(gameDir, "sdk_pkg_version");
			bool flag = !File.Exists(text);
			if (!flag)
			{
				flag = !(await HashUtility.Md5FileAsync(text, token).ConfigureAwait(continueOnCapturedContext: false)).Equals(state.ManifestMd5, StringComparison.OrdinalIgnoreCase);
			}
			if (flag)
			{
				return false;
			}
			return await IsInstalledSdkValidAsync(gameDir, scheme, token).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception ex) when (((ex is JsonException || ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException) ? 1 : 0) != 0)
		{
			return false;
		}
	}

	private static async Task<bool> IsInstalledSdkValidAsync(string gameDir, GameServerScheme scheme, CancellationToken token)
	{
		string path = Path.Combine(gameDir, "sdk_pkg_version");
		if (!File.Exists(path))
		{
			return false;
		}
		bool hasFiles = false;
		bool hasPcSdk = false;
		try
		{
			using StreamReader reader = File.OpenText(path);
			while (true)
			{
				string text = await reader.ReadLineAsync(token).ConfigureAwait(continueOnCapturedContext: false);
				if (text == null)
				{
					break;
				}
				if (!string.IsNullOrWhiteSpace(text))
				{
					ChannelSdkVersionItem item = JsonSerializer.Deserialize<ChannelSdkVersionItem>(text, VersionJsonOptions);
					if (item == null || string.IsNullOrWhiteSpace(item.RelativePath) || !IsMd5(item.Md5))
					{
						return false;
					}
					string path2 = GameServerFileTransaction.ResolvePath(gameDir, item.RelativePath);
					bool flag = !File.Exists(path2) || new FileInfo(path2).Length != item.FileSize;
					if (!flag)
					{
						flag = !(await HashUtility.Md5FileAsync(path2, token).ConfigureAwait(continueOnCapturedContext: false)).Equals(item.Md5, StringComparison.OrdinalIgnoreCase);
					}
					if (flag)
					{
						return false;
					}
					hasFiles = true;
					hasPcSdk |= Path.GetFileName(path2).Equals("PCGameSDK.dll", StringComparison.OrdinalIgnoreCase);
				}
			}
		}
		catch (Exception ex) when (((ex is JsonException || ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException) ? 1 : 0) != 0)
		{
			return false;
		}
		return hasFiles && (scheme.Channel != ChannelType.Bili || hasPcSdk);
	}

	private async Task<SdkPackage?> GetChannelSdkPackageAsync(GameServerScheme scheme, CancellationToken token)
	{
		using JsonDocument doc = await GetIndexAsync(scheme, "getGameChannelSDKs", token).ConfigureAwait(continueOnCapturedContext: false);
		foreach (JsonElement item in GetArray(doc, "game_channel_sdks").EnumerateArray())
		{
			if (MatchesGame(item, scheme))
			{
				JsonElement property = item.GetProperty("channel_sdk_pkg");
				string? text = property.GetProperty("url").GetString();
				string text2 = property.GetProperty("md5").GetString();
				JsonElement property2 = property.GetProperty("size");
				string s = ((property2.ValueKind == JsonValueKind.String) ? (property2.GetString() ?? "") : property2.GetRawText());
				if (!Uri.TryCreate(text, UriKind.Absolute, out Uri result) || (result.Scheme != Uri.UriSchemeHttps && result.Scheme != Uri.UriSchemeHttp) || !IsMd5(text2) || !long.TryParse(s, NumberStyles.None, CultureInfo.InvariantCulture, out var result2) || result2 <= 0)
				{
					throw new InvalidDataException("Invalid channel SDK package metadata.");
				}
				return new SdkPackage(text, result2, text2);
			}
		}
		if (scheme.Channel == ChannelType.Bili || scheme.SubChannel == SubChannelType.Epic)
		{
			throw new InvalidDataException("GameServer_ChannelSdkConflict".GetLocalized());
		}
		return null;
	}

	private async Task<List<string>> GetDeprecatedFilesAsync(GameServerScheme scheme, CancellationToken token)
	{
		using JsonDocument doc = await GetIndexAsync(scheme, "getGameDeprecatedFileConfigs", token).ConfigureAwait(continueOnCapturedContext: false);
		List<string> list = new List<string>();
		foreach (JsonElement item in GetArray(doc, "deprecated_file_configs").EnumerateArray())
		{
			if (!MatchesGame(item, scheme))
			{
				continue;
			}
			foreach (JsonElement item2 in item.GetProperty("deprecated_files").EnumerateArray())
			{
				string text = item2.GetProperty("name").GetString();
				if (string.IsNullOrWhiteSpace(text))
				{
					throw new InvalidDataException("Invalid deprecated file path.");
				}
				list.Add(text);
			}
		}
		return list;
	}

	private async Task<JsonDocument> GetIndexAsync(GameServerScheme scheme, string endpoint, CancellationToken token)
	{
		string url = ApiEndpoints.BuildHypChannelIndexUrl(scheme.HypApi, endpoint, (int)scheme.Channel, scheme.GameId, scheme.LauncherId, (int)scheme.SubChannel);
		using CancellationTokenSource timeout = CancellationTokenSource.CreateLinkedTokenSource(token);
		timeout.CancelAfter(TimeSpan.FromSeconds(30.0));
		string text;
		try
		{
			text = await _sophonBuildClient.GetStringWithRetryAsync(url, timeout.Token).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (OperationCanceledException innerException) when (!token.IsCancellationRequested)
		{
			throw new TimeoutException("Channel resource query timed out: " + endpoint, innerException);
		}
		JsonDocument jsonDocument = JsonDocument.Parse(text);
		if (!jsonDocument.RootElement.TryGetProperty("retcode", out var value) || value.ValueKind != JsonValueKind.Number || !value.TryGetInt32(out var value2) || value2 != 0)
		{
			jsonDocument.Dispose();
			throw new InvalidDataException("Channel resource query failed (" + endpoint + "): " + text);
		}
		return jsonDocument;
	}

	private static JsonElement GetArray(JsonDocument doc, string name)
	{
		if (!doc.RootElement.TryGetProperty("data", out var value) || value.ValueKind != JsonValueKind.Object || !value.TryGetProperty(name, out var value2) || value2.ValueKind != JsonValueKind.Array)
		{
			throw new InvalidDataException("Invalid channel resource response: " + name);
		}
		return value2;
	}

	private static bool MatchesGame(JsonElement item, GameServerScheme scheme)
	{
		if (item.TryGetProperty("game", out var value) && value.ValueKind == JsonValueKind.Object && value.TryGetProperty("id", out var value2))
		{
			return value2.GetString() == scheme.GameId;
		}
		return false;
	}

	private static bool IsMd5(string? value)
	{
		if (value != null && value.Length == 32)
		{
			return value.All(Uri.IsHexDigit);
		}
		return false;
	}
}
