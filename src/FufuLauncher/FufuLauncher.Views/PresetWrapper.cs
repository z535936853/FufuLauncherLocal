using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace FufuLauncher.Views;

public class PresetWrapper : INotifyPropertyChanged
{
	private bool _isPinned;

	public string Id { get; set; }

	public string Name { get; set; }

	public bool IsPinned
	{
		get
		{
			return _isPinned;
		}
		set
		{
			if (_isPinned != value)
			{
				_isPinned = value;
				OnPropertyChanged("IsPinned");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
	{
		this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
