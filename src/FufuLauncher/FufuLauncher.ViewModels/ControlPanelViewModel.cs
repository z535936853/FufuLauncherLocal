using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using FufuLauncher.Models;
using FufuLauncher.Services;
using WinRT;
using WinRT.FufuLauncherVtableClasses;

namespace FufuLauncher.ViewModels;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Data.INotifyPropertyChanged")]
[WinRTExposedType(typeof(FufuLauncher_Models_FufuCloudUigfUidItemWinRTTypeDetails))]
public class ControlPanelViewModel : ObservableObject
{
	public class InventoryItem
	{
		public int Id { get; set; }

		public string Name { get; set; }

		public string Category { get; set; }

		public int OwnedCount { get; set; }

		public int TotalRequired { get; set; }

		public int LackCount => Math.Max(0, TotalRequired - OwnedCount);

		public string IconUrl { get; set; }

		public string OwnedDisplay
		{
			get
			{
				if (OwnedCount < 10000)
				{
					return OwnedCount.ToString();
				}
				return $"{(double)OwnedCount / 10000.0:F1}w";
			}
		}

		public string StatusColor
		{
			get
			{
				if (LackCount <= 0)
				{
					return "#96FF96";
				}
				return "#FF9664";
			}
		}
	}

	public class InventoryGroup
	{
		public string Category { get; set; }

		public List<InventoryItem> Items { get; set; }
	}

	private readonly GamePlayTimeStore _playTimeStore;

	private CancellationTokenSource _cancellationTokenSource;

	[ObservableProperty]
	private WeeklyPlayTimeStats _weeklyStats = new WeeklyPlayTimeStats();

	[ObservableProperty]
	private bool _isGameRunning;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public WeeklyPlayTimeStats WeeklyStats
	{
		get
		{
			return _weeklyStats;
		}
		[MemberNotNull("_weeklyStats")]
		set
		{
			if (!EqualityComparer<WeeklyPlayTimeStats>.Default.Equals(_weeklyStats, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.WeeklyStats);
				_weeklyStats = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.WeeklyStats);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsGameRunning
	{
		get
		{
			return _isGameRunning;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isGameRunning, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsGameRunning);
				_isGameRunning = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsGameRunning);
			}
		}
	}

	public ControlPanelViewModel(GamePlayTimeStore playTimeStore)
	{
		_playTimeStore = playTimeStore;
		_playTimeStore.PlayTimeChanged += OnPlayTimeStoreChanged;
		_cancellationTokenSource = new CancellationTokenSource();
		InitializeAsync(_cancellationTokenSource.Token);
	}

	private void OnPlayTimeStoreChanged(object? sender, EventArgs e)
	{
		CalculateMonthlyStats();
	}

	private async Task InitializeAsync(CancellationToken cancellationToken)
	{
		try
		{
			await _playTimeStore.LoadAsync(cancellationToken);
		}
		catch (Exception)
		{
		}
		if (!cancellationToken.IsCancellationRequested)
		{
			CalculateMonthlyStats();
			await StartGameMonitoringLoopAsync(cancellationToken);
		}
	}

	public void Cleanup()
	{
		_playTimeStore.PlayTimeChanged -= OnPlayTimeStoreChanged;
		try
		{
			_cancellationTokenSource?.Cancel();
			_cancellationTokenSource?.Dispose();
		}
		catch
		{
		}
	}

	public void UpdateAndSavePlayTime(int secondsToAdd)
	{
		_playTimeStore.AddPlayTime(DateTime.Now, secondsToAdd);
		SavePlayTimeAsync();
	}

	private async Task SavePlayTimeAsync()
	{
		try
		{
			await _playTimeStore.SaveAsync();
		}
		catch (Exception)
		{
		}
	}

	private void CalculateMonthlyStats()
	{
		WeeklyPlayTimeStats stats = new WeeklyPlayTimeStats();
		DateTime date = DateTime.Now.Date;
		IReadOnlyDictionary<string, long> dailyPlayTimeSnapshot = _playTimeStore.GetDailyPlayTimeSnapshot();
		double num = 0.0;
		for (int i = 0; i < 30; i++)
		{
			DateTime date2 = date.AddDays(-i);
			string key = date2.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
			if (dailyPlayTimeSnapshot.TryGetValue(key, out var value) && value > 0)
			{
				stats.DailyRecords.Add(new GamePlayTimeRecord
				{
					Date = date2,
					PlayTimeSeconds = value
				});
				num += (double)value;
			}
		}
		stats.TotalHours = num / 3600.0;
		stats.AverageHours = ((stats.DailyRecords.Count > 0) ? (stats.TotalHours / (double)stats.DailyRecords.Count) : 0.0);
		(App.MainWindow?.DispatcherQueue)?.TryEnqueue(delegate
		{
			WeeklyStats = stats;
		});
	}

	private async Task StartGameMonitoringLoopAsync(CancellationToken token)
	{
		while (!token.IsCancellationRequested)
		{
			try
			{
				bool isRunning = Process.GetProcessesByName("YuanShen").Any() || Process.GetProcessesByName("GenshinImpact").Any();
				if (App.MainWindow?.DispatcherQueue != null)
				{
					App.MainWindow.DispatcherQueue.TryEnqueue(delegate
					{
						try
						{
							IsGameRunning = isRunning;
							if (isRunning)
							{
								UpdateAndSavePlayTime(20);
								if (WeeklyStats?.DailyRecords != null)
								{
									DateTime today = DateTime.Today;
									GamePlayTimeRecord gamePlayTimeRecord = WeeklyStats.DailyRecords.FirstOrDefault((GamePlayTimeRecord r) => r.Date.Date == today);
									if (gamePlayTimeRecord == null)
									{
										gamePlayTimeRecord = new GamePlayTimeRecord
										{
											Date = today,
											PlayTimeSeconds = 0L
										};
										WeeklyStats.DailyRecords.Insert(0, gamePlayTimeRecord);
									}
									gamePlayTimeRecord.PlayTimeSeconds += 20L;
								}
							}
						}
						catch (Exception)
						{
						}
					});
				}
			}
			catch (Exception)
			{
			}
			try
			{
				await Task.Delay(20000, token);
			}
			catch (OperationCanceledException)
			{
				break;
			}
		}
	}
}
