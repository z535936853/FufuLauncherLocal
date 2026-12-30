using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Win32;

namespace FufuLauncher.Helpers;

public static class GamePathFinder
{
	public static async Task<string?> FindGamePathAsync()
	{
		try
		{
			List<string> list = await GameExeManager.GetExeNamesAsync();
			using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\miHoYo\\HYP\\1_1\\hk4e_cn"))
			{
				if (registryKey != null)
				{
					string text = registryKey.GetValue("GameInstallPath")?.ToString();
					if (!string.IsNullOrEmpty(text))
					{
						foreach (string item in list)
						{
							string path = Path.Combine(text, item);
							if (File.Exists(path))
							{
								return Path.GetDirectoryName(path);
							}
							string path2 = Path.Combine(text, "Genshin Impact Game", item);
							if (File.Exists(path2))
							{
								return Path.GetDirectoryName(path2);
							}
						}
					}
				}
			}
			string[] array = new string[6] { "C:\\Program Files\\Genshin Impact\\Genshin Impact Game", "D:\\Program Files\\Genshin Impact\\Genshin Impact Game", "E:\\Program Files\\Genshin Impact\\Genshin Impact Game", "C:\\Genshin Impact\\Genshin Impact Game", "D:\\Genshin Impact\\Genshin Impact Game", "E:\\Genshin Impact\\Genshin Impact Game" };
			foreach (string path3 in array)
			{
				foreach (string item2 in list)
				{
					string path4 = Path.Combine(path3, item2);
					if (File.Exists(path4))
					{
						return Path.GetDirectoryName(path4);
					}
				}
			}
		}
		catch (Exception)
		{
		}
		return null;
	}
}
