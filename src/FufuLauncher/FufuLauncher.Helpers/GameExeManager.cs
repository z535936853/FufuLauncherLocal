using System.Collections.Generic;
using System.Threading.Tasks;
using FufuLauncher.Contracts.Services;

namespace FufuLauncher.Helpers;

public static class GameExeManager
{
	public const string CustomExeNameKey = "CustomGameExeName";

	public static async Task<List<string>> GetExeNamesAsync()
	{
		try
		{
			ILocalSettingsService service = App.GetService<ILocalSettingsService>();
			if (service != null)
			{
				string text = (await service.ReadSettingAsync("CustomGameExeName")) as string;
				if (!string.IsNullOrWhiteSpace(text))
				{
					return new List<string> { text.Trim() };
				}
			}
		}
		catch
		{
		}
		return new List<string> { "YuanShen.exe", "GenshinImpact.exe" };
	}
}
