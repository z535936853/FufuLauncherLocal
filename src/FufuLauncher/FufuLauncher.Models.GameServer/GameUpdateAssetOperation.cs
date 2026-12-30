using System;
using System.Collections.Generic;
using System.Linq;
using FufuLauncher.Protobuf;

namespace FufuLauncher.Models.GameServer;

public sealed class GameUpdateAssetOperation
{
	public GameUpdateAssetOperationKind Kind { get; }

	public string UrlPrefix { get; }

	public string UrlSuffix { get; }

	public AssetProperty? OldAsset { get; }

	public AssetProperty? NewAsset { get; }

	public List<SophonChunk> DiffChunks { get; }

	public IEnumerable<SophonChunk> Chunks => Kind switch
	{
		GameUpdateAssetOperationKind.AddOrRepair => NewAsset.AssetChunks.Select((AssetChunk chunk) => new SophonChunk(UrlPrefix, UrlSuffix, chunk)), 
		GameUpdateAssetOperationKind.Modify => DiffChunks, 
		_ => Array.Empty<SophonChunk>(), 
	};

	private GameUpdateAssetOperation(GameUpdateAssetOperationKind kind, string urlPrefix, string urlSuffix, AssetProperty? oldAsset, AssetProperty? newAsset, List<SophonChunk>? diffChunks)
	{
		Kind = kind;
		UrlPrefix = urlPrefix;
		UrlSuffix = urlSuffix;
		OldAsset = oldAsset;
		NewAsset = newAsset;
		DiffChunks = diffChunks ?? new List<SophonChunk>();
	}

	public static GameUpdateAssetOperation Add(string urlPrefix, string urlSuffix, AssetProperty newAsset)
	{
		return new GameUpdateAssetOperation(GameUpdateAssetOperationKind.AddOrRepair, urlPrefix, urlSuffix, null, newAsset, null);
	}

	public static GameUpdateAssetOperation Modify(string urlPrefix, string urlSuffix, AssetProperty oldAsset, AssetProperty newAsset, List<SophonChunk> diffChunks)
	{
		return new GameUpdateAssetOperation(GameUpdateAssetOperationKind.Modify, urlPrefix, urlSuffix, oldAsset, newAsset, diffChunks);
	}

	public static GameUpdateAssetOperation Delete(AssetProperty oldAsset)
	{
		return new GameUpdateAssetOperation(GameUpdateAssetOperationKind.Delete, string.Empty, string.Empty, oldAsset, null, null);
	}
}
