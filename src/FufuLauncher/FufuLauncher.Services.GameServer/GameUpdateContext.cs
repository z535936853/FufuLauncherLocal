using System;
using System.Collections.Concurrent;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using AsyncKeyedLock;
using FufuLauncher.Models.GameServer;

namespace FufuLauncher.Services.GameServer;

public sealed class GameUpdateContext
{
	public string GameDir { get; }

	public GameServerScheme Scheme { get; }

	public IProgress<GameServerConversionProgress> Progress { get; }

	public Action<string> Log { get; }

	public CancellationToken Token { get; }

	public GameServerDownloadMonitor? DownloadMonitor { get; }

	public ParallelOptions ParallelOptions { get; }

	public string ChunksDir { get; }

	public string PredownloadStatusFilePath { get; }

	public ConcurrentDictionary<string, byte> DuplicatedChunkNames { get; } = new ConcurrentDictionary<string, byte>(StringComparer.Ordinal);

	public AsyncKeyedLocker<string> ChunkLocks { get; } = new AsyncKeyedLocker<string>();

	public ConcurrentDictionary<string, byte> ValidatedChunks { get; } = new ConcurrentDictionary<string, byte>(StringComparer.Ordinal);

	public GameUpdateContext(string gameDir, GameServerScheme scheme, IProgress<GameServerConversionProgress> progress, Action<string> log, CancellationToken token, GameServerDownloadMonitor? downloadMonitor = null, string? chunksDirectory = null)
	{
		GameDir = gameDir;
		Scheme = scheme;
		Progress = progress;
		Log = log;
		Token = token;
		DownloadMonitor = downloadMonitor;
		ParallelOptions = new ParallelOptions
		{
			MaxDegreeOfParallelism = Math.Max(2, Environment.ProcessorCount),
			CancellationToken = token
		};
		ChunksDir = chunksDirectory ?? Path.Combine(gameDir, "chunks");
		PredownloadStatusFilePath = Path.Combine(ChunksDir, "predownload_status.json");
	}

	public string GetGameFilePath(string assetName)
	{
		return Path.Combine(GameDir, assetName);
	}

	public string GetChunkFilePath(string name)
	{
		return Path.Combine(ChunksDir, name);
	}
}
