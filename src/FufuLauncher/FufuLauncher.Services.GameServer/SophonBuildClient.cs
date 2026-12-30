using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Constants;
using FufuLauncher.Helpers;
using FufuLauncher.Models.GameServer;
using FufuLauncher.Protobuf;
using ProtoBuf;
using ZstdSharp;

namespace FufuLauncher.Services.GameServer;

public sealed class SophonBuildClient
{
	private const int MaxAttempts = 3;

	private readonly HttpClient _apiClient;

	private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
	{
		PropertyNameCaseInsensitive = true,
		AllowTrailingCommas = true,
		ReadCommentHandling = JsonCommentHandling.Skip
	};

	private static readonly JsonSerializerOptions RequestJsonOptions = new JsonSerializerOptions
	{
		DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
	};

	public SophonBuildClient(GameServerHttpClientProvider httpClientProvider)
	{
		_apiClient = httpClientProvider.ApiClient;
	}

	public async Task<SophonBranchInfo> GetBranchInfoAsync(GameServerScheme scheme, bool isPreDownload, CancellationToken token = default(CancellationToken))
	{
		using JsonDocument jsonDocument = await GetBuildDocumentAsync(scheme, isPreDownload, token).ConfigureAwait(continueOnCapturedContext: false);
		JsonElement property = jsonDocument.RootElement.GetProperty("data");
		if (property.ValueKind == JsonValueKind.Null)
		{
			throw new InvalidOperationException("GameServer_BranchDataNull".GetLocalized());
		}
		return ParseBranchInfo(property);
	}

	public async Task<SophonBranchInfo> GetBranchInfoByTagAsync(GameServerScheme scheme, string tag, CancellationToken token = default(CancellationToken))
	{
		return ParseBranchInfo(await GetBuildDataByTagAsync(scheme, tag, token).ConfigureAwait(continueOnCapturedContext: false));
	}

	internal async Task<(SophonBranchInfo Game, Dictionary<string, SophonBranchInfo> Languages)> GetBranchManifestSourcesByTagAsync(GameServerScheme scheme, string tag, IEnumerable<string> languageFields, CancellationToken token)
	{
		HashSet<string> requested = languageFields.ToHashSet<string>(StringComparer.OrdinalIgnoreCase);
		JsonElement dataProp = await GetBuildDataByTagAsync(scheme, tag, token).ConfigureAwait(continueOnCapturedContext: false);
		SophonBranchInfo item = ParseBranchInfo(dataProp);
		Dictionary<string, SophonBranchInfo> dictionary = new Dictionary<string, SophonBranchInfo>(StringComparer.OrdinalIgnoreCase);
		foreach (JsonElement item2 in dataProp.GetProperty("manifests").EnumerateArray())
		{
			if (item2.TryGetProperty("matching_field", out var value) && value.ValueKind == JsonValueKind.String && requested.Contains(value.GetString()))
			{
				dictionary.TryAdd(value.GetString(), ParseManifestSource(item2));
			}
		}
		return (Game: item, Languages: dictionary);
	}

	private async Task<JsonElement> GetBuildDataByTagAsync(GameServerScheme scheme, string tag, CancellationToken token)
	{
		using JsonDocument doc = await GetBranchDocumentAsync(scheme, token).ConfigureAwait(continueOnCapturedContext: false);
		JsonElement targetBranchElement = GetTargetBranchElement(doc, isPreDownload: false);
		if (!targetBranchElement.TryGetProperty("package_id", out var value) || value.ValueKind != JsonValueKind.String)
		{
			throw new InvalidOperationException("GameServer_NoPackageId".GetLocalized());
		}
		string packageId = value.GetString();
		if (!targetBranchElement.TryGetProperty("password", out var value2) || value2.ValueKind != JsonValueKind.String)
		{
			throw new InvalidOperationException("GameServer_NoPassword".GetLocalized());
		}
		string password = value2.GetString();
		JsonElement value3;
		string branchName = ((targetBranchElement.TryGetProperty("branch", out value3) && value3.ValueKind == JsonValueKind.String) ? value3.GetString() : "main");
		string url = ApiEndpoints.BuildSophonBuildUrl(scheme.SophonApi, branchName, packageId, password, tag);
		using JsonDocument jsonDocument = JsonDocument.Parse(await GetStringWithRetryAsync(url, token).ConfigureAwait(continueOnCapturedContext: false));
		JsonElement property = jsonDocument.RootElement.GetProperty("data");
		if (property.ValueKind == JsonValueKind.Null)
		{
			throw new InvalidOperationException("GameServer_BranchDataNull".GetLocalized());
		}
		if (!property.TryGetProperty("tag", out var value4) || value4.GetString() != tag)
		{
			throw new InvalidDataException("GameServer_BranchDataNull".GetLocalized());
		}
		return property.Clone();
	}

	public async Task<SophonBranchPayload> GetBranchPayloadAsync(GameServerScheme scheme, bool isPreDownload, CancellationToken token = default(CancellationToken))
	{
		using JsonDocument doc = await GetBranchDocumentAsync(scheme, token).ConfigureAwait(continueOnCapturedContext: false);
		SophonBranchPayload? sophonBranchPayload = JsonSerializer.Deserialize<SophonBranchPayload>(GetTargetBranchElement(doc, isPreDownload).GetRawText(), JsonOptions);
		ArgumentNullException.ThrowIfNull(sophonBranchPayload, "payload");
		return sophonBranchPayload;
	}

	public async Task<SophonPatchBuildResponse?> GetPatchBuildAsync(GameServerScheme scheme, SophonBranchPayload payload, CancellationToken token = default(CancellationToken))
	{
		string url = ApiEndpoints.BuildSophonPatchBuildUrl(scheme.SophonApi);
		using JsonDocument jsonDocument = JsonDocument.Parse(await ExecuteWithRetryAsync(url, async delegate
		{
			using StringContent content = new StringContent(JsonSerializer.Serialize(payload, RequestJsonOptions), Encoding.UTF8, "application/json");
			using HttpResponseMessage response = await _apiClient.PostAsync(url, content, token).ConfigureAwait(continueOnCapturedContext: false);
			response.EnsureSuccessStatusCode();
			return await response.Content.ReadAsStringAsync(token).ConfigureAwait(continueOnCapturedContext: false);
		}, token).ConfigureAwait(continueOnCapturedContext: false));
		JsonElement property = jsonDocument.RootElement.GetProperty("data");
		if (property.ValueKind == JsonValueKind.Null || property.ValueKind == JsonValueKind.Undefined)
		{
			return null;
		}
		SophonPatchBuildResponse? sophonPatchBuildResponse = JsonSerializer.Deserialize<SophonPatchBuildResponse>(property.GetRawText(), JsonOptions);
		ArgumentNullException.ThrowIfNull(sophonPatchBuildResponse, "result");
		return sophonPatchBuildResponse;
	}

	public async Task<PatchManifest> DownloadPatchManifestAsync(string manifestUrl, string expectedMd5Hex, CancellationToken token = default(CancellationToken))
	{
		return Serializer.Deserialize<PatchManifest>((await DownloadAndDecompressAsync(manifestUrl, expectedMd5Hex, token, throwOnChecksumMismatch: false).ConfigureAwait(continueOnCapturedContext: false)).AsMemory());
	}

	public async Task<SophonManifestProto> DownloadManifestAsync(SophonBranchInfo info, CancellationToken token = default(CancellationToken))
	{
		byte[] data = await DownloadAndDecompressAsync(info.ManifestUrl, info.ManifestChecksum, token).ConfigureAwait(continueOnCapturedContext: false);
		return SophonManifestProto.Parser.ParseFrom(data);
	}

	public async Task<JsonDocument> GetBuildDocumentAsync(GameServerScheme scheme, bool isPreDownload, CancellationToken token = default(CancellationToken))
	{
		return JsonDocument.Parse(await GetStringWithRetryAsync(await ResolveBuildUrlAsync(scheme, isPreDownload, token).ConfigureAwait(continueOnCapturedContext: false), token).ConfigureAwait(continueOnCapturedContext: false));
	}

	public async Task<byte[]> DownloadAndDecompressAsync(string url, string? expectedMd5Hex = null, CancellationToken token = default(CancellationToken), bool throwOnChecksumMismatch = true)
	{
		using MemoryStream compressedStream = new MemoryStream(await GetBytesWithRetryAsync(url, token).ConfigureAwait(continueOnCapturedContext: false));
		using DecompressionStream decompressionStream = new DecompressionStream(compressedStream);
		using MemoryStream outputStream = new MemoryStream();
		await decompressionStream.CopyToAsync(outputStream, token).ConfigureAwait(continueOnCapturedContext: false);
		byte[] array = outputStream.ToArray();
		if (!string.IsNullOrEmpty(expectedMd5Hex) && !HashUtility.Md5Bytes(array).Equals(expectedMd5Hex, StringComparison.OrdinalIgnoreCase) && throwOnChecksumMismatch)
		{
			throw new InvalidOperationException(string.Format("GameServer_ManifestChecksumMismatch".GetLocalized(), url));
		}
		return array;
	}

	public Task<string> GetStringWithRetryAsync(string url, CancellationToken token = default(CancellationToken))
	{
		return ExecuteWithRetryAsync(url, (int _) => _apiClient.GetStringAsync(url, token), token);
	}

	private Task<byte[]> GetBytesWithRetryAsync(string url, CancellationToken token)
	{
		return ExecuteWithRetryAsync(url, (int _) => _apiClient.GetByteArrayAsync(url, token), token);
	}

	private async Task<T> ExecuteWithRetryAsync<T>(string url, Func<int, Task<T>> attempt, CancellationToken token)
	{
		Exception lastException = null;
		for (int i = 0; i < 3; i++)
		{
			try
			{
				return await attempt(i).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (OperationCanceledException)
			{
				throw;
			}
			catch (Exception ex2)
			{
				lastException = ex2;
				if (i < 2)
				{
					await Task.Delay(TimeSpan.FromSeconds(1 + i), token).ConfigureAwait(continueOnCapturedContext: false);
				}
			}
		}
		throw new InvalidOperationException(string.Format("GameServer_ApiRequestFailed".GetLocalized(), url, lastException?.Message), lastException);
	}

	private async Task<string> ResolveBuildUrlAsync(GameServerScheme scheme, bool isPreDownload, CancellationToken token)
	{
		using JsonDocument doc = await GetBranchDocumentAsync(scheme, token).ConfigureAwait(continueOnCapturedContext: false);
		JsonElement targetBranchElement = GetTargetBranchElement(doc, isPreDownload);
		JsonElement value;
		string text = ((targetBranchElement.TryGetProperty("build_url", out value) && value.ValueKind == JsonValueKind.String) ? value.GetString() : null);
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		if (!targetBranchElement.TryGetProperty("package_id", out var value2) || value2.ValueKind != JsonValueKind.String)
		{
			throw new InvalidOperationException("GameServer_NoPackageId".GetLocalized());
		}
		string packageId = value2.GetString();
		if (!targetBranchElement.TryGetProperty("password", out var value3) || value3.ValueKind != JsonValueKind.String)
		{
			throw new InvalidOperationException("GameServer_NoPassword".GetLocalized());
		}
		string password = value3.GetString();
		JsonElement value4;
		string branchName = ((targetBranchElement.TryGetProperty("branch", out value4) && value4.ValueKind == JsonValueKind.String) ? value4.GetString() : (isPreDownload ? "predownload" : "main"));
		return ApiEndpoints.BuildSophonBuildUrl(scheme.SophonApi, branchName, packageId, password);
	}

	private static SophonBranchInfo ParseBranchInfo(JsonElement dataProp)
	{
		JsonElement property = dataProp.GetProperty("manifests");
		if (property.ValueKind == JsonValueKind.Null || property.GetArrayLength() == 0)
		{
			throw new InvalidOperationException("GameServer_NoManifests".GetLocalized());
		}
		JsonElement manifestData = default(JsonElement);
		foreach (JsonElement item in property.EnumerateArray())
		{
			if (item.TryGetProperty("matching_field", out var value) && value.ValueKind == JsonValueKind.String && string.Equals(value.GetString(), "game", StringComparison.OrdinalIgnoreCase))
			{
				manifestData = item;
				break;
			}
		}
		if (manifestData.ValueKind == JsonValueKind.Undefined)
		{
			manifestData = property[0];
		}
		return ParseManifestSource(manifestData);
	}

	private static SophonBranchInfo ParseManifestSource(JsonElement manifestData)
	{
		string text = manifestData.GetProperty("manifest").GetProperty("id").GetString();
		JsonElement value;
		string manifestChecksum = ((manifestData.GetProperty("manifest").TryGetProperty("checksum", out value) && value.ValueKind == JsonValueKind.String) ? value.GetString() : string.Empty);
		string? text2 = manifestData.GetProperty("manifest_download").GetProperty("url_prefix").GetString();
		JsonElement value2;
		string text3 = ((manifestData.GetProperty("manifest_download").TryGetProperty("url_suffix", out value2) && value2.ValueKind == JsonValueKind.String) ? value2.GetString() : string.Empty);
		JsonElement value3;
		return new SophonBranchInfo(ChunkPrefix: manifestData.GetProperty("chunk_download").GetProperty("url_prefix").GetString(), ChunkSuffix: (manifestData.GetProperty("chunk_download").TryGetProperty("url_suffix", out value3) && value3.ValueKind == JsonValueKind.String) ? value3.GetString() : string.Empty, ManifestUrl: text2 + "/" + text + text3, ManifestChecksum: manifestChecksum);
	}

	internal async Task<(Version Release, Version? Predownload)> GetBranchVersionsAsync(GameServerScheme scheme, CancellationToken token)
	{
		using JsonDocument doc = await GetBranchDocumentAsync(scheme, token).ConfigureAwait(continueOnCapturedContext: false);
		JsonElement branches = GetGameBranch(doc);
		return (Release: ReadVersion("main") ?? throw new InvalidDataException("GameServer_NoMainBranch".GetLocalized()), Predownload: ReadVersion("pre_download"));
		Version? ReadVersion(string name)
		{
			if (!branches.TryGetProperty(name, out var value) || value.ValueKind != JsonValueKind.Object || !value.TryGetProperty("tag", out var value2) || value2.ValueKind != JsonValueKind.String)
			{
				return null;
			}
			return ParseGameVersion(value2.GetString());
		}
	}

	internal static Version? ParseGameVersion(string? tag)
	{
		if (!Version.TryParse(tag, out Version result))
		{
			return null;
		}
		return new Version(result.Major, result.Minor, Math.Max(0, result.Build), Math.Max(0, result.Revision));
	}

	private async Task<JsonDocument> GetBranchDocumentAsync(GameServerScheme scheme, CancellationToken token)
	{
		string url = ApiEndpoints.BuildHypGameBranchesUrl(scheme.HypApi, scheme.LauncherId, scheme.GameId);
		return JsonDocument.Parse(await GetStringWithRetryAsync(url, token).ConfigureAwait(continueOnCapturedContext: false));
	}

	private static JsonElement GetGameBranch(JsonDocument doc)
	{
		JsonElement property = doc.RootElement.GetProperty("data");
		if (property.ValueKind == JsonValueKind.Null)
		{
			throw new InvalidOperationException("GameServer_BranchDataNull".GetLocalized());
		}
		return property.GetProperty("game_branches")[0];
	}

	private static JsonElement GetTargetBranchElement(JsonDocument doc, bool isPreDownload)
	{
		if (!GetGameBranch(doc).TryGetProperty(isPreDownload ? "pre_download" : "main", out var value) || value.ValueKind == JsonValueKind.Null)
		{
			throw new InvalidOperationException(isPreDownload ? "GameServer_NoPredownload".GetLocalized() : "GameServer_NoMainBranch".GetLocalized());
		}
		return value;
	}
}
