using System;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AsyncKeyedLock;
using FufuLauncher.Helpers;
using FufuLauncher.Models.GameServer;

namespace FufuLauncher.Services.GameServer;

public sealed class ChunkDownloader
{
	public const int BufferSize = 81920;

	private static readonly TimeSpan AttemptAbsoluteTimeout = TimeSpan.FromMinutes(3.0);

	private static readonly TimeSpan StallCheckInterval = TimeSpan.FromSeconds(2.0);

	private static readonly TimeSpan StallThreshold = TimeSpan.FromSeconds(30.0);

	private const int MaxAttempts = 3;

	private readonly HttpClient _httpClient;

	public ChunkDownloader(GameServerHttpClientProvider httpClientProvider)
	{
		_httpClient = httpClientProvider.ChunkClient;
	}

	public Task<string> DownloadChunkAsync(SophonChunk chunk, string chunksDir, AsyncKeyedLocker<string> chunkLocks, CancellationToken token = default(CancellationToken), Action<long>? onBytesTransferred = null)
	{
		return DownloadBlobAsync(chunk.AssetChunk.ChunkName, chunk.AssetChunk.ChunkSize, chunk.DownloadUrl, chunksDir, chunkLocks, token, onBytesTransferred);
	}

	public async Task<string> DownloadBlobAsync(string name, long expectedSize, string url, string chunksDir, AsyncKeyedLocker<string> chunkLocks, CancellationToken token = default(CancellationToken), Action<long>? onBytesTransferred = null)
	{
		Directory.CreateDirectory(chunksDir);
		string chunkPath = Path.Combine(chunksDir, name);
		string expectedHashPrefix = GetHashPrefix(name);
		using (await chunkLocks.LockAsync(name, token).ConfigureAwait(continueOnCapturedContext: false))
		{
			if (await IsCachedBlobValidAsync(chunksDir, name, expectedSize, token).ConfigureAwait(continueOnCapturedContext: false))
			{
				return chunkPath;
			}
			TryDeleteFile(chunkPath);
			for (int attempt = 1; attempt <= 3; attempt++)
			{
				token.ThrowIfCancellationRequested();
				string tempPath = chunkPath + ".tmp";
				try
				{
					await DownloadFileCoreAsync(url, tempPath, expectedSize, token, onBytesTransferred).ConfigureAwait(continueOnCapturedContext: false);
					if (await IsValidChunkAsync(tempPath, expectedHashPrefix, token).ConfigureAwait(continueOnCapturedContext: false))
					{
						File.Move(tempPath, chunkPath, overwrite: true);
						return chunkPath;
					}
					TryDeleteFile(tempPath);
				}
				catch (OperationCanceledException) when (!token.IsCancellationRequested)
				{
					TryDeleteFile(tempPath);
				}
				catch
				{
					TryDeleteFile(tempPath);
					if (attempt == 3)
					{
						throw;
					}
				}
				if (attempt < 3)
				{
					await Task.Delay(TimeSpan.FromSeconds(attempt), token).ConfigureAwait(continueOnCapturedContext: false);
				}
			}
			throw new InvalidOperationException(string.Format("GameServer_ChunkDownloadFailed".GetLocalized(), name));
		}
	}

	public async Task DownloadFileAsync(string url, string destPath, long? expectedSize, string? expectedMd5Hex, CancellationToken token = default(CancellationToken), Action<long>? onBytesTransferred = null)
	{
		for (int attempt = 1; attempt <= 3; attempt++)
		{
			token.ThrowIfCancellationRequested();
			try
			{
				await DownloadFileCoreAsync(url, destPath, expectedSize, token, onBytesTransferred).ConfigureAwait(continueOnCapturedContext: false);
				if (!string.IsNullOrEmpty(expectedMd5Hex) && !(await HashUtility.Md5FileAsync(destPath, token).ConfigureAwait(continueOnCapturedContext: false)).Equals(expectedMd5Hex, StringComparison.OrdinalIgnoreCase))
				{
					TryDeleteFile(destPath);
					throw new InvalidOperationException(string.Format("GameServer_FileChecksumMismatch".GetLocalized(), url));
				}
				return;
			}
			catch (OperationCanceledException) when (!token.IsCancellationRequested)
			{
				TryDeleteFile(destPath);
			}
			catch
			{
				TryDeleteFile(destPath);
				if (attempt == 3)
				{
					throw;
				}
			}
			if (attempt < 3)
			{
				await Task.Delay(TimeSpan.FromSeconds(attempt), token).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		throw new TimeoutException(string.Format("GameServer_ChunkDownloadFailed".GetLocalized(), url));
	}

	private async Task DownloadFileCoreAsync(string url, string destPath, long? expectedSize, CancellationToken token, Action<long>? onBytesTransferred)
	{
		using CancellationTokenSource attemptCts = CancellationTokenSource.CreateLinkedTokenSource(token);
		attemptCts.CancelAfter(AttemptAbsoluteTimeout);
		using HttpResponseMessage response = await _httpClient.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, attemptCts.Token).ConfigureAwait(continueOnCapturedContext: false);
		response.EnsureSuccessStatusCode();
		await using Stream contentStream = await response.Content.ReadAsStreamAsync(attemptCts.Token).ConfigureAwait(continueOnCapturedContext: false);
		await using FileStream fileStream = new FileStream(destPath, FileMode.Create, FileAccess.Write, FileShare.None, 81920, useAsync: true);
		await CopyWithStallWatchdogAsync(contentStream, fileStream, attemptCts, onBytesTransferred).ConfigureAwait(continueOnCapturedContext: false);
		await fileStream.FlushAsync(attemptCts.Token).ConfigureAwait(continueOnCapturedContext: false);
		if (expectedSize.HasValue && fileStream.Length != expectedSize.Value)
		{
			throw new InvalidOperationException(string.Format("GameServer_FileSizeMismatch".GetLocalized(), url, fileStream.Length, expectedSize.Value));
		}
	}

	private static async Task CopyWithStallWatchdogAsync(Stream source, Stream destination, CancellationTokenSource attemptCts, Action<long>? onBytesTransferred)
	{
		byte[] buffer = new byte[81920];
		long lastProgressTicks = Environment.TickCount64;
		PeriodicTimer timer = new PeriodicTimer(StallCheckInterval);
		try
		{
			Task watchdog = Task.Run(async delegate
			{
				try
				{
					while (await timer.WaitForNextTickAsync(CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false))
					{
						if (Environment.TickCount64 - Volatile.Read(in lastProgressTicks) >= (long)StallThreshold.TotalMilliseconds)
						{
							attemptCts.Cancel();
							break;
						}
					}
				}
				catch (OperationCanceledException)
				{
				}
				catch (ObjectDisposedException)
				{
				}
			});
			try
			{
				while (true)
				{
					int read = await source.ReadAsync(buffer, attemptCts.Token).ConfigureAwait(continueOnCapturedContext: false);
					if (read <= 0)
					{
						break;
					}
					await destination.WriteAsync(buffer.AsMemory(0, read), attemptCts.Token).ConfigureAwait(continueOnCapturedContext: false);
					Volatile.Write(ref lastProgressTicks, Environment.TickCount64);
					onBytesTransferred?.Invoke(read);
				}
			}
			finally
			{
				timer.Dispose();
				try
				{
					await watchdog.ConfigureAwait(continueOnCapturedContext: false);
				}
				catch
				{
				}
			}
		}
		finally
		{
			if (timer != null)
			{
				((IDisposable)timer).Dispose();
			}
		}
	}

	public async Task<bool> IsCachedBlobValidAsync(string chunksDir, string name, long expectedSize, CancellationToken token = default(CancellationToken))
	{
		string text = Path.Combine(chunksDir, name);
		try
		{
			FileInfo fileInfo = new FileInfo(text);
			if (!fileInfo.Exists || fileInfo.Length != expectedSize)
			{
				return false;
			}
			return await IsValidChunkAsync(text, GetHashPrefix(name), token).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (IOException)
		{
			return false;
		}
		catch (UnauthorizedAccessException)
		{
			return false;
		}
	}

	public static string GetHashPrefix(string name)
	{
		int num = name.IndexOf('_');
		if (num < 0)
		{
			return name;
		}
		return name.Substring(0, num);
	}

	private static async Task<bool> IsValidChunkAsync(string chunkPath, string expectedHashPrefix, CancellationToken token)
	{
		_ = 1;
		try
		{
			bool result;
			await using (FileStream stream = new FileStream(chunkPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
			{
				result = (await HashUtility.XxHash64HexAsync(stream, token).ConfigureAwait(continueOnCapturedContext: false)).Equals(expectedHashPrefix, StringComparison.OrdinalIgnoreCase);
			}
			return result;
		}
		catch (IOException)
		{
			return false;
		}
		catch (UnauthorizedAccessException)
		{
			return false;
		}
	}

	private static void TryDeleteFile(string path)
	{
		try
		{
			if (File.Exists(path))
			{
				File.Delete(path);
			}
		}
		catch
		{
		}
	}
}
