using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace FufuLauncher.Helpers;

internal static class ProofOfWorkSolver
{
	private const int HashLength = 32;

	private const int NonceBufferLength = 20;

	private const int MaxDifficulty = 48;

	public static long? Solve(string challengeId, long expiresAt, int difficulty, TimeSpan timeout, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (difficulty <= 0)
		{
			return 0L;
		}
		if (difficulty > 48)
		{
			return null;
		}
		byte[] prefix = Encoding.UTF8.GetBytes($"{challengeId}:{expiresAt}:");
		int workers = Math.Clamp(Environment.ProcessorCount, 1, 8);
		long num = ((difficulty >= 30) ? long.MaxValue : (1L << difficulty + 12));
		long perWorkerBudget = Math.Max(2000000L, num / workers);
		DateTime deadline = DateTime.UtcNow + timeout;
		long[] result = new long[1] { -1L };
		Task[] array = new Task[workers];
		for (int i = 0; i < workers; i++)
		{
			long start = i;
			array[i] = Task.Run(delegate
			{
				SearchWorker(prefix, difficulty, start, workers, perWorkerBudget, deadline, result, cancellationToken);
			}, CancellationToken.None);
		}
		try
		{
			Task.WaitAll(array);
		}
		catch (AggregateException)
		{
		}
		long num2 = Volatile.Read(in result[0]);
		if (num2 < 0)
		{
			return null;
		}
		return num2;
	}

	private static void SearchWorker(byte[] prefix, int difficulty, long start, int stride, long budget, DateTime deadline, long[] result, CancellationToken cancellationToken)
	{
		byte[] array = new byte[prefix.Length + 20];
		prefix.CopyTo(array, 0);
		using IncrementalHash incrementalHash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
		Span<byte> span = stackalloc byte[32];
		long num = start;
		while (true)
		{
			if (Volatile.Read(in result[0]) >= 0 || cancellationToken.IsCancellationRequested || num < 0)
			{
				return;
			}
			long num2 = num - start;
			if (num2 >= budget || ((num2 & 0x3FFF) == 0L && DateTime.UtcNow >= deadline))
			{
				return;
			}
			int count = prefix.Length + WriteDigits(array.AsSpan(prefix.Length), num);
			incrementalHash.AppendData(array, 0, count);
			incrementalHash.TryGetHashAndReset(span, out var _);
			if (MeetsDifficulty(span, difficulty))
			{
				break;
			}
			num += stride;
		}
		Interlocked.CompareExchange(ref result[0], num, -1L);
	}

	private static bool MeetsDifficulty(ReadOnlySpan<byte> hash, int bits)
	{
		int num = bits / 8;
		for (int i = 0; i < num; i++)
		{
			if (hash[i] != 0)
			{
				return false;
			}
		}
		int num2 = bits % 8;
		if (num2 == 0)
		{
			return true;
		}
		int num3 = (255 << 8 - num2) & 0xFF;
		return (hash[num] & num3) == 0;
	}

	private static int WriteDigits(Span<byte> destination, long value)
	{
		if (value <= 0)
		{
			destination[0] = 48;
			return 1;
		}
		int num = 0;
		for (long num2 = value; num2 > 0; num2 /= 10)
		{
			num++;
		}
		long num3 = value;
		for (int num4 = num - 1; num4 >= 0; num4--)
		{
			destination[num4] = (byte)(48 + (int)(num3 % 10));
			num3 /= 10;
		}
		return num;
	}
}
