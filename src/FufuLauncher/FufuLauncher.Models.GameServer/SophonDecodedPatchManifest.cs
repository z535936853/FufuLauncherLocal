namespace FufuLauncher.Models.GameServer;

public sealed class SophonDecodedPatchManifest
{
	public string OriginalTag { get; }

	public string Tag { get; }

	public string UrlPrefix { get; }

	public string UrlSuffix { get; }

	public PatchManifest Data { get; }

	public SophonDecodedPatchManifest(string originalTag, string tag, string urlPrefix, string urlSuffix, PatchManifest data)
	{
		OriginalTag = originalTag;
		Tag = tag;
		UrlPrefix = urlPrefix;
		UrlSuffix = urlSuffix;
		Data = data;
	}
}
