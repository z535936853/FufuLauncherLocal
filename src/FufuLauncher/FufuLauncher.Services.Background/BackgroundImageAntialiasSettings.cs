using System;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Contracts.Services;

namespace FufuLauncher.Services.Background;

public static class BackgroundImageAntialiasSettings
{
	public const string EnabledSettingKey = "IsBackgroundImageAntialiasEnabled";

	public const string StrengthSettingKey = "BackgroundImageAntialiasStrength";

	public const int DefaultStrength = 50;

	private static readonly SemaphoreSlim LoadLock = new SemaphoreSlim(1, 1);

	private static readonly SemaphoreSlim SaveLock = new SemaphoreSlim(1, 1);

	private static bool? _cachedEnabled;

	private static int? _cachedStrength;

	public static async Task<(bool Enabled, int Strength)> GetAsync()
	{
		if (_cachedEnabled.HasValue && _cachedStrength.HasValue)
		{
			return (Enabled: _cachedEnabled.Value, Strength: _cachedStrength.Value);
		}
		await LoadLock.WaitAsync();
		try
		{
			if (_cachedEnabled.HasValue && _cachedStrength.HasValue)
			{
				return (Enabled: _cachedEnabled.Value, Strength: _cachedStrength.Value);
			}
			try
			{
				ILocalSettingsService settings = App.GetService<ILocalSettingsService>();
				object obj = await settings.ReadSettingAsync("IsBackgroundImageAntialiasEnabled");
				bool enabled = false;
				if (obj != null && !bool.TryParse(obj.ToString(), out enabled) && int.TryParse(obj.ToString(), out var result))
				{
					enabled = result != 0;
				}
				int result2;
				int value = (int.TryParse((await settings.ReadSettingAsync("BackgroundImageAntialiasStrength"))?.ToString(), out result2) ? Math.Clamp(result2, 0, 100) : 50);
				_cachedEnabled = enabled;
				_cachedStrength = value;
			}
			catch (Exception)
			{
				_cachedEnabled = false;
				_cachedStrength = 50;
			}
			return (Enabled: _cachedEnabled.Value, Strength: _cachedStrength.Value);
		}
		finally
		{
			LoadLock.Release();
		}
	}

	public static async Task SetEnabledAsync(bool enabled)
	{
		_cachedEnabled = enabled;
		await SaveLock.WaitAsync();
		try
		{
			await App.GetService<ILocalSettingsService>().SaveSettingAsync("IsBackgroundImageAntialiasEnabled", enabled);
		}
		finally
		{
			SaveLock.Release();
		}
	}

	public static async Task SetStrengthAsync(int strength)
	{
		int normalized = Math.Clamp(strength, 0, 100);
		_cachedStrength = normalized;
		await SaveLock.WaitAsync();
		try
		{
			await App.GetService<ILocalSettingsService>().SaveSettingAsync("BackgroundImageAntialiasStrength", normalized);
		}
		finally
		{
			SaveLock.Release();
		}
	}

	internal static EdgeAntialiasProfile GetEdgeProfile(int strength)
	{
		float t = (float)Math.Clamp(strength, 0, 100) / 100f;
		return new EdgeAntialiasProfile(Lerp(0.25f, 0.085f, t), Lerp(0.0833f, 0.0312f, t), Lerp(0.2f, 0.65f, t), (int)MathF.Round(Lerp(5f, BackgroundImageEdgeAntialiaser.MaxSearchSteps, t)));
	}

	private static float Lerp(float from, float to, float t)
	{
		return from + (to - from) * t;
	}
}
