using System;
using System.Threading;
using System.Threading.Tasks;

namespace FufuLauncher.Services;

internal sealed class MiyousheRequestPacer(TimeProvider clock, Func<TimeSpan, Task> delay) : IDisposable
{
	private static readonly TimeSpan MaxWait = TimeSpan.FromSeconds(30.0);

	private readonly SemaphoreSlim _gate = new SemaphoreSlim(1);

	private readonly object _sync = new object();

	private readonly long _started = clock.GetTimestamp();

	private TimeSpan _nextRequestAt;

	private TimeSpan _cooldownUntil;

	public async Task<bool> WaitAsync()
	{
		await _gate.WaitAsync();
		try
		{
			while (true)
			{
				TimeSpan timeSpan;
				lock (_sync)
				{
					TimeSpan elapsedTime = clock.GetElapsedTime(_started);
					timeSpan = ((_nextRequestAt > _cooldownUntil) ? _nextRequestAt : _cooldownUntil) - elapsedTime;
					if (timeSpan <= TimeSpan.Zero)
					{
						_nextRequestAt = elapsedTime + TimeSpan.FromMilliseconds(Random.Shared.Next(500, 1001));
						return true;
					}
				}
				if (timeSpan > MaxWait)
				{
					break;
				}
				await delay(timeSpan);
			}
			return false;
		}
		finally
		{
			_gate.Release();
		}
	}

	public bool Defer(TimeSpan? retryAfter, int retry)
	{
		TimeSpan timeSpan = retryAfter ?? (TimeSpan.FromSeconds(2 << retry) + TimeSpan.FromMilliseconds(Random.Shared.Next(0, 501)));
		if (timeSpan < TimeSpan.Zero)
		{
			timeSpan = TimeSpan.Zero;
		}
		lock (_sync)
		{
			TimeSpan timeSpan2 = clock.GetElapsedTime(_started) + timeSpan;
			if (timeSpan2 > _cooldownUntil)
			{
				_cooldownUntil = timeSpan2;
			}
		}
		return timeSpan <= MaxWait;
	}

	public void Dispose()
	{
		_gate.Dispose();
	}
}
