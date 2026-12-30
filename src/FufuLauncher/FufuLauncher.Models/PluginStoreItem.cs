using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using FufuLauncher.Helpers;

namespace FufuLauncher.Models;

public class PluginStoreItem : INotifyPropertyChanged
{
	private string _id = string.Empty;

	private string _name = string.Empty;

	private string _developer = string.Empty;

	private string _description = string.Empty;

	private string _longDescription = string.Empty;

	private string _version = string.Empty;

	private string _iconUrl = string.Empty;

	private List<string> _screenshots = new List<string>();

	private string _category = string.Empty;

	private List<string> _tags = new List<string>();

	private long _downloads;

	private long _sizeBytes;

	private string _minAppVersion = string.Empty;

	private DateTime _updatedAt;

	private string _luaInstallUrl = string.Empty;

	private string _luaUninstallUrl = string.Empty;

	private string _downloadUrl = string.Empty;

	private string _fileHash = string.Empty;

	private string _luaHash = string.Empty;

	private StorePluginState _state;

	private int _installProgress;

	private string _installStatusText = string.Empty;

	private bool _isInstallInProgress;

	private static readonly Dictionary<string, string> CategoryResourceKeys = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
	{
		["utility"] = "PluginStoreCategoryUtility",
		["gameplay"] = "PluginStoreCategoryGameplay",
		["visuals"] = "PluginStoreCategoryVisuals"
	};

	private string _dllFileName = string.Empty;

	private string _visibility = "public";

	private string _updateType = string.Empty;

	private List<PluginDependency> _dependencies = new List<PluginDependency>();

	private double _installProgressPercent;

	private long _downloadedBytes;

	private long _totalDownloadBytes = -1L;

	private long _downloadSpeed;

	[JsonPropertyName("id")]
	public string Id
	{
		get
		{
			return _id;
		}
		set
		{
			_id = value;
			OnPropertyChanged("Id");
		}
	}

	[JsonPropertyName("name")]
	public string Name
	{
		get
		{
			return _name;
		}
		set
		{
			_name = value;
			OnPropertyChanged("Name");
		}
	}

	[JsonPropertyName("developer")]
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
			OnPropertyChanged("DeveloperVersionDisplay");
		}
	}

	[JsonPropertyName("description")]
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
		}
	}

	[JsonPropertyName("long_description")]
	public string LongDescription
	{
		get
		{
			return _longDescription;
		}
		set
		{
			_longDescription = value;
			OnPropertyChanged("LongDescription");
		}
	}

	[JsonPropertyName("version")]
	public string Version
	{
		get
		{
			return _version;
		}
		set
		{
			_version = value;
			OnPropertyChanged("Version");
			OnPropertyChanged("VersionDisplay");
			OnPropertyChanged("DeveloperVersionDisplay");
		}
	}

	[JsonPropertyName("icon_url")]
	public string IconUrl
	{
		get
		{
			return _iconUrl;
		}
		set
		{
			_iconUrl = value;
			OnPropertyChanged("IconUrl");
		}
	}

	[JsonPropertyName("screenshots")]
	public List<string> Screenshots
	{
		get
		{
			return _screenshots;
		}
		set
		{
			_screenshots = value;
			OnPropertyChanged("Screenshots");
			OnPropertyChanged("HasScreenshots");
		}
	}

	[JsonPropertyName("category")]
	public string Category
	{
		get
		{
			return _category;
		}
		set
		{
			_category = value;
			OnPropertyChanged("Category");
			OnPropertyChanged("CategoryDisplay");
			OnPropertyChanged("HasCategory");
		}
	}

	[JsonIgnore]
	public string CategoryDisplay
	{
		get
		{
			if (!string.IsNullOrEmpty(Category))
			{
				if (!CategoryResourceKeys.TryGetValue(Category, out string value))
				{
					return Category;
				}
				return value.GetLocalized();
			}
			return "";
		}
	}

	[JsonPropertyName("tags")]
	public List<string> Tags
	{
		get
		{
			return _tags;
		}
		set
		{
			_tags = value;
			OnPropertyChanged("Tags");
			OnPropertyChanged("TagsDisplay");
		}
	}

	[JsonPropertyName("downloads")]
	public long Downloads
	{
		get
		{
			return _downloads;
		}
		set
		{
			_downloads = value;
			OnPropertyChanged("Downloads");
			OnPropertyChanged("DownloadsDisplay");
		}
	}

	[JsonPropertyName("size_bytes")]
	public long SizeBytes
	{
		get
		{
			return _sizeBytes;
		}
		set
		{
			_sizeBytes = value;
			OnPropertyChanged("SizeBytes");
			OnPropertyChanged("SizeDisplay");
		}
	}

	[JsonPropertyName("min_app_version")]
	public string MinAppVersion
	{
		get
		{
			return _minAppVersion;
		}
		set
		{
			_minAppVersion = value;
			OnPropertyChanged("MinAppVersion");
		}
	}

	[JsonPropertyName("updated_at")]
	public DateTime UpdatedAt
	{
		get
		{
			return _updatedAt;
		}
		set
		{
			_updatedAt = value;
			OnPropertyChanged("UpdatedAt");
		}
	}

	[JsonPropertyName("lua_install_url")]
	public string LuaInstallUrl
	{
		get
		{
			return _luaInstallUrl;
		}
		set
		{
			_luaInstallUrl = value;
			OnPropertyChanged("LuaInstallUrl");
		}
	}

	[JsonPropertyName("lua_uninstall_url")]
	public string LuaUninstallUrl
	{
		get
		{
			return _luaUninstallUrl;
		}
		set
		{
			_luaUninstallUrl = value;
			OnPropertyChanged("LuaUninstallUrl");
		}
	}

	[JsonPropertyName("download_url")]
	public string DownloadUrl
	{
		get
		{
			return _downloadUrl;
		}
		set
		{
			_downloadUrl = value;
			OnPropertyChanged("DownloadUrl");
		}
	}

	[JsonPropertyName("file_hash")]
	public string FileHash
	{
		get
		{
			return _fileHash;
		}
		set
		{
			_fileHash = value;
			OnPropertyChanged("FileHash");
		}
	}

	[JsonPropertyName("archive_file_name")]
	public string ArchiveFileName { get; set; } = string.Empty;

	[JsonIgnore]
	public string? ArchivePassword { get; set; }

	[JsonPropertyName("lua_hash")]
	public string LuaHash
	{
		get
		{
			return _luaHash;
		}
		set
		{
			_luaHash = value;
			OnPropertyChanged("LuaHash");
		}
	}

	[JsonPropertyName("dll_file_name")]
	public string DllFileName
	{
		get
		{
			return _dllFileName;
		}
		set
		{
			_dllFileName = value;
			OnPropertyChanged("DllFileName");
		}
	}

	[JsonPropertyName("visibility")]
	public string Visibility
	{
		get
		{
			return _visibility;
		}
		set
		{
			_visibility = value;
			OnPropertyChanged("Visibility");
			OnPropertyChanged("IsPrivate");
		}
	}

	[JsonPropertyName("update_type")]
	public string UpdateType
	{
		get
		{
			return _updateType;
		}
		set
		{
			_updateType = value;
			OnPropertyChanged("UpdateType");
			OnPropertyChanged("UpdateTypeDisplay");
		}
	}

	[JsonPropertyName("dependencies")]
	public List<PluginDependency> Dependencies
	{
		get
		{
			return _dependencies;
		}
		set
		{
			_dependencies = value;
			OnPropertyChanged("Dependencies");
			OnPropertyChanged("HasDependencies");
			OnPropertyChanged("DependenciesDisplay");
		}
	}

	[JsonIgnore]
	public string AccessToken { get; set; } = string.Empty;

	[JsonIgnore]
	public string DlToken { get; set; } = string.Empty;

	[JsonIgnore]
	public bool IsPrivate => Visibility == "private";

	[JsonIgnore]
	public bool HasDependencies => Dependencies?.Any((PluginDependency d) => !d.IsEmpty) ?? false;

	[JsonIgnore]
	public string DependenciesDisplay
	{
		get
		{
			if (Dependencies == null || Dependencies.Count == 0)
			{
				return string.Empty;
			}
			IEnumerable<string> values = from d in Dependencies
				where !d.IsEmpty
				select d.ToString() into s
				where !string.IsNullOrEmpty(s)
				select s;
			return string.Join("; ", values);
		}
	}

	[JsonIgnore]
	public string UpdateTypeDisplay
	{
		get
		{
			if (!string.IsNullOrEmpty(UpdateType))
			{
				return UpdateType;
			}
			return "";
		}
	}

	[JsonIgnore]
	public bool HasUpdateType => !string.IsNullOrEmpty(UpdateType);

	[JsonIgnore]
	public StorePluginState State
	{
		get
		{
			return _state;
		}
		set
		{
			_state = value;
			OnPropertyChanged("State");
			OnPropertyChanged("CanInstall");
			OnPropertyChanged("CanUninstall");
			OnPropertyChanged("StateIsInstalled");
			OnPropertyChanged("StateIsInProgress");
			OnPropertyChanged("StateIsUpdateAvailable");
			OnPropertyChanged("StateIsInstalledOrUpdate");
			OnPropertyChanged("ButtonText");
		}
	}

	[JsonIgnore]
	public int InstallProgress
	{
		get
		{
			return _installProgress;
		}
		set
		{
			_installProgress = value;
			OnPropertyChanged("InstallProgress");
			OnPropertyChanged("InstallProgressPercent");
		}
	}

	[JsonIgnore]
	public double InstallProgressPercent
	{
		get
		{
			return _installProgressPercent;
		}
		set
		{
			_installProgressPercent = value;
			OnPropertyChanged("InstallProgressPercent");
			OnPropertyChanged("InstallProgressPercentDisplay");
		}
	}

	[JsonIgnore]
	public string InstallProgressPercentDisplay => $"{InstallProgressPercent:F1}%";

	[JsonIgnore]
	public long DownloadedBytes
	{
		get
		{
			return _downloadedBytes;
		}
		set
		{
			_downloadedBytes = value;
			OnPropertyChanged("DownloadedBytes");
			OnPropertyChanged("DownloadedSizeDisplay");
			OnPropertyChanged("DownloadSizeProgressDisplay");
		}
	}

	[JsonIgnore]
	public long TotalDownloadBytes
	{
		get
		{
			return _totalDownloadBytes;
		}
		set
		{
			_totalDownloadBytes = value;
			OnPropertyChanged("TotalDownloadBytes");
			OnPropertyChanged("TotalDownloadSizeDisplay");
			OnPropertyChanged("HasTotalDownloadSize");
			OnPropertyChanged("DownloadSizeProgressDisplay");
		}
	}

	[JsonIgnore]
	public long DownloadSpeedBytesPerSecond
	{
		get
		{
			return _downloadSpeed;
		}
		set
		{
			_downloadSpeed = value;
			OnPropertyChanged("DownloadSpeedBytesPerSecond");
			OnPropertyChanged("DownloadSpeedDisplay");
		}
	}

	[JsonIgnore]
	public bool HasTotalDownloadSize => TotalDownloadBytes > 0;

	[JsonIgnore]
	public string DownloadedSizeDisplay => FormatSizeHuman(DownloadedBytes);

	[JsonIgnore]
	public string TotalDownloadSizeDisplay
	{
		get
		{
			if (!HasTotalDownloadSize)
			{
				return "???";
			}
			return FormatSizeHuman(TotalDownloadBytes);
		}
	}

	[JsonIgnore]
	public string DownloadSpeedDisplay
	{
		get
		{
			long downloadSpeedBytesPerSecond = DownloadSpeedBytesPerSecond;
			if (downloadSpeedBytesPerSecond >= 1024)
			{
				if (downloadSpeedBytesPerSecond >= 1048576)
				{
					return $"{(double)DownloadSpeedBytesPerSecond / 1048576.0:F1} MB/s";
				}
				return $"{(double)DownloadSpeedBytesPerSecond / 1024.0:F1} KB/s";
			}
			if (downloadSpeedBytesPerSecond <= 0)
			{
				return "—";
			}
			return $"{DownloadSpeedBytesPerSecond} B/s";
		}
	}

	[JsonIgnore]
	public string DownloadSizeProgressDisplay
	{
		get
		{
			if (!HasTotalDownloadSize)
			{
				return DownloadedSizeDisplay;
			}
			return DownloadedSizeDisplay + " / " + TotalDownloadSizeDisplay;
		}
	}

	[JsonIgnore]
	public string InstallStatusText
	{
		get
		{
			return _installStatusText;
		}
		set
		{
			_installStatusText = value;
			OnPropertyChanged("InstallStatusText");
		}
	}

	[JsonIgnore]
	public bool IsInstallInProgress
	{
		get
		{
			return _isInstallInProgress;
		}
		set
		{
			_isInstallInProgress = value;
			OnPropertyChanged("IsInstallInProgress");
			OnPropertyChanged("CanInstall");
			OnPropertyChanged("CanUninstall");
		}
	}

	public bool HasDeveloper => !string.IsNullOrWhiteSpace(Developer);

	public bool HasScreenshots => Screenshots.Count > 0;

	public bool HasCategory => !string.IsNullOrEmpty(CategoryDisplay);

	public string VersionDisplay
	{
		get
		{
			if (!string.IsNullOrEmpty(Version))
			{
				return "v" + Version;
			}
			return "";
		}
	}

	[JsonIgnore]
	public string DeveloperVersionDisplay
	{
		get
		{
			bool hasDeveloper = HasDeveloper;
			string versionDisplay = VersionDisplay;
			if (!hasDeveloper)
			{
				if (versionDisplay == "")
				{
					return string.Empty;
				}
				return versionDisplay;
			}
			if (versionDisplay == "")
			{
				return Developer;
			}
			string text = versionDisplay;
			return Developer + " · " + text;
		}
	}

	public string DownloadsDisplay => FormatDownloadCount(Downloads);

	public string SizeDisplay => FormatFileSize(SizeBytes);

	public string TagsDisplay
	{
		get
		{
			if (Tags.Count <= 0)
			{
				return "";
			}
			return string.Join(" · ", Tags);
		}
	}

	public bool CanInstall
	{
		get
		{
			if (State == StorePluginState.Available)
			{
				return !IsInstallInProgress;
			}
			return false;
		}
	}

	public bool CanUninstall
	{
		get
		{
			if (State == StorePluginState.Installed || State == StorePluginState.UpdateAvailable)
			{
				return !IsInstallInProgress;
			}
			return false;
		}
	}

	public bool StateIsInstalled => State == StorePluginState.Installed;

	public bool StateIsInstalledOrUpdate
	{
		get
		{
			if (State != StorePluginState.Installed)
			{
				return State == StorePluginState.UpdateAvailable;
			}
			return true;
		}
	}

	public bool StateIsUpdateAvailable => State == StorePluginState.UpdateAvailable;

	public bool StateIsInProgress => State == StorePluginState.Installing;

	public string ButtonText => State switch
	{
		StorePluginState.Available => "PluginStoreInstall".GetLocalized(), 
		StorePluginState.Installed => "PluginStoreInstalled".GetLocalized(), 
		StorePluginState.Installing => "PluginStoreInstalling".GetLocalized(), 
		StorePluginState.UpdateAvailable => "PluginStoreUpdate".GetLocalized(), 
		_ => "PluginStoreInstall".GetLocalized(), 
	};

	public event PropertyChangedEventHandler? PropertyChanged;

	private static string FormatDownloadCount(long count)
	{
		if ((ResourceExtensions.CurrentCulture ?? "").StartsWith("zh", StringComparison.OrdinalIgnoreCase))
		{
			if (count >= 10000)
			{
				return string.Format("PluginStoreDownloadCountWan".GetLocalized(), (double)count / 10000.0);
			}
			if (count >= 1000)
			{
				return string.Format("PluginStoreDownloadCountK".GetLocalized(), (double)count / 1000.0);
			}
		}
		else
		{
			if (count >= 1000000)
			{
				return string.Format("PluginStoreDownloadCountWan".GetLocalized(), (double)count / 1000000.0);
			}
			if (count >= 1000)
			{
				return string.Format("PluginStoreDownloadCountK".GetLocalized(), (double)count / 1000.0);
			}
		}
		return count.ToString();
	}

	private static string FormatFileSize(long bytes)
	{
		if (bytes < 1048576)
		{
			if (bytes < 1024)
			{
				return $"{bytes} B";
			}
			return $"{(double)bytes / 1024.0:F1} KB";
		}
		return $"{(double)bytes / 1048576.0:F1} MB";
	}

	private static string FormatSizeHuman(long bytes)
	{
		if (bytes >= 1048576)
		{
			if (bytes >= 1073741824)
			{
				return $"{(double)bytes / 1073741824.0:F2} GB";
			}
			return $"{(double)bytes / 1048576.0:F1} MB";
		}
		if (bytes >= 1024)
		{
			return $"{(double)bytes / 1024.0:F1} KB";
		}
		return $"{bytes} B";
	}

	protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
	{
		this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
