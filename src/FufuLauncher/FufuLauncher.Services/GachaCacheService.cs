using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Helpers;

namespace FufuLauncher.Services;

public static class GachaCacheService
{
	private const int BufferSize = 65536;

	private const int MaxUrlLength = 16384;

	public static Task<GachaLink?> FindLatestLinkAsync(string gamePath, CancellationToken cancellationToken = default(CancellationToken))
	{
		return Task.Run(() => FindLatestLink(gamePath, cancellationToken), cancellationToken);
	}

	private static GachaLink? FindLatestLink(string gamePath, CancellationToken cancellationToken)
	{
		gamePath = gamePath.Trim().Trim('"');
		bool flag = Directory.Exists(gamePath);
		string fileName = Path.GetFileName(gamePath);
		if (!flag && (!File.Exists(gamePath) || (!fileName.Equals("YuanShen.exe", StringComparison.OrdinalIgnoreCase) && !fileName.Equals("GenshinImpact.exe", StringComparison.OrdinalIgnoreCase))))
		{
			throw new DirectoryNotFoundException();
		}
		string text = (flag ? gamePath : Path.GetDirectoryName(gamePath));
		if (string.IsNullOrEmpty(text) || !Directory.Exists(text))
		{
			throw new DirectoryNotFoundException();
		}
		EnumerationOptions enumerationOptions = new EnumerationOptions
		{
			RecurseSubdirectories = true,
			IgnoreInaccessible = true,
			AttributesToSkip = FileAttributes.ReparsePoint
		};
		List<FileInfo> list = new List<FileInfo>();
		string[] array = new string[2] { "YuanShen_Data", "GenshinImpact_Data" };
		foreach (string text2 in array)
		{
			if (!flag && !text2.StartsWith(Path.GetFileNameWithoutExtension(fileName), StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			string path = Path.Combine(text, text2, "webCaches");
			if (!Directory.Exists(path))
			{
				continue;
			}
			foreach (string item in Directory.EnumerateDirectories(path, "Cache_Data", enumerationOptions))
			{
				foreach (string item2 in Directory.EnumerateFiles(item))
				{
					string fileName2 = Path.GetFileName(item2);
					if (fileName2.StartsWith("data_", StringComparison.Ordinal) || fileName2.EndsWith("_0", StringComparison.Ordinal))
					{
						list.Add(new FileInfo(item2));
					}
				}
			}
		}
		if (list.Count == 0)
		{
			throw new FileNotFoundException();
		}
		GachaLink latest = null;
		DateTimeOffset latestTime = DateTimeOffset.MinValue;
		DateTime latestFileTime = DateTime.MinValue;
		bool flag2 = false;
		IOException ex = null;
		DateTime dateTime = DateTime.MinValue;
		foreach (FileInfo item3 in list.OrderBy((FileInfo f) => f.LastWriteTimeUtc))
		{
			cancellationToken.ThrowIfCancellationRequested();
			try
			{
				using FileStream fileStream = item3.Open(FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
				byte[] array2 = new byte[65536];
				string text3 = "";
				int count;
				while ((count = fileStream.Read(array2)) > 0)
				{
					cancellationToken.ThrowIfCancellationRequested();
					string text4 = text3 + Encoding.Latin1.GetString(array2, 0, count);
					text3 = "";
					foreach (Match item4 in GachaUrlHelper.UrlPattern.Matches(text4))
					{
						if (item4.Index + item4.Length == text4.Length)
						{
							if (item4.Length <= 16384)
							{
								text3 = item4.Value;
							}
						}
						else
						{
							Consider(item4.Value, item3.LastWriteTimeUtc);
						}
					}
					if (text3.Length == 0)
					{
						int i = Math.Min(7, text4.Length);
						text3 = text4.Substring(text4.Length - i);
					}
				}
				Consider(text3, item3.LastWriteTimeUtc);
				flag2 = true;
			}
			catch (UnauthorizedAccessException innerException)
			{
				ex = new IOException("Cannot read game cache.", innerException);
				dateTime = ((item3.LastWriteTimeUtc > dateTime) ? item3.LastWriteTimeUtc : dateTime);
			}
			catch (IOException ex2)
			{
				ex = ex2;
				dateTime = ((item3.LastWriteTimeUtc > dateTime) ? item3.LastWriteTimeUtc : dateTime);
			}
		}
		if (ex != null && (!flag2 || dateTime >= latestFileTime))
		{
			throw ex;
		}
		return latest;
		void Consider(string text5, DateTime modifiedAt)
		{
			if (text5.Length <= 16384)
			{
				GachaLink gachaLink = GachaUrlHelper.Parse(text5);
				if (gachaLink != null)
				{
					DateTimeOffset dateTimeOffset = gachaLink.CreatedAt ?? new DateTimeOffset(modifiedAt, TimeSpan.Zero);
					if (dateTimeOffset > latestTime || (dateTimeOffset == latestTime && modifiedAt >= latestFileTime))
					{
						latest = gachaLink;
						latestTime = dateTimeOffset;
						latestFileTime = modifiedAt;
					}
				}
			}
		}
	}
}
