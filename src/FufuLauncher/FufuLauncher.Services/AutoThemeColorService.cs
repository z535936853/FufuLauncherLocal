using System;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Messaging;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using FufuLauncher.Messages;
using FufuLauncher.Services.Background;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml.Media;

namespace FufuLauncher.Services;

public sealed class AutoThemeColorService : IAutoThemeColorService
{
	public const string SettingKey = "IsAutoThemeColorEnabled";

	private readonly ILocalSettingsService _localSettingsService;

	private int _applyVersion;

	public string? ThemeColorHex { get; private set; }

	public AutoThemeColorService(ILocalSettingsService localSettingsService)
	{
		_localSettingsService = localSettingsService;
	}

	public async Task<bool> IsEnabledAsync()
	{
		try
		{
			object obj = await _localSettingsService.ReadSettingAsync("IsAutoThemeColorEnabled").ConfigureAwait(continueOnCapturedContext: false);
			return obj != null && Convert.ToBoolean(obj);
		}
		catch (Exception)
		{
			return false;
		}
	}

	public async Task<bool> ApplyForBackgroundAsync(ImageSource? backgroundImage)
	{
		int version = Interlocked.Increment(ref _applyVersion);
		if (backgroundImage == null)
		{
			return false;
		}
		if (!(await IsEnabledAsync().ConfigureAwait(continueOnCapturedContext: false)))
		{
			return false;
		}
		if (version != Volatile.Read(in _applyVersion))
		{
			return false;
		}
		BackgroundColorPalette backgroundColorPalette = BackgroundColorPaletteCache.Get(backgroundImage);
		if (backgroundColorPalette == null)
		{
			return false;
		}
		return ApplyPalette(backgroundColorPalette, version);
	}

	public Task<bool> ApplyForCurrentBackgroundAsync()
	{
		ImageSource backgroundImage = ((!(App.MainWindow is MainWindow mainWindow)) ? null : mainWindow.CurrentGlobalBackground?.ImageSource);
		return ApplyForBackgroundAsync(backgroundImage);
	}

	public async Task RestoreManualColorsAsync()
	{
		Interlocked.Increment(ref _applyVersion);
		ThemeColorHex = null;
		string storedThemeColor = null;
		try
		{
			storedThemeColor = (await _localSettingsService.ReadSettingAsync("AppThemeColor").ConfigureAwait(continueOnCapturedContext: false))?.ToString();
		}
		catch (Exception)
		{
		}
		TryRunOnUiThread(delegate
		{
			ThemeHelper.ApplyThemeColor(string.IsNullOrWhiteSpace(storedThemeColor) ? ThemeHelper.ToHexColor(ThemeHelper.GetSystemAccentColor()) : storedThemeColor);
			WeakReferenceMessenger.Default.Send(new TextStyleChangedMessage());
		});
	}

	private bool ApplyPalette(BackgroundColorPalette palette, int version)
	{
		string themeHex = ThemeHelper.ToHexColor(palette.ThemeColor);
		return TryRunOnUiThread(delegate
		{
			if (version == Volatile.Read(in _applyVersion) && !string.Equals(ThemeColorHex, themeHex, StringComparison.OrdinalIgnoreCase))
			{
				ThemeColorHex = themeHex;
				ThemeHelper.ApplyThemeColor(themeHex);
				WeakReferenceMessenger.Default.Send(new TextStyleChangedMessage());
			}
		});
	}

	private static bool TryRunOnUiThread(Action action)
	{
		DispatcherQueue dispatcherQueue = App.MainWindow?.DispatcherQueue ?? DispatcherQueue.GetForCurrentThread();
		if (dispatcherQueue == null)
		{
			return false;
		}
		if (dispatcherQueue.HasThreadAccess)
		{
			action();
			return true;
		}
		return dispatcherQueue.TryEnqueue(delegate
		{
			action();
		});
	}
}
