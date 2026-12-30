using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Views;
using Microsoft.UI.Dispatching;

namespace FufuLauncher.Services.Background;

public sealed class ProcessCpuUsageMonitor : IDisposable
{
	private static readonly TimeSpan SampleInterval = TimeSpan.FromSeconds(30.0);

	private static readonly TimeSpan RequiredHighUsageDuration = TimeSpan.FromMinutes(5.0);

	private static readonly TimeSpan AlertCooldown = TimeSpan.FromMinutes(30.0);

	public const double DefaultCpuThreshold = 30.0;

	public const string IsEnabledSettingKey = "IsCpuUsageWarningEnabled";

	public const string ThresholdSettingKey = "CpuUsageWarningThreshold";

	private readonly DispatcherQueue _dispatcherQueue;

	private readonly ILocalSettingsService _localSettingsService;

	private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();

	private readonly Process _currentProcess = Process.GetCurrentProcess();

	private Task? _monitorTask;

	private TimeSpan _lastProcessorTime;

	private DateTimeOffset _lastSampleTime;

	private TimeSpan _highUsageDuration;

	private DateTimeOffset _lastAlertTime = DateTimeOffset.MinValue;

	private bool _isAlertOpen;

	public ProcessCpuUsageMonitor(DispatcherQueue dispatcherQueue, ILocalSettingsService localSettingsService)
	{
		_dispatcherQueue = dispatcherQueue;
		_localSettingsService = localSettingsService;
		_lastProcessorTime = _currentProcess.TotalProcessorTime;
		_lastSampleTime = DateTimeOffset.UtcNow;
	}

	public void Start()
	{
		if (_monitorTask == null)
		{
			_monitorTask = Task.Run((Func<Task?>)MonitorAsync);
		}
	}

	private async Task MonitorAsync()
	{
		using PeriodicTimer timer = new PeriodicTimer(SampleInterval);
		_ = 1;
		try
		{
			while (await timer.WaitForNextTickAsync(_cancellationTokenSource.Token))
			{
				(bool, double) tuple = await ReadSettingsAsync();
				if (!tuple.Item1)
				{
					_highUsageDuration = TimeSpan.Zero;
					continue;
				}
				double currentCpuUsage = GetCurrentCpuUsage();
				if (currentCpuUsage > tuple.Item2)
				{
					_highUsageDuration += SampleInterval;
				}
				else
				{
					_highUsageDuration = TimeSpan.Zero;
				}
				if (_highUsageDuration >= RequiredHighUsageDuration)
				{
					TryShowAlert(currentCpuUsage);
					_highUsageDuration = TimeSpan.Zero;
				}
			}
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception)
		{
		}
	}

	private async Task<(bool IsEnabled, double Threshold)> ReadSettingsAsync()
	{
		_ = 1;
		try
		{
			object enabledValue = await _localSettingsService.ReadSettingAsync("IsCpuUsageWarningEnabled");
			object obj = await _localSettingsService.ReadSettingAsync("CpuUsageWarningThreshold");
			bool item = enabledValue == null || Convert.ToBoolean(enabledValue);
			double value = ((obj != null) ? Convert.ToDouble(obj) : 30.0);
			return (IsEnabled: item, Threshold: Math.Clamp(value, 5.0, 100.0));
		}
		catch (Exception)
		{
			return (IsEnabled: true, Threshold: 30.0);
		}
	}

	private double GetCurrentCpuUsage()
	{
		try
		{
			_currentProcess.Refresh();
			DateTimeOffset utcNow = DateTimeOffset.UtcNow;
			TimeSpan totalProcessorTime = _currentProcess.TotalProcessorTime;
			TimeSpan timeSpan = totalProcessorTime - _lastProcessorTime;
			TimeSpan timeSpan2 = utcNow - _lastSampleTime;
			_lastProcessorTime = totalProcessorTime;
			_lastSampleTime = utcNow;
			if (timeSpan2.TotalMilliseconds <= 0.0)
			{
				return 0.0;
			}
			return timeSpan.TotalMilliseconds / (timeSpan2.TotalMilliseconds * (double)Environment.ProcessorCount) * 100.0;
		}
		catch (Exception)
		{
			return 0.0;
		}
	}

	private void TryShowAlert(double cpuUsage)
	{
		if (_isAlertOpen || DateTimeOffset.UtcNow - _lastAlertTime < AlertCooldown || IsObsRunning())
		{
			return;
		}
		_lastAlertTime = DateTimeOffset.UtcNow;
		_isAlertOpen = true;
		_dispatcherQueue.TryEnqueue(delegate
		{
			try
			{
				HighCpuUsageWarningWindow highCpuUsageWarningWindow = new HighCpuUsageWarningWindow(cpuUsage);
				highCpuUsageWarningWindow.Closed += delegate
				{
					_isAlertOpen = false;
				};
				highCpuUsageWarningWindow.Activate();
			}
			catch (Exception)
			{
				_isAlertOpen = false;
			}
		});
	}

	private static bool IsObsRunning()
	{
		if (Process.GetProcessesByName("obs64").Length == 0 && Process.GetProcessesByName("obs32").Length == 0 && Process.GetProcessesByName("obs").Length == 0)
		{
			return Process.GetProcessesByName("obs-studio").Length != 0;
		}
		return true;
	}

	public void Dispose()
	{
		_cancellationTokenSource.Cancel();
		_cancellationTokenSource.Dispose();
		_currentProcess.Dispose();
	}
}
