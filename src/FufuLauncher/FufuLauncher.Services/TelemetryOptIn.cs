using System;
using System.Threading.Tasks;
using FufuLauncher.Contracts.Services;

namespace FufuLauncher.Services;

public static class TelemetryOptIn
{
	public const string ConfirmedKey = "IsTelemetryOptInConfirmed";

	public static async Task<bool> ResolveEnabledAsync(ILocalSettingsService settings)
	{
		_ = 2;
		try
		{
			if (!IsOn(await settings.ReadSettingAsync("IsTelemetryEnabled")))
			{
				return false;
			}
			if (IsOn(await settings.ReadSettingAsync("IsTelemetryOptInConfirmed")))
			{
				return true;
			}
			await settings.TrySaveSettingAsync("IsTelemetryEnabled", value: false);
			return false;
		}
		catch (Exception)
		{
			return false;
		}
	}

	public static async Task SaveUserChoiceAsync(ILocalSettingsService settings, bool enabled)
	{
		_ = 1;
		try
		{
			await settings.TrySaveSettingAsync("IsTelemetryEnabled", enabled);
			if (enabled)
			{
				await settings.TrySaveSettingAsync("IsTelemetryOptInConfirmed", value: true);
			}
		}
		catch (Exception)
		{
		}
	}

	private static bool IsOn(object? stored)
	{
		try
		{
			return stored != null && Convert.ToBoolean(stored);
		}
		catch
		{
			return false;
		}
	}
}
