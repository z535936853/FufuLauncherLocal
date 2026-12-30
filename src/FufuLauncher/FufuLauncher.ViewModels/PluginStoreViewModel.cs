using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using FufuLauncher.Models;
using FufuLauncher.Services;
using FufuLauncher.Views;
using Microsoft.UI;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using WinRT;
using WinRT.FufuLauncherVtableClasses;

namespace FufuLauncher.ViewModels;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Data.INotifyPropertyChanged")]
[WinRTExposedType(typeof(FufuLauncher_Models_FufuCloudUigfUidItemWinRTTypeDetails))]
public class PluginStoreViewModel : INotifyPropertyChanged
{
	private int _storeDescriptionTranslationVersion;

	private readonly PluginStoreService _storeService;

	private readonly LuaPluginInstaller _luaInstaller;

	private readonly ILocalSettingsService _localSettingsService;

	private readonly string _pluginsDir;

	private DispatcherQueue? _dispatcher;

	private ObservableCollection<PluginStoreItem> _plugins = new ObservableCollection<PluginStoreItem>();

	private ObservableCollection<PluginStoreCategory> _categories = new ObservableCollection<PluginStoreCategory>();

	private PluginStoreCategory? _selectedCategory;

	private string _searchText = string.Empty;

	private string _sortMode = "popular";

	private bool _isLoading;

	private bool _isEmpty;

	private bool _hasError;

	private string _errorMessage = string.Empty;

	private string _statusMessage = string.Empty;

	private int _currentPage = 1;

	private int _totalPages = 1;

	private int _totalPlugins;

	private bool _hasContent;

	private bool _isMirrorAccelerationEnabled = true;

	private CancellationTokenSource? _installCts;

	private readonly HashSet<string> _installingPluginIds = new HashSet<string>(StringComparer.Ordinal);

	private static readonly string CurrentAppVersion = Assembly.GetEntryAssembly()?.GetName().Version?.ToString() ?? "1.0.0.0";

	private bool _isStoreBusy;

	private bool _installCancelRequested;

	private PluginInstallWindow? _operationWindow;

	private PluginInstallOutcome _operationOutcome;

	public ObservableCollection<PluginStoreItem> Plugins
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

	public ObservableCollection<PluginStoreCategory> Categories
	{
		get
		{
			return _categories;
		}
		set
		{
			_categories = value;
			OnPropertyChanged("Categories");
		}
	}

	public PluginStoreCategory? SelectedCategory
	{
		get
		{
			return _selectedCategory;
		}
		set
		{
			_selectedCategory = value;
			SyncCategorySelection();
			OnPropertyChanged("SelectedCategory");
		}
	}

	public string SearchText
	{
		get
		{
			return _searchText;
		}
		set
		{
			_searchText = value;
			OnPropertyChanged("SearchText");
		}
	}

	public string SortMode
	{
		get
		{
			return _sortMode;
		}
		set
		{
			_sortMode = value;
			OnPropertyChanged("SortMode");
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
			OnPageStateChanged();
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
			OnPageStateChanged();
		}
	}

	public bool HasError
	{
		get
		{
			return _hasError;
		}
		set
		{
			_hasError = value;
			OnPropertyChanged("HasError");
			OnPageStateChanged();
		}
	}

	public bool ShowSkeleton
	{
		get
		{
			if (IsLoading)
			{
				return !_hasContent;
			}
			return false;
		}
	}

	public bool IsRefreshing
	{
		get
		{
			if (IsLoading)
			{
				return _hasContent;
			}
			return false;
		}
	}

	public bool ShowError
	{
		get
		{
			if (HasError)
			{
				return !IsLoading;
			}
			return false;
		}
	}

	public bool ShowEmpty
	{
		get
		{
			if (IsEmpty && !IsLoading)
			{
				return !HasError;
			}
			return false;
		}
	}

	public bool ShowGrid
	{
		get
		{
			if (!HasError && !IsEmpty)
			{
				if (!_hasContent)
				{
					return !IsLoading;
				}
				return true;
			}
			return false;
		}
	}

	public bool ShowPagination
	{
		get
		{
			if (ShowGrid)
			{
				return TotalPages > 1;
			}
			return false;
		}
	}

	public string ErrorMessage
	{
		get
		{
			return _errorMessage;
		}
		set
		{
			_errorMessage = value;
			OnPropertyChanged("ErrorMessage");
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

	public int CurrentPage
	{
		get
		{
			return _currentPage;
		}
		set
		{
			_currentPage = value;
			OnPropertyChanged("CurrentPage");
			OnPropertyChanged("CanGoPrev");
			OnPropertyChanged("CanGoNext");
			OnPropertyChanged("PageInfo");
		}
	}

	public int TotalPages
	{
		get
		{
			return _totalPages;
		}
		set
		{
			_totalPages = value;
			OnPropertyChanged("TotalPages");
			OnPropertyChanged("CanGoNext");
			OnPropertyChanged("PageInfo");
			OnPropertyChanged("ShowPagination");
		}
	}

	public int TotalPlugins
	{
		get
		{
			return _totalPlugins;
		}
		set
		{
			_totalPlugins = value;
			OnPropertyChanged("TotalPlugins");
			OnPropertyChanged("PageInfo");
		}
	}

	public bool CanGoPrev => CurrentPage > 1;

	public bool CanGoNext => CurrentPage < TotalPages;

	public string PageInfo
	{
		get
		{
			if (TotalPages <= 0)
			{
				return "";
			}
			return $"{CurrentPage} / {TotalPages}";
		}
	}

	public bool IsStoreBusy
	{
		get
		{
			return _isStoreBusy;
		}
		private set
		{
			if (_isStoreBusy != value)
			{
				_isStoreBusy = value;
				OnPropertyChanged("IsStoreBusy");
				OnPropertyChanged("CanInteractWithStore");
			}
		}
	}

	public bool CanInteractWithStore => !_isStoreBusy;

	public bool IsMirrorAccelerationEnabled
	{
		get
		{
			return _isMirrorAccelerationEnabled;
		}
		set
		{
			if (_isMirrorAccelerationEnabled != value)
			{
				_isMirrorAccelerationEnabled = value;
				OnPropertyChanged("IsMirrorAccelerationEnabled");
				_localSettingsService.SaveSettingAsync("IsPluginMirrorAccelerationEnabled", value);
			}
		}
	}

	public ICommand RefreshCommand { get; }

	public ICommand SearchCommand { get; }

	public ICommand SortCommand { get; }

	public ICommand SelectCategoryCommand { get; }

	public ICommand InstallCommand { get; }

	public ICommand UninstallCommand { get; }

	public ICommand NextPageCommand { get; }

	public ICommand PrevPageCommand { get; }

	public ICommand AddPrivatePluginCommand { get; }

	public ICommand LuaTestCommand { get; }

	public event PropertyChangedEventHandler? PropertyChanged;

	private async Task LoadCategoriesAsync()
	{
		try
		{
			List<PluginStoreCategory> list = await _storeService.GetCategoriesAsync();
			if (list.Count <= 0)
			{
				return;
			}
			Categories.Clear();
			Categories.Add(new PluginStoreCategory
			{
				Key = "",
				DisplayName = "PluginStoreAll".GetLocalized(),
				Icon = "\ue71d"
			});
			foreach (PluginStoreCategory item in list)
			{
				Categories.Add(item);
			}
			SelectedCategory = Categories.FirstOrDefault();
		}
		catch (Exception)
		{
			if (Categories.Count == 0)
			{
				Categories.Clear();
				Categories.Add(new PluginStoreCategory
				{
					Key = "",
					DisplayName = "PluginStoreAll".GetLocalized(),
					Icon = "\ue71d"
				});
				Categories.Add(new PluginStoreCategory
				{
					Key = "utility",
					DisplayName = "PluginStoreCategoryUtility".GetLocalized(),
					Icon = "\ue90f"
				});
				Categories.Add(new PluginStoreCategory
				{
					Key = "gameplay",
					DisplayName = "PluginStoreCategoryGameplay".GetLocalized(),
					Icon = "\ue7fc"
				});
				Categories.Add(new PluginStoreCategory
				{
					Key = "visuals",
					DisplayName = "PluginStoreCategoryVisuals".GetLocalized(),
					Icon = "\ue790"
				});
				SelectedCategory = Categories.FirstOrDefault();
			}
		}
	}

	public async Task LoadPluginsAsync()
	{
		if (!LocalFiles.HasOnlineStore)
		{
			Plugins.Clear();
			IsLoading = false;
			HasError = false;
			StatusMessage = "本地版未连接在线商城";
			return;
		}
		try
		{
			IsLoading = true;
			HasError = false;
			ErrorMessage = string.Empty;
			StatusMessage = "PluginStoreLoading".GetLocalized();
			string text = SelectedCategory?.Key;
			string search = (string.IsNullOrWhiteSpace(SearchText) ? null : SearchText.Trim());
			PluginListData pluginListData = await _storeService.GetPluginListAsync(string.IsNullOrEmpty(text) ? null : text, search, SortMode, CurrentPage);
			Dictionary<string, (double, string, long, long, long)> dictionary = new Dictionary<string, (double, string, long, long, long)>(StringComparer.Ordinal);
			if (_installingPluginIds.Count > 0)
			{
				foreach (PluginStoreItem plugin in Plugins)
				{
					if (_installingPluginIds.Contains(plugin.Id))
					{
						dictionary[plugin.Id] = (plugin.InstallProgressPercent, plugin.InstallStatusText, plugin.DownloadedBytes, plugin.TotalDownloadBytes, plugin.DownloadSpeedBytesPerSecond);
					}
				}
			}
			Plugins.Clear();
			if (pluginListData.Plugins != null)
			{
				foreach (PluginStoreItem plugin2 in pluginListData.Plugins)
				{
					if (_installingPluginIds.Contains(plugin2.Id))
					{
						plugin2.State = StorePluginState.Installing;
						plugin2.IsInstallInProgress = true;
						if (dictionary.TryGetValue(plugin2.Id, out var value))
						{
							plugin2.InstallProgressPercent = value.Item1;
							plugin2.InstallProgress = (int)Math.Round(value.Item1);
							plugin2.InstallStatusText = value.Item2;
							plugin2.DownloadedBytes = value.Item3;
							plugin2.TotalDownloadBytes = value.Item4;
							plugin2.DownloadSpeedBytesPerSecond = value.Item5;
						}
						else
						{
							plugin2.InstallProgress = 0;
							plugin2.InstallProgressPercent = 0.0;
							plugin2.InstallStatusText = "PluginStoreDownloadingLua".GetLocalized();
						}
					}
					else
					{
						UpdateLocalState(plugin2);
					}
					ApplyCachedTranslations(plugin2);
					Plugins.Add(plugin2);
				}
			}
			TotalPlugins = pluginListData.Total;
			TotalPages = ((pluginListData.Total <= 0) ? 1 : ((int)Math.Ceiling((double)pluginListData.Total / 20.0)));
			_hasContent = Plugins.Count > 0;
			IsEmpty = Plugins.Count == 0;
			if (IsEmpty)
			{
				if (!string.IsNullOrWhiteSpace(SearchText) || (SelectedCategory != null && !string.IsNullOrEmpty(SelectedCategory.Key)))
				{
					StatusMessage = "PluginStoreNoMatch".GetLocalized();
				}
				else
				{
					StatusMessage = "PluginStoreNoAvailable".GetLocalized();
				}
			}
			else
			{
				StatusMessage = string.Format("PluginStoreTotalPlugins".GetLocalized(), TotalPlugins);
			}
			QueueDescriptionTranslation(Plugins.ToArray());
		}
		catch (InvalidOperationException ex)
		{
			HasError = true;
			ErrorMessage = ex.Message;
			StatusMessage = "PluginStoreConnectionFailed".GetLocalized();
			_hasContent = false;
			IsEmpty = Plugins.Count == 0;
		}
		catch (Exception)
		{
			HasError = true;
			ErrorMessage = "PluginStoreLoadFailed".GetLocalized();
			StatusMessage = "PluginStoreError".GetLocalized();
			_hasContent = false;
			IsEmpty = Plugins.Count == 0;
		}
		finally
		{
			IsLoading = false;
		}
	}

	private async Task SearchAsync()
	{
		CurrentPage = 1;
		await LoadPluginsAsync();
	}

	private async Task SortAsync(string sortMode)
	{
		SortMode = sortMode;
		CurrentPage = 1;
		await LoadPluginsAsync();
	}

	private async Task SelectCategoryAsync(PluginStoreCategory category)
	{
		SelectedCategory = category;
		CurrentPage = 1;
		await LoadPluginsAsync();
	}

	public async Task GoToPageAsync(int page)
	{
		if (page >= 1 && page <= TotalPages)
		{
			CurrentPage = page;
			await LoadPluginsAsync();
		}
	}

	private static void ApplyCachedTranslations(PluginStoreItem plugin)
	{
		PluginContentTranslationService instance = PluginContentTranslationService.Instance;
		if (!string.IsNullOrWhiteSpace(plugin.Description) && instance.TryGetCachedTranslation(plugin.Description, out string translated))
		{
			plugin.Description = translated;
		}
		if (!string.IsNullOrWhiteSpace(plugin.LongDescription) && instance.TryGetCachedTranslation(plugin.LongDescription, out string translated2))
		{
			plugin.LongDescription = translated2;
		}
	}

	private void QueueDescriptionTranslation(IReadOnlyList<PluginStoreItem> items)
	{
		int version = Interlocked.Increment(ref _storeDescriptionTranslationVersion);
		if (items.Count != 0 && PluginContentTranslationService.Instance.ShouldTranslate)
		{
			TranslateDescriptionsAsync(version, items);
		}
	}

	private async Task TranslateDescriptionsAsync(int version, IReadOnlyList<PluginStoreItem> items)
	{
		PluginContentTranslationService translator = PluginContentTranslationService.Instance;
		try
		{
			foreach (PluginStoreItem item in items)
			{
				if (version != Volatile.Read(in _storeDescriptionTranslationVersion))
				{
					return;
				}
				string original = item.Description;
				if (!string.IsNullOrWhiteSpace(original))
				{
					string translated = await translator.TranslateAsync(original, original);
					if (version != Volatile.Read(in _storeDescriptionTranslationVersion))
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
				string originalLongDescription = item.LongDescription;
				if (string.IsNullOrWhiteSpace(originalLongDescription))
				{
					continue;
				}
				string translatedLongDescription = await translator.TranslateAsync(originalLongDescription, originalLongDescription);
				if (version != Volatile.Read(in _storeDescriptionTranslationVersion))
				{
					return;
				}
				if (!string.Equals(translatedLongDescription, originalLongDescription, StringComparison.Ordinal))
				{
					PluginContentTranslationService.RunOnUiThread(delegate
					{
						item.LongDescription = translatedLongDescription;
					});
				}
			}
		}
		catch (Exception)
		{
		}
	}

	public PluginStoreViewModel(PluginStoreService storeService, LuaPluginInstaller luaInstaller, ILocalSettingsService localSettingsService)
	{
		_pluginsDir = Path.Combine(AppContext.BaseDirectory, "Plugins");
		_storeService = storeService;
		_luaInstaller = luaInstaller;
		_localSettingsService = localSettingsService;
		_luaInstaller.ProgressChanged += OnInstallProgress;
		PluginContentTranslationService.Instance.EnabledChanged += OnContentTranslationSettingChanged;
		RefreshCommand = new RelayCommand(async delegate
		{
			await LoadPluginsAsync();
		});
		SearchCommand = new RelayCommand(async delegate
		{
			await SearchAsync();
		});
		SortCommand = new RelayCommand<string>(async delegate(string? s)
		{
			await SortAsync(s);
		});
		SelectCategoryCommand = new RelayCommand<PluginStoreCategory>(async delegate(PluginStoreCategory? cat)
		{
			await SelectCategoryAsync(cat);
		});
		InstallCommand = new RelayCommand<PluginStoreItem>(async delegate(PluginStoreItem? item)
		{
			await InstallPluginAsync(item);
		});
		UninstallCommand = new RelayCommand<PluginStoreItem>(async delegate(PluginStoreItem? item)
		{
			await UninstallPluginAsync(item);
		});
		NextPageCommand = new RelayCommand(async delegate
		{
			await GoToPageAsync(_currentPage + 1);
		});
		PrevPageCommand = new RelayCommand(async delegate
		{
			await GoToPageAsync(_currentPage - 1);
		});
		AddPrivatePluginCommand = new RelayCommand(async delegate
		{
			await AddPrivatePluginAsync();
		});
		LuaTestCommand = new RelayCommand(async delegate
		{
			await ExecuteLuaTestAsync();
		});
	}

	private void SyncCategorySelection()
	{
		foreach (PluginStoreCategory category in Categories)
		{
			category.IsSelected = category == _selectedCategory;
		}
	}

	private void OnPageStateChanged()
	{
		OnPropertyChanged("ShowSkeleton");
		OnPropertyChanged("IsRefreshing");
		OnPropertyChanged("ShowError");
		OnPropertyChanged("ShowEmpty");
		OnPropertyChanged("ShowGrid");
		OnPropertyChanged("ShowPagination");
	}

	private void OnContentTranslationSettingChanged(object? sender, EventArgs e)
	{
		PluginContentTranslationService.RunOnUiThread(delegate
		{
			if (Plugins.Count != 0)
			{
				LoadPluginsAsync();
			}
		});
	}

	private async Task LoadMirrorAccelerationSettingAsync()
	{
		try
		{
			object obj = await _localSettingsService.ReadSettingAsync("IsPluginMirrorAccelerationEnabled");
			_isMirrorAccelerationEnabled = obj == null || Convert.ToBoolean(obj);
			OnPropertyChanged("IsMirrorAccelerationEnabled");
		}
		catch (Exception)
		{
		}
	}

	public async Task InitializeAsync()
	{
		_dispatcher = DispatcherQueue.GetForCurrentThread();
		await LoadMirrorAccelerationSettingAsync();
		await LoadPluginsAsync();
	}

	protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
	{
		this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	private static Task<string?> ShowGeetestCaptchaAsync(string verifyUrl)
	{
		return PluginCaptchaDialog.ShowAsync(verifyUrl);
	}

	private static async Task ShowMinVersionWarningAsync(PluginStoreItem item)
	{
		(App.MainWindow?.DispatcherQueue)?.TryEnqueue(async delegate
		{
			try
			{
				XamlRoot xamlRoot = App.MainWindow?.Content?.XamlRoot;
				if ((object)xamlRoot != null)
				{
					await new ContentDialog
					{
						Title = "PluginStore_VersionTooLowTitle".GetLocalized(),
						Content = string.Format("PluginStore_VersionTooLowMessage_Format".GetLocalized(), item.Name, item.MinAppVersion, CurrentAppVersion),
						CloseButtonText = "Common_GotIt".GetLocalized(),
						DefaultButton = ContentDialogButton.Close,
						XamlRoot = xamlRoot
					}.ShowAsync();
				}
			}
			catch (Exception)
			{
			}
		});
	}

	private static async Task<string?> ShowPrivateAccessDialogAsync(PluginStoreItem item)
	{
		TaskCompletionSource<string?> tcs = new TaskCompletionSource<string>();
		DispatcherQueue dispatcherQueue = App.MainWindow?.DispatcherQueue;
		if ((object)dispatcherQueue == null)
		{
			return null;
		}
		if (!dispatcherQueue.TryEnqueue(async delegate
		{
			try
			{
				TextBox inputBox = new TextBox
				{
					PlaceholderText = "PluginStore_AccessKey".GetLocalized(),
					Width = 300.0
				};
				StackPanel stackPanel = new StackPanel
				{
					Spacing = 12.0
				};
				stackPanel.Children.Add(new TextBlock
				{
					Text = string.Format("PluginStore_PrivatePluginKeyPrompt_Format".GetLocalized(), item.Name, item.Id),
					TextWrapping = TextWrapping.Wrap,
					Margin = new Thickness(0.0, 0.0, 0.0, 8.0)
				});
				stackPanel.Children.Add(inputBox);
				XamlRoot xamlRoot = App.MainWindow?.Content?.XamlRoot;
				if ((object)xamlRoot == null)
				{
					tcs.TrySetResult(null);
				}
				else if (await new ContentDialog
				{
					Title = "PluginStore_PrivatePluginTitle".GetLocalized(),
					Content = stackPanel,
					PrimaryButtonText = "Common_Confirm".GetLocalized(),
					SecondaryButtonText = "Common_Cancel".GetLocalized(),
					DefaultButton = ContentDialogButton.Primary,
					XamlRoot = xamlRoot
				}.ShowAsync() == ContentDialogResult.Primary && !string.IsNullOrWhiteSpace(inputBox.Text))
				{
					tcs.TrySetResult(inputBox.Text.Trim());
				}
				else
				{
					tcs.TrySetResult(null);
				}
			}
			catch (Exception)
			{
				tcs.TrySetResult(null);
			}
		}))
		{
			return null;
		}
		return await tcs.Task;
	}

	private void CancelInstall(PluginStoreItem item)
	{
		if (item != null && item.IsInstallInProgress)
		{
			_installCancelRequested = true;
			_installCts?.Cancel();
			item.InstallStatusText = "PluginStoreCancelling".GetLocalized();
			item.DownloadSpeedBytesPerSecond = 0L;
		}
	}

	private async Task InstallPluginAsync(PluginStoreItem item)
	{
		if (item == null || item.IsInstallInProgress || _installCts != null || IsStoreBusy)
		{
			return;
		}
		bool preserveExisting = Directory.Exists(Path.Combine(_pluginsDir, item.Id));
		if (string.IsNullOrWhiteSpace(item.MinAppVersion) || IsVersionSatisfied(CurrentAppVersion, item.MinAppVersion))
		{
			PluginInstallOutcome outcome = PluginInstallOutcome.Running;
			_installCancelRequested = false;
			try
			{
				_installCts = new CancellationTokenSource();
				_installingPluginIds.Add(item.Id);
				item.State = StorePluginState.Installing;
				item.IsInstallInProgress = true;
				item.InstallProgress = 0;
				item.InstallProgressPercent = 0.0;
				item.DownloadedBytes = 0L;
				item.TotalDownloadBytes = -1L;
				item.DownloadSpeedBytesPerSecond = 0L;
				item.InstallStatusText = "PluginStoreVerifying".GetLocalized();
				BeginOperation(item, isUninstall: false);
				if (item.IsPrivate && string.IsNullOrWhiteSpace(item.AccessToken))
				{
					item.InstallStatusText = "PluginStorePrivateAccessRequired".GetLocalized();
					string text = await ShowPrivateAccessDialogAsync(item);
					if (string.IsNullOrWhiteSpace(text))
					{
						_installingPluginIds.Remove(item.Id);
						item.State = StorePluginState.Available;
						item.InstallProgress = 0;
						item.InstallStatusText = "PluginStoreCancelled".GetLocalized();
						outcome = PluginInstallOutcome.Cancelled;
						return;
					}
					try
					{
						PrivateAccessResponse privateAccessResponse = await _storeService.GetPrivateAccessAsync(item.Id, text);
						item.AccessToken = privateAccessResponse.AccessToken;
						item.ArchivePassword = privateAccessResponse.ArchivePassword;
						if (privateAccessResponse.Plugin != null)
						{
							item.Version = privateAccessResponse.Plugin.Version;
							item.FileHash = privateAccessResponse.Plugin.FileHash;
							item.LuaHash = privateAccessResponse.Plugin.LuaHash;
							item.LuaInstallUrl = privateAccessResponse.Plugin.LuaInstallUrl;
							item.LuaUninstallUrl = privateAccessResponse.Plugin.LuaUninstallUrl;
							item.DownloadUrl = privateAccessResponse.Plugin.DownloadUrl;
							item.SizeBytes = privateAccessResponse.Plugin.SizeBytes;
							item.DllFileName = privateAccessResponse.Plugin.DllFileName;
							item.ArchiveFileName = privateAccessResponse.Plugin.ArchiveFileName;
						}
					}
					catch (Exception ex)
					{
						_installingPluginIds.Remove(item.Id);
						item.State = StorePluginState.Available;
						item.InstallProgress = 0;
						item.InstallStatusText = "PluginStorePrivateAccessDenied".GetLocalized();
						StatusMessage = ex.Message;
						outcome = PluginInstallOutcome.Failed;
						return;
					}
				}
				outcome = await DoInstallAsync(item, preserveExisting);
				return;
			}
			catch (Exception ex2)
			{
				outcome = PluginInstallOutcome.Failed;
				_installingPluginIds.Remove(item.Id);
				item.State = StorePluginState.Available;
				item.InstallProgress = 0;
				item.InstallStatusText = "PluginStoreInstallFailedShort".GetLocalized();
				StatusMessage = string.Format("PluginStoreInstallFailed".GetLocalized(), ex2.Message);
				if (!preserveExisting)
				{
					CleanupPluginDir(item.Id);
				}
				return;
			}
			finally
			{
				_installingPluginIds.Remove(item.Id);
				item.IsInstallInProgress = false;
				_installCts?.Dispose();
				_installCts = null;
				item.ArchivePassword = null;
				if (preserveExisting && item.State == StorePluginState.Available)
				{
					UpdateLocalState(item);
				}
				if (outcome == PluginInstallOutcome.Failed && _installCancelRequested)
				{
					outcome = PluginInstallOutcome.Cancelled;
				}
				_installCancelRequested = false;
				_operationOutcome = outcome;
				FinishOperation(item);
			}
		}
		await ShowMinVersionWarningAsync(item);
		item.State = StorePluginState.Available;
		item.InstallProgress = 0;
		item.InstallStatusText = "PluginStoreVersionTooLow".GetLocalized();
	}

	private async Task<PluginInstallOutcome> DoInstallAsync(PluginStoreItem item, bool preserveExisting)
	{
		int maxCaptchaRetries = 3;
		int attempt = 0;
		while (attempt < maxCaptchaRetries)
		{
			try
			{
				item.InstallStatusText = ((attempt > 0) ? "PluginStoreRetrying".GetLocalized() : "PluginStoreDownloadingLua".GetLocalized());
				await _luaInstaller.ExecuteInstallScriptAsync(item.LuaInstallUrl, item.LuaHash, item.FileHash, _installCts?.Token ?? CancellationToken.None, item.DllFileName, item.Id, item.DlToken, item.AccessToken, item.DownloadUrl, item.ArchivePassword, item.ArchiveFileName);
				string pluginDir = Path.Combine(_pluginsDir, item.Id);
				_luaInstaller.EnsureConfigFileEntry(pluginDir, item.DllFileName);
				if (!IsPluginInstalledOnDisk(item.Id, out string _))
				{
					item.State = StorePluginState.Available;
					item.InstallProgress = 0;
					item.InstallStatusText = "PluginStoreInstallFailedShort".GetLocalized();
					StatusMessage = string.Format("PluginStoreInstallFailed".GetLocalized(), "PluginStoreInstallVerifyFailed".GetLocalized());
					if (!preserveExisting)
					{
						CleanupPluginDir(item.Id);
					}
					return PluginInstallOutcome.Failed;
				}
				await RecordStoreInstallAsync(item, pluginDir);
				item.InstallProgress = 100;
				item.InstallProgressPercent = 100.0;
				item.InstallStatusText = "PluginStoreInstallComplete".GetLocalized();
				item.DownloadSpeedBytesPerSecond = 0L;
				ApplyInstalledState(item);
				StatusMessage = string.Format("PluginStoreInstallSuccess".GetLocalized(), item.Name);
				return PluginInstallOutcome.Succeeded;
			}
			catch (CaptchaRequiredException ex)
			{
				item.InstallStatusText = "PluginStoreCaptchaRequired".GetLocalized();
				string text = await ShowGeetestCaptchaAsync(ex.VerifyUrl);
				if (string.IsNullOrWhiteSpace(text))
				{
					throw new OperationCanceledException("PluginStoreCaptchaCancelled".GetLocalized());
				}
				item.DlToken = text;
				attempt++;
			}
			catch (PrivatePluginAccessException ex2)
			{
				_ = ex2;
				item.InstallStatusText = "PluginStorePrivateAccessRequired".GetLocalized();
				string text2 = await ShowPrivateAccessDialogAsync(item);
				if (string.IsNullOrWhiteSpace(text2))
				{
					throw new OperationCanceledException("PluginStorePrivateAccessCancelled".GetLocalized());
				}
				PrivateAccessResponse privateAccessResponse = await _storeService.GetPrivateAccessAsync(item.Id, text2);
				item.AccessToken = privateAccessResponse.AccessToken;
				item.ArchivePassword = privateAccessResponse.ArchivePassword;
				if (privateAccessResponse.Plugin != null)
				{
					item.FileHash = privateAccessResponse.Plugin.FileHash;
					item.LuaHash = privateAccessResponse.Plugin.LuaHash;
					item.DownloadUrl = privateAccessResponse.Plugin.DownloadUrl;
					item.LuaInstallUrl = privateAccessResponse.Plugin.LuaInstallUrl;
					item.DllFileName = privateAccessResponse.Plugin.DllFileName;
					item.ArchiveFileName = privateAccessResponse.Plugin.ArchiveFileName;
				}
				attempt++;
			}
			catch (HashMismatchException ex3)
			{
				item.State = StorePluginState.Available;
				item.InstallProgress = 0;
				item.InstallStatusText = "PluginStoreHashFailed".GetLocalized();
				StatusMessage = string.Format("PluginStoreInstallFailed".GetLocalized(), ex3.Message);
				if (!preserveExisting)
				{
					CleanupPluginDir(item.Id);
				}
				return PluginInstallOutcome.Failed;
			}
			catch (SecurityViolationException ex4)
			{
				item.State = StorePluginState.Available;
				item.InstallProgress = 0;
				item.InstallStatusText = "PluginStoreSecurityBlockedShort".GetLocalized();
				StatusMessage = string.Format("PluginStoreSecurityBlocked".GetLocalized(), ex4.Message);
				if (!preserveExisting)
				{
					CleanupPluginDir(item.Id);
				}
				return PluginInstallOutcome.Failed;
			}
			catch (OperationCanceledException)
			{
				item.State = StorePluginState.Available;
				item.InstallProgress = 0;
				item.InstallStatusText = "PluginStoreCancelled".GetLocalized();
				if (!preserveExisting)
				{
					CleanupPluginDir(item.Id);
				}
				return PluginInstallOutcome.Cancelled;
			}
			catch (InvalidOperationException ex6) when (ex6.Message.Contains("download") || ex6.Message.Contains("Download"))
			{
				attempt++;
				if (attempt >= maxCaptchaRetries)
				{
					throw;
				}
			}
		}
		throw new InvalidOperationException("PluginStoreCaptchaRetryExhausted".GetLocalized());
	}

	private void ApplyInstalledState(PluginStoreItem item)
	{
		if (_dispatcher == null || _dispatcher.HasThreadAccess)
		{
			Apply();
			return;
		}
		_dispatcher.TryEnqueue(delegate
		{
			Apply();
		});
		void Apply()
		{
			item.State = StorePluginState.Installed;
		}
	}

	private static async Task RecordStoreInstallAsync(PluginStoreItem item, string pluginDir)
	{
		try
		{
			string text = ResolveInstalledDllPath(pluginDir, item.DllFileName);
			if (text != null)
			{
				await App.GetService<PluginProvenanceStore>().RecordAsync(item.Id, "plugin_store", text, item.Version).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		catch (Exception)
		{
		}
	}

	private static string? ResolveInstalledDllPath(string pluginDir, string? dllFileName)
	{
		try
		{
			if (!string.IsNullOrWhiteSpace(dllFileName))
			{
				string text = Path.Combine(pluginDir, dllFileName);
				if (File.Exists(text))
				{
					return text;
				}
			}
			if (!Directory.Exists(pluginDir))
			{
				return null;
			}
			return Directory.GetFiles(pluginDir, "*.dll", SearchOption.TopDirectoryOnly).FirstOrDefault();
		}
		catch
		{
			return null;
		}
	}

	private static bool IsVersionSatisfied(string currentVersion, string minVersion)
	{
		if (!AppVersionHelper.TryParseVersion(currentVersion, out Version version) || !AppVersionHelper.TryParseVersion(minVersion, out Version version2))
		{
			return true;
		}
		return version >= version2;
	}

	private void OnInstallProgress(DownloadProgressInfo info)
	{
		_dispatcher?.TryEnqueue(delegate
		{
			foreach (string id in _installingPluginIds)
			{
				PluginStoreItem pluginStoreItem = Plugins.FirstOrDefault((PluginStoreItem p) => p.Id == id);
				if (pluginStoreItem != null && pluginStoreItem.State == StorePluginState.Installing)
				{
					pluginStoreItem.InstallProgress = (int)Math.Round(info.Percent);
					pluginStoreItem.InstallProgressPercent = info.Percent;
					pluginStoreItem.InstallStatusText = info.StatusText;
					pluginStoreItem.DownloadedBytes = info.BytesDownloaded;
					pluginStoreItem.TotalDownloadBytes = info.TotalBytes;
					pluginStoreItem.DownloadSpeedBytesPerSecond = info.SpeedBytesPerSecond;
				}
			}
		});
	}

	public async Task ExecuteLuaTestAsync()
	{
		TaskCompletionSource<string?> dialogCompleted = new TaskCompletionSource<string>();
		DispatcherQueue dispatcherQueue = App.MainWindow?.DispatcherQueue;
		if ((object)dispatcherQueue == null)
		{
			return;
		}
		dispatcherQueue.TryEnqueue(async delegate
		{
			try
			{
				XamlRoot xamlRoot = App.MainWindow?.Content?.XamlRoot;
				if ((object)xamlRoot == null)
				{
					dialogCompleted.TrySetResult(null);
				}
				else
				{
					TextBox inputBox = new TextBox
					{
						PlaceholderText = "PluginStoreLuaTestInputHint".GetLocalized(),
						AcceptsReturn = true,
						TextWrapping = TextWrapping.NoWrap,
						Height = 300.0,
						Width = 560.0,
						FontFamily = new FontFamily("Consolas, Cascadia Code, monospace"),
						FontSize = 13.0,
						IsSpellCheckEnabled = false
					};
					ScrollViewer.SetHorizontalScrollBarVisibility(inputBox, ScrollBarVisibility.Auto);
					ScrollViewer.SetVerticalScrollBarVisibility(inputBox, ScrollBarVisibility.Auto);
					TextBlock item = new TextBlock
					{
						Text = "PluginStoreLuaTestDescription".GetLocalized(),
						TextWrapping = TextWrapping.Wrap,
						FontSize = 13.0,
						Opacity = 0.8,
						Margin = new Thickness(0.0, 0.0, 0.0, 12.0)
					};
					StackPanel stackPanel = new StackPanel
					{
						Spacing = 8.0
					};
					stackPanel.Children.Add(item);
					stackPanel.Children.Add(inputBox);
					if (await new ContentDialog
					{
						Title = "PluginStoreLuaTestTitle".GetLocalized(),
						Content = stackPanel,
						PrimaryButtonText = "PluginStoreLuaTestRun".GetLocalized(),
						SecondaryButtonText = "PluginStoreLuaTestClose".GetLocalized(),
						DefaultButton = ContentDialogButton.Primary,
						XamlRoot = xamlRoot
					}.ShowAsync() == ContentDialogResult.Primary && !string.IsNullOrWhiteSpace(inputBox.Text))
					{
						dialogCompleted.TrySetResult(inputBox.Text.Trim());
					}
					else
					{
						dialogCompleted.TrySetResult(null);
					}
				}
			}
			catch (Exception)
			{
				dialogCompleted.TrySetResult(null);
			}
		});
		string luaCode = await dialogCompleted.Task;
		if (string.IsNullOrWhiteSpace(luaCode))
		{
			return;
		}
		SecurityValidationResult securityResult = PluginVerifier.ValidateLuaSecurity(luaCode);
		if (!securityResult.IsValid && !(await ShowLuaTestSecurityWarningAsync(securityResult.Reason ?? "Unknown security issue")))
		{
			StatusMessage = string.Format("PluginStore_LuaSecurityFailed_Format".GetLocalized(), securityResult.Reason);
			return;
		}
		StatusMessage = "PluginStoreLuaTestExecuting".GetLocalized();
		bool success = false;
		string errorMessage = null;
		try
		{
			CancellationTokenSource cancellationTokenSource = new CancellationTokenSource(TimeSpan.FromMinutes(5.0));
			await _luaInstaller.ExecuteUserScriptAsync(luaCode, cancellationTokenSource.Token);
			success = true;
		}
		catch (SecurityViolationException ex)
		{
			errorMessage = string.Format("PluginStore_SecurityViolation_Format".GetLocalized(), ex.Message);
		}
		catch (InvalidOperationException ex2)
		{
			errorMessage = string.Format("PluginStore_LuaExecutionError_Format".GetLocalized(), ex2.Message);
		}
		catch (OperationCanceledException)
		{
			errorMessage = "PluginStore_ScriptTimeout".GetLocalized();
		}
		catch (Exception ex4)
		{
			errorMessage = string.Format("PluginStore_UnexpectedError_Format".GetLocalized(), ex4.Message);
		}
		string path = Path.Combine(AppContext.BaseDirectory, "Logs");
		string path2 = $"lua_test_{DateTime.Now:yyyyMMdd_HHmmss}.log";
		string text = Path.Combine(path, path2);
		try
		{
			_luaInstaller.SaveLogsToFile(text);
		}
		catch (Exception ex5)
		{
			errorMessage = ((errorMessage != null) ? (errorMessage + "\n" + string.Format("PluginStore_LogWriteFailed_Format".GetLocalized(), ex5.Message)) : string.Format("PluginStore_LogWriteFailed_Format".GetLocalized(), ex5.Message));
		}
		await ShowLuaTestResultDialogAsync(success, text, errorMessage);
		StatusMessage = (success ? "PluginStore_LuaTestSuccess".GetLocalized() : string.Format("PluginStore_LuaTestFailed_Format".GetLocalized(), errorMessage ?? "Common_UnknownError".GetLocalized()));
	}

	private static async Task<bool> ShowLuaTestSecurityWarningAsync(string reason)
	{
		TaskCompletionSource<bool> tcs = new TaskCompletionSource<bool>();
		DispatcherQueue dispatcherQueue = App.MainWindow?.DispatcherQueue;
		if ((object)dispatcherQueue == null)
		{
			return false;
		}
		if (!dispatcherQueue.TryEnqueue(async delegate
		{
			try
			{
				XamlRoot xamlRoot = App.MainWindow?.Content?.XamlRoot;
				if ((object)xamlRoot == null)
				{
					tcs.TrySetResult(result: false);
				}
				else
				{
					ContentDialogResult contentDialogResult = await new ContentDialog
					{
						Title = "PluginStoreLuaTestSecurityWarning".GetLocalized(),
						Content = string.Format("PluginStoreLuaTestSecurityBlocked".GetLocalized(), reason),
						PrimaryButtonText = "PluginStore_ForceExecuteNotRecommended".GetLocalized(),
						SecondaryButtonText = "Common_Cancel".GetLocalized(),
						DefaultButton = ContentDialogButton.Secondary,
						XamlRoot = xamlRoot
					}.ShowAsync();
					tcs.TrySetResult(contentDialogResult == ContentDialogResult.Primary);
				}
			}
			catch (Exception)
			{
				tcs.TrySetResult(result: false);
			}
		}))
		{
			return false;
		}
		return await tcs.Task;
	}

	private static async Task ShowLuaTestResultDialogAsync(bool success, string logPath, string? errorMessage)
	{
		TaskCompletionSource<bool> tcs = new TaskCompletionSource<bool>();
		DispatcherQueue dispatcherQueue = App.MainWindow?.DispatcherQueue;
		if ((object)dispatcherQueue != null && dispatcherQueue.TryEnqueue(async delegate
		{
			try
			{
				XamlRoot xamlRoot = App.MainWindow?.Content?.XamlRoot;
				if ((object)xamlRoot == null)
				{
					tcs.TrySetResult(result: true);
				}
				else
				{
					StackPanel stackPanel = new StackPanel
					{
						Spacing = 12.0
					};
					string glyph = (success ? "\ue73e" : "\ue783");
					SolidColorBrush foreground = (success ? new SolidColorBrush(Colors.LimeGreen) : new SolidColorBrush(Colors.OrangeRed));
					StackPanel stackPanel2 = new StackPanel
					{
						Orientation = Orientation.Horizontal,
						Spacing = 8.0
					};
					stackPanel2.Children.Add(new FontIcon
					{
						Glyph = glyph,
						FontSize = 20.0,
						Foreground = foreground
					});
					stackPanel2.Children.Add(new TextBlock
					{
						Text = (success ? "PluginStoreLuaTestSuccess".GetLocalized() : "PluginStoreLuaTestFailed".GetLocalized()),
						FontSize = 16.0,
						FontWeight = FontWeights.SemiBold,
						VerticalAlignment = VerticalAlignment.Center
					});
					stackPanel.Children.Add(stackPanel2);
					if (!string.IsNullOrEmpty(errorMessage))
					{
						stackPanel.Children.Add(new TextBlock
						{
							Text = errorMessage,
							Foreground = foreground,
							TextWrapping = TextWrapping.Wrap,
							FontSize = 13.0
						});
					}
					stackPanel.Children.Add(new TextBlock
					{
						Text = string.Format("PluginStoreLuaTestLogSaved".GetLocalized(), logPath),
						TextWrapping = TextWrapping.Wrap,
						FontSize = 13.0,
						Opacity = 0.8,
						Margin = new Thickness(0.0, 8.0, 0.0, 0.0)
					});
					if (await new ContentDialog
					{
						Title = (success ? "PluginStoreLuaTestSuccess".GetLocalized() : "PluginStoreLuaTestFailed".GetLocalized()),
						Content = stackPanel,
						PrimaryButtonText = "PluginStoreLuaTestOpenLog".GetLocalized(),
						SecondaryButtonText = "PluginStoreLuaTestClose".GetLocalized(),
						DefaultButton = ContentDialogButton.Primary,
						XamlRoot = xamlRoot
					}.ShowAsync() == ContentDialogResult.Primary)
					{
						try
						{
							Process.Start(new ProcessStartInfo
							{
								FileName = logPath,
								UseShellExecute = true
							});
							return;
						}
						catch (Exception)
						{
							return;
						}
					}
				}
			}
			catch (Exception)
			{
			}
			finally
			{
				tcs.TrySetResult(result: true);
			}
		}))
		{
			await tcs.Task;
		}
	}

	private void BeginOperation(PluginStoreItem item, bool isUninstall)
	{
		_operationOutcome = PluginInstallOutcome.Running;
		IsStoreBusy = true;
		DispatcherQueue dispatcherQueue = DispatcherQueue.GetForCurrentThread() ?? App.MainWindow?.DispatcherQueue ?? _dispatcher;
		if (dispatcherQueue == null)
		{
			return;
		}
		if (dispatcherQueue.HasThreadAccess)
		{
			CreateOperationWindow(item, isUninstall);
			return;
		}
		dispatcherQueue.TryEnqueue(delegate
		{
			CreateOperationWindow(item, isUninstall);
		});
	}

	private void CreateOperationWindow(PluginStoreItem item, bool isUninstall)
	{
		if (!IsStoreBusy)
		{
			return;
		}
		CloseStaleOperationWindow();
		try
		{
			PluginInstallWindow window = new PluginInstallWindow(item, _luaInstaller, isUninstall, delegate
			{
				CancelInstall(item);
			});
			window.Closed += delegate
			{
				if ((object)_operationWindow == window)
				{
					_operationWindow = null;
				}
			};
			_operationWindow = window;
			window.Activate();
		}
		catch (Exception)
		{
		}
	}

	private void CloseStaleOperationWindow()
	{
		PluginInstallWindow operationWindow = _operationWindow;
		_operationWindow = null;
		if (operationWindow == null)
		{
			return;
		}
		try
		{
			operationWindow.Close();
		}
		catch (Exception)
		{
		}
	}

	private void FinishOperation(PluginStoreItem item)
	{
		PluginInstallOutcome operationOutcome = _operationOutcome;
		_operationOutcome = PluginInstallOutcome.Running;
		IsStoreBusy = false;
		PluginInstallWindow operationWindow = _operationWindow;
		if (operationWindow == null)
		{
			return;
		}
		try
		{
			operationWindow.NotifyFinished(operationOutcome, item.InstallStatusText, StatusMessage);
		}
		catch (Exception)
		{
		}
	}

	private async Task AddPrivatePluginAsync()
	{
		string pluginId = null;
		string accessKey = null;
		DispatcherQueue dispatcherQueue = App.MainWindow?.DispatcherQueue;
		if ((object)dispatcherQueue == null)
		{
			return;
		}
		TaskCompletionSource tcs = new TaskCompletionSource();
		dispatcherQueue.TryEnqueue(async delegate
		{
			try
			{
				XamlRoot xamlRoot = App.MainWindow?.Content?.XamlRoot;
				if ((object)xamlRoot == null)
				{
					tcs.TrySetResult();
				}
				else
				{
					TextBox idBox = new TextBox
					{
						PlaceholderText = "PluginStore_PluginId".GetLocalized(),
						Width = 300.0
					};
					TextBox keyBox = new TextBox
					{
						PlaceholderText = "PluginStore_AccessKey".GetLocalized(),
						Width = 300.0
					};
					StackPanel stackPanel = new StackPanel
					{
						Spacing = 12.0
					};
					stackPanel.Children.Add(new TextBlock
					{
						Text = "PluginStore_EnterPrivateIdAndKey".GetLocalized()
					});
					stackPanel.Children.Add(new TextBlock
					{
						Text = "PluginStore_PluginId".GetLocalized(),
						FontSize = 12.0,
						Opacity = 0.7
					});
					stackPanel.Children.Add(idBox);
					stackPanel.Children.Add(new TextBlock
					{
						Text = "PluginStore_AccessKey".GetLocalized(),
						FontSize = 12.0,
						Opacity = 0.7
					});
					stackPanel.Children.Add(keyBox);
					if (await new ContentDialog
					{
						Title = "PluginStore_InstallPrivatePluginTitle".GetLocalized(),
						Content = stackPanel,
						PrimaryButtonText = "Common_Confirm".GetLocalized(),
						SecondaryButtonText = "Common_Cancel".GetLocalized(),
						DefaultButton = ContentDialogButton.Primary,
						XamlRoot = xamlRoot
					}.ShowAsync() == ContentDialogResult.Primary)
					{
						pluginId = idBox.Text.Trim();
						accessKey = keyBox.Text.Trim();
					}
				}
			}
			catch (Exception)
			{
			}
			finally
			{
				tcs.TrySetResult();
			}
		});
		await tcs.Task;
		if (string.IsNullOrWhiteSpace(pluginId) || string.IsNullOrWhiteSpace(accessKey))
		{
			return;
		}
		try
		{
			IsLoading = true;
			StatusMessage = "PluginStore_VerifyingPrivatePlugin".GetLocalized();
			PrivateAccessResponse privateAccessResponse = await _storeService.GetPrivateAccessAsync(pluginId, accessKey);
			if (privateAccessResponse.Plugin != null)
			{
				privateAccessResponse.Plugin.AccessToken = privateAccessResponse.AccessToken;
				privateAccessResponse.Plugin.ArchivePassword = privateAccessResponse.ArchivePassword;
				UpdateLocalState(privateAccessResponse.Plugin);
				Plugins.Insert(0, privateAccessResponse.Plugin);
				TotalPlugins++;
				_hasContent = true;
				IsEmpty = false;
				StatusMessage = string.Format("PluginStore_InstallingPrivatePlugin_Format".GetLocalized(), privateAccessResponse.Plugin.Name);
			}
		}
		catch (Exception ex)
		{
			StatusMessage = string.Format("PluginStore_InstallPrivatePluginFailed_Format".GetLocalized(), ex.Message);
		}
		finally
		{
			IsLoading = false;
		}
	}

	private async Task UninstallPluginAsync(PluginStoreItem item)
	{
		if (item == null || item.IsInstallInProgress || _installCts != null || IsStoreBusy)
		{
			return;
		}
		PluginInstallOutcome outcome = PluginInstallOutcome.Running;
		try
		{
			_installingPluginIds.Add(item.Id);
			item.IsInstallInProgress = true;
			item.State = StorePluginState.Installing;
			item.InstallProgressPercent = 0.0;
			item.InstallStatusText = "PluginStoreUninstalling".GetLocalized();
			BeginOperation(item, isUninstall: true);
			if (!string.IsNullOrEmpty(item.LuaUninstallUrl))
			{
				int maxCaptchaRetries = 3;
				int attempt = 0;
				bool luaSuccess = false;
				while (attempt < maxCaptchaRetries)
				{
					try
					{
						item.InstallStatusText = ((attempt > 0) ? "PluginStoreRetrying".GetLocalized() : "PluginStoreUninstalling".GetLocalized());
						string luaScriptUrl = AppendTokenToUrl(item.LuaUninstallUrl, item.AccessToken);
						await _luaInstaller.ExecuteInstallScriptAsync(luaScriptUrl, null, null, CancellationToken.None, null, item.Id, item.DlToken, item.AccessToken);
						luaSuccess = true;
					}
					catch (CaptchaRequiredException ex)
					{
						item.InstallStatusText = "PluginStoreCaptchaRequired".GetLocalized();
						string text = await ShowGeetestCaptchaAsync(ex.VerifyUrl);
						if (!string.IsNullOrWhiteSpace(text))
						{
							item.DlToken = text;
							attempt++;
							continue;
						}
					}
					catch (PrivatePluginAccessException ex2)
					{
						_ = ex2;
						item.InstallStatusText = "PluginStorePrivateAccessRequired".GetLocalized();
						string text2 = await ShowPrivateAccessDialogAsync(item);
						if (!string.IsNullOrWhiteSpace(text2))
						{
							item.AccessToken = (await _storeService.GetPrivateAccessAsync(item.Id, text2)).AccessToken;
							attempt++;
							continue;
						}
					}
					catch (InvalidOperationException ex3) when (ex3.Message.Contains("download") || ex3.Message.Contains("Download"))
					{
						attempt++;
						if (attempt < maxCaptchaRetries)
						{
							continue;
						}
					}
					catch (Exception)
					{
					}
					break;
				}
				_ = luaSuccess;
			}
			string path = Path.Combine(_pluginsDir, item.Id);
			if (Directory.Exists(path))
			{
				Directory.Delete(path, recursive: true);
			}
			item.State = StorePluginState.Available;
			item.InstallProgress = 0;
			item.InstallStatusText = "PluginStoreUninstallComplete".GetLocalized();
			StatusMessage = string.Format("PluginStoreUninstallSuccess".GetLocalized(), item.Name);
			outcome = PluginInstallOutcome.Succeeded;
		}
		catch (Exception)
		{
			item.State = StorePluginState.Installed;
			item.InstallStatusText = "PluginStoreUninstallFailed".GetLocalized();
			StatusMessage = string.Empty;
			outcome = PluginInstallOutcome.Failed;
		}
		finally
		{
			_installingPluginIds.Remove(item.Id);
			item.IsInstallInProgress = false;
			_operationOutcome = outcome;
			FinishOperation(item);
		}
	}

	private void CleanupPluginDir(string pluginId)
	{
		try
		{
			string path = Path.Combine(_pluginsDir, pluginId);
			if (Directory.Exists(path))
			{
				Directory.Delete(path, recursive: true);
			}
		}
		catch (Exception)
		{
		}
	}

	private bool IsPluginInstalledOnDisk(string pluginId, out string? localVersion)
	{
		localVersion = null;
		if (string.IsNullOrWhiteSpace(pluginId) || !Directory.Exists(_pluginsDir))
		{
			return false;
		}
		string text = Path.Combine(_pluginsDir, pluginId);
		if (!Directory.Exists(text))
		{
			return false;
		}
		string path = Path.Combine(text, "config.ini");
		if (!File.Exists(path))
		{
			return false;
		}
		try
		{
			string[] array = File.ReadAllLines(path);
			string text2 = null;
			bool flag = false;
			string[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				string text3 = array2[i].Trim();
				if (text3.StartsWith("[") && text3.EndsWith("]"))
				{
					flag = text3.Equals("[General]", StringComparison.OrdinalIgnoreCase);
				}
				else
				{
					if (!flag)
					{
						continue;
					}
					string[] array3 = text3.Split('=', 2);
					if (array3.Length == 2)
					{
						string text4 = array3[0].Trim();
						string text5 = array3[1].Trim();
						if (text4.Equals("Version", StringComparison.OrdinalIgnoreCase))
						{
							localVersion = text5;
						}
						else if (text4.Equals("File", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrEmpty(text5))
						{
							text2 = text5;
						}
					}
				}
			}
			if (!string.IsNullOrEmpty(text2) && !File.Exists(Path.Combine(text, text2)))
			{
				return false;
			}
			return true;
		}
		catch
		{
			return false;
		}
	}

	private void UpdateLocalState(PluginStoreItem storeItem)
	{
		if (IsPluginInstalledOnDisk(storeItem.Id, out string localVersion))
		{
			if (!string.IsNullOrEmpty(localVersion))
			{
				storeItem.State = ((localVersion != storeItem.Version) ? StorePluginState.UpdateAvailable : StorePluginState.Installed);
			}
			else
			{
				storeItem.State = StorePluginState.Installed;
			}
		}
	}

	private static string AppendTokenToUrl(string url, string? accessToken)
	{
		if (string.IsNullOrWhiteSpace(accessToken))
		{
			return url;
		}
		UriBuilder uriBuilder = new UriBuilder(url);
		NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(uriBuilder.Query);
		nameValueCollection["access_token"] = accessToken;
		uriBuilder.Query = nameValueCollection.ToString();
		return uriBuilder.ToString();
	}
}
