using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using FufuLauncher.Helpers;

namespace FufuLauncher.Models;

public class GamePlayTimeRecord : INotifyPropertyChanged
{
	private DateTime _date;

	private long _playTimeSeconds;

	public DateTime Date
	{
		get
		{
			return _date;
		}
		set
		{
			_date = value;
			OnPropertyChanged("Date");
			OnPropertyChanged("DisplayDate");
			OnPropertyChanged("DayOfWeek");
		}
	}

	public long PlayTimeSeconds
	{
		get
		{
			return _playTimeSeconds;
		}
		set
		{
			_playTimeSeconds = value;
			OnPropertyChanged("PlayTimeSeconds");
			OnPropertyChanged("PlayTime");
			OnPropertyChanged("DisplayTime");
		}
	}

	public TimeSpan PlayTime => TimeSpan.FromSeconds(PlayTimeSeconds);

	public string DisplayDate => Date.ToString("MM-dd");

	public string DayOfWeek => GetDayOfWeekString(Date.DayOfWeek);

	public string DisplayTime
	{
		get
		{
			if (PlayTime.TotalHours >= 1.0)
			{
				return $"{(int)PlayTime.TotalHours}h {PlayTime.Minutes}m";
			}
			return $"{PlayTime.Minutes}m";
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	private static string GetDayOfWeekString(DayOfWeek dayOfWeek)
	{
		return dayOfWeek switch
		{
			System.DayOfWeek.Sunday => "Day_Sunday".GetLocalized(), 
			System.DayOfWeek.Monday => "Day_Monday".GetLocalized(), 
			System.DayOfWeek.Tuesday => "Day_Tuesday".GetLocalized(), 
			System.DayOfWeek.Wednesday => "Day_Wednesday".GetLocalized(), 
			System.DayOfWeek.Thursday => "Day_Thursday".GetLocalized(), 
			System.DayOfWeek.Friday => "Day_Friday".GetLocalized(), 
			System.DayOfWeek.Saturday => "Day_Saturday".GetLocalized(), 
			_ => "", 
		};
	}

	protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
	{
		this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
