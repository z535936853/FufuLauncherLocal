using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.AccessControl;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Text.RegularExpressions;
using System.Text.RegularExpressions.Generated;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Helpers;
using Microsoft.Win32.SafeHandles;

namespace FufuLauncher.Services.GameServer;

internal static class CutsceneProtectionService
{
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct FileRenameInfo
	{
		public uint ReplaceIfExists;

		public nint RootDirectory;

		public uint FileNameLength;

		public char FileName;
	}

	private const string BackupMarker = ".snapshot-v1";

	private const int FileRenameInfoClass = 3;

	private const FileSystemRights StubDenyRights = FileSystemRights.Write | FileSystemRights.Delete;

	private static readonly SecurityIdentifier EveryoneSid = new SecurityIdentifier(WellKnownSidType.WorldSid, null);

	private static readonly UTF8Encoding Utf8NoBom = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

	private static readonly string[] PersistentRevisionFiles = new string[3] { "res_revision", "silence_revision", "data_revision" };

	private static readonly (string Remote, string Persist)[] PersistentManifestPairs = new(string, string)[3]
	{
		("data_versions_remote", "data_versions_persist"),
		("res_versions_remote", "res_versions_persist"),
		("silence_data_versions_remote", "silence_data_versions_persist")
	};

	public static string GetDataDirectory(string gameDir, bool isOversea)
	{
		return Path.Combine(gameDir, isOversea ? "GenshinImpact_Data" : "YuanShen_Data");
	}

	public static string GetPersistentDirectory(string gameDir, bool isOversea)
	{
		return Path.Combine(GetDataDirectory(gameDir, isOversea), "Persistent");
	}

	public static CutsceneLocalState GetLocalState(string streamingPath, string? persistentPath, long expectedSize)
	{
		long num = SafeFileLength(streamingPath);
		long num2 = (string.IsNullOrEmpty(persistentPath) ? 0 : SafeFileLength(persistentPath));
		if (num == expectedSize || num2 == expectedSize)
		{
			return CutsceneLocalState.Installed;
		}
		if (IsStubbedAndLocked(streamingPath) || (!string.IsNullOrEmpty(persistentPath) && IsStubbedAndLocked(persistentPath)))
		{
			return CutsceneLocalState.StubbedLocked;
		}
		return CutsceneLocalState.MissingOrPartial;
	}

	public static bool IsStubbedAndLocked(string path)
	{
		try
		{
			if (!File.Exists(path))
			{
				return false;
			}
			FileAttributes attributes = File.GetAttributes(path);
			if ((attributes & (FileAttributes.Directory | FileAttributes.ReparsePoint)) != FileAttributes.None)
			{
				return false;
			}
			FileInfo fileInfo = new FileInfo(path);
			if (fileInfo.Length != 0L)
			{
				return false;
			}
			return attributes.HasFlag(FileAttributes.ReadOnly) || HasEveryoneDenyWriteRule(fileInfo);
		}
		catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException || ex is PlatformNotSupportedException) ? 1 : 0) != 0)
		{
			return false;
		}
	}

	public static void LockCleanedAsset(string streamingPath, string? persistentPath, string? persistentRoot)
	{
		StubAndLockFile(streamingPath);
		if (!string.IsNullOrEmpty(persistentPath) && !string.IsNullOrEmpty(persistentRoot) && Directory.Exists(persistentRoot))
		{
			StubAndLockFile(persistentPath);
		}
	}

	public static void UnlockCleanedAsset(string streamingPath, string? persistentPath, bool deleteStub)
	{
		UnlockFile(streamingPath, deleteStub);
		if (!string.IsNullOrEmpty(persistentPath))
		{
			UnlockFile(persistentPath, deleteStub);
		}
	}

	public static void StubAndLockFile(string path)
	{
		path = Path.GetFullPath(path);
		string directoryName = Path.GetDirectoryName(path);
		if (string.IsNullOrEmpty(directoryName))
		{
			throw new IOException("Invalid asset file path.");
		}
		Directory.CreateDirectory(directoryName);
		ValidateSafePath(directoryName);
		FileInfo fileInfo = new FileInfo(path);
		FileAttributes fileAttributes = FileAttributes.Normal;
		if (fileInfo.Exists)
		{
			fileAttributes = fileInfo.Attributes;
			if ((fileAttributes & (FileAttributes.Directory | FileAttributes.ReparsePoint)) != FileAttributes.None)
			{
				throw new IOException("Cutscene_UnsafePath".GetLocalized());
			}
			if (fileInfo.Length == 0L && GetStubDenyRules(fileInfo.GetAccessControl()).Any())
			{
				return;
			}
		}
		string text = Path.Combine(directoryName, $".fufu-cutscene-{Guid.NewGuid():N}.tmp");
		bool flag = false;
		bool flag2 = false;
		try
		{
			using FileStream fileStream = new FileInfo(text).Create(FileMode.CreateNew, FileSystemRights.Write | FileSystemRights.ReadData | FileSystemRights.Delete | FileSystemRights.ReadPermissions | FileSystemRights.ChangePermissions, FileShare.Read | FileShare.Delete, 1, FileOptions.None, null);
			File.SetAttributes(text, FileAttributes.ReadOnly);
			FileSecurity accessControl = fileStream.GetAccessControl();
			accessControl.AddAccessRule(new FileSystemAccessRule(EveryoneSid, FileSystemRights.Write | FileSystemRights.Delete, AccessControlType.Deny));
			fileStream.SetAccessControl(accessControl);
			if (fileAttributes.HasFlag(FileAttributes.ReadOnly))
			{
				File.SetAttributes(path, fileAttributes & ~FileAttributes.ReadOnly);
				flag = true;
			}
			ReplaceWithLockedFile(fileStream.SafeFileHandle, path);
			flag2 = true;
		}
		catch (Exception ex) when (((ex is UnauthorizedAccessException || ex is Win32Exception) ? 1 : 0) != 0)
		{
			throw new IOException(Path.GetFileName(path) + " (" + ex.Message + ")", ex);
		}
		finally
		{
			if (!flag2)
			{
				try
				{
					if (flag)
					{
						File.SetAttributes(path, fileAttributes);
					}
				}
				catch (Exception ex2) when (((ex2 is IOException || ex2 is UnauthorizedAccessException) ? 1 : 0) != 0)
				{
				}
				try
				{
					UnlockFile(text, deleteFile: true);
				}
				catch (Exception ex3) when (((ex3 is IOException || ex3 is UnauthorizedAccessException) ? 1 : 0) != 0)
				{
				}
			}
		}
	}

	public static void UnlockFile(string path, bool deleteFile = false)
	{
		if (!File.Exists(path))
		{
			return;
		}
		if ((File.GetAttributes(path) & (FileAttributes.Directory | FileAttributes.ReparsePoint)) != FileAttributes.None)
		{
			throw new IOException("Cutscene_UnsafePath".GetLocalized());
		}
		FileInfo fileInfo = new FileInfo(path);
		if (fileInfo.Length == 0L)
		{
			FileSecurity accessControl = fileInfo.GetAccessControl();
			FileSystemAccessRule[] array = GetStubDenyRules(accessControl).ToArray();
			FileSystemAccessRule[] array2 = array;
			foreach (FileSystemAccessRule rule in array2)
			{
				accessControl.RemoveAccessRuleSpecific(rule);
			}
			if (array.Length != 0)
			{
				fileInfo.SetAccessControl(accessControl);
			}
		}
		TryClearReadOnly(path);
		if (deleteFile && File.Exists(path))
		{
			File.Delete(path);
		}
	}

	public static bool TryParseVersionString(string? input, out string res, out string silence, out string data)
	{
		res = string.Empty;
		silence = string.Empty;
		data = string.Empty;
		if (string.IsNullOrWhiteSpace(input))
		{
			return false;
		}
		Match match = VersionTagRegex().Match(input.Trim());
		if (!match.Success)
		{
			return false;
		}
		res = match.Groups[1].Value;
		silence = match.Groups[2].Value;
		data = match.Groups[3].Value;
		return true;
	}

	public static CutscenePersistentStatus InspectPersistent(string gameDir, bool isOversea)
	{
		string persistentDirectory = GetPersistentDirectory(gameDir, isOversea);
		string backupDirectory = GetBackupDirectory(gameDir, isOversea);
		bool flag = HasPersistentBackup(backupDirectory);
		DateTimeOffset? backupTimestamp = (flag ? new DateTimeOffset?(Directory.GetLastWriteTimeUtc(backupDirectory)) : ((DateTimeOffset?)null));
		var (detectedLogVersionTag, detectedLogRes, detectedLogSilence, detectedLogData) = TryDetectRevisionsFromPlayerLog(isOversea);
		if (!Directory.Exists(persistentDirectory))
		{
			return new CutscenePersistentStatus(Exists: false, persistentDirectory, null, null, null, detectedLogVersionTag, detectedLogRes, detectedLogSilence, detectedLogData, HasBaseRevision: false, 0, HasResRemote: false, HasResPersist: false, HasDataRemote: false, HasDataPersist: false, HasSilenceRemote: false, HasSilencePersist: false, flag, backupTimestamp);
		}
		int cacheVersionsCount = Directory.EnumerateFiles(persistentDirectory, "cache_versions_*", SearchOption.TopDirectoryOnly).Count();
		return new CutscenePersistentStatus(Exists: true, persistentDirectory, ReadRevisionValue(Path.Combine(persistentDirectory, "res_revision")), ReadRevisionValue(Path.Combine(persistentDirectory, "silence_revision")), ReadRevisionValue(Path.Combine(persistentDirectory, "data_revision")), detectedLogVersionTag, detectedLogRes, detectedLogSilence, detectedLogData, File.Exists(Path.Combine(persistentDirectory, "base_revision")), cacheVersionsCount, File.Exists(Path.Combine(persistentDirectory, "res_versions_remote")), File.Exists(Path.Combine(persistentDirectory, "res_versions_persist")), File.Exists(Path.Combine(persistentDirectory, "data_versions_remote")), File.Exists(Path.Combine(persistentDirectory, "data_versions_persist")), File.Exists(Path.Combine(persistentDirectory, "silence_data_versions_remote")), File.Exists(Path.Combine(persistentDirectory, "silence_data_versions_persist")), flag, backupTimestamp);
	}

	public static async Task<CutscenePersistentBypassReport> ApplyPersistentBypassAsync(string gameDir, bool isOversea, string resRevision, string silenceRevision, string dataRevision, CancellationToken token)
	{
		resRevision = resRevision.Trim();
		silenceRevision = silenceRevision.Trim();
		dataRevision = dataRevision.Trim();
		if (!RevisionDigitsRegex().IsMatch(resRevision) || !RevisionDigitsRegex().IsMatch(silenceRevision) || !RevisionDigitsRegex().IsMatch(dataRevision))
		{
			throw new InvalidOperationException("Cutscene_BypassInvalidNumbers".GetLocalized());
		}
		using (await GameServerOperation.EnterAsync(gameDir, token).ConfigureAwait(continueOnCapturedContext: false))
		{
			token.ThrowIfCancellationRequested();
			string persistentDirectory = GetPersistentDirectory(gameDir, isOversea);
			if (!Directory.Exists(persistentDirectory))
			{
				throw new InvalidOperationException("Cutscene_BypassNoPersistent".GetLocalized());
			}
			ValidateSafePath(persistentDirectory);
			string[] persistentMetadataFiles = GetPersistentMetadataFiles(persistentDirectory);
			string backupDirectory = GetBackupDirectory(gameDir, isOversea);
			if (!HasPersistentBackup(backupDirectory))
			{
				CreatePersistentBackup(persistentMetadataFiles, backupDirectory, token);
			}
			token.ThrowIfCancellationRequested();
			string[] array = persistentMetadataFiles;
			for (int i = 0; i < array.Length; i++)
			{
				ClearReadOnly(array[i]);
			}
			List<string> list = new List<string>();
			List<string> list2 = new List<string>();
			List<string> list3 = new List<string>();
			List<string> list4 = new List<string>();
			string path = Path.Combine(persistentDirectory, "base_revision");
			if (File.Exists(path))
			{
				File.Delete(path);
				list.Add("base_revision");
			}
			foreach (string item3 in Directory.EnumerateFiles(persistentDirectory, "cache_versions_*", SearchOption.TopDirectoryOnly))
			{
				File.Delete(item3);
				list.Add(Path.GetFileName(item3));
			}
			(string, string)[] persistentManifestPairs = PersistentManifestPairs;
			for (int i = 0; i < persistentManifestPairs.Length; i++)
			{
				(string, string) tuple = persistentManifestPairs[i];
				string item = tuple.Item1;
				string item2 = tuple.Item2;
				string text = Path.Combine(persistentDirectory, item);
				string text2 = Path.Combine(persistentDirectory, item2);
				if (File.Exists(text))
				{
					if (File.Exists(text2))
					{
						File.Delete(text2);
					}
					File.Move(text, text2);
					list2.Add(item + " -> " + item2);
				}
				else if (File.Exists(text2))
				{
					list4.Add(string.Format("Cutscene_BypassKeptPersist".GetLocalized(), item, item2));
				}
				else
				{
					list4.Add(string.Format("Cutscene_BypassMissingPair".GetLocalized(), item));
				}
			}
			WriteRevisionFile(Path.Combine(persistentDirectory, "res_revision"), resRevision);
			list3.Add("res_revision = " + resRevision);
			WriteRevisionFile(Path.Combine(persistentDirectory, "silence_revision"), silenceRevision);
			list3.Add("silence_revision = " + silenceRevision);
			WriteRevisionFile(Path.Combine(persistentDirectory, "data_revision"), dataRevision);
			list3.Add("data_revision = " + dataRevision);
			return new CutscenePersistentBypassReport(list, list2, list3, list4, backupDirectory);
		}
	}

	public static async Task<int> RestorePersistentBackupAsync(string gameDir, bool isOversea, CancellationToken token)
	{
		using (await GameServerOperation.EnterAsync(gameDir, token).ConfigureAwait(continueOnCapturedContext: false))
		{
			token.ThrowIfCancellationRequested();
			string persistentDirectory = GetPersistentDirectory(gameDir, isOversea);
			string backupDirectory = GetBackupDirectory(gameDir, isOversea);
			if (!HasPersistentBackup(backupDirectory))
			{
				throw new InvalidOperationException("Cutscene_BypassNoBackup".GetLocalized());
			}
			string[] persistentMetadataFiles = GetPersistentMetadataFiles(backupDirectory);
			ValidateSafePath(Path.GetDirectoryName(persistentDirectory));
			Directory.CreateDirectory(persistentDirectory);
			ValidateSafePath(persistentDirectory);
			string[] persistentMetadataFiles2 = GetPersistentMetadataFiles(persistentDirectory);
			HashSet<string> hashSet = persistentMetadataFiles.Select(Path.GetFileName).ToHashSet<string>(StringComparer.OrdinalIgnoreCase);
			string[] array = persistentMetadataFiles;
			foreach (string text in array)
			{
				token.ThrowIfCancellationRequested();
				string text2 = Path.Combine(persistentDirectory, Path.GetFileName(text));
				if (File.Exists(text2))
				{
					ClearReadOnly(text2);
				}
				File.Copy(text, text2, overwrite: true);
				File.SetAttributes(text2, File.GetAttributes(text));
			}
			array = persistentMetadataFiles2;
			foreach (string path in array)
			{
				token.ThrowIfCancellationRequested();
				if (!hashSet.Contains(Path.GetFileName(path)))
				{
					ClearReadOnly(path);
					File.Delete(path);
				}
			}
			string text3 = backupDirectory + $".{Guid.NewGuid():N}.restored";
			Directory.Move(backupDirectory, text3);
			DeleteTemporaryBackup(text3);
			return persistentMetadataFiles.Length;
		}
	}

	private static bool HasEveryoneDenyWriteRule(FileInfo info)
	{
		foreach (FileSystemAccessRule item in ((IEnumerable)(object)info.GetAccessControl().GetAccessRules(includeExplicit: true, includeInherited: false, typeof(SecurityIdentifier))).OfType<FileSystemAccessRule>())
		{
			if (item.AccessControlType == AccessControlType.Deny && item.IdentityReference.Equals(EveryoneSid) && (item.FileSystemRights & FileSystemRights.Write) != 0)
			{
				return true;
			}
		}
		return false;
	}

	private static IEnumerable<FileSystemAccessRule> GetStubDenyRules(FileSecurity security)
	{
		return from rule in ((IEnumerable)(object)security.GetAccessRules(includeExplicit: true, includeInherited: false, typeof(SecurityIdentifier))).OfType<FileSystemAccessRule>()
			where rule.AccessControlType == AccessControlType.Deny && rule.IdentityReference.Equals(EveryoneSid) && rule.FileSystemRights == (FileSystemRights.Write | FileSystemRights.Delete)
			select rule;
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool SetFileInformationByHandle(SafeFileHandle file, int infoClass, nint info, uint size);

	private static void ReplaceWithLockedFile(SafeFileHandle staging, string destination)
	{
		byte[] bytes = Encoding.Unicode.GetBytes(destination + "\0");
		int num = ((IntPtr)Marshal.OffsetOf<FileRenameInfo>("FileName")).ToInt32();
		int num2 = num + bytes.Length;
		nint num3 = Marshal.AllocHGlobal(num2);
		try
		{
			Marshal.StructureToPtr(new FileRenameInfo
			{
				ReplaceIfExists = 1u,
				FileNameLength = (uint)(bytes.Length - 2)
			}, num3, fDeleteOld: false);
			Marshal.Copy(bytes, 0, num3 + num, bytes.Length);
			if (!SetFileInformationByHandle(staging, 3, num3, (uint)num2))
			{
				throw new Win32Exception(Marshal.GetLastWin32Error());
			}
		}
		finally
		{
			Marshal.FreeHGlobal(num3);
		}
	}

	private static void TryClearReadOnly(string path)
	{
		try
		{
			FileAttributes attributes = File.GetAttributes(path);
			if (attributes.HasFlag(FileAttributes.ReadOnly))
			{
				File.SetAttributes(path, attributes & ~FileAttributes.ReadOnly);
			}
		}
		catch
		{
		}
	}

	private static long SafeFileLength(string path)
	{
		try
		{
			if (!File.Exists(path))
			{
				return 0L;
			}
			if ((File.GetAttributes(path) & (FileAttributes.Directory | FileAttributes.ReparsePoint)) != FileAttributes.None)
			{
				return 0L;
			}
			return new FileInfo(path).Length;
		}
		catch (IOException)
		{
			return 0L;
		}
		catch (UnauthorizedAccessException)
		{
			return 0L;
		}
	}

	private static void ValidateSafePath(string directory)
	{
		for (DirectoryInfo directoryInfo = new DirectoryInfo(directory); directoryInfo != null; directoryInfo = directoryInfo.Parent)
		{
			if (!directoryInfo.Exists || directoryInfo.Attributes.HasFlag(FileAttributes.ReparsePoint))
			{
				throw new IOException("Cutscene_UnsafePath".GetLocalized());
			}
		}
	}

	private static string GetBackupDirectory(string gameDir, bool isOversea)
	{
		string s = Path.TrimEndingDirectorySeparator(Path.GetFullPath(gameDir)).ToLowerInvariant();
		string text = Convert.ToHexString(SHA256.HashData(Utf8NoBom.GetBytes(s))).Substring(0, 12);
		string text2 = (isOversea ? "os" : "cn");
		return Path.Combine(AppPaths.DataDir, "PersistentBackups", text2 + "_" + text);
	}

	private static bool HasPersistentBackup(string backupDir)
	{
		if (!Directory.Exists(backupDir))
		{
			return false;
		}
		ValidateSafePath(backupDir);
		if (!File.Exists(Path.Combine(backupDir, ".snapshot-v1")))
		{
			return GetPersistentMetadataFiles(backupDir).Length != 0;
		}
		return true;
	}

	private static string[] GetPersistentMetadataFiles(string directory)
	{
		HashSet<string> names = new HashSet<string>(PersistentRevisionFiles, StringComparer.OrdinalIgnoreCase) { "base_revision" };
		(string, string)[] persistentManifestPairs = PersistentManifestPairs;
		for (int i = 0; i < persistentManifestPairs.Length; i++)
		{
			var (item, item2) = persistentManifestPairs[i];
			names.Add(item);
			names.Add(item2);
		}
		string[] array = (from path in Directory.EnumerateFiles(directory)
			where names.Contains(Path.GetFileName(path)) || Path.GetFileName(path).StartsWith("cache_versions_", StringComparison.OrdinalIgnoreCase)
			select path).ToArray();
		if (array.Any((string path) => File.GetAttributes(path).HasFlag(FileAttributes.ReparsePoint)))
		{
			throw new IOException("Cutscene_UnsafePath".GetLocalized());
		}
		return array;
	}

	private static void CreatePersistentBackup(string[] metadataFiles, string backupDir, CancellationToken token)
	{
		string text = backupDir + $".{Guid.NewGuid():N}.tmp";
		Directory.CreateDirectory(text);
		try
		{
			foreach (string text2 in metadataFiles)
			{
				token.ThrowIfCancellationRequested();
				File.Copy(text2, Path.Combine(text, Path.GetFileName(text2)));
			}
			File.WriteAllText(Path.Combine(text, ".snapshot-v1"), string.Empty);
			token.ThrowIfCancellationRequested();
			if (Directory.Exists(backupDir))
			{
				Directory.Delete(backupDir);
			}
			Directory.Move(text, backupDir);
		}
		finally
		{
			DeleteTemporaryBackup(text);
		}
	}

	private static void DeleteTemporaryBackup(string directory)
	{
		if (!Directory.Exists(directory))
		{
			return;
		}
		try
		{
			string[] persistentMetadataFiles = GetPersistentMetadataFiles(directory);
			foreach (string path in persistentMetadataFiles)
			{
				ClearReadOnly(path);
				File.Delete(path);
			}
			File.Delete(Path.Combine(directory, ".snapshot-v1"));
			Directory.Delete(directory);
		}
		catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
		{
		}
	}

	private static void ClearReadOnly(string path)
	{
		FileAttributes attributes = File.GetAttributes(path);
		if (attributes.HasFlag(FileAttributes.ReadOnly))
		{
			File.SetAttributes(path, attributes & ~FileAttributes.ReadOnly);
		}
	}

	private static string? ReadRevisionValue(string path)
	{
		try
		{
			if (!File.Exists(path))
			{
				return null;
			}
			string text = File.ReadAllText(path).Trim();
			return (text.Length > 0) ? text : null;
		}
		catch
		{
			return null;
		}
	}

	private static void WriteRevisionFile(string path, string value)
	{
		TryClearReadOnly(path);
		File.WriteAllText(path, value, Utf8NoBom);
	}

	private static (string? Tag, string? Res, string? Silence, string? Data) TryDetectRevisionsFromPlayerLog(bool isOversea)
	{
		try
		{
			string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "AppData", "LocalLow");
			string[] array = ((!isOversea) ? new string[2]
			{
				Path.Combine(path, "miHoYo", "原神", "Player.log"),
				Path.Combine(path, "miHoYo", "YuanShen", "Player.log")
			} : new string[2]
			{
				Path.Combine(path, "HoYoverse", "Genshin Impact", "Player.log"),
				Path.Combine(path, "miHoYo", "Genshin Impact", "Player.log")
			});
			foreach (string path2 in array)
			{
				if (!File.Exists(path2))
				{
					continue;
				}
				using FileStream stream = new FileStream(path2, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
				using StreamReader streamReader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
				string text = null;
				string item = null;
				string item2 = null;
				string item3 = null;
				int num = 0;
				while (true)
				{
					string text2 = streamReader.ReadLine();
					if (text2 == null || num++ >= 4000)
					{
						break;
					}
					Match match = FullVersionTagRegex().Match(text2);
					if (match.Success)
					{
						text = match.Value;
						item = match.Groups[1].Value;
						item2 = match.Groups[2].Value;
						item3 = match.Groups[3].Value;
					}
				}
				if (text != null)
				{
					return (Tag: text, Res: item, Silence: item2, Data: item3);
				}
			}
		}
		catch
		{
		}
		return (Tag: null, Res: null, Silence: null, Data: null);
	}

	[GeneratedRegex("R(\\d+).*?S(\\d+).*?D(\\d+)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
	[GeneratedCode("System.Text.RegularExpressions.Generator", "8.0.14.42015")]
	private static Regex VersionTagRegex()
	{
		return _003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__VersionTagRegex_12.Instance;
	}

	[GeneratedRegex("[A-Za-z0-9.]+_R(\\d+)_S(\\d+)_D(\\d+)", RegexOptions.CultureInvariant)]
	[GeneratedCode("System.Text.RegularExpressions.Generator", "8.0.14.42015")]
	private static Regex FullVersionTagRegex()
	{
		return _003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__FullVersionTagRegex_13.Instance;
	}

	[GeneratedRegex("^\\d{1,12}$", RegexOptions.CultureInvariant)]
	[GeneratedCode("System.Text.RegularExpressions.Generator", "8.0.14.42015")]
	private static Regex RevisionDigitsRegex()
	{
		return _003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__RevisionDigitsRegex_14.Instance;
	}
}
