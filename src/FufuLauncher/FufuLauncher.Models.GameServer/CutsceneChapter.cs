using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Text.RegularExpressions.Generated;
using FufuLauncher.Helpers;

namespace FufuLauncher.Models.GameServer;

internal sealed record CutsceneChapter(CutsceneCategory Category, string TitleKey, string QuestId = "", IReadOnlyDictionary<string, string>? Titles = null, Version? ReleaseVersion = null, int QuestChapterId = 0)
{
	public string Title
	{
		get
		{
			if (Titles == null)
			{
				return TitleKey.GetLocalized();
			}
			return CutsceneNames.Localize(Titles);
		}
	}

	public string Label => $"Cutscene_Category_{Category}".GetLocalized();

	public static CutsceneChapter UnclassifiedVoice { get; } = new CutsceneChapter(CutsceneCategory.Other, "Cutscene_UnclassifiedVoice");

	internal static CutsceneCategory? GetCategoryOverride(int questChapterId)
	{
		if (questChapterId != 1105)
		{
			return null;
		}
		return CutsceneCategory.Archon;
	}

	public static CutsceneChapter FromFileName(string name)
	{
		string text = Path.GetFileNameWithoutExtension(name).ToUpperInvariant();
		if (text.StartsWith("VIDEO_REUNION_", StringComparison.Ordinal))
		{
			return new CutsceneChapter(CutsceneCategory.Other, "Cutscene_Reunion");
		}
		Match match = QuestCode().Match(text);
		string value = match.Groups[1].Value;
		string value2 = match.Groups[2].Value;
		string text2 = ((!text.Contains("MENGDE") && !text.Contains("MDAQ") && !text.StartsWith("CS_102") && !text.Contains("WDLQ") && !text.Contains("VENTI")) ? ((!text.Contains("LIYUE") && !text.Contains("LYAQ") && !text.StartsWith("CS_LY_") && !text.Contains("XIAO") && !text.Contains("SHENHE") && !text.Contains("YUNJIN")) ? ((!text.Contains("INAZUMA") && !text.Contains("DAOQI") && !text.Contains("SHOUGUN") && !text.Contains("WANYE") && !text.Contains("_SHG_") && !text.Contains("_AYAKA_")) ? ((!text.Contains("SUMERU") && !text.StartsWith("CS_XM_")) ? ((!text.Contains("FONTAINE") && !text.StartsWith("CS_FD_")) ? (text.Contains("NATLAN") ? "Natlan" : ((text.Contains("NODKRAI") || text.StartsWith("CS_NK_")) ? "NodKrai" : ((!text.StartsWith("CS_ZD_")) ? string.Empty : "Snezhnaya"))) : "Fontaine") : "Sumeru") : "Inazuma") : "Liyue") : "Mondstadt");
		string text3 = text2;
		CutsceneCategory cutsceneCategory = value switch
		{
			"AQ" => CutsceneCategory.Archon, 
			"LQ" => (!(text3 == "Natlan") || !value2.StartsWith("15", StringComparison.Ordinal)) ? CutsceneCategory.Story : CutsceneCategory.Tribal, 
			"EQ" => CutsceneCategory.Event, 
			"WQ" => CutsceneCategory.World, 
			_ => (!text.StartsWith("CS_102") && !text.StartsWith("CS_200") && !text.StartsWith("CS_201") && !text.StartsWith("CS_XM_")) ? CutsceneCategory.Other : CutsceneCategory.Archon, 
		};
		bool flag = text3.Length == 0;
		if (flag)
		{
			bool flag2 = (uint)cutsceneCategory <= 1u;
			flag = flag2;
		}
		if (flag)
		{
			text2 = (value2.StartsWith("10") ? "Mondstadt" : (value2.StartsWith("11") ? "Liyue" : ((!value2.StartsWith("12")) ? string.Empty : "Inazuma")));
			text3 = text2;
		}
		flag = ((cutsceneCategory == CutsceneCategory.Story || (uint)(cutsceneCategory - 4) <= 1u) ? true : false);
		string questId = ((flag && value2.Length >= 5) ? (value + value2.Substring(0, 5)) : string.Empty);
		string titleKey = ((text3.Length == 0) ? $"Cutscene_Category_{cutsceneCategory}" : ("Cutscene_Region_" + text3));
		return new CutsceneChapter(cutsceneCategory, titleKey, questId);
	}

	[GeneratedRegex("(AQ|LQ|EQ|WQ)_?(\\d+)", RegexOptions.CultureInvariant)]
	[GeneratedCode("System.Text.RegularExpressions.Generator", "8.0.14.42015")]
	private static Regex QuestCode()
	{
		return _003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__QuestCode_2.Instance;
	}

	[CompilerGenerated]
	private CutsceneChapter(CutsceneChapter original)
	{
		Category = original.Category;
		TitleKey = original.TitleKey;
		QuestId = original.QuestId;
		Titles = original.Titles;
		ReleaseVersion = original.ReleaseVersion;
		QuestChapterId = original.QuestChapterId;
	}
}
