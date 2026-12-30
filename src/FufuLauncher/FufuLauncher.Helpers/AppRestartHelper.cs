using System;
using System.Diagnostics;

namespace FufuLauncher.Helpers;

public static class AppRestartHelper
{
	private const string RestartArgument = "restart";

	public static bool TryRestart(bool asAdministrator = false)
	{
		try
		{
			string processPath = Environment.ProcessPath;
			if (string.IsNullOrEmpty(processPath))
			{
				return false;
			}
			Process process = new Process();
			process.StartInfo = new ProcessStartInfo
			{
				FileName = processPath,
				Arguments = "restart",
				Verb = (asAdministrator ? "runas" : string.Empty),
				UseShellExecute = true
			};
			process.Start();
			Environment.Exit(0);
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}
}
