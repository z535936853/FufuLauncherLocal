using System.Threading;
using System.Threading.Tasks;

namespace FufuLauncher.Services.GameAnnouncement;

public interface IGameAnnouncementImageService
{
	Task<byte[]?> GetImageBytesAsync(string? url, CancellationToken token = default(CancellationToken));
}
