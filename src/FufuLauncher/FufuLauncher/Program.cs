using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Threading;
using FufuLauncher.Helpers;
using FufuLauncher.Services;
using FufuLauncher.Services.CodeSigning;
using FufuLauncher.ViewModels;
using Microsoft.Data.Sqlite;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.Windows.AppLifecycle;
using Windows.System.UserProfile;

namespace FufuLauncher;

public static class Program
{
	[DllImport("user32.dll", CharSet = CharSet.Unicode)]
	private static extern int MessageBox(nint hWnd, string text, string caption, uint type);

	[STAThread]
	private static void Main(string[] args)
	{
		if (args.Length != 0 && string.Equals(args[0], "--elevated-inject", StringComparison.OrdinalIgnoreCase))
		{
			AppPaths.EnsureDirectories();
			InitializeSubprocessLanguage(args);
			RunElevatedInjection(args);
			return;
		}
		if (args.Any((string x) => x.StartsWith("--", StringComparison.Ordinal) && x.Contains("inject", StringComparison.OrdinalIgnoreCase)))
		{
			return;
		}
		if (TrustCertCli.IsTrustCertCommand(args))
		{
			InitializeSubprocessLanguage(args);
			Environment.Exit(TrustCertCli.Run(StripLanguageArgs(args)));
			return;
		}
		if (TrustCertCli.IsTrustDiagCommand(args))
		{
			InitializeSubprocessLanguage(args);
			Environment.Exit(TrustCertCli.RunDiagnostics(StripLanguageArgs(args)));
			return;
		}
		HttpClient.DefaultProxy = new LocalNetworkPolicy(HttpClient.DefaultProxy);
		bool flag = ((ReadOnlySpan<string>)args).Contains("--backup-local-data");
		try
		{
			using Mutex mutex = new Mutex(initiallyOwned: false, "Local\\FufuLauncher.ProfileMigration");
			try
			{
				if (!mutex.WaitOne(TimeSpan.FromSeconds(30.0)))
				{
					throw new IOException("已有迁移任务。");
				}
			}
			catch (AbandonedMutexException)
			{
			}
			try
			{
				LocalProfile.Prepare(flag);
			}
			finally
			{
				mutex.ReleaseMutex();
			}
			if (flag)
			{
				return;
			}
		}
		catch (Exception ex2)
		{
			if (!flag)
			{
				MessageBox(IntPtr.Zero, ex2.Message, "芙芙启动器 · 数据迁移失败", 16u);
			}
			Environment.ExitCode = 2;
			return;
		}
		string key = (LocalProfile.Preview ? "FufuLauncher.Local.Preview" : "FufuLauncher.Local");
		if (args.Length != 0 && string.Equals(args[0], "restart", StringComparison.OrdinalIgnoreCase))
		{
			int num = 0;
			while (num < 50)
			{
				AppInstance appInstance = AppInstance.FindOrRegisterForKey(key);
				if (!appInstance.IsCurrent)
				{
					appInstance.UnregisterKey();
					Thread.Sleep(100);
					num++;
					continue;
				}
				goto IL_01b3;
			}
		}
		AppInstance appInstance2 = AppInstance.FindOrRegisterForKey(key);
		if (!appInstance2.IsCurrent)
		{
			AppActivationArguments activatedEventArgs = AppInstance.GetCurrent().GetActivatedEventArgs();
			appInstance2.RedirectActivationToAsync(activatedEventArgs).AsTask().Wait();
			return;
		}
		goto IL_01b3;
		IL_01b3:
		Application.Start(delegate
		{
			SynchronizationContext.SetSynchronizationContext(new DispatcherQueueSynchronizationContext(DispatcherQueue.GetForCurrentThread()));
			new App();
		});
	}

	private static void RunElevatedInjection(string[] args)
	{
		int exitCode = 1;
		try
		{
			if (args.Length < 2)
			{
				return;
			}
			string gamePath = args[1];
			LauncherService launcherService = new LauncherService();
			int num = Array.IndexOf(args, "--", 2);
			string text;
			string commandLineArgs2;
			if (num == -1 && TryParseLegacyElevatedInjection(args, out string dllPath, out string commandLineArgs))
			{
				text = (string.IsNullOrEmpty(dllPath) ? ResolveInjectDllPath(launcherService) : dllPath);
				commandLineArgs2 = commandLineArgs;
			}
			else
			{
				if (num == -1)
				{
					return;
				}
				foreach (string item in PluginInjectionGuard.QuarantineRootStrayFiles())
				{
					_ = item;
				}
				IReadOnlyList<PluginDllConflict> readOnlyList = PluginInjectionGuard.FindDuplicateDllNames(PluginConflictSettings.Read());
				if (readOnlyList.Count > 0)
				{
					MessageBox(IntPtr.Zero, PluginInjectionGuard.BuildConflictReport(readOnlyList), "PluginDllConflict_Title".GetLocalized(), 48u);
					exitCode = 4;
					return;
				}
				text = ResolveInjectDllPath(launcherService);
				for (int i = 2; i < num; i++)
				{
					if (string.Equals(args[i], "--preset", StringComparison.OrdinalIgnoreCase) && i + 1 < num)
					{
						ApplyPreset(args[++i], Path.GetDirectoryName(text) ?? string.Empty);
					}
				}
				commandLineArgs2 = string.Join(" ", from argument in args.Skip(num + 1)
					select GameLauncherService.QuoteArgument(argument));
			}
			try
			{
				ModTrustDecision modTrustDecision = new ModTrustGate(new CodeSigningTrustService()).EvaluateForLoading(text);
				if (!modTrustDecision.Allowed)
				{
					MessageBox(IntPtr.Zero, string.Format("ModTrust_BlockedMsg".GetLocalized(), modTrustDecision.Reason), "ModTrust_BlockedTitle".GetLocalized(), 48u);
					exitCode = 3;
					return;
				}
			}
			catch (Exception ex)
			{
				ElevatedInjectionResultFile.Write("插件信任检查失败：" + ex.Message);
				exitCode = 3;
				return;
			}
			string errorMessage;
			int processId;
			int num2 = launcherService.LaunchGameAndInject(gamePath, text, commandLineArgs2, out errorMessage, out processId);
			if (num2 != 0)
			{
				string text2 = string.Format("Program_InjectionFailed".GetLocalized(), errorMessage, num2);
				ElevatedInjectionResultFile.Write(text2);
				MessageBox(IntPtr.Zero, text2, "Program_ErrorTitle".GetLocalized(), 16u);
			}
			exitCode = ((num2 != 0) ? 1 : 0);
		}
		catch (Exception ex2)
		{
			string text3 = string.Format("Program_InjectionException".GetLocalized(), ex2.Message);
			ElevatedInjectionResultFile.Write(text3);
			MessageBox(IntPtr.Zero, text3, "Program_ErrorTitle".GetLocalized(), 16u);
		}
		finally
		{
			Environment.Exit(exitCode);
		}
	}

	private static bool TryParseLegacyElevatedInjection(string[] args, out string dllPath, out string commandLineArgs)
	{
		dllPath = string.Empty;
		commandLineArgs = string.Empty;
		if (args.Length != 5 || !int.TryParse(args[3], out var _) || (!string.IsNullOrEmpty(args[2]) && !string.Equals(Path.GetExtension(args[2]), ".dll", StringComparison.OrdinalIgnoreCase)))
		{
			return false;
		}
		dllPath = args[2];
		commandLineArgs = args[4];
		return true;
	}

	private static string ResolveInjectDllPath(LauncherService launcher)
	{
		bool isLightweightMode = ReadIsLightweightMode();
		return PluginInjectionResolver.ResolvePrimaryDllPath(LightweightPluginService.PluginsDir, isLightweightMode, launcher.GetDefaultDllPath(), PluginGameVersionGuard.IsPluginUsable);
	}

	private static bool ReadIsLightweightMode()
	{
		try
		{
			string localSettingsDb = AppPaths.LocalSettingsDb;
			if (!File.Exists(localSettingsDb))
			{
				return false;
			}
			using SqliteConnection sqliteConnection = new SqliteConnection(new SqliteConnectionStringBuilder
			{
				DataSource = localSettingsDb,
				Mode = SqliteOpenMode.ReadOnly
			}.ToString());
			sqliteConnection.Open();
			using SqliteCommand sqliteCommand = sqliteConnection.CreateCommand();
			sqliteCommand.CommandText = "SELECT \"Value\" FROM \"Settings\" WHERE \"Key\" = $key LIMIT 1;";
			sqliteCommand.Parameters.AddWithValue("$key", "IsLightweightMode");
			if (sqliteCommand.ExecuteScalar() is string raw)
			{
				return PluginInjectionResolver.ParseBoolSetting(raw);
			}
		}
		catch (Exception)
		{
		}
		return false;
	}

	private static void ApplyPreset(string presetId, string pluginDirectory)
	{
		string fallbackPresetsRootDir = Path.Combine(AppPaths.RootDir, "Data", "PluginPresets");
		_ = PluginInjectionResolver.TryApplyPreset(presetId, pluginDirectory, LightweightPluginService.PluginsDir, AppPaths.PluginPresetsDir, fallbackPresetsRootDir, delegate(string iniPath, Dictionary<string, Dictionary<string, string>> dict)
		{
			new IniFile(iniPath).UpdateMultiple(dict);
		}).Applied;
	}

	private static void InitializeSubprocessLanguage(string[] args)
	{
		try
		{
			for (int i = 0; i < args.Length - 1; i++)
			{
				if (string.Equals(args[i], "--lang", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(args[i + 1]))
				{
					string text = args[i + 1].Trim();
					if (text.Length >= 2)
					{
						ResourceExtensions.SetLanguage(text);
						return;
					}
				}
			}
			AppLanguage language = AppLanguage.Default;
			string localSettingsDb = AppPaths.LocalSettingsDb;
			if (File.Exists(localSettingsDb))
			{
				using SqliteConnection sqliteConnection = new SqliteConnection(new SqliteConnectionStringBuilder
				{
					DataSource = localSettingsDb,
					Mode = SqliteOpenMode.ReadOnly
				}.ToString());
				sqliteConnection.Open();
				using SqliteCommand sqliteCommand = sqliteConnection.CreateCommand();
				sqliteCommand.CommandText = "SELECT \"Value\" FROM \"Settings\" WHERE \"Key\" = 'AppLanguage' LIMIT 1;";
				if (sqliteCommand.ExecuteScalar() is string text2 && int.TryParse(text2.Trim().Trim('"'), out var result))
				{
					language = (AppLanguage)result;
				}
			}
			ResourceExtensions.SetLanguage(LanguagePreferenceResolver.Resolve(language, GlobalizationPreferences.Languages));
		}
		catch
		{
		}
	}

	private static string[] StripLanguageArgs(string[] args)
	{
		List<string> list = new List<string>(args.Length);
		for (int i = 0; i < args.Length; i++)
		{
			if (string.Equals(args[i], "--lang", StringComparison.OrdinalIgnoreCase))
			{
				if (i + 1 < args.Length)
				{
					i++;
				}
			}
			else
			{
				list.Add(args[i]);
			}
		}
		return list.ToArray();
	}
}
