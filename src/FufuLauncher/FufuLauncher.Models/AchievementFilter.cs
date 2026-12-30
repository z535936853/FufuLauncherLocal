using System;
using System.Collections.Generic;
using System.Linq;

namespace FufuLauncher.Models;

internal static class AchievementFilter
{
	public static List<AchievementItem> Apply(IEnumerable<AchievementItem> achievements, string? searchText, bool hideCompleted, string? version)
	{
		string search = searchText?.Trim();
		List<AchievementItem> list = new List<AchievementItem>();
		foreach (AchievementItem achievement in achievements)
		{
			IEnumerable<AchievementItem> source = (achievement.IsGroup ? achievement.Children.AsEnumerable() : Enumerable.Repeat(achievement, 1));
			if ((hideCompleted && source.All((AchievementItem stage) => stage.IsCompleted)) || (!string.IsNullOrEmpty(version) && !source.Any((AchievementItem stage) => stage.Version == version)))
			{
				continue;
			}
			if (!string.IsNullOrEmpty(search))
			{
				string title = achievement.Title;
				if ((title == null || !title.Contains(search, StringComparison.OrdinalIgnoreCase)) && !source.Any(delegate(AchievementItem stage)
				{
					string title2 = stage.Title;
					return (title2 != null && title2.Contains(search, StringComparison.OrdinalIgnoreCase)) || (stage.Description?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false);
				}))
				{
					continue;
				}
			}
			list.Add(achievement);
		}
		return list;
	}
}
