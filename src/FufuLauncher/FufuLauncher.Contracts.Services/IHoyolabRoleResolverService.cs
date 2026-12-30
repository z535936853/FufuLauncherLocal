using System.Threading;
using System.Threading.Tasks;

namespace FufuLauncher.Contracts.Services;

public interface IHoyolabRoleResolverService
{
	Task<HoyolabRoleResolveResult> ResolveRolesAsync(string cookie, CancellationToken cancellationToken = default(CancellationToken));
}
