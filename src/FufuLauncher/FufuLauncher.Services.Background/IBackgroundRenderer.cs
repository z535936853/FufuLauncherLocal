using System.Collections.Generic;
using System.Threading.Tasks;
using FufuLauncher.Models;

namespace FufuLauncher.Services.Background;

public interface IBackgroundRenderer
{
	Task<BackgroundRenderResult> GetBackgroundAsync(ServerType server, bool preferVideo);

	Task<BackgroundRenderResult> GetCustomBackgroundAsync(string filePath);

	Task<BackgroundRenderResult> GetSpecificOnlineBackgroundAsync(string url, bool isVideo);

	Task<BackgroundRenderResult> GetFallbackBackgroundAsync();

	Task PreloadImageBackgroundsAsync(IEnumerable<string> imageUrls);

	Task CacheAllBackgroundsAsync(ServerType server);

	void ClearBackground();

	void ClearCustomBackground();

	void ClearImageCaches();
}
