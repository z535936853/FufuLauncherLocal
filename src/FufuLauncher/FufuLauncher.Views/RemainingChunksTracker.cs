using System.Collections.ObjectModel;
using FufuLauncher.Models.GameServer;

namespace FufuLauncher.Views;

public sealed class RemainingChunksTracker
{
	public ObservableCollection<string> Chunks { get; } = new ObservableCollection<string>();

	public void Reset()
	{
		Chunks.Clear();
	}

	public void Update(GameServerConversionProgress progress)
	{
		if (progress.PendingChunks != null)
		{
			Chunks.Clear();
			{
				foreach (string pendingChunk in progress.PendingChunks)
				{
					Chunks.Add(pendingChunk);
				}
				return;
			}
		}
		if (progress.ChunkName != null)
		{
			Chunks.Remove(progress.ChunkName);
		}
	}
}
