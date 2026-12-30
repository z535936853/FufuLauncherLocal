using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Helpers;
using FufuLauncher.Services.Yae.Proto;

namespace FufuLauncher.Services.Yae;

public static class YaeAchievementReader
{
	private static class ExitCode
	{
		public const int Success = 0;

		public const int InvalidConfig = 1;

		public const int GameCreateFailed = 2;

		public const int InjectionFailed = 3;

		public const int NoAchievementData = 4;

		public const int Unexpected = 5;
	}

	public static async Task<YaeUiafResult?> ReadAchievementsAsync(string gameExePath, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (IsGameRunning())
		{
			throw new ApplicationException("Yae_ErrGameRunning".GetLocalized());
		}
		if (!File.Exists(gameExePath))
		{
			throw new ApplicationException("Yae_ErrGameNotFound".GetLocalized());
		}
		string dllPath = ResolveYaeDll() ?? throw new ApplicationException("Yae_ErrDllNotFound".GetLocalized());
		AchievementInfo achievementInfo = await YaeMetadataService.GetMetadataAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		uint gameHash = YaeMetadataService.ComputeGameHash(gameExePath);
		YaeNativeConfiguration nativeConfig = YaeMetadataService.Resolve(achievementInfo, gameHash);
		string cfgFile = Path.Combine(Path.GetTempPath(), $"YaeRead_{Guid.NewGuid():N}.tmp");
		string resultFile = Path.Combine(Path.GetTempPath(), $"YaeResult_{Guid.NewGuid():N}.json");
		string errorFile = Path.Combine(Path.GetTempPath(), $"YaeError_{Guid.NewGuid():N}.err");
		try
		{
			YaeReadConfig.Write(cfgFile, new YaeReadConfig
			{
				GameExePath = gameExePath,
				DllPath = dllPath,
				GameDir = (Path.GetDirectoryName(gameExePath) ?? AppContext.BaseDirectory),
				ResultFilePath = resultFile,
				ErrorFilePath = errorFile,
				NativeConfig = nativeConfig,
				PbInfo = achievementInfo.PbInfo
			});
			string text = Environment.ProcessPath ?? throw new InvalidOperationException("Yae_ErrExePathUnavailable".GetLocalized());
			ProcessStartInfo startInfo = new ProcessStartInfo
			{
				FileName = text,
				Arguments = $"--yae-inject \"{cfgFile}\" --lang \"{ResourceExtensions.CurrentCulture}\"",
				UseShellExecute = true,
				Verb = "runas",
				WorkingDirectory = Path.GetDirectoryName(text)
			};
			Process process;
			try
			{
				process = Process.Start(startInfo);
			}
			catch (Win32Exception ex) when (ex.NativeErrorCode == 1223)
			{
				throw new InvalidOperationException("Yae_ErrElevationCancelled".GetLocalized());
			}
			if (process == null)
			{
				throw new InvalidOperationException("Yae_ErrElevationStartFailed".GetLocalized());
			}
			using (process)
			{
				process.WaitForExit();
				int exitCode = process.ExitCode;
				if (exitCode != 0)
				{
					string text2 = ((!File.Exists(errorFile)) ? string.Empty : (await File.ReadAllTextAsync(errorFile, cancellationToken).ConfigureAwait(continueOnCapturedContext: false)));
					string text3 = text2;
					throw new InvalidOperationException(exitCode switch
					{
						1 => "Yae_ErrInvalidConfig".GetLocalized(), 
						2 => "Yae_ErrGameCreateFailed".GetLocalized(), 
						3 => "Yae_ErrInjectionFailed".GetLocalized(), 
						4 => "Yae_ErrNoData".GetLocalized(), 
						_ => string.Format("Yae_ErrExitCode_Format".GetLocalized(), exitCode), 
					} + (string.IsNullOrEmpty(text3) ? string.Empty : ("\n" + text3)));
				}
			}
			if (!File.Exists(resultFile))
			{
				throw new InvalidOperationException("Yae_ErrNoResultFile".GetLocalized());
			}
			return JsonSerializer.Deserialize<YaeUiafResult>(await File.ReadAllTextAsync(resultFile, cancellationToken).ConfigureAwait(continueOnCapturedContext: false));
		}
		finally
		{
			TryDelete(cfgFile);
			TryDelete(resultFile);
			TryDelete(errorFile);
		}
	}

	public static int RunElevatedInjection(string configFile)
	{
		string errorFilePath = null;
		try
		{
			if (!File.Exists(configFile))
			{
				return 1;
			}
			YaeReadConfig yaeReadConfig = YaeReadConfig.Read(File.ReadAllLines(configFile));
			if (yaeReadConfig == null)
			{
				return 1;
			}
			errorFilePath = yaeReadConfig.ErrorFilePath;
			YaeNamedPipeServer yaeNamedPipeServer = new YaeNamedPipeServer(yaeReadConfig.NativeConfig);
			using YaeGameProcess game = new YaeGameProcess(yaeReadConfig.GameExePath, yaeReadConfig.DllPath);
			yaeNamedPipeServer.AttachGame(game);
			YaeData yaeData = yaeNamedPipeServer.Collect().FirstOrDefault((YaeData d) => d.Kind == YaeCommandKind.ResponseAchievement);
			if (yaeData == null)
			{
				WriteError(errorFilePath, "Yae_ErrNoAchievementData".GetLocalized());
				return 4;
			}
			List<YaeUiafItem> list = YaeAchievementParser.ParseAchievement(yaeData.Payload, yaeReadConfig.PbInfo);
			YaeUiafResult value = new YaeUiafResult
			{
				Info = new YaeUiafInfo
				{
					ExportApp = "FufuLauncher",
					ExportAppVersion = (typeof(YaeAchievementReader).Assembly.GetName().Version?.ToString() ?? "1.0.0"),
					UiafVersion = "v1.1",
					ExportTimestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds()
				},
				List = list
			};
			File.WriteAllText(yaeReadConfig.ResultFilePath, JsonSerializer.Serialize(value, new JsonSerializerOptions
			{
				WriteIndented = true
			}));
			return 0;
		}
		catch (YaeGameCreateException ex)
		{
			WriteError(errorFilePath, ex.Message);
			return 2;
		}
		catch (YaeInjectionException ex2)
		{
			WriteError(errorFilePath, ex2.Message);
			return 3;
		}
		catch (Exception ex3)
		{
			WriteError(errorFilePath, ex3.Message);
			return 5;
		}
	}

	private static bool IsGameRunning()
	{
		if (Process.GetProcessesByName("YuanShen").Length == 0)
		{
			return Process.GetProcessesByName("GenshinImpact").Length != 0;
		}
		return true;
	}

	private static string? ResolveYaeDll()
	{
		return new string[3]
		{
			Path.Combine(AppContext.BaseDirectory, "YaeAchievementLib.dll"),
			Path.Combine(AppContext.BaseDirectory, "runtimes", "win-x64", "native", "YaeAchievementLib.dll"),
			Path.Combine(AppContext.BaseDirectory, "modules", "YaeAchievementLib.dll")
		}.FirstOrDefault(File.Exists);
	}

	private static void WriteError(string? errorFilePath, string message)
	{
		if (string.IsNullOrEmpty(errorFilePath))
		{
			return;
		}
		try
		{
			File.WriteAllText(errorFilePath, message);
		}
		catch
		{
		}
	}

	private static void TryDelete(string path)
	{
		try
		{
			File.Delete(path);
		}
		catch
		{
		}
	}
}
