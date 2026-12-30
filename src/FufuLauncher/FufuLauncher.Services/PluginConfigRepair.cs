using System;
using System.Collections.Generic;
using System.Linq;

namespace FufuLauncher.Services;

internal static class PluginConfigRepair
{
	private sealed record RepairedSection(string Name, int BaselineIndex, List<string> Lines, bool IsAdded);

	public static List<string> Repair(PluginConfigBaseline baseline, IReadOnlyList<string> liveLines, out PluginConfigRepairSummary summary)
	{
		summary = new PluginConfigRepairSummary();
		PluginConfigDocument pluginConfigDocument = PluginConfigDocument.Parse(PluginConfigBaseline.SplitLines(baseline.Content));
		PluginConfigDocument pluginConfigDocument2 = PluginConfigDocument.Parse(liveLines);
		Dictionary<string, (PluginConfigSection, int)> dictionary = new Dictionary<string, (PluginConfigSection, int)>(StringComparer.OrdinalIgnoreCase);
		int num = -1;
		for (int i = 0; i < pluginConfigDocument.Sections.Count; i++)
		{
			PluginConfigSection pluginConfigSection = pluginConfigDocument.Sections[i];
			dictionary.TryAdd(pluginConfigSection.Name, (pluginConfigSection, i));
			if (num < 0 && string.Equals(pluginConfigSection.Name, "DEV", StringComparison.OrdinalIgnoreCase))
			{
				num = i;
			}
		}
		List<RepairedSection> list = new List<RepairedSection>(pluginConfigDocument2.Sections.Count + 4);
		List<RepairedSection> list2 = new List<RepairedSection>();
		List<RepairedSection> list3 = new List<RepairedSection>();
		foreach (PluginConfigSection section in pluginConfigDocument2.Sections)
		{
			if (!dictionary.TryGetValue(section.Name, out var value))
			{
				summary.RemovedSections++;
				continue;
			}
			(PluginConfigSection, int) tuple = value;
			PluginConfigSection item = tuple.Item1;
			int item2 = tuple.Item2;
			List<string> list4 = new List<string>(section.Lines.Count);
			HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			list4.Add(section.Lines[0]);
			for (int j = 1; j < section.Lines.Count; j++)
			{
				string text = section.Lines[j];
				if (PluginConfigDocument.TryParseKey(text.Trim(), out string key, out string _) && (!item.Values.ContainsKey(key) || !hashSet.Add(key)))
				{
					summary.RemovedKeys++;
				}
				else
				{
					list4.Add(text);
				}
			}
			int num2 = list4.Count;
			while (num2 > 1 && string.IsNullOrWhiteSpace(list4[num2 - 1]))
			{
				num2--;
			}
			List<string> list5 = new List<string>();
			foreach (string item5 in item.KeyOrder)
			{
				if (!hashSet.Contains(item5))
				{
					list5.Add(item.KeyLines[item5]);
					summary.AddedKeys++;
				}
			}
			if (list5.Count > 0)
			{
				list4.InsertRange(num2, list5);
			}
			RepairedSection item3 = new RepairedSection(section.Name, item2, list4, IsAdded: false);
			if (num >= 0 && item2 == num)
			{
				list2.Add(item3);
			}
			else if (num >= 0 && item2 > num)
			{
				list3.Add(item3);
			}
			else
			{
				list.Add(item3);
			}
		}
		HashSet<string> hashSet2 = new HashSet<string>(pluginConfigDocument2.Sections.Select((PluginConfigSection section) => section.Name), StringComparer.OrdinalIgnoreCase);
		int partitionEndBaselineIndex = ((num >= 0) ? num : pluginConfigDocument.Sections.Count);
		for (int num3 = 0; num3 < pluginConfigDocument.Sections.Count; num3++)
		{
			PluginConfigSection pluginConfigSection2 = pluginConfigDocument.Sections[num3];
			if (!hashSet2.Contains(pluginConfigSection2.Name))
			{
				RepairedSection item4 = new RepairedSection(pluginConfigSection2.Name, num3, pluginConfigSection2.Lines.ToList(), IsAdded: true);
				if (num >= 0 && num3 == num)
				{
					list2.Add(item4);
				}
				else if (num >= 0 && num3 > num)
				{
					int index = FindInsertionIndex(list3, pluginConfigDocument.Sections, num3, pluginConfigDocument.Sections.Count);
					list3.Insert(index, item4);
				}
				else
				{
					int index2 = FindInsertionIndex(list, pluginConfigDocument.Sections, num3, partitionEndBaselineIndex);
					list.Insert(index2, item4);
				}
				summary.AddedSections++;
			}
		}
		List<RepairedSection> list6 = new List<RepairedSection>(list.Count + list2.Count + list3.Count);
		list6.AddRange(list);
		list6.AddRange(list2);
		list6.AddRange(list3);
		List<string> list7 = new List<string>(liveLines.Count + 16);
		list7.AddRange(pluginConfigDocument2.PrefixLines);
		for (int num4 = 0; num4 < list6.Count; num4++)
		{
			RepairedSection repairedSection = list6[num4];
			if ((num4 > 0 || repairedSection.IsAdded) && list7.Count > 0)
			{
				if (!string.IsNullOrWhiteSpace(list7[list7.Count - 1]) && repairedSection.Lines.Count > 0 && !string.IsNullOrWhiteSpace(repairedSection.Lines[0]))
				{
					list7.Add(string.Empty);
				}
			}
			list7.AddRange(repairedSection.Lines);
		}
		return list7;
	}

	private static int FindInsertionIndex(List<RepairedSection> sections, IReadOnlyList<PluginConfigSection> baselineSections, int missingBaselineIndex, int partitionEndBaselineIndex)
	{
		int num = 0;
		for (int i = 0; i < sections.Count; i++)
		{
			if (sections[i].IsAdded && sections[i].BaselineIndex < missingBaselineIndex)
			{
				num = i + 1;
			}
		}
		if (num >= sections.Count)
		{
			return sections.Count;
		}
		for (int j = missingBaselineIndex + 1; j < partitionEndBaselineIndex; j++)
		{
			string nextName = baselineSections[j].Name;
			int num2 = sections.FindIndex(num, (RepairedSection section) => string.Equals(section.Name, nextName, StringComparison.OrdinalIgnoreCase));
			if (num2 >= 0)
			{
				return num2;
			}
		}
		return sections.Count;
	}
}
