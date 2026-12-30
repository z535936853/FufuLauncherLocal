using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Contracts.Services;

namespace FufuLauncher.Services;

public sealed class PluginProvenanceStore
{
	public const string SettingKey = "PluginProvenanceRecords";

	public const string SourcePluginStore = "plugin_store";

	public const string SourceLauncherImport = "launcher_import";

	public const string SourceExternalCopy = "external_copy";

	private readonly ILocalSettingsService _settings;

	private readonly SemaphoreSlim _gate = new SemaphoreSlim(1, 1);

	private volatile Dictionary<string, PluginProvenanceRecord> _records = new Dictionary<string, PluginProvenanceRecord>(StringComparer.OrdinalIgnoreCase);

	private bool _initialized;

	public PluginProvenanceStore(ILocalSettingsService settings)
	{
		_settings = settings;
	}

	public async Task InitializeAsync()
	{
		if (_initialized)
		{
			return;
		}
		await _gate.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			if (!_initialized)
			{
				_records = await LoadAsync().ConfigureAwait(continueOnCapturedContext: false);
				_initialized = true;
			}
		}
		finally
		{
			_gate.Release();
		}
	}

	public bool TryGet(string? folderName, out PluginProvenanceRecord entry)
	{
		entry = null;
		if (string.IsNullOrWhiteSpace(folderName))
		{
			return false;
		}
		if (_records.TryGetValue(folderName, out PluginProvenanceRecord value) && value != null)
		{
			entry = value;
			return true;
		}
		return false;
	}

	public async Task RecordAsync(string? folderName, string source, string? dllPath, string? version)
	{
		if (string.IsNullOrWhiteSpace(folderName) || string.IsNullOrWhiteSpace(source))
		{
			return;
		}
		await InitializeAsync().ConfigureAwait(continueOnCapturedContext: false);
		string sha256 = string.Empty;
		if (!string.IsNullOrWhiteSpace(dllPath))
		{
			string target = dllPath;
			sha256 = await Task.Run(() => ComputeSha256(target)).ConfigureAwait(continueOnCapturedContext: false);
		}
		await _gate.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			Dictionary<string, PluginProvenanceRecord> updated = new Dictionary<string, PluginProvenanceRecord>(_records, StringComparer.OrdinalIgnoreCase) { [folderName] = new PluginProvenanceRecord(source, sha256, version ?? string.Empty, DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()) };
			await SaveAsync(updated).ConfigureAwait(continueOnCapturedContext: false);
			_records = updated;
		}
		finally
		{
			_gate.Release();
		}
	}

	private static string ComputeSha256(string filePath)
	{
		try
		{
			using FileStream stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
			return PluginVerifier.ComputeSha256(stream);
		}
		catch (Exception)
		{
			return string.Empty;
		}
	}

	private async Task<Dictionary<string, PluginProvenanceRecord>> LoadAsync()
	{
		Dictionary<string, PluginProvenanceRecord> records = new Dictionary<string, PluginProvenanceRecord>(StringComparer.OrdinalIgnoreCase);
		try
		{
			if (!(await _settings.ReadSettingAsync("PluginProvenanceRecords").ConfigureAwait(continueOnCapturedContext: false) is string text) || string.IsNullOrWhiteSpace(text))
			{
				return records;
			}
			Dictionary<string, PluginProvenanceRecord> dictionary = JsonSerializer.Deserialize<Dictionary<string, PluginProvenanceRecord>>(text);
			if (dictionary == null)
			{
				return records;
			}
			foreach (KeyValuePair<string, PluginProvenanceRecord> item in dictionary)
			{
				if (!string.IsNullOrWhiteSpace(item.Key) && item.Value != null)
				{
					records[item.Key] = item.Value;
				}
			}
		}
		catch (Exception)
		{
		}
		return records;
	}

	private async Task SaveAsync(Dictionary<string, PluginProvenanceRecord> records)
	{
		try
		{
			string value = JsonSerializer.Serialize(records);
			await _settings.SaveSettingAsync("PluginProvenanceRecords", value).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception)
		{
		}
	}
}
