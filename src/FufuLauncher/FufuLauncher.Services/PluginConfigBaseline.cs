using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace FufuLauncher.Services;

internal sealed class PluginConfigBaseline
{
	private const int FormatVersion = 1;

	private const int HashSize = 32;

	private static readonly byte[] Magic = new byte[4] { 70, 67, 76, 66 };

	private static readonly Regex BuildDatePattern = new Regex("(\\d{1,2})\\s*月\\s*(\\d{1,2})\\s*[号日]\\s*构建版本", RegexOptions.Compiled);

	public string SourceUrl { get; init; } = string.Empty;

	public DateTimeOffset FetchedAtUtc { get; init; }

	public string Description { get; init; } = string.Empty;

	public int BuildMonth { get; init; }

	public int BuildDay { get; init; }

	public string BuildDateText { get; init; } = string.Empty;

	public string Content { get; init; } = string.Empty;

	public static bool TryParseBuildDate(string? description, out int month, out int day, out string matched)
	{
		month = 0;
		day = 0;
		matched = string.Empty;
		if (string.IsNullOrWhiteSpace(description))
		{
			return false;
		}
		Match match = BuildDatePattern.Match(description);
		if (!match.Success)
		{
			return false;
		}
		if (!int.TryParse(match.Groups[1].Value, out month) || !int.TryParse(match.Groups[2].Value, out day))
		{
			return false;
		}
		int num = month;
		bool flag = ((num < 1 || num > 12) ? true : false);
		bool flag2 = flag;
		if (!flag2)
		{
			int num2 = day;
			bool flag3 = ((num2 < 1 || num2 > 31) ? true : false);
			flag2 = flag3;
		}
		if (flag2)
		{
			return false;
		}
		matched = match.Value;
		return true;
	}

	public static IReadOnlyList<string> SplitLines(string? text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return Array.Empty<string>();
		}
		return text.Replace("\r\n", "\n", StringComparison.Ordinal).Replace('\r', '\n').Split('\n');
	}

	public static void Write(string path, PluginConfigBaseline baseline)
	{
		string directoryName = Path.GetDirectoryName(path);
		if (!string.IsNullOrEmpty(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		byte[] bytes = Encoding.UTF8.GetBytes(baseline.Content ?? string.Empty);
		byte[] buffer = SHA256.HashData(bytes);
		string text = path + ".tmp";
		using (FileStream output = new FileStream(text, FileMode.Create, FileAccess.Write, FileShare.None))
		{
			using BinaryWriter binaryWriter = new BinaryWriter(output, Encoding.UTF8, leaveOpen: false);
			binaryWriter.Write(Magic);
			binaryWriter.Write(1);
			binaryWriter.Write(baseline.SourceUrl ?? string.Empty);
			binaryWriter.Write(baseline.FetchedAtUtc.UtcDateTime.Ticks);
			binaryWriter.Write(baseline.Description ?? string.Empty);
			binaryWriter.Write(baseline.BuildMonth);
			binaryWriter.Write(baseline.BuildDay);
			binaryWriter.Write(baseline.BuildDateText ?? string.Empty);
			binaryWriter.Write(bytes.Length);
			binaryWriter.Write(bytes);
			binaryWriter.Write(buffer);
		}
		File.Move(text, path, overwrite: true);
	}

	public static PluginConfigBaseline? Read(string path)
	{
		try
		{
			if (!File.Exists(path))
			{
				return null;
			}
			using FileStream input = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
			using BinaryReader binaryReader = new BinaryReader(input, Encoding.UTF8, leaveOpen: false);
			byte[] array = binaryReader.ReadBytes(Magic.Length);
			if (array.Length != Magic.Length || !((ReadOnlySpan<byte>)array).SequenceEqual((ReadOnlySpan<byte>)Magic))
			{
				return null;
			}
			if (binaryReader.ReadInt32() != 1)
			{
				return null;
			}
			string sourceUrl = binaryReader.ReadString();
			DateTimeOffset fetchedAtUtc = new DateTimeOffset(binaryReader.ReadInt64(), TimeSpan.Zero);
			string description = binaryReader.ReadString();
			int buildMonth = binaryReader.ReadInt32();
			int buildDay = binaryReader.ReadInt32();
			string buildDateText = binaryReader.ReadString();
			int num = binaryReader.ReadInt32();
			if (num < 0 || num > 4194304)
			{
				return null;
			}
			byte[] array2 = binaryReader.ReadBytes(num);
			if (array2.Length != num)
			{
				return null;
			}
			byte[] array3 = binaryReader.ReadBytes(32);
			if (array3.Length != 32 || !((ReadOnlySpan<byte>)SHA256.HashData(array2)).SequenceEqual((ReadOnlySpan<byte>)array3))
			{
				return null;
			}
			return new PluginConfigBaseline
			{
				SourceUrl = sourceUrl,
				FetchedAtUtc = fetchedAtUtc,
				Description = description,
				BuildMonth = buildMonth,
				BuildDay = buildDay,
				BuildDateText = buildDateText,
				Content = Encoding.UTF8.GetString(array2)
			};
		}
		catch
		{
			return null;
		}
	}
}
