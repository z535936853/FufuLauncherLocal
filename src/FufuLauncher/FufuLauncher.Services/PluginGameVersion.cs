using System;
using System.Globalization;
using System.Text;

namespace FufuLauncher.Services;

internal readonly struct PluginGameVersion
{
	private const int MaxPrecision = 4;

	private readonly int _first;

	private readonly int _second;

	private readonly int _third;

	private readonly int _fourth;

	public int Precision { get; }

	public bool IsValid => Precision > 0;

	private PluginGameVersion(int first, int second, int third, int fourth, int precision)
	{
		_first = first;
		_second = second;
		_third = third;
		_fourth = fourth;
		Precision = precision;
	}

	public static bool TryParse(string? text, out PluginGameVersion version)
	{
		version = default(PluginGameVersion);
		if (string.IsNullOrWhiteSpace(text))
		{
			return false;
		}
		string text2 = text.Trim();
		bool flag = text2.Length > 1;
		if (flag)
		{
			char c = text2[0];
			bool flag2 = ((c == 'V' || c == 'v') ? true : false);
			flag = flag2;
		}
		if (flag && char.IsAsciiDigit(text2[1]))
		{
			text2 = text2.Substring(1).TrimStart();
		}
		string[] array = text2.Split('.');
		if (array.Length == 0 || array.Length > 4)
		{
			return false;
		}
		Span<int> span = stackalloc int[4];
		int num = 0;
		for (int i = 0; i < array.Length; i++)
		{
			string text3 = array[i].Trim();
			if (text3.Length == 0)
			{
				return false;
			}
			if (IsWildcard(text3))
			{
				if (i == array.Length - 1)
				{
					break;
				}
				return false;
			}
			int num2 = CountLeadingDigits(text3);
			if (num2 == 0)
			{
				return false;
			}
			if (num2 != text3.Length && i != array.Length - 1)
			{
				return false;
			}
			if (!int.TryParse(text3.Substring(0, num2), NumberStyles.None, CultureInfo.InvariantCulture, out var result))
			{
				return false;
			}
			if (result > 9999)
			{
				return false;
			}
			span[num++] = result;
		}
		if (num == 0)
		{
			return false;
		}
		version = new PluginGameVersion(span[0], (num > 1) ? span[1] : 0, (num > 2) ? span[2] : 0, (num > 3) ? span[3] : 0, num);
		return true;
	}

	public static bool TryParseGameVersion(string? text, out PluginGameVersion version)
	{
		version = default(PluginGameVersion);
		if (string.IsNullOrWhiteSpace(text))
		{
			return false;
		}
		if (TryParse(text, out version))
		{
			return true;
		}
		string text2 = text.Trim();
		for (int i = 0; i < text2.Length; i++)
		{
			if (char.IsAsciiDigit(text2[i]) && TryParse(text2.Substring(i), out version))
			{
				return true;
			}
		}
		return false;
	}

	public int ComponentAt(int index)
	{
		return index switch
		{
			0 => _first, 
			1 => _second, 
			2 => _third, 
			_ => _fourth, 
		};
	}

	public int CompareTo(PluginGameVersion other)
	{
		if (!IsValid || !other.IsValid)
		{
			return 0;
		}
		int num = Math.Min(Precision, other.Precision);
		for (int i = 0; i < num; i++)
		{
			int num2 = ComponentAt(i).CompareTo(other.ComponentAt(i));
			if (num2 != 0)
			{
				return num2;
			}
		}
		return 0;
	}

	public override string ToString()
	{
		if (!IsValid)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < Precision; i++)
		{
			if (i > 0)
			{
				stringBuilder.Append('.');
			}
			stringBuilder.Append(ComponentAt(i).ToString(CultureInfo.InvariantCulture));
		}
		return stringBuilder.ToString();
	}

	private static bool IsWildcard(string segment)
	{
		switch (segment)
		{
		case "*":
		case "x":
		case "X":
			return true;
		default:
			return false;
		}
	}

	private static int CountLeadingDigits(string segment)
	{
		int i;
		for (i = 0; i < segment.Length && char.IsAsciiDigit(segment[i]); i++)
		{
		}
		return i;
	}
}
