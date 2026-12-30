using System.Collections.Generic;

namespace FufuLauncher.Models.GameServer;

public sealed class SophonDecodedPatchBuild
{
	public string OriginalTag { get; }

	public string Tag { get; }

	public long DownloadTotalBytes { get; }

	public long DownloadFileCount { get; }

	public long UncompressedTotalBytes { get; }

	public long InstallFileCount { get; }

	public List<SophonDecodedPatchManifest> Manifests { get; }

	public SophonDecodedPatchBuild(string originalTag, string tag, long downloadTotalBytes, long downloadFileCount, long uncompressedTotalBytes, long installFileCount, List<SophonDecodedPatchManifest> manifests)
	{
		OriginalTag = originalTag;
		Tag = tag;
		DownloadTotalBytes = downloadTotalBytes;
		DownloadFileCount = downloadFileCount;
		UncompressedTotalBytes = uncompressedTotalBytes;
		InstallFileCount = installFileCount;
		Manifests = manifests;
	}
}
