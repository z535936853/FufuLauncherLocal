using System.Threading;
using System.Threading.Tasks;

namespace FufuLauncher.Contracts.Services;

public interface IUpdateService
{
	Task<UpdateCheckResult> CheckUpdateAsync();

	Task<UpdateProbeResult> ProbeUpdateAsync(CancellationToken cancellationToken = default(CancellationToken));

	Task<string> GetUpdateAnnouncementUrlAsync();
}
