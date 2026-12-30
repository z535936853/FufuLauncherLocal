using System;
using System.Diagnostics;
using System.IO;
using Microsoft.Win32;

namespace FufuLauncher.Views;

public static class AnnouncementLauncher
{
	private const string EdgeAppPathKey = "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\App Paths\\msedge.exe";

	private const string EdgeExecutableRelativePath = "Microsoft\\Edge\\Application\\msedge.exe";

	private static RegistryView[] CandidateRegistryViews
	{
		get
		{
			if (Environment.Is64BitOperatingSystem)
			{
				return new RegistryView[2]
				{
					RegistryView.Registry64,
					RegistryView.Registry32
				};
			}
			return new RegistryView[1] { RegistryView.Registry32 };
		}
	}

	public static bool Open(string url)
	{
		if (!Uri.TryCreate(url, UriKind.Absolute, out Uri result) || (result.Scheme != Uri.UriSchemeHttp && result.Scheme != Uri.UriSchemeHttps))
		{
			return false;
		}
		if (!TryOpenWithEdge(result))
		{
			return OpenWithDefaultBrowser(result);
		}
		return true;
	}

	private static bool TryOpenWithEdge(Uri uri)
	{
		string text = ResolveEdgePath();
		if (text == null)
		{
			return false;
		}
		try
		{
			return Process.Start(new ProcessStartInfo(text)
			{
				UseShellExecute = false,
				ArgumentList = { uri.AbsoluteUri }
			}) != null;
		}
		catch (Exception)
		{
			return false;
		}
	}

	private static bool OpenWithDefaultBrowser(Uri uri)
	{
		try
		{
			return Process.Start(new ProcessStartInfo(uri.AbsoluteUri)
			{
				UseShellExecute = true
			}) != null;
		}
		catch (Exception)
		{
			return false;
		}
	}

	private static string? ResolveEdgePath()
	{
		return FindEdgeInRegistry() ?? FindEdgeInInstallRoots();
	}

	private static string? FindEdgeInRegistry()
	{
		RegistryHive[] array = new RegistryHive[2]
		{
			RegistryHive.CurrentUser,
			RegistryHive.LocalMachine
		};
		foreach (RegistryHive hKey in array)
		{
			RegistryView[] candidateRegistryViews = CandidateRegistryViews;
			foreach (RegistryView view in candidateRegistryViews)
			{
				using RegistryKey registryKey = RegistryKey.OpenBaseKey(hKey, view);
				using RegistryKey registryKey2 = registryKey.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\App Paths\\msedge.exe");
				if (registryKey2?.GetValue(null) is string text && File.Exists(text))
				{
					return text;
				}
			}
		}
		return null;
	}

	private static string? FindEdgeInInstallRoots()
	{
		string[] array = new string[3]
		{
			Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),
			Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
			Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)
		};
		for (int i = 0; i < array.Length; i++)
		{
			string text = Path.Combine(array[i], "Microsoft\\Edge\\Application\\msedge.exe");
			if (File.Exists(text))
			{
				return text;
			}
		}
		return null;
	}
}
