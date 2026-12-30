using System;
using System.IO;

namespace FufuLauncher.Helpers;

public static class PluginFolderHelper
{
	public static void CheckAndCreatePluginsFolder()
	{
		try
		{
			string path = Path.Combine(AppContext.BaseDirectory, "Plugins");
			if (!Directory.Exists(path))
			{
				Directory.CreateDirectory(path);
			}
		}
		catch (Exception)
		{
		}
	}
}
