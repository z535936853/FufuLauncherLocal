using System;
using System.Buffers;
using System.Buffers.Text;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using System.Text.RegularExpressions.Generated;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Constants;
using FufuLauncher.Helpers;
using FufuLauncher.Models.GameServer;
using FufuLauncher.Protobuf;
using FufuLauncher.Services.PluginMirror;

namespace FufuLauncher.Services.GameServer;

internal static class CutsceneCatalogUpdater
{
	internal sealed record QuestInfo(int Id, int ResId, int ChapterId, int Series, string? Type, ulong TitleHash);

	internal sealed record ChapterMeta(int Id, string? QuestType, int CityId, ulong TitleHash, ulong NumHash, ulong ImageTitleHash);

	internal sealed record ResourceCollectionEntry(IReadOnlyList<string> Packages, IReadOnlyList<string> Videos);

	private sealed record QuestTables(Dictionary<string, ResourceCollectionEntry> Resources, Dictionary<int, ChapterMeta> Chapters, List<QuestInfo> Quests, Dictionary<int, SubquestInfo> Subquests);

	private sealed record SubquestInfo(int MainId, ulong TitleHash);

	private sealed record VideoQuestMatch(CutsceneVoiceQuestRef Quest, ulong TitleHash, ulong MainTitleHash, bool ConfirmedByResource);

	private sealed record PendingScene(string Filename, CutsceneVoiceQuestRef? Quest, JsonNode? CuratedTitles = null, ulong TitleHash = 0uL, ulong MainTitleHash = 0uL);

	private sealed class CatalogMerge
	{
		private readonly JsonObject _published;

		private readonly JsonObject? _cached;

		private readonly Dictionary<int, ChapterMeta> _chapterMeta;

		private readonly Dictionary<int, QuestInfo> _questsById;

		private readonly ILookup<int, QuestInfo> _questsByChapter;

		private readonly List<JsonObject> _chapters = new List<JsonObject>();

		private readonly Dictionary<(int ChapterId, int QuestId), JsonObject> _chapterIndex = new Dictionary<(int, int), JsonObject>();

		private readonly HashSet<string> _seenScenes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

		private readonly Dictionary<(int ChapterId, int QuestId), CutsceneVoiceQuestRef> _chaptersToResolve = new Dictionary<(int, int), CutsceneVoiceQuestRef>();

		private readonly Dictionary<string, PendingScene> _scenesToAdd = new Dictionary<string, PendingScene>(StringComparer.OrdinalIgnoreCase);

		private readonly IReadOnlyList<CutsceneVoiceGroup> _groups;

		private readonly Dictionary<string, VideoQuestMatch> _videoQuests;

		public CatalogMerge(JsonObject published, byte[]? cachedBytes, QuestTables tables, IReadOnlySet<string> liveVideos)
		{
			_published = published;
			_cached = ((cachedBytes != null) ? ParseCatalogRoot(cachedBytes) : null);
			_chapterMeta = tables.Chapters;
			_questsById = tables.Quests.ToDictionary((QuestInfo q) => q.Id);
			_questsByChapter = tables.Quests.ToLookup((QuestInfo questInfo) => questInfo.ChapterId);
			_groups = BuildVoiceGroups(tables.Resources, tables.Quests);
			string[] array = liveVideos.Concat(_groups.SelectMany((CutsceneVoiceGroup group) => group.Videos)).Order<string>(StringComparer.OrdinalIgnoreCase).ToArray();
			_videoQuests = BuildVideoQuestIndex(array, _groups, _questsById, tables.Subquests);
			AddExistingChapters(_published, isPublished: true);
			if (_cached != null)
			{
				AddExistingChapters(_cached, isPublished: false);
			}
			foreach (CutsceneVoiceGroup item in _groups.Where((CutsceneVoiceGroup group) => group.Packages.Count > 0))
			{
				bool flag = item.Quests.Any((CutsceneVoiceQuestRef cutsceneVoiceQuestRef) => cutsceneVoiceQuestRef.ChapterId > 0);
				foreach (CutsceneVoiceQuestRef quest2 in item.Quests)
				{
					if (quest2.ChapterId > 0 || !flag)
					{
						AddQuestChapter(quest2);
					}
				}
			}
			string[] array2 = array;
			foreach (string text in array2)
			{
				string text2 = CutsceneNames.CanonicalSceneKey(text);
				if (IsValidSceneKey(text2) && text.EndsWith(".usm", StringComparison.OrdinalIgnoreCase) && _seenScenes.Add(text2))
				{
					VideoQuestMatch valueOrDefault = _videoQuests.GetValueOrDefault(text2);
					_scenesToAdd.Add(text2, new PendingScene(text, valueOrDefault?.Quest, null, valueOrDefault?.TitleHash ?? 0, valueOrDefault?.MainTitleHash ?? 0));
				}
			}
			foreach (PendingScene value in _scenesToAdd.Values)
			{
				CutsceneVoiceQuestRef quest = value.Quest;
				if ((object)quest != null)
				{
					AddQuestChapter(quest);
				}
			}
		}

		private void AddExistingChapters(JsonObject root, bool isPublished)
		{
			if (!(root["chapters"] is JsonArray source))
			{
				return;
			}
			bool value = default(bool);
			foreach (JsonObject item in source.OfType<JsonObject>())
			{
				if (!(item["scenes"] is JsonObject jsonObject))
				{
					continue;
				}
				(int, int) tuple = (item["questChapterId"]?.GetValue<int>() ?? 0, item["mainQuestId"]?.GetValue<int>() ?? 0);
				bool flag = item["titleFromChapter"] is JsonValue jsonValue && jsonValue.TryGetValue<bool>(out value) && value;
				JsonObject jsonObject2 = new JsonObject();
				string key;
				JsonNode value2;
				(int, int) tuple2;
				foreach (KeyValuePair<string, JsonNode> item2 in jsonObject)
				{
					item2.Deconstruct(out key, out value2);
					string text = key;
					JsonNode jsonNode = value2;
					if (!_seenScenes.Add(text))
					{
						continue;
					}
					if (_videoQuests.TryGetValue(text, out VideoQuestMatch value3))
					{
						if (tuple.Item1 > 0 && value3.ConfirmedByResource && value3.Quest.ChapterId != tuple.Item1)
						{
							goto IL_0161;
						}
						if (!isPublished && value3.Quest.ChapterId > 0)
						{
							tuple2 = tuple;
							if ((tuple2.Item1 == 0 && tuple2.Item2 == 0) || HasFallbackSceneTitles(text, jsonNode))
							{
								goto IL_0161;
							}
						}
					}
					jsonObject2[text] = jsonNode?.DeepClone();
					continue;
					IL_0196:
					object obj;
					JsonNode curatedTitles = (JsonNode)obj;
					_scenesToAdd.Add(text, new PendingScene(text + ".usm", value3.Quest, curatedTitles, value3.TitleHash, value3.MainTitleHash));
					continue;
					IL_0161:
					if (!isPublished)
					{
						tuple2 = tuple;
						if ((tuple2.Item1 == 0 && tuple2.Item2 == 0) || HasFallbackSceneTitles(text, jsonNode))
						{
							obj = null;
							goto IL_0196;
						}
					}
					obj = jsonNode?.DeepClone();
					goto IL_0196;
				}
				tuple2 = tuple;
				if ((tuple2.Item1 != 0 || tuple2.Item2 != 0) && _chapterIndex.TryGetValue(tuple, out JsonObject value4))
				{
					JsonObject jsonObject3 = value4["scenes"].AsObject();
					foreach (KeyValuePair<string, JsonNode> item3 in jsonObject2)
					{
						item3.Deconstruct(out key, out value2);
						string propertyName = key;
						jsonObject3[propertyName] = value2?.DeepClone();
					}
				}
				else
				{
					if (!(jsonObject2.Count > 0 || isPublished || flag))
					{
						continue;
					}
					JsonObject jsonObject4 = item.DeepClone().AsObject();
					jsonObject4["scenes"] = jsonObject2;
					CutsceneCategory? categoryOverride = CutsceneChapter.GetCategoryOverride(tuple.Item1);
					if (categoryOverride.HasValue)
					{
						jsonObject4["category"] = categoryOverride.GetValueOrDefault().ToString();
					}
					if (jsonObject4["titles"] is JsonObject jsonObject5)
					{
						string[] array = jsonObject5.Select<KeyValuePair<string, JsonNode>, string>((KeyValuePair<string, JsonNode> title) => title.Key).ToArray();
						foreach (string propertyName2 in array)
						{
							string[] array2 = (jsonObject5[propertyName2]?.GetValue<string>() ?? string.Empty).Split(" · ", 3);
							if (array2.Length == 3 && HasChapterSubject(array2[1], array2[0]))
							{
								jsonObject5[propertyName2] = array2[1] + " · " + array2[2];
							}
						}
					}
					_chapters.Add(jsonObject4);
					tuple2 = tuple;
					if (tuple2.Item1 != 0 || tuple2.Item2 != 0)
					{
						_chapterIndex.Add(tuple, jsonObject4);
					}
					if (!isPublished && !flag && tuple.Item1 > 0)
					{
						QuestInfo questInfo = _questsByChapter[tuple.Item1].FirstOrDefault();
						if ((object)questInfo != null)
						{
							_chaptersToResolve.TryAdd(tuple, new CutsceneVoiceQuestRef(questInfo.Id, questInfo.ChapterId));
						}
					}
				}
			}
		}

		private static bool HasFallbackSceneTitles(string scene, JsonNode? titles)
		{
			string fileSuffix = scene.Substring(scene.LastIndexOf('_') + 1);
			if (titles is JsonObject source)
			{
				string value;
				return source.All<KeyValuePair<string, JsonNode>>((KeyValuePair<string, JsonNode> title) => title.Value is JsonValue jsonValue && jsonValue.TryGetValue<string>(out value) && (string.Equals(value, scene, StringComparison.OrdinalIgnoreCase) || value.EndsWith(" · " + fileSuffix, StringComparison.OrdinalIgnoreCase)));
			}
			return false;
		}

		private void AddQuestChapter(CutsceneVoiceQuestRef quest)
		{
			(int, int) chapterKey = GetChapterKey(quest);
			if (!_chapterIndex.ContainsKey(chapterKey))
			{
				_chaptersToResolve.TryAdd(chapterKey, quest);
			}
		}

		public HashSet<ulong> GetNeededTextHashes(IReadOnlyDictionary<ulong, string>? chapterText = null)
		{
			HashSet<ulong> hashSet = new HashSet<ulong>();
			foreach (CutsceneVoiceQuestRef value2 in _chaptersToResolve.Values)
			{
				if (_chapterMeta.TryGetValue(value2.ChapterId, out ChapterMeta value))
				{
					if (GetTitle(chapterText, value.TitleHash) != null)
					{
						continue;
					}
					hashSet.Add(value.TitleHash);
					hashSet.Add(value.NumHash);
					hashSet.Add(value.ImageTitleHash);
				}
				foreach (QuestInfo titleQuest in GetTitleQuests(value2))
				{
					hashSet.Add(titleQuest.TitleHash);
				}
			}
			foreach (PendingScene value3 in _scenesToAdd.Values)
			{
				hashSet.Add(value3.TitleHash);
				if (GetTitle(chapterText, value3.TitleHash) == null)
				{
					hashSet.Add(value3.MainTitleHash);
				}
			}
			hashSet.Remove(0uL);
			if (chapterText != null)
			{
				hashSet.RemoveWhere((ulong hash) => GetTitle(chapterText, hash) != null);
			}
			return hashSet;
		}

		private IEnumerable<QuestInfo> GetTitleQuests(CutsceneVoiceQuestRef quest)
		{
			if (quest.ChapterId <= 0)
			{
				return new global::_003C_003Ez__ReadOnlySingleElementList<QuestInfo>(_questsById[quest.Id]);
			}
			return _questsByChapter[quest.ChapterId].OrderBy((QuestInfo info) => info.Id);
		}

		public (byte[]? Bytes, CutsceneNameCatalog Catalog) Finish(CutsceneNameCatalog? currentCatalog, Version? liveVersion, string commit, IReadOnlyList<Dictionary<ulong, string>> maps, CancellationToken token)
		{
			foreach (KeyValuePair<(int, int), CutsceneVoiceQuestRef> item in _chaptersToResolve)
			{
				item.Deconstruct(out var key, out var value);
				(int, int) key2 = key;
				CutsceneVoiceQuestRef cutsceneVoiceQuestRef = value;
				token.ThrowIfCancellationRequested();
				ChapterMeta meta = _chapterMeta.GetValueOrDefault(cutsceneVoiceQuestRef.ChapterId);
				CutsceneCategory category = InferCategory(_questsById[cutsceneVoiceQuestRef.Id], meta);
				bool flag = maps.All((Dictionary<ulong, string> map) => GetTitle(map, meta?.TitleHash) != null);
				JsonObject value2;
				bool flag2 = _chapterIndex.TryGetValue(key2, out value2);
				if (flag2 && !flag)
				{
					continue;
				}
				ulong[] questTitleHashes = (from q in GetTitleQuests(cutsceneVoiceQuestRef)
					select q.TitleHash).ToArray();
				if (value2 == null)
				{
					value2 = new JsonObject { ["scenes"] = new JsonObject() };
				}
				value2["category"] = category.ToString();
				value2["titles"] = GetLocalizedTitles(maps, (IReadOnlyDictionary<ulong, string>? map, string locale) => FormatChapterTitle(map, meta, category) ?? questTitleHashes.Select((ulong hash) => GetTitle(map, hash)).FirstOrDefault((string text2) => text2 != null) ?? FallbackTitle(new CutsceneChapter(category, $"Cutscene_Category_{category}"), locale));
				if (key2.Item1 > 0)
				{
					value2["questChapterId"] = key2.Item1;
					if (flag)
					{
						value2["titleFromChapter"] = true;
					}
				}
				else
				{
					value2["mainQuestId"] = key2.Item2;
				}
				if (!flag2)
				{
					_chapterIndex.Add(key2, value2);
					_chapters.Add(value2);
				}
			}
			Dictionary<CutsceneChapter, JsonObject> dictionary = new Dictionary<CutsceneChapter, JsonObject>();
			ILookup<int, string> lookup = _scenesToAdd.Where<KeyValuePair<string, PendingScene>>((KeyValuePair<string, PendingScene> pair) => (object)pair.Value.Quest != null).OrderBy<KeyValuePair<string, PendingScene>, string>((KeyValuePair<string, PendingScene> pair) => pair.Key, StringComparer.OrdinalIgnoreCase).ToLookup((KeyValuePair<string, PendingScene> pair) => pair.Value.Quest.Id, (KeyValuePair<string, PendingScene> pair) => pair.Key);
			foreach (KeyValuePair<string, PendingScene> item2 in _scenesToAdd)
			{
				var (key3, scene) = (KeyValuePair<string, PendingScene>)(ref item2);
				token.ThrowIfCancellationRequested();
				CutsceneVoiceQuestRef quest = scene.Quest;
				JsonObject chapter;
				if ((object)quest != null)
				{
					chapter = _chapterIndex[GetChapterKey(quest)];
				}
				else
				{
					CutsceneChapter fallback = CutsceneChapter.FromFileName(scene.Filename);
					if (!dictionary.TryGetValue(fallback, out chapter))
					{
						chapter = new JsonObject
						{
							["category"] = fallback.Category.ToString(),
							["titles"] = GetLocalizedTitles(maps, (IReadOnlyDictionary<ulong, string>? _, string locale) => FallbackTitle(fallback, locale)),
							["scenes"] = new JsonObject()
						};
						dictionary.Add(fallback, chapter);
						_chapters.Add(chapter);
					}
				}
				CutsceneVoiceQuestRef quest2 = scene.Quest;
				string[] array = (((object)quest2 != null) ? lookup[quest2.Id].ToArray() : Array.Empty<string>());
				string suffix = ((array.Length > 1) ? $" · {Array.IndexOf(array, key3) + 1}" : string.Empty);
				chapter["scenes"][key3] = scene.CuratedTitles ?? GetLocalizedTitles(maps, delegate(IReadOnlyDictionary<ulong, string>? map, string locale)
				{
					string title = GetTitle(map, scene.TitleHash);
					return (title == null) ? ((GetTitle(map, scene.MainTitleHash) ?? (((object)scene.Quest == null) ? null : chapter["titles"]?[locale]?.GetValue<string>()) ?? key3) + suffix) : title;
				});
			}
			Version version = Version.Parse(_published["gameVersion"].GetValue<string>());
			Version version2 = (((object)liveVersion != null && liveVersion > version) ? liveVersion : version);
			if ((object)currentCatalog != null && currentCatalog.GameVersion > version2)
			{
				version2 = currentCatalog.GameVersion;
			}
			JsonObject jsonObject = new JsonObject();
			foreach (CutsceneVoiceGroup item3 in _groups.Where((CutsceneVoiceGroup group) => group.Packages.Count > 0))
			{
				JsonArray value3 = new JsonArray(((IEnumerable<CutsceneVoiceQuestRef>)item3.Quests).Select((Func<CutsceneVoiceQuestRef, JsonNode>)((CutsceneVoiceQuestRef cutsceneVoiceQuestRef2) => new JsonObject
				{
					["id"] = cutsceneVoiceQuestRef2.Id,
					["chapterId"] = cutsceneVoiceQuestRef2.ChapterId
				})).ToArray());
				jsonObject[item3.GroupId] = new JsonObject
				{
					["packages"] = ToStringArray(item3.Packages),
					["videos"] = ToStringArray(item3.Videos),
					["quests"] = value3
				};
			}
			JsonObject jsonObject2 = new JsonObject
			{
				["gameVersion"] = version2.ToString(3),
				["questSource"] = "https://github.com/DimbreathBot/AnimeGameData/tree/" + commit,
				["earlyCutsceneSource"] = _published["earlyCutsceneSource"]?.DeepClone(),
				["releaseSource"] = _published["releaseSource"]?.DeepClone(),
				["voiceSource"] = $"{"https://raw.githubusercontent.com/DimbreathBot/AnimeGameData"}/{commit}/{"BinOutput/ResourceCollection/ConfigResourceCollection.json"}",
				["chapters"] = new JsonArray(((IEnumerable<JsonNode>)(from jsonObject3 in _chapters
					orderby jsonObject3["questChapterId"]?.GetValue<int>() ?? 0, jsonObject3["mainQuestId"]?.GetValue<int>() ?? 0
					select jsonObject3).ThenBy<JsonObject, string>((JsonObject jsonObject3) => jsonObject3["scenes"].AsObject().FirstOrDefault().Key, StringComparer.OrdinalIgnoreCase)).ToArray()),
				["voiceGroups"] = jsonObject
			};
			int num = _published["revision"]?.GetValue<int>() ?? 0;
			if ((object)currentCatalog != null && version2 == currentCatalog.GameVersion)
			{
				jsonObject2["revision"] = currentCatalog.Revision;
				if (JsonNode.DeepEquals(jsonObject2, _cached))
				{
					return (Bytes: null, Catalog: currentCatalog);
				}
				num = Math.Max(num, checked(currentCatalog.Revision + 1));
			}
			jsonObject2["revision"] = num;
			byte[] array2 = JsonSerializer.SerializeToUtf8Bytes(jsonObject2, WriteJsonOptions);
			using MemoryStream source = new MemoryStream(array2, writable: false);
			return (Bytes: array2, Catalog: CutsceneNames.Read(source));
		}

		private static (int ChapterId, int QuestId) GetChapterKey(CutsceneVoiceQuestRef quest)
		{
			if (quest.ChapterId <= 0)
			{
				return (ChapterId: 0, QuestId: quest.Id);
			}
			return (ChapterId: quest.ChapterId, QuestId: 0);
		}
	}

	private const string PublishedCatalogUrl = "https://raw.githubusercontent.com/ChiyukiKazama/FufuLauncher/003d87954bfa98d0a3da3ce551ff8a4c43720f13/FufuLauncher/Assets/CutsceneNames.json";

	private const string AnimeGameDataRepoApiCommitUrl = "https://api.github.com/repos/DimbreathBot/AnimeGameData/commits/master";

	private const string AnimeGameDataRawBase = "https://raw.githubusercontent.com/DimbreathBot/AnimeGameData";

	private const string PublishedDataFallback = "d54f6f0d423ded9d055bb740a3e5f3aa8f2667f1";

	private const string ResourceTable = "BinOutput/ResourceCollection/ConfigResourceCollection.json";

	private const int MaxTableBytes = 25165824;

	private const int MaxTextMapBytes = 67108864;

	private static readonly TimeSpan EndpointTimeout = TimeSpan.FromSeconds(18.0);

	private static readonly TimeSpan TextMapTimeout = TimeSpan.FromSeconds(40.0);

	private static readonly JsonSerializerOptions WriteJsonOptions = new JsonSerializerOptions
	{
		WriteIndented = true,
		Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
	};

	public static async Task<(byte[]? Bytes, CutsceneNameCatalog Catalog)> PullAndMergeAsync(HttpClient httpClient, SophonBuildClient sophonClient, GameServerScheme? preferredScheme, CutsceneNameCatalog? currentCatalog, byte[]? existingCachedBytes, IProgress<string>? status, CancellationToken token)
	{
		status?.Report("Cutscene_CatalogPullUpstream".GetLocalized());
		var (array, publishedCatalog) = await DownloadWithMirrorsAsync(httpClient, "https://raw.githubusercontent.com/ChiyukiKazama/FufuLauncher/003d87954bfa98d0a3da3ce551ff8a4c43720f13/FufuLauncher/Assets/CutsceneNames.json", 16777216, ReadPublishedCatalog, token).ConfigureAwait(continueOnCapturedContext: false);
		if ((object)currentCatalog == null && publishedCatalog.VoiceGroups.Count > 0)
		{
			return (Bytes: array, Catalog: publishedCatalog);
		}
		JsonObject publishedRoot = ParseCatalogRoot(array);
		string pinnedRef = GetPublishedDataRef(publishedRoot);
		(Version, HashSet<string>) tuple2 = await TryFetchLiveSophonAsync(sophonClient, preferredScheme, token).ConfigureAwait(continueOnCapturedContext: false);
		Version version = tuple2.Item1;
		HashSet<string> videos = tuple2.Item2;
		string text = (((object)version == null || !(version > publishedCatalog.GameVersion)) ? pinnedRef : ((await TryResolveUpstreamCommitAsync(httpClient, token).ConfigureAwait(continueOnCapturedContext: false)) ?? pinnedRef));
		string commitRef = text;
		QuestTables tables;
		try
		{
			tables = await DownloadTablesAsync(httpClient, commitRef, token).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception) when (!token.IsCancellationRequested && commitRef != pinnedRef)
		{
			commitRef = pinnedRef;
			tables = await DownloadTablesAsync(httpClient, commitRef, token).ConfigureAwait(continueOnCapturedContext: false);
		}
		CatalogMerge merge = new CatalogMerge(publishedRoot, existingCachedBytes, tables, videos);
		HashSet<ulong> neededTextHashes = merge.GetNeededTextHashes();
		Dictionary<ulong, string>[] maps = new Dictionary<ulong, string>[3]
		{
			new Dictionary<ulong, string>(),
			new Dictionary<ulong, string>(),
			new Dictionary<ulong, string>()
		};
		if (neededTextHashes.Count > 0)
		{
			status?.Report("Cutscene_CatalogPullTextMap".GetLocalized());
			string rawBase = "https://raw.githubusercontent.com/DimbreathBot/AnimeGameData/" + commitRef;
			maps = await Task.WhenAll<Dictionary<ulong, string>>(FetchCatalogTextMapAsync(httpClient, rawBase, "CHS", merge, neededTextHashes, token), FetchCatalogTextMapAsync(httpClient, rawBase, "CHT", merge, neededTextHashes, token), FetchCatalogTextMapAsync(httpClient, rawBase, "EN", merge, neededTextHashes, token)).ConfigureAwait(continueOnCapturedContext: false);
		}
		status?.Report("Cutscene_CatalogMerging".GetLocalized());
		return merge.Finish(currentCatalog, version, commitRef, maps, token);
	}

	private static string GetPublishedDataRef(JsonObject publishedRoot)
	{
		string text = publishedRoot["voiceSource"]?.GetValue<string>();
		string text2 = "https://raw.githubusercontent.com/DimbreathBot/AnimeGameData/";
		string text3 = "/BinOutput/ResourceCollection/ConfigResourceCollection.json";
		if (text != null && text.StartsWith(text2, StringComparison.Ordinal) && text.EndsWith(text3, StringComparison.Ordinal) && text.Length == text2.Length + text3.Length + 40)
		{
			string text4 = text.Substring(text2.Length, 40);
			if (text4.All(char.IsAsciiHexDigit))
			{
				return text4;
			}
		}
		return "d54f6f0d423ded9d055bb740a3e5f3aa8f2667f1";
	}

	private static JsonObject ParseCatalogRoot(ReadOnlySpan<byte> bytes)
	{
		if (bytes.StartsWith("\ufeff"u8))
		{
			bytes = bytes.Slice(3);
		}
		return JsonNode.Parse(bytes, new JsonNodeOptions
		{
			PropertyNameCaseInsensitive = true
		}).AsObject();
	}

	private static (byte[] Bytes, CutsceneNameCatalog Catalog) ReadPublishedCatalog(byte[] bytes)
	{
		using MemoryStream source = new MemoryStream(bytes, writable: false);
		return (Bytes: bytes, Catalog: CutsceneNames.Read(source));
	}

	private static async Task<QuestTables> DownloadTablesAsync(HttpClient client, string commit, CancellationToken token)
	{
		string text = "https://raw.githubusercontent.com/DimbreathBot/AnimeGameData/" + commit;
		Task<Dictionary<string, ResourceCollectionEntry>> resources = DownloadWithMirrorsAsync(client, text + "/BinOutput/ResourceCollection/ConfigResourceCollection.json", 25165824, ParseResourceCollections, token);
		Task<Dictionary<int, ChapterMeta>> chapters = DownloadWithMirrorsAsync(client, text + "/ExcelBinOutput/ChapterExcelConfigData.json", 25165824, ParseChapterExcel, token);
		Task<List<QuestInfo>> quests = DownloadWithMirrorsAsync(client, text + "/ExcelBinOutput/MainQuestExcelConfigData.json", 25165824, ParseMainQuests, token);
		Task<Dictionary<int, SubquestInfo>> subquests = TryDownloadSubquestsAsync(client, text + "/ExcelBinOutput/QuestExcelConfigData.json", token);
		await Task.WhenAll(resources, chapters, quests, subquests).ConfigureAwait(continueOnCapturedContext: false);
		return new QuestTables(await resources.ConfigureAwait(continueOnCapturedContext: false), await chapters.ConfigureAwait(continueOnCapturedContext: false), await quests.ConfigureAwait(continueOnCapturedContext: false), await subquests.ConfigureAwait(continueOnCapturedContext: false));
	}

	private static async Task<Dictionary<int, SubquestInfo>> TryDownloadSubquestsAsync(HttpClient client, string url, CancellationToken token)
	{
		using CancellationTokenSource bounded = CancellationTokenSource.CreateLinkedTokenSource(token);
		bounded.CancelAfter(EndpointTimeout);
		try
		{
			return await DownloadWithMirrorsAsync(client, url, 25165824, ParseSubquests, bounded.Token).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception) when (!token.IsCancellationRequested)
		{
			return new Dictionary<int, SubquestInfo>();
		}
	}

	private static Dictionary<string, VideoQuestMatch> BuildVideoQuestIndex(IEnumerable<string> files, IReadOnlyList<CutsceneVoiceGroup> groups, IReadOnlyDictionary<int, QuestInfo> quests, IReadOnlyDictionary<int, SubquestInfo> subquests)
	{
		ILookup<string, CutsceneVoiceQuestRef> lookup = groups.SelectMany((CutsceneVoiceGroup group) => group.Videos.SelectMany((string video) => group.Quests.Select((CutsceneVoiceQuestRef item) => (Video: video, Quest: item)))).ToLookup<(string, CutsceneVoiceQuestRef), string, CutsceneVoiceQuestRef>(((string Video, CutsceneVoiceQuestRef Quest) link) => CutsceneNames.CanonicalSceneKey(link.Video), ((string Video, CutsceneVoiceQuestRef Quest) link) => link.Quest, StringComparer.OrdinalIgnoreCase);
		HashSet<string> hashSet = groups.SelectMany((CutsceneVoiceGroup group) => group.Videos).Select(CutsceneNames.CanonicalSceneKey).ToHashSet<string>(StringComparer.OrdinalIgnoreCase);
		Dictionary<string, VideoQuestMatch> dictionary = new Dictionary<string, VideoQuestMatch>(StringComparer.OrdinalIgnoreCase);
		foreach (string item in files.Select(CutsceneNames.CanonicalSceneKey).Distinct<string>(StringComparer.OrdinalIgnoreCase))
		{
			CutsceneVoiceQuestRef[] array = lookup[item].Distinct().ToArray();
			(QuestInfo, ulong)? tuple = FindQuestInSceneName(item, array, hashSet.Contains(item), quests, subquests);
			if (tuple.HasValue)
			{
				(QuestInfo, ulong) valueOrDefault = tuple.GetValueOrDefault();
				var (quest, _) = valueOrDefault;
				dictionary.Add(item, new VideoQuestMatch(new CutsceneVoiceQuestRef(quest.Id, quest.ChapterId), valueOrDefault.Item2, quest.TitleHash, array.Any((CutsceneVoiceQuestRef reference) => reference.Id == quest.Id)));
				continue;
			}
			CutsceneVoiceQuestRef[] array2 = array.Where((CutsceneVoiceQuestRef cutsceneVoiceQuestRef2) => cutsceneVoiceQuestRef2.ChapterId > 0).DistinctBy((CutsceneVoiceQuestRef cutsceneVoiceQuestRef2) => cutsceneVoiceQuestRef2.ChapterId).ToArray();
			CutsceneVoiceQuestRef cutsceneVoiceQuestRef = ((array2.Length == 1) ? array2[0] : ((array2.Length == 0 && array.Length == 1) ? array[0] : null));
			if ((object)cutsceneVoiceQuestRef != null)
			{
				dictionary.Add(item, new VideoQuestMatch(cutsceneVoiceQuestRef, 0uL, quests.GetValueOrDefault(cutsceneVoiceQuestRef.Id)?.TitleHash ?? 0, ConfirmedByResource: false));
			}
		}
		return dictionary;
	}

	private static (QuestInfo Main, ulong TitleHash)? FindQuestInSceneName(string scene, IReadOnlyList<CutsceneVoiceQuestRef> references, bool listedVideo, IReadOnlyDictionary<int, QuestInfo> quests, IReadOnlyDictionary<int, SubquestInfo> subquests)
	{
		Match match = SceneQuestCode().Match(scene);
		if (!match.Success)
		{
			return null;
		}
		string kind = match.Groups["type"].Value.ToUpperInvariant();
		if (scene.StartsWith("CS_ACTIVITY_", StringComparison.OrdinalIgnoreCase))
		{
			kind = "EQ";
		}
		ReadOnlySpan<char> valueSpan = match.Groups["id"].ValueSpan;
		(QuestInfo, ulong)? result = GetQuest(valueSpan);
		if (result.HasValue)
		{
			(QuestInfo Main, ulong TitleHash) named = result.GetValueOrDefault();
			if (kind.Length > 0 || references.Any((CutsceneVoiceQuestRef reference) => reference.Id == named.Main.Id))
			{
				return result;
			}
		}
		(QuestInfo Main, ulong TitleHash) withTakeNumber;
		if (kind.Length > 0 && valueSpan.Length >= 7)
		{
			(QuestInfo, ulong)? tuple = GetQuest(valueSpan.Slice(0, valueSpan.Length - 2));
			if (tuple.HasValue)
			{
				withTakeNumber = tuple.GetValueOrDefault();
				if (references.Any((CutsceneVoiceQuestRef reference) => reference.Id == withTakeNumber.Main.Id))
				{
					goto IL_0164;
				}
				if (references.Count == 0 && listedVideo)
				{
					if (int.TryParse(valueSpan.Slice(0, valueSpan.Length - 2), out var result2) && subquests.ContainsKey(result2))
					{
						goto IL_0164;
					}
				}
			}
		}
		return null;
		IL_0164:
		return withTakeNumber;
		(QuestInfo Main, ulong TitleHash)? GetQuest(ReadOnlySpan<char> value)
		{
			if (!int.TryParse(value, out var result3))
			{
				return null;
			}
			SubquestInfo valueOrDefault = subquests.GetValueOrDefault(result3);
			QuestInfo valueOrDefault2 = quests.GetValueOrDefault(valueOrDefault?.MainId ?? result3);
			if ((object)valueOrDefault2 == null || valueOrDefault2.ChapterId <= 0 || (kind.Length != 0 && !string.Equals(valueOrDefault2.Type ?? "AQ", kind, StringComparison.OrdinalIgnoreCase)))
			{
				return null;
			}
			return (valueOrDefault2, valueOrDefault?.TitleHash ?? 0);
		}
	}

	[GeneratedRegex("(?:^|_)(?<type>AQ|EQ|LQ|WQ)[A-Z_]{0,6}(?<id>[0-9]{5,12})(?=$|[_-])|^CS_(?:ACTIVITY_)?(?<id>[0-9]{6,8})(?=$|[_-])", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
	[GeneratedCode("System.Text.RegularExpressions.Generator", "8.0.14.42015")]
	private static Regex SceneQuestCode()
	{
		return _003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__SceneQuestCode_9.Instance;
	}

	internal static IReadOnlyList<CutsceneVoiceGroup> BuildVoiceGroups(IReadOnlyDictionary<string, ResourceCollectionEntry> resources, IEnumerable<QuestInfo> quests)
	{
		ILookup<string, QuestInfo> lookup = quests.Where((QuestInfo quest) => quest.ResId > 0).ToLookup((QuestInfo quest) => quest.ResId.ToString(CultureInfo.InvariantCulture));
		List<CutsceneVoiceGroup> list = new List<CutsceneVoiceGroup>();
		foreach (string groupId in resources.Keys.Concat(lookup.Select((IGrouping<string, QuestInfo> group) => group.Key)).Distinct<string>(StringComparer.Ordinal).Order<string>(StringComparer.Ordinal))
		{
			ResourceCollectionEntry valueOrDefault = resources.GetValueOrDefault(groupId);
			IEnumerable<QuestInfo> source = lookup[groupId];
			HashSet<int> chapterIds = (from quest in source
				where quest.ChapterId > 0
				select quest.ChapterId).ToHashSet();
			CutsceneVoiceQuestRef[] array = source.Select((QuestInfo quest) => new CutsceneVoiceQuestRef(quest.Id, (quest.ChapterId > 0) ? quest.ChapterId : (chapterIds.Contains(quest.Series) ? quest.Series : 0))).ToArray();
			IReadOnlyList<string> readOnlyList = valueOrDefault?.Packages ?? Array.Empty<string>();
			if (readOnlyList.Count == 0 && array.Length != 0)
			{
				readOnlyList = GameUpdateService.VoiceLanguages.Select<(string, string, string), string>(((string Directory, string LabelKey, string MatchingField) language) => language.Directory + "/" + groupId + ".pck").ToArray();
			}
			if (readOnlyList.Count > 0 || ((object)valueOrDefault != null && valueOrDefault.Videos.Count > 0))
			{
				list.Add(new CutsceneVoiceGroup(groupId, readOnlyList, valueOrDefault?.Videos ?? Array.Empty<string>(), array));
			}
		}
		return list;
	}

	private static JsonArray ToStringArray(IEnumerable<string> values)
	{
		return new JsonArray(values.Distinct<string>(StringComparer.OrdinalIgnoreCase).Select((Func<string, JsonNode>)((string value) => JsonValue.Create(value))).ToArray());
	}

	private static string? GetTitle(IReadOnlyDictionary<ulong, string>? map, ulong? hash)
	{
		if (map == null || !hash.HasValue || hash.GetValueOrDefault() == 0 || !map.TryGetValue(hash.Value, out string value))
		{
			return null;
		}
		value = value.Trim();
		if (value.Length <= 0 || value.Contains("$HIDDEN", StringComparison.OrdinalIgnoreCase) || value.Contains("$UNRELEASED", StringComparison.OrdinalIgnoreCase) || value.StartsWith("(test)", StringComparison.OrdinalIgnoreCase) || value.StartsWith("（test）", StringComparison.OrdinalIgnoreCase))
		{
			return null;
		}
		return value;
	}

	private static string? FormatChapterTitle(IReadOnlyDictionary<ulong, string>? map, ChapterMeta? chapter, CutsceneCategory category)
	{
		string title = GetTitle(map, chapter?.TitleHash);
		string text = GetTitle(map, chapter?.NumHash);
		if (title == null && text == null)
		{
			return null;
		}
		bool flag = (((uint)category <= 1u || category == CutsceneCategory.Tribal) ? true : false);
		string text2 = (flag ? GetTitle(map, chapter?.ImageTitleHash) : null);
		if (text != null)
		{
			text = string.Join(' ', text.Split(' ', StringSplitOptions.RemoveEmptyEntries));
		}
		if (text2 != null && text != null && HasChapterSubject(text, text2))
		{
			text2 = null;
		}
		return string.Join(" · ", new string[3] { text2, text, title }.OfType<string>().Distinct());
	}

	private static bool HasChapterSubject(string number, string subject)
	{
		if (subject.Length > 0)
		{
			if (!number.StartsWith(subject + " ", StringComparison.Ordinal))
			{
				return number.StartsWith(subject + ":", StringComparison.Ordinal);
			}
			return true;
		}
		return false;
	}

	private static JsonObject GetLocalizedTitles(IReadOnlyList<Dictionary<ulong, string>> maps, Func<IReadOnlyDictionary<ulong, string>?, string, string> getTitle)
	{
		return new JsonObject
		{
			["zh-CN"] = getTitle(maps[0], "zh-CN"),
			["zh-TW"] = getTitle(maps[1], "zh-TW"),
			["en-US"] = getTitle(maps[2], "en-US")
		};
	}

	private static CutsceneCategory InferCategory(QuestInfo quest, ChapterMeta? chapter)
	{
		CutsceneCategory? categoryOverride = CutsceneChapter.GetCategoryOverride(quest.ChapterId);
		if (categoryOverride.HasValue)
		{
			return categoryOverride.GetValueOrDefault();
		}
		if ((object)chapter != null)
		{
			int id = chapter.Id;
			if (id >= 10245 && id <= 10248)
			{
				return CutsceneCategory.Event;
			}
		}
		switch (chapter?.QuestType ?? quest.Type)
		{
		case "AQ":
			return CutsceneCategory.Archon;
		case "EQ":
			return CutsceneCategory.Event;
		case "WQ":
			return CutsceneCategory.World;
		case "LQ":
		{
			int id = quest.ResId;
			if (id >= 3000 && id < 4000)
			{
				return CutsceneCategory.Hangout;
			}
			if ((object)chapter != null && chapter.CityId == 6)
			{
				id = chapter.Id;
				if (id >= 2052 && id <= 2073)
				{
					return CutsceneCategory.Tribal;
				}
			}
			return CutsceneCategory.Story;
		}
		default:
		{
			int id = quest.ChapterId;
			if (id >= 1000 && id < 2000)
			{
				return CutsceneCategory.Archon;
			}
			return CutsceneCategory.Other;
		}
		}
	}

	private static async Task<(Version? LiveVersion, HashSet<string> VideoFiles)> TryFetchLiveSophonAsync(SophonBuildClient sophonClient, GameServerScheme? preferredScheme, CancellationToken token)
	{
		HashSet<string> videos = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		Version highestVersion = null;
		List<GameServerScheme> list = new List<GameServerScheme>();
		if (preferredScheme != null)
		{
			list.Add(preferredScheme);
		}
		if (!list.Any((GameServerScheme s) => !s.IsOversea))
		{
			list.Add(GameServerScheme.ChineseOfficialOfficial);
		}
		if (!list.Any((GameServerScheme s) => s.IsOversea))
		{
			list.Add(GameServerScheme.OverseaOfficialDefault);
		}
		using CancellationTokenSource lookup = CancellationTokenSource.CreateLinkedTokenSource(token);
		lookup.CancelAfter(EndpointTimeout);
		foreach (GameServerScheme scheme in list)
		{
			token.ThrowIfCancellationRequested();
			try
			{
				if (Version.TryParse((await sophonClient.GetBranchPayloadAsync(scheme, isPreDownload: false, lookup.Token).ConfigureAwait(continueOnCapturedContext: false)).Tag, out Version result) && result.Build >= 0 && result.Revision < 0 && ((object)highestVersion == null || result > highestVersion))
				{
					highestVersion = result;
				}
				foreach (AssetProperty asset in (await sophonClient.DownloadManifestAsync(await sophonClient.GetBranchInfoAsync(scheme, isPreDownload: false, lookup.Token).ConfigureAwait(continueOnCapturedContext: false), lookup.Token).ConfigureAwait(continueOnCapturedContext: false)).Assets)
				{
					string text = asset.AssetName.Replace('\\', '/');
					if (text.Contains("/VideoAssets/", StringComparison.OrdinalIgnoreCase) && text.EndsWith(".usm", StringComparison.OrdinalIgnoreCase))
					{
						videos.Add(Path.GetFileName(text));
					}
				}
			}
			catch (OperationCanceledException) when (token.IsCancellationRequested)
			{
				throw;
			}
			catch (Exception)
			{
			}
		}
		return (LiveVersion: highestVersion, VideoFiles: videos);
	}

	private static async Task<string?> TryResolveUpstreamCommitAsync(HttpClient client, CancellationToken token)
	{
		_ = 2;
		try
		{
			using CancellationTokenSource timeout = CancellationTokenSource.CreateLinkedTokenSource(token);
			timeout.CancelAfter(TimeSpan.FromSeconds(5.0));
			using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, "https://api.github.com/repos/DimbreathBot/AnimeGameData/commits/master");
			request.Headers.TryAddWithoutValidation("Accept", "application/vnd.github+json");
			using HttpResponseMessage resp = await client.SendAsync(request, timeout.Token).ConfigureAwait(continueOnCapturedContext: false);
			if (!resp.IsSuccessStatusCode)
			{
				return null;
			}
			using Stream stream = await resp.Content.ReadAsStreamAsync(timeout.Token).ConfigureAwait(continueOnCapturedContext: false);
			CancellationToken token2 = timeout.Token;
			using JsonDocument jsonDocument = await JsonDocument.ParseAsync(stream, default(JsonDocumentOptions), token2).ConfigureAwait(continueOnCapturedContext: false);
			if (jsonDocument.RootElement.TryGetProperty("sha", out var value) && value.ValueKind == JsonValueKind.String)
			{
				string text = value.GetString();
				if (text != null && text.Length == 40 && text.All(char.IsAsciiHexDigit))
				{
					return text;
				}
			}
		}
		catch (Exception) when (!token.IsCancellationRequested)
		{
		}
		return null;
	}

	private static async Task<T> DownloadWithMirrorsAsync<T>(HttpClient client, string rawUrl, int maxBytes, Func<byte[], T> parse, CancellationToken token)
	{
		Exception lastError = null;
		foreach (var (sourceName, requestUri) in BuildMirrorCandidates(rawUrl))
		{
			token.ThrowIfCancellationRequested();
			try
			{
				using (CancellationTokenSource timeout = CancellationTokenSource.CreateLinkedTokenSource(token))
				{
					timeout.CancelAfter(EndpointTimeout);
					using HttpResponseMessage response = await client.GetAsync(requestUri, HttpCompletionOption.ResponseHeadersRead, timeout.Token).ConfigureAwait(continueOnCapturedContext: false);
					response.EnsureSuccessStatusCode();
					long? contentLength = response.Content.Headers.ContentLength;
					if (contentLength.HasValue)
					{
						long valueOrDefault = contentLength.GetValueOrDefault();
						if (valueOrDefault > maxBytes)
						{
							throw new InvalidDataException("Upstream asset from " + sourceName + " exceeds size limit.");
						}
					}
					T result;
					await using (Stream content = await response.Content.ReadAsStreamAsync(timeout.Token).ConfigureAwait(continueOnCapturedContext: false))
					{
						using MemoryStream ms = new MemoryStream();
						byte[] buffer = ArrayPool<byte>.Shared.Rent(32768);
						try
						{
							int num;
							while ((num = await content.ReadAsync(buffer.AsMemory(), timeout.Token).ConfigureAwait(continueOnCapturedContext: false)) > 0)
							{
								if (ms.Length + num > maxBytes)
								{
									throw new InvalidDataException("Upstream asset from " + sourceName + " exceeds size limit.");
								}
								ms.Write(buffer, 0, num);
							}
							result = parse(ms.ToArray());
						}
						finally
						{
							ArrayPool<byte>.Shared.Return(buffer);
						}
					}
					return result;
				}
				IL_0476:;
			}
			catch (OperationCanceledException) when (token.IsCancellationRequested)
			{
				throw;
			}
			catch (Exception ex2)
			{
				lastError = ex2;
			}
		}
		throw lastError ?? new InvalidOperationException("Failed to fetch upstream resource: " + rawUrl);
	}

	private static async Task<Dictionary<ulong, string>> FetchCatalogTextMapAsync(HttpClient client, string rawBase, string language, CatalogMerge merge, IReadOnlySet<ulong> neededHashes, CancellationToken token)
	{
		Dictionary<ulong, string> texts = await TryFetchFilteredTextMapAsync(client, rawBase + "/TextMap/TextMap_Medium" + language + ".json", neededHashes, token).ConfigureAwait(continueOnCapturedContext: false);
		HashSet<ulong> neededTextHashes = merge.GetNeededTextHashes(texts);
		foreach (KeyValuePair<ulong, string> item in await TryFetchFilteredTextMapAsync(client, rawBase + "/TextMap/TextMap" + language + ".json", neededTextHashes, token).ConfigureAwait(continueOnCapturedContext: false))
		{
			item.Deconstruct(out var key, out var value);
			ulong key2 = key;
			string value2 = value;
			texts[key2] = value2;
		}
		return texts;
	}

	private static async Task<Dictionary<ulong, string>> TryFetchFilteredTextMapAsync(HttpClient client, string rawUrl, IReadOnlySet<ulong> neededHashes, CancellationToken token)
	{
		if (neededHashes.Count == 0)
		{
			return new Dictionary<ulong, string>();
		}
		foreach (var item2 in BuildMirrorCandidates(rawUrl))
		{
			string item = item2.Url;
			token.ThrowIfCancellationRequested();
			try
			{
				using (CancellationTokenSource timeout = CancellationTokenSource.CreateLinkedTokenSource(token))
				{
					timeout.CancelAfter(TextMapTimeout);
					using HttpResponseMessage response = await client.GetAsync(item, HttpCompletionOption.ResponseHeadersRead, timeout.Token).ConfigureAwait(continueOnCapturedContext: false);
					response.EnsureSuccessStatusCode();
					long? contentLength = response.Content.Headers.ContentLength;
					if (contentLength.HasValue && contentLength.GetValueOrDefault() > 67108864)
					{
						continue;
					}
					Dictionary<ulong, string> result;
					await using (Stream stream = await response.Content.ReadAsStreamAsync(timeout.Token).ConfigureAwait(continueOnCapturedContext: false))
					{
						result = await StreamFilteredTextMapAsync(stream, neededHashes, timeout.Token).ConfigureAwait(continueOnCapturedContext: false);
					}
					return result;
				}
				IL_038d:;
			}
			catch (OperationCanceledException) when (token.IsCancellationRequested)
			{
				throw;
			}
			catch (Exception)
			{
			}
		}
		return new Dictionary<ulong, string>();
	}

	internal static async Task<Dictionary<ulong, string>> StreamFilteredTextMapAsync(Stream stream, IReadOnlySet<ulong> neededHashes, CancellationToken token)
	{
		Dictionary<ulong, string> result = new Dictionary<ulong, string>(Math.Min(neededHashes.Count, 256));
		if (neededHashes.Count == 0)
		{
			return result;
		}
		byte[] buffer = ArrayPool<byte>.Shared.Rent(65536);
		int validBytes = 0;
		long totalRead = 0L;
		JsonReaderState state = default(JsonReaderState);
		ulong? matchedKey = null;
		try
		{
			bool flag;
			do
			{
				token.ThrowIfCancellationRequested();
				if (validBytes == buffer.Length)
				{
					if (buffer.Length >= 4194304)
					{
						throw new InvalidDataException("TextMap JSON entry exceeded streaming buffer limit.");
					}
					byte[] array = ArrayPool<byte>.Shared.Rent(buffer.Length * 2);
					buffer.AsSpan(0, validBytes).CopyTo(array);
					ArrayPool<byte>.Shared.Return(buffer);
					buffer = array;
				}
				int num = await stream.ReadAsync(buffer.AsMemory(validBytes), token).ConfigureAwait(continueOnCapturedContext: false);
				totalRead += num;
				if (totalRead > 67108864)
				{
					throw new InvalidDataException("TextMap asset exceeds size limit.");
				}
				validBytes += num;
				flag = num == 0;
				if (ProcessTextMapChunk(buffer.AsSpan(0, validBytes), flag, ref state, ref matchedKey, neededHashes, result, out var consumed))
				{
					return result;
				}
				int num2 = validBytes - consumed;
				if (num2 > 0 && consumed > 0)
				{
					buffer.AsSpan(consumed, num2).CopyTo(buffer);
				}
				validBytes = num2;
			}
			while (!flag);
		}
		finally
		{
			ArrayPool<byte>.Shared.Return(buffer);
		}
		return result;
	}

	private static bool ProcessTextMapChunk(ReadOnlySpan<byte> span, bool isFinalBlock, ref JsonReaderState state, ref ulong? matchedKey, IReadOnlySet<ulong> neededHashes, Dictionary<ulong, string> result, out int consumed)
	{
		Utf8JsonReader utf8JsonReader = new Utf8JsonReader(span, isFinalBlock, state);
		while (utf8JsonReader.Read())
		{
			if (utf8JsonReader.TokenType == JsonTokenType.PropertyName && utf8JsonReader.CurrentDepth == 1)
			{
				ReadOnlySpan<byte> source = (utf8JsonReader.HasValueSequence ? ((ReadOnlySpan<byte>)utf8JsonReader.ValueSequence.ToArray<byte>()) : utf8JsonReader.ValueSpan);
				if (Utf8Parser.TryParse(source, out ulong value, out int bytesConsumed, '\0') && bytesConsumed == source.Length && neededHashes.Contains(value))
				{
					matchedKey = value;
				}
				else
				{
					matchedKey = null;
				}
				continue;
			}
			ulong? num = matchedKey;
			if (!num.HasValue)
			{
				continue;
			}
			ulong valueOrDefault = num.GetValueOrDefault();
			if (utf8JsonReader.TokenType == JsonTokenType.String)
			{
				string value2 = utf8JsonReader.GetString();
				if (!string.IsNullOrWhiteSpace(value2))
				{
					result[valueOrDefault] = value2;
				}
			}
			matchedKey = null;
			if (result.Count >= neededHashes.Count)
			{
				state = utf8JsonReader.CurrentState;
				consumed = (int)utf8JsonReader.BytesConsumed;
				return true;
			}
		}
		state = utf8JsonReader.CurrentState;
		consumed = (int)utf8JsonReader.BytesConsumed;
		return false;
	}

	private static IReadOnlyList<(string Name, string Url)> BuildMirrorCandidates(string rawUrl)
	{
		List<(string, string)> list = new List<(string, string)>
		{
			("GitHub", rawUrl),
			(new Uri("https://gh-proxy.org").Host, ApiEndpoints.BuildMirrorUrl(new Uri("https://gh-proxy.org").Host, rawUrl))
		};
		foreach (string item in new MirrorSiteProvider().LoadConfig().Mirrors.Take(10))
		{
			if (!string.IsNullOrWhiteSpace(item))
			{
				string trimmed = item.Trim();
				if (!list.Any<(string, string)>(((string Name, string Url) c) => string.Equals(c.Name, trimmed, StringComparison.OrdinalIgnoreCase)))
				{
					list.Add((trimmed, ApiEndpoints.BuildMirrorUrl(trimmed, rawUrl)));
				}
			}
		}
		return list;
	}

	internal static Dictionary<string, ResourceCollectionEntry> ParseResourceCollections(byte[] jsonBytes)
	{
		using JsonDocument jsonDocument = JsonDocument.Parse(jsonBytes);
		if (!jsonDocument.RootElement.TryGetProperty("resourceCollectionMap", out var value) || value.ValueKind != JsonValueKind.Object)
		{
			throw new InvalidDataException("Missing resource collection map.");
		}
		return value.EnumerateObject().ToDictionary((JsonProperty group) => group.Name, (JsonProperty group) => new ResourceCollectionEntry(ReadPaths(group.Value, "audioResourceList", ".pck").ToArray(), (from path in ReadPaths(@group.Value, "videoResourceList", ".usm")
			select Path.GetFileName(path)).ToArray()));
	}

	private static IEnumerable<string> ReadPaths(JsonElement group, string propertyName, string extension)
	{
		if (!group.TryGetProperty(propertyName, out var value) || value.ValueKind != JsonValueKind.Array)
		{
			return Array.Empty<string>();
		}
		return from item in value.EnumerateArray()
			where item.ValueKind == JsonValueKind.String
			select item.GetString().Trim().Replace('\\', '/')
				.TrimStart('/') into path
			where path.EndsWith(extension, StringComparison.OrdinalIgnoreCase)
			select path;
	}

	internal static Dictionary<int, ChapterMeta> ParseChapterExcel(byte[] jsonBytes)
	{
		using JsonDocument jsonDocument = JsonDocument.Parse(jsonBytes);
		Dictionary<int, ChapterMeta> dictionary = new Dictionary<int, ChapterMeta>();
		foreach (JsonElement item in jsonDocument.RootElement.EnumerateArray())
		{
			int num = ReadInt(item, "id");
			if (num > 0)
			{
				dictionary[num] = new ChapterMeta(num, ReadString(item, "questType"), ReadInt(item, "cityId"), ReadHash(item, "chapterTitleTextMapHash"), ReadHash(item, "chapterNumTextMapHash"), ReadHash(item, "chapterImageTitleTextMapHash"));
			}
		}
		return dictionary;
	}

	internal static List<QuestInfo> ParseMainQuests(byte[] jsonBytes)
	{
		using JsonDocument jsonDocument = JsonDocument.Parse(jsonBytes);
		List<QuestInfo> list = new List<QuestInfo>();
		foreach (JsonElement item in jsonDocument.RootElement.EnumerateArray())
		{
			int num = ReadInt(item, "id");
			if (num > 0)
			{
				list.Add(new QuestInfo(num, ReadInt(item, "resId"), Math.Max(0, ReadInt(item, "chapterId")), ReadInt(item, "series"), ReadString(item, "type"), ReadHash(item, "titleTextMapHash")));
			}
		}
		return list;
	}

	private static Dictionary<int, SubquestInfo> ParseSubquests(byte[] jsonBytes)
	{
		using JsonDocument jsonDocument = JsonDocument.Parse(jsonBytes);
		Dictionary<int, SubquestInfo> dictionary = new Dictionary<int, SubquestInfo>();
		foreach (JsonElement item in jsonDocument.RootElement.EnumerateArray())
		{
			int num = ReadInt(item, "subId");
			int num2 = ReadInt(item, "mainId");
			if (num > 0 && num2 > 0)
			{
				dictionary.TryAdd(num, new SubquestInfo(num2, ReadHash(item, "titleTextMapHash")));
			}
		}
		return dictionary;
	}

	private static int ReadInt(JsonElement item, string key)
	{
		if (!item.TryGetProperty(key, out var value) || value.ValueKind != JsonValueKind.Number || !value.TryGetInt32(out var value2))
		{
			return 0;
		}
		return value2;
	}

	private static ulong ReadHash(JsonElement item, string key)
	{
		if (!item.TryGetProperty(key, out var value) || value.ValueKind != JsonValueKind.Number || !value.TryGetUInt64(out var value2))
		{
			return 0uL;
		}
		return value2;
	}

	private static string? ReadString(JsonElement item, string key)
	{
		if (!item.TryGetProperty(key, out var value) || value.ValueKind != JsonValueKind.String)
		{
			return null;
		}
		return value.GetString();
	}

	private static bool IsValidSceneKey(string key)
	{
		if (key.Length > 0)
		{
			return key.All((char c) => char.IsAsciiLetterOrDigit(c) || c == '_' || c == '-');
		}
		return false;
	}

	private static string FallbackTitle(CutsceneChapter chapter, string locale)
	{
		switch (chapter.TitleKey)
		{
		case "Cutscene_Reunion":
			if (!(locale == "zh-TW"))
			{
				if (locale == "en-US")
				{
					return "Stellar Reunion";
				}
				return "星之归还";
			}
			return "星之歸還";
		case "Cutscene_Region_Mondstadt":
			if (!(locale == "zh-TW"))
			{
				if (locale == "en-US")
				{
					return "Mondstadt";
				}
				return "序章 · 蒙德";
			}
			return "序章 · 蒙德";
		case "Cutscene_Region_Liyue":
			if (locale == "en-US")
			{
				return "Liyue";
			}
			return "璃月";
		case "Cutscene_Region_Inazuma":
			if (!(locale == "zh-TW"))
			{
				if (locale == "en-US")
				{
					return "Inazuma";
				}
				return "稻妻";
			}
			return "稻妻";
		case "Cutscene_Region_Sumeru":
			if (!(locale == "zh-TW"))
			{
				if (locale == "en-US")
				{
					return "Sumeru";
				}
				return "须弥";
			}
			return "須彌";
		case "Cutscene_Region_Fontaine":
			if (!(locale == "zh-TW"))
			{
				if (locale == "en-US")
				{
					return "Fontaine";
				}
				return "枫丹";
			}
			return "楓丹";
		case "Cutscene_Region_Natlan":
			if (!(locale == "zh-TW"))
			{
				if (locale == "en-US")
				{
					return "Natlan";
				}
				return "纳塔";
			}
			return "納塔";
		case "Cutscene_Region_NodKrai":
			if (!(locale == "zh-TW"))
			{
				if (locale == "en-US")
				{
					return "Nod-Krai";
				}
				return "挪德卡莱";
			}
			return "挪德卡萊";
		case "Cutscene_Region_Snezhnaya":
			if (locale == "en-US")
			{
				return "Snezhnaya";
			}
			return "至冬";
		case "Cutscene_Category_Archon":
			if (!(locale == "zh-TW"))
			{
				if (locale == "en-US")
				{
					return "Archon Quests";
				}
				return "魔神任务";
			}
			return "魔神任務";
		case "Cutscene_Category_Hangout":
			if (!(locale == "zh-TW"))
			{
				if (locale == "en-US")
				{
					return "Hangout Events";
				}
				return "邀约事件";
			}
			return "邀約事件";
		case "Cutscene_Category_Story":
			if (!(locale == "zh-TW"))
			{
				if (locale == "en-US")
				{
					return "Story Quests";
				}
				return "传说任务";
			}
			return "傳說任務";
		case "Cutscene_Category_Event":
			if (!(locale == "zh-TW"))
			{
				if (locale == "en-US")
				{
					return "Event Quests";
				}
				return "活动任务";
			}
			return "活動任務";
		case "Cutscene_Category_Tribal":
			if (!(locale == "zh-TW"))
			{
				if (locale == "en-US")
				{
					return "Tribal Chronicles";
				}
				return "部族纪闻";
			}
			return "部族紀聞";
		case "Cutscene_Category_World":
			if (!(locale == "zh-TW"))
			{
				if (locale == "en-US")
				{
					return "World Quests";
				}
				return "世界任务";
			}
			return "世界任務";
		default:
			if (locale == "en-US")
			{
				return "Other";
			}
			return "其他";
		}
	}
}
