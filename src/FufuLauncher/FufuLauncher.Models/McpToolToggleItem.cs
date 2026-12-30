using System;
using CommunityToolkit.Mvvm.ComponentModel;

namespace FufuLauncher.Models;

public sealed class McpToolToggleItem : ObservableObject
{
	private readonly Action<string, bool> _onChanged;

	private bool _isEnabled;

	public string Id { get; }

	public string Title { get; }

	public string Description { get; }

	public bool IsEnabled
	{
		get
		{
			return _isEnabled;
		}
		set
		{
			if (SetProperty(ref _isEnabled, value, "IsEnabled"))
			{
				_onChanged(Id, value);
			}
		}
	}

	public McpToolToggleItem(string id, string title, string description, bool isEnabled, Action<string, bool> onChanged)
	{
		Id = id;
		Title = title;
		Description = description;
		_isEnabled = isEnabled;
		_onChanged = onChanged;
	}
}
