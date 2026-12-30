using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace FufuLauncher.Services;

public class PluginUpdateService : IPluginUpdateService
{
	public const string AutoUpdatePluginKey = "IsAutoUpdatePluginEnabled";

	public Task ExecuteAutoUpdateAsync(StringBuilder logBuilder)
	{
		return Task.CompletedTask;
	}

	public Task<bool> InstallOrUpdateMainPluginAsync(StringBuilder? logBuilder = null, CancellationToken cancellationToken = default(CancellationToken))
	{
		cancellationToken.ThrowIfCancellationRequested();
		logBuilder?.AppendLine("本地版不下载或更新游戏插件。");
		return Task.FromResult(result: false);
	}
}
