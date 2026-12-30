using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace FufuLauncher.Services.GameServer;

internal static class CutsceneAudioTracks
{
	private const uint Segment = 408125543u;

	private const uint Tracks = 374648427u;

	private const uint TrackEntry = 174u;

	private const uint TrackType = 131u;

	private const uint TrackName = 21358u;

	private const uint CodecId = 134u;

	private const uint TrackLanguage = 2274716u;

	private const uint TrackLanguageBcp47 = 2274717u;

	public static IReadOnlyList<CutsceneAudioTrack> Read(string video)
	{
		return ReadMediaTracks(video).AudioTracks;
	}

	public static CutsceneMediaTracks ReadMediaTracks(string video)
	{
		using FileStream fileStream = File.OpenRead(video);
		foreach (var item in ReadChildren(fileStream, fileStream.Length))
		{
			if (item.Id != 408125543)
			{
				continue;
			}
			foreach (var item2 in ReadChildren(fileStream, item.End))
			{
				if (item2.Id == 374648427)
				{
					return ReadTracks(fileStream, item2.End);
				}
			}
		}
		throw new InvalidDataException("The video has no Matroska track table.");
	}

	private static CutsceneMediaTracks ReadTracks(Stream stream, long end)
	{
		List<CutsceneAudioTrack> list = new List<CutsceneAudioTrack>();
		List<CutsceneSubtitleTrack> list2 = new List<CutsceneSubtitleTrack>();
		foreach (var item in ReadChildren(stream, end))
		{
			if (item.Id != 174)
			{
				continue;
			}
			ulong num = 0uL;
			string name = null;
			string codecId = null;
			string text = null;
			string text2 = null;
			foreach (var item2 in ReadChildren(stream, item.End))
			{
				switch (item2.Id)
				{
				case 131u:
					if (item2.End - stream.Position > 8)
					{
						throw new InvalidDataException("Invalid Matroska track type.");
					}
					while (stream.Position < item2.End)
					{
						num = (num << 8) | ReadByte(stream);
					}
					break;
				case 21358u:
					name = ReadText(stream, item2.End);
					break;
				case 134u:
					codecId = ReadText(stream, item2.End);
					break;
				case 2274716u:
					text = ReadText(stream, item2.End);
					break;
				case 2274717u:
					text2 = ReadText(stream, item2.End);
					break;
				}
			}
			switch (num)
			{
			case 2uL:
				list.Add(new CutsceneAudioTrack(list.Count, text2 ?? text, name));
				break;
			case 17uL:
				list2.Add(new CutsceneSubtitleTrack(list2.Count, text2 ?? text, name, codecId));
				break;
			}
		}
		return new CutsceneMediaTracks(list, list2);
	}

	private static IEnumerable<(uint Id, long End)> ReadChildren(Stream stream, long end)
	{
		while (stream.Position < end)
		{
			int width;
			uint num = (uint)ReadVariableInteger(stream, keepMarker: true, out width);
			int width2;
			ulong num2 = ReadVariableInteger(stream, keepMarker: false, out width2);
			long num3 = end - stream.Position;
			bool flag = num2 == (ulong)((1L << 7 * width2) - 1);
			if (num3 < 0 || (flag ? (num != 408125543) : (num2 > (ulong)num3)))
			{
				throw new InvalidDataException("Invalid Matroska element size.");
			}
			long elementEnd = (flag ? end : (stream.Position + (long)num2));
			yield return (Id: num, End: elementEnd);
			stream.Position = elementEnd;
		}
	}

	private static ulong ReadVariableInteger(Stream stream, bool keepMarker, out int width)
	{
		uint num = ReadByte(stream);
		uint num2 = 128u;
		width = 1;
		while (num2 != 0 && (num & num2) == 0)
		{
			num2 >>= 1;
			width++;
		}
		if (num2 == 0 || (keepMarker && width > 4))
		{
			throw new InvalidDataException("Invalid Matroska element header.");
		}
		ulong num3 = (keepMarker ? num : (num & (num2 - 1)));
		for (int i = 1; i < width; i++)
		{
			num3 = (num3 << 8) | ReadByte(stream);
		}
		return num3;
	}

	private static string? ReadText(Stream stream, long end)
	{
		long num = end - stream.Position;
		if ((num <= 0 || num > 256) ? true : false)
		{
			return null;
		}
		Span<byte> span = stackalloc byte[(int)num];
		stream.ReadExactly(span);
		string text = Encoding.UTF8.GetString(span).TrimEnd('\0').Trim();
		if (text.Length <= 0)
		{
			return null;
		}
		return text;
	}

	private static uint ReadByte(Stream stream)
	{
		int num = stream.ReadByte();
		if (num < 0)
		{
			throw new EndOfStreamException();
		}
		return (uint)num;
	}
}
