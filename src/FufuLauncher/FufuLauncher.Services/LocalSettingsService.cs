using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Messaging;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Data.Repositories;
using FufuLauncher.Helpers;
using FufuLauncher.Messages;

namespace FufuLauncher.Services;

public class LocalSettingsService : ILocalSettingsService
{
	private const string _defaultApplicationDataFolder = "FufuLauncher.Local/ApplicationData";

	private const string _defaultLocalSettingsDb = "LocalSettings.db";

	private static readonly TimeSpan LoadRetryBackoff = TimeSpan.FromSeconds(30.0);

	private readonly LocalSettingsRepository _repository;

	private readonly ConcurrentDictionary<string, string> _settings = new ConcurrentDictionary<string, string>();

	private readonly ConcurrentDictionary<string, byte> _missingDuringLoad = new ConcurrentDictionary<string, byte>();

	private readonly ConcurrentDictionary<string, byte> _removedDuringLoad = new ConcurrentDictionary<string, byte>();

	private readonly object _stateLock = new object();

	private readonly SemaphoreSlim _writeGate = new SemaphoreSlim(1, 1);

	private readonly SemaphoreSlim _fullLoadGate = new SemaphoreSlim(1, 1);

	private bool _fullLoadCompleted;

	private Task? _backgroundLoadTask;

	private DateTime? _lastLoadFailureUtc;

	private bool _dirErrorNotified;

	public const string BackgroundServerKey = "BackgroundServer";

	public const string IsBackgroundEnabledKey = "IsBackgroundEnabled";

	public const string IsStartupEnabledKey = "IsStartupEnabled";

	public const string LastAnnouncedVersionKey = "LastAnnouncedVersion";

	public const string LastAnnouncedPreviewVersionKey = "LastAnnouncedPreviewVersion";

	public const string HasShownSecurityWarningKey = "HasShownSecurityWarning";

	public const string IsTelemetryEnabledKey = "IsTelemetryEnabled";

	public const string IsTelemetryOptInConfirmedKey = "IsTelemetryOptInConfirmed";

	public const string HasDismissedFpsWarningKey = "HasDismissedFpsWarning";

	public const string AnnouncementViewModeKey = "AnnouncementViewMode";

	public const string AnnouncementRegionKey = "AnnouncementRegion";

	private readonly JsonSerializerOptions _jsonOptions;

	public LocalSettingsService(LocalSettingsRepository repository)
	{
		_repository = repository;
		_jsonOptions = new JsonSerializerOptions
		{
			WriteIndented = true,
			Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
		};
	}

	public void StartBackgroundLoad()
	{
		lock (_stateLock)
		{
			if (_fullLoadCompleted)
			{
				return;
			}
			Task backgroundLoadTask = _backgroundLoadTask;
			if (backgroundLoadTask != null && !backgroundLoadTask.IsCompleted)
			{
				return;
			}
			DateTime? lastLoadFailureUtc = _lastLoadFailureUtc;
			if (lastLoadFailureUtc.HasValue)
			{
				DateTime valueOrDefault = lastLoadFailureUtc.GetValueOrDefault();
				if (DateTime.UtcNow - valueOrDefault < LoadRetryBackoff)
				{
					return;
				}
			}
			_backgroundLoadTask = Task.Run((Func<Task?>)RunBackgroundLoadAsync);
		}
	}

	private async Task RunBackgroundLoadAsync()
	{
		_ = 1;
		try
		{
			await _fullLoadGate.WaitAsync();
			try
			{
				lock (_stateLock)
				{
					if (_fullLoadCompleted)
					{
						return;
					}
				}
				await LoadAllCoreAsync();
			}
			finally
			{
				_fullLoadGate.Release();
			}
		}
		catch (Exception)
		{
		}
		finally
		{
			lock (_stateLock)
			{
				if (!_fullLoadCompleted)
				{
					_backgroundLoadTask = null;
					_lastLoadFailureUtc = DateTime.UtcNow;
				}
			}
		}
	}

	private async Task LoadAllCoreAsync()
	{
		try
		{
			string directoryName = Path.GetDirectoryName(AppPaths.LocalSettingsDb);
			if (!string.IsNullOrEmpty(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
		}
		catch (Exception ex)
		{
			if (!_dirErrorNotified)
			{
				_dirErrorNotified = true;
				WeakReferenceMessenger.Default.Send(new NotificationMessage("Settings_DirCreateFailed".GetLocalized(), string.Format("Settings_DirCreateFailedMsg".GetLocalized(), ex.Message), NotificationType.Error, 4000));
			}
			return;
		}
		var (flag, dictionary) = await _repository.TryGetAllSettingsAsync();
		if (!flag)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		lock (_stateLock)
		{
			foreach (var (key, text3) in dictionary)
			{
				string value;
				if (_removedDuringLoad.ContainsKey(key))
				{
					num3++;
				}
				else if (_settings.TryGetValue(key, out value))
				{
					if (!string.Equals(value, text3, StringComparison.Ordinal))
					{
						num2++;
					}
				}
				else if (_settings.TryAdd(key, text3))
				{
					num++;
				}
			}
			_missingDuringLoad.Clear();
			_removedDuringLoad.Clear();
			_fullLoadCompleted = true;
			_lastLoadFailureUtc = null;
		}
	}

	public async Task<bool> InvalidateAndReloadAsync()
	{
		await _fullLoadGate.WaitAsync();
		try
		{
			await _writeGate.WaitAsync();
			try
			{
				var (flag, dictionary) = await _repository.TryGetAllSettingsAsync();
				if (!flag)
				{
					return false;
				}
				lock (_stateLock)
				{
					_settings.Clear();
					foreach (var (key, value) in dictionary)
					{
						_settings[key] = value;
					}
					_missingDuringLoad.Clear();
					_removedDuringLoad.Clear();
					_fullLoadCompleted = true;
					_lastLoadFailureUtc = null;
				}
				return true;
			}
			finally
			{
				_writeGate.Release();
			}
		}
		finally
		{
			_fullLoadGate.Release();
		}
	}

	public async Task<object?> ReadSettingAsync(string key)
	{
		StartBackgroundLoad();
		bool flag;
		string value;
		bool flag2;
		lock (_stateLock)
		{
			flag = _settings.TryGetValue(key, out value);
			flag2 = !flag && IsKnownAbsentLocked(key);
		}
		if (flag)
		{
			return Deserialize(value);
		}
		if (flag2)
		{
			return null;
		}
		long readStarted = Environment.TickCount64;
		var (flag3, flag4, text) = await _repository.TryGetSettingAsync(key);
		_ = Environment.TickCount64 - readStarted;
		_ = 150;
		lock (_stateLock)
		{
			if (_settings.TryGetValue(key, out string value2))
			{
				return Deserialize(value2);
			}
			if (_removedDuringLoad.ContainsKey(key) || _fullLoadCompleted)
			{
				return null;
			}
			if (flag3 && flag4)
			{
				_settings[key] = text;
				return Deserialize(text);
			}
			if (flag3)
			{
				_missingDuringLoad.TryAdd(key, 0);
			}
			return null;
		}
	}

	private bool IsKnownAbsentLocked(string key)
	{
		if (!_fullLoadCompleted && !_removedDuringLoad.ContainsKey(key))
		{
			return _missingDuringLoad.ContainsKey(key);
		}
		return true;
	}

	private object? Deserialize(string storedValue)
	{
		try
		{
			object obj = JsonSerializer.Deserialize<object>(storedValue, _jsonOptions);
			if (obj is JsonElement jsonElement)
			{
				return jsonElement.ValueKind switch
				{
					JsonValueKind.String => jsonElement.GetString(), 
					JsonValueKind.Number => jsonElement.GetDouble(), 
					JsonValueKind.True => true, 
					JsonValueKind.False => false, 
					JsonValueKind.Array => jsonElement.EnumerateArray().ToArray(), 
					JsonValueKind.Object => jsonElement, 
					_ => storedValue, 
				};
			}
			return obj;
		}
		catch (JsonException)
		{
			return storedValue;
		}
	}

	public async Task SaveSettingAsync<T>(string key, T value)
	{
		await TrySaveSettingAsync(key, value);
	}

	public async Task<bool> TrySaveSettingAsync<T>(string key, T value)
	{
		StartBackgroundLoad();
		string json = JsonSerializer.Serialize(value, _jsonOptions);
		await _writeGate.WaitAsync();
		try
		{
			long writeStarted = Environment.TickCount64;
			await _repository.UpsertSettingAsync(key, json);
			_ = Environment.TickCount64 - writeStarted;
			_ = 150;
			lock (_stateLock)
			{
				_settings[key] = json;
				_missingDuringLoad.TryRemove(key, out var value2);
				_removedDuringLoad.TryRemove(key, out value2);
			}
			return true;
		}
		catch (Exception ex)
		{
			WeakReferenceMessenger.Default.Send(new NotificationMessage("Settings_ConfigSaveFailed".GetLocalized(), string.Format("Settings_ConfigSaveFailedMsg".GetLocalized(), ex.Message) + Environment.NewLine + string.Format("Settings_ConfigSaveFailedPathHint".GetLocalized(), AppPaths.LocalSettingsDb), NotificationType.Error));
			return false;
		}
		finally
		{
			_writeGate.Release();
		}
	}

	public async Task RemoveSettingAsync(string key)
	{
		StartBackgroundLoad();
		await _writeGate.WaitAsync();
		try
		{
			if (!(await _repository.DeleteSettingAsync(key)))
			{
				return;
			}
			lock (_stateLock)
			{
				_settings.TryRemove(key, out string _);
				if (!_fullLoadCompleted)
				{
					_removedDuringLoad.TryAdd(key, 0);
					_missingDuringLoad.TryAdd(key, 0);
				}
			}
		}
		finally
		{
			_writeGate.Release();
		}
	}
}
