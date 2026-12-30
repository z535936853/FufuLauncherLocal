using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Contracts.Services;

namespace FufuLauncher.Services;

public sealed class PluginConfigPinStore(ILocalSettingsService settings)
{
	private static readonly SemaphoreSlim AccessGate = new SemaphoreSlim(1, 1);

	public async Task<HashSet<string>> ReadAsync(string configPath, CancellationToken cancellationToken = default(CancellationToken))
	{
		await AccessGate.WaitAsync(cancellationToken);
		try
		{
			HashSet<string> result = await ReadSectionsAsync(GetStorageKey(configPath));
			cancellationToken.ThrowIfCancellationRequested();
			return result;
		}
		finally
		{
			AccessGate.Release();
		}
	}

	public async Task<bool> SetPinnedAsync(string configPath, string section, bool pinned)
	{
		await AccessGate.WaitAsync();
		try
		{
			string key = GetStorageKey(configPath);
			HashSet<string> hashSet = await ReadSectionsAsync(key);
			if (pinned)
			{
				hashSet.Add(section);
			}
			else
			{
				hashSet.Remove(section);
			}
			return await settings.TrySaveSettingAsync(key, JsonSerializer.Serialize(hashSet.OrderBy<string, string>((string value) => value, StringComparer.OrdinalIgnoreCase)));
		}
		finally
		{
			AccessGate.Release();
		}
	}

	private async Task<HashSet<string>> ReadSectionsAsync(string key)
	{
		object obj = await settings.ReadSettingAsync(key);
		return new HashSet<string>(((IEnumerable<string>)(((obj == null) ? ((object)Array.Empty<string>()) : ((object)JsonSerializer.Deserialize<string[]>(obj.ToString()))) ?? Array.Empty<string>())).Where((string value) => !string.IsNullOrWhiteSpace(value)), StringComparer.OrdinalIgnoreCase);
	}

	private static string GetStorageKey(string configPath)
	{
		string s = Path.GetFullPath(configPath).ToUpperInvariant();
		return "PluginConfigPinnedItems:" + Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(s)));
	}
}
