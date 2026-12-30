using System.Collections.Generic;

namespace FufuLauncher.Models.GameServer;

public readonly record struct GameServerConversionProgress(string Stage, int TotalChunks, int DoneChunks, long TotalBytes, long DoneBytes, string? ChunkName, IReadOnlyList<string>? PendingChunks = null)
{
	public double Percent
	{
		get
		{
			if (TotalChunks <= 0)
			{
				return 0.0;
			}
			return (double)DoneChunks * 100.0 / (double)TotalChunks;
		}
	}

	public static GameServerConversionProgress Status(string stage)
	{
		return new GameServerConversionProgress(stage, 0, 0, 0L, 0L, null);
	}

	public static GameServerConversionProgress Reset(string stage, int totalChunks, long totalBytes, IReadOnlyList<string>? pendingChunks = null)
	{
		return new GameServerConversionProgress(stage, totalChunks, 0, totalBytes, 0L, null, pendingChunks);
	}
}
