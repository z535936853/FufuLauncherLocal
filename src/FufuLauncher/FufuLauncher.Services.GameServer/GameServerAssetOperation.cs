using System;
using System.Collections.Generic;
using System.Linq;
using FufuLauncher.Models.GameServer;
using FufuLauncher.Protobuf;

namespace FufuLauncher.Services.GameServer;

public sealed class GameServerAssetOperation
{
	public GameServerAssetOperationKind Kind { get; }

	public string UrlPrefix { get; }

	public string UrlSuffix { get; }

	public AssetProperty? OldAsset { get; }

	public AssetProperty? NewAsset { get; }

	public List<SophonChunk> DiffChunks { get; }

	public IEnumerable<SophonChunk> Chunks => Kind switch
	{
		GameServerAssetOperationKind.Add => NewAsset.AssetChunks.Select((AssetChunk chunk) => new SophonChunk(UrlPrefix, UrlSuffix, chunk)), 
		GameServerAssetOperationKind.ModifyOrReplace => DiffChunks, 
		_ => Array.Empty<SophonChunk>(), 
	};

	private GameServerAssetOperation(GameServerAssetOperationKind kind, string urlPrefix, string urlSuffix, AssetProperty? oldAsset, AssetProperty? newAsset, List<SophonChunk>? diffChunks)
	{
		Kind = kind;
		UrlPrefix = urlPrefix;
		UrlSuffix = urlSuffix;
		OldAsset = oldAsset;
		NewAsset = newAsset;
		DiffChunks = diffChunks ?? new List<SophonChunk>();
	}

	public static GameServerAssetOperation Add(string urlPrefix, string urlSuffix, AssetProperty newAsset)
	{
		return new GameServerAssetOperation(GameServerAssetOperationKind.Add, urlPrefix, urlSuffix, null, newAsset, null);
	}

	public static GameServerAssetOperation ModifyOrReplace(string urlPrefix, string urlSuffix, AssetProperty oldAsset, AssetProperty newAsset, List<SophonChunk> diffChunks)
	{
		return new GameServerAssetOperation(GameServerAssetOperationKind.ModifyOrReplace, urlPrefix, urlSuffix, oldAsset, newAsset, diffChunks);
	}

	public static GameServerAssetOperation Backup(AssetProperty oldAsset)
	{
		return new GameServerAssetOperation(GameServerAssetOperationKind.Backup, string.Empty, string.Empty, oldAsset, null, null);
	}
}
