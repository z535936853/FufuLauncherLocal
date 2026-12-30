using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Helpers;
using FufuLauncher.Models.GameServer;
using FufuLauncher.Protobuf;
using Microsoft.Win32.SafeHandles;
using ZstdSharp;

namespace FufuLauncher.Services.GameServer;

public sealed class GameServerConverter
{
	private sealed class DownloadCounters
	{
		public long DoneChunks;

		public long DoneBytes;
	}

	private readonly SophonBuildClient _sophonBuildClient;

	private readonly ChunkDownloader _chunkDownloader;

	private readonly GameServerConfigurationService _configurationService;

	private readonly GameChannelSdkService _gameChannelSdkService;

	public GameServerConverter(SophonBuildClient sophonBuildClient, ChunkDownloader chunkDownloader, GameServerConfigurationService configurationService, GameChannelSdkService gameChannelSdkService)
	{
		_sophonBuildClient = sophonBuildClient;
		_chunkDownloader = chunkDownloader;
		_configurationService = configurationService;
		_gameChannelSdkService = gameChannelSdkService;
	}

	public async Task ConvertAsync(string gameDir, GameServerScheme currentScheme, GameServerScheme targetScheme, IProgress<GameServerConversionProgress> progress, Action<string> log, CancellationToken token = default(CancellationToken), GameServerDownloadMonitor? downloadMonitor = null)
	{
		ArgumentNullException.ThrowIfNull(currentScheme, "currentScheme");
		ArgumentNullException.ThrowIfNull(targetScheme, "targetScheme");
		if (currentScheme.IsOversea == targetScheme.IsOversea)
		{
			await _gameChannelSdkService.SwitchSchemeAsync(gameDir, targetScheme, log, token, (downloadMonitor == null) ? null : new Action<long>(downloadMonitor.AddBytes)).ConfigureAwait(continueOnCapturedContext: false);
			return;
		}
		using (await GameServerOperation.EnterAsync(gameDir, token).ConfigureAwait(continueOnCapturedContext: false))
		{
			EnsureDirectoryPermissions(gameDir);
			GameServerConversionContext context = new GameServerConversionContext(gameDir, currentScheme, targetScheme, AppPaths.ServerCacheDir, progress, log, token, downloadMonitor);
			_configurationService.BackupConfig(gameDir, currentScheme.IsOversea);
			log("GameServer_StageFetchBranches".GetLocalized());
			SophonBranchInfo currentInfo = await _sophonBuildClient.GetBranchInfoAsync(currentScheme, isPreDownload: false, token).ConfigureAwait(continueOnCapturedContext: false);
			SophonBranchInfo targetInfo = await _sophonBuildClient.GetBranchInfoAsync(targetScheme, isPreDownload: false, token).ConfigureAwait(continueOnCapturedContext: false);
			log("GameServer_StageDecodeManifests".GetLocalized());
			SophonManifestProto currentManifest = await _sophonBuildClient.DownloadManifestAsync(currentInfo, token).ConfigureAwait(continueOnCapturedContext: false);
			SophonManifestProto targetManifest = await _sophonBuildClient.DownloadManifestAsync(targetInfo, token).ConfigureAwait(continueOnCapturedContext: false);
			log("GameServer_StageDiff".GetLocalized());
			List<GameServerAssetOperation> operations = BuildDiffOperations(currentManifest, targetManifest, targetInfo.ChunkPrefix, targetInfo.ChunkSuffix, gameDir);
			log("GameServer_StageDownloadChunks".GetLocalized());
			await PrepareCacheFilesAsync(context, operations).ConfigureAwait(continueOnCapturedContext: false);
			log("GameServer_StageReplace".GetLocalized());
			await ReplaceGameResourceAsync(context, operations, targetScheme).ConfigureAwait(continueOnCapturedContext: false);
			log("GameServer_StageCleanup".GetLocalized());
			CleanupChunksFolder(context);
		}
	}

	public async Task VerifyAndRepairAsync(string gameDir, GameServerScheme currentScheme, IProgress<GameServerConversionProgress> progress, Action<string> log, CancellationToken token = default(CancellationToken), GameServerDownloadMonitor? downloadMonitor = null)
	{
		ArgumentNullException.ThrowIfNull(currentScheme, "currentScheme");
		using (await GameServerOperation.EnterAsync(gameDir, token).ConfigureAwait(continueOnCapturedContext: false))
		{
			EnsureDirectoryPermissions(gameDir);
			GameServerConversionContext context = new GameServerConversionContext(gameDir, currentScheme, currentScheme, AppPaths.ServerCacheDir, progress, log, token, downloadMonitor);
			log("GameServer_StageFetchBranches".GetLocalized());
			SophonBranchInfo branchInfo = await _sophonBuildClient.GetBranchInfoAsync(currentScheme, isPreDownload: false, token).ConfigureAwait(continueOnCapturedContext: false);
			log("GameServer_StageDecodeManifests".GetLocalized());
			SophonManifestProto manifest = await _sophonBuildClient.DownloadManifestAsync(branchInfo, token).ConfigureAwait(continueOnCapturedContext: false);
			await _gameChannelSdkService.VerifyAndRepairChannelSdkAsync(context.GameDir, currentScheme, context.Log, context.Token, (context.DownloadMonitor == null) ? null : new Action<long>(context.DownloadMonitor.AddBytes)).ConfigureAwait(continueOnCapturedContext: false);
			log("GameServer_StageVerify".GetLocalized());
			List<AssetProperty> list = await VerifyAssetsAsync(context, manifest).ConfigureAwait(continueOnCapturedContext: false);
			if (list.Count == 0)
			{
				log("GameServer_VerifyOk".GetLocalized());
				return;
			}
			log(string.Format("GameServer_RepairFound".GetLocalized(), list.Count));
			List<GameServerAssetOperation> operations = list.Select((AssetProperty asset) => GameServerAssetOperation.Add(branchInfo.ChunkPrefix, branchInfo.ChunkSuffix, asset)).ToList();
			await PrepareCacheFilesAsync(context, operations).ConfigureAwait(continueOnCapturedContext: false);
			log("GameServer_StageReplace".GetLocalized());
			MovePreparedFilesToGame(context, operations);
			log("GameServer_RepairDone".GetLocalized());
			log("GameServer_StageCleanup".GetLocalized());
			CleanupChunksFolder(context);
		}
	}

	private static List<GameServerAssetOperation> BuildDiffOperations(SophonManifestProto currentManifest, SophonManifestProto targetManifest, string urlPrefix, string urlSuffix, string gameDir)
	{
		List<GameServerAssetOperation> list = new List<GameServerAssetOperation>();
		Dictionary<string, AssetProperty> dictionary = currentManifest.Assets.ToDictionary<AssetProperty, string>((AssetProperty asset) => NormalizeAssetName(asset.AssetName), StringComparer.OrdinalIgnoreCase);
		foreach (AssetProperty asset in targetManifest.Assets)
		{
			string key = NormalizeAssetName(asset.AssetName);
			if (!dictionary.TryGetValue(key, out var value))
			{
				list.Add(GameServerAssetOperation.Add(urlPrefix, urlSuffix, asset));
				continue;
			}
			bool flag = File.Exists(Path.Combine(gameDir, value.AssetName));
			if (!((value.AssetHashMd5 ?? string.Empty).Equals(asset.AssetHashMd5 ?? string.Empty, StringComparison.OrdinalIgnoreCase) && flag))
			{
				if (flag)
				{
					List<SophonChunk> diffChunks = BuildDiffChunks(value, asset, urlPrefix, urlSuffix);
					list.Add(GameServerAssetOperation.ModifyOrReplace(urlPrefix, urlSuffix, value, asset, diffChunks));
				}
				else
				{
					list.Add(GameServerAssetOperation.Add(urlPrefix, urlSuffix, asset));
				}
			}
		}
		HashSet<string> hashSet = targetManifest.Assets.Select((AssetProperty asset) => NormalizeAssetName(asset.AssetName)).ToHashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (AssetProperty asset2 in currentManifest.Assets)
		{
			if (!hashSet.Contains(NormalizeAssetName(asset2.AssetName)))
			{
				list.Add(GameServerAssetOperation.Backup(asset2));
			}
		}
		return list;
	}

	private static List<SophonChunk> BuildDiffChunks(AssetProperty currentAsset, AssetProperty targetAsset, string urlPrefix, string urlSuffix)
	{
		return (from chunk in targetAsset.AssetChunks
			where currentAsset.AssetChunks.FirstOrDefault((AssetChunk candidate) => (candidate.ChunkDecompressedHashMd5 ?? string.Empty).Equals(chunk.ChunkDecompressedHashMd5 ?? string.Empty, StringComparison.OrdinalIgnoreCase)) == null
			select new SophonChunk(urlPrefix, urlSuffix, chunk)).ToList();
	}

	private static string NormalizeAssetName(string? assetName)
	{
		string text = assetName ?? string.Empty;
		int num = text.IndexOf('/');
		if (num < 0)
		{
			return text;
		}
		return text.Substring(num + 1);
	}

	private static void InitializeDuplicatedChunkNames(GameServerConversionContext context, IEnumerable<GameServerAssetOperation> operations)
	{
		foreach (string item in from chunk in operations.SelectMany((GameServerAssetOperation operation) => operation.Chunks)
			select chunk.AssetChunk.ChunkName into name
			group name by name into @group
			where @group.Skip(1).Any()
			select @group.Key)
		{
			context.DuplicatedChunkNames.TryAdd(item, 0);
		}
	}

	private async Task PrepareCacheFilesAsync(GameServerConversionContext context, List<GameServerAssetOperation> operations)
	{
		List<GameServerAssetOperation> list = operations.Where(delegate(GameServerAssetOperation gameServerAssetOperation)
		{
			GameServerAssetOperationKind kind = gameServerAssetOperation.Kind;
			return (uint)kind <= 1u;
		}).ToList();
		if (list.Count == 0)
		{
			return;
		}
		InitializeDuplicatedChunkNames(context, list);
		Directory.CreateDirectory(context.ChunksFolder);
		List<(GameServerAssetOperation Operation, List<SophonChunk> Chunks)> pending = new List<(GameServerAssetOperation, List<SophonChunk>)>();
		foreach (GameServerAssetOperation operation in list)
		{
			context.Token.ThrowIfCancellationRequested();
			AssetProperty newAsset = operation.NewAsset;
			string cacheFile = context.GetTargetFilePath(newAsset.AssetName);
			if (File.Exists(cacheFile) && new FileInfo(cacheFile).Length == newAsset.AssetSize)
			{
				if ((await HashUtility.Md5FileAsync(cacheFile, context.Token).ConfigureAwait(continueOnCapturedContext: false)).Equals(newAsset.AssetHashMd5 ?? string.Empty, StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}
				File.Delete(cacheFile);
			}
			string? directoryName = Path.GetDirectoryName(cacheFile);
			ArgumentNullException.ThrowIfNull(directoryName, "cacheDirectory");
			Directory.CreateDirectory(directoryName);
			pending.Add((operation, operation.Chunks.ToList()));
		}
		if (pending.Count == 0)
		{
			return;
		}
		string stage = "GameServer_StageDownloadChunks".GetLocalized();
		int totalChunks = pending.Sum<(GameServerAssetOperation, List<SophonChunk>)>(((GameServerAssetOperation Operation, List<SophonChunk> Chunks) item) => item.Chunks.Count);
		long totalBytes = pending.Sum<(GameServerAssetOperation, List<SophonChunk>)>(((GameServerAssetOperation Operation, List<SophonChunk> Chunks) item) => item.Chunks.Sum((SophonChunk chunk) => chunk.AssetChunk.ChunkSize));
		List<string> pendingChunks = (from chunk in pending.SelectMany<(GameServerAssetOperation, List<SophonChunk>), SophonChunk>(((GameServerAssetOperation Operation, List<SophonChunk> Chunks) item) => item.Chunks)
			select chunk.AssetChunk.ChunkName).Distinct<string>(StringComparer.Ordinal).ToList();
		context.Progress.Report(GameServerConversionProgress.Reset(stage, totalChunks, totalBytes, pendingChunks));
		DownloadCounters counters = new DownloadCounters();
		foreach (var (operation, chunks) in pending)
		{
			context.Token.ThrowIfCancellationRequested();
			await DownloadChunksAsync(context, chunks, counters, totalChunks, totalBytes, stage).ConfigureAwait(continueOnCapturedContext: false);
			AssetProperty newAsset = operation.NewAsset;
			string cacheFile = context.GetTargetFilePath(newAsset.AssetName);
			if (await MergeAssetAsync(context, operation).ConfigureAwait(continueOnCapturedContext: false) && File.Exists(cacheFile) && new FileInfo(cacheFile).Length == newAsset.AssetSize)
			{
				if (operation.Kind == GameServerAssetOperationKind.ModifyOrReplace && operation.DiffChunks.Count < newAsset.AssetChunks.Count && !(await HashUtility.Md5FileAsync(cacheFile, context.Token).ConfigureAwait(continueOnCapturedContext: false)).Equals(newAsset.AssetHashMd5 ?? string.Empty, StringComparison.OrdinalIgnoreCase))
				{
					context.Log(string.Format("GameServer_AssembleVerifyFailed".GetLocalized(), newAsset.AssetName));
					File.Delete(cacheFile);
				}
			}
			else
			{
				context.Log(string.Format("GameServer_SkipAssetNoCache".GetLocalized(), newAsset.AssetName));
				if (File.Exists(cacheFile))
				{
					File.Delete(cacheFile);
				}
			}
		}
	}

	private async Task DownloadChunksAsync(GameServerConversionContext context, IReadOnlyList<SophonChunk> chunks, DownloadCounters counters, int totalChunks, long totalBytes, string stage)
	{
		if (chunks.Count != 0)
		{
			Action<long> onBytesTransferred = ((context.DownloadMonitor == null) ? null : new Action<long>(context.DownloadMonitor.AddBytes));
			await Parallel.ForEachAsync(chunks, context.ParallelOptions, async delegate(SophonChunk chunk, CancellationToken token)
			{
				await _chunkDownloader.DownloadChunkAsync(chunk, context.ChunksFolder, context.ChunkLocks, token, onBytesTransferred).ConfigureAwait(continueOnCapturedContext: false);
				long num = Interlocked.Increment(ref counters.DoneChunks);
				long doneBytes = Interlocked.Add(ref counters.DoneBytes, chunk.AssetChunk.ChunkSize);
				context.Progress.Report(new GameServerConversionProgress(stage, totalChunks, (int)num, totalBytes, doneBytes, chunk.AssetChunk.ChunkName));
			}).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	private Task<bool> MergeAssetAsync(GameServerConversionContext context, GameServerAssetOperation operation)
	{
		return operation.Kind switch
		{
			GameServerAssetOperationKind.Add => MergeNewAssetAsync(context, operation.NewAsset), 
			GameServerAssetOperationKind.ModifyOrReplace => MergeDiffAssetAsync(context, operation), 
			_ => Task.FromResult(result: true), 
		};
	}

	private async Task<bool> MergeNewAssetAsync(GameServerConversionContext context, AssetProperty asset)
	{
		string targetPath = context.GetTargetFilePath(asset.AssetName);
		string? directoryName = Path.GetDirectoryName(targetPath);
		ArgumentNullException.ThrowIfNull(directoryName, "targetDirectory");
		Directory.CreateDirectory(directoryName);
		int missingChunks = 0;
		SafeFileHandle fileHandle = File.OpenHandle(targetPath, FileMode.Create, FileAccess.Write, FileShare.None, FileOptions.None, asset.AssetSize);
		try
		{
			await Parallel.ForEachAsync(asset.AssetChunks, context.ParallelOptions, async delegate(AssetChunk chunk, CancellationToken token)
			{
				string chunkPath = Path.Combine(context.ChunksFolder, chunk.ChunkName);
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
					if (!context.DuplicatedChunkNames.ContainsKey(chunk.ChunkName))
					{
						try
						{
							File.Delete(chunkPath);
						}
						catch
						{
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
			try
			{
				File.Delete(targetPath);
			}
			catch
			{
			}
			return false;
		}
		return true;
	}

	private async Task<bool> MergeDiffAssetAsync(GameServerConversionContext context, GameServerAssetOperation operation)
	{
		AssetProperty oldAsset = operation.OldAsset;
		AssetProperty newAsset = operation.NewAsset;
		string oldAssetPath = context.GetGameFilePath(oldAsset.AssetName);
		if (!File.Exists(oldAssetPath))
		{
			return false;
		}
		string targetPath = context.GetTargetFilePath(newAsset.AssetName);
		string? directoryName = Path.GetDirectoryName(targetPath);
		ArgumentNullException.ThrowIfNull(directoryName, "targetDirectory");
		Directory.CreateDirectory(directoryName);
		byte[] buffer = new byte[81920];
		using (FileStream targetFile = new FileStream(targetPath, FileMode.Create, FileAccess.Write, FileShare.None))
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
								break;
							}
							await targetFile.WriteAsync(buffer.AsMemory(0, read), context.Token).ConfigureAwait(continueOnCapturedContext: false);
							remaining -= read;
						}
					}
					continue;
				}
				string chunkPath = Path.Combine(context.ChunksFolder, chunk.ChunkName);
				if (!File.Exists(chunkPath))
				{
					try
					{
						File.Delete(targetPath);
					}
					catch
					{
					}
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
							break;
						}
						await targetFile.WriteAsync(buffer.AsMemory(0, read), context.Token).ConfigureAwait(continueOnCapturedContext: false);
						remaining -= read;
					}
				}
				if (!context.DuplicatedChunkNames.ContainsKey(chunk.ChunkName))
				{
					try
					{
						File.Delete(chunkPath);
					}
					catch
					{
					}
				}
			}
		}
		return true;
	}

	private async Task ReplaceGameResourceAsync(GameServerConversionContext context, List<GameServerAssetOperation> operations, GameServerScheme targetScheme)
	{
		List<GameServerAssetOperation> list = operations.OrderBy((GameServerAssetOperation operation) => operation.Kind switch
		{
			GameServerAssetOperationKind.Backup => 0, 
			GameServerAssetOperationKind.ModifyOrReplace => 1, 
			_ => 2, 
		}).ToList();
		string localized = "GameServer_StageReplace".GetLocalized();
		int count = list.Count;
		int num = 0;
		context.Progress.Report(GameServerConversionProgress.Reset(localized, count, 0L));
		foreach (GameServerAssetOperation item in list)
		{
			context.Token.ThrowIfCancellationRequested();
			num++;
			string text = ((item.Kind != GameServerAssetOperationKind.Backup) ? item.NewAsset?.AssetName : item.OldAsset?.AssetName);
			context.Progress.Report(new GameServerConversionProgress(string.Format("GameServer_ReplacingFile".GetLocalized(), num, count, text ?? string.Empty), count, num, 0L, 0L, null));
			var (flag, flag2) = item.Kind switch
			{
				GameServerAssetOperationKind.Backup => (true, false), 
				GameServerAssetOperationKind.ModifyOrReplace => (true, true), 
				_ => (false, true), 
			};
			if (flag)
			{
				AssetProperty oldAsset = item.OldAsset;
				if (oldAsset != null)
				{
					string gameFilePath = context.GetGameFilePath(oldAsset.AssetName);
					if (File.Exists(gameFilePath))
					{
						string backupFilePath = context.GetBackupFilePath(oldAsset.AssetName);
						string? directoryName = Path.GetDirectoryName(backupFilePath);
						ArgumentNullException.ThrowIfNull(directoryName, "backupDirectory");
						Directory.CreateDirectory(directoryName);
						File.SetAttributes(gameFilePath, FileAttributes.Normal);
						MoveFile(gameFilePath, backupFilePath);
					}
				}
			}
			if (!flag2)
			{
				continue;
			}
			AssetProperty newAsset = item.NewAsset;
			if (newAsset == null)
			{
				continue;
			}
			string targetFilePath = context.GetTargetFilePath(newAsset.AssetName);
			if (!File.Exists(targetFilePath))
			{
				context.Log(string.Format("GameServer_SkipAssetNoCache".GetLocalized(), newAsset.AssetName));
				continue;
			}
			string gameFilePath2 = context.GetGameFilePath(newAsset.AssetName);
			string? directoryName2 = Path.GetDirectoryName(gameFilePath2);
			ArgumentNullException.ThrowIfNull(directoryName2, "targetDirectory");
			Directory.CreateDirectory(directoryName2);
			if (File.Exists(gameFilePath2))
			{
				File.SetAttributes(gameFilePath2, FileAttributes.Normal);
				File.Delete(gameFilePath2);
			}
			MoveFile(targetFilePath, gameFilePath2);
		}
		if (!string.Equals(context.FromDataFolderName, context.ToDataFolderName, StringComparison.OrdinalIgnoreCase))
		{
			string text2 = Path.Combine(context.GameDir, context.FromDataFolderName);
			string text3 = Path.Combine(context.GameDir, context.ToDataFolderName);
			if (Directory.Exists(text2))
			{
				if (Directory.Exists(text3))
				{
					MergeDirectoryContents(text2, text3);
				}
				else
				{
					Directory.Move(text2, text3);
				}
			}
		}
		string text4 = Path.Combine(context.GameDir, context.CurrentScheme.IsOversea ? "GenshinImpact.exe" : "YuanShen.exe");
		string text5 = Path.Combine(context.GameDir, targetScheme.IsOversea ? "GenshinImpact.exe" : "YuanShen.exe");
		if (!string.Equals(Path.GetFileName(text4), Path.GetFileName(text5), StringComparison.OrdinalIgnoreCase) && File.Exists(text4) && !File.Exists(text5))
		{
			File.Move(text4, text5);
		}
		await _gameChannelSdkService.EnsureSdkAndDeprecatedFilesAsync(context.GameDir, targetScheme, context.Log, context.Token, (context.DownloadMonitor == null) ? null : new Action<long>(context.DownloadMonitor.AddBytes)).ConfigureAwait(continueOnCapturedContext: false);
		_configurationService.ApplyScheme(context.GameDir, targetScheme);
	}

	private static void MovePreparedFilesToGame(GameServerConversionContext context, IEnumerable<GameServerAssetOperation> operations)
	{
		foreach (GameServerAssetOperation item in operations.Where((GameServerAssetOperation operation) => operation.NewAsset != null))
		{
			AssetProperty newAsset = item.NewAsset;
			string targetFilePath = context.GetTargetFilePath(newAsset.AssetName);
			if (!File.Exists(targetFilePath))
			{
				context.Log(string.Format("GameServer_SkipAssetNoCache".GetLocalized(), newAsset.AssetName));
				continue;
			}
			string gameFilePath = context.GetGameFilePath(newAsset.AssetName);
			string? directoryName = Path.GetDirectoryName(gameFilePath);
			ArgumentNullException.ThrowIfNull(directoryName, "destinationDirectory");
			Directory.CreateDirectory(directoryName);
			if (File.Exists(gameFilePath))
			{
				File.SetAttributes(gameFilePath, FileAttributes.Normal);
				File.Delete(gameFilePath);
			}
			MoveFile(targetFilePath, gameFilePath);
		}
	}

	private async Task<List<AssetProperty>> VerifyAssetsAsync(GameServerConversionContext context, SophonManifestProto manifest)
	{
		ConcurrentBag<AssetProperty> brokenAssets = new ConcurrentBag<AssetProperty>();
		int totalAssets = manifest.Assets.Count;
		int doneAssets = 0;
		"GameServer_StageVerify".GetLocalized();
		await Parallel.ForEachAsync(manifest.Assets, context.ParallelOptions, async delegate(AssetProperty asset, CancellationToken token)
		{
			token.ThrowIfCancellationRequested();
			string gameFilePath = context.GetGameFilePath(asset.AssetName);
			bool isBroken = !File.Exists(gameFilePath);
			if (!isBroken)
			{
				try
				{
					using SafeFileHandle fileHandle = File.OpenHandle(gameFilePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite, FileOptions.RandomAccess, 0L);
					foreach (AssetChunk chunk in asset.AssetChunks)
					{
						token.ThrowIfCancellationRequested();
						byte[] buffer = new byte[checked((int)chunk.ChunkSizeDecompressed)];
						await ReadExactlyAsync(fileHandle, buffer, chunk.ChunkOnFileOffset, token).ConfigureAwait(continueOnCapturedContext: false);
						if (!HashUtility.Md5Bytes(buffer).Equals(chunk.ChunkDecompressedHashMd5 ?? string.Empty, StringComparison.OrdinalIgnoreCase))
						{
							isBroken = true;
							break;
						}
					}
				}
				catch (Exception ex) when (((ex is IOException || ex is ArgumentException || ex is OverflowException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
				{
					isBroken = true;
				}
			}
			if (isBroken)
			{
				brokenAssets.Add(asset);
			}
			int num = Interlocked.Increment(ref doneAssets);
			if (num % 100 == 0 || num == totalAssets)
			{
				context.Progress.Report(new GameServerConversionProgress(string.Format("GameServer_VerifyProgress".GetLocalized(), num, totalAssets), totalAssets, num, 0L, 0L, null));
			}
		}).ConfigureAwait(continueOnCapturedContext: false);
		return brokenAssets.ToList();
	}

	private static async Task ReadExactlyAsync(SafeFileHandle handle, Memory<byte> buffer, long offset, CancellationToken token)
	{
		int num;
		for (int total = 0; total < buffer.Length; total += num)
		{
			num = await RandomAccess.ReadAsync(handle, buffer.Slice(total), offset + total, token).ConfigureAwait(continueOnCapturedContext: false);
			if (num <= 0)
			{
				throw new EndOfStreamException("GameServer_UnexpectedEof".GetLocalized());
			}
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

	private static void MoveFile(string source, string destination, bool overwrite = true)
	{
		if (!string.Equals(Path.GetPathRoot(source), Path.GetPathRoot(destination), StringComparison.OrdinalIgnoreCase))
		{
			if (overwrite && File.Exists(destination))
			{
				File.SetAttributes(destination, FileAttributes.Normal);
				File.Delete(destination);
			}
			File.Copy(source, destination, overwrite: false);
			File.Delete(source);
		}
		else
		{
			File.Move(source, destination, overwrite);
		}
	}

	private static void MergeDirectoryContents(string sourceDir, string targetDir)
	{
		string[] files = Directory.GetFiles(sourceDir, "*", SearchOption.AllDirectories);
		foreach (string text in files)
		{
			string relativePath = Path.GetRelativePath(sourceDir, text);
			string text2 = Path.Combine(targetDir, relativePath);
			string directoryName = Path.GetDirectoryName(text2);
			if (!string.IsNullOrEmpty(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			if (File.Exists(text2))
			{
				try
				{
					File.Delete(text);
				}
				catch
				{
				}
			}
			else
			{
				File.Move(text, text2);
			}
		}
		try
		{
			Directory.Delete(sourceDir, recursive: true);
		}
		catch
		{
		}
	}

	private void CleanupChunksFolder(GameServerConversionContext context)
	{
		try
		{
			if (Directory.Exists(context.ChunksFolder))
			{
				Directory.Delete(context.ChunksFolder, recursive: true);
			}
		}
		catch (Exception ex)
		{
			context.Log(string.Format("GameServer_ChunkCleanupFailed".GetLocalized(), ex.Message));
		}
	}
}
