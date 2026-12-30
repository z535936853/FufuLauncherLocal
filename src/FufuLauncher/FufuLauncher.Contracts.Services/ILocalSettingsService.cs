using System.Threading.Tasks;

namespace FufuLauncher.Contracts.Services;

public interface ILocalSettingsService
{
	void StartBackgroundLoad();

	Task<object?> ReadSettingAsync(string key);

	Task SaveSettingAsync<T>(string key, T value);

	Task<bool> TrySaveSettingAsync<T>(string key, T value);

	Task RemoveSettingAsync(string key);

	Task<bool> InvalidateAndReloadAsync();
}
