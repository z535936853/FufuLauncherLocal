using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace FufuLauncher.Services;

public interface IPluginUpdateService
{
	Task ExecuteAutoUpdateAsync(StringBuilder logBuilder);

	Task<bool> InstallOrUpdateMainPluginAsync(StringBuilder? logBuilder = null, CancellationToken cancellationToken = default(CancellationToken));
}
