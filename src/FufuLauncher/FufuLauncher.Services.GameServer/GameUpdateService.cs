using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Helpers;
using FufuLauncher.Helpers.Patch;
using FufuLauncher.Models.GameServer;
using FufuLauncher.Protobuf;
using Microsoft.Win32.SafeHandles;
using ZstdSharp;

namespace FufuLauncher.Services.GameServer;

public sealed class GameUpdateService
{
	private sealed record ChunkCacheScan(IReadOnlyList<string> CachedNames, IReadOnlyList<string> PendingNames, long CachedBytes, long TotalBytes)
	{
		public long PendingBytes => TotalBytes - CachedBytes;
	}

	public const string ChunksDirectoryName = "chunks";

	public const string PredownloadStatusFileName = "predownload_status.json";

	private const long TempFileMarginBytes = 1073741824L;

	private readonly SophonBuildClient _sophonBuildClient;

	private readonly ChunkDownloader _chunkDownloader;

	private readonly GameServerConfigurationService _configurationService;

	private readonly GameChannelSdkService _gameChannelSdkService;

	private static readonly Dictionary<string, string> VoiceLanguageKeyMap = VoiceLanguages.ToDictionary<(string, string, string), string, string>(((string Directory, string LabelKey, string MatchingField) item) => item.Directory, ((string Directory, string LabelKey, string MatchingField) item) => item.LabelKey, StringComparer.OrdinalIgnoreCase);

	internal static IReadOnlyList<(string Directory, string LabelKey, string MatchingField)> VoiceLanguages { get; } = new global::_003C_003Ez__ReadOnlyArray<(string, string, string)>(new(string, string, string)[4]
	{
		("Chinese", "Cutscene_VoiceChinese", "zh-cn"),
		("English(US)", "Cutscene_VoiceEnglish", "en-us"),
		("Japanese", "Cutscene_VoiceJapanese", "ja-jp"),
		("Korean", "Cutscene_VoiceKorean", "ko-kr")
	});

	private async Task<ChunkCacheScan> ScanChunkCacheAsync(GameUpdateContext context, IReadOnlyDictionary<string, long> blocks)
	{
		if (blocks.Count == 0)
		{
			return new ChunkCacheScan(Array.Empty<string>(), Array.Empty<string>(), 0L, 0L);
		}
		context.Progress.Report(GameServerConversionProgress.Status("GameUpdate_ScanChunks".GetLocalized()));
		ConcurrentBag<string> cachedNames = new ConcurrentBag<string>();
		ConcurrentBag<string> pendingNames = new ConcurrentBag<string>();
		long cachedBytes = 0L;
		await Parallel.ForEachAsync<KeyValuePair<string, long>>(blocks, context.ParallelOptions, async delegate(KeyValuePair<string, long> block, CancellationToken token)
		{
			bool flag = context.ValidatedChunks.ContainsKey(block.Key);
			if (!flag)
			{
				flag = await _chunkDownloader.IsCachedBlobValidAsync(context.ChunksDir, block.Key, block.Value, token).ConfigureAwait(continueOnCapturedContext: false);
			}
			if (flag)
			{
				context.ValidatedChunks.TryAdd(block.Key, 0);
				Interlocked.Add(ref cachedBytes, block.Value);
				cachedNames.Add(block.Key);
			}
			else
			{
				pendingNames.Add(block.Key);
			}
		}).ConfigureAwait(continueOnCapturedContext: false);
		ChunkCacheScan chunkCacheScan = new ChunkCacheScan(cachedNames.ToList(), pendingNames.ToList(), cachedBytes, blocks.Values.Sum());
		LogReusedChunks(context, chunkCacheScan);
		return chunkCacheScan;
	}

	private static void LogReusedChunks(GameUpdateContext context, ChunkCacheScan scan)
	{
		if (scan.CachedNames.Count != 0)
		{
			context.Log(string.Format("GameUpdate_ReuseCachedChunks".GetLocalized(), scan.CachedNames.Count, ToSizeString(scan.CachedBytes), scan.PendingNames.Count, ToSizeString(scan.PendingBytes)));
		}
	}

	private static Dictionary<string, long> ToBlockMap(IEnumerable<string> names, Dictionary<string, long> blocks)
	{
		Dictionary<string, long> dictionary = new Dictionary<string, long>(StringComparer.Ordinal);
		foreach (string name in names)
		{
			if (blocks.TryGetValue(name, out var value))
			{
				dictionary[name] = value;
			}
		}
		return dictionary;
	}

	private static bool IsChunkCacheFile(string path)
	{
		string fileName = Path.GetFileName(path);
		if (!fileName.EndsWith(".tmp", StringComparison.OrdinalIgnoreCase))
		{
			return !string.Equals(fileName, "predownload_status.json", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	private async Task UpdateDiffAssetsAsync(GameUpdateContext context, List<GameUpdateAssetOperation> operations)
	{
		List<GameUpdateAssetOperation> mergeOperations = operations.Where(delegate(GameUpdateAssetOperation operation)
		{
			GameUpdateAssetOperationKind kind = operation.Kind;
			return (uint)kind <= 1u;
		}).ToList();
		List<GameUpdateAssetOperation> deleteOperations = operations.Where((GameUpdateAssetOperation operation) => operation.Kind == GameUpdateAssetOperationKind.Delete).ToList();
		if (mergeOperations.Count > 0)
		{
			InitializeDuplicatedChunkNames(context, mergeOperations);
			Directory.CreateDirectory(context.ChunksDir);
			await DownloadOperationChunksAsync(context, mergeOperations, "GameServer_StageDownloadChunks".GetLocalized()).ConfigureAwait(continueOnCapturedContext: false);
			await MergeOperationAssetsAsync(context, mergeOperations).ConfigureAwait(continueOnCapturedContext: false);
		}
		foreach (GameUpdateAssetOperation item in deleteOperations)
		{
			context.Token.ThrowIfCancellationRequested();
			string gameFilePath = context.GetGameFilePath(item.OldAsset.AssetName);
			if (File.Exists(gameFilePath))
			{
				TryDeleteFile(gameFilePath);
			}
		}
	}

	private async Task DownloadOperationChunksAsync(GameUpdateContext context, List<GameUpdateAssetOperation> operations, string stage, ChunkCacheScan? scan = null)
	{
		Dictionary<string, SophonChunk> chunkByName = new Dictionary<string, SophonChunk>(StringComparer.Ordinal);
		foreach (SophonChunk item in operations.SelectMany((GameUpdateAssetOperation operation) => operation.Chunks))
		{
			chunkByName.TryAdd(item.AssetChunk.ChunkName, item);
		}
		if (chunkByName.Count != 0)
		{
			Dictionary<string, long> blocks = GetDownloadBlocks(new List<SophonPatchAsset>(), operations);
			ChunkCacheScan chunkCacheScan = scan;
			if ((object)chunkCacheScan == null)
			{
				chunkCacheScan = await ScanChunkCacheAsync(context, blocks).ConfigureAwait(continueOnCapturedContext: false);
			}
			ChunkCacheScan cacheScan = chunkCacheScan;
			context.Progress.Report(new GameServerConversionProgress(stage, blocks.Count, cacheScan.CachedNames.Count, cacheScan.TotalBytes, cacheScan.CachedBytes, null, cacheScan.PendingNames));
			long doneChunks = cacheScan.CachedNames.Count;
			long doneBytes = cacheScan.CachedBytes;
			Action<long> onBytesTransferred = ((context.DownloadMonitor == null) ? null : new Action<long>(context.DownloadMonitor.AddBytes));
			await Parallel.ForEachAsync(cacheScan.PendingNames, context.ParallelOptions, async delegate(string name, CancellationToken token)
			{
				await _chunkDownloader.DownloadChunkAsync(chunkByName[name], context.ChunksDir, context.ChunkLocks, token, onBytesTransferred).ConfigureAwait(continueOnCapturedContext: false);
				context.ValidatedChunks.TryAdd(name, 0);
				long num = Interlocked.Increment(ref doneChunks);
				long doneBytes2 = Interlocked.Add(ref doneBytes, blocks[name]);
				context.Progress.Report(new GameServerConversionProgress(stage, blocks.Count, (int)num, cacheScan.TotalBytes, doneBytes2, name));
			}).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	private async Task MergeOperationAssetsAsync(GameUpdateContext context, List<GameUpdateAssetOperation> operations)
	{
		string localized = "GameUpdate_StageMerge".GetLocalized();
		int total = operations.Count;
		context.Progress.Report(GameServerConversionProgress.Reset(localized, total, 0L));
		for (int i = 0; i < operations.Count; i++)
		{
			context.Token.ThrowIfCancellationRequested();
			GameUpdateAssetOperation operation = operations[i];
			int num = operation.Kind switch
			{
				GameUpdateAssetOperationKind.AddOrRepair => (await MergeNewAssetAsync(context, operation.NewAsset).ConfigureAwait(continueOnCapturedContext: false)) ? 1 : 0, 
				GameUpdateAssetOperationKind.Modify => (await MergeDiffAssetAsync(context, operation).ConfigureAwait(continueOnCapturedContext: false)) ? 1 : 0, 
				_ => 1, 
			};
			context.Progress.Report(new GameServerConversionProgress(string.Format("GameUpdate_MergingFile".GetLocalized(), i + 1, total, operation.NewAsset.AssetName), total, i + 1, 0L, 0L, null));
			if (num == 0)
			{
				context.Log(string.Format("GameUpdate_SkipAsset".GetLocalized(), operation.NewAsset.AssetName));
			}
		}
	}

	private async Task<bool> MergeNewAssetAsync(GameUpdateContext context, AssetProperty asset)
	{
		string targetPath = context.GetGameFilePath(asset.AssetName);
		string directoryName = Path.GetDirectoryName(targetPath);
		if (directoryName == null)
		{
			return false;
		}
		Directory.CreateDirectory(directoryName);
		string tempPath = GetTemporaryAssetPath(targetPath);
		try
		{
			int missingChunks = 0;
			SafeFileHandle fileHandle = File.OpenHandle(tempPath, FileMode.CreateNew, FileAccess.Write, FileShare.None, FileOptions.None, asset.AssetSize);
			try
			{
				RandomAccess.SetLength(fileHandle, asset.AssetSize);
				await Parallel.ForEachAsync(asset.AssetChunks, context.ParallelOptions, async delegate(AssetChunk chunk, CancellationToken token)
				{
					string chunkPath = context.GetChunkFilePath(chunk.ChunkName);
					if (!File.Exists(chunkPath))
					{
						Interlocked.Increment(ref missingChunks);
					}
					else
					{
						using (await context.ChunkLocks.LockAsync(chunk.ChunkName, token).ConfigureAwait(continueOnCapturedContext: false))
						{
							byte[] buffer = new byte[81920];
							long offset = chunk.ChunkOnFileOffset;
							using FileStream chunkFile = new FileStream(chunkPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
							using DecompressionStream decompressor = new DecompressionStream(chunkFile);
							while (true)
							{
								int read = await decompressor.ReadAsync(buffer, token).ConfigureAwait(continueOnCapturedContext: false);
								if (read <= 0)
								{
									break;
								}
								await RandomAccess.WriteAsync(fileHandle, buffer.AsMemory(0, read), offset, token).ConfigureAwait(continueOnCapturedContext: false);
								offset += read;
							}
						}
					}
				}).ConfigureAwait(continueOnCapturedContext: false);
			}
			finally
			{
				if (fileHandle != null)
				{
					((IDisposable)fileHandle).Dispose();
				}
			}
			if (missingChunks > 0)
			{
				return false;
			}
			return await CommitAssetAsync(context, tempPath, targetPath, asset.AssetSize, asset.AssetHashMd5).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException || ex is ZstdException) ? 1 : 0) != 0)
		{
			context.Log(asset.AssetName + ": " + ex.Message);
			return false;
		}
		finally
		{
			TryDeleteFile(tempPath);
		}
	}

	private async Task<bool> MergeDiffAssetAsync(GameUpdateContext context, GameUpdateAssetOperation operation)
	{
		AssetProperty oldAsset = operation.OldAsset;
		AssetProperty newAsset = operation.NewAsset;
		string oldAssetPath = context.GetGameFilePath(oldAsset.AssetName);
		if (!File.Exists(oldAssetPath))
		{
			return false;
		}
		string targetPath = context.GetGameFilePath(newAsset.AssetName);
		string directoryName = Path.GetDirectoryName(targetPath);
		if (directoryName == null)
		{
			return false;
		}
		Directory.CreateDirectory(directoryName);
		string tempPath = GetTemporaryAssetPath(targetPath);
		try
		{
			byte[] buffer = new byte[81920];
			using (FileStream targetFile = new FileStream(tempPath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
			{
				targetFile.SetLength(newAsset.AssetSize);
				foreach (AssetChunk chunk in newAsset.AssetChunks)
				{
					context.Token.ThrowIfCancellationRequested();
					targetFile.Seek(chunk.ChunkOnFileOffset, SeekOrigin.Begin);
					long remaining = chunk.ChunkSizeDecompressed;
					AssetChunk assetChunk = oldAsset.AssetChunks.FirstOrDefault((AssetChunk candidate) => (candidate.ChunkDecompressedHashMd5 ?? string.Empty).Equals(chunk.ChunkDecompressedHashMd5 ?? string.Empty, StringComparison.OrdinalIgnoreCase));
					if (assetChunk != null)
					{
						using (FileStream localFile = new FileStream(oldAssetPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
						{
							localFile.Seek(assetChunk.ChunkOnFileOffset, SeekOrigin.Begin);
							while (remaining > 0)
							{
								int read = await localFile.ReadAsync(buffer.AsMemory(0, (int)Math.Min(buffer.Length, remaining)), context.Token).ConfigureAwait(continueOnCapturedContext: false);
								if (read <= 0)
								{
									return false;
								}
								await targetFile.WriteAsync(buffer.AsMemory(0, read), context.Token).ConfigureAwait(continueOnCapturedContext: false);
								remaining -= read;
							}
						}
						continue;
					}
					string chunkPath = context.GetChunkFilePath(chunk.ChunkName);
					if (!File.Exists(chunkPath))
					{
						return false;
					}
					using (await context.ChunkLocks.LockAsync(chunk.ChunkName, context.Token).ConfigureAwait(continueOnCapturedContext: false))
					{
						using FileStream localFile = new FileStream(chunkPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
						using DecompressionStream decompressor = new DecompressionStream(localFile);
						while (remaining > 0)
						{
							int read = await decompressor.ReadAsync(buffer.AsMemory(0, (int)Math.Min(buffer.Length, remaining)), context.Token).ConfigureAwait(continueOnCapturedContext: false);
							if (read <= 0)
							{
								return false;
							}
							await targetFile.WriteAsync(buffer.AsMemory(0, read), context.Token).ConfigureAwait(continueOnCapturedContext: false);
							remaining -= read;
						}
					}
				}
			}
			return await CommitAssetAsync(context, tempPath, targetPath, newAsset.AssetSize, newAsset.AssetHashMd5).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException || ex is ZstdException) ? 1 : 0) != 0)
		{
			context.Log(newAsset.AssetName + ": " + ex.Message);
			return false;
		}
		finally
		{
			TryDeleteFile(tempPath);
		}
	}

	public GameUpdateService(SophonBuildClient sophonBuildClient, ChunkDownloader chunkDownloader, GameServerConfigurationService configurationService, GameChannelSdkService gameChannelSdkService)
	{
		_sophonBuildClient = sophonBuildClient;
		_chunkDownloader = chunkDownloader;
		_configurationService = configurationService;
		_gameChannelSdkService = gameChannelSdkService;
	}

	public async Task<GameUpdateResult> PredownloadAsync(string gameDir, GameServerScheme currentScheme, IProgress<GameServerConversionProgress> progress, Action<string> log, CancellationToken token = default(CancellationToken), GameServerDownloadMonitor? downloadMonitor = null, Func<GameUpdatePlan, Task<bool>>? confirmAsync = null)
	{
		ArgumentNullException.ThrowIfNull(currentScheme, "currentScheme");
		using (await GameServerOperation.EnterAsync(gameDir, token, requireClosed: false, GameDirectoryAccess.ChunkCache).ConfigureAwait(continueOnCapturedContext: false))
		{
			EnsureDirectoryPermissions(gameDir);
			GameUpdateContext context = new GameUpdateContext(gameDir, currentScheme, progress, log, token, downloadMonitor);
			string localVersion = _configurationService.TryGetGameVersion(gameDir);
			if (string.IsNullOrEmpty(localVersion))
			{
				log("GameUpdate_UnknownLocalVersion".GetLocalized());
				return GameUpdateResult.Failed;
			}
			log("GameServer_StageFetchBranches".GetLocalized());
			SophonBranchPayload preBranch = await _sophonBuildClient.GetBranchPayloadAsync(currentScheme, isPreDownload: true, token).ConfigureAwait(continueOnCapturedContext: false);
			if (string.Equals(preBranch.Tag, localVersion, StringComparison.Ordinal))
			{
				log("GameUpdate_NoPredownloadNeeded".GetLocalized());
				return GameUpdateResult.NothingToDo;
			}
			SophonBranchInfo preInfo = await _sophonBuildClient.GetBranchInfoAsync(currentScheme, isPreDownload: true, token).ConfigureAwait(continueOnCapturedContext: false);
			log("GameServer_StageDecodeManifests".GetLocalized());
			SophonManifestProto preManifest = await _sophonBuildClient.DownloadManifestAsync(preInfo, token).ConfigureAwait(continueOnCapturedContext: false);
			log("GameServer_StageDiff".GetLocalized());
			SophonDecodedPatchBuild sophonDecodedPatchBuild = await TryDecodePatchBuildAsync(currentScheme, preBranch, localVersion, token).ConfigureAwait(continueOnCapturedContext: false);
			List<SophonPatchAsset> patchAssets = ((sophonDecodedPatchBuild == null) ? new List<SophonPatchAsset>() : EnumeratePatchAssets(sophonDecodedPatchBuild));
			List<GameUpdateAssetOperation> list = ((patchAssets.Count <= 0) ? (await BuildUpdateOperationsAsync(context, localVersion, preManifest, preInfo).ConfigureAwait(continueOnCapturedContext: false)) : new List<GameUpdateAssetOperation>());
			List<GameUpdateAssetOperation> downloadOperations = list;
			Dictionary<string, long> blocks = GetDownloadBlocks(patchAssets, downloadOperations);
			long downloadTotalBytes = blocks.Values.Sum();
			int totalBlocks = blocks.Count;
			if (totalBlocks == 0)
			{
				log("GameUpdate_NoPredownloadNeeded".GetLocalized());
				return GameUpdateResult.NothingToDo;
			}
			Directory.CreateDirectory(context.ChunksDir);
			ChunkCacheScan scan = await ScanChunkCacheAsync(context, blocks).ConfigureAwait(continueOnCapturedContext: false);
			bool needsDownload = scan.PendingBytes > 0;
			if (needsDownload)
			{
				EnsureFreeSpace(context, scan.PendingBytes, 0L);
			}
			GameUpdatePlan arg = new GameUpdatePlan(GameUpdateOperationKind.Predownload, preBranch.Tag, scan.PendingBytes, downloadTotalBytes, patchAssets.Count > 0);
			bool flag = needsDownload && confirmAsync != null;
			if (flag)
			{
				flag = !(await confirmAsync(arg).ConfigureAwait(continueOnCapturedContext: false));
			}
			if (flag)
			{
				log("AdvancedServerSwitch_Cancelled".GetLocalized());
				return GameUpdateResult.Cancelled;
			}
			log(string.Format("GameUpdate_PlanSummary".GetLocalized(), ToSizeString(scan.PendingBytes), preBranch.Tag));
			PredownloadStatus status = new PredownloadStatus
			{
				Tag = preBranch.Tag,
				Finished = false,
				TotalBlocks = totalBlocks,
				Blocks = blocks,
				CompletedBlocks = ToBlockMap(scan.CachedNames, blocks)
			};
			await WritePredownloadStatusAsync(context, status, token).ConfigureAwait(continueOnCapturedContext: false);
			if (needsDownload)
			{
				if (patchAssets.Count <= 0)
				{
					await DownloadOperationChunksAsync(context, downloadOperations, "GameServer_StageDownloadChunks".GetLocalized(), scan).ConfigureAwait(continueOnCapturedContext: false);
				}
				else
				{
					await PredownloadPatchesAsync(context, patchAssets, scan).ConfigureAwait(continueOnCapturedContext: false);
				}
				token.ThrowIfCancellationRequested();
				status.CompletedBlocks = new Dictionary<string, long>(blocks, StringComparer.Ordinal);
			}
			status.Finished = true;
			await WritePredownloadStatusAsync(context, status, token).ConfigureAwait(continueOnCapturedContext: false);
			log("GameUpdate_PredownloadDone".GetLocalized());
			return GameUpdateResult.Completed;
		}
	}

	public async Task<GameUpdateResult> UpdateAsync(string gameDir, GameServerScheme currentScheme, bool usePredownloadAsTarget, IProgress<GameServerConversionProgress> progress, Action<string> log, CancellationToken token = default(CancellationToken), GameServerDownloadMonitor? downloadMonitor = null, Func<GameUpdatePlan, Task<bool>>? confirmAsync = null)
	{
		ArgumentNullException.ThrowIfNull(currentScheme, "currentScheme");
		using (await GameServerOperation.EnterAsync(gameDir, token, requireClosed: false).ConfigureAwait(continueOnCapturedContext: false))
		{
			EnsureDirectoryPermissions(gameDir);
			GameUpdateContext context = new GameUpdateContext(gameDir, currentScheme, progress, log, token, downloadMonitor);
			string localVersion = _configurationService.TryGetGameVersion(gameDir);
			if (string.IsNullOrEmpty(localVersion))
			{
				log("GameUpdate_UnknownLocalVersion".GetLocalized());
				return GameUpdateResult.Failed;
			}
			log("GameServer_StageFetchBranches".GetLocalized());
			SophonBranchPayload targetBranch = await _sophonBuildClient.GetBranchPayloadAsync(currentScheme, usePredownloadAsTarget, token).ConfigureAwait(continueOnCapturedContext: false);
			if (string.Equals(targetBranch.Tag, localVersion, StringComparison.Ordinal))
			{
				log("GameUpdate_AlreadyLatest".GetLocalized());
				return GameUpdateResult.NothingToDo;
			}
			SophonBranchInfo targetInfo = await _sophonBuildClient.GetBranchInfoAsync(currentScheme, usePredownloadAsTarget, token).ConfigureAwait(continueOnCapturedContext: false);
			log("GameServer_StageDecodeManifests".GetLocalized());
			SophonManifestProto targetManifest = await _sophonBuildClient.DownloadManifestAsync(targetInfo, token).ConfigureAwait(continueOnCapturedContext: false);
			log("GameServer_StageDiff".GetLocalized());
			SophonDecodedPatchBuild patchBuild = await TryDecodePatchBuildAsync(currentScheme, targetBranch, localVersion, token).ConfigureAwait(continueOnCapturedContext: false);
			List<SophonPatchAsset> patchAssets = ((patchBuild == null) ? new List<SophonPatchAsset>() : EnumeratePatchAssets(patchBuild));
			List<GameUpdateAssetOperation> list = ((patchAssets.Count <= 0) ? (await BuildUpdateOperationsAsync(context, localVersion, targetManifest, targetInfo).ConfigureAwait(continueOnCapturedContext: false)) : new List<GameUpdateAssetOperation>());
			List<GameUpdateAssetOperation> operations = list;
			Dictionary<string, long> downloadBlocks = GetDownloadBlocks(patchAssets, operations);
			long downloadTotalBytes = downloadBlocks.Values.Sum();
			long num = ((patchAssets.Count > 0) ? patchAssets.Sum((SophonPatchAsset asset) => asset.FileData.FileSize) : operations.Where((GameUpdateAssetOperation operation) => operation.Kind != GameUpdateAssetOperationKind.Delete).Sum((GameUpdateAssetOperation operation) => operation.NewAsset.AssetSize));
			EnsureFreeSpace(context, GetPendingDownloadSize(context, downloadBlocks), num);
			GameUpdatePlan arg = new GameUpdatePlan(usePredownloadAsTarget ? GameUpdateOperationKind.ApplyPredownload : GameUpdateOperationKind.Update, targetBranch.Tag, downloadTotalBytes, num, patchAssets.Count > 0);
			bool flag = confirmAsync != null;
			if (flag)
			{
				flag = !(await confirmAsync(arg).ConfigureAwait(continueOnCapturedContext: false));
			}
			if (flag)
			{
				log("AdvancedServerSwitch_Cancelled".GetLocalized());
				return GameUpdateResult.Cancelled;
			}
			log(string.Format("GameUpdate_PlanSummary".GetLocalized(), ToSizeString(downloadTotalBytes), targetBranch.Tag));
			if (patchAssets.Count <= 0)
			{
				await UpdateDiffAssetsAsync(context, operations).ConfigureAwait(continueOnCapturedContext: false);
			}
			else
			{
				log("GameUpdate_StageApplyPatches".GetLocalized());
				await InstallOrPatchAssetsAsync(context, patchAssets).ConfigureAwait(continueOnCapturedContext: false);
				DeletePatchDeprecatedFiles(context, patchBuild);
			}
			await _gameChannelSdkService.EnsureSdkAndDeprecatedFilesAsync(gameDir, currentScheme, log, token, (downloadMonitor == null) ? null : new Action<long>(downloadMonitor.AddBytes)).ConfigureAwait(continueOnCapturedContext: false);
			log("GameServer_StageVerify".GetLocalized());
			List<AssetProperty> list2 = await VerifyAssetsAsync(context, targetManifest).ConfigureAwait(continueOnCapturedContext: false);
			if (list2.Count > 0)
			{
				log(string.Format("GameServer_RepairFound".GetLocalized(), list2.Count));
				List<GameUpdateAssetOperation> operations2 = list2.Select((AssetProperty asset) => GameUpdateAssetOperation.Add(targetInfo.ChunkPrefix, targetInfo.ChunkSuffix, asset)).ToList();
				await UpdateDiffAssetsAsync(context, operations2).ConfigureAwait(continueOnCapturedContext: false);
				list2 = await VerifyAssetsAsync(context, targetManifest).ConfigureAwait(continueOnCapturedContext: false);
				if (list2.Count > 0)
				{
					log(string.Format("GameUpdate_RepairFailed".GetLocalized(), list2.Count));
					return GameUpdateResult.Failed;
				}
				log("GameServer_RepairDone".GetLocalized());
			}
			else
			{
				log("GameServer_VerifyOk".GetLocalized());
			}
			token.ThrowIfCancellationRequested();
			WriteGameVersion(gameDir, targetBranch.Tag);
			log("GameServer_StageCleanup".GetLocalized());
			CleanupChunks(context);
			return GameUpdateResult.Completed;
		}
	}

	public static PredownloadStatus? TryReadPredownloadStatus(string gameDir)
	{
		try
		{
			string path = Path.Combine(gameDir, "chunks", "predownload_status.json");
			if (!File.Exists(path))
			{
				return null;
			}
			return JsonSerializer.Deserialize<PredownloadStatus>(File.ReadAllText(path));
		}
		catch
		{
			return null;
		}
	}

	public static bool IsPredownloadFinished(string gameDir, out PredownloadStatus? status)
	{
		status = TryReadPredownloadStatus(gameDir);
		if (status == null || !status.Finished)
		{
			return false;
		}
		try
		{
			string chunksDir = Path.Combine(gameDir, "chunks");
			Dictionary<string, long> blocks = status.Blocks;
			if (blocks == null || blocks.Count <= 0)
			{
				return (Directory.Exists(chunksDir) ? Directory.GetFiles(chunksDir).Count(IsChunkCacheFile) : 0) == status.TotalBlocks;
			}
			return status.Blocks.Count == status.TotalBlocks && status.Blocks.All<KeyValuePair<string, long>>(delegate(KeyValuePair<string, long> block)
			{
				FileInfo fileInfo = new FileInfo(Path.Combine(chunksDir, block.Key));
				return fileInfo.Exists && fileInfo.Length == block.Value;
			});
		}
		catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException) ? 1 : 0) != 0)
		{
			return false;
		}
	}

	internal async Task<CutsceneCatalog> ScanCutscenesAsync(string gameDir, CutsceneNameCatalog activeCatalog, CancellationToken token)
	{
		gameDir = Path.GetFullPath(gameDir);
		GameServerScheme scheme = _configurationService.TryDetectCurrentScheme(gameDir) ?? throw new DirectoryNotFoundException("Err_GamePathNotFound".GetLocalized());
		string version = _configurationService.TryGetGameVersion(gameDir) ?? throw new InvalidOperationException("GameUpdate_UnknownLocalVersion".GetLocalized());
		string text = (scheme.IsOversea ? "GenshinImpact_Data" : "YuanShen_Data");
		string videoPrefix = text + "/StreamingAssets/VideoAssets/StandaloneWindows64/";
		string audioPrefix = text + "/StreamingAssets/AudioAssets/";
		string videoDir = Path.GetFullPath(Path.Combine(gameDir, videoPrefix));
		string persistentRoot = CutsceneProtectionService.GetPersistentDirectory(gameDir, scheme.IsOversea);
		string persistentVideoDir = Path.GetFullPath(Path.Combine(persistentRoot, "VideoAssets", "StandaloneWindows64"));
		string audioDir = Path.GetFullPath(Path.Combine(gameDir, audioPrefix));
		string persistentAudioDir = Path.GetFullPath(Path.Combine(persistentRoot, "AudioAssets"));
		ValidateCutsceneDirectory(videoDir);
		ValidateExistingDirectoryChain(persistentVideoDir);
		SophonBranchPayload branchPayload = null;
		try
		{
			branchPayload = await _sophonBuildClient.GetBranchPayloadAsync(scheme, isPreDownload: false, token).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception) when (!token.IsCancellationRequested)
		{
		}
		Dictionary<string, string> voiceFolders = GetInstalledVoiceFolders(audioDir, persistentAudioDir);
		(SophonBranchInfo, SophonManifestProto, CutsceneVoiceManifestAsset[]) tuple = await LoadCutsceneManifestsAsync(scheme, version, audioPrefix, voiceFolders, token).ConfigureAwait(continueOnCapturedContext: false);
		SophonBranchInfo source = tuple.Item1;
		SophonManifestProto manifest = tuple.Item2;
		CutsceneVoiceManifestAsset[] voiceAssets = tuple.Item3;
		(string, Dictionary<string, string>, Dictionary<string, string>) obj = await LoadEarlierResourcesAsync(scheme, version, branchPayload, videoPrefix, audioPrefix, voiceFolders, token).ConfigureAwait(continueOnCapturedContext: false);
		string item = obj.Item1;
		Dictionary<string, string> item2 = obj.Item2;
		Dictionary<string, string> item3 = obj.Item3;
		AssetProperty[] array = manifest.Assets.Where((AssetProperty asset) => IsPackagedCutscene(asset, videoPrefix)).ToArray();
		HashSet<string> shippedFiles = array.Select((AssetProperty asset) => Path.GetFileName(asset.AssetName)).ToHashSet<string>(StringComparer.OrdinalIgnoreCase);
		List<CutsceneAsset> list = new List<CutsceneAsset>(array.Length);
		AssetProperty[] array2 = array;
		foreach (AssetProperty assetProperty in array2)
		{
			token.ThrowIfCancellationRequested();
			string fileName = Path.GetFileName(assetProperty.AssetName);
			CutsceneTraveler? traveler = CutsceneTravelers.FindVariant(fileName, shippedFiles);
			string text2 = Path.Combine(videoDir, fileName);
			string text3 = Path.Combine(persistentVideoDir, fileName);
			list.Add(new CutsceneAsset(assetProperty, CutsceneChapter.FromFileName(fileName), CutsceneRemovalProtection.Unclassified, GetCutsceneFileSize(text2), GetCutsceneFileSize(text3), CutsceneProtectionService.GetLocalState(text2, text3, assetProperty.AssetSize), traveler, null));
		}
		CutsceneCatalog catalog = new CutsceneCatalog(gameDir, videoDir, persistentVideoDir, audioDir, persistentAudioDir, persistentRoot, version, item, scheme, source, list, Array.Empty<CutsceneAudioAsset>(), voiceAssets, item2, item3, item2 != null);
		return RebuildCutsceneAssociations(catalog, activeCatalog, token);
	}

	internal CutsceneCatalog RebuildCutsceneAssociations(CutsceneCatalog catalog, CutsceneNameCatalog activeCatalog, CancellationToken token)
	{
		EnsureCutsceneInstallationUnchanged(catalog);
		ValidateExistingDirectoryChain(catalog.AudioDirectory);
		ValidateExistingDirectoryChain(catalog.PersistentAudioDirectory);
		List<CutsceneAsset> list = new List<CutsceneAsset>(catalog.Videos.Count);
		foreach (CutsceneAsset video in catalog.Videos)
		{
			token.ThrowIfCancellationRequested();
			CutsceneName cutsceneName = activeCatalog.FindByFilename(video.Name);
			CutsceneChapter cutsceneChapter = cutsceneName?.Chapter ?? CutsceneChapter.FromFileName(video.Name);
			CutsceneRemovalProtection removalProtection = ((!HasCutsceneRemovalException(video, catalog.Version)) ? ((cutsceneChapter.Category == CutsceneCategory.Other) ? CutsceneRemovalProtection.Unclassified : GetHistoricalProtection(catalog.EarlierVideoHashes, video.Name)) : CutsceneRemovalProtection.None);
			list.Add(video with
			{
				Chapter = cutsceneChapter,
				Metadata = cutsceneName,
				RemovalProtection = removalProtection
			});
		}
		List<CutsceneAudioAsset> audios = BuildTracedAudioAssets(catalog, list, activeCatalog, token);
		return catalog with
		{
			Videos = list,
			Audios = audios
		};
	}

	private static CutsceneRemovalProtection GetHistoricalProtection(Dictionary<string, string>? earlierHashes, string path)
	{
		if (earlierHashes == null)
		{
			return CutsceneRemovalProtection.HistoryUnavailable;
		}
		if (!earlierHashes.ContainsKey(path))
		{
			return CutsceneRemovalProtection.MissingInHistory;
		}
		return CutsceneRemovalProtection.None;
	}

	private static bool HasCutsceneRemovalException(CutsceneAsset video, string version)
	{
		switch ((video.Traveler.HasValue ? CutsceneNames.CanonicalSceneKey(video.Name) : Path.GetFileNameWithoutExtension(video.Name)).ToUpperInvariant())
		{
		case "CS_BEYOND_BACKSTORY":
		case "VIDEO_REUNION_67_TEST":
		case "VIDEO_REUNION_72":
		case "BATTLEPASS":
		case "CHANGEWEATHER":
		case "CS_SHIELDINGRESOURCES_02":
			return true;
		case "CS_ZD_AQ702318_SN":
		case "CS_ZD_AQ702323_OD":
		case "CS_ZD_AQ702514_SR":
		case "CS_ZD_AQ703109_ZS":
			return version == "7.2.0";
		default:
			return false;
		}
	}

	internal CutsceneCatalog RefreshCutscenes(CutsceneCatalog catalog)
	{
		EnsureCutsceneInstallationUnchanged(catalog);
		return catalog with
		{
			Videos = catalog.Videos.Select(delegate(CutsceneAsset video)
			{
				string text = Path.Combine(catalog.VideoDirectory, video.Name);
				string text2 = Path.Combine(catalog.PersistentVideoDirectory, video.Name);
				return video with
				{
					LocalBytes = GetCutsceneFileSize(text),
					PersistentBytes = GetCutsceneFileSize(text2),
					LocalState = CutsceneProtectionService.GetLocalState(text, text2, video.Asset.AssetSize)
				};
			}).ToArray(),
			Audios = catalog.Audios.Select(delegate(CutsceneAudioAsset audio)
			{
				string path = audio.RelativePath.Replace('/', Path.DirectorySeparatorChar);
				string text = Path.Combine(catalog.AudioDirectory, path);
				string text2 = Path.Combine(catalog.PersistentAudioDirectory, path);
				return audio with
				{
					LocalBytes = GetCutsceneFileSize(text),
					PersistentBytes = GetCutsceneFileSize(text2),
					LocalState = CutsceneProtectionService.GetLocalState(text, text2, audio.Asset.AssetSize)
				};
			}).ToArray()
		};
	}

	internal IReadOnlyList<CutsceneVoicePack> ScanLocalVoicePacks(string gameDir, CutsceneNameCatalog names, CancellationToken token)
	{
		gameDir = Path.GetFullPath(gameDir);
		string path = ((_configurationService.TryDetectCurrentScheme(gameDir) ?? throw new InvalidOperationException("Err_GamePathNotFound".GetLocalized())).IsOversea ? "GenshinImpact_Data" : "YuanShen_Data");
		string path2 = Path.Combine(gameDir, path, "StreamingAssets", "AudioAssets");
		string path3 = Path.Combine(gameDir, path, "Persistent", "AudioAssets");
		ILookup<string, CutsceneVoiceGroup> voiceGroupsByPackage = GetVoiceGroupsByPackage(names);
		List<CutsceneVoicePack> list = new List<CutsceneVoicePack>();
		foreach (var (text, languageKey, _) in VoiceLanguages)
		{
			token.ThrowIfCancellationRequested();
			string text2 = Path.Combine(path2, text);
			string text3 = Path.Combine(path3, text);
			bool flag = Directory.Exists(text2);
			bool flag2 = Directory.Exists(text3);
			if (!flag && !flag2)
			{
				continue;
			}
			if (flag)
			{
				ValidateExistingDirectoryChain(text2);
			}
			if (flag2)
			{
				ValidateExistingDirectoryChain(text3);
			}
			SortedSet<string> sortedSet = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);
			if (flag)
			{
				foreach (string item2 in Directory.EnumerateFiles(text2, "*.pck", SearchOption.TopDirectoryOnly))
				{
					sortedSet.Add(Path.GetFileName(item2));
				}
			}
			if (flag2)
			{
				foreach (string item3 in Directory.EnumerateFiles(text3, "*.pck", SearchOption.TopDirectoryOnly))
				{
					sortedSet.Add(Path.GetFileName(item3));
				}
			}
			List<CutsceneVoicePackage> list2 = new List<CutsceneVoicePackage>();
			foreach (string item4 in sortedSet)
			{
				token.ThrowIfCancellationRequested();
				string path4 = Path.Combine(text2, item4);
				string path5 = Path.Combine(text3, item4);
				long cutsceneFileSize = GetCutsceneFileSize(path4);
				long cutsceneFileSize2 = GetCutsceneFileSize(path5);
				bool flag3 = (cutsceneFileSize == 0L && CutsceneProtectionService.IsStubbedAndLocked(path4)) || (cutsceneFileSize2 == 0L && CutsceneProtectionService.IsStubbedAndLocked(path5));
				if (cutsceneFileSize != 0L || cutsceneFileSize2 != 0L || flag3)
				{
					IReadOnlyList<CutsceneChapter> item = ResolveVoiceLinks(voiceGroupsByPackage[text + "/" + item4], names).Chapters;
					list2.Add(new CutsceneVoicePackage(cutsceneFileSize, cutsceneFileSize2, flag3, item));
				}
			}
			if (list2.Count > 0)
			{
				list.Add(new CutsceneVoicePack(languageKey, list2));
			}
		}
		return list;
	}

	internal async Task<string> CopyLocalCutsceneAsync(CutsceneCatalog catalog, CutsceneAsset video, string workspace, CancellationToken token)
	{
		using (await GameServerOperation.EnterAsync(catalog.GameDirectory, token, requireClosed: false).ConfigureAwait(continueOnCapturedContext: false))
		{
			EnsureCutsceneInstallationUnchanged(catalog);
			if (!video.IsInstalled || !catalog.Videos.Contains(video))
			{
				throw new InvalidOperationException("Cutscene_RescanRequired".GetLocalized());
			}
			string path = ResolveInstalledAssetPath(Path.Combine(catalog.VideoDirectory, video.Name), Path.Combine(catalog.PersistentVideoDirectory, video.Name), video.Asset.AssetSize) ?? throw new InvalidOperationException("Cutscene_RescanRequired".GetLocalized());
			string copy = Path.Combine(workspace, video.Name);
			await using (FileStream source = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 131072, FileOptions.Asynchronous | FileOptions.SequentialScan))
			{
				await using FileStream output = new FileStream(copy, FileMode.CreateNew, FileAccess.Write, FileShare.None, 131072, FileOptions.Asynchronous);
				await source.CopyToAsync(output, token).ConfigureAwait(continueOnCapturedContext: false);
			}
			string assetHashMd = video.Asset.AssetHashMd5;
			if (!assetHashMd.Equals(await HashUtility.Md5FileAsync(copy, token).ConfigureAwait(continueOnCapturedContext: false), StringComparison.OrdinalIgnoreCase))
			{
				throw new InvalidOperationException(string.Format("Cutscene_FileChanged".GetLocalized(), video.Name));
			}
			return copy;
		}
	}

	internal Task ApplyCutsceneChangesAsync(CutsceneCatalog catalog, IReadOnlyList<CutsceneChange> changes, IProgress<GameServerConversionProgress> progress, CancellationToken token)
	{
		return ApplyResourceChangesAsync(catalog, changes, Array.Empty<CutsceneAudioChange>(), useStubLockProtection: true, progress, token);
	}

	internal async Task ApplyResourceChangesAsync(CutsceneCatalog catalog, IReadOnlyList<CutsceneChange> videoChanges, IReadOnlyList<CutsceneAudioChange> audioChanges, bool useStubLockProtection, IProgress<GameServerConversionProgress> progress, CancellationToken token)
	{
		using (await GameServerOperation.EnterAsync(catalog.GameDirectory, token).ConfigureAwait(continueOnCapturedContext: false))
		{
			EnsureCutsceneInstallationUnchanged(catalog);
			if ((from change in videoChanges
				where change.RemoveUnusedTraveler
				select change.Video.Traveler).Distinct().Skip(1).Any())
			{
				throw new InvalidOperationException("Cutscene_RescanRequired".GetLocalized());
			}
			List<(AssetProperty, SophonBranchInfo, string, string, string, long, long, long, bool)> list = new List<(AssetProperty, SophonBranchInfo, string, string, string, long, long, long, bool)>();
			foreach (CutsceneChange videoChange in videoChanges)
			{
				CutsceneAsset video = videoChange.Video;
				string text = Path.Combine(catalog.VideoDirectory, video.Name);
				string text2 = Path.Combine(catalog.PersistentVideoDirectory, video.Name);
				if (!catalog.Videos.Contains(video) || videoChange.Keep == video.IsInstalled || (videoChange.RemoveUnusedTraveler && (videoChange.Keep || !video.Traveler.HasValue)) || (!videoChange.Keep && !video.CanRemove && !videoChange.RemoveUnusedTraveler) || GetCutsceneFileSize(text) != video.LocalBytes || GetCutsceneFileSize(text2) != video.PersistentBytes)
				{
					throw new InvalidOperationException("Cutscene_RescanRequired".GetLocalized());
				}
				list.Add((video.Asset, catalog.Source, video.Name, text, text2, video.LocalBytes, video.PersistentBytes, video.DownloadBytes, videoChange.Keep));
			}
			foreach (CutsceneAudioChange audioChange in audioChanges)
			{
				CutsceneAudioAsset audio = audioChange.Audio;
				string path = audio.RelativePath.Replace('/', Path.DirectorySeparatorChar);
				string text3 = Path.Combine(catalog.AudioDirectory, path);
				string text4 = Path.Combine(catalog.PersistentAudioDirectory, path);
				if (!catalog.Audios.Contains(audio) || audioChange.Keep == audio.IsInstalled || (!audioChange.Keep && !audio.CanRemove) || GetCutsceneFileSize(text3) != audio.LocalBytes || GetCutsceneFileSize(text4) != audio.PersistentBytes)
				{
					throw new InvalidOperationException("Cutscene_RescanRequired".GetLocalized());
				}
				list.Add((audio.Asset, audio.Source, audio.RelativePath, text3, text4, audio.LocalBytes, audio.PersistentBytes, audio.DownloadBytes, audioChange.Keep));
			}
			(AssetProperty, SophonBranchInfo, string, string, string, long, long, long, bool)[] array = list.Where<(AssetProperty, SophonBranchInfo, string, string, string, long, long, long, bool)>(((AssetProperty Asset, SophonBranchInfo Source, string Name, string StreamingPath, string PersistentPath, long ExpectedLocalBytes, long ExpectedPersistentBytes, long DownloadBytes, bool Keep) tuple) => tuple.Rest.Item2).ToArray();
			if (array.Length != 0)
			{
				EnsureFreeSpace(new GameUpdateContext(catalog.GameDirectory, catalog.Scheme, progress, delegate
				{
				}, token), array.Max(((AssetProperty Asset, SophonBranchInfo Source, string Name, string StreamingPath, string PersistentPath, long ExpectedLocalBytes, long ExpectedPersistentBytes, long DownloadBytes, bool Keep) tuple) => tuple.Rest.Item1), array.Sum(((AssetProperty Asset, SophonBranchInfo Source, string Name, string StreamingPath, string PersistentPath, long ExpectedLocalBytes, long ExpectedPersistentBytes, long DownloadBytes, bool Keep) tuple) => tuple.Asset.AssetSize));
			}
			(AssetProperty Asset, SophonBranchInfo Source, string Name, string StreamingPath, string PersistentPath, long ExpectedLocalBytes, long ExpectedPersistentBytes, long DownloadBytes, bool Keep)[] ordered = list.OrderByDescending<(AssetProperty, SophonBranchInfo, string, string, string, long, long, long, bool), bool>(((AssetProperty Asset, SophonBranchInfo Source, string Name, string StreamingPath, string PersistentPath, long ExpectedLocalBytes, long ExpectedPersistentBytes, long DownloadBytes, bool Keep) tuple) => tuple.Rest.Item2).ToArray();
			for (int index = 0; index < ordered.Length; index++)
			{
				(AssetProperty Asset, SophonBranchInfo Source, string Name, string StreamingPath, string PersistentPath, long ExpectedLocalBytes, long ExpectedPersistentBytes, long DownloadBytes, bool Keep) item = ordered[index];
				token.ThrowIfCancellationRequested();
				await GameServerOperation.EnsureGameClosedAsync().ConfigureAwait(continueOnCapturedContext: false);
				EnsureCutsceneInstallationUnchanged(catalog);
				if (GetCutsceneFileSize(item.StreamingPath) != item.ExpectedLocalBytes || GetCutsceneFileSize(item.PersistentPath) != item.ExpectedPersistentBytes)
				{
					throw new InvalidOperationException("Cutscene_RescanRequired".GetLocalized());
				}
				progress.Report(new GameServerConversionProgress(string.Format((item.Keep ? "Cutscene_Restoring" : "Cutscene_Removing").GetLocalized(), item.Name), ordered.Length, index, 0L, 0L, null));
				if (item.Keep)
				{
					CutsceneProtectionService.UnlockCleanedAsset(item.StreamingPath, item.PersistentPath, deleteStub: true);
					await RestoreAssetAsync(catalog, item.Asset, item.Source, item.Name, item.StreamingPath, progress, token).ConfigureAwait(continueOnCapturedContext: false);
					continue;
				}
				if (!(await HashUtility.Md5FileAsync(ResolveInstalledAssetPath(item.StreamingPath, item.PersistentPath, item.Asset.AssetSize) ?? throw new InvalidOperationException("Cutscene_RescanRequired".GetLocalized()), token).ConfigureAwait(continueOnCapturedContext: false)).Equals(item.Asset.AssetHashMd5, StringComparison.OrdinalIgnoreCase))
				{
					throw new InvalidOperationException(string.Format("Cutscene_FileChanged".GetLocalized(), item.Name));
				}
				token.ThrowIfCancellationRequested();
				await GameServerOperation.EnsureGameClosedAsync().ConfigureAwait(continueOnCapturedContext: false);
				ValidateCutsceneDirectory(catalog.VideoDirectory);
				if (GetCutsceneFileSize(item.StreamingPath) != item.ExpectedLocalBytes || GetCutsceneFileSize(item.PersistentPath) != item.ExpectedPersistentBytes)
				{
					throw new InvalidOperationException("Cutscene_RescanRequired".GetLocalized());
				}
				if (useStubLockProtection)
				{
					CutsceneProtectionService.LockCleanedAsset(item.StreamingPath, item.PersistentPath, catalog.PersistentRootDirectory);
				}
				else
				{
					CutsceneProtectionService.UnlockCleanedAsset(item.StreamingPath, item.PersistentPath, deleteStub: true);
				}
			}
		}
	}

	internal async Task<(int LockedCount, int UnlockedCount)> SyncCleanedProtectionLocksAsync(CutsceneCatalog catalog, bool lockCleaned, CancellationToken token)
	{
		using (await GameServerOperation.EnterAsync(catalog.GameDirectory, token).ConfigureAwait(continueOnCapturedContext: false))
		{
			EnsureCutsceneInstallationUnchanged(catalog);
			int num = 0;
			int num2 = 0;
			foreach (var (text, text2, flag, num3) in catalog.Videos.Select((CutsceneAsset v) => (Path.Combine(catalog.VideoDirectory, v.Name), Path.Combine(catalog.PersistentVideoDirectory, v.Name), IsInstalled: v.IsInstalled, AssetSize: v.Asset.AssetSize)).Concat(catalog.Audios.Select(delegate(CutsceneAudioAsset a)
			{
				string path = a.RelativePath.Replace('/', Path.DirectorySeparatorChar);
				return (Path.Combine(catalog.AudioDirectory, path), Path.Combine(catalog.PersistentAudioDirectory, path), IsInstalled: a.IsInstalled, AssetSize: a.Asset.AssetSize);
			})))
			{
				token.ThrowIfCancellationRequested();
				if (flag)
				{
					continue;
				}
				long cutsceneFileSize = GetCutsceneFileSize(text);
				long cutsceneFileSize2 = GetCutsceneFileSize(text2);
				if ((cutsceneFileSize <= 0 || cutsceneFileSize == num3) && (cutsceneFileSize2 <= 0 || cutsceneFileSize2 == num3))
				{
					if (lockCleaned)
					{
						CutsceneProtectionService.LockCleanedAsset(text, text2, catalog.PersistentRootDirectory);
						num++;
					}
					else if (CutsceneProtectionService.IsStubbedAndLocked(text) || CutsceneProtectionService.IsStubbedAndLocked(text2))
					{
						CutsceneProtectionService.UnlockCleanedAsset(text, text2, deleteStub: true);
						num2++;
					}
				}
			}
			return (LockedCount: num, UnlockedCount: num2);
		}
	}

	private async Task RestoreAssetAsync(CutsceneCatalog catalog, AssetProperty asset, SophonBranchInfo source, string displayName, string streamingPath, IProgress<GameServerConversionProgress> progress, CancellationToken token)
	{
		string text = Path.GetDirectoryName(streamingPath) ?? catalog.VideoDirectory;
		Directory.CreateDirectory(text);
		string temp = Path.Combine(text, $".fufucutscene-{Guid.NewGuid():N}");
		Directory.CreateDirectory(temp);
		try
		{
			GameUpdateContext context = new GameUpdateContext(catalog.GameDirectory, catalog.Scheme, progress, delegate
			{
			}, token, null, temp);
			GameUpdateAssetOperation item = GameUpdateAssetOperation.Add(source.ChunkPrefix, source.ChunkSuffix, asset);
			await DownloadOperationChunksAsync(context, new List<GameUpdateAssetOperation>(1) { item }, "GameServer_StageDownloadChunks".GetLocalized()).ConfigureAwait(continueOnCapturedContext: false);
			await GameServerOperation.EnsureGameClosedAsync().ConfigureAwait(continueOnCapturedContext: false);
			EnsureCutsceneInstallationUnchanged(catalog);
			CutsceneProtectionService.UnlockFile(streamingPath, deleteFile: true);
			if (!(await MergeNewAssetAsync(context, asset).ConfigureAwait(continueOnCapturedContext: false)))
			{
				throw new IOException(string.Format("Cutscene_RestoreFailed".GetLocalized(), displayName));
			}
		}
		finally
		{
			if (Directory.Exists(temp))
			{
				ValidateExistingDirectoryChain(temp);
				Directory.Delete(temp, recursive: true);
			}
		}
	}

	private static List<CutsceneAudioAsset> BuildTracedAudioAssets(CutsceneCatalog catalog, IReadOnlyList<CutsceneAsset> videos, CutsceneNameCatalog names, CancellationToken token)
	{
		Version.TryParse(catalog.Version, out Version installedVersion);
		ILookup<string, CutsceneVoiceGroup> voiceGroupsByPackage = GetVoiceGroupsByPackage(names);
		ILookup<string, CutsceneAsset> videosByName = videos.ToLookup<CutsceneAsset, string>((CutsceneAsset video) => CutsceneNames.CanonicalSceneKey(video.Name), StringComparer.OrdinalIgnoreCase);
		ILookup<int, CutsceneAsset> videosByChapter = videos.Where((CutsceneAsset video) => video.Chapter.QuestChapterId > 0).ToLookup((CutsceneAsset video) => video.Chapter.QuestChapterId);
		List<CutsceneAudioAsset> list = new List<CutsceneAudioAsset>();
		foreach (var (assetProperty2, source, text4, text5, languageKey) in catalog.VoiceAssets)
		{
			token.ThrowIfCancellationRequested();
			if (!voiceGroupsByPackage.Contains(text5))
			{
				continue;
			}
			IEnumerable<CutsceneVoiceGroup> enumerable = voiceGroupsByPackage[text5];
			(IReadOnlyList<string> Videos, IReadOnlyList<CutsceneChapter> Chapters) tuple = ResolveVoiceLinks(enumerable, names);
			IReadOnlyList<string> item = tuple.Videos;
			IReadOnlyList<CutsceneChapter> item2 = tuple.Chapters;
			CutsceneAsset[] array = item.SelectMany((string name) => videosByName[CutsceneNames.CanonicalSceneKey(name)]).DistinctBy<CutsceneAsset, string>((CutsceneAsset video) => video.Name, StringComparer.OrdinalIgnoreCase).ToArray();
			string[] linkedVideoNames = array.Select((CutsceneAsset video) => video.Name).ToArray();
			bool flag = array.Any((CutsceneAsset video) => !video.CanRemove) || item2.SelectMany((CutsceneChapter chapter) => videosByChapter[chapter.QuestChapterId]).Any((CutsceneAsset video) => !video.CanRemove);
			bool flag2 = item2.Any(delegate(CutsceneChapter chapter)
			{
				if ((object)installedVersion != null)
				{
					Version releaseVersion = chapter.ReleaseVersion;
					if ((object)releaseVersion != null)
					{
						if (releaseVersion.Major <= installedVersion.Major)
						{
							if (releaseVersion.Major == installedVersion.Major)
							{
								return releaseVersion.Minor >= installedVersion.Minor;
							}
							return false;
						}
						return true;
					}
				}
				return false;
			});
			bool num = catalog.Version == "7.2.0" && (text5.Equals(text4 + "/1049.pck", StringComparison.OrdinalIgnoreCase) || text5.Equals(text4 + "/1050.pck", StringComparison.OrdinalIgnoreCase));
			CutsceneRemovalProtection cutsceneRemovalProtection = CutsceneRemovalProtection.None;
			if (!num)
			{
				cutsceneRemovalProtection = ((item2.Count == 0 && array.Length == 0) ? CutsceneRemovalProtection.Unclassified : GetHistoricalProtection(catalog.EarlierAudioHashes, text5));
				if (cutsceneRemovalProtection == CutsceneRemovalProtection.None)
				{
					if (flag2)
					{
						cutsceneRemovalProtection = CutsceneRemovalProtection.CurrentChapter;
					}
					else if (flag)
					{
						cutsceneRemovalProtection = CutsceneRemovalProtection.LinkedVideo;
					}
				}
			}
			string path = text5.Replace('/', Path.DirectorySeparatorChar);
			string text6 = Path.Combine(catalog.AudioDirectory, path);
			string text7 = Path.Combine(catalog.PersistentAudioDirectory, path);
			IReadOnlyList<CutsceneChapter> linkedChapters;
			if (item2.Count <= 0)
			{
				IReadOnlyList<CutsceneChapter> readOnlyList = new global::_003C_003Ez__ReadOnlySingleElementList<CutsceneChapter>(CutsceneChapter.UnclassifiedVoice);
				linkedChapters = readOnlyList;
			}
			else
			{
				linkedChapters = item2;
			}
			list.Add(new CutsceneAudioAsset(assetProperty2, source, text4, languageKey, text5, linkedVideoNames, linkedChapters, item.Count == 0 && item2.Count > 0 && enumerable.Any((CutsceneVoiceGroup group) => group.Quests.Count > 0), cutsceneRemovalProtection, GetCutsceneFileSize(text6), GetCutsceneFileSize(text7), CutsceneProtectionService.GetLocalState(text6, text7, assetProperty2.AssetSize)));
		}
		return list;
	}

	private static ILookup<string, CutsceneVoiceGroup> GetVoiceGroupsByPackage(CutsceneNameCatalog names)
	{
		return names.VoiceGroups.Values.SelectMany((CutsceneVoiceGroup group) => group.Packages.Select((string package) => (package: package, group: group))).ToLookup<(string, CutsceneVoiceGroup), string, CutsceneVoiceGroup>(((string package, CutsceneVoiceGroup group) link) => link.package, ((string package, CutsceneVoiceGroup group) link) => link.group, StringComparer.OrdinalIgnoreCase);
	}

	private static (IReadOnlyList<string> Videos, IReadOnlyList<CutsceneChapter> Chapters) ResolveVoiceLinks(IEnumerable<CutsceneVoiceGroup> groups, CutsceneNameCatalog names)
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		List<CutsceneChapter> chapters = new List<CutsceneChapter>();
		HashSet<int> chapterIds = new HashSet<int>();
		foreach (CutsceneVoiceGroup group in groups)
		{
			foreach (CutsceneVoiceQuestRef quest in group.Quests)
			{
				AddChapter(names.FindChapter(quest));
			}
			foreach (string video in group.Videos)
			{
				hashSet.Add(video);
				CutsceneChapter cutsceneChapter = names.FindByFilename(video)?.Chapter;
				if ((object)cutsceneChapter == null || cutsceneChapter.Category != CutsceneCategory.Other)
				{
					AddChapter(cutsceneChapter);
				}
			}
		}
		return (Videos: hashSet.ToArray(), Chapters: chapters);
		void AddChapter(CutsceneChapter? chapter)
		{
			if ((object)chapter != null && ((chapter.QuestChapterId > 0) ? chapterIds.Add(chapter.QuestChapterId) : (!chapters.Contains(chapter))))
			{
				chapters.Add(chapter);
			}
		}
	}

	private static Dictionary<string, string> GetInstalledVoiceFolders(string audioDir, string persistentAudioDir)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		foreach (var voiceLanguage in VoiceLanguages)
		{
			string item = voiceLanguage.Directory;
			string item2 = voiceLanguage.MatchingField;
			string text = Path.Combine(audioDir, item);
			string text2 = Path.Combine(persistentAudioDir, item);
			ValidateExistingDirectoryChain(text);
			ValidateExistingDirectoryChain(text2);
			if (HasVoicePackages(text) || HasVoicePackages(text2))
			{
				dictionary.Add(item2, item);
			}
		}
		return dictionary;
		static bool HasVoicePackages(string path)
		{
			if (Directory.Exists(path))
			{
				return Directory.EnumerateFiles(path, "*.pck").Any();
			}
			return false;
		}
	}

	private async Task<(SophonBranchInfo Source, SophonManifestProto Manifest, CutsceneVoiceManifestAsset[] Voices)> LoadCutsceneManifestsAsync(GameServerScheme scheme, string version, string audioPrefix, IReadOnlyDictionary<string, string> voiceFolders, CancellationToken token)
	{
		(SophonBranchInfo, Dictionary<string, SophonBranchInfo>) tuple = await _sophonBuildClient.GetBranchManifestSourcesByTagAsync(scheme, version, voiceFolders.Keys, token).ConfigureAwait(continueOnCapturedContext: false);
		SophonBranchInfo source = tuple.Item1;
		Dictionary<string, SophonBranchInfo> item = tuple.Item2;
		Task<SophonManifestProto> game = _sophonBuildClient.DownloadManifestAsync(source, token);
		Task<(SophonBranchInfo Source, SophonManifestProto Manifest, string Folder)[]> languages = Task.WhenAll(item.Select(async delegate(KeyValuePair<string, SophonBranchInfo> pair)
		{
			SophonManifestProto item2 = await _sophonBuildClient.DownloadManifestAsync(pair.Value, token).ConfigureAwait(continueOnCapturedContext: false);
			return (Source: pair.Value, Manifest: item2, Folder: voiceFolders[pair.Key]);
		}));
		await Task.WhenAll(game, languages).ConfigureAwait(continueOnCapturedContext: false);
		Dictionary<string, CutsceneVoiceManifestAsset> voices = new Dictionary<string, CutsceneVoiceManifestAsset>(StringComparer.OrdinalIgnoreCase);
		(SophonBranchInfo, SophonManifestProto, string)[] array = await languages.ConfigureAwait(continueOnCapturedContext: false);
		for (int num = 0; num < array.Length; num++)
		{
			(SophonBranchInfo, SophonManifestProto, string) tuple2 = array[num];
			AddVoiceAssets(tuple2.Item2, tuple2.Item1, tuple2.Item3);
		}
		SophonManifestProto sophonManifestProto = await game.ConfigureAwait(continueOnCapturedContext: false);
		AddVoiceAssets(sophonManifestProto, source, null);
		return (Source: source, Manifest: sophonManifestProto, Voices: voices.Values.ToArray());
		void AddVoiceAssets(SophonManifestProto candidate, SophonBranchInfo candidateSource, string? languageFolder)
		{
			foreach (AssetProperty asset in candidate.Assets)
			{
				token.ThrowIfCancellationRequested();
				if (IsPackagedVoiceAudio(asset, audioPrefix, out string languageFolder2, out string relativePath, out string labelKey) && ((languageFolder == null) ? voiceFolders.Values.Contains<string>(languageFolder2, StringComparer.OrdinalIgnoreCase) : string.Equals(languageFolder, languageFolder2, StringComparison.OrdinalIgnoreCase)))
				{
					voices.TryAdd(relativePath, new CutsceneVoiceManifestAsset(asset, candidateSource, languageFolder2, relativePath, labelKey));
				}
			}
		}
	}

	private async Task<(string? VersionTag, Dictionary<string, string>? Videos, Dictionary<string, string>? Audios)> LoadEarlierResourcesAsync(GameServerScheme scheme, string version, SophonBranchPayload? branchPayload, string videoPrefix, string audioPrefix, IReadOnlyDictionary<string, string> voiceFolders, CancellationToken token)
	{
		if (!Version.TryParse(version, out Version result))
		{
			return (VersionTag: null, Videos: null, Audios: null);
		}
		List<(string, Version)> list = new List<(string, Version)>();
		List<string> list2 = branchPayload?.DiffTags;
		if (list2 != null && list2.Count > 0)
		{
			foreach (string diffTag in branchPayload.DiffTags)
			{
				if (Version.TryParse(diffTag, out Version result2) && result2 < result)
				{
					list.Add((diffTag, result2));
				}
			}
		}
		List<string> orderedTags = (from tuple in list
			orderby tuple.Parsed descending
			select tuple.Tag).Distinct<string>(StringComparer.Ordinal).ToList();
		if (result.Build > 0)
		{
			AddFallbackTag($"{result.Major}.{result.Minor}.{result.Build - 1}");
		}
		else if (result.Minor > 0)
		{
			AddFallbackTag($"{result.Major}.{result.Minor - 1}.0");
		}
		else if (result.Major > 1)
		{
			for (int num = 8; num >= 0; num--)
			{
				AddFallbackTag($"{result.Major - 1}.{num}.0");
			}
		}
		foreach (string tag in orderedTags)
		{
			token.ThrowIfCancellationRequested();
			try
			{
				(SophonBranchInfo, SophonManifestProto, CutsceneVoiceManifestAsset[]) obj = await LoadCutsceneManifestsAsync(scheme, tag, audioPrefix, voiceFolders, token).ConfigureAwait(continueOnCapturedContext: false);
				SophonManifestProto item = obj.Item2;
				CutsceneVoiceManifestAsset[] item2 = obj.Item3;
				Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
				Dictionary<string, string> item3 = item2.ToDictionary<CutsceneVoiceManifestAsset, string, string>((CutsceneVoiceManifestAsset voice) => voice.RelativePath, (CutsceneVoiceManifestAsset voice) => voice.Asset.AssetHashMd5, StringComparer.OrdinalIgnoreCase);
				foreach (AssetProperty asset in item.Assets)
				{
					if (IsPackagedCutscene(asset, videoPrefix))
					{
						dictionary[Path.GetFileName(asset.AssetName)] = asset.AssetHashMd5;
					}
				}
				return (VersionTag: tag, Videos: dictionary, Audios: item3);
			}
			catch (Exception) when (!token.IsCancellationRequested)
			{
			}
		}
		return (VersionTag: null, Videos: null, Audios: null);
		void AddFallbackTag(string candidate)
		{
			if (!orderedTags.Contains<string>(candidate, StringComparer.Ordinal))
			{
				orderedTags.Add(candidate);
			}
		}
	}

	private static bool IsPackagedCutscene(AssetProperty asset, string prefix)
	{
		string text = asset.AssetName.Replace('\\', '/');
		if (asset.AssetSize <= 0 || asset.AssetHashMd5.Length != 32 || asset.AssetChunks.Count == 0 || !text.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		string text2 = text.Substring(prefix.Length);
		if (text2.EndsWith(".usm", StringComparison.OrdinalIgnoreCase))
		{
			return text2.IndexOfAny(Path.GetInvalidFileNameChars()) < 0;
		}
		return false;
	}

	private static bool IsPackagedVoiceAudio(AssetProperty asset, string audioPrefix, out string languageFolder, out string relativePath, out string labelKey)
	{
		languageFolder = string.Empty;
		relativePath = string.Empty;
		labelKey = string.Empty;
		string text = asset.AssetName.Replace('\\', '/');
		if (asset.AssetSize <= 0 || asset.AssetHashMd5.Length != 32 || asset.AssetChunks.Count == 0 || !text.StartsWith(audioPrefix, StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		string text2 = text.Substring(audioPrefix.Length);
		int num = text2.IndexOf('/');
		if (num <= 0 || num == text2.Length - 1)
		{
			return false;
		}
		string text3 = text2.Substring(0, num);
		string text4 = text2.Substring(num + 1);
		if (!VoiceLanguageKeyMap.TryGetValue(text3, out string value) || !text4.EndsWith(".pck", StringComparison.OrdinalIgnoreCase) || text4.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
		{
			return false;
		}
		languageFolder = text3;
		relativePath = text3 + "/" + text4;
		labelKey = value;
		return true;
	}

	private static string? ResolveInstalledAssetPath(string streamingPath, string persistentPath, long expectedSize)
	{
		if (GetCutsceneFileSize(streamingPath) == expectedSize)
		{
			return streamingPath;
		}
		if (GetCutsceneFileSize(persistentPath) == expectedSize)
		{
			return persistentPath;
		}
		return null;
	}

	private void EnsureCutsceneInstallationUnchanged(CutsceneCatalog catalog)
	{
		if (_configurationService.TryGetGameVersion(catalog.GameDirectory) != catalog.Version || !catalog.Scheme.Equals(_configurationService.TryDetectCurrentScheme(catalog.GameDirectory)))
		{
			throw new InvalidOperationException("Cutscene_RescanRequired".GetLocalized());
		}
		ValidateCutsceneDirectory(catalog.VideoDirectory);
	}

	private static void ValidateCutsceneDirectory(string directory)
	{
		for (DirectoryInfo directoryInfo = new DirectoryInfo(directory); directoryInfo != null; directoryInfo = directoryInfo.Parent)
		{
			if (!directoryInfo.Exists || directoryInfo.Attributes.HasFlag(FileAttributes.ReparsePoint))
			{
				throw new IOException("Cutscene_UnsafePath".GetLocalized());
			}
		}
	}

	private static void ValidateExistingDirectoryChain(string directory)
	{
		for (DirectoryInfo directoryInfo = new DirectoryInfo(directory); directoryInfo != null; directoryInfo = directoryInfo.Parent)
		{
			if (directoryInfo.Exists && directoryInfo.Attributes.HasFlag(FileAttributes.ReparsePoint))
			{
				throw new IOException("Cutscene_UnsafePath".GetLocalized());
			}
		}
	}

	private static long GetCutsceneFileSize(string path)
	{
		try
		{
			if ((File.GetAttributes(path) & (FileAttributes.Directory | FileAttributes.ReparsePoint)) != FileAttributes.None)
			{
				throw new IOException("Cutscene_UnsafePath".GetLocalized());
			}
			return new FileInfo(path).Length;
		}
		catch (FileNotFoundException)
		{
			return 0L;
		}
		catch (DirectoryNotFoundException)
		{
			return 0L;
		}
	}

	private static List<GameUpdateAssetOperation> BuildDiffOperations(SophonManifestProto localManifest, SophonManifestProto targetManifest, string urlPrefix, string urlSuffix)
	{
		List<GameUpdateAssetOperation> list = new List<GameUpdateAssetOperation>();
		Dictionary<string, AssetProperty> dictionary = localManifest.Assets.ToDictionary<AssetProperty, string>((AssetProperty asset) => asset.AssetName, StringComparer.OrdinalIgnoreCase);
		foreach (AssetProperty asset in targetManifest.Assets)
		{
			if (!dictionary.TryGetValue(asset.AssetName, out var value))
			{
				list.Add(GameUpdateAssetOperation.Add(urlPrefix, urlSuffix, asset));
			}
			else if (!(value.AssetHashMd5 ?? string.Empty).Equals(asset.AssetHashMd5 ?? string.Empty, StringComparison.OrdinalIgnoreCase))
			{
				List<SophonChunk> diffChunks = BuildDiffChunks(value, asset, urlPrefix, urlSuffix);
				list.Add(GameUpdateAssetOperation.Modify(urlPrefix, urlSuffix, value, asset, diffChunks));
			}
		}
		HashSet<string> hashSet = targetManifest.Assets.Select((AssetProperty asset) => asset.AssetName).ToHashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (AssetProperty asset2 in localManifest.Assets)
		{
			if (!hashSet.Contains(asset2.AssetName))
			{
				list.Add(GameUpdateAssetOperation.Delete(asset2));
			}
		}
		return list;
	}

	private static List<SophonChunk> BuildDiffChunks(AssetProperty localAsset, AssetProperty targetAsset, string urlPrefix, string urlSuffix)
	{
		return (from chunk in targetAsset.AssetChunks
			where localAsset.AssetChunks.FirstOrDefault((AssetChunk candidate) => (candidate.ChunkDecompressedHashMd5 ?? string.Empty).Equals(chunk.ChunkDecompressedHashMd5 ?? string.Empty, StringComparison.OrdinalIgnoreCase)) == null
			select new SophonChunk(urlPrefix, urlSuffix, chunk)).ToList();
	}

	private static void InitializeDuplicatedChunkNames(GameUpdateContext context, IEnumerable<GameUpdateAssetOperation> operations)
	{
		foreach (string item in from @group in (from chunk in operations.SelectMany((GameUpdateAssetOperation operation) => operation.Chunks)
				select chunk.AssetChunk.ChunkName).GroupBy<string, string>((string name) => name, StringComparer.Ordinal)
			where @group.Skip(1).Any()
			select @group.Key)
		{
			context.DuplicatedChunkNames.TryAdd(item, 0);
		}
	}

	private static void EnsureDirectoryPermissions(string gameDir)
	{
		try
		{
			Directory.CreateDirectory(gameDir);
			string text = Path.Combine(gameDir, $"{Guid.NewGuid():N}.tmp");
			string text2 = Path.Combine(gameDir, $"{Guid.NewGuid():N}.tmp");
			using (SafeFileHandle handle = File.OpenHandle(text, FileMode.CreateNew, FileAccess.ReadWrite, FileShare.None, FileOptions.None, 32768L))
			{
				RandomAccess.Write(handle, "FUFU LAUNCHER DIRECTORY PERMISSION CHECK"u8, 0L);
				RandomAccess.FlushToDisk(handle);
			}
			File.Move(text, text2);
			File.Delete(text2);
		}
		catch (Exception ex)
		{
			throw new UnauthorizedAccessException(string.Format("GameServer_InsufficientPermission".GetLocalized(), ex.Message), ex);
		}
	}

	private static void EnsureFreeSpace(GameUpdateContext context, long downloadBytes, long temporaryBytes = 0L)
	{
		long num = downloadBytes + temporaryBytes + 1073741824;
		if (num <= 0)
		{
			return;
		}
		string pathRoot = Path.GetPathRoot(context.GameDir);
		if (string.IsNullOrEmpty(pathRoot))
		{
			return;
		}
		try
		{
			DriveInfo driveInfo = new DriveInfo(pathRoot);
			if (driveInfo.AvailableFreeSpace < num)
			{
				throw new InvalidOperationException(string.Format("GameUpdate_NoFreeSpace".GetLocalized(), ToSizeString(num), ToSizeString(driveInfo.AvailableFreeSpace)));
			}
		}
		catch (InvalidOperationException)
		{
			throw;
		}
		catch
		{
		}
	}

	private static long GetPendingDownloadSize(GameUpdateContext context, IEnumerable<KeyValuePair<string, long>> blocks)
	{
		long num = 0L;
		foreach (KeyValuePair<string, long> block in blocks)
		{
			try
			{
				FileInfo fileInfo = new FileInfo(context.GetChunkFilePath(block.Key));
				if (fileInfo.Exists && fileInfo.Length == block.Value)
				{
					continue;
				}
			}
			catch (IOException)
			{
			}
			catch (UnauthorizedAccessException)
			{
			}
			num += block.Value;
		}
		return num;
	}

	private static Dictionary<string, long> GetDownloadBlocks(List<SophonPatchAsset> patchAssets, List<GameUpdateAssetOperation> operations)
	{
		if (patchAssets.Count <= 0)
		{
			return operations.SelectMany((GameUpdateAssetOperation operation) => operation.Chunks).GroupBy<SophonChunk, string>((SophonChunk chunk) => chunk.AssetChunk.ChunkName, StringComparer.Ordinal).ToDictionary<IGrouping<string, SophonChunk>, string, long>((IGrouping<string, SophonChunk> group) => group.Key, (IGrouping<string, SophonChunk> group) => group.First().AssetChunk.ChunkSize, StringComparer.Ordinal);
		}
		return patchAssets.GroupBy<SophonPatchAsset, string>((SophonPatchAsset asset) => asset.PatchInfo.Id, StringComparer.Ordinal).ToDictionary<IGrouping<string, SophonPatchAsset>, string, long>((IGrouping<string, SophonPatchAsset> group) => group.Key, (IGrouping<string, SophonPatchAsset> group) => group.First().PatchInfo.PatchFileSize, StringComparer.Ordinal);
	}

	private static string GetTemporaryAssetPath(string assetPath)
	{
		return $"{assetPath}.{Guid.NewGuid():N}.tmp";
	}

	private static async Task<bool> CommitAssetAsync(GameUpdateContext context, string tempPath, string targetPath, long expectedSize, string expectedHash)
	{
		context.Token.ThrowIfCancellationRequested();
		bool flag = new FileInfo(tempPath).Length != expectedSize;
		if (!flag)
		{
			flag = !expectedHash.Equals(await HashUtility.Md5FileAsync(tempPath, context.Token).ConfigureAwait(continueOnCapturedContext: false), StringComparison.OrdinalIgnoreCase);
		}
		if (flag)
		{
			return false;
		}
		context.Token.ThrowIfCancellationRequested();
		File.Move(tempPath, targetPath, overwrite: true);
		return true;
	}

	private async Task<List<GameUpdateAssetOperation>> BuildUpdateOperationsAsync(GameUpdateContext context, string localVersion, SophonManifestProto targetManifest, SophonBranchInfo targetInfo)
	{
		SophonManifestProto localManifest;
		try
		{
			SophonBranchInfo info = await _sophonBuildClient.GetBranchInfoByTagAsync(context.Scheme, localVersion, context.Token).ConfigureAwait(continueOnCapturedContext: false);
			localManifest = await _sophonBuildClient.DownloadManifestAsync(info, context.Token).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (OperationCanceledException)
		{
			throw;
		}
		catch (Exception ex2)
		{
			context.Log(string.Format("GameUpdate_LocalManifestUnavailable".GetLocalized(), ex2.Message));
			return (await VerifyAssetsAsync(context, targetManifest).ConfigureAwait(continueOnCapturedContext: false)).Select((AssetProperty asset) => GameUpdateAssetOperation.Add(targetInfo.ChunkPrefix, targetInfo.ChunkSuffix, asset)).ToList();
		}
		return BuildDiffOperations(localManifest, targetManifest, targetInfo.ChunkPrefix, targetInfo.ChunkSuffix);
	}

	private static void WriteGameVersion(string gameDir, string tag)
	{
		string path = Path.Combine(gameDir, "config.ini");
		if (File.Exists(path))
		{
			new IniFile(path).UpdateMultiple(new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase) { ["General"] = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) { ["game_version"] = tag } });
		}
	}

	private static async Task WritePredownloadStatusAsync(GameUpdateContext context, PredownloadStatus status, CancellationToken token)
	{
		using FileStream stream = File.Create(context.PredownloadStatusFilePath);
		await JsonSerializer.SerializeAsync((Stream)stream, status, (JsonSerializerOptions?)null, token).ConfigureAwait(continueOnCapturedContext: false);
	}

	private static void CleanupChunks(GameUpdateContext context)
	{
		try
		{
			if (Directory.Exists(context.ChunksDir))
			{
				Directory.Delete(context.ChunksDir, recursive: true);
			}
		}
		catch (Exception ex)
		{
			context.Log(string.Format("GameServer_ChunkCleanupFailed".GetLocalized(), ex.Message));
		}
	}

	private static void TryDeleteFile(string path)
	{
		try
		{
			if (File.Exists(path))
			{
				CutsceneProtectionService.UnlockFile(path, deleteFile: true);
			}
		}
		catch
		{
		}
	}

	private static string ToSizeString(long bytes)
	{
		if (bytes < 1073741824)
		{
			if (bytes < 1048576)
			{
				return $"{(double)bytes / 1024.0:F1} KB";
			}
			return $"{(double)bytes / 1048576.0:F1} MB";
		}
		return $"{(double)bytes / 1073741824.0:F1} GB";
	}

	private async Task<SophonDecodedPatchBuild?> TryDecodePatchBuildAsync(GameServerScheme scheme, SophonBranchPayload payload, string localVersion, CancellationToken token)
	{
		if (!payload.DiffTags.Contains<string>(localVersion, StringComparer.Ordinal))
		{
			return null;
		}
		SophonPatchBuildResponse response;
		try
		{
			response = await _sophonBuildClient.GetPatchBuildAsync(scheme, payload, token).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (OperationCanceledException)
		{
			throw;
		}
		catch
		{
			return null;
		}
		if (response == null || response.Manifests.Count == 0)
		{
			return null;
		}
		if (!string.Equals(response.Tag, payload.Tag, StringComparison.Ordinal))
		{
			return null;
		}
		List<SophonDecodedPatchManifest> manifests = new List<SophonDecodedPatchManifest>();
		long downloadTotalBytes = 0L;
		long downloadFileCount = 0L;
		long uncompressedTotalBytes = 0L;
		long installFileCount = 0L;
		foreach (SophonPatchManifestInfo item in response.Manifests)
		{
			if (string.Equals(item.MatchingField, "game", StringComparison.OrdinalIgnoreCase))
			{
				if (item.DiffDownload == null || item.ManifestDownload == null || !item.Stats.TryGetValue(localVersion, out SophonPatchStats stats))
				{
					return null;
				}
				string manifestUrl = item.ManifestDownload.UrlPrefix + "/" + item.Manifest.Id + (item.ManifestDownload.UrlSuffix ?? string.Empty);
				try
				{
					PatchManifest data = await _sophonBuildClient.DownloadPatchManifestAsync(manifestUrl, item.Manifest.Checksum, token).ConfigureAwait(continueOnCapturedContext: false);
					downloadTotalBytes += stats.CompressedSize;
					downloadFileCount += stats.ChunkCount;
					uncompressedTotalBytes += stats.UncompressedSize;
					installFileCount += stats.FileCount;
					manifests.Add(new SophonDecodedPatchManifest(localVersion, response.Tag, item.DiffDownload.UrlPrefix, item.DiffDownload.UrlSuffix ?? string.Empty, data));
				}
				catch (OperationCanceledException)
				{
					throw;
				}
				catch
				{
					return null;
				}
				stats = null;
			}
		}
		if (manifests.Count == 0)
		{
			return null;
		}
		return new SophonDecodedPatchBuild(localVersion, response.Tag, downloadTotalBytes, downloadFileCount, uncompressedTotalBytes, installFileCount, manifests);
	}

	private static List<SophonPatchAsset> EnumeratePatchAssets(SophonDecodedPatchBuild patchBuild)
	{
		List<SophonPatchAsset> list = new List<SophonPatchAsset>();
		foreach (SophonDecodedPatchManifest manifest in patchBuild.Manifests)
		{
			foreach (PatchFileData fileData in manifest.Data.FileDatas)
			{
				PatchInfo patchInfo = fileData.PatchesEntries.FirstOrDefault((PatchEntry patchEntry) => string.Equals(patchEntry.Key, manifest.OriginalTag, StringComparison.Ordinal))?.PatchInfo;
				if (patchInfo != null)
				{
					list.Add(new SophonPatchAsset(manifest.UrlPrefix, manifest.UrlSuffix, fileData, patchInfo));
				}
			}
		}
		return list;
	}

	private async Task PredownloadPatchesAsync(GameUpdateContext context, List<SophonPatchAsset> assets, ChunkCacheScan? scan = null)
	{
		Dictionary<string, SophonPatchAsset> distinct = new Dictionary<string, SophonPatchAsset>(StringComparer.Ordinal);
		foreach (SophonPatchAsset asset in assets)
		{
			distinct.TryAdd(asset.PatchInfo.Id, asset);
		}
		if (distinct.Count == 0)
		{
			return;
		}
		Dictionary<string, long> blocks = new Dictionary<string, long>(StringComparer.Ordinal);
		foreach (KeyValuePair<string, SophonPatchAsset> item in distinct)
		{
			blocks[item.Key] = item.Value.PatchInfo.PatchFileSize;
		}
		string stage = "GameServer_StageDownloadChunks".GetLocalized();
		ChunkCacheScan chunkCacheScan = scan;
		if ((object)chunkCacheScan == null)
		{
			chunkCacheScan = await ScanChunkCacheAsync(context, blocks).ConfigureAwait(continueOnCapturedContext: false);
		}
		ChunkCacheScan cacheScan = chunkCacheScan;
		context.Progress.Report(new GameServerConversionProgress(stage, blocks.Count, cacheScan.CachedNames.Count, cacheScan.TotalBytes, cacheScan.CachedBytes, null, cacheScan.PendingNames));
		long doneChunks = cacheScan.CachedNames.Count;
		long doneBytes = cacheScan.CachedBytes;
		foreach (string name in cacheScan.PendingNames)
		{
			context.Token.ThrowIfCancellationRequested();
			await DownloadPatchAsync(context, distinct[name]).ConfigureAwait(continueOnCapturedContext: false);
			long num = Interlocked.Increment(ref doneChunks);
			doneBytes += blocks[name];
			context.Progress.Report(new GameServerConversionProgress(stage, blocks.Count, (int)num, cacheScan.TotalBytes, doneBytes, name));
		}
	}

	private async Task DownloadPatchAsync(GameUpdateContext context, SophonPatchAsset asset)
	{
		if (!context.ValidatedChunks.ContainsKey(asset.PatchInfo.Id))
		{
			await _chunkDownloader.DownloadBlobAsync(asset.PatchInfo.Id, asset.PatchInfo.PatchFileSize, asset.PatchDownloadUrl, context.ChunksDir, context.ChunkLocks, context.Token, (context.DownloadMonitor == null) ? null : new Action<long>(context.DownloadMonitor.AddBytes)).ConfigureAwait(continueOnCapturedContext: false);
			context.ValidatedChunks.TryAdd(asset.PatchInfo.Id, 0);
		}
	}

	private async Task InstallOrPatchAssetsAsync(GameUpdateContext context, List<SophonPatchAsset> assets)
	{
		if (assets.Count == 0)
		{
			return;
		}
		string localized = "GameUpdate_StageApplyPatches".GetLocalized();
		long totalBytes = assets.Sum((SophonPatchAsset sophonPatchAsset) => sophonPatchAsset.FileData.FileSize);
		context.Progress.Report(GameServerConversionProgress.Reset(localized, assets.Count, totalBytes));
		long doneBytes = 0L;
		for (int i = 0; i < assets.Count; i++)
		{
			context.Token.ThrowIfCancellationRequested();
			SophonPatchAsset asset = assets[i];
			if (await InstallOrPatchAssetAsync(context, asset).ConfigureAwait(continueOnCapturedContext: false))
			{
				doneBytes += asset.FileData.FileSize;
			}
			else
			{
				context.Log(string.Format("GameUpdate_SkipAsset".GetLocalized(), asset.FileData.FileName));
			}
			context.Progress.Report(new GameServerConversionProgress(string.Format("GameUpdate_MergingFile".GetLocalized(), i + 1, assets.Count, asset.FileData.FileName), assets.Count, i + 1, totalBytes, doneBytes, null));
		}
	}

	private async Task<bool> InstallOrPatchAssetAsync(GameUpdateContext context, SophonPatchAsset asset)
	{
		PatchFileData fileData = asset.FileData;
		PatchInfo patchInfo = asset.PatchInfo;
		string assetPath = context.GetGameFilePath(fileData.FileName);
		bool flag = File.Exists(assetPath) && new FileInfo(assetPath).Length == fileData.FileSize;
		if (flag)
		{
			string fileHash = fileData.FileHash;
			flag = fileHash.Equals(await HashUtility.Md5FileAsync(assetPath, context.Token).ConfigureAwait(continueOnCapturedContext: false), StringComparison.OrdinalIgnoreCase);
		}
		if (flag)
		{
			return true;
		}
		string directoryName = Path.GetDirectoryName(assetPath);
		if (directoryName == null)
		{
			return false;
		}
		Directory.CreateDirectory(directoryName);
		string tempPath = GetTemporaryAssetPath(assetPath);
		try
		{
			string fileHash = null;
			if (!string.IsNullOrEmpty(patchInfo.OriginalFileName))
			{
				fileHash = context.GetGameFilePath(patchInfo.OriginalFileName);
				flag = !File.Exists(fileHash) || new FileInfo(fileHash).Length != patchInfo.OriginalFileSize;
				if (!flag)
				{
					string originalFileHash = patchInfo.OriginalFileHash;
					flag = !originalFileHash.Equals(await HashUtility.Md5FileAsync(fileHash, context.Token).ConfigureAwait(continueOnCapturedContext: false), StringComparison.OrdinalIgnoreCase);
				}
				if (flag)
				{
					return false;
				}
			}
			await DownloadPatchAsync(context, asset).ConfigureAwait(continueOnCapturedContext: false);
			string chunkFilePath = context.GetChunkFilePath(patchInfo.Id);
			using (FileStream patchStream = new FileStream(chunkFilePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite, 81920, FileOptions.RandomAccess))
			{
				if (patchInfo.PatchStartOffset < 0 || patchInfo.PatchLength < 0 || patchInfo.PatchStartOffset > patchStream.Length || patchInfo.PatchLength > patchStream.Length - patchInfo.PatchStartOffset)
				{
					return false;
				}
				if (fileHash == null)
				{
					using FileStream target = new FileStream(tempPath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
					await CopyRangeAsync(patchStream, patchInfo.PatchStartOffset, patchInfo.PatchLength, target, context.Token).ConfigureAwait(continueOnCapturedContext: false);
				}
				else
				{
					using FileStream source = new FileStream(fileHash, FileMode.Open, FileAccess.Read, FileShare.Read);
					using Stream diff = FufuPatch.CreateSubStream(patchStream, patchInfo.PatchStartOffset, patchInfo.PatchLength);
					using FileStream target2 = new FileStream(tempPath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
					if (!FufuPatch.MergeZstd(source, diff, target2))
					{
						return false;
					}
				}
			}
			return await CommitAssetAsync(context, tempPath, assetPath, fileData.FileSize, fileData.FileHash).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (OperationCanceledException)
		{
			throw;
		}
		catch (Exception ex2) when (((ex2 is IOException || ex2 is UnauthorizedAccessException || ex2 is InvalidOperationException || ex2 is ZstdException) ? 1 : 0) != 0)
		{
			context.Log(fileData.FileName + ": " + ex2.Message);
			return false;
		}
		finally
		{
			TryDeleteFile(tempPath);
		}
	}

	private static void DeletePatchDeprecatedFiles(GameUpdateContext context, SophonDecodedPatchBuild patchBuild)
	{
		foreach (SophonDecodedPatchManifest manifest in patchBuild.Manifests)
		{
			PatchDeleteFilesEntry patchDeleteFilesEntry = manifest.Data.DeleteFilesEntries.FirstOrDefault((PatchDeleteFilesEntry item) => string.Equals(item.Key, manifest.OriginalTag, StringComparison.Ordinal));
			if (patchDeleteFilesEntry?.DeleteFiles == null)
			{
				continue;
			}
			foreach (PatchFileInfo info in patchDeleteFilesEntry.DeleteFiles.Infos)
			{
				context.Token.ThrowIfCancellationRequested();
				string gameFilePath = context.GetGameFilePath(info.Name);
				if (File.Exists(gameFilePath))
				{
					TryDeleteFile(gameFilePath);
				}
			}
		}
	}

	private static async Task CopyRangeAsync(FileStream source, long offset, long length, FileStream target, CancellationToken token)
	{
		byte[] buffer = new byte[81920];
		source.Seek(offset, SeekOrigin.Begin);
		while (length > 0)
		{
			int length2 = (int)Math.Min(length, buffer.Length);
			int read = await source.ReadAsync(buffer.AsMemory(0, length2), token).ConfigureAwait(continueOnCapturedContext: false);
			if (read <= 0)
			{
				throw new EndOfStreamException("GameUpdate_IncompletePatchData".GetLocalized());
			}
			await target.WriteAsync(buffer.AsMemory(0, read), token).ConfigureAwait(continueOnCapturedContext: false);
			length -= read;
		}
	}

	private async Task<List<AssetProperty>> VerifyAssetsAsync(GameUpdateContext context, SophonManifestProto manifest)
	{
		ConcurrentBag<AssetProperty> brokenAssets = new ConcurrentBag<AssetProperty>();
		int totalAssets = manifest.Assets.Count;
		int doneAssets = 0;
		int skippedSlimmed = 0;
		await Parallel.ForEachAsync(manifest.Assets, context.ParallelOptions, async delegate(AssetProperty asset, CancellationToken token)
		{
			token.ThrowIfCancellationRequested();
			string gameFilePath = context.GetGameFilePath(asset.AssetName);
			if (IsSlimmableAssetPath(asset.AssetName) && CutsceneProtectionService.IsStubbedAndLocked(gameFilePath))
			{
				Interlocked.Increment(ref skippedSlimmed);
				int num = Interlocked.Increment(ref doneAssets);
				if (num % 100 == 0 || num == totalAssets)
				{
					context.Progress.Report(new GameServerConversionProgress(string.Format("GameServer_VerifyProgress".GetLocalized(), num, totalAssets), totalAssets, num, 0L, 0L, null));
				}
			}
			else
			{
				bool flag2;
				try
				{
					FileInfo fileInfo = new FileInfo(gameFilePath);
					bool flag = !fileInfo.Exists || fileInfo.Length != asset.AssetSize;
					if (!flag)
					{
						string assetHashMd = asset.AssetHashMd5;
						flag = !assetHashMd.Equals(await HashUtility.Md5FileAsync(gameFilePath, token).ConfigureAwait(continueOnCapturedContext: false), StringComparison.OrdinalIgnoreCase);
					}
					flag2 = flag;
				}
				catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
				{
					flag2 = true;
				}
				if (flag2)
				{
					brokenAssets.Add(asset);
				}
				int num2 = Interlocked.Increment(ref doneAssets);
				if (num2 % 100 == 0 || num2 == totalAssets)
				{
					context.Progress.Report(new GameServerConversionProgress(string.Format("GameServer_VerifyProgress".GetLocalized(), num2, totalAssets), totalAssets, num2, 0L, 0L, null));
				}
			}
		}).ConfigureAwait(continueOnCapturedContext: false);
		if (skippedSlimmed > 0)
		{
			context.Log(string.Format("Cutscene_VerifySkippedSlimmed".GetLocalized(), skippedSlimmed));
		}
		return brokenAssets.ToList();
	}

	private static bool IsSlimmableAssetPath(string assetName)
	{
		string text = assetName.Replace('\\', '/');
		if (!text.Contains("/StreamingAssets/VideoAssets/StandaloneWindows64/", StringComparison.OrdinalIgnoreCase))
		{
			return text.Contains("/StreamingAssets/AudioAssets/", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}
}
