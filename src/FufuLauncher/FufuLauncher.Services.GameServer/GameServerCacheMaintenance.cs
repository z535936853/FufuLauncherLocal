using System;
using System.IO;
using System.Linq;
using FufuLauncher.Helpers;

namespace FufuLauncher.Services.GameServer;

public static class GameServerCacheMaintenance
{
	public static void CleanLegacyCaches()
	{
		TryCleanLegacyGuidFolders(AppPaths.ServerCacheDir);
		TryCleanLegacyGuidFolders(AppPaths.VerifyCacheDir);
	}

	private static void TryCleanLegacyGuidFolders(string root)
	{
		try
		{
			if (!Directory.Exists(root))
			{
				return;
			}
			string[] directories = Directory.GetDirectories(root);
			foreach (string path in directories)
			{
				string fileName = Path.GetFileName(path);
				if (fileName.Length == 32 && fileName.All(char.IsAsciiHexDigit))
				{
					Directory.Delete(path, recursive: true);
				}
			}
		}
		catch (Exception)
		{
		}
	}
}
