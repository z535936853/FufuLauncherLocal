using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace FufuLauncher.Models;

public class WeeklyPlayTimeStats : INotifyPropertyChanged
{
	private double _totalHours;

	private double _averageHours;

	public double TotalHours
	{
		get
		{
			return _totalHours;
		}
		set
		{
			_totalHours = value;
			OnPropertyChanged("TotalHours");
			OnPropertyChanged("TotalHoursFormatted");
		}
	}

	public double AverageHours
	{
		get
		{
			return _averageHours;
		}
		set
		{
			_averageHours = value;
			OnPropertyChanged("AverageHours");
			OnPropertyChanged("AverageHoursFormatted");
		}
	}

	public string TotalHoursFormatted => $"{TotalHours:F1}h";

	public string AverageHoursFormatted => $"{AverageHours:F1}h";

	public ObservableCollection<GamePlayTimeRecord> DailyRecords { get; set; } = new ObservableCollection<GamePlayTimeRecord>();

	public event PropertyChangedEventHandler PropertyChanged;

	protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
	{
		this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
