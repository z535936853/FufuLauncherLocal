using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Constants;

namespace FufuLauncher.Services;

public sealed class TranslationService
{
	private static readonly Lazy<TranslationService> _instance = new Lazy<TranslationService>(() => new TranslationService());

	private readonly HttpClient _httpClient = new HttpClient();

	private const int MaxCharsPerRequest = 500;

	private readonly ConcurrentDictionary<string, string> _cache = new ConcurrentDictionary<string, string>();

	private static readonly Regex s_codeBlockRegex = new Regex("(```[\\s\\S]*?```|`[^`\\n]+`)", RegexOptions.Compiled);

	public static TranslationService Instance => _instance.Value;

	private TranslationService()
	{
	}

	public static string GetLangPair(string targetCulture)
	{
		string targetLanguage;
		string text = (TryGetTargetLanguage(targetCulture, out targetLanguage) ? targetLanguage : "en");
		return "zh-CN|" + text;
	}

	public static bool TryGetTargetLanguage(string? targetCulture, out string targetLanguage)
	{
		string text = targetCulture?.Trim().ToLowerInvariant();
		if (text != null)
		{
			int length = text.Length;
			if (length != 2)
			{
				if (length == 5)
				{
					switch (text[3])
					{
					case 'u':
						break;
					case 'f':
						goto IL_010c;
					case 'd':
						goto IL_0121;
					case 'r':
						goto IL_0136;
					case 'j':
						goto IL_014b;
					case 'e':
						goto IL_0160;
					case 'm':
						goto IL_0175;
					case 'k':
						goto IL_018a;
					case 'i':
						goto IL_019f;
					case 'b':
						goto IL_01d4;
					case 't':
						goto IL_01e9;
					default:
						goto IL_0330;
					}
					if (text == "en-us")
					{
						goto IL_02c8;
					}
				}
			}
			else
			{
				switch (text[1])
				{
				case 'n':
					break;
				case 'r':
					goto IL_0213;
				case 'e':
					goto IL_0228;
				case 'u':
					goto IL_023d;
				case 'a':
					goto IL_0252;
				case 's':
					goto IL_0267;
				case 'o':
					goto IL_0279;
				case 't':
					goto IL_028b;
				case 'd':
					goto IL_02aa;
				case 'i':
					goto IL_02b9;
				default:
					goto IL_0330;
				}
				if (text == "en")
				{
					goto IL_02c8;
				}
			}
		}
		goto IL_0330;
		IL_019f:
		switch (text)
		{
		case "it-it":
			break;
		case "id-id":
			goto IL_0310;
		case "hi-in":
			goto IL_0320;
		default:
			goto IL_0330;
		}
		goto IL_0308;
		IL_0300:
		string text2 = "ko";
		goto IL_0336;
		IL_018a:
		if (text == "ko-kr")
		{
			goto IL_0300;
		}
		goto IL_0330;
		IL_0308:
		text2 = "it";
		goto IL_0336;
		IL_0320:
		text2 = "hi";
		goto IL_0336;
		IL_0330:
		text2 = string.Empty;
		goto IL_0336;
		IL_0213:
		if (text == "fr")
		{
			goto IL_02d0;
		}
		goto IL_0330;
		IL_0228:
		if (text == "de")
		{
			goto IL_02d8;
		}
		goto IL_0330;
		IL_023d:
		if (text == "ru")
		{
			goto IL_02e0;
		}
		goto IL_0330;
		IL_0252:
		if (text == "ja")
		{
			goto IL_02e8;
		}
		goto IL_0330;
		IL_0267:
		if (text == "es")
		{
			goto IL_02f0;
		}
		goto IL_0330;
		IL_0279:
		if (text == "ko")
		{
			goto IL_0300;
		}
		goto IL_0330;
		IL_028b:
		if (text == "it")
		{
			goto IL_0308;
		}
		if (text == "pt")
		{
			goto IL_0318;
		}
		goto IL_0330;
		IL_0336:
		targetLanguage = text2;
		return targetLanguage.Length > 0;
		IL_02aa:
		if (text == "id")
		{
			goto IL_0310;
		}
		goto IL_0330;
		IL_02b9:
		if (text == "hi")
		{
			goto IL_0320;
		}
		goto IL_0330;
		IL_0310:
		text2 = "id";
		goto IL_0336;
		IL_01d4:
		if (text == "pt-br")
		{
			goto IL_0318;
		}
		goto IL_0330;
		IL_0318:
		text2 = "pt";
		goto IL_0336;
		IL_02c8:
		text2 = "en";
		goto IL_0336;
		IL_010c:
		if (text == "fr-fr")
		{
			goto IL_02d0;
		}
		goto IL_0330;
		IL_02d0:
		text2 = "fr";
		goto IL_0336;
		IL_0121:
		if (text == "de-de")
		{
			goto IL_02d8;
		}
		goto IL_0330;
		IL_02d8:
		text2 = "de";
		goto IL_0336;
		IL_0136:
		if (text == "ru-ru")
		{
			goto IL_02e0;
		}
		goto IL_0330;
		IL_02e0:
		text2 = "ru";
		goto IL_0336;
		IL_014b:
		if (text == "ja-jp")
		{
			goto IL_02e8;
		}
		goto IL_0330;
		IL_02e8:
		text2 = "ja";
		goto IL_0336;
		IL_0160:
		if (text == "es-es")
		{
			goto IL_02f0;
		}
		goto IL_0330;
		IL_02f0:
		text2 = "es";
		goto IL_0336;
		IL_0175:
		if (!(text == "es-mx"))
		{
			goto IL_0330;
		}
		text2 = "es";
		goto IL_0336;
		IL_01e9:
		if (!(text == "zh-tw"))
		{
			goto IL_0330;
		}
		text2 = "zh-TW";
		goto IL_0336;
	}

	public static bool IsSupportedTargetCulture(string? targetCulture)
	{
		if (string.IsNullOrWhiteSpace(targetCulture))
		{
			return false;
		}
		string text = targetCulture.Trim();
		if (text.StartsWith("zh", StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		if (TryGetTargetLanguage(text, out string targetLanguage))
		{
			return !targetLanguage.Equals("zh-TW", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	public static List<(string Text, bool IsCode)> SplitMarkdownIntoParagraphs(string markdown)
	{
		List<(string, bool)> list = new List<(string, bool)>();
		if (string.IsNullOrEmpty(markdown))
		{
			return list;
		}
		foreach (var item2 in SplitByCodeBlocks(markdown))
		{
			var (text, _) = item2;
			if (item2.IsCode)
			{
				list.Add((text, true));
				continue;
			}
			string[] array = text.Split(new string[1] { "\n\n" }, StringSplitOptions.None);
			foreach (string item in array)
			{
				list.Add((item, false));
			}
		}
		return list;
	}

	private static List<(string Text, bool IsCode)> SplitByCodeBlocks(string text)
	{
		List<(string, bool)> list = new List<(string, bool)>();
		MatchCollection matchCollection = new Regex("^```", RegexOptions.Multiline).Matches(text);
		if (matchCollection.Count < 2)
		{
			list.Add((text, false));
			return list;
		}
		int num = 0;
		bool flag = false;
		int num2 = 0;
		for (int i = 0; i < matchCollection.Count; i++)
		{
			Match match = matchCollection[i];
			if (!flag)
			{
				if (match.Index > num)
				{
					int num3 = num;
					string text2 = text.Substring(num3, match.Index - num3);
					if (!string.IsNullOrEmpty(text2))
					{
						list.Add((text2, false));
					}
				}
				num2 = match.Index;
				flag = true;
			}
			else
			{
				int num4 = text.IndexOf('\n', match.Index);
				int num5 = ((num4 >= 0) ? (num4 + 1) : text.Length);
				int num3 = num2;
				string item = text.Substring(num3, num5 - num3);
				list.Add((item, true));
				num = num5;
				flag = false;
			}
		}
		if (flag)
		{
			list.Add((text.Substring(num2), true));
		}
		else if (num < text.Length)
		{
			list.Add((text.Substring(num), false));
		}
		return list;
	}

	public static List<string> SplitLongText(string text, int maxLen = 500)
	{
		if (string.IsNullOrEmpty(text) || text.Length <= maxLen)
		{
			return new List<string> { text };
		}
		List<string> list = new List<string>();
		string[] array = Regex.Split(text, "(?<=[。？！\\.\\?\\!\\n])");
		string text2 = string.Empty;
		string[] array2 = array;
		foreach (string text3 in array2)
		{
			if (string.IsNullOrEmpty(text3))
			{
				continue;
			}
			if (text2.Length + text3.Length <= maxLen)
			{
				text2 += text3;
				continue;
			}
			if (!string.IsNullOrEmpty(text2))
			{
				list.Add(text2);
			}
			if (text3.Length > maxLen)
			{
				for (int j = 0; j < text3.Length; j += maxLen)
				{
					string item = text3.Substring(j, Math.Min(maxLen, text3.Length - j));
					list.Add(item);
				}
				text2 = string.Empty;
			}
			else
			{
				text2 = text3;
			}
		}
		if (!string.IsNullOrEmpty(text2))
		{
			list.Add(text2);
		}
		return list;
	}

	public async Task<string> TranslateTextAsync(string text, string langPair, CancellationToken ct = default(CancellationToken))
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			return text;
		}
		string cacheKey = $"{langPair}:{text.GetHashCode():X8}:{text.Length}";
		if (_cache.TryGetValue(cacheKey, out string value))
		{
			return value;
		}
		try
		{
			string myMemoryTranslateRequestUrl = ApiEndpoints.GetMyMemoryTranslateRequestUrl(Uri.EscapeDataString(text), langPair);
			HttpResponseMessage httpResponseMessage = await _httpClient.GetAsync(myMemoryTranslateRequestUrl, ct);
			if (!httpResponseMessage.IsSuccessStatusCode)
			{
				return text;
			}
			using JsonDocument jsonDocument = JsonDocument.Parse(await httpResponseMessage.Content.ReadAsStringAsync(ct));
			JsonElement rootElement = jsonDocument.RootElement;
			if (!HasUsableResponseStatus(rootElement))
			{
				return text;
			}
			if (rootElement.TryGetProperty("responseData", out var value2) && value2.TryGetProperty("translatedText", out var value3))
			{
				string text2 = value3.GetString() ?? text;
				_cache[cacheKey] = text2;
				return text2;
			}
			return text;
		}
		catch (OperationCanceledException)
		{
			throw;
		}
		catch (Exception)
		{
			return text;
		}
	}

	private static bool HasUsableResponseStatus(JsonElement root)
	{
		if (!root.TryGetProperty("responseStatus", out var value))
		{
			return true;
		}
		int value2;
		int result;
		return value.ValueKind switch
		{
			JsonValueKind.Number => value.TryGetInt32(out value2) && value2 == 200, 
			JsonValueKind.String => int.TryParse(value.GetString(), out result) && result == 200, 
			_ => false, 
		};
	}

	public async Task<string> TranslateParagraphAsync(string paragraph, string langPair, CancellationToken ct = default(CancellationToken))
	{
		if (string.IsNullOrWhiteSpace(paragraph))
		{
			return paragraph;
		}
		List<string> list = SplitLongText(paragraph);
		if (list.Count == 1)
		{
			return await TranslateTextAsync(list[0], langPair, ct);
		}
		List<string> translatedChunks = new List<string>();
		foreach (string item in list)
		{
			ct.ThrowIfCancellationRequested();
			translatedChunks.Add(await TranslateTextAsync(item, langPair, ct));
			await Task.Delay(100, ct);
		}
		return string.Join("", translatedChunks);
	}

	public async Task<string> TranslateMarkdownAsync(string markdown, string targetCulture, Action<int, int, string>? onProgress = null, CancellationToken ct = default(CancellationToken))
	{
		if (string.IsNullOrEmpty(markdown))
		{
			return markdown;
		}
		string langPair = GetLangPair(targetCulture);
		List<(string Text, bool IsCode)> paragraphs = SplitMarkdownIntoParagraphs(markdown);
		int totalTranslatable = paragraphs.Count<(string, bool)>(((string Text, bool IsCode) p) => !p.IsCode && !string.IsNullOrWhiteSpace(p.Text));
		int completedCount = 0;
		List<string> translatedParts = new List<string>();
		for (int i = 0; i < paragraphs.Count; i++)
		{
			ct.ThrowIfCancellationRequested();
			(string Text, bool IsCode) tuple = paragraphs[i];
			var (text, _) = tuple;
			if (tuple.IsCode || string.IsNullOrWhiteSpace(text))
			{
				translatedParts.Add(text);
				continue;
			}
			translatedParts.Add(await TranslateParagraphAsync(text, langPair, ct));
			completedCount++;
			string arg = JoinParagraphs(translatedParts, paragraphs, i + 1);
			onProgress?.Invoke(completedCount, totalTranslatable, arg);
			if (i < paragraphs.Count - 1)
			{
				await Task.Delay(150, ct);
			}
		}
		return JoinParagraphs(translatedParts, paragraphs, paragraphs.Count);
	}

	private static string JoinParagraphs(List<string> translatedParts, List<(string Text, bool IsCode)> original, int upTo)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < Math.Min(upTo, translatedParts.Count); i++)
		{
			if (i > 0 && !original[i].IsCode && !original[i - 1].IsCode)
			{
				stringBuilder.Append("\n\n");
			}
			else if (i > 0 && !original[i].IsCode)
			{
				_ = original[i - 1].IsCode;
			}
			stringBuilder.Append(translatedParts[i]);
		}
		for (int j = translatedParts.Count; j < Math.Min(upTo, original.Count); j++)
		{
			if (j > 0)
			{
				stringBuilder.Append("\n\n");
			}
			stringBuilder.Append(original[j].Text);
		}
		return stringBuilder.ToString();
	}

	public void ClearCache()
	{
		_cache.Clear();
	}
}
