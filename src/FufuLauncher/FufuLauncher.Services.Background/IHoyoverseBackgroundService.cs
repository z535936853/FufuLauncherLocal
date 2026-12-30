using System.Collections.Generic;
using System.Threading.Tasks;
using FufuLauncher.Models;

namespace FufuLauncher.Services.Background;

public interface IHoyoverseBackgroundService
{
	Task<BackgroundUrlInfo> GetBackgroundUrlAsync(ServerType server, bool preferVideo);

	Task<List<BackgroundUrlInfo>> GetAvailableBackgroundsAsync(ServerType server);

	Task<(string ImageUrl, string VideoUrl)> GetLatestBackgroundUrlsAsync(ServerType server);
}
