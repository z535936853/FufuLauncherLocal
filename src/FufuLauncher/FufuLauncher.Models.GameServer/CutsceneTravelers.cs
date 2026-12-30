using System;
using System.Collections.Generic;
using System.IO;
using FufuLauncher.Helpers;

namespace FufuLauncher.Models.GameServer;

internal static class CutsceneTravelers
{
	private static readonly (string Aether, string Lumine)[] SuffixPairs = new(string, string)[2]
	{
		("_Boy", "_Girl"),
		("_PlayerBoy", "_PlayerGirl")
	};

	public static CutsceneTraveler? FindVariant(string filename, IReadOnlySet<string> shippedFiles)
	{
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(filename);
		(string, string)[] suffixPairs = SuffixPairs;
		for (int i = 0; i < suffixPairs.Length; i++)
		{
			(string, string) tuple = suffixPairs[i];
			if (fileNameWithoutExtension.EndsWith(tuple.Item1, StringComparison.OrdinalIgnoreCase))
			{
				string text = fileNameWithoutExtension;
				int length = tuple.Item1.Length;
				if (shippedFiles.Contains(text.Substring(0, text.Length - length) + tuple.Item2 + ".usm"))
				{
					return CutsceneTraveler.Aether;
				}
			}
			if (fileNameWithoutExtension.EndsWith(tuple.Item2, StringComparison.OrdinalIgnoreCase))
			{
				string text = fileNameWithoutExtension;
				int length = tuple.Item2.Length;
				if (shippedFiles.Contains(text.Substring(0, text.Length - length) + tuple.Item1 + ".usm"))
				{
					return CutsceneTraveler.Lumine;
				}
			}
		}
		return null;
	}

	public static string DisplayName(this CutsceneTraveler traveler)
	{
		return $"Cutscene_Traveler_{traveler}".GetLocalized();
	}
}
