using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using SharpCompress.Archives;
using SharpCompress.Common;
using SharpCompress.Readers;

namespace FufuLauncher.Services;

public sealed class PluginArchiveExtractor
{
	private string? _password;

	private readonly Func<string, bool, CancellationToken, Task<string?>>? _requestPassword;

	public PluginArchiveExtractor(string? password = null, Func<string, bool, CancellationToken, Task<string?>>? requestPassword = null)
	{
		_password = password;
		_requestPassword = requestPassword;
	}

	public async Task<int> ExtractAsync(string archivePath, string destination, Func<string, bool>? include = null, CancellationToken cancellationToken = default(CancellationToken))
	{
		string destinationRoot = Path.GetFullPath(destination);
		bool encrypted = await Task.Run(delegate
		{
			try
			{
				using FileStream stream = File.OpenRead(archivePath);
				using IArchive archive = ArchiveFactory.OpenArchive(stream);
				return archive.IsEncrypted || archive.Entries.Any((IArchiveEntry entry) => entry.IsEncrypted);
			}
			catch (Exception exception2) when (IsPasswordFailure(exception2, encrypted: false))
			{
				return true;
			}
		}, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		while (true)
		{
			cancellationToken.ThrowIfCancellationRequested();
			string staging = Directory.CreateTempSubdirectory("FufuLauncher-Archive-").FullName;
			bool flag = false;
			try
			{
				List<string> list = await Task.Run(delegate
				{
					using FileStream stream = File.OpenRead(archivePath);
					using IArchive archive = ArchiveFactory.OpenArchive(stream, new ReaderOptions
					{
						Password = _password
					});
					ArchiveType type = archive.Type;
					if (((uint)type > 1u && type != ArchiveType.SevenZip) || 1 == 0)
					{
						throw new NotSupportedException("Only ZIP, 7z and RAR plugin packages are supported.");
					}
					if (encrypted && _password == null)
					{
						throw new SharpCompress.Common.CryptographicException("Archive password required.");
					}
					HashSet<string> extracted = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
					if (archive.IsSolid || archive.Type == ArchiveType.SevenZip)
					{
						using IReader reader = archive.ExtractAllEntries();
						while (reader.MoveToNextEntry())
						{
							ExtractEntry(reader.Entry, reader.OpenEntryStream);
						}
					}
					else
					{
						foreach (IArchiveEntry entry in archive.Entries)
						{
							ExtractEntry(entry, entry.OpenEntryStream);
						}
					}
					return extracted.ToList();
				}, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				CommitFiles(staging, destinationRoot, list, cancellationToken);
				return list.Count;
			}
			catch (Exception exception) when (IsPasswordFailure(exception, encrypted))
			{
				if (_requestPassword == null)
				{
					throw new PluginArchivePasswordException("An archive password is required or the password is incorrect.");
				}
				flag = true;
			}
			finally
			{
				Directory.Delete(staging, recursive: true);
			}
			if (flag)
			{
				string text = await _requestPassword(Path.GetFileName(archivePath), _password != null, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				if (text == null)
				{
					break;
				}
				_password = text;
			}
			continue;
			string text2;
			bool flag2;
			bool flag3;
			string entryPath;
			DateTime? lastModifiedTime;
			DateTime valueOrDefault;
			void ExtractEntry(IEntry entry, Func<Stream> openStream)
			{
				cancellationToken.ThrowIfCancellationRequested();
				text2 = (entry.Key ?? "").Replace('\\', '/');
				flag2 = entry.IsDirectory;
				if (flag2)
				{
					flag3 = ((text2 == "." || text2 == "./") ? true : false);
					flag2 = flag3;
				}
				if (!flag2)
				{
					entryPath = GetEntryPath(staging, text2);
					GetEntryPath(destinationRoot, text2);
					if (!string.IsNullOrEmpty(entry.LinkTarget))
					{
						throw new SecurityViolationException("Archive links are not allowed in plugin packages.");
					}
					if (entry.IsDirectory)
					{
						if (include == null)
						{
							Directory.CreateDirectory(entryPath);
						}
					}
					else if (include == null || include(text2))
					{
						Directory.CreateDirectory(Path.GetDirectoryName(entryPath));
						using (Stream stream = openStream())
						{
							using FileStream destination2 = new FileStream(entryPath, FileMode.Create, FileAccess.Write);
							stream.CopyToAsync(destination2, cancellationToken).GetAwaiter().GetResult();
						}
						lastModifiedTime = entry.LastModifiedTime;
						if (lastModifiedTime.HasValue)
						{
							valueOrDefault = lastModifiedTime.GetValueOrDefault();
							File.SetLastWriteTime(entryPath, valueOrDefault);
						}
						P_2.extracted.Add(text2);
					}
				}
			}
			void ExtractEntry(IEntry entry, Func<Stream> openStream)
			{
				cancellationToken.ThrowIfCancellationRequested();
				text2 = (entry.Key ?? "").Replace('\\', '/');
				flag2 = entry.IsDirectory;
				if (flag2)
				{
					flag3 = ((text2 == "." || text2 == "./") ? true : false);
					flag2 = flag3;
				}
				if (!flag2)
				{
					entryPath = GetEntryPath(staging, text2);
					GetEntryPath(destinationRoot, text2);
					if (!string.IsNullOrEmpty(entry.LinkTarget))
					{
						throw new SecurityViolationException("Archive links are not allowed in plugin packages.");
					}
					if (entry.IsDirectory)
					{
						if (include == null)
						{
							Directory.CreateDirectory(entryPath);
						}
					}
					else if (include == null || include(text2))
					{
						Directory.CreateDirectory(Path.GetDirectoryName(entryPath));
						using (Stream stream = openStream())
						{
							using FileStream destination2 = new FileStream(entryPath, FileMode.Create, FileAccess.Write);
							stream.CopyToAsync(destination2, cancellationToken).GetAwaiter().GetResult();
						}
						lastModifiedTime = entry.LastModifiedTime;
						if (lastModifiedTime.HasValue)
						{
							valueOrDefault = lastModifiedTime.GetValueOrDefault();
							File.SetLastWriteTime(entryPath, valueOrDefault);
						}
						P_2.extracted.Add(text2);
					}
				}
			}
		}
		throw new OperationCanceledException(cancellationToken);
	}

	private static bool IsPasswordFailure(Exception exception, bool encrypted)
	{
		bool flag = ((exception is SharpCompress.Common.CryptographicException || exception is System.Security.Cryptography.CryptographicException) ? true : false);
		bool flag2 = flag;
		if (!flag2)
		{
			bool flag3 = encrypted;
			if (flag3)
			{
				bool flag4 = ((exception is SharpCompressException || exception is InvalidDataException) ? true : false);
				flag3 = flag4 || exception.GetType().FullName == "SharpCompress.Compressors.LZMA.DataErrorException";
			}
			flag2 = flag3;
		}
		return flag2;
	}

	private static string GetEntryPath(string root, string relativePath)
	{
		if (string.IsNullOrEmpty(relativePath) || Path.IsPathRooted(relativePath) || relativePath.Contains(':'))
		{
			throw new SecurityViolationException("Invalid archive entry path.");
		}
		string fullPath = Path.GetFullPath(Path.Combine(root, relativePath));
		string value = Path.TrimEndingDirectorySeparator(Path.GetFullPath(root)) + Path.DirectorySeparatorChar;
		if (!fullPath.StartsWith(value, StringComparison.OrdinalIgnoreCase))
		{
			throw new SecurityViolationException("Archive entry escapes the extraction directory.");
		}
		return fullPath;
	}

	private static void RejectReparsePoints(string path)
	{
		for (string text = path; text != null; text = Path.GetDirectoryName(text))
		{
			if ((File.Exists(text) || Directory.Exists(text)) && (File.GetAttributes(text) & FileAttributes.ReparsePoint) != FileAttributes.None)
			{
				throw new SecurityViolationException("Extraction through a link or reparse point is not allowed.");
			}
		}
	}

	private static void CommitFiles(string staging, string destination, List<string> files, CancellationToken cancellationToken)
	{
		string fullName = Directory.CreateTempSubdirectory("FufuLauncher-Archive-Backup-").FullName;
		List<(string, string)> list = new List<(string, string)>();
		List<string> createdDirectories = new List<string>();
		bool flag = false;
		try
		{
			foreach (string file in files)
			{
				cancellationToken.ThrowIfCancellationRequested();
				string entryPath = GetEntryPath(destination, file);
				RejectReparsePoints(entryPath);
				EnsureDirectory(Path.GetDirectoryName(entryPath));
				string text = null;
				if (File.Exists(entryPath))
				{
					text = GetEntryPath(fullName, file);
					Directory.CreateDirectory(Path.GetDirectoryName(text));
					File.Copy(entryPath, text);
				}
				list.Add((entryPath, text));
				File.Copy(GetEntryPath(staging, file), entryPath, overwrite: true);
			}
			cancellationToken.ThrowIfCancellationRequested();
			EnsureDirectory(destination);
			foreach (string item4 in Directory.EnumerateDirectories(staging, "*", SearchOption.AllDirectories))
			{
				cancellationToken.ThrowIfCancellationRequested();
				EnsureDirectory(GetEntryPath(destination, Path.GetRelativePath(staging, item4)));
			}
			cancellationToken.ThrowIfCancellationRequested();
		}
		catch (Exception item)
		{
			List<Exception> list2 = new List<Exception>();
			foreach (var (text2, text3) in list.AsEnumerable().Reverse())
			{
				try
				{
					if (text3 != null)
					{
						File.Copy(text3, text2, overwrite: true);
					}
					else if (File.Exists(text2))
					{
						File.Delete(text2);
					}
				}
				catch (Exception item2)
				{
					list2.Add(item2);
				}
			}
			foreach (string item5 in createdDirectories.AsEnumerable().Reverse())
			{
				try
				{
					if (!Directory.EnumerateFileSystemEntries(item5).Any())
					{
						Directory.Delete(item5);
					}
				}
				catch (Exception item3)
				{
					list2.Add(item3);
				}
			}
			if (list2.Count > 0)
			{
				flag = true;
				list2.Insert(0, item);
				throw new AggregateException("Could not restore all plugin files. Backup retained at: " + fullName, list2);
			}
			throw;
		}
		finally
		{
			if (!flag)
			{
				Directory.Delete(fullName, recursive: true);
			}
		}
		void EnsureDirectory(string path)
		{
			RejectReparsePoints(path);
			Stack<string> stack = new Stack<string>();
			string text4 = path;
			while (!Directory.Exists(text4))
			{
				stack.Push(text4);
				text4 = Path.GetDirectoryName(text4);
			}
			string result;
			while (stack.TryPop(out result))
			{
				Directory.CreateDirectory(result);
				createdDirectories.Add(result);
			}
		}
	}
}
