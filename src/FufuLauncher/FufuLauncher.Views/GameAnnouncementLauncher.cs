using System;
using System.Threading.Tasks;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Models.GameAnnouncement;

namespace FufuLauncher.Views;

public static class GameAnnouncementLauncher
{
	public static async Task OpenAsync()
	{
		AnnouncementViewMode mode = AnnouncementViewMode.New;
		try
		{
			if (await App.GetService<ILocalSettingsService>().ReadSettingAsync("AnnouncementViewMode") is string value && Enum.TryParse<AnnouncementViewMode>(value, out var result))
			{
				mode = result;
			}
		}
		catch
		{
		}
		if (mode == AnnouncementViewMode.Classic)
		{
			new AnnouncementWindow().Activate();
		}
		else
		{
			new GameAnnouncementWindow().Activate();
		}
	}
}
