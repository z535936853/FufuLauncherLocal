using System;

namespace FufuLauncher.Helpers;

public static class LaunchArguments
{
	public const string PredownloadArgument = "--predownload";

	public const string GameUpdateArgument = "--game-update";

	public static LaunchTriggerAction ParseTrigger(string[] args)
	{
		if (args == null || args.Length == 0)
		{
			return LaunchTriggerAction.None;
		}
		foreach (string a in args)
		{
			if (string.Equals(a, "--predownload", StringComparison.OrdinalIgnoreCase))
			{
				return LaunchTriggerAction.Predownload;
			}
			if (string.Equals(a, "--game-update", StringComparison.OrdinalIgnoreCase))
			{
				return LaunchTriggerAction.GameUpdate;
			}
		}
		return LaunchTriggerAction.None;
	}

	public static LaunchTriggerAction ParseTrigger(string? commandLine)
	{
		if (string.IsNullOrWhiteSpace(commandLine))
		{
			return LaunchTriggerAction.None;
		}
		return ParseTrigger(commandLine.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
	}
}
