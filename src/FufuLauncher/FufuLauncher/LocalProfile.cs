using System;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;

namespace FufuLauncher;

internal static class LocalProfile
{
	internal static bool Preview => !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("FUFU_TEST_RECT"));

	internal static string Home => Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);

	internal static string Root => Path.Combine(Home, Preview ? "FufuLauncher.Local.Preview" : "FufuLauncher.Local");

	internal static string Backups => Path.Combine(Home, "FufuLauncher.Backups");

	internal static string Original => Path.Combine(Home, "FufuLauncher");

	private static string CurrentData()
	{
		string path = Path.Combine(Original, "Settings", "paths.json");
		if (!File.Exists(path))
		{
			return Path.Combine(Original, "Data");
		}
		using JsonDocument jsonDocument = JsonDocument.Parse(File.ReadAllText(path));
		string text = jsonDocument.RootElement.GetProperty("DataDir").GetString();
		if (string.IsNullOrWhiteSpace(text) || !Path.IsPathFullyQualified(text) || !Directory.Exists(text))
		{
			throw new IOException("原版指定的数据目录不可用。请先接入原数据盘。");
		}
		return text;
	}

	private static void CopyTree(string from, string to)
	{
		Directory.CreateDirectory(to);
		foreach (string item in Directory.EnumerateFiles(from))
		{
			if ((File.GetAttributes(item) & FileAttributes.ReparsePoint) != FileAttributes.None)
			{
				throw new IOException("数据中含有链接，已停止迁移以保护原始数据。");
			}
			string text = Path.Combine(to, Path.GetFileName(item));
			File.Copy(item, text);
			using FileStream source = File.OpenRead(item);
			using FileStream source2 = File.OpenRead(text);
			if (!((ReadOnlySpan<byte>)SHA256.HashData(source)).SequenceEqual((ReadOnlySpan<byte>)SHA256.HashData(source2)))
			{
				throw new IOException("复制校验失败。");
			}
		}
		foreach (string item2 in Directory.EnumerateDirectories(from))
		{
			if ((File.GetAttributes(item2) & FileAttributes.ReparsePoint) != FileAttributes.None)
			{
				throw new IOException("数据目录含有链接，无法自动迁移。");
			}
			CopyTree(item2, Path.Combine(to, Path.GetFileName(item2)));
		}
	}

	private static void EnsureIdle()
	{
		Process[] processesByName = Process.GetProcessesByName("FufuLauncher");
		foreach (Process process in processesByName)
		{
			using (process)
			{
				if (process.Id != Environment.ProcessId && !process.HasExited)
				{
					throw new IOException("请先从托盘退出正在运行的芙芙启动器，再打开本地版。");
				}
			}
		}
	}

	private static void Backup(string data)
	{
		Directory.CreateDirectory(Backups);
		string path = Path.Combine(Backups, $"data-{DateTime.Now:yyyyMMdd-HHmmss-fff}.dpapi");
		using MemoryStream memoryStream = new MemoryStream();
		ZipFile.CreateFromDirectory(data, memoryStream, CompressionLevel.Fastest, includeBaseDirectory: false);
		byte[] array = memoryStream.ToArray();
		byte[] bytes = ProtectedData.Protect(array, null, DataProtectionScope.CurrentUser);
		File.WriteAllBytes(path, bytes);
		byte[] array2 = ProtectedData.Unprotect(File.ReadAllBytes(path), null, DataProtectionScope.CurrentUser);
		if (!array.AsSpan().SequenceEqual(array2))
		{
			throw new IOException("无法验证本地备份。");
		}
		CryptographicOperations.ZeroMemory(array);
		CryptographicOperations.ZeroMemory(array2);
	}

	internal static void Prepare(bool backupOnly)
	{
		if ((Preview && !backupOnly && Environment.GetEnvironmentVariable("FUFU_PREVIEW_IMPORT") != "1") || (!backupOnly && Directory.Exists(Root)))
		{
			return;
		}
		EnsureIdle();
		string text = CurrentData();
		if (!Directory.Exists(text))
		{
			if (backupOnly)
			{
				throw new IOException("没有发现可备份的原版数据。");
			}
			return;
		}
		if (!File.Exists(Path.Combine(text, "LocalSettings.db")))
		{
			throw new IOException("原版数据目录缺少 LocalSettings.db，已暂停导入。");
		}
		string text2 = Path.Combine(Home, "FufuLauncher.Migration." + Guid.NewGuid().ToString("N"));
		if (Path.GetFullPath(text2).StartsWith(Path.TrimEndingDirectorySeparator(Path.GetFullPath(text)) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
		{
			throw new IOException("数据目录指向父级目录，不能安全迁移。");
		}
		string text3 = Path.Combine(text2, "Data");
		try
		{
			CopyTree(text, text3);
			EnsureIdle();
			Backup(text3);
			if (!backupOnly)
			{
				File.WriteAllText(Path.Combine(Directory.CreateDirectory(Path.Combine(text2, "Settings")).FullName, "paths.json"), JsonSerializer.Serialize(new
				{
					DataDir = Path.Combine(Root, "Data"),
					CacheDir = Path.Combine(Root, "Cache")
				}));
				File.WriteAllText(Path.Combine(text2, "migration.txt"), DateTimeOffset.Now.ToString("O"));
				EnsureIdle();
				Directory.Move(text2, Root);
			}
		}
		finally
		{
			if (Directory.Exists(text2))
			{
				Directory.Delete(text2, recursive: true);
			}
		}
	}
}
