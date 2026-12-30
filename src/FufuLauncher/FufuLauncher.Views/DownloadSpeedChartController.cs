using System;
using FufuLauncher.Controls;
using FufuLauncher.Models.GameServer;
using Microsoft.UI.Xaml;

namespace FufuLauncher.Views;

public sealed class DownloadSpeedChartController
{
	private static readonly TimeSpan ChartTickInterval = TimeSpan.FromMilliseconds(200.0);

	private static readonly TimeSpan SpeedSampleInterval = TimeSpan.FromSeconds(1.0);

	private static readonly TimeSpan StalledThreshold = TimeSpan.FromSeconds(5.0);

	private const double SpeedSmoothingFactor = 0.3;

	private readonly SpeedGraph _chart;

	private readonly GameServerDownloadMonitor _monitor;

	private readonly DispatcherTimer _timer;

	private long _lastSampleBytes;

	private long _lastSampleTicks;

	private double _smoothedSpeed;

	private long _lastBytesTicks;

	private double _lastPercent;

	public DownloadSpeedChartController(SpeedGraph chart, GameServerDownloadMonitor monitor)
	{
		_chart = chart;
		_monitor = monitor;
		_timer = new DispatcherTimer
		{
			Interval = ChartTickInterval
		};
		_timer.Tick += OnTimerTick;
	}

	public void Start()
	{
		_monitor.Reset();
		_lastSampleBytes = 0L;
		_lastSampleTicks = 0L;
		_smoothedSpeed = 0.0;
		_lastBytesTicks = Environment.TickCount64;
		_lastPercent = 0.0;
		_chart.ResetGraph();
		_chart.NormalGraph();
		_chart.SetSpeed(0.0, 0uL);
		if (!_timer.IsEnabled)
		{
			_timer.Start();
		}
	}

	public void Stop()
	{
		_timer.Stop();
	}

	public void SetPaused()
	{
		_timer.Stop();
		_chart.PauseGraph();
	}

	public void SetFailed()
	{
		_timer.Stop();
		_chart.ErrorGraph();
	}

	public void UpdateProgress(GameServerConversionProgress progress)
	{
		if (progress.TotalChunks > 0)
		{
			UpdateProgress(progress.Percent);
		}
	}

	public void UpdateProgress(double percent)
	{
		percent = Math.Clamp(percent, 0.0, 100.0);
		_lastPercent = Math.Max(_lastPercent, percent);
	}

	private void OnTimerTick(object? sender, object e)
	{
		long totalBytesTransferred = _monitor.TotalBytesTransferred;
		long tickCount = Environment.TickCount64;
		if (totalBytesTransferred != _lastSampleBytes)
		{
			_lastBytesTicks = tickCount;
		}
		if ((double)(tickCount - _lastBytesTicks) >= StalledThreshold.TotalMilliseconds)
		{
			_smoothedSpeed = 0.0;
			_lastSampleBytes = totalBytesTransferred;
			_lastSampleTicks = tickCount;
			_chart.SetSpeed(_lastPercent, 0uL);
			return;
		}
		if (_lastSampleTicks == 0L)
		{
			_lastSampleTicks = tickCount;
			_chart.SetSpeed(_lastPercent, 0uL);
			return;
		}
		if ((double)(tickCount - _lastSampleTicks) >= SpeedSampleInterval.TotalMilliseconds)
		{
			double num = (double)(tickCount - _lastSampleTicks) / 1000.0;
			long num2 = totalBytesTransferred - _lastSampleBytes;
			double num3 = ((num2 > 0) ? ((double)num2 / num) : 0.0);
			_smoothedSpeed = ((_smoothedSpeed <= 0.0) ? num3 : (num3 * 0.3 + _smoothedSpeed * 0.7));
			_lastSampleBytes = totalBytesTransferred;
			_lastSampleTicks = tickCount;
		}
		_chart.SetSpeed(_lastPercent, (ulong)_smoothedSpeed);
	}
}
