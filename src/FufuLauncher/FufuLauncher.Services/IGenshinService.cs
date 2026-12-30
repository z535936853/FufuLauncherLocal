using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Models.Genshin;

namespace FufuLauncher.Services;

public interface IGenshinService
{
	Task<TravelersDiarySummary> GetTravelersDiarySummaryAsync(string uid, string cookie, string region, int month = 0, CancellationToken cancellationToken = default(CancellationToken));
}
