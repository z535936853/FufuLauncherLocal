using System;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Activation;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Models;
using FufuLauncher.Views;
using Microsoft.UI.Dispatching;

namespace FufuLauncher.Services.PluginMirror;

public class PluginMirrorDownloadService
{
	public const string SettingKey = "IsPluginMirrorAccelerationEnabled";

	private readonly ILocalSettingsService _localSettingsService;

	private readonly MirrorSiteProvider _mirrorProvider;

	private PluginMirrorDownloadWindow? _activeWindow;

	public PluginMirrorDownloadService(ILocalSettingsService localSettingsService, MirrorSiteProvider mirrorProvider)
	{
		_localSettingsService = localSettingsService;
		_mirrorProvider = mirrorProvider;
	}

	public async Task<bool> IsEnabledAsync()
	{
		object obj = await _localSettingsService.ReadSettingAsync("IsPluginMirrorAccelerationEnabled");
		return obj == null || Convert.ToBoolean(obj);
	}

	public async Task<bool> TryDownloadViaMirrorAsync(PluginStoreService storeService, string fileUrl, string destinationPath, IProgress<DownloadProgressInfo>? progress, string? expectedHash, CancellationToken cancellationToken)
	{
		if (!(await IsEnabledAsync()))
		{
			return false;
		}
		if (_mirrorProvider.LoadConfig().Mirrors.Count == 0)
		{
			return false;
		}
		string targetUrl = fileUrl;
		if (!MirrorSiteProvider.IsGitHubUrl(fileUrl))
		{
			string text = await MirrorSiteProvider.ResolveRedirectUrlAsync(fileUrl);
			if (text == null || !MirrorSiteProvider.IsGitHubUrl(text))
			{
				return false;
			}
			targetUrl = text;
		}
		DispatcherQueue dispatcherQueue = App.MainWindow?.DispatcherQueue;
		if ((object)dispatcherQueue == null)
		{
			return false;
		}
		if (_activeWindow != null)
		{
			_activeWindow.Activate();
			return await _activeWindow.CompletionTask;
		}
		PluginMirrorDownloadWindow window = null;
		if (!dispatcherQueue.HasThreadAccess)
		{
			await dispatcherQueue.EnqueueAsync(delegate
			{
				window = CreateWindow(storeService, targetUrl, destinationPath, progress, expectedHash, cancellationToken);
			});
		}
		else
		{
			window = CreateWindow(storeService, targetUrl, destinationPath, progress, expectedHash, cancellationToken);
		}
		if (window == null)
		{
			return false;
		}
		return await window.CompletionTask;
	}

	private PluginMirrorDownloadWindow CreateWindow(PluginStoreService storeService, string fileUrl, string destinationPath, IProgress<DownloadProgressInfo>? progress, string? expectedHash, CancellationToken cancellationToken)
	{
		PluginMirrorDownloadWindow pluginMirrorDownloadWindow = new PluginMirrorDownloadWindow(storeService, _mirrorProvider, fileUrl, destinationPath, progress, expectedHash, cancellationToken);
		pluginMirrorDownloadWindow.Closed += delegate
		{
			_activeWindow = null;
		};
		_activeWindow = pluginMirrorDownloadWindow;
		pluginMirrorDownloadWindow.Activate();
		return pluginMirrorDownloadWindow;
	}
}
