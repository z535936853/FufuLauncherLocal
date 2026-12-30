using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace FufuLauncher.Models.CycleChallenge;

public sealed record StygianMonster(string? Name, string? IconUrl, int Level, IReadOnlyList<string> Descriptions)
{
	public bool IsPresent
	{
		get
		{
			if (string.IsNullOrWhiteSpace(Name))
			{
				return !string.IsNullOrWhiteSpace(IconUrl);
			}
			return true;
		}
	}

	public string DisplayName
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(Name))
			{
				return Name;
			}
			return "?";
		}
	}

	public string LevelText
	{
		get
		{
			if (Level <= 0)
			{
				return string.Empty;
			}
			return $"Lv.{Level}";
		}
	}

	public bool HasLevel => Level > 0;

	public bool HasDescriptions => Descriptions.Count > 0;

	public static StygianMonster Empty { get; } = new StygianMonster(null, null, 0, Array.Empty<string>());

	[CompilerGenerated]
	private StygianMonster(StygianMonster original)
	{
		Name = original.Name;
		IconUrl = original.IconUrl;
		Level = original.Level;
		Descriptions = original.Descriptions;
	}
}
