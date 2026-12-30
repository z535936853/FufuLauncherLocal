using CommunityToolkit.Mvvm.ComponentModel;

namespace FufuLauncher.Services;

public class GameConfig : ObservableObject
{
	private string _gamePath = string.Empty;

	private string _version = string.Empty;

	private string _serverType = string.Empty;

	private string _directorySize = "0 MB";

	public string GamePath
	{
		get
		{
			return _gamePath;
		}
		set
		{
			SetProperty(ref _gamePath, value, "GamePath");
		}
	}

	public string Version
	{
		get
		{
			return _version;
		}
		set
		{
			SetProperty(ref _version, value, "Version");
		}
	}

	public string ServerType
	{
		get
		{
			return _serverType;
		}
		set
		{
			SetProperty(ref _serverType, value, "ServerType");
		}
	}

	public string DirectorySize
	{
		get
		{
			return _directorySize;
		}
		set
		{
			SetProperty(ref _directorySize, value, "DirectorySize");
		}
	}
}
