using System.Threading.Tasks;

namespace FufuLauncher.Contracts.Services;

public interface IScreenshotService
{
	bool IsRunning { get; }

	Task StartAsync(int gamePid);

	Task StopAsync();
}
