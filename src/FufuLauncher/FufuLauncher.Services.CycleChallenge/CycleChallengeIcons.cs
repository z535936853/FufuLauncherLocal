using System;

namespace FufuLauncher.Services.CycleChallenge;

public static class CycleChallengeIcons
{
	public const string IconFolderUri = "ms-appx:///Assets/CycleChallenge/Icons/";

	private const string StygianMedalPrefix = "UI_LeyLineChallenge_Medal_";

	private const string TheaterHeraldryPrefix = "UI_RoleCombat_Medal_S_";

	public static string GetLocal(string? iconName)
	{
		if (string.IsNullOrWhiteSpace(iconName))
		{
			return string.Empty;
		}
		string text = iconName.Trim();
		if (text.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || text.StartsWith("https://", StringComparison.OrdinalIgnoreCase) || text.StartsWith("ms-appx://", StringComparison.OrdinalIgnoreCase) || text.StartsWith("ms-appdata://", StringComparison.OrdinalIgnoreCase) || text.StartsWith("file://", StringComparison.OrdinalIgnoreCase))
		{
			return text;
		}
		int num = text.LastIndexOfAny(new char[2] { '/', '\\' });
		if (num >= 0 && num < text.Length - 1)
		{
			text = text.Substring(num + 1);
		}
		if (text.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
		{
			string text2 = text;
			text = text2.Substring(0, text2.Length - 4);
		}
		if (text.Length != 0)
		{
			return "ms-appx:///Assets/CycleChallenge/Icons/" + text + ".png";
		}
		return string.Empty;
	}

	public static string DifficultyMedal(int difficulty, string? iconName = null)
	{
		string local = GetLocal(iconName);
		if (local.Length > 0)
		{
			return local;
		}
		return GetLocal("UI_LeyLineChallenge_Medal_" + Math.Clamp(difficulty, 0, 7));
	}

	public static string TheaterHeraldry(int heraldry)
	{
		return GetLocal("UI_RoleCombat_Medal_S_" + Math.Clamp(heraldry, 0, 5));
	}

	public static string Tarot(bool gotMedal)
	{
		return GetLocal(gotMedal ? "UI_Icon_RoleCombat_Reward_Tarot_04" : "UI_Icon_RoleCombat_Reward_Tarot_05");
	}

	public static string AbyssStar()
	{
		return GetLocal("UI_Icon_Tower_Star");
	}

	public static string TheaterStar(bool got)
	{
		return GetLocal(got ? "UI_Icon_Tower_Star1" : "UI_Icon_Tower_Star2");
	}
}
