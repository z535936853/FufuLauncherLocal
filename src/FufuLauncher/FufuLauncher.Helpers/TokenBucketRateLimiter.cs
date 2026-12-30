using System;
using System.Threading;
using System.Threading.Tasks;

namespace FufuLauncher.Helpers;

public sealed class TokenBucketRateLimiter
{
	private readonly long _bytesPerSecond;

	private readonly double _baseCapacity;

	private readonly object _sync = new object();

	private double _tokens;

	private long _lastRefillTicks;

	private int _largestRequest;

	public bool IsEnabled => _bytesPerSecond > 0;

	private double Capacity => Math.Max(_baseCapacity, _largestRequest);

	public TokenBucketRateLimiter(long bytesPerSecond, double burstSeconds = 1.0)
	{
		_bytesPerSecond = Math.Max(bytesPerSecond, 0L);
		_baseCapacity = Math.Max((double)_bytesPerSecond * Math.Max(burstSeconds, 0.1), 4096.0);
		_tokens = _baseCapacity;
		_lastRefillTicks = Environment.TickCount64;
	}

	public async ValueTask AcquireAsync(int count, CancellationToken token = default(CancellationToken))
	{
		if (!IsEnabled || count <= 0)
		{
			return;
		}
		lock (_sync)
		{
			if (count > _largestRequest)
			{
				_largestRequest = count;
			}
		}
		while (true)
		{
			token.ThrowIfCancellationRequested();
			TimeSpan delay;
			lock (_sync)
			{
				Refill();
				if (_tokens >= (double)count)
				{
					_tokens -= count;
					break;
				}
				delay = TimeSpan.FromMilliseconds(Math.Max(((double)count - _tokens) / (double)_bytesPerSecond * 1000.0, 1.0));
			}
			await Task.Delay(delay, token).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	private void Refill()
	{
		long tickCount = Environment.TickCount64;
		long num = tickCount - _lastRefillTicks;
		if (num > 0)
		{
			_lastRefillTicks = tickCount;
			_tokens = Math.Min(_tokens + (double)(_bytesPerSecond * num) / 1000.0, Capacity);
		}
	}
}
