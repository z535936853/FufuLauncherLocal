using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using FufuLauncher.Services.GameServer;

namespace FufuLauncher.Services;

public class GameConfigService : IGameConfigService
{
	private const string SettingsKey = "GameInstallationPath";

	private readonly ILocalSettingsService _localSettingsService;

	private readonly GameServerConfigurationService _gameServerConfigurationService;

	public GameConfigService(ILocalSettingsService localSettingsService, GameServerConfigurationService gameServerConfigurationService)
	{
		_localSettingsService = localSettingsService;
		_gameServerConfigurationService = gameServerConfigurationService;
	}

	public async Task<GameConfig?> LoadGameConfigAsync(string gamePath)
	{
		if (string.IsNullOrEmpty(gamePath) || !Directory.Exists(gamePath))
		{
			return null;
		}
		try
		{
			GameConfig config = new GameConfig
			{
				GamePath = gamePath
			};
			string text = Path.Combine(gamePath, "config.ini");
			if (!File.Exists(text))
			{
				text = Directory.GetFiles(gamePath, "config.ini", SearchOption.AllDirectories).FirstOrDefault();
			}
			if (text != null && File.Exists(text))
			{
				string text2 = (await File.ReadAllTextAsync(text)).Split('\n').FirstOrDefault((string line) => line.StartsWith("game_version=", StringComparison.OrdinalIgnoreCase));
				if (text2 != null)
				{
					string[] array = text2.Split('=', 2);
					if (array.Length > 1)
					{
						config.Version = array[1].Trim();
					}
				}
			}
			else
			{
				config.Version = "Msg_VersionInfoNotFound".GetLocalized();
			}
			config.ServerType = _gameServerConfigurationService.TryDetectCurrentScheme(gamePath)?.DisplayName ?? "Status_Unknown".GetLocalized();
			config.DirectorySize = CalculateDirectorySize(gamePath);
			return config;
		}
		catch
		{
			return null;
		}
	}

	public async Task SaveGamePathAsync(string gamePath)
	{
		await _localSettingsService.SaveSettingAsync("GameInstallationPath", gamePath);
	}

	public async Task<string?> GetSavedGamePathAsync()
	{
		return (await _localSettingsService.ReadSettingAsync("GameInstallationPath"))?.ToString();
	}

	private string CalculateDirectorySize(string path)
	{
		try
		{
			long num = Directory.GetFiles(path, "*.*", SearchOption.AllDirectories).Sum((string file) => new FileInfo(file).Length);
			return (num >= 1048576) ? ((num < 1073741824) ? $"{(double)num / 1048576.0:F2} MB" : $"{(double)num / 1073741824.0:F2} GB") : ((num < 1024) ? $"{num} Bytes" : $"{(double)num / 1024.0:F2} KB");
		}
		catch
		{
			return "Msg_CannotCalculate".GetLocalized();
		}
	}
}
