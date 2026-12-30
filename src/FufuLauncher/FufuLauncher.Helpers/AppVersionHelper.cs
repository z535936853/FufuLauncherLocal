using System;
using System.Reflection;

namespace FufuLauncher.Helpers;

public static class AppVersionHelper
{
	public const string PreReleaseSuffix = "Pre-release";

	public static readonly string FullVersion = ReadFullVersion();

	public static readonly string NumericVersion = StripPreReleaseSuffix(FullVersion);

	public static bool IsPreviewBuild => FullVersion.Contains("Pre-release", StringComparison.OrdinalIgnoreCase);

	public static string StripPreReleaseSuffix(string? version)
	{
		if (string.IsNullOrWhiteSpace(version))
		{
			return string.Empty;
		}
		string text = version.Trim();
		if (text.EndsWith("Pre-release", StringComparison.OrdinalIgnoreCase))
		{
			text = text.Substring(0, text.Length - "Pre-release".Length).Trim();
		}
		return text;
	}

	public static bool TryParseVersion(string? input, out Version version)
	{
		if (!Version.TryParse(StripPreReleaseSuffix(input), out Version result) || result == null)
		{
			version = new Version(0, 0, 0, 0);
			return false;
		}
		version = result;
		return true;
	}

	public static bool IsNewerVersion(string candidateVersion, string baselineVersion)
	{
		if (!TryParseVersion(candidateVersion, out Version version) || !TryParseVersion(baselineVersion, out Version version2))
		{
			return false;
		}
		return version > version2;
	}

	private static string ReadFullVersion()
	{
		string result = Assembly.GetEntryAssembly()?.GetName().Version?.ToString() ?? "1.0.0.0";
		try
		{
			string text = Assembly.GetEntryAssembly()?.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;
			if (!string.IsNullOrWhiteSpace(text))
			{
				int num = text.IndexOf('+');
				if (num >= 0)
				{
					text = text.Substring(0, num);
				}
				string text2 = text.Trim();
				if (!string.IsNullOrEmpty(text2))
				{
					return text2;
				}
			}
		}
		catch
		{
		}
		return result;
	}
}
