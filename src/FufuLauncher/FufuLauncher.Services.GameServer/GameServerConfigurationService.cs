using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using FufuLauncher.Helpers;
using FufuLauncher.Models.GameServer;

namespace FufuLauncher.Services.GameServer;

public sealed class GameServerConfigurationService
{
	public GameServerScheme? TryDetectCurrentScheme(string gameDir)
	{
		bool flag = File.Exists(Path.Combine(gameDir, "YuanShen.exe"));
		bool flag2 = File.Exists(Path.Combine(gameDir, "GenshinImpact.exe"));
		if (!flag && !flag2)
		{
			return null;
		}
		bool isOversea = flag2;
		if (flag && flag2)
		{
			isOversea = !Directory.Exists(Path.Combine(gameDir, "YuanShen_Data"));
		}
		if (!TryReadChannelOptions(gameDir, out var channel, out var subChannel))
		{
			if (!isOversea)
			{
				return GameServerScheme.ChineseOfficialOfficial;
			}
			return GameServerScheme.OverseaOfficialDefault;
		}
		GameServerScheme gameServerScheme = GameServerScheme.Known.FirstOrDefault((GameServerScheme scheme) => scheme.IsOversea == isOversea && scheme.Channel == channel && scheme.SubChannel == subChannel);
		if (gameServerScheme != null)
		{
			return gameServerScheme;
		}
		if (channel == ChannelType.Bili)
		{
			return GameServerScheme.BilibiliDefault;
		}
		if (!isOversea)
		{
			return GameServerScheme.ChineseOfficialOfficial;
		}
		return GameServerScheme.OverseaOfficialDefault;
	}

	public string? TryGetGameVersion(string gameDir)
	{
		if (!new IniFile(Path.Combine(gameDir, "config.ini")).ReadAll().TryGetValue("General", out Dictionary<string, string> value) || !value.TryGetValue("game_version", out var value2))
		{
			return null;
		}
		return value2;
	}

	public void ApplyScheme(string gameDir, GameServerScheme scheme)
	{
		string text = Path.Combine(gameDir, "config.ini");
		string text2 = text + $".{Guid.NewGuid():N}.tmp";
		try
		{
			if (File.Exists(text))
			{
				File.Copy(text, text2);
				File.SetAttributes(text2, FileAttributes.Normal);
			}
			else
			{
				string text3 = Path.Combine(AppPaths.ServerCacheDir, scheme.IsOversea ? "config_oversea.ini" : "config_cn.ini");
				if (!File.Exists(text3) || !TryRestoreConfigBackup(text3, text2))
				{
					File.WriteAllText(text2, BuildNewConfigContent(scheme, TryGetGameVersion(gameDir)));
				}
			}
			UpdateScheme(text2, scheme);
			File.Move(text2, text, overwrite: true);
		}
		finally
		{
			if (File.Exists(text2))
			{
				File.Delete(text2);
			}
		}
	}

	private static void UpdateScheme(string configPath, GameServerScheme scheme)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
		{
			["channel"] = ((int)scheme.Channel).ToString(),
			["sub_channel"] = ((int)scheme.SubChannel).ToString(),
			["cps"] = scheme.Cps
		};
		List<string> list = File.ReadAllLines(configPath).ToList();
		HashSet<string> found = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		bool flag = false;
		int num = -1;
		for (int i = 0; i < list.Count; i++)
		{
			string text = list[i].Trim();
			if (text.StartsWith('[') && text.EndsWith(']'))
			{
				if (flag)
				{
					num = i;
				}
				string text2 = text;
				flag = text2.Substring(1, text2.Length - 1 - 1).Trim().Equals("General", StringComparison.OrdinalIgnoreCase);
				if (flag)
				{
					num = list.Count;
				}
			}
			else
			{
				int num2 = text.IndexOf('=');
				if (flag && num2 > 0 && dictionary.TryGetValue(text.Substring(0, num2).Trim(), out var value))
				{
					string text3 = text.Substring(0, num2).Trim();
					list[i] = text3 + "=" + value;
					found.Add(text3);
				}
			}
		}
		if (num < 0)
		{
			list.Add("[General]");
			num = list.Count;
		}
		list.InsertRange(num, from item in dictionary
			where !found.Contains(item.Key)
			select item.Key + "=" + item.Value);
		File.WriteAllLines(configPath, list, Encoding.UTF8);
	}

	public void BackupConfig(string gameDir, bool isOversea)
	{
		string text = Path.Combine(gameDir, "config.ini");
		if (!File.Exists(text))
		{
			return;
		}
		try
		{
			Directory.CreateDirectory(AppPaths.ServerCacheDir);
			File.Copy(text, Path.Combine(AppPaths.ServerCacheDir, isOversea ? "config_oversea.ini" : "config_cn.ini"), overwrite: true);
		}
		catch
		{
		}
	}

	private bool TryReadChannelOptions(string gameDir, out ChannelType channel, out SubChannelType subChannel)
	{
		channel = ChannelType.Default;
		subChannel = SubChannelType.Default;
		if (!new IniFile(Path.Combine(gameDir, "config.ini")).ReadAll().TryGetValue("General", out Dictionary<string, string> value))
		{
			return false;
		}
		string value2;
		bool num = value.TryGetValue("channel", out value2) && Enum.TryParse<ChannelType>(value2, out channel);
		string value3;
		bool flag = value.TryGetValue("sub_channel", out value3) && Enum.TryParse<SubChannelType>(value3, out subChannel);
		return num || flag;
	}

	private static bool TryRestoreConfigBackup(string backupPath, string configPath)
	{
		try
		{
			File.Copy(backupPath, configPath, overwrite: true);
			File.SetAttributes(configPath, FileAttributes.Normal);
			return true;
		}
		catch
		{
			return false;
		}
	}

	private static string BuildNewConfigContent(GameServerScheme scheme, string? gameVersion)
	{
		string value = (scheme.IsOversea ? "hk4e_global" : "hk4e_cn");
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("[General]");
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(39, 1, stringBuilder2);
		handler.AppendLiteral("uapc={\"");
		handler.AppendFormatted(value);
		handler.AppendLiteral("\":{\"uapc\":\"\"},\"hyp\":{\"uapc\":\"\"}}");
		stringBuilder3.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(8, 1, stringBuilder2);
		handler.AppendLiteral("channel=");
		handler.AppendFormatted((int)scheme.Channel);
		stringBuilder4.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder5 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(12, 1, stringBuilder2);
		handler.AppendLiteral("sub_channel=");
		handler.AppendFormatted((int)scheme.SubChannel);
		stringBuilder5.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder6 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(4, 1, stringBuilder2);
		handler.AppendLiteral("cps=");
		handler.AppendFormatted(scheme.Cps);
		stringBuilder6.AppendLine(ref handler);
		if (!string.IsNullOrEmpty(gameVersion))
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder7 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(13, 1, stringBuilder2);
			handler.AppendLiteral("game_version=");
			handler.AppendFormatted(gameVersion);
			stringBuilder7.AppendLine(ref handler);
		}
		return stringBuilder.ToString();
	}
}
