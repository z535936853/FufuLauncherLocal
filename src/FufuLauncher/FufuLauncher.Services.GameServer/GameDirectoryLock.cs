using System;
using System.Collections.Generic;
using System.IO;

namespace FufuLauncher.Services.GameServer;

internal sealed class GameDirectoryLock
{
	private sealed class Lease(GameDirectoryLock owner, string path, GameDirectoryAccess access) : IDisposable
	{
		private bool _disposed;

		public void Dispose()
		{
			lock (owner._active)
			{
				if (!_disposed)
				{
					_disposed = true;
					GameDirectoryAccess gameDirectoryAccess = owner._active[path] & ~access;
					if (gameDirectoryAccess == (GameDirectoryAccess)0)
					{
						owner._active.Remove(path);
					}
					else
					{
						owner._active[path] = gameDirectoryAccess;
					}
				}
			}
		}
	}

	private readonly Dictionary<string, GameDirectoryAccess> _active = new Dictionary<string, GameDirectoryAccess>(StringComparer.OrdinalIgnoreCase);

	public IDisposable? TryAcquire(string gameDir, GameDirectoryAccess access)
	{
		string text = Path.TrimEndingDirectorySeparator(Path.GetFullPath(gameDir));
		lock (_active)
		{
			GameDirectoryAccess valueOrDefault = _active.GetValueOrDefault(text);
			if ((valueOrDefault & access) != 0)
			{
				return null;
			}
			_active[text] = valueOrDefault | access;
			return new Lease(this, text, access);
		}
	}
}
