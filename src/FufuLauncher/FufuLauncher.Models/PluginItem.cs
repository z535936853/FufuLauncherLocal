using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml;

namespace FufuLauncher.Models;

public class PluginItem : INotifyPropertyChanged
{
	private string _fileName;

	private string _displayName;

	private string _developer;

	private string _description;

	private string _fullPath;

	private string _directoryPath;

	private string? _configFilePath;

	private bool _isEnabled;

	private bool _isVersionBlocked;

	private string _versionBlockMessage = string.Empty;

	private string _gameVersionText = string.Empty;

	private long _fileSize;

	private DateTime _dateModified;

	public string FileName
	{
		get
		{
			return _fileName;
		}
		set
		{
			_fileName = value;
			OnPropertyChanged("FileName");
		}
	}

	public string DisplayName
	{
		get
		{
			return _displayName;
		}
		set
		{
			_displayName = value;
			OnPropertyChanged("DisplayName");
		}
	}

	public string Developer
	{
		get
		{
			return _developer;
		}
		set
		{
			_developer = value;
			OnPropertyChanged("Developer");
			OnPropertyChanged("HasDeveloper");
		}
	}

	public string Description
	{
		get
		{
			return _description;
		}
		set
		{
			_description = value;
			OnPropertyChanged("Description");
			OnPropertyChanged("HasDescription");
		}
	}

	public string FullPath
	{
		get
		{
			return _fullPath;
		}
		set
		{
			_fullPath = value;
			OnPropertyChanged("FullPath");
		}
	}

	public string DirectoryPath
	{
		get
		{
			return _directoryPath;
		}
		set
		{
			_directoryPath = value;
			OnPropertyChanged("DirectoryPath");
		}
	}

	public string? ConfigFilePath
	{
		get
		{
			return _configFilePath;
		}
		set
		{
			_configFilePath = value;
			OnPropertyChanged("ConfigFilePath");
			OnPropertyChanged("HasConfig");
			OnPropertyChanged("ConfigVisibility");
		}
	}

	public bool HasConfig => !string.IsNullOrEmpty(ConfigFilePath);

	public bool HasDeveloper => !string.IsNullOrWhiteSpace(Developer);

	public bool HasDescription => !string.IsNullOrWhiteSpace(Description);

	public Visibility ConfigVisibility
	{
		get
		{
			if (!HasConfig)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility DeveloperVisibility
	{
		get
		{
			if (!HasDeveloper)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility DescriptionVisibility
	{
		get
		{
			if (!HasDescription)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public bool IsEnabled
	{
		get
		{
			return _isEnabled;
		}
		set
		{
			if (_isEnabled != value)
			{
				_isEnabled = value;
				OnPropertyChanged("IsEnabled");
			}
		}
	}

	public bool IsVersionBlocked
	{
		get
		{
			return _isVersionBlocked;
		}
		set
		{
			if (_isVersionBlocked != value)
			{
				_isVersionBlocked = value;
				OnPropertyChanged("IsVersionBlocked");
				OnPropertyChanged("VersionBlockVisibility");
			}
		}
	}

	public string VersionBlockMessage
	{
		get
		{
			return _versionBlockMessage;
		}
		set
		{
			if (!(_versionBlockMessage == value))
			{
				_versionBlockMessage = value;
				OnPropertyChanged("VersionBlockMessage");
			}
		}
	}

	public Visibility VersionBlockVisibility
	{
		get
		{
			if (!IsVersionBlocked)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public string GameVersionText
	{
		get
		{
			return _gameVersionText;
		}
		set
		{
			if (!(_gameVersionText == value))
			{
				_gameVersionText = value;
				OnPropertyChanged("GameVersionText");
				OnPropertyChanged("GameVersionVisibility");
			}
		}
	}

	public Visibility GameVersionVisibility
	{
		get
		{
			if (!string.IsNullOrEmpty(_gameVersionText))
			{
				return Visibility.Visible;
			}
			return Visibility.Collapsed;
		}
	}

	public long FileSize
	{
		get
		{
			return _fileSize;
		}
		set
		{
			_fileSize = value;
			OnPropertyChanged("FileSize");
			OnPropertyChanged("FileSizeDisplay");
		}
	}

	public DateTime DateModified
	{
		get
		{
			return _dateModified;
		}
		set
		{
			_dateModified = value;
			OnPropertyChanged("DateModified");
		}
	}

	public string FileSizeDisplay => $"{(double)FileSize / 1024.0:F2} KB";

	public event PropertyChangedEventHandler? PropertyChanged;

	public void RefreshState()
	{
		OnPropertyChanged("IsEnabled");
	}

	protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
	{
		this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
