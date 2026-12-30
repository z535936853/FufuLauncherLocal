using System;
using System.Threading.Tasks;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Views;
using Microsoft.UI.Dispatching;

namespace FufuLauncher.Services;

public class StarPromotionService
{
	private readonly ILocalSettingsService _settingsService;

	private readonly DispatcherQueue _dispatcherQueue;

	public StarPromotionService(ILocalSettingsService settingsService, DispatcherQueue dispatcherQueue)
	{
		_settingsService = settingsService;
		_dispatcherQueue = dispatcherQueue;
	}

	public async Task CheckAndShowPromptAsync()
	{
		object obj = await _settingsService.ReadSettingAsync("StarPromptDismissed");
		if (obj != null && Convert.ToBoolean(obj))
		{
			return;
		}
		object firstLaunchObj = await _settingsService.ReadSettingAsync("FirstLaunchDate");
		if (firstLaunchObj == null)
		{
			await _settingsService.SaveSettingAsync("FirstLaunchDate", DateTime.Now.ToString("O"));
			await _settingsService.SaveSettingAsync("NextStarPromptDate", DateTime.Now.AddDays(7.0).ToString("O"));
			return;
		}
		object obj2 = await _settingsService.ReadSettingAsync("NextStarPromptDate");
		DateTime result2;
		if (obj2 != null && DateTime.TryParse(obj2.ToString(), out var result))
		{
			if (DateTime.Now >= result)
			{
				_dispatcherQueue.TryEnqueue(delegate
				{
					new StarPromptWindow(_settingsService).Activate();
				});
			}
		}
		else if (firstLaunchObj != null && DateTime.TryParse(firstLaunchObj.ToString(), out result2) && (DateTime.Now - result2).TotalDays >= 7.0)
		{
			_dispatcherQueue.TryEnqueue(delegate
			{
				new StarPromptWindow(_settingsService).Activate();
			});
		}
	}
}
