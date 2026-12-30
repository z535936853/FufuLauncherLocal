using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Messaging;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using FufuLauncher.Messages;
using FufuLauncher.Models.GameServer;
using FufuLauncher.Services.AuthTicket;
using FufuLauncher.Services.CodeSigning;
using FufuLauncher.Services.GameServer;
using FufuLauncher.ViewModels;

namespace FufuLauncher.Services;

public class GameLauncherService : IGameLauncherService
{
	private sealed class LaunchFlowLog
	{
		private readonly StringBuilder _detail = new StringBuilder();

		public void AppendLine(string line)
		{
			_detail.AppendLine(line);
		}

		public override string ToString()
		{
			return _detail.ToString();
		}
	}

	public const string GamePathKey = "GameInstallationPath";

	private const string UseInjectionKey = "UseInjection";

	public const string CustomLaunchParametersKey = "CustomLaunchParameters";

	public const string IsCustomLaunchParametersEnabledKey = "IsCustomLaunchParametersEnabled";

	private const string UsingHoyolabAccountKey = "UsingHoyolabAccount";

	public const string GenshinHDRConfigKey = "IsGenshinHDRForcedEnabled";

	private readonly ILocalSettingsService _localSettingsService;

	private readonly IGameConfigService _gameConfigService;

	private readonly ILauncherService _launcherService;

	private readonly ControlPanelViewModel _controlPanelModel;

	private readonly GameServerConfigurationService _gameServerConfigurationService;

	private readonly LightweightPluginService _lightweightPluginService;

	private readonly PluginGameVersionGuard _pluginGameVersionGuard;

	private readonly ConstraintService _constraintService;

	private readonly IScreenshotService _screenshotService;

	private readonly QuickFpsHotkeyService _quickFpsHotkeyService;

	private readonly IAuthTicketService _authTicketService;

	private readonly AccountManager _accountManager;

	private readonly GameRegistrySnapshot _registrySnapshot = new GameRegistrySnapshot();

	private readonly ModTrustGate _modTrustGate;

	private bool _lastUseInjection;

	private const string LaunchLogModule = "GameLauncherService.Launch";

	private static string BuildElevatedArgumentString(string gameExePath, string commandLineArgs)
	{
		string text = "--elevated-inject " + QuoteArgument(gameExePath) + " --";
		if (!string.IsNullOrWhiteSpace(commandLineArgs))
		{
			return text + " " + commandLineArgs;
		}
		return text;
	}

	internal static string QuoteArgument(string argument, bool forceQuotes = false)
	{
		if (string.IsNullOrEmpty(argument))
		{
			return "\"\"";
		}
		if (!forceQuotes && !argument.Contains(' ') && !argument.Contains('\t') && !argument.Contains('\n') && !argument.Contains('\v') && !argument.Contains('"'))
		{
			return argument;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append('"');
		for (int i = 0; i < argument.Length; i++)
		{
			int num = 0;
			for (; i < argument.Length && argument[i] == '\\'; i++)
			{
				num++;
			}
			if (i == argument.Length)
			{
				stringBuilder.Append('\\', num * 2);
				break;
			}
			if (argument[i] == '"')
			{
				stringBuilder.Append('\\', num * 2 + 1);
				stringBuilder.Append('"');
			}
			else
			{
				stringBuilder.Append('\\', num);
				stringBuilder.Append(argument[i]);
			}
		}
		stringBuilder.Append('"');
		return stringBuilder.ToString();
	}

	public bool IsGamePathSelected()
	{
		try
		{
			string gamePath = GetGamePath();
			return !string.IsNullOrEmpty(gamePath) && Directory.Exists(gamePath);
		}
		catch (Exception)
		{
			return false;
		}
	}

	public string GetGamePath()
	{
		string text = _localSettingsService.ReadSettingAsync("GameInstallationPath").Result?.ToString() ?? string.Empty;
		if (!string.IsNullOrEmpty(text))
		{
			text = text.Trim('"').Trim();
		}
		return text;
	}

	public async Task SaveGamePathAsync(string path)
	{
		if (!string.IsNullOrEmpty(path))
		{
			path = path.Trim('"').Trim();
		}
		await _localSettingsService.SaveSettingAsync("GameInstallationPath", path);
	}

	public async Task<bool> GetUseInjectionAsync()
	{
		object obj = await _localSettingsService.ReadSettingAsync("UseInjection");
		return obj == null || PluginInjectionResolver.ParseBoolSetting(obj.ToString());
	}

	public Task SetUseInjectionAsync(bool useInjection)
	{
		return _localSettingsService.SaveSettingAsync("UseInjection", useInjection);
	}

	public async Task<string> GetCustomLaunchParametersAsync()
	{
		return (await _localSettingsService.ReadSettingAsync("CustomLaunchParameters"))?.ToString() ?? string.Empty;
	}

	public async Task SetCustomLaunchParametersAsync(string parameters)
	{
		await _localSettingsService.SaveSettingAsync("CustomLaunchParameters", parameters);
	}

	public async Task<bool> GetIsCustomLaunchParametersEnabledAsync()
	{
		object obj = await _localSettingsService.ReadSettingAsync("IsCustomLaunchParametersEnabled");
		return obj != null && Convert.ToBoolean(obj);
	}

	public async Task SetIsCustomLaunchParametersEnabledAsync(bool enabled)
	{
		await _localSettingsService.SaveSettingAsync("IsCustomLaunchParametersEnabled", enabled);
	}

	public async Task<bool> GetUsingHoyolabAccountAsync()
	{
		object obj = await _localSettingsService.ReadSettingAsync("UsingHoyolabAccount");
		return obj != null && Convert.ToBoolean(obj);
	}

	public async Task SetUsingHoyolabAccountAsync(bool value)
	{
		await _localSettingsService.SaveSettingAsync("UsingHoyolabAccount", value);
	}

	private async Task ApplyGenshinHDRConfigAsync(LaunchFlowLog logBuilder)
	{
		try
		{
			object obj = await _localSettingsService.ReadSettingAsync("IsGenshinHDRForcedEnabled");
			bool flag = obj != null && Convert.ToBoolean(obj);
			logBuilder.AppendLine("[LaunchFlow] Forcing HDR state: " + (flag ? "enabled (1)" : "disabled (0)"));
			GameSettingService.SetGenshinHDRState(flag);
		}
		catch (Exception ex)
		{
			logBuilder.AppendLine("[LaunchFlow] Failed to apply HDR state: " + ex.Message);
		}
	}

	private StringBuilder BuildLaunchArguments(GameConfig config, string? authTicket = null)
	{
		StringBuilder stringBuilder = new StringBuilder();
		object result = _localSettingsService.ReadSettingAsync("IsCustomLaunchParametersEnabled").Result;
		if (result != null && Convert.ToBoolean(result))
		{
			object result2 = _localSettingsService.ReadSettingAsync("CustomLaunchParameters").Result;
			if (result2 != null)
			{
				string text = result2.ToString();
				if (!string.IsNullOrWhiteSpace(text))
				{
					text = text.Trim('"').Trim();
					if (!string.IsNullOrEmpty(text))
					{
						if (stringBuilder.Length > 0)
						{
							stringBuilder.Append(' ');
						}
						stringBuilder.Append(text);
					}
				}
			}
		}
		if (!string.IsNullOrEmpty(authTicket))
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(' ');
			}
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(18, 1, stringBuilder2);
			handler.AppendLiteral("login_auth_ticket=");
			handler.AppendFormatted(authTicket);
			stringBuilder2.Append(ref handler);
		}
		return stringBuilder;
	}

	public GameLauncherService(ILocalSettingsService localSettingsService, IGameConfigService gameConfigService, ILauncherService launcherService, ControlPanelViewModel controlPanelModel, IScreenshotService screenshotService, QuickFpsHotkeyService quickFpsHotkeyService, IAuthTicketService authTicketService, AccountManager accountManager, GameServerConfigurationService gameServerConfigurationService, LightweightPluginService lightweightPluginService, PluginGameVersionGuard pluginGameVersionGuard, ConstraintService constraintService, ModTrustGate modTrustGate)
	{
		_localSettingsService = localSettingsService;
		_gameConfigService = gameConfigService;
		_launcherService = launcherService;
		_controlPanelModel = controlPanelModel;
		_screenshotService = screenshotService;
		_quickFpsHotkeyService = quickFpsHotkeyService;
		_authTicketService = authTicketService;
		_accountManager = accountManager;
		_gameServerConfigurationService = gameServerConfigurationService;
		_lightweightPluginService = lightweightPluginService;
		_pluginGameVersionGuard = pluginGameVersionGuard;
		_constraintService = constraintService;
		_modTrustGate = modTrustGate;
	}

	private LaunchResult? BlockInjectionForPluginDllConflicts(LaunchFlowLog logBuilder)
	{
		foreach (string item in PluginInjectionGuard.QuarantineRootStrayFiles())
		{
			logBuilder.AppendLine("[LaunchFlow] Quarantined stray file in plugin root: '" + Path.GetFileName(item) + "'");
		}
		IReadOnlyList<PluginDllConflict> readOnlyList = PluginInjectionGuard.FindDuplicateDllNames(PluginConflictSettings.Read());
		if (readOnlyList.Count == 0)
		{
			return null;
		}
		logBuilder.AppendLine($"[LaunchFlow] Found {readOnlyList.Count} duplicate plugin DLL group(s), injection aborted");
		foreach (PluginDllConflict item2 in readOnlyList)
		{
			logBuilder.AppendLine("[LaunchFlow] Duplicate plugin DLL name: " + item2.DllName);
			foreach (PluginDllCandidate candidate in item2.Candidates)
			{
				logBuilder.AppendLine($"[LaunchFlow] Candidate DLL: '{candidate.FilePath}' (modified: {candidate.LastWriteTime:yyyy-MM-dd HH:mm:ss})");
			}
		}
		if (_registrySnapshot.HasSnapshot)
		{
			try
			{
				_registrySnapshot.RestoreSnapshot();
				logBuilder.AppendLine("[LaunchFlow] Registry snapshot restored");
			}
			catch (Exception ex)
			{
				logBuilder.AppendLine("[LaunchFlow] Registry snapshot restore failed: " + ex.Message);
			}
		}
		return new LaunchResult
		{
			Success = false,
			ErrorMessage = "PluginDllConflict_Message".GetLocalized(),
			DetailLog = logBuilder.ToString(),
			PluginDllConflicts = readOnlyList
		};
	}

	private async Task<bool> LaunchViaExeModuleAsync(string gameExePath, string arguments, LaunchFlowLog log)
	{
		try
		{
			string text = Path.Combine(AppContext.BaseDirectory, "Launcher_2.exe");
			if (!File.Exists(text))
			{
				log.AppendLine("[LaunchFlow] EXE injection failed: Launcher_2.exe not found at '" + text + "'");
				return false;
			}
			log.AppendLine("[LaunchFlow] Launching via EXE injection module");
			log.AppendLine("[LaunchFlow] EXE injection launcher path: '" + text + "'");
			log.AppendLine("[LaunchFlow] EXE injection game path: '" + gameExePath + "'");
			log.AppendLine("[LaunchFlow] EXE injection arguments omitted for privacy");
			string text2 = QuoteArgument(gameExePath);
			if (!string.IsNullOrWhiteSpace(arguments))
			{
				text2 = text2 + " " + arguments;
			}
			Process.Start(new ProcessStartInfo
			{
				FileName = text,
				Arguments = text2,
				UseShellExecute = true,
				Verb = "runas",
				WorkingDirectory = Path.GetDirectoryName(text)
			});
			log.AppendLine("[LaunchFlow] Launcher_2.exe started");
			return true;
		}
		catch (Win32Exception ex) when (ex.NativeErrorCode == 1223)
		{
			log.AppendLine("[LaunchFlow] EXE injection failed: elevation cancelled by user");
			return false;
		}
		catch (Exception ex2)
		{
			log.AppendLine("[LaunchFlow] EXE injection failed: " + ex2.Message);
			return false;
		}
	}

	private async Task<(bool Started, string? Failure)> LaunchViaElevatedProcessAsync(string gameExePath, string dllPath, int configMask, string arguments, LaunchFlowLog log, CancellationToken cancellationToken)
	{
		try
		{
			string text = Process.GetCurrentProcess().MainModule?.FileName ?? Environment.ProcessPath;
			if (string.IsNullOrEmpty(text))
			{
				log.AppendLine("[LaunchFlow] Error: launcher executable path unavailable");
				return (Started: false, Failure: null);
			}
			ProcessStartInfo startInfo = new ProcessStartInfo
			{
				FileName = text,
				Arguments = BuildElevatedArgumentString(gameExePath, arguments),
				UseShellExecute = true,
				Verb = "runas",
				WorkingDirectory = Path.GetDirectoryName(text)
			};
			log.AppendLine("[LaunchFlow] Starting elevated injection process");
			ElevatedInjectionResultFile.Clear();
			using Process process = Process.Start(startInfo);
			if (process == null)
			{
				log.AppendLine("[LaunchFlow] Error: failed to start elevated injection process");
				return (Started: false, Failure: null);
			}
			try
			{
				await process.WaitForExitAsync(cancellationToken);
			}
			catch (OperationCanceledException)
			{
				log.AppendLine("[LaunchFlow] Launch cancelled by user, terminating elevated injection process");
				try
				{
					if (!process.HasExited)
					{
						process.Kill();
					}
				}
				catch (Exception ex2)
				{
					log.AppendLine("[LaunchFlow] Failed to terminate elevated injection process: " + ex2.Message);
				}
				return (Started: false, Failure: null);
			}
			log.AppendLine($"[LaunchFlow] Elevated injection process exited (code: {process.ExitCode})");
			if (process.ExitCode == 0)
			{
				return (Started: true, Failure: null);
			}
			string text2 = ElevatedInjectionResultFile.Consume();
			if (!string.IsNullOrWhiteSpace(text2))
			{
				log.AppendLine("[LaunchFlow] Injection failure: " + text2);
			}
			return (Started: false, Failure: text2);
		}
		catch (Win32Exception ex3) when (ex3.NativeErrorCode == 1223)
		{
			log.AppendLine("[LaunchFlow] Elevation cancelled by user");
			return (Started: false, Failure: null);
		}
		catch (Exception ex4)
		{
			log.AppendLine("[LaunchFlow] Elevated injection process failed: " + ex4.Message);
			return (Started: false, Failure: null);
		}
	}

	private async Task CheckAndLaunchFpsOverlayAsync(LaunchFlowLog logBuilder, int gamePid)
	{
		_ = 1;
		try
		{
			object obj = await _localSettingsService.ReadSettingAsync("IsFpsOverlayEnabled");
			if (obj != null && Convert.ToBoolean(obj))
			{
				if (!IsAdministrator())
				{
					logBuilder.AppendLine("[LaunchFlow] FPS overlay: administrator privileges required, setting reset to disabled");
					await _localSettingsService.SaveSettingAsync("IsFpsOverlayEnabled", value: false);
				}
				else if (gamePid > 0)
				{
					logBuilder.AppendLine($"[LaunchFlow] FPS overlay: starting for PID {gamePid}");
					FpsOverlayService.Instance.StartOverlay(gamePid);
				}
				else
				{
					logBuilder.AppendLine("[LaunchFlow] FPS overlay: game PID unavailable, aborting");
				}
			}
		}
		catch (Exception ex)
		{
			logBuilder.AppendLine("[LaunchFlow] FPS overlay failed to start: " + ex.Message);
		}
	}

	private async Task CheckAndLaunchScreenshotServiceAsync(LaunchFlowLog logBuilder, int gamePid)
	{
		_ = 1;
		try
		{
			object obj = await _localSettingsService.ReadSettingAsync("IsScreenshotEnabled");
			if (obj != null && Convert.ToBoolean(obj))
			{
				logBuilder.AppendLine($"[LaunchFlow] Screenshot service: starting for PID {gamePid}");
				await _screenshotService.StartAsync(gamePid);
				logBuilder.AppendLine("[LaunchFlow] Screenshot service started");
			}
		}
		catch (Exception ex)
		{
			logBuilder.AppendLine("[LaunchFlow] Screenshot service failed to start: " + ex.Message);
		}
	}

	private async Task LaunchAdditionalProgramAsync()
	{
		_ = 1;
		try
		{
			object enabled = await _localSettingsService.ReadSettingAsync("AdditionalProgramEnabled");
			object obj = await _localSettingsService.ReadSettingAsync("AdditionalProgramPath");
			if (enabled != null && Convert.ToBoolean(enabled) && obj != null)
			{
				string text = obj.ToString().Trim('"').Trim();
				if (!string.IsNullOrEmpty(text) && File.Exists(text))
				{
					Process.Start(new ProcessStartInfo
					{
						FileName = text,
						UseShellExecute = true,
						CreateNoWindow = false,
						WorkingDirectory = Path.GetDirectoryName(text)
					});
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private async Task LaunchBetterGIAsync(CancellationToken cancellationToken = default(CancellationToken))
	{
		_ = 2;
		try
		{
			object obj = await _localSettingsService.ReadSettingAsync("IsBetterGIIntegrationEnabled");
			if (obj == null || !Convert.ToBoolean(obj))
			{
				return;
			}
			object obj2 = await _localSettingsService.ReadSettingAsync("BetterGIStartupDelaySeconds");
			double num = ((obj2 != null) ? Math.Clamp(Convert.ToDouble(obj2), 0.0, 60.0) : 0.0);
			if (num > 0.0)
			{
				try
				{
					await Task.Delay(TimeSpan.FromSeconds(num), cancellationToken);
				}
				catch (OperationCanceledException)
				{
					return;
				}
			}
			if (!cancellationToken.IsCancellationRequested)
			{
				Process.Start(new ProcessStartInfo
				{
					FileName = "bettergi://start",
					UseShellExecute = true,
					CreateNoWindow = true
				});
			}
		}
		catch (Exception)
		{
		}
	}

	public async Task StopBetterGIAsync()
	{
		_ = 2;
		try
		{
			object enabled = await _localSettingsService.ReadSettingAsync("IsBetterGIIntegrationEnabled");
			object obj = await _localSettingsService.ReadSettingAsync("IsBetterGICloseOnExitEnabled");
			if (enabled == null || !Convert.ToBoolean(enabled) || obj == null || !Convert.ToBoolean(obj))
			{
				return;
			}
			Process[] processesByName = Process.GetProcessesByName("BetterGI");
			if (processesByName.Length != 0)
			{
				Process[] array = processesByName;
				foreach (Process process in array)
				{
					try
					{
						process.Kill();
						await process.WaitForExitAsync();
					}
					catch (Exception)
					{
					}
				}
			}
			else
			{
				try
				{
					Process.Start(new ProcessStartInfo
					{
						FileName = "taskkill",
						Arguments = "/IM BetterGI.exe /F",
						UseShellExecute = true,
						CreateNoWindow = true
					});
				}
				catch (Exception)
				{
				}
			}
		}
		catch (Exception)
		{
		}
	}

	public async Task<LaunchResult> LaunchGameAsync(CancellationToken cancellationToken = default(CancellationToken))
	{
		LaunchResult result = new LaunchResult
		{
			Success = false,
			ErrorMessage = "LaunchErr_UnknownError".GetLocalized(),
			DetailLog = ""
		};
		LaunchFlowLog logBuilder = new LaunchFlowLog();
		string gamePath = null;
		List<string> processNames = null;
		try
		{
			logBuilder.AppendLine("[LaunchFlow] Starting game");
			gamePath = GetGamePath();
			logBuilder.AppendLine("[LaunchFlow] Game path: '" + gamePath + "'");
			if (string.IsNullOrEmpty(gamePath) || !Directory.Exists(gamePath))
			{
				result.ErrorMessage = "LaunchErr_InvalidGamePath".GetLocalized();
				logBuilder.AppendLine("[LaunchFlow] Error: invalid game path '" + gamePath + "'");
				result.DetailLog = logBuilder.ToString();
				return result;
			}
			using (await GameServerOperation.EnterAsync(gamePath, cancellationToken, requireClosed: false, GameDirectoryAccess.GameFiles))
			{
				DisableIncompatiblePlugins(logBuilder);
				List<string> list = await GameExeManager.GetExeNamesAsync();
				processNames = list.Select(Path.GetFileNameWithoutExtension).ToList();
				List<string> list2 = list.Where((string name) => File.Exists(Path.Combine(gamePath, name))).ToList();
				if (list2.Count == 0)
				{
					result.ErrorMessage = string.Format("LaunchErr_ExeNotFound".GetLocalized(), string.Join("\n", list));
					logBuilder.AppendLine($"[LaunchFlow] Error: no game executable found in '{gamePath}' (expected: {string.Join(", ", list)})");
					result.DetailLog = logBuilder.ToString();
					return result;
				}
				if (list2.Count > 1 && list.Count > 1)
				{
					result.ErrorMessage = "LaunchErr_MultipleExeFound".GetLocalized();
					logBuilder.AppendLine("[LaunchFlow] Error: multiple game executables found: " + string.Join(", ", list2));
					result.DetailLog = logBuilder.ToString();
					return result;
				}
				string gameExePath = Path.Combine(gamePath, list2.First());
				logBuilder.AppendLine("[LaunchFlow] Game executable: '" + gameExePath + "'");
				GameConfig config = await _gameConfigService.LoadGameConfigAsync(gamePath);
				if (config == null)
				{
					result.ErrorMessage = "LaunchErr_CannotLoadConfig".GetLocalized();
					logBuilder.AppendLine("[LaunchFlow] Error: failed to load game config");
					result.DetailLog = logBuilder.ToString();
					return result;
				}
				if (cancellationToken.IsCancellationRequested)
				{
					return BuildCancelledResult(logBuilder);
				}
				await ApplyGenshinHDRConfigAsync(logBuilder);
				string authTicket = null;
				if (await GetUsingHoyolabAccountAsync())
				{
					logBuilder.AppendLine("[LaunchFlow] Miyoushe/HoyoLAB account launch enabled");
					string activeAccountId = _accountManager.ActiveAccountId;
					if (!string.IsNullOrEmpty(activeAccountId))
					{
						bool flag = activeAccountId.StartsWith("os", StringComparison.OrdinalIgnoreCase);
						bool flag2 = false;
						try
						{
							if (File.Exists(Path.Combine(gamePath, "config.ini")))
							{
								GameServerScheme? gameServerScheme = _gameServerConfigurationService.TryDetectCurrentScheme(gamePath);
								flag2 = gameServerScheme != null && gameServerScheme.Channel == ChannelType.Bili;
							}
						}
						catch
						{
						}
						bool flag3 = _gameServerConfigurationService.TryDetectCurrentScheme(gamePath)?.IsOversea ?? false;
						if (flag2)
						{
							logBuilder.AppendLine("[LaunchFlow] Bilibili channel, skipping AuthTicket");
						}
						else if (flag && !flag3)
						{
							logBuilder.AppendLine("[LaunchFlow] Overseas account with CN game, skipping AuthTicket");
							WeakReferenceMessenger.Default.Send(new NotificationMessage("HoyolabAccount_ServerMismatch_Title".GetLocalized(), "HoyolabAccount_ServerMismatch_OverseaMsg".GetLocalized(), NotificationType.Warning));
						}
						else if (!flag && flag3)
						{
							logBuilder.AppendLine("[LaunchFlow] CN account with overseas game, skipping AuthTicket");
							WeakReferenceMessenger.Default.Send(new NotificationMessage("HoyolabAccount_ServerMismatch_Title".GetLocalized(), "HoyolabAccount_ServerMismatch_CnMsg".GetLocalized(), NotificationType.Warning));
						}
						else
						{
							_registrySnapshot.TakeSnapshot(flag);
							logBuilder.AppendLine("[LaunchFlow] Registry snapshot saved");
							AuthTicketResult authTicketResult = await _authTicketService.CreateAuthTicketAsync(activeAccountId);
							if (authTicketResult.Success)
							{
								authTicket = authTicketResult.Ticket;
								logBuilder.AppendLine($"[LaunchFlow] AuthTicket acquired (length: {authTicket.Length})");
							}
							else
							{
								logBuilder.AppendLine("[LaunchFlow] AuthTicket creation failed: " + authTicketResult.ErrorMessage);
								WeakReferenceMessenger.Default.Send(new NotificationMessage("HoyolabAccount_EnableFailed_Title".GetLocalized(), "HoyolabAccount_EnableFailed_Message".GetLocalized(), NotificationType.Warning));
							}
						}
					}
					else
					{
						logBuilder.AppendLine("[LaunchFlow] No Miyoushe/HoyoLAB account selected, skipping AuthTicket");
					}
				}
				if (cancellationToken.IsCancellationRequested)
				{
					return BuildCancelledResult(logBuilder);
				}
				string arguments = BuildLaunchArguments(config, authTicket).ToString();
				logBuilder.AppendLine("[Local] Launch arguments omitted from logs for privacy.");
				if (cancellationToken.IsCancellationRequested)
				{
					return BuildCancelledResult(logBuilder);
				}
				string injectionModule = "DLL";
				string targetDllPath = null;
				bool useInjection = false;
				if (!(await GetUseInjectionAsync()))
				{
					logBuilder.AppendLine("[LaunchFlow] Plugin injection disabled by user, using normal launch");
				}
				else if (File.Exists(Path.Combine(AppContext.BaseDirectory, "Launcher.dll")))
				{
					targetDllPath = PluginInjectionResolver.ResolvePrimaryDllPath(LightweightPluginService.PluginsDir, _lightweightPluginService.IsLightweightMode, null, PluginGameVersionGuard.IsPluginUsable);
					if (!string.IsNullOrEmpty(targetDllPath) && File.Exists(targetDllPath))
					{
						useInjection = true;
						logBuilder.AppendLine("[LaunchFlow] Plugin injection enabled, primary DLL: '" + targetDllPath + "'");
						LaunchResult launchResult = BlockInjectionForPluginDllConflicts(logBuilder);
						if (launchResult != null)
						{
							return launchResult;
						}
						injectionModule = (await _localSettingsService.ReadSettingAsync("InjectionModule"))?.ToString() ?? "DLL";
						logBuilder.AppendLine("[LaunchFlow] Injection module: " + injectionModule);
					}
					else
					{
						logBuilder.AppendLine("[LaunchFlow] No usable plugin DLL found, falling back to normal launch");
					}
				}
				else
				{
					logBuilder.AppendLine("[LaunchFlow] Launcher.dll not found, falling back to normal launch");
				}
				bool flag4;
				if (useInjection)
				{
					string text = targetDllPath;
					logBuilder.AppendLine("[LaunchFlow] Preparing DLL injection: '" + text + "'");
					try
					{
						FileInfo fileInfo = new FileInfo(text);
						if (fileInfo.Length < 10240)
						{
							logBuilder.AppendLine($"[LaunchFlow] Warning: plugin DLL may be corrupted (size: {fileInfo.Length} bytes)");
							WeakReferenceMessenger.Default.Send(new NotificationMessage("LaunchErr_PluginDamagedTitle".GetLocalized(), "LaunchErr_PluginDamagedMsg".GetLocalized(), NotificationType.Warning, 6000));
						}
					}
					catch (Exception ex)
					{
						logBuilder.AppendLine("[LaunchFlow] Plugin DLL size check failed: " + ex.Message);
					}
					try
					{
						ModTrustDecision modTrustDecision = _modTrustGate.EvaluateForLoading(text);
						logBuilder.AppendLine((modTrustDecision.Mode == ModTrustEnforcement.Off) ? "[LaunchFlow] Plugin signature verification disabled, skipping trust check" : $"[LaunchFlow] Signature trust decision: {modTrustDecision.Result.Status} - {modTrustDecision.Reason}");
						if (!modTrustDecision.Allowed)
						{
							logBuilder.AppendLine("[LaunchFlow] Strict trust mode blocked the DLL, injection cancelled");
							string errorMessage = string.Format("ModTrust_BlockedMsg".GetLocalized(), modTrustDecision.Reason);
							return new LaunchResult
							{
								Success = false,
								ErrorMessage = errorMessage,
								DetailLog = logBuilder.ToString()
							};
						}
					}
					catch (Exception ex2)
					{
						logBuilder.AppendLine("[LaunchFlow] Signature trust check failed: " + ex2.Message);
						result.ErrorMessage = "插件信任检查失败：" + ex2.Message;
						result.DetailLog = logBuilder.ToString();
						return result;
					}
					if (injectionModule == "EXE")
					{
						flag4 = await LaunchViaExeModuleAsync(gameExePath, arguments, logBuilder);
					}
					else
					{
						(bool, string) tuple = await LaunchViaElevatedProcessAsync(gameExePath, text, 0, arguments, logBuilder, cancellationToken);
						(flag4, _) = tuple;
						if (!flag4 && !string.IsNullOrWhiteSpace(tuple.Item2))
						{
							result.ErrorMessage = tuple.Item2;
						}
					}
				}
				else
				{
					flag4 = StartGameNormally(gameExePath, arguments, gamePath, logBuilder);
				}
				if (flag4)
				{
					if (cancellationToken.IsCancellationRequested)
					{
						logBuilder.AppendLine("[LaunchFlow] Launch cancelled by user, cleaning up game processes");
						KillGameProcesses(processNames, gamePath);
						return BuildCancelledResult(logBuilder);
					}
					logBuilder.AppendLine("[LaunchFlow] Game process started, waiting for target PID");
					int gamePid = await WaitGenshinStartAsync(cancellationToken);
					if (cancellationToken.IsCancellationRequested)
					{
						logBuilder.AppendLine("[LaunchFlow] Launch cancelled by user, cleaning up game processes");
						KillGameProcesses(processNames, gamePath);
						return BuildCancelledResult(logBuilder);
					}
					if (gamePid > 0)
					{
						_quickFpsHotkeyService.NotifyGameStarted();
						await CheckAndLaunchFpsOverlayAsync(logBuilder, gamePid);
						await CheckAndLaunchScreenshotServiceAsync(logBuilder, gamePid);
						if (_registrySnapshot.HasSnapshot)
						{
							Task.Run(async delegate
							{
								try
								{
									await Process.GetProcessById(gamePid).WaitForExitAsync();
								}
								catch
								{
								}
								finally
								{
									_registrySnapshot.RestoreSnapshot();
								}
							});
						}
						result.Success = true;
						result.ErrorMessage = "";
					}
					else
					{
						result.Success = false;
						result.ErrorMessage = "LaunchErr_LaunchTimeout".GetLocalized();
					}
				}
				result.DetailLog = logBuilder.ToString();
				return result;
			}
		}
		catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
		{
			if (processNames != null && !string.IsNullOrEmpty(gamePath))
			{
				logBuilder.AppendLine("[LaunchFlow] Launch cancelled by user, cleaning up game processes");
				KillGameProcesses(processNames, gamePath);
			}
			return BuildCancelledResult(logBuilder);
		}
		catch (Exception ex4)
		{
			result.ErrorMessage = string.Format("LaunchErr_FatalError".GetLocalized(), ex4.Message);
			result.DetailLog = $"[LaunchFlow] Unhandled exception: {ex4}";
			return result;
		}
	}

	private LaunchResult BuildCancelledResult(LaunchFlowLog logBuilder)
	{
		logBuilder.AppendLine("[LaunchFlow] Launch cancelled by user, launch flow terminated");
		if (_registrySnapshot.HasSnapshot)
		{
			try
			{
				_registrySnapshot.RestoreSnapshot();
				logBuilder.AppendLine("[LaunchFlow] Registry snapshot restored");
			}
			catch (Exception ex)
			{
				logBuilder.AppendLine("[LaunchFlow] Registry snapshot restore failed: " + ex.Message);
			}
		}
		return new LaunchResult
		{
			Success = false,
			Cancelled = true,
			ErrorMessage = string.Empty,
			DetailLog = logBuilder.ToString()
		};
	}

	private void DisableIncompatiblePlugins(LaunchFlowLog logBuilder)
	{
		try
		{
			foreach (PluginGameVersionEnforcement item in _pluginGameVersionGuard.EnforceAll())
			{
				logBuilder.AppendLine("[LaunchFlow] Plugin '" + item.PluginName + "' disabled: game version '" + item.Status.GameVersion + "' not supported (rule '" + item.Status.DeclaredRule + "')");
			}
		}
		catch (Exception ex)
		{
			logBuilder.AppendLine("[LaunchFlow] Plugin game version check failed: " + ex.Message);
		}
	}

	[DllImport("user32.dll")]
	private static extern nint GetForegroundWindow();

	[DllImport("user32.dll", SetLastError = true)]
	private static extern uint GetWindowThreadProcessId(nint hWnd, out uint lpdwProcessId);

	public bool IsAdministrator()
	{
		using WindowsIdentity ntIdentity = WindowsIdentity.GetCurrent();
		return new WindowsPrincipal(ntIdentity).IsInRole(WindowsBuiltInRole.Administrator);
	}

	private async Task<int> WaitGenshinStartAsync(CancellationToken cancellationToken)
	{
		int timeoutMs = 60000;
		int elapsedMs = 0;
		int delayMs = 1000;
		List<string> processNames = (await GameExeManager.GetExeNamesAsync()).Select(Path.GetFileNameWithoutExtension).ToList();
		while (elapsedMs < timeoutMs)
		{
			if (cancellationToken.IsCancellationRequested)
			{
				return 0;
			}
			try
			{
				await Task.Delay(delayMs, cancellationToken);
			}
			catch (OperationCanceledException)
			{
				return 0;
			}
			elapsedMs += delayMs;
			Process[] processes = Process.GetProcesses();
			foreach (Process process in processes)
			{
				if (processNames.Any((string name) => process.ProcessName.Equals(name, StringComparison.OrdinalIgnoreCase)))
				{
					try
					{
						await Task.Delay(2000, cancellationToken);
					}
					catch (OperationCanceledException)
					{
						return 0;
					}
					return process.Id;
				}
			}
		}
		return 0;
	}

	private void KillGameProcesses(List<string> processNames, string gamePath)
	{
		try
		{
			List<Process> list = new List<Process>();
			foreach (string processName in processNames)
			{
				list.AddRange(Process.GetProcessesByName(processName));
			}
			foreach (Process item in list)
			{
				try
				{
					if (item.HasExited)
					{
						continue;
					}
					if (!string.IsNullOrEmpty(gamePath))
					{
						try
						{
							string text = item.MainModule?.FileName;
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
							goto end_IL_004e;
						}
					}
					item.Kill();
					end_IL_004e:;
				}
				catch
				{
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private bool StartGameNormally(string exePath, string args, string workingDir, LaunchFlowLog log)
	{
		try
		{
			log.AppendLine("[LaunchFlow] Normal launch executable: '" + exePath + "'");
			log.AppendLine("[LaunchFlow] Normal launch arguments omitted for privacy");
			log.AppendLine("[LaunchFlow] Normal launch working directory: '" + workingDir + "'");
			Process.Start(new ProcessStartInfo
			{
				FileName = exePath,
				Arguments = args,
				WorkingDirectory = workingDir,
				UseShellExecute = true
			});
			log.AppendLine("[LaunchFlow] Normal launch process created");
			return true;
		}
		catch (Exception ex)
		{
			log.AppendLine("[LaunchFlow] Normal launch failed: " + ex.Message);
			return false;
		}
	}
}
