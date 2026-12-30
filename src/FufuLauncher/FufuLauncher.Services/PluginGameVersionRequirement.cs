using System;
using System.Collections.Generic;
using System.Linq;

namespace FufuLauncher.Services;

internal sealed class PluginGameVersionRequirement
{
	private enum ComparisonKind
	{
		Exact,
		AtLeast,
		GreaterThan,
		AtMost,
		LessThan
	}

	private static readonly char[] OrSeparators = new char[9] { ',', '，', '、', ';', '；', '|', '\n', '\r', '\t' };

	private static readonly char[] AndSeparators = new char[2] { '&', '＆' };

	private static readonly string[] ExclusionPrefixes = new string[9] { "!", "！", "exclude", "except", "not", "不支持", "排除", "除了", "不含" };

	private static readonly string[] AnyKeywords = new string[9] { "*", "any", "all", "anything", "全部", "所有", "任意", "全版本", "通用" };

	private static readonly (string Token, ComparisonKind Kind)[] ComparisonPrefixes = new(string, ComparisonKind)[12]
	{
		(">=", ComparisonKind.AtLeast),
		("=>", ComparisonKind.AtLeast),
		("≥", ComparisonKind.AtLeast),
		("<=", ComparisonKind.AtMost),
		("=<", ComparisonKind.AtMost),
		("≤", ComparisonKind.AtMost),
		("==", ComparisonKind.Exact),
		(">", ComparisonKind.GreaterThan),
		("<", ComparisonKind.LessThan),
		("＞", ComparisonKind.GreaterThan),
		("＜", ComparisonKind.LessThan),
		("=", ComparisonKind.Exact)
	};

	private static readonly string[] RangeSeparators = new string[10] { "..", "~", "～", "-", "－", "–", "—", " to ", "到", "至" };

	private readonly PluginGameVersionCondition[][] _groups;

	private readonly PluginGameVersionCondition[] _exclusions;

	public string Raw { get; }

	private PluginGameVersionRequirement(string raw, PluginGameVersionCondition[][] groups, PluginGameVersionCondition[] exclusions)
	{
		Raw = raw;
		_groups = groups;
		_exclusions = exclusions;
	}

	public static bool TryParse(string? text, out PluginGameVersionRequirement? requirement, out string invalidSegment)
	{
		requirement = null;
		invalidSegment = string.Empty;
		if (string.IsNullOrWhiteSpace(text))
		{
			return false;
		}
		string text2 = text.Trim();
		string text3 = text2.Replace("或者", ",", StringComparison.Ordinal).Replace("或", ",", StringComparison.Ordinal).Replace("并且", "&", StringComparison.Ordinal)
			.Replace("且", "&", StringComparison.Ordinal)
			.Replace("排除", ",排除", StringComparison.Ordinal)
			.Replace("除了", ",除了", StringComparison.Ordinal)
			.Replace("不含", ",不含", StringComparison.Ordinal)
			.Replace("不支持", ",不支持", StringComparison.Ordinal)
			.Replace(" except ", ", except ", StringComparison.OrdinalIgnoreCase)
			.Replace(" exclude ", ", exclude ", StringComparison.OrdinalIgnoreCase)
			.Replace(" not ", ", not ", StringComparison.OrdinalIgnoreCase)
			.Replace("!", ",!", StringComparison.Ordinal)
			.Replace("！", ",！", StringComparison.Ordinal);
		List<PluginGameVersionCondition[]> list = new List<PluginGameVersionCondition[]>();
		List<PluginGameVersionCondition> list2 = new List<PluginGameVersionCondition>();
		int num = 0;
		string[] array = text3.Split(OrSeparators, StringSplitOptions.RemoveEmptyEntries);
		foreach (string obj in array)
		{
			List<PluginGameVersionCondition> list3 = new List<PluginGameVersionCondition>();
			string[] array2 = obj.Split(AndSeparators, StringSplitOptions.RemoveEmptyEntries);
			for (int j = 0; j < array2.Length; j++)
			{
				string text4 = array2[j].Trim();
				if (text4.Length != 0)
				{
					if (!TryParseCondition(text4, out var condition, out var excluded))
					{
						invalidSegment = text4;
						return false;
					}
					num++;
					if (excluded)
					{
						list2.Add(condition);
					}
					else
					{
						list3.Add(condition);
					}
				}
			}
			if (list3.Count > 0)
			{
				list.Add(list3.ToArray());
			}
		}
		if (num == 0)
		{
			invalidSegment = text2;
			return false;
		}
		requirement = new PluginGameVersionRequirement(text2, list.ToArray(), list2.ToArray());
		return true;
	}

	public bool IsSatisfiedBy(PluginGameVersion version)
	{
		if (!version.IsValid)
		{
			return false;
		}
		PluginGameVersionCondition[] exclusions = _exclusions;
		foreach (PluginGameVersionCondition pluginGameVersionCondition in exclusions)
		{
			if (pluginGameVersionCondition.IsSatisfiedBy(version))
			{
				return false;
			}
		}
		if (_groups.Length == 0)
		{
			return true;
		}
		PluginGameVersionCondition[][] groups = _groups;
		foreach (PluginGameVersionCondition[] obj in groups)
		{
			bool flag = true;
			exclusions = obj;
			foreach (PluginGameVersionCondition pluginGameVersionCondition2 in exclusions)
			{
				if (!pluginGameVersionCondition2.IsSatisfiedBy(version))
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsSatisfiedByGameVersion(string? gameVersion)
	{
		if (PluginGameVersion.TryParse(gameVersion, out var version))
		{
			return IsSatisfiedBy(version);
		}
		return false;
	}

	private static bool TryParseCondition(string segment, out PluginGameVersionCondition condition, out bool excluded)
	{
		condition = default(PluginGameVersionCondition);
		string text = StripExclusionPrefix(segment, out excluded).Trim();
		if (text.Length == 0)
		{
			return false;
		}
		if (IsAnyKeyword(text))
		{
			condition = PluginGameVersionCondition.Any();
			return true;
		}
		if (TryParseComparison(text, out ComparisonKind kind, out string remainder))
		{
			if (!PluginGameVersion.TryParse(remainder, out var version))
			{
				return false;
			}
			condition = kind switch
			{
				ComparisonKind.AtLeast => PluginGameVersionCondition.AtLeast(version), 
				ComparisonKind.GreaterThan => PluginGameVersionCondition.GreaterThan(version), 
				ComparisonKind.AtMost => PluginGameVersionCondition.AtMost(version), 
				ComparisonKind.LessThan => PluginGameVersionCondition.LessThan(version), 
				_ => PluginGameVersionCondition.Exact(version), 
			};
			return true;
		}
		if (text.EndsWith('+'))
		{
			string text2 = text;
			if (!PluginGameVersion.TryParse(text2.Substring(0, text2.Length - 1).Trim(), out var version2))
			{
				return false;
			}
			condition = PluginGameVersionCondition.AtLeast(version2);
			return true;
		}
		(int, int) tuple = FindRangeSeparator(text);
		if (tuple.Item1 >= 0)
		{
			string text3 = text.Substring(0, tuple.Item1).Trim();
			string text4 = text.Substring(tuple.Item1 + tuple.Item2).Trim();
			if (text3.Length == 0 && text4.Length == 0)
			{
				return false;
			}
			if (text3.Length == 0)
			{
				if (!PluginGameVersion.TryParse(text4, out var version3))
				{
					return false;
				}
				condition = PluginGameVersionCondition.AtMost(version3);
				return true;
			}
			if (text4.Length == 0)
			{
				if (!PluginGameVersion.TryParse(text3, out var version4))
				{
					return false;
				}
				condition = PluginGameVersionCondition.AtLeast(version4);
				return true;
			}
			if (!PluginGameVersion.TryParse(text3, out var version5))
			{
				return false;
			}
			if (!PluginGameVersion.TryParse(text4, out var version6))
			{
				return false;
			}
			if (version5.CompareTo(version6) > 0)
			{
				return false;
			}
			condition = PluginGameVersionCondition.Between(version5, version6);
			return true;
		}
		if (!PluginGameVersion.TryParse(text, out var version7))
		{
			return false;
		}
		condition = PluginGameVersionCondition.Exact(version7);
		return true;
	}

	private static string StripExclusionPrefix(string segment, out bool excluded)
	{
		excluded = false;
		string[] exclusionPrefixes = ExclusionPrefixes;
		foreach (string text in exclusionPrefixes)
		{
			if (segment.StartsWith(text, StringComparison.OrdinalIgnoreCase))
			{
				excluded = true;
				return segment.Substring(text.Length);
			}
		}
		return segment;
	}

	private static bool IsAnyKeyword(string value)
	{
		return AnyKeywords.Any((string keyword) => string.Equals(keyword, value, StringComparison.OrdinalIgnoreCase));
	}

	private static bool TryParseComparison(string text, out ComparisonKind kind, out string remainder)
	{
		kind = ComparisonKind.Exact;
		remainder = text;
		(string, ComparisonKind)[] comparisonPrefixes = ComparisonPrefixes;
		for (int i = 0; i < comparisonPrefixes.Length; i++)
		{
			var (text2, comparisonKind) = comparisonPrefixes[i];
			if (text.StartsWith(text2, StringComparison.Ordinal))
			{
				kind = comparisonKind;
				remainder = text.Substring(text2.Length).Trim();
				return true;
			}
		}
		return false;
	}

	private static (int Index, int Length) FindRangeSeparator(string text)
	{
		int num = -1;
		int num2 = 0;
		string[] rangeSeparators = RangeSeparators;
		foreach (string text2 in rangeSeparators)
		{
			int num3 = text.IndexOf(text2, StringComparison.OrdinalIgnoreCase);
			if (num3 >= 0 && (num < 0 || num3 <= num) && (num3 != num || text2.Length > num2))
			{
				num = num3;
				num2 = text2.Length;
			}
		}
		return (Index: num, Length: num2);
	}
}
