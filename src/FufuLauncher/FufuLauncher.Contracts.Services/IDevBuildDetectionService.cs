using System.Threading.Tasks;

namespace FufuLauncher.Contracts.Services;

public interface IDevBuildDetectionService
{
	bool IsDevBuild { get; }

	bool HasChecked { get; }

	bool IsDynamicBackgroundAllowed => IsDevBuild;

	Task<bool> DetectAsync(string serverVersion);
}
