using System;
using System.ComponentModel;

namespace FufuLauncher.Models;

public class NavItemConfig : INotifyPropertyChanged
{
	private bool _isUserVisible = true;

	public string DisplayName { get; init; } = "";

	public bool IsUserVisible
	{
		get
		{
			return _isUserVisible;
		}
		set
		{
			if (!IsForceVisible && _isUserVisible != value)
			{
				_isUserVisible = value;
				this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("IsUserVisible"));
				this.VisibilityChanged?.Invoke(this, EventArgs.Empty);
			}
		}
	}

	public bool IsForceVisible { get; init; }

	public event PropertyChangedEventHandler? PropertyChanged;

	public event EventHandler? VisibilityChanged;
}
