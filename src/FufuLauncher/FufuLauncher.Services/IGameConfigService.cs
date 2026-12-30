using System.Threading.Tasks;

namespace FufuLauncher.Services;

public interface IGameConfigService
{
	Task<GameConfig?> LoadGameConfigAsync(string gamePath);

	Task SaveGamePathAsync(string gamePath);

	Task<string?> GetSavedGamePathAsync();
}
