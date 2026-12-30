using System;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Helpers;

namespace FufuLauncher.Services.GameServer;

internal static class GameServerOperation
{
	private static readonly GameDirectoryLock DirectoryLock = new GameDirectoryLock();

	public static async Task<IDisposable> EnterAsync(string gameDir, CancellationToken token, bool requireClosed = true, GameDirectoryAccess access = GameDirectoryAccess.All)
	{
		token.ThrowIfCancellationRequested();
		IDisposable lease = DirectoryLock.TryAcquire(gameDir, access) ?? throw new InvalidOperationException("GameServer_OperationInProgress".GetLocalized());
		try
		{
			if (requireClosed)
			{
				await EnsureGameClosedAsync().ConfigureAwait(continueOnCapturedContext: false);
			}
			return lease;
		}
		catch
		{
			lease.Dispose();
			throw;
		}
	}

	public static async Task EnsureGameClosedAsync()
	{
		if (await GameProcessHelper.IsGameRunningAsync().ConfigureAwait(continueOnCapturedContext: false))
		{
			throw new InvalidOperationException("GameServer_CloseGameFirst".GetLocalized());
		}
	}
}
