using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using FufuLauncher.Models.GameServer;
using FufuLauncher.Services.GameServer;

namespace FufuLauncher.Services;

public sealed class GameSessionService
{
	private readonly IGameLauncherService _gameLauncher;

	private readonly GameServerConfigurationService _serverConfiguration;

	public GameSessionService(IGameLauncherService gameLauncher, GameServerConfigurationService serverConfiguration)
	{
		_gameLauncher = gameLauncher;
		_serverConfiguration = serverConfiguration;
	}

	public Task<string> GetGamePathAsync()
	{
		try
		{
			return Task.FromResult(_gameLauncher.GetGamePath().Trim().Trim('"')
				.Trim());
		}
		catch (Exception)
		{
			return Task.FromResult(string.Empty);
		}
	}

	public async Task<GameSessionSnapshot> GetSnapshotAsync(CancellationToken cancellationToken = default(CancellationToken))
	{
		string gamePath = await GetGamePathAsync().ConfigureAwait(continueOnCapturedContext: false);
		bool installed = !string.IsNullOrWhiteSpace(gamePath) && Directory.Exists(gamePath);
		bool running = await GameProcessHelper.IsGameRunningAsync().ConfigureAwait(continueOnCapturedContext: false);
		GameServerScheme server = null;
		string gameVersion = null;
		if (installed)
		{
			try
			{
				server = _serverConfiguration.TryDetectCurrentScheme(gamePath);
				gameVersion = _serverConfiguration.TryGetGameVersion(gamePath);
			}
			catch (Exception)
			{
			}
		}
		cancellationToken.ThrowIfCancellationRequested();
		return new GameSessionSnapshot(!string.IsNullOrWhiteSpace(gamePath), gamePath, installed, running, server, gameVersion);
	}

	public async Task<int> StopGameAsync(CancellationToken cancellationToken = default(CancellationToken))
	{
		string gamePath = await GetGamePathAsync().ConfigureAwait(continueOnCapturedContext: false);
		List<string> list = (from name in (await GameExeManager.GetExeNamesAsync().ConfigureAwait(continueOnCapturedContext: false)).Select(Path.GetFileNameWithoutExtension)
			where !string.IsNullOrWhiteSpace(name)
			select name).Distinct<string>(StringComparer.OrdinalIgnoreCase).ToList();
		List<Process> list2 = new List<Process>();
		foreach (string item in list)
		{
			list2.AddRange(Process.GetProcessesByName(item));
		}
		if (list2.Count == 0)
		{
			return 0;
		}
		int stopped = 0;
		foreach (Process process in list2)
		{
			try
			{
				try
				{
					if (process.HasExited)
					{
						goto end_IL_01d7;
					}
					if (!string.IsNullOrEmpty(gamePath))
					{
						try
						{
							string text = process.MainModule?.FileName;
							if (!string.IsNullOrEmpty(text) && !text.StartsWith(gamePath, StringComparison.OrdinalIgnoreCase))
							{
								continue;
							}
						}
						catch (Win32Exception)
						{
						}
						catch (InvalidOperationException)
						{
							goto end_IL_01d7;
						}
					}
					process.Kill();
					await process.WaitForExitAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
					stopped++;
					goto end_IL_01d0;
					end_IL_01d7:;
				}
				catch (OperationCanceledException)
				{
					throw;
				}
				catch (Exception)
				{
					goto end_IL_01d0;
				}
				end_IL_01d0:;
			}
			finally
			{
				process.Dispose();
			}
		}
		try
		{
			await _gameLauncher.StopBetterGIAsync().ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception)
		{
		}
		return stopped;
	}
}
