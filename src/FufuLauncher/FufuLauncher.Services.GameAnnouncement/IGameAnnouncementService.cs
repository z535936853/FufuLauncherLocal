using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Models.GameAnnouncement;

namespace FufuLauncher.Services.GameAnnouncement;

public interface IGameAnnouncementService
{
	Task<AnnouncementWrapper?> GetAnnouncementsAsync(string languageCode, AnnouncementRegion region, bool forceRefresh, CancellationToken token = default(CancellationToken));
}
