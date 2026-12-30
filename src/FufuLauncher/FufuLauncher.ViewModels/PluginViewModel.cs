using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using FufuLauncher.Helpers;
using FufuLauncher.Messages;
using FufuLauncher.Models;
using FufuLauncher.Services;
using Windows.Storage.Pickers;

namespace FufuLauncher.ViewModels;

public class PluginViewModel : INotifyPropertyChanged
{
	private readonly string _pluginsPath;

	private ObservableCollection<PluginItem> _plugins;

	private string _statusMessage;

	private bool _isLoading;

	private bool _isEmpty;

	private int _descriptionTranslationVersion;

	public ObservableCollection<PluginItem> Plugins
	{
		get
		{
			return _plugins;
		}
		set
		{
			_plugins = value;
			OnPropertyChanged("Plugins");
		}
	}

	public string StatusMessage
	{
		get
		{
			return _statusMessage;
		}
		set
		{
			_statusMessage = value;
			OnPropertyChanged("StatusMessage");
		}
	}

	public bool IsLoading
	{
		get
		{
			return _isLoading;
		}
		set
		{
			_isLoading = value;
			OnPropertyChanged("IsLoading");
		}
	}

	public bool IsEmpty
	{
		get
		{
			return _isEmpty;
		}
		set
		{
			_isEmpty = value;
			OnPropertyChanged("IsEmpty");
		}
	}

	public ICommand RefreshCommand { get; }

	public ICommand AddPluginCommand { get; }

	public ICommand TogglePluginCommand { get; }

	public ICommand DeletePluginCommand { get; }

	public ICommand SortCommand { get; }

	public ICommand OpenFolderCommand { get; }

	public event EventHandler<string>? DuplicateDetected;

	public event PropertyChangedEventHandler? PropertyChanged;

	public PluginViewModel()
	{
		_pluginsPath = Path.Combine(AppContext.BaseDirectory, "Plugins");
		Plugins = new ObservableCollection<PluginItem>();
		RefreshCommand = new RelayCommand(LoadPlugins);
		AddPluginCommand = new RelayCommand(AddPluginAsync);
		TogglePluginCommand = new RelayCommand<PluginItem>(TogglePlugin);
		DeletePluginCommand = new RelayCommand<PluginItem>(DeletePlugin);
		SortCommand = new RelayCommand<string>(SortPlugins);
		OpenFolderCommand = new RelayCommand(OpenPluginFolder);
	}

	private void EnsureDirectoryExists()
	{
		if (!Directory.Exists(_pluginsPath))
		{
			Directory.CreateDirectory(_pluginsPath);
		}
	}

	private void UpdateIsEmpty()
	{
		IsEmpty = Plugins == null || Plugins.Count == 0;
	}

	private (string? Name, string? Developer, string? Description) GetPluginInfoFromConfig(string? configPath)
	{
		if (string.IsNullOrEmpty(configPath) || !File.Exists(configPath))
		{
			return (Name: null, Developer: null, Description: null);
		}
		string item = null;
		string item2 = null;
		string item3 = null;
		try
		{
			string[] array = File.ReadAllLines(configPath);
			bool flag = false;
			string[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				string text = array2[i].Trim();
				if (string.IsNullOrWhiteSpace(text))
				{
					continue;
				}
				if (text.StartsWith("[") && text.EndsWith("]"))
				{
					flag = text.Equals("[General]", StringComparison.OrdinalIgnoreCase);
				}
				else
				{
					if (!flag)
					{
						continue;
					}
					string[] array3 = text.Split('=', 2);
					if (array3.Length == 2)
					{
						string text2 = array3[0].Trim();
						string text3 = array3[1].Trim();
						if (text2.Equals("Name", StringComparison.OrdinalIgnoreCase))
						{
							item = text3;
						}
						else if (text2.Equals("Developer", StringComparison.OrdinalIgnoreCase))
						{
							item2 = text3;
						}
						else if (text2.Equals("Description", StringComparison.OrdinalIgnoreCase))
						{
							item3 = text3;
						}
					}
				}
			}
		}
		catch
		{
		}
		return (Name: item, Developer: item2, Description: item3);
	}

	public void LoadPlugins()
	{
		try
		{
			IsLoading = true;
			EnsureDirectoryExists();
			Plugins.Clear();
			DirectoryInfo[] directories = new DirectoryInfo(_pluginsPath).GetDirectories();
			Dictionary<string, List<string>> dictionary = new Dictionary<string, List<string>>();
			PluginGameVersionGuard service = App.GetService<PluginGameVersionGuard>();
			DirectoryInfo[] array = directories;
			foreach (DirectoryInfo directoryInfo in array)
			{
				FileInfo fileInfo = directoryInfo.GetFiles("config.ini").FirstOrDefault() ?? directoryInfo.GetFiles("*.ini").FirstOrDefault();
				PluginGameVersionStatus pluginGameVersionStatus = service.Inspect(directoryInfo.FullName, fileInfo?.FullName);
				if (pluginGameVersionStatus.IsBlocked)
				{
					service.TryDisablePlugin(directoryInfo.FullName, fileInfo?.FullName, out string _);
				}
				FileInfo fileInfo2 = directoryInfo.GetFiles("*.dll").FirstOrDefault();
				FileInfo fileInfo3 = directoryInfo.GetFiles("*.dll.disabled").FirstOrDefault() ?? directoryInfo.GetFiles("*.disabled").FirstOrDefault();
				FileInfo fileInfo4 = fileInfo2 ?? fileInfo3;
				if (fileInfo4 == null)
				{
					continue;
				}
				bool isEnabled = fileInfo2 != null && !pluginGameVersionStatus.IsBlocked;
				if (fileInfo == null)
				{
					string text = Path.Combine(directoryInfo.FullName, "config.ini");
					string contents = $"[General]\r\nFile = {fileInfo4.Name}\r\nName = {directoryInfo.Name}\r\nDescription = Auto-generated config\r\n";
					File.WriteAllText(text, contents, Encoding.UTF8);
					fileInfo = new FileInfo(text);
				}
				string text2 = fileInfo4.Name;
				string developer = "";
				string text3 = "";
				if (fileInfo != null)
				{
					(string, string, string) pluginInfoFromConfig = GetPluginInfoFromConfig(fileInfo.FullName);
					if (!string.IsNullOrEmpty(pluginInfoFromConfig.Item1))
					{
						(text2, _, _) = pluginInfoFromConfig;
					}
					if (!string.IsNullOrEmpty(pluginInfoFromConfig.Item2))
					{
						developer = pluginInfoFromConfig.Item2;
					}
					if (!string.IsNullOrEmpty(pluginInfoFromConfig.Item3))
					{
						text3 = pluginInfoFromConfig.Item3;
					}
				}
				if (!string.IsNullOrEmpty(text3) && PluginContentTranslationService.Instance.TryGetCachedTranslation(text3, out string translated))
				{
					text3 = translated;
				}
				if (!dictionary.ContainsKey(text2))
				{
					dictionary[text2] = new List<string>();
				}
				dictionary[text2].Add(directoryInfo.Name);
				PluginItem item = new PluginItem
				{
					FileName = fileInfo4.Name,
					DisplayName = text2,
					Developer = developer,
					Description = text3,
					FullPath = fileInfo4.FullName,
					DirectoryPath = directoryInfo.FullName,
					ConfigFilePath = fileInfo?.FullName,
					IsEnabled = isEnabled,
					FileSize = fileInfo4.Length,
					DateModified = fileInfo4.LastWriteTime
				};
				ApplyGameVersionDisplay(item, pluginGameVersionStatus);
				Plugins.Add(item);
			}
			StatusMessage = string.Format("Plugin_LoadDoneCount_Format".GetLocalized(), Plugins.Count);
			CheckForDuplicates(dictionary);
			QueueDescriptionTranslation(Plugins.ToArray());
		}
		catch (Exception ex)
		{
			StatusMessage = string.Format("Common_LoadFailed_Format".GetLocalized(), ex.Message);
		}
		finally
		{
			IsLoading = false;
			UpdateIsEmpty();
		}
	}

	private void CheckForDuplicates(Dictionary<string, List<string>> tracker)
	{
		List<KeyValuePair<string, List<string>>> list = tracker.Where<KeyValuePair<string, List<string>>>((KeyValuePair<string, List<string>> kv) => kv.Value.Count > 1).ToList();
		if (!list.Any())
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("PluginPage_DuplicateDetectedHeader".GetLocalized());
		stringBuilder.AppendLine();
		foreach (KeyValuePair<string, List<string>> item in list)
		{
			stringBuilder.AppendLine(string.Format("PluginPage_DuplicatePluginNameFormat".GetLocalized(), item.Key));
			stringBuilder.AppendLine("PluginPage_DuplicateConflictsHeader".GetLocalized());
			foreach (string item2 in item.Value)
			{
				stringBuilder.AppendLine(string.Format("PluginPage_DuplicateFolderItemFormat".GetLocalized(), item2));
			}
			stringBuilder.AppendLine();
		}
		stringBuilder.AppendLine("PluginPage_DuplicateHint".GetLocalized());
		this.DuplicateDetected?.Invoke(this, stringBuilder.ToString());
	}

	private async void AddPluginAsync()
	{
		_ = 1;
		try
		{
			string text = await FilePickerService.PickOpenFileAsync(null, new(string, string[])[1] { ("Plugin_PluginFiles".GetLocalized(), new string[1] { ".dll" }) }, PickerLocationId.ComputerFolder, delegate(string msg)
			{
				StatusMessage = msg;
			});
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			EnsureDirectoryExists();
			string fileName = Path.GetFileName(text);
			string folderName = Path.GetFileNameWithoutExtension(fileName);
			string destFolderPath = Path.Combine(_pluginsPath, folderName);
			string installBlockReason = App.GetService<LightweightPluginService>().GetInstallBlockReason(folderName, fileName);
			if (installBlockReason != null)
			{
				StatusMessage = installBlockReason;
				NotifyPluginOperationBlocked(installBlockReason);
				return;
			}
			if (!Directory.Exists(destFolderPath))
			{
				Directory.CreateDirectory(destFolderPath);
			}
			string text2 = Path.Combine(destFolderPath, fileName);
			File.Copy(text, text2, overwrite: true);
			await App.GetService<PluginProvenanceStore>().RecordAsync(folderName, "launcher_import", text2, null);
			string path = Path.Combine(destFolderPath, "config.ini");
			if (!File.Exists(path))
			{
				string contents = $"[General]\r\nFile = {fileName}\r\nName = {folderName}\r\nDescription = Auto-generated config\r\n";
				File.WriteAllText(path, contents, Encoding.UTF8);
			}
			StatusMessage = string.Format("Plugin_AddPlugin_Format".GetLocalized(), folderName);
			LoadPlugins();
		}
		catch (Exception ex)
		{
			StatusMessage = string.Format("Plugin_AddFailed_Format".GetLocalized(), ex.Message);
		}
	}

	private static void ApplyGameVersionDisplay(PluginItem item, PluginGameVersionStatus status)
	{
		PluginGameVersionSupport support = status.Support;
		bool flag = (((uint)(support - 1) <= 1u || support == PluginGameVersionSupport.Unknown) ? true : false);
		bool flag2 = flag;
		item.GameVersionText = ((flag2 && !string.IsNullOrEmpty(status.DeclaredRule)) ? string.Format("PluginGameVersion_Supported_Format".GetLocalized(), status.DeclaredRule) : string.Empty);
		item.IsVersionBlocked = status.IsBlocked;
		item.VersionBlockMessage = ((!status.IsBlocked) ? string.Empty : ((status.Support == PluginGameVersionSupport.Malformed) ? "PluginGameVersion_CardMalformed".GetLocalized() : string.Format("PluginGameVersion_CardUnsupported_Format".GetLocalized(), status.GameVersion)));
	}

	private void TogglePlugin(PluginItem? item)
	{
		if (item == null || !File.Exists(item.FullPath))
		{
			return;
		}
		if (item.FullPath.EndsWith(".disabled", StringComparison.OrdinalIgnoreCase))
		{
			PluginGameVersionStatus pluginGameVersionStatus = App.GetService<PluginGameVersionGuard>().Inspect(item.DirectoryPath, item.ConfigFilePath);
			ApplyGameVersionDisplay(item, pluginGameVersionStatus);
			if (pluginGameVersionStatus.IsBlocked)
			{
				StatusMessage = pluginGameVersionStatus.BlockMessage;
				NotifyPluginOperationBlocked(pluginGameVersionStatus.BlockMessage);
				item.RefreshState();
				return;
			}
			ConstraintService service = App.GetService<ConstraintService>();
			if (service.IsRestricted && LightweightPluginService.IsMainPluginPackage(Path.GetFileName(item.DirectoryPath), Path.GetFileName(item.FullPath)))
			{
				StatusMessage = service.BlockMessage;
				NotifyPluginOperationBlocked(service.BlockMessage);
				item.RefreshState();
				return;
			}
			string installBlockReason = App.GetService<LightweightPluginService>().GetInstallBlockReason(null, Path.GetFileName(item.FullPath));
			if (installBlockReason != null)
			{
				StatusMessage = installBlockReason;
				NotifyPluginOperationBlocked(installBlockReason);
				item.RefreshState();
				return;
			}
		}
		string text = string.Empty;
		try
		{
			bool flag;
			if (item.FullPath.EndsWith(".disabled", StringComparison.OrdinalIgnoreCase))
			{
				text = item.FullPath.Substring(0, item.FullPath.Length - ".disabled".Length);
				flag = true;
			}
			else
			{
				if (!item.FullPath.EndsWith(".dll", StringComparison.OrdinalIgnoreCase))
				{
					StatusMessage = "Plugin_UnrecognizedFile".GetLocalized();
					return;
				}
				text = item.FullPath + ".disabled";
				flag = false;
			}
			if (File.Exists(text))
			{
				StatusMessage = "Plugin_AddFailedAlreadyExists".GetLocalized();
				item.RefreshState();
				return;
			}
			File.Move(item.FullPath, text);
			item.FullPath = text;
			item.FileName = Path.GetFileName(text);
			item.IsEnabled = flag;
			StatusMessage = string.Format("Plugin_StateChanged_Format".GetLocalized(), flag ? "Common_Enable".GetLocalized() : "Common_Disable".GetLocalized(), item.DisplayName);
		}
		catch (Exception ex)
		{
			string text2 = FileLockHelper.FindLockedFile(item.FullPath, text);
			if (text2 != null)
			{
				StatusMessage = FileLockHelper.GetLockedFileMessage(text2);
				NotifyPluginLockedFile(text2);
				item.RefreshState();
			}
			else
			{
				StatusMessage = string.Format("Plugin_SwitchStateFailed_Format".GetLocalized(), ex.Message);
				item.RefreshState();
			}
		}
	}

	private static void NotifyPluginLockedFile(string lockedFilePath)
	{
		WeakReferenceMessenger.Default.Send(new NotificationMessage(FileLockHelper.GetLockedFileTitle(), FileLockHelper.GetLockedFileMessage(lockedFilePath), NotificationType.Error, 8000));
	}

	private static void NotifyPluginOperationBlocked(string message)
	{
		WeakReferenceMessenger.Default.Send(new NotificationMessage("AdminWarningTitle".GetLocalized(), message, NotificationType.Warning));
	}

	private void DeletePlugin(PluginItem? item)
	{
		if (item == null)
		{
			return;
		}
		if (Directory.Exists(item.DirectoryPath))
		{
			string text = FileLockHelper.FindLockedFileInDirectory(item.DirectoryPath);
			if (text != null)
			{
				StatusMessage = FileLockHelper.GetLockedFileMessage(text);
				NotifyPluginLockedFile(text);
				return;
			}
		}
		try
		{
			if (Directory.Exists(item.DirectoryPath))
			{
				Directory.Delete(item.DirectoryPath, recursive: true);
				Plugins.Remove(item);
				UpdateIsEmpty();
				StatusMessage = string.Format("Plugin_Deleted_Format".GetLocalized(), item.DisplayName);
			}
		}
		catch (Exception ex)
		{
			string text2 = FileLockHelper.FindLockedFileInDirectory(item.DirectoryPath);
			if (text2 != null)
			{
				StatusMessage = FileLockHelper.GetLockedFileMessage(text2);
				NotifyPluginLockedFile(text2);
			}
			else
			{
				StatusMessage = string.Format("Common_DeleteFailed_Format".GetLocalized(), ex.Message);
			}
		}
	}

	public void PerformRename(PluginItem item, string newName)
	{
		try
		{
			string directoryPath = item.DirectoryPath;
			string text = Directory.GetParent(directoryPath)?.FullName;
			if (text == null)
			{
				return;
			}
			string text2 = Path.Combine(text, newName);
			if (string.Equals(directoryPath, text2, StringComparison.OrdinalIgnoreCase))
			{
				return;
			}
			if (Directory.Exists(text2))
			{
				StatusMessage = "Plugin_RenameFailedExists".GetLocalized();
				return;
			}
			Directory.Move(directoryPath, text2);
			item.DirectoryPath = text2;
			string fileName = Path.GetFileName(item.FullPath);
			item.FullPath = Path.Combine(text2, fileName);
			if (item.HasConfig)
			{
				string fileName2 = Path.GetFileName(item.ConfigFilePath);
				item.ConfigFilePath = Path.Combine(text2, fileName2);
			}
			StatusMessage = "Plugin_RenameSuccess".GetLocalized();
		}
		catch (Exception ex)
		{
			string text3 = FileLockHelper.FindLockedFileInDirectory(item.DirectoryPath);
			if (text3 != null)
			{
				StatusMessage = FileLockHelper.GetLockedFileMessage(text3);
				NotifyPluginLockedFile(text3);
			}
			else
			{
				StatusMessage = string.Format("Plugin_RenameFailed_Format".GetLocalized(), ex.Message);
			}
		}
	}

	private void SortPlugins(string? sortType)
	{
		if (string.IsNullOrEmpty(sortType))
		{
			return;
		}
		List<PluginItem> list = (sortType switch
		{
			"Name" => Plugins.OrderBy((PluginItem x) => x.DisplayName), 
			"Size" => Plugins.OrderByDescending((PluginItem x) => x.FileSize), 
			"Date" => Plugins.OrderByDescending((PluginItem x) => x.DateModified), 
			"Status" => Plugins.OrderByDescending((PluginItem x) => x.IsEnabled), 
			_ => Plugins.OrderBy((PluginItem x) => x.DisplayName), 
		}).ToList();
		Plugins.Clear();
		foreach (PluginItem item in list)
		{
			Plugins.Add(item);
		}
		StatusMessage = "Plugin_ListSorted".GetLocalized();
	}

	private void OpenPluginFolder()
	{
		try
		{
			EnsureDirectoryExists();
			Process.Start(new ProcessStartInfo
			{
				FileName = _pluginsPath,
				UseShellExecute = true,
				Verb = "open"
			});
		}
		catch
		{
		}
	}

	private void QueueDescriptionTranslation(IReadOnlyList<PluginItem> items)
	{
		int version = Interlocked.Increment(ref _descriptionTranslationVersion);
		if (items.Count != 0 && PluginContentTranslationService.Instance.ShouldTranslate)
		{
			TranslateDescriptionsAsync(version, items);
		}
	}

	private async Task TranslateDescriptionsAsync(int version, IReadOnlyList<PluginItem> items)
	{
		PluginContentTranslationService translator = PluginContentTranslationService.Instance;
		try
		{
			foreach (PluginItem item in items)
			{
				if (version != Volatile.Read(in _descriptionTranslationVersion))
				{
					return;
				}
				string original = item.Description;
				if (string.IsNullOrWhiteSpace(original))
				{
					continue;
				}
				string translated = await translator.TranslateAsync(original, original);
				if (version != Volatile.Read(in _descriptionTranslationVersion))
				{
					return;
				}
				if (!string.Equals(translated, original, StringComparison.Ordinal))
				{
					PluginContentTranslationService.RunOnUiThread(delegate
					{
						item.Description = translated;
					});
				}
			}
		}
		catch (Exception)
		{
		}
	}

	protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
	{
		this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
