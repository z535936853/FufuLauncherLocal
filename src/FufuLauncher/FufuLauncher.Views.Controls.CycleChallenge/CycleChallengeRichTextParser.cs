using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Media;
using Windows.UI;

namespace FufuLauncher.Views.Controls.CycleChallenge;

internal static class CycleChallengeRichTextParser
{
	private enum SegmentKind
	{
		Text,
		LineBreak,
		LinkOpen,
		LinkClose
	}

	private readonly record struct RichSegment(string Text, Color? Foreground, SegmentKind Kind);

	private const string ColorOpenPrefix = "<color=";

	private const string ColorCloseTag = "</color>";

	private const string LinkOpenPrefix = "{LINK#";

	private const string LinkCloseTag = "{/LINK}";

	private static readonly Color LinkForeground = Color.FromArgb(byte.MaxValue, 243, 144, 1);

	public static void Apply(RichTextBlock target, IReadOnlyList<string>? descriptions)
	{
		target.Blocks.Clear();
		if (descriptions == null || descriptions.Count == 0)
		{
			return;
		}
		foreach (string description in descriptions)
		{
			if (!string.IsNullOrWhiteSpace(description))
			{
				Paragraph paragraph = BuildParagraph(description);
				if (paragraph.Inlines.Count > 0)
				{
					target.Blocks.Add(paragraph);
				}
			}
		}
	}

	internal static Paragraph BuildParagraph(string text)
	{
		Paragraph paragraph = new Paragraph();
		Underline underline = null;
		foreach (RichSegment item in Tokenize(text))
		{
			switch (item.Kind)
			{
			case SegmentKind.LinkOpen:
				if ((object)underline != null)
				{
					paragraph.Inlines.Add(underline);
				}
				underline = new Underline
				{
					Foreground = new SolidColorBrush(LinkForeground)
				};
				continue;
			case SegmentKind.LinkClose:
				if ((object)underline != null)
				{
					paragraph.Inlines.Add(underline);
					underline = null;
				}
				continue;
			case SegmentKind.LineBreak:
				AddInline(paragraph, underline, new LineBreak());
				continue;
			}
			if (item.Text.Length != 0)
			{
				Run run = new Run
				{
					Text = item.Text
				};
				Color? foreground = item.Foreground;
				if (foreground.HasValue)
				{
					Color valueOrDefault = foreground.GetValueOrDefault();
					run.Foreground = new SolidColorBrush(valueOrDefault);
				}
				AddInline(paragraph, underline, run);
			}
		}
		if ((object)underline != null)
		{
			paragraph.Inlines.Add(underline);
		}
		return paragraph;
	}

	private static void AddInline(Paragraph paragraph, Span? link, Inline inline)
	{
		if ((object)link != null)
		{
			link.Inlines.Add(inline);
		}
		else
		{
			paragraph.Inlines.Add(inline);
		}
	}

	private static List<RichSegment> Tokenize(string text)
	{
		List<RichSegment> list = new List<RichSegment>();
		TokenizeCore(text, null, list);
		return list;
	}

	private static void TokenizeCore(string text, Color? inheritedColor, List<RichSegment> segments)
	{
		StringBuilder plain = new StringBuilder();
		int num = 0;
		while (num < text.Length)
		{
			char c = text[num];
			switch (c)
			{
			case '\n':
				FlushPlain();
				segments.Add(new RichSegment(string.Empty, inheritedColor, SegmentKind.LineBreak));
				num++;
				continue;
			case '\\':
				if (num + 1 < text.Length && text[num + 1] == 'n')
				{
					FlushPlain();
					segments.Add(new RichSegment(string.Empty, inheritedColor, SegmentKind.LineBreak));
					num += 2;
					continue;
				}
				break;
			}
			if (c == '{' && TryReadLinkTag(text, num, out var kind, out var nextIndex))
			{
				FlushPlain();
				segments.Add(new RichSegment(string.Empty, inheritedColor, kind));
				num = nextIndex;
				continue;
			}
			if (c == '<' && TryReadColorTag(text, num, out var contentStart, out var color))
			{
				int num2 = text.IndexOf("</color>", contentStart, StringComparison.OrdinalIgnoreCase);
				if (num2 >= 0)
				{
					FlushPlain();
					int num3 = contentStart;
					TokenizeCore(text.Substring(num3, num2 - num3), color, segments);
					num = num2 + "</color>".Length;
					continue;
				}
			}
			plain.Append(c);
			num++;
		}
		FlushPlain();
		void FlushPlain()
		{
			if (plain.Length > 0)
			{
				segments.Add(new RichSegment(plain.ToString(), inheritedColor, SegmentKind.Text));
				plain.Clear();
			}
		}
	}

	private static bool TryReadLinkTag(string text, int startIndex, out SegmentKind kind, out int nextIndex)
	{
		kind = SegmentKind.Text;
		nextIndex = startIndex;
		ReadOnlySpan<char> span = text.AsSpan(startIndex);
		if (span.StartsWith("{/LINK}".AsSpan(), StringComparison.OrdinalIgnoreCase))
		{
			kind = SegmentKind.LinkClose;
			nextIndex = startIndex + "{/LINK}".Length;
			return true;
		}
		if (!span.StartsWith("{LINK#".AsSpan(), StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		int num = text.IndexOf('}', startIndex);
		if (num < 0)
		{
			return false;
		}
		kind = SegmentKind.LinkOpen;
		nextIndex = num + 1;
		return true;
	}

	private static bool TryReadColorTag(string text, int startIndex, out int contentStart, out Color color)
	{
		contentStart = 0;
		color = default(Color);
		if (!text.AsSpan(startIndex).StartsWith("<color=".AsSpan(), StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		int num = startIndex + "<color=".Length;
		int num2 = text.IndexOf('>', num);
		if (num2 < 0)
		{
			return false;
		}
		int num3 = num;
		if (!TryParseColor(text.Substring(num3, num2 - num3), out color))
		{
			return false;
		}
		contentStart = num2 + 1;
		return true;
	}

	private static bool TryParseColor(string? raw, out Color color)
	{
		color = default(Color);
		if (string.IsNullOrWhiteSpace(raw))
		{
			return false;
		}
		string text = raw.Trim();
		if (text.StartsWith('#'))
		{
			text = text.Substring(1);
		}
		return text.Length switch
		{
			8 => TryParseHex(text, out color, withAlpha: true), 
			6 => TryParseHex(text, out color, withAlpha: false), 
			3 => TryParseShortHex(text, out color), 
			4 => TryParseShortHex(text, out color), 
			_ => false, 
		};
	}

	private static bool TryParseHex(string hex, out Color color, bool withAlpha)
	{
		color = default(Color);
		if (!TryParseByte(hex.AsSpan(0, 2), out var value) || !TryParseByte(hex.AsSpan(2, 2), out var value2) || !TryParseByte(hex.AsSpan(4, 2), out var value3))
		{
			return false;
		}
		byte value4 = byte.MaxValue;
		if (withAlpha && !TryParseByte(hex.AsSpan(6, 2), out value4))
		{
			return false;
		}
		color = Color.FromArgb(value4, value, value2, value3);
		return true;
	}

	private static bool TryParseShortHex(string hex, out Color color)
	{
		color = default(Color);
		if (!TryParseNibble(hex[0], out var value) || !TryParseNibble(hex[1], out var value2) || !TryParseNibble(hex[2], out var value3))
		{
			return false;
		}
		byte value4 = byte.MaxValue;
		if (hex.Length == 4 && !TryParseNibble(hex[3], out value4))
		{
			return false;
		}
		color = Color.FromArgb(value4, value, value2, value3);
		return true;
	}

	private static bool TryParseByte(ReadOnlySpan<char> span, out byte value)
	{
		return byte.TryParse(span, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out value);
	}

	private static bool TryParseNibble(char c, out byte value)
	{
		value = 0;
		if (!byte.TryParse(c.ToString(), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var result))
		{
			return false;
		}
		value = (byte)((result << 4) | result);
		return true;
	}
}
