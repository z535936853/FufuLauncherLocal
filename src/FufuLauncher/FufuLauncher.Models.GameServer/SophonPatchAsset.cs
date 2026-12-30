namespace FufuLauncher.Models.GameServer;

public sealed class SophonPatchAsset
{
	public string UrlPrefix { get; }

	public string UrlSuffix { get; }

	public PatchFileData FileData { get; }

	public PatchInfo PatchInfo { get; }

	public string PatchDownloadUrl => UrlPrefix + "/" + PatchInfo.Id + UrlSuffix;

	public string ExpectedHashPrefix => PatchInfo.Id.Split('_')[0];

	public SophonPatchAsset(string urlPrefix, string urlSuffix, PatchFileData fileData, PatchInfo patchInfo)
	{
		UrlPrefix = string.Intern(urlPrefix);
		UrlSuffix = string.Intern(urlSuffix);
		FileData = fileData;
		PatchInfo = patchInfo;
	}
}
