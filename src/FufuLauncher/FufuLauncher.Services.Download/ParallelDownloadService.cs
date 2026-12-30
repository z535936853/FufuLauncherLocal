using System;
using System.Buffers;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Helpers;
using FufuLauncher.Models.Download;
using Microsoft.Win32.SafeHandles;

namespace FufuLauncher.Services.Download;

public sealed class ParallelDownloadService
{
	private readonly record struct ProbeResult(bool SupportsRange, long ContentLength);

	private sealed class ParallelState
	{
		public long TotalDownloaded;

		public int CompletedChunks;

		public int ActiveSegments;

		public int FailedChunks;

		public int TotalChunks;

		public Exception? LastError;

		public long LastReportTicks = Environment.TickCount64;

		public long LastReportBytes;

		public readonly object ReportLock = new object();

		public readonly object ErrorLock = new object();
	}

	private sealed record ResumeState(long TotalSize, int TotalChunks, string UrlHash, List<int> Completed);

	private const string DefaultUserAgent = "FufuLauncher/1.0";

	private const string ResumeStateSuffix = ".state.json";

	private static readonly TimeSpan StallCheckInterval = TimeSpan.FromSeconds(1.0);

	public async Task<string> DownloadAsync(string url, string destinationPath, ParallelDownloadOptions? options = null, IProgress<ParallelDownloadProgress>? progress = null, CancellationToken token = default(CancellationToken))
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(url, "url");
		ArgumentException.ThrowIfNullOrWhiteSpace(destinationPath, "destinationPath");
		ParallelDownloadOptions opt = (options ?? ParallelDownloadOptions.Default).Validate();
		using SocketsHttpHandler handler = CreateHandler(opt);
		using HttpClient client = CreateClient(handler);
		return await DownloadCoreAsync(client, url, destinationPath, opt, progress, token).ConfigureAwait(continueOnCapturedContext: false);
	}

	private async Task<string> DownloadCoreAsync(HttpClient client, string url, string destinationPath, ParallelDownloadOptions opt, IProgress<ParallelDownloadProgress>? progress, CancellationToken token)
	{
		string fullPath = Path.GetFullPath(destinationPath);
		Directory.CreateDirectory(Path.GetDirectoryName(fullPath) ?? throw new ArgumentException("Download_MissingDirectoryInPath".GetLocalized(), "destinationPath"));
		if (File.Exists(fullPath) && !opt.OverwriteExisting)
		{
			throw new DownloadFailedException(string.Format("Download_TargetExists_Format".GetLocalized(), fullPath), url, 0L, 0, DownloadFailureReason.TargetUnwritable);
		}
		string workPath = (opt.UseTemporaryFile ? (fullPath + ".part") : fullPath);
		string resumeStatePath = workPath + ".state.json";
		using CancellationTokenSource overallCts = CancellationTokenSource.CreateLinkedTokenSource(token);
		TimeSpan? overallTimeout = opt.OverallTimeout;
		if (overallTimeout.HasValue)
		{
			TimeSpan valueOrDefault = overallTimeout.GetValueOrDefault();
			if (valueOrDefault > TimeSpan.Zero)
			{
				overallCts.CancelAfter(valueOrDefault);
			}
		}
		CancellationToken ct = overallCts.Token;
		Stopwatch stopwatch = Stopwatch.StartNew();
		try
		{
			ProbeResult probeResult = await ProbeAsync(client, url, opt, ct).ConfigureAwait(continueOnCapturedContext: false);
			long totalSize = opt.ExpectedSize ?? probeResult.ContentLength;
			long? expectedSize = opt.ExpectedSize;
			if (expectedSize.HasValue)
			{
				long valueOrDefault2 = expectedSize.GetValueOrDefault();
				if (probeResult.ContentLength > 0 && probeResult.ContentLength != valueOrDefault2)
				{
					throw new DownloadFailedException(string.Format("Download_SizeMismatchExpected_Format".GetLocalized(), probeResult.ContentLength, valueOrDefault2), url, probeResult.ContentLength, 0, DownloadFailureReason.IntegrityMismatch);
				}
			}
			bool num = probeResult.SupportsRange && totalSize > opt.MinParallelFileSize && opt.MaxParallelSegments > 1;
			if (!num && !probeResult.SupportsRange && !opt.AllowRangeFallback)
			{
				throw new DownloadFailedException("Download_RangeNotSupported".GetLocalized(), url, totalSize, 0, DownloadFailureReason.RangeNotSupported);
			}
			if (!num)
			{
				await DownloadSingleThreadAsync(client, url, workPath, totalSize, opt, progress, ct).ConfigureAwait(continueOnCapturedContext: false);
			}
			else
			{
				try
				{
					await DownloadParallelAsync(client, url, workPath, totalSize, opt, progress, ct, resumeStatePath).ConfigureAwait(continueOnCapturedContext: false);
				}
				catch (DownloadFailedException ex) when (ex.Reason == DownloadFailureReason.RangeNotSupported && opt.AllowRangeFallback)
				{
					TryDelete(resumeStatePath);
					await DownloadSingleThreadAsync(client, url, workPath, totalSize, opt, progress, ct).ConfigureAwait(continueOnCapturedContext: false);
				}
			}
			long actualLength = new FileInfo(workPath).Length;
			if (totalSize > 0 && actualLength != totalSize)
			{
				throw new DownloadFailedException(string.Format("Download_ActualSizeMismatch_Format".GetLocalized(), actualLength, totalSize), url, totalSize, 0, DownloadFailureReason.IntegrityMismatch);
			}
			await VerifyHashAsync(workPath, url, opt, totalSize, ct).ConfigureAwait(continueOnCapturedContext: false);
			if (opt.UseTemporaryFile)
			{
				File.Move(workPath, fullPath, overwrite: true);
			}
			TryDelete(resumeStatePath);
			stopwatch.Stop();
			progress?.Report(new ParallelDownloadProgress
			{
				BytesDownloaded = actualLength,
				TotalBytes = ((totalSize > 0) ? totalSize : actualLength),
				BytesPerSecond = 0.0,
				CompletedChunks = 1,
				TotalChunks = 1,
				IsCompleted = true
			});
			return fullPath;
		}
		catch (OperationCanceledException) when (!token.IsCancellationRequested)
		{
			Cleanup(workPath, resumeStatePath, opt);
			throw new DownloadFailedException("Download_TimedOut".GetLocalized(), url, 0L, 0, DownloadFailureReason.TimedOut);
		}
		catch (OperationCanceledException)
		{
			Cleanup(workPath, resumeStatePath, opt);
			throw new DownloadFailedException("Download_Cancelled".GetLocalized(), url, 0L, 0, DownloadFailureReason.Cancelled);
		}
		catch (DownloadFailedException)
		{
			Cleanup(workPath, resumeStatePath, opt);
			throw;
		}
		catch (UnauthorizedAccessException ex5)
		{
			Cleanup(workPath, resumeStatePath, opt);
			throw new DownloadFailedException(string.Format("Download_TargetNotWritable_Format".GetLocalized(), ex5.Message), url, 0L, 0, DownloadFailureReason.TargetUnwritable, ex5);
		}
		catch (Exception ex6)
		{
			Cleanup(workPath, resumeStatePath, opt);
			throw new DownloadFailedException(string.Format("Download_Failed_Format".GetLocalized(), ex6.Message), url, 0L, 0, DownloadFailureReason.Unknown, ex6);
		}
	}

	public async Task<IReadOnlyList<ParallelDownloadResult>> DownloadManyAsync(IEnumerable<ParallelDownloadItem> items, ParallelDownloadOptions? options = null, IProgress<ParallelDownloadProgress>? progress = null, int maxConcurrentFiles = 3, CancellationToken token = default(CancellationToken))
	{
		ArgumentNullException.ThrowIfNull(items, "items");
		List<ParallelDownloadItem> list = items.ToList();
		ParallelDownloadResult[] results = new ParallelDownloadResult[list.Count];
		if (list.Count == 0)
		{
			return results;
		}
		ParallelDownloadOptions batchOpt = (options ?? ParallelDownloadOptions.Default).Validate();
		int val = list.Select((ParallelDownloadItem i) => (i.Options ?? batchOpt).Validate().MaxParallelSegments).DefaultIfEmpty(batchOpt.MaxParallelSegments).Max();
		int num = new int[1] { options?.MaxConnectionsPerServer ?? 0 }.Concat(list.Select((ParallelDownloadItem i) => i.Options?.MaxConnectionsPerServer ?? 0)).Max();
		ParallelDownloadOptions opt = batchOpt with
		{
			MaxConnectionsPerServer = ((num > 0) ? num : Math.Max(val, maxConcurrentFiles))
		};
		using SocketsHttpHandler handler = CreateHandler(opt);
		HttpClient client = CreateClient(handler);
		try
		{
			SemaphoreSlim gate = new SemaphoreSlim(Math.Max(maxConcurrentFiles, 1));
			try
			{
				await Task.WhenAll(list.Select((ParallelDownloadItem item, int index) => Task.Run(async delegate
				{
					try
					{
						await gate.WaitAsync(token).ConfigureAwait(continueOnCapturedContext: false);
					}
					catch (OperationCanceledException error)
					{
						results[index] = new ParallelDownloadResult(item.Url, null, error);
						return;
					}
					try
					{
						ParallelDownloadOptions opt2 = (item.Options ?? batchOpt).Validate();
						string path = await DownloadCoreAsync(client, item.Url, item.DestinationPath, opt2, progress, token).ConfigureAwait(continueOnCapturedContext: false);
						results[index] = new ParallelDownloadResult(item.Url, path, null);
					}
					catch (Exception error2)
					{
						results[index] = new ParallelDownloadResult(item.Url, null, error2);
					}
					finally
					{
						gate.Release();
					}
				})).ToArray()).ConfigureAwait(continueOnCapturedContext: false);
				return results;
			}
			finally
			{
				if (gate != null)
				{
					((IDisposable)gate).Dispose();
				}
			}
		}
		finally
		{
			if (client != null)
			{
				((IDisposable)client).Dispose();
			}
		}
	}

	private static SocketsHttpHandler CreateHandler(ParallelDownloadOptions opt)
	{
		return new SocketsHttpHandler
		{
			MaxConnectionsPerServer = opt.MaxConnectionsPerServer,
			PooledConnectionLifetime = TimeSpan.FromMinutes(5.0),
			ConnectTimeout = opt.ConnectTimeout,
			EnableMultipleHttp2Connections = true
		};
	}

	private static HttpClient CreateClient(HttpMessageHandler handler)
	{
		return new HttpClient(handler, disposeHandler: true)
		{
			Timeout = Timeout.InfiniteTimeSpan
		};
	}

	private static HttpRequestMessage CreateRequest(HttpMethod method, string url, ParallelDownloadOptions opt)
	{
		HttpRequestMessage httpRequestMessage = new HttpRequestMessage(method, url);
		httpRequestMessage.Headers.UserAgent.ParseAdd(opt.UserAgent ?? "FufuLauncher/1.0");
		httpRequestMessage.Headers.AcceptEncoding.Add(new StringWithQualityHeaderValue("identity"));
		return httpRequestMessage;
	}

	private static async Task<ProbeResult> ProbeAsync(HttpClient client, string url, ParallelDownloadOptions opt, CancellationToken ct)
	{
		using CancellationTokenSource probeCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
		probeCts.CancelAfter(opt.RequestTimeout);
		HttpResponseMessage headResp = null;
		try
		{
			using HttpRequestMessage req = CreateRequest(HttpMethod.Head, url, opt);
			headResp = await client.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, probeCts.Token).ConfigureAwait(continueOnCapturedContext: false);
			if (headResp.IsSuccessStatusCode)
			{
				return new ProbeResult(SupportsRange(headResp), headResp.Content.Headers.ContentLength.GetValueOrDefault());
			}
			HttpStatusCode statusCode = headResp.StatusCode;
			if ((statusCode != HttpStatusCode.MethodNotAllowed && statusCode != HttpStatusCode.NotImplemented) || 1 == 0)
			{
				throw new DownloadFailedException(string.Format("Download_HeadPreflightFailed_Format".GetLocalized(), (int)headResp.StatusCode, headResp.ReasonPhrase), url, 0L, 0, DownloadFailureReason.PreFlightFailed);
			}
		}
		catch (HttpRequestException ex)
		{
			throw new DownloadFailedException(string.Format("Download_HeadPreflightNetworkError_Format".GetLocalized(), ex.Message), url, 0L, 0, DownloadFailureReason.PreFlightFailed, ex);
		}
		finally
		{
			headResp?.Dispose();
		}
		using HttpRequestMessage probeReq = CreateRequest(HttpMethod.Get, url, opt);
		probeReq.Headers.Range = new RangeHeaderValue(0L, 0L);
		using HttpResponseMessage httpResponseMessage = await client.SendAsync(probeReq, HttpCompletionOption.ResponseHeadersRead, probeCts.Token).ConfigureAwait(continueOnCapturedContext: false);
		if (!httpResponseMessage.IsSuccessStatusCode)
		{
			throw new DownloadFailedException(string.Format("Download_PreflightFailed_Format".GetLocalized(), (int)httpResponseMessage.StatusCode, httpResponseMessage.ReasonPhrase), url, 0L, 0, DownloadFailureReason.PreFlightFailed);
		}
		long contentLength = httpResponseMessage.Content.Headers.ContentRange?.Length ?? httpResponseMessage.Content.Headers.ContentLength.GetValueOrDefault();
		return new ProbeResult(SupportsRange(httpResponseMessage), contentLength);
	}

	private static bool SupportsRange(HttpResponseMessage resp)
	{
		return resp.Headers.AcceptRanges?.Any((string r) => r.Equals("bytes", StringComparison.OrdinalIgnoreCase)) ?? false;
	}

	private static async Task RunStallWatchdogAsync(PeriodicTimer timer, CancellationTokenSource attemptCts, Func<long> lastProgressTicks, TimeSpan stallTimeout)
	{
		long thresholdMs = (long)stallTimeout.TotalMilliseconds;
		try
		{
			while (await timer.WaitForNextTickAsync(CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false))
			{
				if (Environment.TickCount64 - lastProgressTicks() > thresholdMs)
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
	}

	private async Task DownloadParallelAsync(HttpClient client, string url, string workPath, long totalSize, ParallelDownloadOptions opt, IProgress<ParallelDownloadProgress>? progress, CancellationToken ct, string resumeStatePath)
	{
		List<(long Start, long End)> chunks = BuildChunks(totalSize, opt);
		HashSet<int> completed = (opt.EnableResume ? LoadResumeState(resumeStatePath, url, totalSize, chunks.Count) : new HashSet<int>());
		if (completed.Count > 0 && !IsWorkFileIntact(workPath, totalSize))
		{
			completed.Clear();
			TryDelete(resumeStatePath);
		}
		long num = 0L;
		foreach (int item in completed)
		{
			num += chunks[item].End - chunks[item].Start + 1;
		}
		SafeFileHandle handle = File.OpenHandle(workPath, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.ReadWrite, FileOptions.Asynchronous, 0L);
		try
		{
			if (RandomAccess.GetLength(handle) != totalSize)
			{
				RandomAccess.SetLength(handle, totalSize);
			}
			ParallelState state = new ParallelState
			{
				TotalDownloaded = num,
				CompletedChunks = completed.Count,
				TotalChunks = chunks.Count
			};
			ConcurrentQueue<int> queue = new ConcurrentQueue<int>();
			for (int i = 0; i < chunks.Count; i++)
			{
				if (!completed.Contains(i))
				{
					queue.Enqueue(i);
				}
			}
			TokenBucketRateLimiter globalLimiter = new TokenBucketRateLimiter(opt.MaxBytesPerSecond);
			object resumeLock = new object();
			CancellationTokenSource parallelAbort = CancellationTokenSource.CreateLinkedTokenSource(ct);
			try
			{
				List<Task> list = new List<Task>(opt.MaxParallelSegments);
				for (int j = 0; j < opt.MaxParallelSegments; j++)
				{
					TokenBucketRateLimiter segmentLimiter = new TokenBucketRateLimiter(opt.MaxBytesPerSecondPerSegment);
					list.Add(Task.Run(async delegate
					{
						Interlocked.Increment(ref state.ActiveSegments);
						try
						{
							int index;
							while (queue.TryDequeue(out index))
							{
								parallelAbort.Token.ThrowIfCancellationRequested();
								var (start, end) = chunks[index];
								try
								{
									await DownloadChunkAsync(client, url, start, end, handle, parallelAbort.Token, state, totalSize, opt, progress, globalLimiter, segmentLimiter).ConfigureAwait(continueOnCapturedContext: false);
									Interlocked.Increment(ref state.CompletedChunks);
									if (opt.EnableResume)
									{
										lock (resumeLock)
										{
											completed.Add(index);
											SaveResumeState(resumeStatePath, url, totalSize, chunks.Count, completed);
										}
									}
								}
								catch (DownloadFailedException ex5) when (ex5.Reason == DownloadFailureReason.RangeNotSupported)
								{
									lock (state.ErrorLock)
									{
										state.LastError = ex5;
									}
									Interlocked.Increment(ref state.FailedChunks);
									parallelAbort.Cancel();
									throw;
								}
								catch (OperationCanceledException)
								{
									throw;
								}
								catch (Exception lastError3)
								{
									Interlocked.Increment(ref state.FailedChunks);
									lock (state.ErrorLock)
									{
										state.LastError = lastError3;
									}
								}
							}
						}
						finally
						{
							Interlocked.Decrement(ref state.ActiveSegments);
						}
					}, CancellationToken.None));
				}
				try
				{
					await Task.WhenAll(list).ConfigureAwait(continueOnCapturedContext: false);
				}
				catch (DownloadFailedException ex) when (ex.Reason == DownloadFailureReason.RangeNotSupported)
				{
					throw;
				}
				catch (OperationCanceledException) when (ct.IsCancellationRequested)
				{
					throw;
				}
				catch (OperationCanceledException)
				{
					Exception lastError;
					lock (state.ErrorLock)
					{
						lastError = state.LastError;
					}
					if (lastError is DownloadFailedException { Reason: DownloadFailureReason.RangeNotSupported } ex4)
					{
						throw ex4;
					}
					throw;
				}
				if (Volatile.Read(in state.FailedChunks) > 0)
				{
					ct.ThrowIfCancellationRequested();
					Exception lastError2;
					lock (state.ErrorLock)
					{
						lastError2 = state.LastError;
					}
					int num2 = Volatile.Read(in state.FailedChunks);
					throw new DownloadFailedException(string.Format("Download_ChunksFailed_Format".GetLocalized(), num2) + ((lastError2 != null) ? $"（{lastError2.GetType().Name}: {lastError2.Message}）" : ""), url, totalSize, num2, DownloadFailureReason.ChunksFailed, lastError2)
					{
						BytesDownloaded = Interlocked.Read(in state.TotalDownloaded)
					};
				}
				if (opt.EnableResume)
				{
					TryDelete(resumeStatePath);
				}
			}
			finally
			{
				if (parallelAbort != null)
				{
					((IDisposable)parallelAbort).Dispose();
				}
			}
		}
		finally
		{
			if (handle != null)
			{
				((IDisposable)handle).Dispose();
			}
		}
	}

	private static List<(long Start, long End)> BuildChunks(long totalSize, ParallelDownloadOptions opt)
	{
		int num = Math.Max(opt.MaxParallelSegments * opt.ChunkMultiplier, 1);
		long num2 = totalSize / num;
		if (num2 < opt.MinChunkSize)
		{
			num = (int)Math.Max(totalSize / opt.MinChunkSize, 1L);
			num2 = totalSize / num;
		}
		num = Math.Max(num, 1);
		List<(long, long)> list = new List<(long, long)>(num);
		for (int i = 0; i < num; i++)
		{
			long num3 = i * num2;
			long item = ((i == num - 1) ? (totalSize - 1) : (num3 + num2 - 1));
			list.Add((num3, item));
		}
		return list;
	}

	private static async Task DownloadChunkAsync(HttpClient client, string url, long start, long end, SafeFileHandle handle, CancellationToken ct, ParallelState state, long totalSize, ParallelDownloadOptions opt, IProgress<ParallelDownloadProgress>? progress, TokenBucketRateLimiter globalLimiter, TokenBucketRateLimiter segmentLimiter)
	{
		long chunkSize = end - start + 1;
		Exception lastError = null;
		for (int attempt = 0; attempt <= opt.MaxRetries; attempt++)
		{
			ct.ThrowIfCancellationRequested();
			using CancellationTokenSource attemptCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
			long lastProgressTicks = Environment.TickCount64;
			long writtenThisAttempt = 0L;
			PeriodicTimer stallTimer = null;
			Task watchdog = null;
			byte[] buffer = ArrayPool<byte>.Shared.Rent(opt.BufferSize);
			try
			{
				_ = 6;
				try
				{
					using HttpRequestMessage req = CreateRequest(HttpMethod.Get, url, opt);
					req.Headers.Range = new RangeHeaderValue(start, end);
					using CancellationTokenSource sendCts = CancellationTokenSource.CreateLinkedTokenSource(attemptCts.Token);
					if (opt.RequestTimeout > TimeSpan.Zero)
					{
						sendCts.CancelAfter(opt.RequestTimeout);
					}
					HttpResponseMessage httpResponseMessage;
					try
					{
						httpResponseMessage = await client.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, sendCts.Token).ConfigureAwait(continueOnCapturedContext: false);
					}
					catch (OperationCanceledException) when (!ct.IsCancellationRequested)
					{
						throw new IOException(string.Format("Download_ConnectOrQueueTimeout_Format".GetLocalized(), opt.RequestTimeout.TotalSeconds));
					}
					using (httpResponseMessage)
					{
						if (httpResponseMessage.StatusCode == HttpStatusCode.OK)
						{
							throw new DownloadFailedException("Download_ServerIgnoredRange".GetLocalized(), url, totalSize, 1, DownloadFailureReason.RangeNotSupported);
						}
						httpResponseMessage.EnsureSuccessStatusCode();
						ContentRangeHeaderValue contentRange = httpResponseMessage.Content.Headers.ContentRange;
						if (contentRange == null || contentRange.From != start || contentRange.To != end)
						{
							throw new DownloadFailedException(string.Format("Download_RangeMismatch_Format".GetLocalized(), start, end, (contentRange == null) ? "Download_MissingContentRangeHeader".GetLocalized() : $"[{contentRange.From}-{contentRange.To}]"), url, totalSize, 1, DownloadFailureReason.RangeNotSupported);
						}
						await using Stream stream = await httpResponseMessage.Content.ReadAsStreamAsync(attemptCts.Token).ConfigureAwait(continueOnCapturedContext: false);
						if (opt.StallTimeout > TimeSpan.Zero)
						{
							stallTimer = new PeriodicTimer(StallCheckInterval);
							watchdog = RunStallWatchdogAsync(stallTimer, attemptCts, () => Volatile.Read(in lastProgressTicks), opt.StallTimeout);
						}
						long writePos = start;
						long written = 0L;
						while (true)
						{
							int read = await stream.ReadAsync(buffer.AsMemory(0, opt.BufferSize), attemptCts.Token).ConfigureAwait(continueOnCapturedContext: false);
							if (read <= 0)
							{
								break;
							}
							await globalLimiter.AcquireAsync(read, attemptCts.Token).ConfigureAwait(continueOnCapturedContext: false);
							await segmentLimiter.AcquireAsync(read, attemptCts.Token).ConfigureAwait(continueOnCapturedContext: false);
							Volatile.Write(ref lastProgressTicks, Environment.TickCount64);
							await RandomAccess.WriteAsync(handle, buffer.AsMemory(0, read), writePos, attemptCts.Token).ConfigureAwait(continueOnCapturedContext: false);
							writePos += read;
							written += read;
							writtenThisAttempt += read;
							Interlocked.Add(ref state.TotalDownloaded, read);
							ReportProgress(state, totalSize, opt, progress);
						}
						if (written < chunkSize)
						{
							throw new IOException(string.Format("Download_ChunkIncomplete_Format".GetLocalized(), chunkSize, written));
						}
					}
					goto end_IL_0156;
					IL_08b6:
					goto end_IL_00de;
					end_IL_0156:;
				}
				catch (OperationCanceledException) when (!ct.IsCancellationRequested)
				{
					lastError = new DownloadFailedException("Download_ChunkStalled".GetLocalized(), url, totalSize, 1, DownloadFailureReason.Stalled);
					goto end_IL_00de;
				}
				catch (OperationCanceledException)
				{
					throw;
				}
				catch (DownloadFailedException)
				{
					throw;
				}
				catch (Exception ex5)
				{
					lastError = ex5;
					goto end_IL_00de;
				}
				return;
				end_IL_00de:;
			}
			finally
			{
				ArrayPool<byte>.Shared.Return(buffer);
				stallTimer?.Dispose();
				if (watchdog != null)
				{
					try
					{
						await watchdog.ConfigureAwait(continueOnCapturedContext: false);
					}
					catch
					{
					}
				}
			}
			if (writtenThisAttempt > 0)
			{
				Interlocked.Add(ref state.TotalDownloaded, -writtenThisAttempt);
			}
			if (attempt < opt.MaxRetries)
			{
				await Task.Delay(TimeSpan.FromMilliseconds(Math.Min(opt.RetryBaseDelay.TotalMilliseconds * Math.Pow(2.0, attempt), opt.RetryMaxDelay.TotalMilliseconds)), ct).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		throw new IOException(string.Format("Download_ChunkRetryFailed_Format".GetLocalized(), start, end, opt.MaxRetries), lastError);
	}

	private static void ReportProgress(ParallelState state, long totalSize, ParallelDownloadOptions opt, IProgress<ParallelDownloadProgress>? progress)
	{
		if (progress == null)
		{
			return;
		}
		long tickCount = Environment.TickCount64;
		bool flag = false;
		double bytesPerSecond = 0.0;
		long num = 0L;
		lock (state.ReportLock)
		{
			double num2 = (double)(tickCount - state.LastReportTicks) / 1000.0;
			if (num2 >= opt.ProgressReportInterval.TotalSeconds)
			{
				num = Interlocked.Read(in state.TotalDownloaded);
				bytesPerSecond = (double)(num - state.LastReportBytes) / num2;
				state.LastReportBytes = num;
				state.LastReportTicks = tickCount;
				flag = true;
			}
		}
		if (flag)
		{
			progress.Report(new ParallelDownloadProgress
			{
				BytesDownloaded = num,
				TotalBytes = totalSize,
				BytesPerSecond = bytesPerSecond,
				CompletedChunks = Volatile.Read(in state.CompletedChunks),
				TotalChunks = state.TotalChunks,
				ActiveSegments = Volatile.Read(in state.ActiveSegments)
			});
		}
	}

	private static async Task VerifyHashAsync(string path, string url, ParallelDownloadOptions opt, long totalSize, CancellationToken ct)
	{
		if (opt.HashAlgorithm == DownloadHashAlgorithm.None || string.IsNullOrWhiteSpace(opt.ExpectedHash))
		{
			return;
		}
		string actual;
		if (opt.HashAlgorithm == DownloadHashAlgorithm.Md5)
		{
			actual = await HashUtility.Md5FileAsync(path, ct).ConfigureAwait(continueOnCapturedContext: false);
		}
		else
		{
			await using FileStream stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite, 81920, useAsync: true);
			actual = await HashUtility.XxHash64HexAsync(stream, ct).ConfigureAwait(continueOnCapturedContext: false);
		}
		if (actual.Equals(opt.ExpectedHash, StringComparison.OrdinalIgnoreCase))
		{
			return;
		}
		throw new DownloadFailedException(string.Format("Download_HashVerifyFailed_Format".GetLocalized(), actual, opt.ExpectedHash), url, totalSize, 0, DownloadFailureReason.IntegrityMismatch);
	}

	private static bool IsWorkFileIntact(string workPath, long totalSize)
	{
		try
		{
			FileInfo fileInfo = new FileInfo(workPath);
			return fileInfo.Exists && fileInfo.Length == totalSize;
		}
		catch (Exception)
		{
			return false;
		}
	}

	private static string ComputeUrlHash(string url)
	{
		return HashUtility.Md5Bytes(Encoding.UTF8.GetBytes(url));
	}

	private static HashSet<int> LoadResumeState(string statePath, string url, long totalSize, int totalChunks)
	{
		try
		{
			if (!File.Exists(statePath))
			{
				return new HashSet<int>();
			}
			ResumeState resumeState = JsonSerializer.Deserialize<ResumeState>(File.ReadAllText(statePath));
			if (resumeState == null || resumeState.TotalSize != totalSize || resumeState.TotalChunks != totalChunks || !string.Equals(resumeState.UrlHash, ComputeUrlHash(url), StringComparison.OrdinalIgnoreCase))
			{
				return new HashSet<int>();
			}
			return new HashSet<int>(resumeState.Completed.Where((int i) => i >= 0 && i < totalChunks));
		}
		catch (Exception)
		{
			return new HashSet<int>();
		}
	}

	private static void SaveResumeState(string statePath, string url, long totalSize, int totalChunks, HashSet<int> completed)
	{
		try
		{
			ResumeState value = new ResumeState(totalSize, totalChunks, ComputeUrlHash(url), completed.OrderBy((int i) => i).ToList());
			File.WriteAllText(statePath, JsonSerializer.Serialize(value));
		}
		catch (Exception)
		{
		}
	}

	private static void Cleanup(string workPath, string resumeStatePath, ParallelDownloadOptions opt)
	{
		if (!opt.EnableResume)
		{
			if (opt.DeleteOnFailure && opt.UseTemporaryFile)
			{
				TryDelete(workPath);
			}
			if (opt.DeleteOnFailure)
			{
				TryDelete(resumeStatePath);
			}
		}
	}

	private static void TryDelete(string path)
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

	private static async Task DownloadSingleThreadAsync(HttpClient client, string url, string workPath, long totalSize, ParallelDownloadOptions opt, IProgress<ParallelDownloadProgress>? progress, CancellationToken ct)
	{
		using CancellationTokenSource attemptCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
		long lastProgressTicks = Environment.TickCount64;
		PeriodicTimer stallTimer = null;
		Task watchdog = null;
		try
		{
			_ = 7;
			try
			{
				using HttpRequestMessage req = CreateRequest(HttpMethod.Get, url, opt);
				using CancellationTokenSource sendCts = CancellationTokenSource.CreateLinkedTokenSource(attemptCts.Token);
				if (opt.RequestTimeout > TimeSpan.Zero)
				{
					sendCts.CancelAfter(opt.RequestTimeout);
				}
				HttpResponseMessage httpResponseMessage;
				try
				{
					httpResponseMessage = await client.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, sendCts.Token).ConfigureAwait(continueOnCapturedContext: false);
				}
				catch (OperationCanceledException) when (!ct.IsCancellationRequested)
				{
					throw new DownloadFailedException(string.Format("Download_ConnectOrQueueTimeout_Format".GetLocalized(), opt.RequestTimeout.TotalSeconds), url, totalSize, 0, DownloadFailureReason.TimedOut);
				}
				using (httpResponseMessage)
				{
					httpResponseMessage.EnsureSuccessStatusCode();
					await using Stream source = await httpResponseMessage.Content.ReadAsStreamAsync(attemptCts.Token).ConfigureAwait(continueOnCapturedContext: false);
					await using FileStream destination = new FileStream(workPath, FileMode.Create, FileAccess.Write, FileShare.None, opt.BufferSize, useAsync: true);
					if (opt.StallTimeout > TimeSpan.Zero)
					{
						stallTimer = new PeriodicTimer(StallCheckInterval);
						watchdog = RunStallWatchdogAsync(stallTimer, attemptCts, () => Volatile.Read(in lastProgressTicks), opt.StallTimeout);
					}
					TokenBucketRateLimiter limiter = new TokenBucketRateLimiter(opt.MaxBytesPerSecond);
					byte[] buffer = ArrayPool<byte>.Shared.Rent(opt.BufferSize);
					long downloaded = 0L;
					long lastReportTicks = Environment.TickCount64;
					long lastBytes = 0L;
					try
					{
						while (true)
						{
							int read = await source.ReadAsync(buffer.AsMemory(0, opt.BufferSize), attemptCts.Token).ConfigureAwait(continueOnCapturedContext: false);
							if (read <= 0)
							{
								break;
							}
							await limiter.AcquireAsync(read, attemptCts.Token).ConfigureAwait(continueOnCapturedContext: false);
							Volatile.Write(ref lastProgressTicks, Environment.TickCount64);
							await destination.WriteAsync(buffer.AsMemory(0, read), attemptCts.Token).ConfigureAwait(continueOnCapturedContext: false);
							downloaded += read;
							long tickCount = Environment.TickCount64;
							double num = (double)(tickCount - lastReportTicks) / 1000.0;
							if (num >= opt.ProgressReportInterval.TotalSeconds)
							{
								progress?.Report(new ParallelDownloadProgress
								{
									BytesDownloaded = downloaded,
									TotalBytes = totalSize,
									BytesPerSecond = (double)(downloaded - lastBytes) / num,
									TotalChunks = 1,
									ActiveSegments = 1
								});
								lastBytes = downloaded;
								lastReportTicks = tickCount;
							}
						}
						await destination.FlushAsync(attemptCts.Token).ConfigureAwait(continueOnCapturedContext: false);
					}
					finally
					{
						ArrayPool<byte>.Shared.Return(buffer);
					}
				}
			}
			catch (OperationCanceledException) when (!ct.IsCancellationRequested)
			{
				throw new DownloadFailedException("Download_SingleThreadStalled".GetLocalized(), url, totalSize, 0, DownloadFailureReason.Stalled);
			}
		}
		finally
		{
			stallTimer?.Dispose();
			if (watchdog != null)
			{
				try
				{
					await watchdog.ConfigureAwait(continueOnCapturedContext: false);
				}
				catch
				{
				}
			}
		}
	}
}
