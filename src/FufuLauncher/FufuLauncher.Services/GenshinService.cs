using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Models.Genshin;

namespace FufuLauncher.Services;

public class GenshinService : IGenshinService
{
	private readonly GenshinApiClient _client;

	public GenshinService()
	{
		_client = new GenshinApiClient();
	}

	public async Task<TravelersDiarySummary> GetTravelersDiarySummaryAsync(string uid, string cookie, string region, int month = 0, CancellationToken cancellationToken = default(CancellationToken))
	{
		return await _client.GetTravelersDiarySummaryAsync(uid, cookie, region, month, cancellationToken);
	}
}
