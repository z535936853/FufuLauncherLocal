using System;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using FufuLauncher.Models;

namespace FufuLauncher.Services.Background;

public static class BackgroundImageQualitySettings
{
	public const string QualitySettingKey = "BackgroundImageQuality";

	private static readonly SemaphoreSlim LoadLock = new SemaphoreSlim(1, 1);

	private static readonly SemaphoreSlim SaveLock = new SemaphoreSlim(1, 1);

	private static BackgroundImageQuality? _cachedQuality;

	public static async Task<BackgroundImageQuality> GetEffectiveQualityAsync()
	{
		if (_cachedQuality.HasValue)
		{
			return _cachedQuality.Value;
		}
		await LoadLock.WaitAsync();
		try
		{
			if (_cachedQuality.HasValue)
			{
				return _cachedQuality.Value;
			}
			try
			{
				object obj = await App.GetService<ILocalSettingsService>().ReadSettingAsync("BackgroundImageQuality");
				if (obj != null && int.TryParse(obj.ToString(), out var result) && Enum.IsDefined(typeof(BackgroundImageQuality), result))
				{
					_cachedQuality = (BackgroundImageQuality)result;
					return _cachedQuality.Value;
				}
				long num = await Task.Run((Func<long>)SystemEnvironmentHelper.GetTotalMemoryGB);
				_cachedQuality = ((num <= 0 || num >= 6) ? BackgroundImageQuality.High : BackgroundImageQuality.UltraLow);
				return _cachedQuality.Value;
			}
			catch (Exception)
			{
				_cachedQuality = BackgroundImageQuality.High;
				return _cachedQuality.Value;
			}
		}
		finally
		{
			LoadLock.Release();
		}
	}

	public static async Task SetUserQualityAsync(BackgroundImageQuality quality)
	{
		_cachedQuality = quality;
		await SaveLock.WaitAsync();
		try
		{
			await App.GetService<ILocalSettingsService>().SaveSettingAsync("BackgroundImageQuality", (int)quality);
		}
		finally
		{
			SaveLock.Release();
		}
	}

	public static int GetMaxDecodeEdge(BackgroundImageQuality quality)
	{
		return quality switch
		{
			BackgroundImageQuality.UltraLow => 640, 
			BackgroundImageQuality.Low => 960, 
			BackgroundImageQuality.Medium => 1280, 
			BackgroundImageQuality.High => 1920, 
			_ => 0, 
		};
	}
}
