using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using FufuLauncher.Activation;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using FufuLauncher.Messages;
using FufuLauncher.Services;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml.Controls;
using Microsoft.Win32;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using Windows.Storage.Pickers;

namespace FufuLauncher.ViewModels;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Data.INotifyPropertyChanged")]
[WinRTExposedType(typeof(FufuLauncher_Models_FufuCloudUigfUidItemWinRTTypeDetails))]
public class GameSettingsViewModel : ObservableRecipient
{
	private readonly IGameConfigService _gameConfigService;

	private readonly ILocalSettingsService _localSettingsService;

	private const string GamePathKey = "GameInstallationPath";

	private const string RegistryKey = "HKEY_CURRENT_USER\\Software\\miHoYo\\原神";

	private const string RegistryValueName = "MIHOYOSDK_ADL_PROD_CN_h3123967166";

	[ObservableProperty]
	private GameConfig? currentGameConfig;

	[ObservableProperty]
	private bool isLoading;

	[ObservableProperty]
	private ObservableCollection<GameAccount> accounts = new ObservableCollection<GameAccount>();

	[ObservableProperty]
	private GameAccount? selectedAccount;

	[ObservableProperty]
	private bool canAccessRegistry;

	private string? _lastLoadedPath;

	private readonly DispatcherQueue _dispatcherQueue;

	private readonly string _accountsFilePath;

	public ICommand SelectGamePathCommand { get; }

	public IAsyncRelayCommand LoadAccountsCommand { get; }

	public IAsyncRelayCommand AddCurrentAccountCommand { get; }

	public IAsyncRelayCommand<GameAccount> SwitchAccountCommand { get; }

	public IAsyncRelayCommand<GameAccount> DeleteAccountCommand { get; }

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public GameConfig? CurrentGameConfig
	{
		get
		{
			return currentGameConfig;
		}
		set
		{
			if (!EqualityComparer<GameConfig>.Default.Equals(currentGameConfig, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CurrentGameConfig);
				currentGameConfig = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CurrentGameConfig);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsLoading
	{
		get
		{
			return isLoading;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(isLoading, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsLoading);
				isLoading = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsLoading);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public ObservableCollection<GameAccount> Accounts
	{
		get
		{
			return accounts;
		}
		[MemberNotNull("accounts")]
		set
		{
			if (!EqualityComparer<ObservableCollection<GameAccount>>.Default.Equals(accounts, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Accounts);
				accounts = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Accounts);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public GameAccount? SelectedAccount
	{
		get
		{
			return selectedAccount;
		}
		set
		{
			if (!EqualityComparer<GameAccount>.Default.Equals(selectedAccount, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SelectedAccount);
				selectedAccount = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SelectedAccount);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool CanAccessRegistry
	{
		get
		{
			return canAccessRegistry;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(canAccessRegistry, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CanAccessRegistry);
				canAccessRegistry = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CanAccessRegistry);
			}
		}
	}

	public GameSettingsViewModel(IGameConfigService gameConfigService, ILocalSettingsService localSettingsService)
	{
		_gameConfigService = gameConfigService;
		_localSettingsService = localSettingsService;
		_dispatcherQueue = App.MainWindow.DispatcherQueue;
		_accountsFilePath = AppPaths.GameAccountsFile;
		SelectGamePathCommand = new AsyncRelayCommand(SelectGamePathAsync);
		LoadAccountsCommand = new AsyncRelayCommand(LoadAccountsAsync);
		AddCurrentAccountCommand = new AsyncRelayCommand(AddCurrentAccountAsync);
		SwitchAccountCommand = new AsyncRelayCommand<GameAccount>(SwitchAccountAsync);
		DeleteAccountCommand = new AsyncRelayCommand<GameAccount>(DeleteAccountAsync);
		InitializeAsync();
	}

	private async Task InitializeAsync()
	{
		_ = 2;
		try
		{
			string text = (await _localSettingsService.ReadSettingAsync("GameInstallationPath")) as string;
			if (!string.IsNullOrEmpty(text))
			{
				await LoadGameInfoAsync(_lastLoadedPath = text.Trim('"').Trim());
			}
			await LoadAccountsAsync();
		}
		catch (Exception)
		{
		}
	}

	private async Task SelectGamePathAsync()
	{
		try
		{
			if (!_dispatcherQueue.HasThreadAccess)
			{
				return;
			}
			string text = await FilePickerService.PickOpenFileAsync(null, new(string, string[])[1] { ("Common_ExecutableFiles".GetLocalized(), new string[1] { ".exe" }) }, PickerLocationId.ComputerFolder, delegate(string msg)
			{
				ShowError(msg);
			});
			if (!string.IsNullOrEmpty(text))
			{
				string folder = Path.GetDirectoryName(text)?.Trim('"').Trim();
				if (!string.IsNullOrEmpty(folder))
				{
					await LoadGameInfoAsync(folder);
					await _localSettingsService.SaveSettingAsync("GameInstallationPath", folder);
					_lastLoadedPath = folder;
					WeakReferenceMessenger.Default.Send(new GamePathChangedMessage(folder));
				}
			}
		}
		catch (UnauthorizedAccessException)
		{
			await ShowError("Blank_PermissionOrOccupied_GamePath".GetLocalized());
		}
		catch (Exception ex2)
		{
			await ShowError(string.Format("Blank_SelectPathFailed_Format".GetLocalized(), ex2.Message));
		}
	}

	private async Task ShowError(string message)
	{
		try
		{
			await _dispatcherQueue.EnqueueAsync(async delegate
			{
				await new ContentDialog
				{
					Title = "Common_OperationFailed".GetLocalized(),
					Content = message,
					CloseButtonText = "Common_Confirm".GetLocalized(),
					XamlRoot = App.MainWindow.Content.XamlRoot
				}.ShowAsync();
			});
		}
		catch (Exception)
		{
		}
	}

	private async Task LoadGameInfoAsync(string path)
	{
		if (string.IsNullOrEmpty(path))
		{
			return;
		}
		IsLoading = true;
		try
		{
			CurrentGameConfig = await _gameConfigService.LoadGameConfigAsync(path);
		}
		catch (Exception)
		{
			CurrentGameConfig = null;
		}
		finally
		{
			IsLoading = false;
		}
	}

	private async Task LoadAccountsAsync()
	{
		_ = 2;
		try
		{
			CanAccessRegistry = await TestRegistryAccessAsync();
			if (!CanAccessRegistry)
			{
				return;
			}
			List<GameAccount> source = await ReadAccountsFromFileAsync();
			Accounts.Clear();
			foreach (GameAccount item in source.OrderByDescending((GameAccount a) => a.LastUsed))
			{
				Accounts.Add(item);
			}
			SelectedAccount = await GetCurrentAccountFromRegistryAsync();
		}
		catch (Exception)
		{
			CanAccessRegistry = false;
		}
	}

	private async Task AddCurrentAccountAsync()
	{
		_ = 2;
		try
		{
			IsLoading = true;
			GameAccount current = await GetCurrentAccountFromRegistryAsync();
			if (current != null)
			{
				List<GameAccount> list = await ReadAccountsFromFileAsync();
				if (!list.Any((GameAccount a) => a.Mid == current.Mid))
				{
					GameAccount newAccount = GameAccount.Create(string.Format("Blank_DefaultAccountName_Format".GetLocalized(), DateTime.Now.ToString("MMdd_HHmm"), current.Mid ?? "Unknown"), current.MihoyoSDK, current.Mid, current.MacAddress);
					list.Add(newAccount);
					await WriteAccountsToFileAsync(list);
					Accounts.Add(newAccount);
				}
			}
		}
		catch (Exception)
		{
		}
		finally
		{
			IsLoading = false;
		}
	}

	private async Task SwitchAccountAsync(GameAccount account)
	{
		if (account == null)
		{
			return;
		}
		try
		{
			IsLoading = true;
			await SetCurrentAccountToRegistryAsync(account);
			SelectedAccount = account;
			await LoadAccountsAsync();
		}
		catch (Exception)
		{
		}
		finally
		{
			IsLoading = false;
		}
	}

	private async Task DeleteAccountAsync(GameAccount account)
	{
		if (account == null)
		{
			return;
		}
		try
		{
			List<GameAccount> list = await ReadAccountsFromFileAsync();
			list.RemoveAll((GameAccount a) => a.InnerId == account.InnerId);
			await WriteAccountsToFileAsync(list);
			Accounts.Remove(account);
		}
		catch (Exception)
		{
		}
	}

	private async Task<bool> TestRegistryAccessAsync()
	{
		return await Task.Run(delegate
		{
			try
			{
				using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("HKEY_CURRENT_USER\\Software\\miHoYo\\原神".Replace("HKEY_CURRENT_USER\\", ""));
				return registryKey != null;
			}
			catch
			{
				return false;
			}
		});
	}

	private async Task<GameAccount?> GetCurrentAccountFromRegistryAsync()
	{
		return await Task.Run(delegate
		{
			try
			{
				if (!(Registry.GetValue("HKEY_CURRENT_USER\\Software\\miHoYo\\原神", "MIHOYOSDK_ADL_PROD_CN_h3123967166", null) is byte[] array) || array.Length == 0)
				{
					return (GameAccount)null;
				}
				int num = Array.IndexOf(array, (byte)0);
				int count = ((num >= 0) ? num : array.Length);
				string mihoyoSDK = Encoding.UTF8.GetString(array, 0, count);
				return new GameAccount
				{
					MihoyoSDK = mihoyoSDK,
					Mid = "Blank_CurrentAccount".GetLocalized(),
					Name = "Blank_CurrentLoggedInAccount".GetLocalized()
				};
			}
			catch
			{
				return (GameAccount)null;
			}
		});
	}

	private async Task SetCurrentAccountToRegistryAsync(GameAccount account)
	{
		await Task.Run(delegate
		{
			using RegistryKey registryKey = Registry.CurrentUser.CreateSubKey("HKEY_CURRENT_USER\\Software\\miHoYo\\原神".Replace("HKEY_CURRENT_USER\\", ""));
			if (registryKey == null)
			{
				throw new InvalidOperationException("Blank_CannotReadRegistry".GetLocalized());
			}
			byte[] bytes = Encoding.UTF8.GetBytes(account.MihoyoSDK);
			byte[] array = new byte[bytes.Length + 1];
			Array.Copy(bytes, array, bytes.Length);
			array[bytes.Length] = 0;
			registryKey.SetValue("MIHOYOSDK_ADL_PROD_CN_h3123967166", array, RegistryValueKind.Binary);
		});
	}

	private async Task<List<GameAccount>> ReadAccountsFromFileAsync()
	{
		return await Task.Run(delegate
		{
			if (!File.Exists(_accountsFilePath))
			{
				return new List<GameAccount>();
			}
			try
			{
				return JsonSerializer.Deserialize<List<GameAccount>>(File.ReadAllText(_accountsFilePath, Encoding.UTF8)) ?? new List<GameAccount>();
			}
			catch (JsonException)
			{
				return new List<GameAccount>();
			}
		});
	}

	private async Task WriteAccountsToFileAsync(List<GameAccount> accounts)
	{
		await Task.Run(delegate
		{
			string directoryName = Path.GetDirectoryName(_accountsFilePath);
			if (!string.IsNullOrEmpty(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			string contents = JsonSerializer.Serialize(accounts, new JsonSerializerOptions
			{
				WriteIndented = true,
				PropertyNamingPolicy = JsonNamingPolicy.CamelCase
			});
			File.WriteAllText(_accountsFilePath, contents, Encoding.UTF8);
		});
	}
}
