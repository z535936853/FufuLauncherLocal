using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Helpers;
using FufuLauncher.Models.GameServer;
using FufuLauncher.Services.GameServer;
using ProtoBuf;
using ZstdSharp;

namespace FufuLauncher.Services;

public class GenshinDownloader
{
	private readonly SophonBuildClient _sophonBuildClient;

	private readonly ChunkDownloader _chunkDownloader;

	private readonly GameServerScheme _scheme;

	private long _lastReportTicks;

	public event Action<string>? Log;

	public event Action<long, long, int, int>? ProgressChanged;

	public event Action<string>? ErrorOccurred;

	public GenshinDownloader(SophonBuildClient sophonBuildClient, ChunkDownloader chunkDownloader, GameServerScheme scheme)
	{
		_sophonBuildClient = sophonBuildClient;
		_chunkDownloader = chunkDownloader;
		_scheme = scheme;
	}

	public async Task StartDownloadAsync(string installPath, string lang, bool downloadBaseGame, int maxThreads, CancellationToken token, GameServerDownloadMonitor? downloadMonitor = null)
	{
		try
		{
			using (await GameServerOperation.EnterAsync(installPath, token, requireClosed: false).ConfigureAwait(continueOnCapturedContext: false))
			{
				this.Log?.Invoke("Download_Connecting".GetLocalized());
				using JsonDocument buildDoc = await _sophonBuildClient.GetBuildDocumentAsync(_scheme, isPreDownload: false, token).ConfigureAwait(continueOnCapturedContext: false);
				JsonElement property = buildDoc.RootElement.GetProperty("data");
				JsonElement manifestsProp = property.GetProperty("manifests");
				string versionTag = property.GetProperty("tag").GetString();
				List<string> list = new List<string>();
				if (downloadBaseGame)
				{
					list.Add("game");
				}
				else
				{
					this.Log?.Invoke("Download_VoiceOnly".GetLocalized());
				}
				list.Add(lang);
				ConcurrentBag<(FileEntry File, string UrlPrefix)> filesToProcess = new ConcurrentBag<(FileEntry, string)>();
				foreach (string item in list)
				{
					JsonElement jsonElement = default(JsonElement);
					foreach (JsonElement item2 in manifestsProp.EnumerateArray())
					{
						if (item2.GetProperty("matching_field").GetString() == item)
						{
							jsonElement = item2;
							break;
						}
					}
					if (jsonElement.ValueKind == JsonValueKind.Undefined)
					{
						continue;
					}
					string text = jsonElement.GetProperty("manifest").GetProperty("id").GetString();
					JsonElement value;
					string expectedMd5Hex = ((jsonElement.GetProperty("manifest").TryGetProperty("checksum", out value) && value.ValueKind == JsonValueKind.String) ? value.GetString() : string.Empty);
					string text2 = jsonElement.GetProperty("manifest_download").GetProperty("url_prefix").GetString();
					string chunkDownloadPrefix = jsonElement.GetProperty("chunk_download").GetProperty("url_prefix").GetString();
					this.Log?.Invoke(string.Format("Download_FetchingManifest".GetLocalized(), item));
					using MemoryStream source = new MemoryStream(await _sophonBuildClient.DownloadAndDecompressAsync(text2 + "/" + text, expectedMd5Hex, token).ConfigureAwait(continueOnCapturedContext: false));
					foreach (FileEntry file in Serializer.Deserialize<Manifest>(source).Files)
					{
						filesToProcess.Add((file, chunkDownloadPrefix));
					}
				}
				int totalFiles = filesToProcess.Count;
				long totalBytes = filesToProcess.Sum<(FileEntry, string)>(((FileEntry File, string UrlPrefix) f) => f.File.Size);
				int processedFiles = 0;
				long processedBytes = 0L;
				ConcurrentBag<string> failedFiles = new ConcurrentBag<string>();
				this.Log?.Invoke(string.Format("Download_TaskStart".GetLocalized(), totalFiles, FormatSize(totalBytes)));
				string stagingPath = Path.Combine(installPath, "staging");
				if (!Directory.Exists(stagingPath))
				{
					Directory.CreateDirectory(stagingPath);
				}
				ParallelOptions parallelOptions = new ParallelOptions
				{
					MaxDegreeOfParallelism = maxThreads,
					CancellationToken = token
				};
				Action<long> onBytesTransferred = ((downloadMonitor == null) ? null : new Action<long>(downloadMonitor.AddBytes));
				await Parallel.ForEachAsync<(FileEntry, string)>(filesToProcess, parallelOptions, async delegate((FileEntry File, string UrlPrefix) item, CancellationToken ct)
				{
					if (!item.File.IsFolder)
					{
						string localPath = Path.Combine(stagingPath, item.File.Path);
						Action<int> onProgress = delegate(int size)
						{
							long downloaded = Interlocked.Add(ref processedBytes, size);
							ReportProgress(downloaded, totalBytes, processedFiles, totalFiles);
						};
						if (!(await ProcessFileAsync(item.File, item.UrlPrefix, localPath, onProgress, onBytesTransferred, ct)))
						{
							failedFiles.Add(item.File.Path);
							this.Log?.Invoke(string.Format("Download_FileUnfixable".GetLocalized(), item.File.Path));
						}
						Interlocked.Increment(ref processedFiles);
						ReportProgress(Interlocked.Read(in processedBytes), totalBytes, processedFiles, totalFiles, force: true);
					}
				});
				if (!failedFiles.IsEmpty)
				{
					throw new InvalidOperationException(string.Format("Download_FileFailed".GetLocalized(), failedFiles.Count));
				}
				this.Log?.Invoke("Download_MovingFiles".GetLocalized());
				MoveFilesRecursively(new DirectoryInfo(stagingPath), new DirectoryInfo(installPath));
				try
				{
					Directory.Delete(stagingPath, recursive: true);
				}
				catch
				{
				}
				string path = Path.Combine(installPath, "gid_ver");
				string configPath = Path.Combine(installPath, "config.ini");
				await File.WriteAllTextAsync(path, versionTag, token);
				if (File.Exists(configPath))
				{
					new IniFile(configPath).WriteValue("General", "game_version", versionTag);
				}
				else
				{
					string contents = $"[General]\ngame_version={versionTag}\nchannel={_scheme.Channel}\nsub_channel={_scheme.SubChannel}\ncps={_scheme.Cps}\n";
					await File.WriteAllTextAsync(configPath, contents, token);
				}
				this.Log?.Invoke("Download_AllDone".GetLocalized());
			}
		}
		catch (OperationCanceledException)
		{
			this.Log?.Invoke("Download_UserCancelled".GetLocalized());
			throw;
		}
		catch (Exception ex2)
		{
			this.ErrorOccurred?.Invoke(ex2.Message);
			throw;
		}
	}

	private async Task<bool> ProcessFileAsync(FileEntry file, string urlPrefix, string localPath, Action<int> onProgress, Action<long>? onBytesTransferred, CancellationToken token)
	{
		_ = 2;
		try
		{
			string directoryName = Path.GetDirectoryName(localPath);
			if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			if (File.Exists(localPath))
			{
				if (new FileInfo(localPath).Length == file.Size && (await ComputeFileMd5Async(localPath, token)).Equals(file.Checksum, StringComparison.OrdinalIgnoreCase))
				{
					onProgress?.Invoke((int)file.Size);
					return true;
				}
				File.Delete(localPath);
			}
			using (FileStream fs = new FileStream(localPath, FileMode.Create, FileAccess.Write, FileShare.None))
			{
				foreach (Chunk chunk in file.Chunks)
				{
					token.ThrowIfCancellationRequested();
					long num = await DownloadAndDecompressChunkAsync(urlPrefix + "/" + chunk.Id, fs, chunk.CompressedSize, onBytesTransferred, token);
					onProgress?.Invoke((int)num);
				}
			}
			string text = await ComputeFileMd5Async(localPath, token);
			if (!text.Equals(file.Checksum, StringComparison.OrdinalIgnoreCase))
			{
				this.Log?.Invoke(string.Format("Download_VerifyFailed".GetLocalized(), file.Path, file.Checksum, text));
				if (File.Exists(localPath))
				{
					File.Delete(localPath);
				}
				return false;
			}
			return true;
		}
		catch (OperationCanceledException)
		{
			throw;
		}
		catch (Exception ex2)
		{
			this.Log?.Invoke(string.Format("Download_FileException".GetLocalized(), file.Path, ex2.Message));
			return false;
		}
	}

	private async Task<long> DownloadAndDecompressChunkAsync(string url, Stream target, int compressedSize, Action<long>? onBytesTransferred, CancellationToken token)
	{
		string tempPath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.zst");
		try
		{
			await _chunkDownloader.DownloadFileAsync(url, tempPath, compressedSize, null, token, onBytesTransferred).ConfigureAwait(continueOnCapturedContext: false);
			using FileStream compressedStream = new FileStream(tempPath, FileMode.Open, FileAccess.Read, FileShare.None, 81920, useAsync: true);
			using DecompressionStream decompressor = new DecompressionStream(compressedStream);
			byte[] buffer = new byte[81920];
			long total = 0L;
			while (true)
			{
				int read = await decompressor.ReadAsync(buffer, token).ConfigureAwait(continueOnCapturedContext: false);
				if (read <= 0)
				{
					break;
				}
				await target.WriteAsync(buffer.AsMemory(0, read), token).ConfigureAwait(continueOnCapturedContext: false);
				total += read;
			}
			return total;
		}
		finally
		{
			try
			{
				if (File.Exists(tempPath))
				{
					File.Delete(tempPath);
				}
			}
			catch
			{
			}
		}
	}

	private async Task<string> ComputeFileMd5Async(string filePath, CancellationToken token)
	{
		using MD5 md5 = MD5.Create();
		using FileStream stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read, 8192, useAsync: true);
		return BitConverter.ToString(await md5.ComputeHashAsync(stream, token)).Replace("-", "").ToLower();
	}

	private void ReportProgress(long downloaded, long total, int filesDone, int filesTotal, bool force = false)
	{
		long ticks = DateTime.UtcNow.Ticks;
		if (force || ticks - _lastReportTicks > 1000000)
		{
			_lastReportTicks = ticks;
			this.ProgressChanged?.Invoke(downloaded, total, filesDone, filesTotal);
		}
	}

	private void MoveFilesRecursively(DirectoryInfo source, DirectoryInfo target)
	{
		if (!target.Exists)
		{
			target.Create();
		}
		FileInfo[] files = source.GetFiles();
		foreach (FileInfo fileInfo in files)
		{
			string text = Path.Combine(target.FullName, fileInfo.Name);
			if (File.Exists(text))
			{
				File.Delete(text);
			}
			fileInfo.MoveTo(text);
		}
		DirectoryInfo[] directories = source.GetDirectories();
		foreach (DirectoryInfo directoryInfo in directories)
		{
			MoveFilesRecursively(directoryInfo, target.CreateSubdirectory(directoryInfo.Name));
		}
	}

	private string FormatSize(long bytes)
	{
		return $"{(double)bytes / 1024.0 / 1024.0:F2} MB";
	}
}
