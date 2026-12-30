using System.Threading.Tasks;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;

namespace FufuLauncher.Services;

public class DevBuildDetectionService : IDevBuildDetectionService
{
	public bool IsDevBuild { get; private set; }

	public bool HasChecked { get; private set; }

	public Task<bool> DetectAsync(string serverVersion)
	{
		IsDevBuild = !AppVersionHelper.IsPreviewBuild && AppVersionHelper.IsNewerVersion(AppVersionHelper.NumericVersion, serverVersion);
		HasChecked = true;
		return Task.FromResult(IsDevBuild);
	}
}
