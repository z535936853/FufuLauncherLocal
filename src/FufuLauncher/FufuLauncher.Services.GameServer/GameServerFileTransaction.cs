using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace FufuLauncher.Services.GameServer;

internal sealed class GameServerFileTransaction : IDisposable
{
	private sealed record Snapshot(string? Backup, FileAttributes Attributes)
	{
		public bool Changed { get; set; }
	}

	private readonly string _gameDir;

	private readonly Dictionary<string, Snapshot> _snapshots = new Dictionary<string, Snapshot>(StringComparer.OrdinalIgnoreCase);

	private bool _preserveBackup;

	public string WorkDir { get; }

	public GameServerFileTransaction(string gameDir)
	{
		_gameDir = Path.GetFullPath(gameDir);
		WorkDir = ResolvePath(_gameDir, $".fufu-server-switch-{Guid.NewGuid():N}");
		Directory.CreateDirectory(WorkDir);
	}

	public static string ResolvePath(string root, string relativePath)
	{
		string text = Path.TrimEndingDirectorySeparator(Path.GetFullPath(root));
		string fullPath = Path.GetFullPath(Path.Combine(text, relativePath));
		if (Path.IsPathRooted(relativePath) || relativePath.Contains(':') || !fullPath.StartsWith(text + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
		{
			throw new InvalidDataException("Invalid game resource path: " + relativePath);
		}
		for (string text2 = fullPath; text2 != null; text2 = Path.GetDirectoryName(text2))
		{
			if ((File.Exists(text2) || Directory.Exists(text2)) && (File.GetAttributes(text2) & FileAttributes.ReparsePoint) != FileAttributes.None)
			{
				throw new IOException("Game resource path contains a link: " + text2);
			}
			if (text2.Equals(text, StringComparison.OrdinalIgnoreCase))
			{
				break;
			}
		}
		return fullPath;
	}

	public void Capture(string path)
	{
		ResolvePath(_gameDir, Path.GetRelativePath(_gameDir, path));
		if (!_snapshots.ContainsKey(path))
		{
			string text = null;
			FileAttributes attributes = FileAttributes.Normal;
			if (File.Exists(path))
			{
				attributes = File.GetAttributes(path);
				text = Path.Combine(WorkDir, $"backup-{_snapshots.Count}");
				File.Copy(path, text);
				File.SetAttributes(text, FileAttributes.Normal);
			}
			_snapshots.Add(path, new Snapshot(text, attributes));
		}
	}

	public void Remove(string path)
	{
		if (File.Exists(path))
		{
			Capture(path);
			MakeWritable(path);
			File.Delete(path);
			MarkChanged(path);
		}
	}

	public void Install(string source, string destination)
	{
		Capture(destination);
		Directory.CreateDirectory(Path.GetDirectoryName(destination));
		MakeWritable(destination);
		File.Move(source, destination, overwrite: true);
		MarkChanged(destination);
	}

	public void BackupDeprecated(string path)
	{
		if (File.Exists(path))
		{
			Capture(path);
			Capture(path + ".backup");
			MakeWritable(path);
			MakeWritable(path + ".backup");
			File.Move(path, path + ".backup", overwrite: true);
			MarkChanged(path);
			MarkChanged(path + ".backup");
		}
	}

	public void MarkChanged(string path)
	{
		_snapshots[path].Changed = true;
	}

	public void Rollback()
	{
		List<Exception> list = new List<Exception>();
		foreach (var (text2, snapshot2) in _snapshots.Reverse())
		{
			try
			{
				if (!snapshot2.Changed)
				{
					if (snapshot2.Backup != null && File.GetAttributes(text2) != snapshot2.Attributes)
					{
						File.SetAttributes(text2, snapshot2.Attributes);
					}
				}
				else if (snapshot2.Backup == null)
				{
					if (File.Exists(text2))
					{
						MakeWritable(text2);
						File.Delete(text2);
					}
				}
				else
				{
					MakeWritable(text2);
					File.Copy(snapshot2.Backup, text2, overwrite: true);
					File.SetAttributes(text2, snapshot2.Attributes);
				}
			}
			catch (Exception item)
			{
				list.Add(item);
			}
		}
		if (list.Count > 0)
		{
			_preserveBackup = true;
			throw new AggregateException("Could not restore all game files. Backups: " + WorkDir, list);
		}
	}

	public void Dispose()
	{
		if (!_preserveBackup)
		{
			try
			{
				Directory.Delete(WorkDir, recursive: true);
			}
			catch (IOException)
			{
			}
			catch (UnauthorizedAccessException)
			{
			}
		}
	}

	private static void MakeWritable(string path)
	{
		if (File.Exists(path))
		{
			File.SetAttributes(path, File.GetAttributes(path) & ~FileAttributes.ReadOnly);
		}
	}
}
