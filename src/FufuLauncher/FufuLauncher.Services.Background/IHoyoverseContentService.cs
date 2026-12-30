using System.Threading.Tasks;
using FufuLauncher.Models;

namespace FufuLauncher.Services.Background;

public interface IHoyoverseContentService
{
	Task<ContentInfo> GetGameContentAsync(ServerType server);
}
