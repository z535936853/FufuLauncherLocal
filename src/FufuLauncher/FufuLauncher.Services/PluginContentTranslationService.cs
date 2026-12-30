using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using Microsoft.UI.Dispatching;

namespace FufuLauncher.Services;

public sealed class PluginContentTranslationService
{
	public const string SettingKey = "EnablePluginContentTranslation";

	private const int MaxSingleRequestLength = 480;

	private const int MaxCacheEntries = 5000;

	private const string CacheKeyVersion = "v1";

	private const string CacheFileName = "PluginContentTranslations.json";

	private static readonly Lazy<PluginContentTranslationService> _instance = new Lazy<PluginContentTranslationService>(() => new PluginContentTranslationService());

	private static readonly TimeSpan RequestTimeout = TimeSpan.FromSeconds(20.0);

	private static readonly TimeSpan MinRequestInterval = TimeSpan.FromMilliseconds(120.0);

	private readonly ConcurrentDictionary<string, string> _cache = new ConcurrentDictionary<string, string>(StringComparer.Ordinal);

	private readonly SemaphoreSlim _requestGate = new SemaphoreSlim(1, 1);

	private readonly object _stateLock = new object();

	private readonly object _cacheLock = new object();

	private bool _enabled = true;

	private bool _initialized;

	private bool _cacheLoaded;

	private long _lastRequestTimestamp;

	private static string CacheFilePath => Path.Combine(AppPaths.CacheDir, "PluginContentTranslations.json");

	public static PluginContentTranslationService Instance => _instance.Value;

	public bool IsEnabled
	{
		get
		{
			lock (_stateLock)
			{
				return _enabled;
			}
		}
	}

	public bool ShouldTranslate
	{
		get
		{
			if (IsEnabled)
			{
				return TranslationService.IsSupportedTargetCulture(ResourceExtensions.CurrentCulture);
			}
			return false;
		}
	}

	public event EventHandler? EnabledChanged;

	private PluginContentTranslationService()
	{
	}

	public async Task InitializeAsync()
	{
		if (!_initialized)
		{
			bool enabled = true;
			try
			{
				object obj = await App.GetService<ILocalSettingsService>().ReadSettingAsync("EnablePluginContentTranslation");
				enabled = obj == null || Convert.ToBoolean(obj);
			}
			catch (Exception)
			{
			}
			lock (_stateLock)
			{
				_enabled = enabled;
				_initialized = true;
			}
			EnsureCacheLoaded();
		}
	}

	public async Task SetEnabledAsync(bool enabled)
	{
		bool changed;
		lock (_stateLock)
		{
			changed = !_initialized || _enabled != enabled;
			_enabled = enabled;
			_initialized = true;
		}
		try
		{
			await App.GetService<ILocalSettingsService>().SaveSettingAsync("EnablePluginContentTranslation", enabled);
		}
		catch (Exception)
		{
		}
		if (changed)
		{
			this.EnabledChanged?.Invoke(this, EventArgs.Empty);
		}
	}

	public bool TryGetCachedTranslation(string? text, out string translated)
	{
		translated = text?.Trim() ?? string.Empty;
		if (translated.Length == 0 || !ShouldTranslate || !ContainsChinese(translated))
		{
			return false;
		}
		EnsureCacheLoaded();
		string culture = ResourceExtensions.CurrentCulture ?? string.Empty;
		if (!_cache.TryGetValue(BuildCacheKey(culture, translated), out string value))
		{
			return false;
		}
		translated = value;
		return true;
	}

	public async Task<string> TranslateAsync(string? text, string? fallback = null, CancellationToken ct = default(CancellationToken))
	{
		string text2 = text?.Trim() ?? string.Empty;
		string resolvedFallback = (string.IsNullOrWhiteSpace(fallback) ? text2 : fallback.Trim());
		if (text2.Length == 0)
		{
			return resolvedFallback;
		}
		if (!ShouldTranslate || !ContainsChinese(text2))
		{
			return resolvedFallback;
		}
		EnsureCacheLoaded();
		string culture = ResourceExtensions.CurrentCulture ?? string.Empty;
		string cacheKey = BuildCacheKey(culture, text2);
		if (_cache.TryGetValue(cacheKey, out string value))
		{
			return value;
		}
		string text3 = await TranslateCoreAsync(text2, culture, ct);
		if (text3 == null)
		{
			return resolvedFallback;
		}
		if (_cache.Count < 5000 && _cache.TryAdd(cacheKey, text3))
		{
			PersistCache();
		}
		return text3;
	}

	private static string BuildCacheKey(string culture, string source)
	{
		return $"{"v1"}|{culture}|{source}";
	}

	public static void RunOnUiThread(Action action)
	{
		DispatcherQueue dispatcherQueue = App.MainWindow?.DispatcherQueue;
		if (dispatcherQueue == null || dispatcherQueue.HasThreadAccess)
		{
			action();
			return;
		}
		dispatcherQueue.TryEnqueue(delegate
		{
			action();
		});
	}

	private void LoadPersistedCacheLocked()
	{
		try
		{
			string cacheFilePath = CacheFilePath;
			if (string.IsNullOrEmpty(cacheFilePath) || !File.Exists(cacheFilePath))
			{
				return;
			}
			Dictionary<string, string> dictionary = JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(cacheFilePath));
			if (dictionary == null)
			{
				return;
			}
			foreach (KeyValuePair<string, string> item in dictionary)
			{
				if (!string.IsNullOrWhiteSpace(item.Key) && !string.IsNullOrWhiteSpace(item.Value))
				{
					_cache.TryAdd(item.Key, item.Value);
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private void EnsureCacheLoaded()
	{
		lock (_cacheLock)
		{
			if (!_cacheLoaded)
			{
				_cacheLoaded = true;
				LoadPersistedCacheLocked();
			}
		}
	}

	private void PersistCache()
	{
		string cacheFilePath = CacheFilePath;
		if (string.IsNullOrEmpty(cacheFilePath) || _cache.IsEmpty)
		{
			return;
		}
		try
		{
			lock (_cacheLock)
			{
				Dictionary<string, string> value = new Dictionary<string, string>(_cache, StringComparer.Ordinal);
				string directoryName = Path.GetDirectoryName(cacheFilePath);
				if (!string.IsNullOrEmpty(directoryName))
				{
					Directory.CreateDirectory(directoryName);
				}
				string text = $"{cacheFilePath}.{Guid.NewGuid():N}.tmp";
				try
				{
					File.WriteAllText(text, JsonSerializer.Serialize(value));
					File.Move(text, cacheFilePath, overwrite: true);
				}
				finally
				{
					try
					{
						if (File.Exists(text))
						{
							File.Delete(text);
						}
					}
					catch
					{
					}
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private async Task<string?> TranslateCoreAsync(string text, string culture, CancellationToken ct)
	{
		using CancellationTokenSource timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
		timeout.CancelAfter(RequestTimeout);
		try
		{
			await _requestGate.WaitAsync(timeout.Token);
		}
		catch (OperationCanceledException)
		{
			return null;
		}
		try
		{
			await WaitForRequestSlotAsync(timeout.Token);
			string langPair = TranslationService.GetLangPair(culture);
			string text2 = ((text.Length <= 480) ? (await TranslationService.Instance.TranslateTextAsync(text, langPair, timeout.Token)) : (await TranslationService.Instance.TranslateParagraphAsync(text, langPair, timeout.Token)));
			string text3 = text2;
			text3 = WebUtility.HtmlDecode(text3 ?? string.Empty).Trim();
			if (text3.Length == 0 || string.Equals(text3, text, StringComparison.Ordinal))
			{
				return null;
			}
			return text3;
		}
		catch (OperationCanceledException)
		{
			return null;
		}
		catch (Exception)
		{
			return null;
		}
		finally
		{
			_requestGate.Release();
		}
	}

	private async Task WaitForRequestSlotAsync(CancellationToken ct)
	{
		long num = Interlocked.Read(in _lastRequestTimestamp);
		if (num != 0L)
		{
			TimeSpan elapsedTime = Stopwatch.GetElapsedTime(num);
			if (elapsedTime < MinRequestInterval)
			{
				await Task.Delay(MinRequestInterval - elapsedTime, ct);
			}
		}
		Interlocked.Exchange(ref _lastRequestTimestamp, Stopwatch.GetTimestamp());
	}

	private static bool ContainsChinese(string text)
	{
		ReadOnlySpan<char> readOnlySpan = text.AsSpan();
		for (int num = 0; num < readOnlySpan.Length; num++)
		{
			char c = readOnlySpan[num];
			if (c >= '一')
			{
				if (c >= '豈')
				{
					if (c <= '\ufaff')
					{
						goto IL_0049;
					}
				}
				else if (c <= '鿿')
				{
					goto IL_0049;
				}
			}
			else if (c >= '㐀' && c <= '䶿')
			{
				goto IL_0049;
			}
			bool flag = false;
			goto IL_004f;
			IL_0049:
			flag = true;
			goto IL_004f;
			IL_004f:
			if (flag)
			{
				return true;
			}
		}
		return false;
	}
}
