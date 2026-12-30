using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Services;

namespace FufuLauncher.Contracts.Services;

public interface IGameLauncherService
{
	bool IsGamePathSelected();

	string GetGamePath();

	Task SaveGamePathAsync(string path);

	Task<bool> GetUseInjectionAsync();

	Task SetUseInjectionAsync(bool useInjection);

	Task<string> GetCustomLaunchParametersAsync();

	Task SetCustomLaunchParametersAsync(string parameters);

	Task<bool> GetIsCustomLaunchParametersEnabledAsync();

	Task SetIsCustomLaunchParametersEnabledAsync(bool enabled);

	Task<bool> GetUsingHoyolabAccountAsync();

	Task SetUsingHoyolabAccountAsync(bool value);

	Task<LaunchResult> LaunchGameAsync(CancellationToken cancellationToken = default(CancellationToken));

	Task StopBetterGIAsync();
}
