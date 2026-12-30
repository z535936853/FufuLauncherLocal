using System;
using System.Collections.Concurrent;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using AsyncKeyedLock;
using FufuLauncher.Models.GameServer;

namespace FufuLauncher.Services.GameServer;

public sealed class GameServerConversionContext
{
	public string GameDir { get; }

	public GameServerScheme CurrentScheme { get; }

	public GameServerScheme TargetScheme { get; }

	public IProgress<GameServerConversionProgress> Progress { get; }

	public Action<string> Log { get; }

	public CancellationToken Token { get; }

	public GameServerDownloadMonitor? DownloadMonitor { get; }

	public ParallelOptions ParallelOptions { get; }

	public string ChunksFolder { get; }

	public string BackupFolder { get; }

	public string TargetFolder { get; }

	public string FromDataFolderName { get; }

	public string ToDataFolderName { get; }

	public ConcurrentDictionary<string, byte> DuplicatedChunkNames { get; } = new ConcurrentDictionary<string, byte>(StringComparer.Ordinal);

	public AsyncKeyedLocker<string> ChunkLocks { get; } = new AsyncKeyedLocker<string>();

	public GameServerConversionContext(string gameDir, GameServerScheme currentScheme, GameServerScheme targetScheme, string serverCacheDir, IProgress<GameServerConversionProgress> progress, Action<string> log, CancellationToken token, GameServerDownloadMonitor? downloadMonitor = null)
	{
		GameDir = gameDir;
		CurrentScheme = currentScheme;
		TargetScheme = targetScheme;
		Progress = progress;
		Log = log;
		Token = token;
		DownloadMonitor = downloadMonitor;
		ParallelOptions = new ParallelOptions
		{
			MaxDegreeOfParallelism = Math.Max(2, Environment.ProcessorCount),
			CancellationToken = token
		};
		ChunksFolder = Path.Combine(serverCacheDir, "Chunks");
		string text = Path.Combine(serverCacheDir, "Oversea");
		string text2 = Path.Combine(serverCacheDir, "Chinese");
		if (!targetScheme.IsOversea)
		{
			string text3 = text;
			string text4 = text2;
			BackupFolder = text3;
			TargetFolder = text4;
		}
		else
		{
			string text4 = text2;
			string text3 = text;
			BackupFolder = text4;
			TargetFolder = text3;
		}
		if (!targetScheme.IsOversea)
		{
			FromDataFolderName = "GenshinImpact_Data";
			ToDataFolderName = "YuanShen_Data";
		}
		else
		{
			FromDataFolderName = "YuanShen_Data";
			ToDataFolderName = "GenshinImpact_Data";
		}
	}

	public string GetGameFilePath(string assetName)
	{
		return Path.Combine(GameDir, assetName);
	}

	public string GetBackupFilePath(string assetName)
	{
		return Path.Combine(BackupFolder, assetName);
	}

	public string GetTargetFilePath(string assetName)
	{
		return Path.Combine(TargetFolder, assetName);
	}
}
