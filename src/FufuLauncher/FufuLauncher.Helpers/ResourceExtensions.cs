using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Linq;

namespace FufuLauncher.Helpers;

public static class ResourceExtensions
{
	private static readonly Dictionary<string, Dictionary<string, string>> _resources = new Dictionary<string, Dictionary<string, string>>();

	private static string? _currentCulture;

	private static readonly object _lock = new object();

	private static bool _loaded;

	public static string? CurrentCulture
	{
		get
		{
			lock (_lock)
			{
				return _currentCulture;
			}
		}
	}

	public static void SetLanguage(string? culture)
	{
		lock (_lock)
		{
			_currentCulture = (string.IsNullOrEmpty(culture) ? null : culture);
		}
	}

	private static void EnsureLoaded()
	{
		if (_loaded)
		{
			return;
		}
		lock (_lock)
		{
			if (_loaded)
			{
				return;
			}
			try
			{
				string baseDirectory = AppContext.BaseDirectory;
				LoadResw(Path.Combine(baseDirectory, "Strings", "zh-CN", "Resources.resw"), "zh-CN");
				LoadResw(Path.Combine(baseDirectory, "Strings", "en-US", "Resources.resw"), "en-US");
				LoadResw(Path.Combine(baseDirectory, "Strings", "fr-FR", "Resources.resw"), "fr-FR");
				LoadResw(Path.Combine(baseDirectory, "Strings", "de-DE", "Resources.resw"), "de-DE");
				LoadResw(Path.Combine(baseDirectory, "Strings", "ru-RU", "Resources.resw"), "ru-RU");
				LoadResw(Path.Combine(baseDirectory, "Strings", "ja-JP", "Resources.resw"), "ja-JP");
				LoadResw(Path.Combine(baseDirectory, "Strings", "es-ES", "Resources.resw"), "es-ES");
				LoadResw(Path.Combine(baseDirectory, "Strings", "zh-TW", "Resources.resw"), "zh-TW");
				LoadResw(Path.Combine(baseDirectory, "Strings", "ko-KR", "Resources.resw"), "ko-KR");
				LoadResw(Path.Combine(baseDirectory, "Strings", "it-IT", "Resources.resw"), "it-IT");
				LoadResw(Path.Combine(baseDirectory, "Strings", "id-ID", "Resources.resw"), "id-ID");
				LoadResw(Path.Combine(baseDirectory, "Strings", "pt-BR", "Resources.resw"), "pt-BR");
				LoadResw(Path.Combine(baseDirectory, "Strings", "es-MX", "Resources.resw"), "es-MX");
				LoadResw(Path.Combine(baseDirectory, "Strings", "hi-IN", "Resources.resw"), "hi-IN");
			}
			catch (Exception)
			{
			}
			finally
			{
				_loaded = true;
			}
		}
	}

	private static void LoadResw(string path, string culture)
	{
		if (!File.Exists(path))
		{
			return;
		}
		try
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			XDocument xDocument = XDocument.Load(path);
			if (xDocument.Root == null)
			{
				return;
			}
			foreach (XElement item in xDocument.Root.Elements("data"))
			{
				string text = item.Attribute("name")?.Value;
				string text2 = item.Element("value")?.Value;
				if (!string.IsNullOrEmpty(text) && text2 != null)
				{
					dictionary[text] = text2.Replace("\\n", "\n");
				}
			}
			_resources[culture] = dictionary;
		}
		catch (Exception)
		{
		}
	}

	public static string GetLocalized(this string resourceKey)
	{
		try
		{
			EnsureLoaded();
			string currentCulture;
			lock (_lock)
			{
				currentCulture = _currentCulture;
			}
			if (currentCulture != null && _resources.TryGetValue(currentCulture, out Dictionary<string, string> value) && value.TryGetValue(resourceKey, out var value2))
			{
				return value2;
			}
			if (currentCulture != "zh-CN" && _resources.TryGetValue("zh-CN", out Dictionary<string, string> value3) && value3.TryGetValue(resourceKey, out var value4))
			{
				return value4;
			}
			if (currentCulture != "en-US" && _resources.TryGetValue("en-US", out Dictionary<string, string> value5) && value5.TryGetValue(resourceKey, out var value6))
			{
				return value6;
			}
			foreach (KeyValuePair<string, Dictionary<string, string>> resource in _resources)
			{
				if (resource.Key != currentCulture && resource.Key != "zh-CN" && resource.Key != "en-US" && resource.Value.TryGetValue(resourceKey, out var value7))
				{
					return value7;
				}
			}
			return resourceKey;
		}
		catch (Exception)
		{
			return resourceKey;
		}
	}
}
