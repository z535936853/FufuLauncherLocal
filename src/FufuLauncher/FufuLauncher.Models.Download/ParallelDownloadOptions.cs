using System;
using System.Runtime.CompilerServices;
using FufuLauncher.Helpers;

namespace FufuLauncher.Models.Download;

public sealed record ParallelDownloadOptions
{
	public int MaxParallelSegments { get; init; } = 8;

	public int ChunkMultiplier { get; init; } = 4;

	public long MinChunkSize { get; init; } = 131072L;

	public long MinParallelFileSize { get; init; } = 1048576L;

	public int MaxConnectionsPerServer { get; init; }

	public long MaxBytesPerSecond { get; init; }

	public long MaxBytesPerSecondPerSegment { get; init; }

	public int MaxRetries { get; init; } = 3;

	public TimeSpan RetryBaseDelay { get; init; } = TimeSpan.FromSeconds(1.0);

	public TimeSpan RetryMaxDelay { get; init; } = TimeSpan.FromSeconds(30.0);

	public TimeSpan ConnectTimeout { get; init; } = TimeSpan.FromSeconds(15.0);

	public TimeSpan RequestTimeout { get; init; } = TimeSpan.FromSeconds(30.0);

	public TimeSpan StallTimeout { get; init; } = TimeSpan.FromSeconds(30.0);

	public TimeSpan? OverallTimeout { get; init; }

	public string? ExpectedHash { get; init; }

	public DownloadHashAlgorithm HashAlgorithm { get; init; }

	public long? ExpectedSize { get; init; }

	public bool AllowRangeFallback { get; init; } = true;

	public bool UseTemporaryFile { get; init; } = true;

	public bool OverwriteExisting { get; init; } = true;

	public bool EnableResume { get; init; }

	public bool DeleteOnFailure { get; init; } = true;

	public string? UserAgent { get; init; }

	public int BufferSize { get; init; } = 81920;

	public TimeSpan ProgressReportInterval { get; init; } = TimeSpan.FromMilliseconds(500.0);

	public static ParallelDownloadOptions Default { get; } = new ParallelDownloadOptions();

	public static ParallelDownloadOptions Conservative { get; } = new ParallelDownloadOptions
	{
		MaxParallelSegments = 4,
		MaxBytesPerSecond = 2097152L
	};

	public static ParallelDownloadOptions Balanced { get; } = new ParallelDownloadOptions
	{
		MaxParallelSegments = 8,
		MaxBytesPerSecond = 5242880L
	};

	public static ParallelDownloadOptions Aggressive { get; } = new ParallelDownloadOptions
	{
		MaxParallelSegments = 16,
		ChunkMultiplier = 6,
		MinChunkSize = 262144L
	};

	public static ParallelDownloadOptions LowBandwidth { get; } = new ParallelDownloadOptions
	{
		MaxParallelSegments = 2,
		MaxBytesPerSecond = 262144L,
		MaxBytesPerSecondPerSegment = 131072L
	};

	public const int MinSegments = 1;

	public const int MaxSegments = 32;

	public ParallelDownloadOptions Validate()
	{
		ParallelDownloadOptions parallelDownloadOptions = this with
		{
			MaxParallelSegments = Math.Clamp(MaxParallelSegments, 1, 32),
			ChunkMultiplier = Math.Clamp(ChunkMultiplier, 1, 16),
			MinChunkSize = Math.Max(MinChunkSize, 16384L),
			BufferSize = Math.Clamp(BufferSize, 4096, 1048576),
			MaxRetries = Math.Max(MaxRetries, 0),
			RetryBaseDelay = ((RetryBaseDelay < TimeSpan.Zero) ? TimeSpan.Zero : RetryBaseDelay),
			MinParallelFileSize = Math.Max(MinParallelFileSize, 0L),
			MaxBytesPerSecond = Math.Max(MaxBytesPerSecond, 0L),
			MaxBytesPerSecondPerSegment = Math.Max(MaxBytesPerSecondPerSegment, 0L),
			StallTimeout = ((StallTimeout < TimeSpan.Zero) ? TimeSpan.Zero : StallTimeout),
			ProgressReportInterval = ((ProgressReportInterval < TimeSpan.FromMilliseconds(50.0)) ? TimeSpan.FromMilliseconds(50.0) : ProgressReportInterval)
		};
		if (parallelDownloadOptions.RetryMaxDelay < parallelDownloadOptions.RetryBaseDelay)
		{
			parallelDownloadOptions = parallelDownloadOptions with
			{
				RetryMaxDelay = parallelDownloadOptions.RetryBaseDelay
			};
		}
		if (parallelDownloadOptions.MaxConnectionsPerServer <= 0)
		{
			parallelDownloadOptions = parallelDownloadOptions with
			{
				MaxConnectionsPerServer = Math.Max(parallelDownloadOptions.MaxParallelSegments, 8)
			};
		}
		if (parallelDownloadOptions.HashAlgorithm != DownloadHashAlgorithm.None && string.IsNullOrWhiteSpace(parallelDownloadOptions.ExpectedHash))
		{
			throw new ArgumentException("Download_HashAlgorithmWithoutExpectedHash".GetLocalized(), "ExpectedHash");
		}
		long? expectedSize = parallelDownloadOptions.ExpectedSize;
		if (expectedSize.HasValue && expectedSize.GetValueOrDefault() <= 0)
		{
			parallelDownloadOptions = parallelDownloadOptions with
			{
				ExpectedSize = null
			};
		}
		return parallelDownloadOptions;
	}

	[CompilerGenerated]
	private ParallelDownloadOptions(ParallelDownloadOptions original)
	{
		MaxParallelSegments = original.MaxParallelSegments;
		ChunkMultiplier = original.ChunkMultiplier;
		MinChunkSize = original.MinChunkSize;
		MinParallelFileSize = original.MinParallelFileSize;
		MaxConnectionsPerServer = original.MaxConnectionsPerServer;
		MaxBytesPerSecond = original.MaxBytesPerSecond;
		MaxBytesPerSecondPerSegment = original.MaxBytesPerSecondPerSegment;
		MaxRetries = original.MaxRetries;
		RetryBaseDelay = original.RetryBaseDelay;
		RetryMaxDelay = original.RetryMaxDelay;
		ConnectTimeout = original.ConnectTimeout;
		RequestTimeout = original.RequestTimeout;
		StallTimeout = original.StallTimeout;
		OverallTimeout = original.OverallTimeout;
		ExpectedHash = original.ExpectedHash;
		HashAlgorithm = original.HashAlgorithm;
		ExpectedSize = original.ExpectedSize;
		AllowRangeFallback = original.AllowRangeFallback;
		UseTemporaryFile = original.UseTemporaryFile;
		OverwriteExisting = original.OverwriteExisting;
		EnableResume = original.EnableResume;
		DeleteOnFailure = original.DeleteOnFailure;
		UserAgent = original.UserAgent;
		BufferSize = original.BufferSize;
		ProgressReportInterval = original.ProgressReportInterval;
	}

	public ParallelDownloadOptions()
	{
	}
}
