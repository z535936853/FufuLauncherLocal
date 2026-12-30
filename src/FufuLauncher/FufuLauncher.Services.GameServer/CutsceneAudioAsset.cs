using System.Collections.Generic;
using System.IO;
using System.Linq;
using FufuLauncher.Models.GameServer;
using FufuLauncher.Protobuf;

namespace FufuLauncher.Services.GameServer;

internal sealed record CutsceneAudioAsset(AssetProperty Asset, SophonBranchInfo Source, string LanguageFolder, string LanguageKey, string RelativePath, IReadOnlyList<string> LinkedVideoNames, IReadOnlyList<CutsceneChapter> LinkedChapters, bool IsQuestVoice, CutsceneRemovalProtection RemovalProtection, long LocalBytes, long PersistentBytes, CutsceneLocalState LocalState)
{
	public bool CanRemove => RemovalProtection == CutsceneRemovalProtection.None;

	public bool IsSharedAcrossChapters => LinkedChapters.Count > 1;

	public string Name => Path.GetFileName(Asset.AssetName);

	public bool IsInstalled
	{
		get
		{
			if (LocalBytes != Asset.AssetSize)
			{
				return PersistentBytes == Asset.AssetSize;
			}
			return true;
		}
	}

	public bool IsStubbedLocked
	{
		get
		{
			if (!IsInstalled)
			{
				return LocalState == CutsceneLocalState.StubbedLocked;
			}
			return false;
		}
	}

	public long DiskBytes => LocalBytes + PersistentBytes;

	public long DownloadBytes => Asset.AssetChunks.Sum((AssetChunk chunk) => chunk.ChunkSize);
}
