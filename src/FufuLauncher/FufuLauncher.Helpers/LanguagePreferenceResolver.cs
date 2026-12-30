using System;
using System.Collections.Generic;
using System.Linq;
using FufuLauncher.ViewModels;

namespace FufuLauncher.Helpers;

public static class LanguagePreferenceResolver
{
	public const string FallbackCulture = "zh-CN";

	private static readonly IReadOnlyDictionary<AppLanguage, string> ExplicitCultures = new Dictionary<AppLanguage, string>
	{
		[AppLanguage.zhCN] = "zh-CN",
		[AppLanguage.zhTW] = "zh-TW",
		[AppLanguage.enUS] = "en-US",
		[AppLanguage.fr] = "fr-FR",
		[AppLanguage.de] = "de-DE",
		[AppLanguage.ru] = "ru-RU",
		[AppLanguage.ja] = "ja-JP",
		[AppLanguage.es] = "es-ES",
		[AppLanguage.esMX] = "es-MX",
		[AppLanguage.ko] = "ko-KR",
		[AppLanguage.it] = "it-IT",
		[AppLanguage.id] = "id-ID",
		[AppLanguage.pt] = "pt-BR",
		[AppLanguage.hi] = "hi-IN"
	};

	private static readonly string[] SupportedCultures = new string[14]
	{
		"zh-CN", "zh-TW", "en-US", "fr-FR", "de-DE", "ru-RU", "ja-JP", "es-ES", "es-MX", "ko-KR",
		"it-IT", "id-ID", "pt-BR", "hi-IN"
	};

	public static string Resolve(AppLanguage language, IEnumerable<string>? systemLanguagePreferences)
	{
		if (!ExplicitCultures.TryGetValue(language, out string value))
		{
			return ResolveSystemCulture(systemLanguagePreferences);
		}
		return value;
	}

	public static string ResolveSystemCulture(IEnumerable<string>? systemLanguagePreferences)
	{
		if (systemLanguagePreferences == null)
		{
			return "zh-CN";
		}
		foreach (string preferredCulture in systemLanguagePreferences)
		{
			if (!string.IsNullOrWhiteSpace(preferredCulture))
			{
				string text = SupportedCultures.FirstOrDefault((string culture) => string.Equals(culture, preferredCulture, StringComparison.OrdinalIgnoreCase));
				if (text != null)
				{
					return text;
				}
				string languageCode = preferredCulture.Trim().Split(new char[2] { '-', '_' }, 2)[0];
				string text2 = SupportedCultures.FirstOrDefault((string culture) => culture.StartsWith(languageCode + "-", StringComparison.OrdinalIgnoreCase));
				if (text2 != null)
				{
					return text2;
				}
			}
		}
		return "zh-CN";
	}
}
