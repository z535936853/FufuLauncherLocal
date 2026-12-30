using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using FufuLauncher.Helpers;

namespace FufuLauncher.Models.GameServer;

internal static class CutsceneNames
{
	private sealed record Catalog(string GameVersion, ChapterEntry[] Chapters, int Revision = 0, Dictionary<string, VoiceGroupEntry>? VoiceGroups = null);

	private sealed record ChapterEntry(string Category, Dictionary<string, string> Titles, JsonElement Scenes, string? ReleaseVersion = null, int QuestChapterId = 0, int MainQuestId = 0);

	private sealed record VoiceGroupEntry(string[]? Packages, string[]? Videos, VoiceQuestEntry[]? Quests);

	private sealed record VoiceQuestEntry(int Id, int ChapterId = 0);

	private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
	{
		PropertyNameCaseInsensitive = true
	};

	private static readonly string[] TravelerSuffixes = new string[4] { "_PlayerBoy", "_PlayerGirl", "_Boy", "_Girl" };

	internal static string CanonicalSceneKey(string filename)
	{
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(filename);
		string[] travelerSuffixes = TravelerSuffixes;
		foreach (string text in travelerSuffixes)
		{
			if (fileNameWithoutExtension.EndsWith(text, StringComparison.OrdinalIgnoreCase))
			{
				string text2 = fileNameWithoutExtension;
				int length = text.Length;
				return text2.Substring(0, text2.Length - length);
			}
		}
		return fileNameWithoutExtension;
	}

	public static string Localize(IReadOnlyDictionary<string, string> titles)
	{
		string key = ResourceExtensions.CurrentCulture ?? "zh-CN";
		return titles.GetValueOrDefault(key) ?? titles.GetValueOrDefault("en-US") ?? titles["zh-CN"];
	}

	public static CutsceneNameCatalog Read(Stream source)
	{
		Catalog catalog = JsonSerializer.Deserialize<Catalog>(source, JsonOptions) ?? throw new InvalidDataException("Cutscene name catalog is empty.");
		if (Version.TryParse(catalog.GameVersion, out Version result) && result.Build >= 0 && result.Revision < 0 && catalog.Revision >= 0)
		{
			ChapterEntry[] chapters = catalog.Chapters;
			if (chapters != null && chapters.Length > 0)
			{
				Dictionary<string, CutsceneName> dictionary = new Dictionary<string, CutsceneName>(StringComparer.OrdinalIgnoreCase);
				Dictionary<int, CutsceneChapter> dictionary2 = new Dictionary<int, CutsceneChapter>();
				Dictionary<int, CutsceneChapter> dictionary3 = new Dictionary<int, CutsceneChapter>();
				chapters = catalog.Chapters;
				foreach (ChapterEntry chapterEntry in chapters)
				{
					if ((object)chapterEntry == null || !Enum.TryParse<CutsceneCategory>(chapterEntry.Category, out var result2) || !Enum.IsDefined(result2) || chapterEntry.QuestChapterId < 0 || chapterEntry.MainQuestId < 0 || !HasTitles(chapterEntry.Titles) || chapterEntry.Scenes.ValueKind != JsonValueKind.Object)
					{
						throw new InvalidDataException("Invalid cutscene chapter.");
					}
					Version result3 = null;
					if (chapterEntry.ReleaseVersion != null && !Version.TryParse(chapterEntry.ReleaseVersion, out result3))
					{
						throw new InvalidDataException("Invalid cutscene chapter release version.");
					}
					result2 = CutsceneChapter.GetCategoryOverride(chapterEntry.QuestChapterId) ?? result2;
					CutsceneChapter cutsceneChapter = new CutsceneChapter(result2, string.Empty, "", chapterEntry.Titles, result3, chapterEntry.QuestChapterId);
					if (chapterEntry.QuestChapterId > 0)
					{
						dictionary2.TryAdd(chapterEntry.QuestChapterId, cutsceneChapter);
					}
					if (chapterEntry.MainQuestId > 0)
					{
						dictionary3.TryAdd(chapterEntry.MainQuestId, cutsceneChapter);
					}
					foreach (JsonProperty item in chapterEntry.Scenes.EnumerateObject())
					{
						if (item.Name.Length == 0 || item.Name.Any((char c) => !char.IsAsciiLetterOrDigit(c) && c != '_' && c != '-'))
						{
							throw new InvalidDataException("Invalid cutscene filename key.");
						}
						Dictionary<string, string> dictionary4 = item.Value.Deserialize<Dictionary<string, string>>(JsonOptions);
						if (dictionary4 == null || !HasTitles(dictionary4) || !dictionary.TryAdd(item.Name, new CutsceneName(cutsceneChapter, dictionary4)))
						{
							throw new InvalidDataException("Invalid or duplicate cutscene entry.");
						}
					}
				}
				if (dictionary.Count == 0)
				{
					throw new InvalidDataException("Cutscene name catalog is empty.");
				}
				return new CutsceneNameCatalog(result, catalog.Revision, dictionary, dictionary2, dictionary3, ParseVoiceGroups(catalog.VoiceGroups));
			}
		}
		throw new InvalidDataException("Invalid cutscene catalog version or chapters.");
	}

	private static IReadOnlyDictionary<string, CutsceneVoiceGroup> ParseVoiceGroups(Dictionary<string, VoiceGroupEntry>? rawGroups)
	{
		Dictionary<string, CutsceneVoiceGroup> dictionary = new Dictionary<string, CutsceneVoiceGroup>(StringComparer.OrdinalIgnoreCase);
		if (rawGroups == null)
		{
			return dictionary;
		}
		foreach (var (text2, voiceGroupEntry2) in rawGroups)
		{
			if (string.IsNullOrWhiteSpace(text2) || (object)voiceGroupEntry2 == null)
			{
				continue;
			}
			string[] packages = voiceGroupEntry2.Packages;
			if (packages == null || packages.Length <= 0)
			{
				continue;
			}
			string[] array = (from p in voiceGroupEntry2.Packages
				where !string.IsNullOrWhiteSpace(p)
				select p.Trim().Replace('\\', '/').TrimStart('/')).Distinct<string>(StringComparer.OrdinalIgnoreCase).ToArray();
			if (array.Length != 0)
			{
				string[] videos = (from v in voiceGroupEntry2.Videos ?? Array.Empty<string>()
					where !string.IsNullOrWhiteSpace(v)
					select Path.GetFileName(v.Trim().Replace('\\', '/'))).Distinct<string>(StringComparer.OrdinalIgnoreCase).ToArray();
				CutsceneVoiceQuestRef[] quests = (from q in voiceGroupEntry2.Quests ?? Array.Empty<VoiceQuestEntry>()
					where (object)q != null && q.Id > 0
					select new CutsceneVoiceQuestRef(q.Id, Math.Max(0, q.ChapterId))).ToArray();
				dictionary[text2.Trim()] = new CutsceneVoiceGroup(text2.Trim(), array, videos, quests);
			}
		}
		return dictionary;
	}

	private static bool HasTitles(Dictionary<string, string>? titles)
	{
		if (titles != null && !string.IsNullOrWhiteSpace(titles.GetValueOrDefault("zh-CN")))
		{
			return titles.Values.All((string title) => !string.IsNullOrWhiteSpace(title));
		}
		return false;
	}
}
