using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using FufuLauncher.Models;
using FufuLauncher.Services.MiHoYo;
using FufuLauncher.Services.Security;
using MihoyoBBS;

namespace FufuLauncher.Services;

public class AccountManager
{
	private sealed record CookieReadResult(Dictionary<string, string> Cookies, bool NeedsRewrite);

	private static readonly JsonSerializerOptions CookieJsonOptions = new JsonSerializerOptions
	{
		WriteIndented = true,
		Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
	};

	private readonly SemaphoreSlim _lock = new SemaphoreSlim(1, 1);

	private const int CookieFileVersion = 2;

	private readonly ConcurrentDictionary<string, List<GameRoleInfo>> _sessionGameRoles = new ConcurrentDictionary<string, List<GameRoleInfo>>();

	private AccountList _accountList;

	private string? _activeAccountId;

	private AccountStorageWarning? _storageWarning;

	private static readonly EnumerationOptions CookieScanOptions = new EnumerationOptions
	{
		RecurseSubdirectories = true,
		IgnoreInaccessible = true,
		AttributesToSkip = (FileAttributes.Hidden | FileAttributes.System | FileAttributes.ReparsePoint)
	};

	private string DataDir => AppPaths.DataDir;

	private string CookiesDir => Path.Combine(DataDir, "cookies");

	private string AccountsFilePath => Path.Combine(DataDir, "accounts.json");

	public string? ActiveAccountId => _activeAccountId;

	public AccountStorageWarning? StorageWarning => _storageWarning;

	public async Task<AccountEntry> AddAccountAsync(Dictionary<string, string> cookies, string serverType, string nickname = "")
	{
		await _lock.WaitAsync();
		try
		{
			string stuid = AccountCookieIdentity.GetUid(cookies) ?? throw new ArgumentException("Account_CannotExtractId".GetLocalized());
			string id = serverType + "_" + stuid;
			AccountEntry existingEntry = _accountList.Accounts.FirstOrDefault((AccountEntry a) => a.Id == id);
			if (existingEntry != null)
			{
				string path = ResolveCookiePath(existingEntry.CookieFilePath);
				await WriteCookieFileAsync(path, cookies);
				existingEntry.LastLoginTime = DateTime.Now;
				existingEntry.CookieVersion = 2;
				existingEntry.UpdatedAt = DateTime.Now;
				if (!string.IsNullOrWhiteSpace(nickname))
				{
					existingEntry.Nickname = nickname;
				}
				await SaveAccountListAsync();
				return existingEntry;
			}
			string cookieFileName = id + ".json";
			string path2 = ResolveCookiePath(cookieFileName);
			await WriteCookieFileAsync(path2, cookies);
			AccountEntry entry = new AccountEntry
			{
				Id = id,
				Stuid = stuid,
				Nickname = nickname,
				ServerType = serverType,
				CookieFilePath = cookieFileName,
				LastLoginTime = DateTime.Now,
				CookieVersion = 2,
				UpdatedAt = DateTime.Now
			};
			_accountList.Accounts.Add(entry);
			await SaveAccountListAsync();
			return entry;
		}
		finally
		{
			_lock.Release();
		}
	}

	public async Task DeleteAccountAsync(string accountId)
	{
		await _lock.WaitAsync();
		try
		{
			AccountEntry accountEntry = _accountList.Accounts.FirstOrDefault((AccountEntry a) => a.Id == accountId);
			if (accountEntry != null)
			{
				string text;
				try
				{
					text = ResolveCookiePath(accountEntry.CookieFilePath);
				}
				catch (Exception)
				{
					text = string.Empty;
				}
				if (!string.IsNullOrEmpty(text) && File.Exists(text))
				{
					File.Delete(text);
				}
				_accountList.Accounts.Remove(accountEntry);
				_sessionGameRoles.TryRemove(accountId, out List<GameRoleInfo> _);
				await SaveAccountListAsync();
				if (_activeAccountId == accountId)
				{
					await SetActiveAccountIdAsync(_accountList.Accounts.FirstOrDefault()?.Id);
				}
				TryDeleteCookieKeyIfUnused();
			}
		}
		finally
		{
			_lock.Release();
		}
	}

	public async Task SwitchAccountAsync(string accountId)
	{
		if (!_accountList.Accounts.All((AccountEntry a) => a.Id != accountId))
		{
			await SetActiveAccountIdAsync(accountId);
			AccountEntry activeAccountEntry = GetActiveAccountEntry();
			if (activeAccountEntry != null)
			{
				activeAccountEntry.LastLoginTime = DateTime.Now;
				await SaveAccountListAsync();
			}
		}
	}

	public async Task UpdateAccountMetaAsync(string accountId, string nickname, string avatarUrl, string gameUid = "", string? avatarPendantUrl = null)
	{
		await _lock.WaitAsync();
		try
		{
			AccountEntry accountEntry = _accountList.Accounts.FirstOrDefault((AccountEntry a) => a.Id == accountId);
			if (accountEntry != null)
			{
				accountEntry.Nickname = nickname;
				accountEntry.AvatarUrl = avatarUrl;
				accountEntry.AvatarPendantUrl = avatarPendantUrl;
				if (!string.IsNullOrEmpty(gameUid))
				{
					accountEntry.GameUid = gameUid;
				}
				await SaveAccountListAsync();
			}
		}
		finally
		{
			_lock.Release();
		}
	}

	public async Task UpdateAvatarPendantAsync(string accountId, string? avatarPendantUrl)
	{
		await _lock.WaitAsync();
		try
		{
			AccountEntry accountEntry = _accountList.Accounts.FirstOrDefault((AccountEntry a) => a.Id == accountId);
			if (accountEntry != null)
			{
				accountEntry.AvatarPendantUrl = avatarPendantUrl;
				await SaveAccountListAsync();
			}
		}
		finally
		{
			_lock.Release();
		}
	}

	private async Task WriteCookieFileAsync(string path, Dictionary<string, string> cookies)
	{
		byte[] array = JsonSerializer.SerializeToUtf8Bytes(new AccountCookieFile(cookies), CookieJsonOptions);
		byte[] encrypted;
		try
		{
			encrypted = CookieVault.Encrypt(DataDir, Path.GetFileName(path), array);
		}
		finally
		{
			CryptographicOperations.ZeroMemory(array);
		}
		try
		{
			await WriteBytesAtomicAsync(path, encrypted);
		}
		finally
		{
			CryptographicOperations.ZeroMemory(encrypted);
		}
	}

	private static async Task WriteBytesAtomicAsync(string path, byte[] bytes)
	{
		string? directoryName = Path.GetDirectoryName(path);
		if (string.IsNullOrEmpty(directoryName))
		{
			throw new InvalidOperationException("Account_CookiePathInvalid".GetLocalized());
		}
		Directory.CreateDirectory(directoryName);
		string temporaryPath = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
		try
		{
			await using (FileStream stream = new FileStream(temporaryPath, FileMode.CreateNew, FileAccess.Write, FileShare.None, 4096, FileOptions.WriteThrough | FileOptions.Asynchronous))
			{
				await stream.WriteAsync(bytes);
				await stream.FlushAsync();
			}
			File.Move(temporaryPath, path, overwrite: true);
		}
		finally
		{
			try
			{
				if (File.Exists(temporaryPath))
				{
					File.Delete(temporaryPath);
				}
			}
			catch
			{
			}
		}
	}

	private async Task<CookieReadResult?> ReadCookieFileAsync(string path)
	{
		byte[] array;
		try
		{
			array = await File.ReadAllBytesAsync(path);
		}
		catch (Exception)
		{
			return null;
		}
		try
		{
			if (CookieVault.IsEncryptedFile(array))
			{
				byte[] array2 = CookieVault.Decrypt(DataDir, Path.GetFileName(path), array);
				try
				{
					return new CookieReadResult((JsonSerializer.Deserialize<AccountCookieFile>(array2, CookieJsonOptions) ?? throw new JsonException("Account_CookieContentInvalid".GetLocalized())).Cookies ?? new Dictionary<string, string>(), CookieVault.IsLegacyJsonEnvelope(array) || CookieVault.IsLegacyBinaryEnvelope(array));
				}
				finally
				{
					CryptographicOperations.ZeroMemory(array2);
				}
			}
			Dictionary<string, string> dictionary = ParseLegacyCookieJson(array);
			if (dictionary == null)
			{
				RemoveUnreadableCookieFile(path);
				return null;
			}
			return new CookieReadResult(dictionary, NeedsRewrite: true);
		}
		catch (Exception ex2) when (((ex2 is JsonException || ex2 is CookieVaultException || ex2 is CryptographicException || ex2 is NotSupportedException) ? 1 : 0) != 0)
		{
			RemoveUnreadableCookieFile(path);
			return null;
		}
	}

	private static void RemoveUnreadableCookieFile(string path)
	{
		try
		{
			if (File.Exists(path))
			{
				File.Delete(path);
			}
		}
		catch (Exception)
		{
		}
	}

	private static Dictionary<string, string>? ParseLegacyCookieJson(byte[] bytes)
	{
		try
		{
			ReadOnlyMemory<byte> utf8Json = bytes;
			if (bytes.Length >= 3 && bytes[0] == 239 && bytes[1] == 187 && bytes[2] == 191)
			{
				utf8Json = utf8Json.Slice(3);
			}
			using JsonDocument jsonDocument = JsonDocument.Parse(utf8Json);
			JsonElement rootElement = jsonDocument.RootElement;
			if (rootElement.ValueKind != JsonValueKind.Object)
			{
				return JsonSerializer.Deserialize<Dictionary<string, string>>(utf8Json.Span);
			}
			if (TryGetPropertyIgnoreCase(rootElement, "format", out var value) && value.ValueKind == JsonValueKind.String && string.Equals(value.GetString(), "FufuLauncher.CookieVault", StringComparison.Ordinal))
			{
				return null;
			}
			if (TryGetPropertyIgnoreCase(rootElement, "cookies", out var value2) && value2.ValueKind == JsonValueKind.Object)
			{
				return ReadStringDictionary(value2);
			}
			if (TryGetPropertyIgnoreCase(rootElement, "values", out var value3) && value3.ValueKind == JsonValueKind.Object)
			{
				return ReadStringDictionary(value3);
			}
			return JsonSerializer.Deserialize<Dictionary<string, string>>(utf8Json.Span);
		}
		catch (JsonException)
		{
			return null;
		}
	}

	public async Task<Dictionary<string, string>> LoadCookiesAsync(string accountId)
	{
		AccountEntry entry = _accountList.Accounts.FirstOrDefault((AccountEntry a) => a.Id == accountId);
		if (entry == null)
		{
			return null;
		}
		string path;
		try
		{
			path = ResolveCookiePath(entry.CookieFilePath);
		}
		catch (Exception)
		{
			return null;
		}
		if (!File.Exists(path))
		{
			return null;
		}
		CookieReadResult cookieReadResult = await ReadCookieFileAsync(path);
		if (cookieReadResult == null)
		{
			if (!File.Exists(path) && entry.CookieVersion != 0)
			{
				entry.CookieVersion = 0;
				entry.UpdatedAt = DateTime.Now;
			}
			return null;
		}
		if (!cookieReadResult.NeedsRewrite)
		{
			return cookieReadResult.Cookies;
		}
		await _lock.WaitAsync();
		try
		{
			CookieReadResult current = await ReadCookieFileAsync(path);
			if (current == null)
			{
				if (!File.Exists(path) && entry.CookieVersion != 0)
				{
					entry.CookieVersion = 0;
					entry.UpdatedAt = DateTime.Now;
				}
				return null;
			}
			if (!current.NeedsRewrite)
			{
				return current.Cookies;
			}
			try
			{
				await WriteCookieFileAsync(path, current.Cookies);
				entry.CookieVersion = 2;
				entry.UpdatedAt = DateTime.Now;
				return current.Cookies;
			}
			catch (Exception)
			{
				return null;
			}
		}
		finally
		{
			_lock.Release();
		}
	}

	public async Task<bool> UpdateCookiesAsync(string accountId, IReadOnlyDictionary<string, string> expectedCookies, Dictionary<string, string> newCookies)
	{
		await _lock.WaitAsync();
		try
		{
			AccountEntry entry = _accountList.Accounts.FirstOrDefault((AccountEntry a) => a.Id == accountId);
			if (entry == null)
			{
				return false;
			}
			string cookiePath = ResolveCookiePath(entry.CookieFilePath);
			if (!File.Exists(cookiePath))
			{
				return false;
			}
			CookieReadResult current = await ReadCookieFileAsync(cookiePath);
			if (current == null || current.Cookies.Count != expectedCookies.Count || !expectedCookies.All<KeyValuePair<string, string>>((KeyValuePair<string, string> pair) => current.Cookies.TryGetValue(pair.Key, out string value) && value == pair.Value))
			{
				return false;
			}
			await WriteCookieFileAsync(cookiePath, newCookies);
			entry.CookieVersion = 2;
			entry.UpdatedAt = DateTime.Now;
			await SaveAccountListAsync();
			return true;
		}
		finally
		{
			_lock.Release();
		}
	}

	private void TryDeleteCookieKeyIfUnused()
	{
		try
		{
			if (!Directory.Exists(CookiesDir) || !Directory.EnumerateFiles(CookiesDir, "*.json", SearchOption.AllDirectories).Any())
			{
				CookieVault.DeleteKey(DataDir);
			}
		}
		catch (Exception)
		{
		}
	}

	public AccountManager()
	{
		try
		{
			Directory.CreateDirectory(CookiesDir);
		}
		catch (UnauthorizedAccessException)
		{
		}
		catch (IOException)
		{
		}
		_accountList = new AccountList();
	}

	public async Task InitializeAsync()
	{
		CookieVault.EnsureKeyProtectionUpgrade(DataDir);
		await LoadAccountListAsync();
		if (HasLegacyAccounts())
		{
			await MigrateLegacyAccountsAsync();
		}
	}

	private void ReportStorageWarning(string path, Exception ex)
	{
		if ((object)_storageWarning == null)
		{
			_storageWarning = new AccountStorageWarning(path, ex.Message);
		}
	}

	public AccountEntry GetActiveAccountEntry()
	{
		return _accountList.Accounts.FirstOrDefault((AccountEntry a) => a.Id == _activeAccountId);
	}

	public List<AccountEntry> GetAllAccounts()
	{
		return _accountList.Accounts;
	}

	public List<GameRoleInfo>? GetSessionGameRoles(string accountId)
	{
		if (!_sessionGameRoles.TryGetValue(accountId, out List<GameRoleInfo> value))
		{
			return null;
		}
		return value;
	}

	public void CacheSessionGameRoles(string accountId, IEnumerable<GameRoleInfo> roles)
	{
		_sessionGameRoles[accountId] = roles.ToList();
	}

	private async Task LoadAccountListAsync()
	{
		bool accountListLoaded = true;
		if (File.Exists(AccountsFilePath))
		{
			try
			{
				_accountList = JsonSerializer.Deserialize<AccountList>(await File.ReadAllTextAsync(AccountsFilePath)) ?? new AccountList();
			}
			catch (JsonException)
			{
				try
				{
					string destFileName = AccountsFilePath + $".corrupt.{DateTime.Now:yyyyMMddHHmmss}.bak";
					File.Copy(AccountsFilePath, destFileName, overwrite: true);
				}
				catch
				{
				}
				_accountList = new AccountList();
			}
			catch (Exception ex2) when (((ex2 is IOException || ex2 is UnauthorizedAccessException) ? 1 : 0) != 0)
			{
				accountListLoaded = false;
				ReportStorageWarning(AccountsFilePath, ex2);
				_accountList = new AccountList();
			}
		}
		else
		{
			_accountList = new AccountList();
		}
		if (_accountList.Accounts == null)
		{
			_accountList.Accounts = new List<AccountEntry>();
		}
		List<AccountEntry> normalizedAccounts = (from a in _accountList.Accounts
			where !string.IsNullOrWhiteSpace(a?.Id)
			group a by a.Id into g
			select g.Last()).ToList();
		bool metadataChanged = false;
		foreach (AccountEntry account in normalizedAccounts)
		{
			if (await EnsureCookieFileEncryptedAsync(account))
			{
				metadataChanged = true;
			}
			if (account.UpdatedAt == default(DateTime))
			{
				account.UpdatedAt = ((account.LastLoginTime == default(DateTime)) ? DateTime.Now : account.LastLoginTime);
				metadataChanged = true;
			}
		}
		await EncryptOrphanCookieFilesAsync();
		bool flag = normalizedAccounts.Count != _accountList.Accounts.Count || metadataChanged;
		_accountList.Accounts = normalizedAccounts;
		if (accountListLoaded && flag)
		{
			try
			{
				await SaveAccountListAsync();
			}
			catch (Exception ex3) when (((ex3 is IOException || ex3 is UnauthorizedAccessException) ? 1 : 0) != 0)
			{
				ReportStorageWarning(AccountsFilePath, ex3);
			}
		}
		ILocalSettingsService service = App.GetService<ILocalSettingsService>();
		try
		{
			string text = (await service.ReadSettingAsync("ActiveAccountId")) as string;
			_activeAccountId = text ?? _accountList.Accounts.FirstOrDefault()?.Id;
		}
		catch
		{
			_activeAccountId = _accountList.Accounts.FirstOrDefault()?.Id;
		}
	}

	public async Task SetActiveAccountIdAsync(string? accountId)
	{
		_sessionGameRoles.Clear();
		_activeAccountId = accountId;
		ILocalSettingsService service = App.GetService<ILocalSettingsService>();
		if (service != null)
		{
			await service.SaveSettingAsync("ActiveAccountId", accountId ?? string.Empty);
		}
	}

	public async Task LogoutAsync()
	{
		await SetActiveAccountIdAsync(null);
	}

	private async Task SaveAccountListAsync()
	{
		string contents = JsonSerializer.Serialize(_accountList, new JsonSerializerOptions
		{
			WriteIndented = true
		});
		await File.WriteAllTextAsync(AccountsFilePath, contents);
	}

	private static bool TryGetPropertyIgnoreCase(JsonElement obj, string propertyName, out JsonElement value)
	{
		foreach (JsonProperty item in obj.EnumerateObject())
		{
			if (string.Equals(item.Name, propertyName, StringComparison.OrdinalIgnoreCase))
			{
				value = item.Value;
				return true;
			}
		}
		value = default(JsonElement);
		return false;
	}

	private static Dictionary<string, string> ReadStringDictionary(JsonElement obj)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		foreach (JsonProperty item in obj.EnumerateObject())
		{
			if (item.Value.ValueKind == JsonValueKind.String)
			{
				dictionary[item.Name] = item.Value.GetString() ?? string.Empty;
			}
		}
		return dictionary;
	}

	private static Dictionary<string, string> ParseCookieString(string cookieString)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		if (string.IsNullOrWhiteSpace(cookieString))
		{
			return dictionary;
		}
		string[] array = cookieString.Split(';');
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i].Trim();
			if (string.IsNullOrEmpty(text))
			{
				continue;
			}
			int num = text.IndexOf('=');
			if (num > 0)
			{
				string text2 = text.Substring(0, num).Trim();
				string value = text.Substring(num + 1).Trim();
				if (!string.IsNullOrEmpty(text2))
				{
					dictionary[text2] = value;
				}
			}
		}
		return dictionary;
	}

	private static string DetermineServerTypeByFileName(string fileName)
	{
		if (!fileName.Contains(".lab", StringComparison.OrdinalIgnoreCase))
		{
			return "cn";
		}
		return "os";
	}

	private string ResolveCookiePath(string cookieFilePath)
	{
		if (string.IsNullOrWhiteSpace(cookieFilePath))
		{
			throw new InvalidOperationException("Account_CookieFilenameEmpty".GetLocalized());
		}
		string fullPath = Path.GetFullPath(CookiesDir);
		string fullPath2 = Path.GetFullPath(Path.Combine(fullPath, cookieFilePath));
		string value = (fullPath.EndsWith(Path.DirectorySeparatorChar.ToString(), StringComparison.Ordinal) ? fullPath : (fullPath + Path.DirectorySeparatorChar));
		if (!fullPath2.StartsWith(value, StringComparison.OrdinalIgnoreCase))
		{
			throw new InvalidOperationException("Account_CookiePathOutOfBounds".GetLocalized());
		}
		return fullPath2;
	}

	private async Task<bool> EnsureCookieFileEncryptedAsync(AccountEntry account)
	{
		if (string.IsNullOrEmpty(account.CookieFilePath))
		{
			return false;
		}
		string path;
		try
		{
			path = ResolveCookiePath(account.CookieFilePath);
		}
		catch (Exception)
		{
			return false;
		}
		if (!File.Exists(path))
		{
			return false;
		}
		try
		{
			byte[] array = await File.ReadAllBytesAsync(path);
			if (CookieVault.IsEncryptedFile(array))
			{
				CookieReadResult cookieReadResult = await ReadCookieFileAsync(path);
				if (cookieReadResult == null)
				{
					if (account.CookieVersion == 0)
					{
						return false;
					}
					account.CookieVersion = 0;
					return true;
				}
				if (cookieReadResult.NeedsRewrite)
				{
					await WriteCookieFileAsync(path, cookieReadResult.Cookies);
					account.CookieVersion = 2;
					return true;
				}
				if (account.CookieVersion == 2)
				{
					return false;
				}
				account.CookieVersion = 2;
				return true;
			}
			Dictionary<string, string> dictionary = ParseLegacyCookieJson(array);
			if (dictionary == null)
			{
				RemoveUnreadableCookieFile(path);
				if (account.CookieVersion == 0)
				{
					return false;
				}
				account.CookieVersion = 0;
				return true;
			}
			await WriteCookieFileAsync(path, dictionary);
			account.CookieVersion = 2;
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	private async Task EncryptOrphanCookieFilesAsync()
	{
		try
		{
			if (!Directory.Exists(CookiesDir))
			{
				return;
			}
			foreach (string item in Directory.EnumerateFiles(CookiesDir, "*.json", CookieScanOptions))
			{
				await TryEncryptOrphanCookieFileAsync(item);
			}
		}
		catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
		{
			ReportStorageWarning(CookiesDir, ex);
		}
	}

	private async Task TryEncryptOrphanCookieFileAsync(string path)
	{
		_ = 3;
		try
		{
			byte[] array = await File.ReadAllBytesAsync(path);
			if (CookieVault.IsEncryptedFile(array))
			{
				CookieReadResult cookieReadResult = await ReadCookieFileAsync(path);
				if ((object)cookieReadResult != null && cookieReadResult.NeedsRewrite)
				{
					await WriteCookieFileAsync(path, cookieReadResult.Cookies);
				}
			}
			else
			{
				Dictionary<string, string> dictionary = ParseLegacyCookieJson(array);
				if (dictionary == null)
				{
					RemoveUnreadableCookieFile(path);
				}
				else
				{
					await WriteCookieFileAsync(path, dictionary);
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private static void DeleteLegacyFile(string path)
	{
		try
		{
			if (!File.Exists(path))
			{
				return;
			}
			try
			{
				using FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Write, FileShare.None);
				byte[] array = new byte[65536];
				long num = fileStream.Length;
				while (num > 0)
				{
					int num2 = (int)Math.Min(array.Length, num);
					RandomNumberGenerator.Fill(array.AsSpan(0, num2));
					fileStream.Write(array, 0, num2);
					num -= num2;
				}
				fileStream.Flush(flushToDisk: true);
			}
			catch (Exception)
			{
			}
			File.Delete(path);
		}
		catch (Exception)
		{
		}
	}

	private bool HasLegacyAccounts()
	{
		try
		{
			if (!Directory.Exists(DataDir))
			{
				return false;
			}
			return Directory.EnumerateFiles(DataDir, "config*.json", SearchOption.TopDirectoryOnly).Any((string f) => !Path.GetFileName(f).Equals("accounts.json", StringComparison.OrdinalIgnoreCase));
		}
		catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
		{
			ReportStorageWarning(DataDir, ex);
			return false;
		}
	}

	private async Task MigrateLegacyAccountsAsync()
	{
		_ = 10;
		try
		{
			List<string> list = new List<string>();
			if (Directory.Exists(DataDir))
			{
				list.AddRange(Directory.GetFiles(DataDir, "config*.json").Where(delegate(string f)
				{
					string fileName2 = Path.GetFileName(f);
					return !fileName2.Equals("config.json", StringComparison.OrdinalIgnoreCase) && !fileName2.Equals("config.lab.json", StringComparison.OrdinalIgnoreCase) && !fileName2.Equals("accounts.json", StringComparison.OrdinalIgnoreCase);
				}));
			}
			bool hasOnlyMainConfig = list.Count == 0;
			HashSet<string> processed = new HashSet<string>();
			HashSet<string> migratedConfigFiles = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			int migratedCount = 0;
			foreach (string configFile in list)
			{
				try
				{
					string fileName = Path.GetFileName(configFile);
					Config config = JsonSerializer.Deserialize<Config>(await File.ReadAllTextAsync(configFile), new JsonSerializerOptions
					{
						PropertyNameCaseInsensitive = true
					});
					if (config?.Account == null || string.IsNullOrWhiteSpace(config.Account.Cookie))
					{
						continue;
					}
					Dictionary<string, string> dictionary = ParseCookieString(config.Account.Cookie);
					if (dictionary.Count == 0)
					{
						continue;
					}
					string stuid = config.Account.Stuid;
					if (string.IsNullOrWhiteSpace(stuid))
					{
						string value2;
						if (dictionary.TryGetValue("ltuid", out var value))
						{
							stuid = value;
						}
						else if (dictionary.TryGetValue("ltuid_v2", out value2))
						{
							stuid = value2;
						}
					}
					if (string.IsNullOrWhiteSpace(stuid))
					{
						continue;
					}
					if (processed.Contains(stuid))
					{
						migratedConfigFiles.Add(configFile);
						continue;
					}
					string serverType = DetermineServerTypeByFileName(fileName);
					string accountId = serverType + "_" + stuid;
					if (_accountList.Accounts.Any((AccountEntry a) => a.Id == accountId))
					{
						processed.Add(stuid);
						migratedConfigFiles.Add(configFile);
						continue;
					}
					string cookieFileName = accountId + ".json";
					string path = ResolveCookiePath(cookieFileName);
					await WriteCookieFileAsync(path, dictionary);
					AccountEntry item = new AccountEntry
					{
						Id = accountId,
						Stuid = stuid,
						ServerType = serverType,
						CookieFilePath = cookieFileName,
						Nickname = (config.Display?.Nickname ?? ""),
						AvatarUrl = (config.Display?.AvatarUrl ?? ""),
						GameUid = (config.Display?.GameUid ?? ""),
						LastLoginTime = DateTime.Now,
						CookieVersion = 2,
						UpdatedAt = DateTime.Now
					};
					_accountList.Accounts.Add(item);
					processed.Add(stuid);
					migratedConfigFiles.Add(configFile);
					migratedCount++;
					string cloudComboToken = config.Account.CloudComboToken;
					if (!string.IsNullOrWhiteSpace(cloudComboToken))
					{
						try
						{
							await App.GetService<ILocalSettingsService>().SaveSettingAsync("CloudComboToken_" + stuid, cloudComboToken);
						}
						catch (Exception)
						{
						}
					}
				}
				catch (Exception)
				{
				}
			}
			if (migratedCount > 0)
			{
				await SaveAccountListAsync();
			}
			if (migratedCount > 0 || migratedConfigFiles.Count > 0)
			{
				string text = await MigrateActiveAccountAsync();
				if (text != null)
				{
					migratedConfigFiles.Add(text);
				}
			}
			else if (hasOnlyMainConfig)
			{
				ILocalSettingsService settings = App.GetService<ILocalSettingsService>();
				bool isInternationalAccount = false;
				try
				{
					object obj = await settings.ReadSettingAsync("IsInternationalAccount");
					bool b = default(bool);
					int num;
					if (obj is bool)
					{
						b = (bool)obj;
						num = 1;
					}
					else
					{
						num = 0;
					}
					isInternationalAccount = (byte)((uint)num & (b ? 1u : 0u)) != 0;
				}
				catch
				{
				}
				string configFile = (isInternationalAccount ? Path.Combine(DataDir, "config.lab.json") : Path.Combine(DataDir, "config.json"));
				if (File.Exists(configFile))
				{
					try
					{
						Config config = JsonSerializer.Deserialize<Config>(await File.ReadAllTextAsync(configFile), new JsonSerializerOptions
						{
							PropertyNameCaseInsensitive = true
						});
						if (config?.Account != null && !string.IsNullOrWhiteSpace(config.Account.Cookie))
						{
							Dictionary<string, string> dictionary2 = ParseCookieString(config.Account.Cookie);
							string cookieFileName = config.Account.Stuid;
							if (string.IsNullOrWhiteSpace(cookieFileName))
							{
								string value4;
								if (dictionary2.TryGetValue("ltuid", out var value3))
								{
									cookieFileName = value3;
								}
								else if (dictionary2.TryGetValue("ltuid_v2", out value4))
								{
									cookieFileName = value4;
								}
							}
							if (!string.IsNullOrWhiteSpace(cookieFileName) && dictionary2.Count > 0)
							{
								string serverType = (isInternationalAccount ? "os" : "cn");
								string stuid = serverType + "_" + cookieFileName;
								string fileName = stuid + ".json";
								string path2 = ResolveCookiePath(fileName);
								await WriteCookieFileAsync(path2, dictionary2);
								AccountEntry item2 = new AccountEntry
								{
									Id = stuid,
									Stuid = cookieFileName,
									ServerType = serverType,
									CookieFilePath = fileName,
									Nickname = (config.Display?.Nickname ?? ""),
									AvatarUrl = (config.Display?.AvatarUrl ?? ""),
									GameUid = (config.Display?.GameUid ?? ""),
									LastLoginTime = DateTime.Now,
									CookieVersion = 2,
									UpdatedAt = DateTime.Now
								};
								_accountList.Accounts.Add(item2);
								await SaveAccountListAsync();
								await SetActiveAccountIdAsync(stuid);
								migratedConfigFiles.Add(configFile);
								migratedCount = 1;
								string cloudComboToken2 = config.Account.CloudComboToken;
								if (!string.IsNullOrWhiteSpace(cloudComboToken2))
								{
									try
									{
										await settings.SaveSettingAsync("CloudComboToken_" + cookieFileName, cloudComboToken2);
									}
									catch (Exception)
									{
									}
								}
							}
						}
					}
					catch (Exception)
					{
					}
				}
				_ = migratedCount;
			}
			foreach (string item3 in migratedConfigFiles)
			{
				DeleteLegacyFile(item3);
			}
		}
		catch (Exception)
		{
		}
	}

	private async Task<string?> MigrateActiveAccountAsync()
	{
		_ = 2;
		try
		{
			ILocalSettingsService service = App.GetService<ILocalSettingsService>();
			bool isInternationalAccount = false;
			try
			{
				object obj = await service.ReadSettingAsync("IsInternationalAccount");
				bool b = default(bool);
				int num;
				if (obj is bool)
				{
					b = (bool)obj;
					num = 1;
				}
				else
				{
					num = 0;
				}
				isInternationalAccount = (byte)((uint)num & (b ? 1u : 0u)) != 0;
			}
			catch
			{
			}
			string mainConfigPath = (isInternationalAccount ? Path.Combine(DataDir, "config.lab.json") : Path.Combine(DataDir, "config.json"));
			if (!File.Exists(mainConfigPath))
			{
				return null;
			}
			Config config = JsonSerializer.Deserialize<Config>(await File.ReadAllTextAsync(mainConfigPath), new JsonSerializerOptions
			{
				PropertyNameCaseInsensitive = true
			});
			if (config?.Account == null || string.IsNullOrWhiteSpace(config.Account.Stuid))
			{
				return null;
			}
			string stuid = config.Account.Stuid;
			string text = (isInternationalAccount ? "os" : "cn");
			string accountId = text + "_" + stuid;
			if (_accountList.Accounts.Any((AccountEntry a) => a.Id == accountId))
			{
				await SetActiveAccountIdAsync(accountId);
				return mainConfigPath;
			}
			return null;
		}
		catch (Exception)
		{
			return null;
		}
	}

	public async Task UpdateGameRolesAsync(string accountId, IEnumerable<GameRoleInfo> roles)
	{
		await _lock.WaitAsync();
		try
		{
			AccountEntry entry = _accountList.Accounts.FirstOrDefault((AccountEntry a) => a.Id == accountId) ?? throw new InvalidOperationException("Account_Removed".GetLocalized());
			List<GameRoleInfo> oldRoles = entry.GameRoles;
			string oldUid = entry.GameUid;
			string oldRegion = entry.GameRegion;
			GameRoleSelection.UpdateBindings(entry, roles);
			try
			{
				await SaveAccountListAsync();
			}
			catch
			{
				entry.GameRoles = oldRoles;
				entry.GameUid = oldUid;
				entry.GameRegion = oldRegion;
				throw;
			}
		}
		finally
		{
			_lock.Release();
		}
	}

	public async Task SelectGameRoleAsync(string accountId, string uid, string region)
	{
		await _lock.WaitAsync();
		try
		{
			if (ActiveAccountId != accountId)
			{
				throw new InvalidOperationException("Account_SwitchedReselectRole".GetLocalized());
			}
			AccountEntry entry = GetActiveAccountEntry();
			string oldUid = entry.GameUid;
			string oldRegion = entry.GameRegion;
			GameRoleSelection.Select(entry, uid, region);
			try
			{
				await SaveAccountListAsync();
			}
			catch
			{
				entry.GameUid = oldUid;
				entry.GameRegion = oldRegion;
				throw;
			}
		}
		finally
		{
			_lock.Release();
		}
	}
}
