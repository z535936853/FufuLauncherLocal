using System;
using System.Diagnostics;

namespace FufuLauncher.Helpers;

public static class SettingsLog
{
	public static bool Verbose { get; set; } = ReadVerboseFromEnvironment();

	private static bool ReadVerboseFromEnvironment()
	{
		try
		{
			string environmentVariable = Environment.GetEnvironmentVariable("FUFU_SETTINGS_VERBOSE");
			return string.Equals(environmentVariable, "1", StringComparison.Ordinal) || string.Equals(environmentVariable, "true", StringComparison.OrdinalIgnoreCase);
		}
		catch
		{
			return false;
		}
	}

	[Conditional("DEBUG")]
	public static void Write(string message)
	{
		_ = Verbose;
	}
}
