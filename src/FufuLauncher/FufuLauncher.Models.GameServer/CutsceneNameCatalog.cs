using System;
using System.Collections.Generic;
using System.IO;

namespace FufuLauncher.Models.GameServer;

internal sealed record CutsceneNameCatalog(Version GameVersion, int Revision, IReadOnlyDictionary<string, CutsceneName> Entries, IReadOnlyDictionary<int, CutsceneChapter> Chapters, IReadOnlyDictionary<int, CutsceneChapter> MainQuestChapters, IReadOnlyDictionary<string, CutsceneVoiceGroup> VoiceGroups)
{
	public bool IsNewerThan(CutsceneNameCatalog other)
	{
		if (!(GameVersion > other.GameVersion))
		{
			if (GameVersion == other.GameVersion)
			{
				return Revision > other.Revision;
			}
			return false;
		}
		return true;
	}

	public CutsceneName? FindByFilename(string filename)
	{
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(filename);
		return Entries.GetValueOrDefault(fileNameWithoutExtension) ?? Entries.GetValueOrDefault(CutsceneNames.CanonicalSceneKey(filename));
	}

	public CutsceneChapter? FindChapter(CutsceneVoiceQuestRef quest)
	{
		return Chapters.GetValueOrDefault(quest.ChapterId) ?? MainQuestChapters.GetValueOrDefault(quest.Id);
	}
}
