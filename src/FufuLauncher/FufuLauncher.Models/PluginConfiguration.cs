using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Services;

namespace FufuLauncher.Models;

public sealed class PluginConfiguration
{
	private sealed record OptionSource(PluginConfigOption Option, int HeaderLine, IReadOnlyList<int> ValueLines, string OriginalValue);

	private sealed class Section(string name, int headerLine)
	{
		public string Name { get; } = name;

		public int HeaderLine { get; } = headerLine;

		public Dictionary<string, string> Items { get; } = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

		public List<int> ValueLines { get; } = new List<int>();
	}

	private readonly string[] _lines;

	private readonly string _lineEnding;

	private readonly Encoding _encoding;

	private readonly IReadOnlyList<OptionSource> _sources;

	private readonly SemaphoreSlim _saveLock = new SemaphoreSlim(1, 1);

	private long _version;

	private long _savedVersion;

	public IReadOnlyDictionary<string, string> GeneralInfo { get; }

	public IReadOnlyList<PluginConfigOption> Options { get; }

	public bool HasChanges => _version != _savedVersion;

	private PluginConfiguration(string text, Encoding encoding)
	{
		_encoding = encoding;
		_lineEnding = (text.Contains("\r\n", StringComparison.Ordinal) ? "\r\n" : (text.Contains('\r') ? "\r" : (text.Contains('\n') ? "\n" : Environment.NewLine)));
		_lines = text.Replace("\r\n", "\n", StringComparison.Ordinal).Replace('\r', '\n').Split('\n');
		Dictionary<string, string> general = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		List<OptionSource> list = new List<OptionSource>();
		Section section = null;
		for (int i = 0; i < _lines.Length; i++)
		{
			string text2 = _lines[i].Trim();
			if (text2.Length == 0 || text2.StartsWith(';') || text2.StartsWith('#'))
			{
				continue;
			}
			if (text2.StartsWith('[') && text2.EndsWith(']'))
			{
				AddSection(section, general, list);
				string text3 = text2;
				section = new Section(text3.Substring(1, text3.Length - 1 - 1).Trim(), i);
				continue;
			}
			int num = text2.IndexOf('=');
			if (section != null && num >= 0)
			{
				string text4 = text2.Substring(0, num).Trim();
				section.Items[text4] = text2.Substring(num + 1).Trim();
				if (text4.Equals("Value", StringComparison.OrdinalIgnoreCase))
				{
					section.ValueLines.Add(i);
				}
			}
		}
		AddSection(section, general, list);
		GeneralInfo = general;
		_sources = list;
		Options = list.Select((OptionSource source) => source.Option).ToArray();
		foreach (PluginConfigOption option in Options)
		{
			option.PropertyChanged += OnOptionPropertyChanged;
		}
	}

	public static async Task<PluginConfiguration> LoadAsync(string path, CancellationToken cancellationToken)
	{
		byte[] array = await File.ReadAllBytesAsync(path, cancellationToken);
		byte b;
		(Encoding, int) tuple;
		if (array != null)
		{
			int num = array.Length;
			if (num >= 3)
			{
				if (num < 4)
				{
					b = array[0];
					if (b == 239)
					{
						goto IL_012a;
					}
					goto IL_014b;
				}
				b = array[0];
				if ((uint)b <= 239u)
				{
					if (b != 0)
					{
						if (b == 239)
						{
							goto IL_012a;
						}
					}
					else if (array[1] == 0 && array[2] == 254 && array[3] == byte.MaxValue)
					{
						tuple = (new UTF32Encoding(bigEndian: true, byteOrderMark: true, throwOnInvalidCharacters: true), 4);
						goto IL_01dd;
					}
				}
				else
				{
					if (b == 254)
					{
						goto IL_0169;
					}
					if (b == byte.MaxValue && array[1] == 254)
					{
						if (array[2] != 0 || array[3] != 0)
						{
							goto IL_01aa;
						}
						tuple = (new UTF32Encoding(bigEndian: false, byteOrderMark: true, throwOnInvalidCharacters: true), 4);
						goto IL_01dd;
					}
				}
			}
			else if (num >= 2)
			{
				b = array[0];
				goto IL_014b;
			}
		}
		goto IL_01ce;
		IL_014b:
		if (b == byte.MaxValue)
		{
			if (array[1] == 254)
			{
				goto IL_01aa;
			}
		}
		else if (b == 254)
		{
			goto IL_0169;
		}
		goto IL_01ce;
		IL_0169:
		if (array[1] != byte.MaxValue)
		{
			goto IL_01ce;
		}
		tuple = (new UnicodeEncoding(bigEndian: true, byteOrderMark: true, throwOnInvalidBytes: true), 2);
		goto IL_01dd;
		IL_01aa:
		tuple = (new UnicodeEncoding(bigEndian: false, byteOrderMark: true, throwOnInvalidBytes: true), 2);
		goto IL_01dd;
		IL_01ce:
		tuple = (new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true), 0);
		goto IL_01dd;
		IL_012a:
		if (array[1] != 187 || array[2] != 191)
		{
			goto IL_01ce;
		}
		tuple = (new UTF8Encoding(encoderShouldEmitUTF8Identifier: true, throwOnInvalidBytes: true), 3);
		goto IL_01dd;
		IL_01dd:
		var (encoding, num2) = tuple;
		cancellationToken.ThrowIfCancellationRequested();
		return new PluginConfiguration(encoding.GetString(array, num2, array.Length - num2), encoding);
	}

	public async Task SaveAsync(string path)
	{
		await _saveLock.WaitAsync();
		try
		{
			while (HasChanges)
			{
				long version = _version;
				string text = BuildContent();
				if (PluginConfigGuard.TryRepairText(path, text, out string repaired))
				{
					text = repaired;
				}
				await File.WriteAllTextAsync(path, text, _encoding);
				_savedVersion = version;
			}
		}
		finally
		{
			_saveLock.Release();
		}
	}

	private void OnOptionPropertyChanged(object? sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "Value")
		{
			_version++;
		}
	}

	private string BuildContent()
	{
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		Dictionary<int, string> dictionary2 = new Dictionary<int, string>();
		foreach (OptionSource source in _sources)
		{
			if (source.Option.Value == source.OriginalValue)
			{
				continue;
			}
			if (source.ValueLines.Count == 0)
			{
				dictionary2[source.HeaderLine] = "Value = " + source.Option.Value;
				continue;
			}
			foreach (int valueLine in source.ValueLines)
			{
				string text = _lines[valueLine];
				int i;
				for (i = text.IndexOf('=') + 1; i < text.Length && char.IsWhiteSpace(text[i]); i++)
				{
				}
				int num = text.Length;
				while (num > i && char.IsWhiteSpace(text[num - 1]))
				{
					num--;
				}
				dictionary[valueLine] = text.Substring(0, i) + source.Option.Value + text.Substring(num);
			}
		}
		List<string> list = new List<string>(_lines.Length + dictionary2.Count);
		for (int j = 0; j < _lines.Length; j++)
		{
			list.Add(dictionary.GetValueOrDefault(j, _lines[j]));
			if (dictionary2.TryGetValue(j, out var value))
			{
				list.Add(value);
			}
		}
		return string.Join(_lineEnding, list);
	}

	private static void AddSection(Section? section, Dictionary<string, string> general, List<OptionSource> sources)
	{
		if (section == null)
		{
			return;
		}
		if (section.Name.Equals("General", StringComparison.OrdinalIgnoreCase))
		{
			foreach (KeyValuePair<string, string> item in section.Items)
			{
				general[item.Key] = item.Value;
			}
			return;
		}
		string valueOrDefault = section.Items.GetValueOrDefault("Value", string.Empty);
		PluginConfigOption option = new PluginConfigOption(section.Name, section.Items.GetValueOrDefault("Name", string.Empty), section.Items.GetValueOrDefault("Type", string.Empty), section.Items.GetValueOrDefault("Description", string.Empty), valueOrDefault, section.Items.GetValueOrDefault("OptionsSource", string.Empty), section.Items.GetValueOrDefault("Options", string.Empty));
		sources.Add(new OptionSource(option, section.HeaderLine, section.ValueLines, valueOrDefault));
	}
}
