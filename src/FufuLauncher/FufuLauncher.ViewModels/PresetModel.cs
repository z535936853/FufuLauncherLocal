using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CommunityToolkit.Mvvm.ComponentModel;

namespace FufuLauncher.ViewModels;

public class PresetModel : ObservableObject
{
	private string _name = string.Empty;

	private bool _isActive;

	public string Id { get; set; }

	public string Name
	{
		get
		{
			return _name;
		}
		set
		{
			SetProperty(ref _name, value, "Name");
		}
	}

	public string DllHash { get; set; }

	public Dictionary<string, Dictionary<string, string>> ConfigData { get; set; } = new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);

	[JsonIgnore]
	public string FilePath { get; set; }

	[JsonIgnore]
	public bool IsLocked { get; set; }

	[JsonIgnore]
	public bool IsActive
	{
		get
		{
			return _isActive;
		}
		set
		{
			if (SetProperty(ref _isActive, value, "IsActive"))
			{
				OnPropertyChanged("IsNotActive");
			}
		}
	}

	[JsonIgnore]
	public bool IsNotActive => !IsActive;
}
