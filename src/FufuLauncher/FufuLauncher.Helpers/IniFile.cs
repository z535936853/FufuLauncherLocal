using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using FufuLauncher.Services;

namespace FufuLauncher.Helpers;

public class IniFile
{
	private readonly string _path;

	public IniFile(string path)
	{
		_path = path;
	}

	public Dictionary<string, Dictionary<string, string>> ReadAll(CancellationToken cancellationToken = default(CancellationToken))
	{
		Dictionary<string, Dictionary<string, string>> dictionary = new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);
		if (!File.Exists(_path))
		{
			return dictionary;
		}
		string text = string.Empty;
		foreach (string item in File.ReadLines(_path, Encoding.UTF8))
		{
			cancellationToken.ThrowIfCancellationRequested();
			string text2 = item.Trim();
			if (string.IsNullOrWhiteSpace(text2) || text2.StartsWith(";"))
			{
				continue;
			}
			if (text2.StartsWith("[") && text2.EndsWith("]"))
			{
				text = text2.Substring(1, text2.Length - 2).Trim();
				if (!dictionary.ContainsKey(text))
				{
					dictionary[text] = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
				}
				continue;
			}
			int num = text2.IndexOf('=');
			if (num > 0 && !string.IsNullOrEmpty(text))
			{
				string key = text2.Substring(0, num).Trim();
				string value = text2.Substring(num + 1).Trim();
				dictionary[text][key] = value;
			}
		}
		return dictionary;
	}

	public void WriteValue(string section, string key, string value)
	{
		if (!File.Exists(_path))
		{
			throw new FileNotFoundException(_path ?? "");
		}
		List<string> lines = new List<string>(File.ReadAllLines(_path, Encoding.UTF8));
		UpdateLinesForKeyValue(lines, section, key, value);
		SaveToFile(lines);
	}

	public void UpdateMultiple(Dictionary<string, Dictionary<string, string>> updates, CancellationToken cancellationToken = default(CancellationToken))
	{
		cancellationToken.ThrowIfCancellationRequested();
		if (!File.Exists(_path))
		{
			throw new FileNotFoundException("Configuration file was not found: " + _path);
		}
		Dictionary<string, Dictionary<string, string>> dictionary = updates.ToDictionary<KeyValuePair<string, Dictionary<string, string>>, string, Dictionary<string, string>>((KeyValuePair<string, Dictionary<string, string>> section) => section.Key, (KeyValuePair<string, Dictionary<string, string>> section) => new Dictionary<string, string>(section.Value, StringComparer.OrdinalIgnoreCase), StringComparer.OrdinalIgnoreCase);
		List<string> output = new List<string>();
		Dictionary<string, string> currentUpdates = null;
		foreach (string item in File.ReadLines(_path, Encoding.UTF8))
		{
			cancellationToken.ThrowIfCancellationRequested();
			string text = item.Trim();
			if (text.StartsWith('[') && text.EndsWith(']'))
			{
				AppendMissingValues();
				string text2 = text;
				dictionary.TryGetValue(text2.Substring(1, text2.Length - 1 - 1).Trim(), out currentUpdates);
				output.Add(item);
			}
			else
			{
				int num = text.IndexOf('=');
				if (currentUpdates != null && num >= 0 && currentUpdates.Remove(text.Substring(0, num).Trim(), out string value))
				{
					output.Add(text.Substring(0, num).Trim() + " = " + value);
				}
				else
				{
					output.Add(item);
				}
			}
		}
		AppendMissingValues();
		cancellationToken.ThrowIfCancellationRequested();
		SaveToFile(output);
		void AppendMissingValues()
		{
			if (currentUpdates != null)
			{
				foreach (KeyValuePair<string, string> item2 in currentUpdates)
				{
					output.Add(item2.Key + " = " + item2.Value);
				}
				currentUpdates.Clear();
			}
		}
	}

	private void UpdateLinesForKeyValue(List<string> lines, string section, string key, string value)
	{
		bool flag = false;
		bool flag2 = false;
		for (int i = 0; i < lines.Count; i++)
		{
			string text = lines[i].Trim();
			if (text.StartsWith("[") && text.EndsWith("]"))
			{
				string text2 = text.Substring(1, text.Length - 2).Trim();
				if (flag)
				{
					lines.Insert(i, key + " = " + value);
					flag2 = true;
					break;
				}
				flag = text2.Equals(section, StringComparison.OrdinalIgnoreCase);
			}
			else if (flag)
			{
				int num = text.IndexOf('=');
				if (num > 0 && text.Substring(0, num).Trim().Equals(key, StringComparison.OrdinalIgnoreCase))
				{
					lines[i] = key + " = " + value;
					flag2 = true;
					break;
				}
			}
		}
		if (flag && !flag2)
		{
			lines.Add(key + " = " + value);
		}
	}

	private void SaveToFile(List<string> lines)
	{
		try
		{
			if (PluginConfigGuard.TryRepairLines(_path, lines, out List<string> repaired))
			{
				lines = repaired;
			}
			File.WriteAllLines(_path, lines, Encoding.UTF8);
		}
		catch (UnauthorizedAccessException)
		{
			throw new UnauthorizedAccessException("IniFile_AccessDenied".GetLocalized());
		}
		catch (IOException ex2)
		{
			throw new IOException(string.Format("IniFile_WriteFailed".GetLocalized(), ex2.Message));
		}
		catch (Exception ex3)
		{
			throw new Exception(string.Format("IniFile_WriteError".GetLocalized(), ex3.Message));
		}
	}
}
