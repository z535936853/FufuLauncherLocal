using System;
using System.Diagnostics;
using System.Linq;
using System.Text.RegularExpressions;

namespace FufuLauncher.Helpers;

internal static class DebugLog
{
	private static readonly Stopwatch Clock = Stopwatch.StartNew();

	private static readonly Regex FormatItem = new Regex("\\{\\d+(?:[,:][^}]*)?\\}", RegexOptions.Compiled);

	[Conditional("DEBUG")]
	public static void Info(string module, object? message, params object?[] args)
	{
	}

	[Conditional("DEBUG")]
	public static void Warn(string module, object? message, params object?[] args)
	{
	}

	[Conditional("DEBUG")]
	public static void Error(string module, object? message, Exception? exception = null)
	{
		string text = message?.ToString() ?? string.Empty;
		if (exception != null)
		{
			text = text + Environment.NewLine + exception;
		}
	}

	private static string Format(string module, string level, object? message, object?[] args)
	{
		string text = message?.ToString() ?? string.Empty;
		if (args.Length != 0)
		{
			if (FormatItem.IsMatch(text))
			{
				try
				{
					text = string.Format(text, args);
				}
				catch (FormatException)
				{
					text = text + " " + string.Join(" ", args.Select((object value) => value?.ToString()));
				}
			}
			else
			{
				string text2 = string.Join(" ", args.Select((object value) => value?.ToString()));
				if (!string.IsNullOrWhiteSpace(text2))
				{
					text = text + " " + text2;
				}
			}
		}
		return $"[{module}][{Clock.ElapsedMilliseconds,7}ms][T{Environment.CurrentManagedThreadId}][{level}] {text}";
	}
}
