using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FufuLauncher.Activation;
using FufuLauncher.Contracts.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using WinUIEx;
using Windows.Graphics;

namespace FufuLauncher.Services;

public class ActivationService : IActivationService
{
	private readonly ActivationHandler<LaunchActivatedEventArgs> _defaultHandler;

	private readonly IEnumerable<IActivationHandler> _activationHandlers;

	private readonly IThemeSelectorService _themeSelectorService;

	private UIElement? _shell;

	public ActivationService(ActivationHandler<LaunchActivatedEventArgs> defaultHandler, IEnumerable<IActivationHandler> activationHandlers, IThemeSelectorService themeSelectorService)
	{
		_defaultHandler = defaultHandler;
		_activationHandlers = activationHandlers;
		_themeSelectorService = themeSelectorService;
	}

	public async Task ActivateAsync(object activationArgs)
	{
		await InitializeAsync();
		if (App.MainWindow.Content == null)
		{
			App.MainWindow.Content = _shell ?? new Frame();
		}
		await HandleActivationAsync(activationArgs);
		if (LocalProfile.Preview)
		{
			WindowEx mainWindow = App.MainWindow;
			string[] array = Environment.GetEnvironmentVariable("FUFU_TEST_RECT").Split(',');
			if (array.Length == 4 && int.TryParse(array[0], out var result) && int.TryParse(array[1], out var result2) && int.TryParse(array[2], out var result3) && int.TryParse(array[3], out var result4))
			{
				int num = Math.Min(mainWindow.AppWindow.Size.Width, result3);
				mainWindow.AppWindow.MoveAndResize(new RectInt32(result + (result3 - num) / 2, result2, num, result4));
			}
			mainWindow.AppWindow.Show(activateWindow: false);
		}
		else
		{
			App.MainWindow.Activate();
		}
		await StartupAsync();
	}

	private async Task HandleActivationAsync(object activationArgs)
	{
		IActivationHandler activationHandler = _activationHandlers.FirstOrDefault((IActivationHandler h) => h.CanHandle(activationArgs));
		if (activationHandler != null)
		{
			await activationHandler.HandleAsync(activationArgs);
		}
		if (_defaultHandler.CanHandle(activationArgs))
		{
			await _defaultHandler.HandleAsync(activationArgs);
		}
	}

	private async Task InitializeAsync()
	{
		await _themeSelectorService.InitializeAsync().ConfigureAwait(continueOnCapturedContext: false);
		await Task.CompletedTask;
	}

	private async Task StartupAsync()
	{
		await _themeSelectorService.SetRequestedThemeAsync();
		await Task.CompletedTask;
	}
}
