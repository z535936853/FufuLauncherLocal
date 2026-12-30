using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Messaging;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using FufuLauncher.Messages;
using FufuLauncher.Models.GameServer;
using FufuLauncher.Services;
using FufuLauncher.Services.GameServer;
using FufuLauncher.ViewModels;
using Microsoft.UI;
using Microsoft.UI.Input;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.Win32;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using WinRT.Interop;
using Windows.ApplicationModel.DataTransfer;
using Windows.Graphics;
using Windows.Storage.Pickers;
using Windows.System;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
[WinRTExposedType(typeof(FufuLauncher_Views_PluginPageWinRTTypeDetails))]
public sealed class GameSettingsPage : Page, IComponentConnector
{
	public class SwitchPageParams
	{
		public string GameDir { get; set; }

		public Window ParentWindow { get; set; }

		public string TargetServer { get; set; }
	}

	private GameConfigData? _currentConfig;

	private readonly string _accountsFilePath;

	private readonly ILocalSettingsService _localSettingsService;

	private Storyboard? _redeemExpandStoryboard;

	private bool _redeemCodesExpanded;

	private TextBox? _currentEditBox;

	private TextBlock? _currentTextBlock;

	private StackPanel? _currentStackPanel;

	private GameAccountData? _currentAccount;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Storyboard EntranceStoryboard;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Storyboard ExitStoryboard;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid RootLayoutGrid;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ScaleTransform RootLayoutScale;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private VisualStateGroup LayoutStates;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private VisualState WideState;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private VisualState NarrowState;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid MainContentGrid;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid QuickActionsGrid;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ToggleSwitch FpsOverlayToggle;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button BtnDownloadGame;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button BtnSwitchServer;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button BtnMap;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button BtnNotice;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button BtnVerifyGame;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button BtnPredownloadGame;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button BtnUpdateGame;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Border PredownloadFinishedBadge;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid AccountSectionContainer;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ListView AccountsListView;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel RedeemContentPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ItemsControl RedeemCodesList;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock NoCodesText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private FontIcon RedeemChevron;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private RotateTransform RedeemChevronRotate;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ProgressRing CodesLoadingRing;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid EmptyPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid InfoPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid StatsGrid;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Border StatCard_Latest;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Border StatCard_PreDownload;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock PreDownloadText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock LatestVersionText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock SizeText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock ServerText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock VersionText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ProgressRing LoadingRing;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBox PathTextBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button ApplyPathButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	private void AccountName_DoubleTapped(object sender, DoubleTappedRoutedEventArgs e)
	{
		if (_currentEditBox != null)
		{
			CancelEdit();
		}
		if (!(sender is TextBlock textBlock))
		{
			return;
		}
		StackPanel stackPanel = FindParent<StackPanel>(textBlock);
		if ((object)stackPanel != null && textBlock.DataContext is GameAccountData gameAccountData)
		{
			_currentTextBlock = textBlock;
			_currentStackPanel = stackPanel;
			_currentAccount = gameAccountData;
			_currentTextBlock.Visibility = Visibility.Collapsed;
			_currentEditBox = new TextBox
			{
				Text = (gameAccountData.Remark ?? gameAccountData.Name),
				MinWidth = 100.0,
				MaxLength = 20,
				VerticalAlignment = VerticalAlignment.Center
			};
			_currentEditBox.KeyDown += EditBox_KeyDown;
			_currentEditBox.LostFocus += delegate
			{
				CancelEdit();
			};
			int index = stackPanel.Children.IndexOf(textBlock);
			stackPanel.Children.Insert(index, _currentEditBox);
			_currentEditBox.Focus(FocusState.Programmatic);
			_currentEditBox.SelectAll();
			AddHandler(UIElement.PointerPressedEvent, new PointerEventHandler(Page_PointerPressed), handledEventsToo: true);
		}
	}

	private void EditBox_KeyDown(object sender, KeyRoutedEventArgs e)
	{
		if (e.Key == VirtualKey.Enter)
		{
			e.Handled = true;
			CommitEdit();
		}
		else if (e.Key == VirtualKey.Escape)
		{
			e.Handled = true;
			CancelEdit();
		}
	}

	private async void CommitEdit()
	{
		if (_currentEditBox == null || _currentAccount == null)
		{
			return;
		}
		string text = _currentEditBox.Text.Trim();
		if (string.IsNullOrEmpty(text) || text == _currentAccount.Name)
		{
			_currentAccount.Remark = null;
		}
		else
		{
			_currentAccount.Remark = text;
		}
		CleanupEditUI();
		try
		{
			List<GameAccountData> list = await LoadAccountsFromFileAsync();
			GameAccountData gameAccountData = list.FirstOrDefault((GameAccountData a) => a.SdkData == _currentAccount.SdkData);
			if (gameAccountData != null)
			{
				gameAccountData.Remark = _currentAccount.Remark;
				await SaveAccountsToFileAsync(list);
			}
			await LoadAccountsAsync();
		}
		catch (Exception)
		{
		}
	}

	private void CleanupEditUI()
	{
		if (_currentEditBox == null || _currentStackPanel == null || _currentTextBlock == null)
		{
			return;
		}
		try
		{
			RemoveHandler(UIElement.PointerPressedEvent, new PointerEventHandler(Page_PointerPressed));
			_currentStackPanel.Children.Remove(_currentEditBox);
			_currentTextBlock.Visibility = Visibility.Visible;
		}
		finally
		{
			_currentEditBox = null;
			_currentTextBlock = null;
			_currentStackPanel = null;
			_currentAccount = null;
		}
	}

	private void Page_PointerPressed(object sender, PointerRoutedEventArgs e)
	{
		if (_currentEditBox != null)
		{
			PointerPoint currentPoint = e.GetCurrentPoint(_currentEditBox);
			if (currentPoint.Properties.IsLeftButtonPressed && (currentPoint.Position.X < 0.0 || currentPoint.Position.Y < 0.0 || currentPoint.Position.X > _currentEditBox.ActualWidth || currentPoint.Position.Y > _currentEditBox.ActualHeight))
			{
				CancelEdit();
			}
		}
	}

	private void CancelEdit()
	{
		CleanupEditUI();
	}

	private T? FindParent<T>(DependencyObject child) where T : DependencyObject
	{
		DependencyObject dependencyObject = child;
		while (dependencyObject != null)
		{
			dependencyObject = VisualTreeHelper.GetParent(dependencyObject);
			if (dependencyObject is T result)
			{
				return result;
			}
		}
		return null;
	}

	private async Task LoadAccountsAsync()
	{
		try
		{
			if (!File.Exists(_accountsFilePath))
			{
				base.DispatcherQueue.TryEnqueue(delegate
				{
					AccountsListView.ItemsSource = new List<GameAccountData>();
				});
				return;
			}
			string text = await File.ReadAllTextAsync(_accountsFilePath);
			if (string.IsNullOrWhiteSpace(text))
			{
				base.DispatcherQueue.TryEnqueue(delegate
				{
					AccountsListView.ItemsSource = new List<GameAccountData>();
				});
				return;
			}
			List<GameAccountData> accounts;
			try
			{
				accounts = JsonSerializer.Deserialize<List<GameAccountData>>(text);
			}
			catch
			{
				try
				{
					File.Delete(_accountsFilePath);
				}
				catch
				{
				}
				base.DispatcherQueue.TryEnqueue(delegate
				{
					AccountsListView.ItemsSource = new List<GameAccountData>();
				});
				return;
			}
			base.DispatcherQueue.TryEnqueue(delegate
			{
				AccountsListView.ItemsSource = accounts ?? new List<GameAccountData>();
			});
		}
		catch (Exception)
		{
			base.DispatcherQueue.TryEnqueue(delegate
			{
				AccountsListView.ItemsSource = new List<GameAccountData>();
			});
		}
	}

	private async void AddAccount_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			using RegistryKey key = Registry.CurrentUser.OpenSubKey("Software\\miHoYo\\原神");
			if (key == null)
			{
				await ShowError("Err_CannotAccessRegistry".GetLocalized());
				return;
			}
			if (!(key.GetValue("MIHOYOSDK_ADL_PROD_CN_h3123967166") is byte[] array))
			{
				await ShowError("Err_NoLoggedInAccount".GetLocalized());
				return;
			}
			int num = Array.IndexOf(array, (byte)0);
			int count = ((num >= 0) ? num : array.Length);
			string sdkString = Encoding.UTF8.GetString(array, 0, count);
			List<GameAccountData> accounts = await LoadAccountsFromFileAsync();
			if (accounts.Any((GameAccountData a) => a.SdkData == sdkString))
			{
				await ShowError("Err_AccountAlreadySaved".GetLocalized());
				return;
			}
			TextBox inputTextBox = new TextBox
			{
				PlaceholderText = "Placeholder_EnterAccountName".GetLocalized(),
				MaxLength = 20,
				VerticalAlignment = VerticalAlignment.Center
			};
			if (await new ContentDialog
			{
				Title = "Title_SaveNewAccount".GetLocalized(),
				Content = inputTextBox,
				PrimaryButtonText = "SaveBtn".GetLocalized(),
				CloseButtonText = "CancelBtn".GetLocalized(),
				XamlRoot = base.XamlRoot,
				DefaultButton = ContentDialogButton.Primary
			}.ShowAsync() != ContentDialogResult.Primary)
			{
				return;
			}
			string text = inputTextBox.Text.Trim();
			if (string.IsNullOrEmpty(text))
			{
				text = string.Format("Prefix_Account_Format".GetLocalized(), DateTime.Now.ToString("MMdd_HHmmss"));
			}
			accounts.Add(new GameAccountData
			{
				Id = Guid.NewGuid(),
				Name = text,
				SdkData = sdkString,
				LastUsed = DateTime.Now
			});
			await SaveAccountsToFileAsync(accounts);
			await LoadAccountsAsync();
		}
		catch (Exception ex)
		{
			await ShowError(string.Format("Err_SaveFailed_Format".GetLocalized(), ex.Message));
		}
	}

	private async void RefreshAccounts_Click(object sender, RoutedEventArgs e)
	{
		await LoadAccountsAsync();
	}

	private async void SwitchAccount_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			object obj = (sender as Button)?.Tag;
			if (!(obj is GameAccountData account))
			{
				return;
			}
			using RegistryKey key = Registry.CurrentUser.CreateSubKey("Software\\miHoYo\\原神");
			if (key == null)
			{
				await ShowError("Err_CannotAccessRegistry".GetLocalized());
				return;
			}
			byte[] bytes = Encoding.UTF8.GetBytes(account.SdkData);
			byte[] array = new byte[bytes.Length + 1];
			Array.Copy(bytes, array, bytes.Length);
			array[bytes.Length] = 0;
			key.SetValue("MIHOYOSDK_ADL_PROD_CN_h3123967166", array, RegistryValueKind.Binary);
			await UpdateAccountLastUsedAsync(account.Id);
			await LoadAccountsAsync();
			await new ContentDialog
			{
				Title = "Title_SwitchSuccess".GetLocalized(),
				Content = string.Format("Msg_SwitchedToAccount_Format".GetLocalized(), account.Name),
				PrimaryButtonText = "Btn_GotIt".GetLocalized(),
				XamlRoot = base.XamlRoot
			}.ShowAsync();
		}
		catch (Exception ex)
		{
			await ShowError(string.Format("Err_SwitchFailed_Format".GetLocalized(), ex.Message));
		}
	}

	private async void DeleteAccount_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			object obj = (sender as Button)?.Tag;
			GameAccountData account = obj as GameAccountData;
			if (account == null || await new ContentDialog
			{
				Title = "Title_ConfirmDelete".GetLocalized(),
				Content = string.Format("Msg_DeleteAccountConfirm_Format".GetLocalized(), account.Name),
				PrimaryButtonText = "DeleteLabel".GetLocalized(),
				CloseButtonText = "CancelBtn".GetLocalized(),
				XamlRoot = base.XamlRoot
			}.ShowAsync() != ContentDialogResult.Primary)
			{
				return;
			}
			List<GameAccountData> list = await LoadAccountsFromFileAsync();
			list.RemoveAll((GameAccountData a) => a.Id == account.Id);
			await SaveAccountsToFileAsync(list);
			await LoadAccountsAsync();
		}
		catch (Exception ex)
		{
			await ShowError(string.Format("Err_DeleteFailed_Format".GetLocalized(), ex.Message));
		}
	}

	private async Task UpdateAccountLastUsedAsync(Guid id)
	{
		try
		{
			List<GameAccountData> list = await LoadAccountsFromFileAsync();
			GameAccountData gameAccountData = list.FirstOrDefault((GameAccountData a) => a.Id == id);
			if (gameAccountData != null)
			{
				gameAccountData.LastUsed = DateTime.Now;
				await SaveAccountsToFileAsync(list);
			}
		}
		catch
		{
		}
	}

	private async Task<List<GameAccountData>> LoadAccountsFromFileAsync()
	{
		try
		{
			if (!File.Exists(_accountsFilePath))
			{
				return new List<GameAccountData>();
			}
			return JsonSerializer.Deserialize<List<GameAccountData>>(await File.ReadAllTextAsync(_accountsFilePath, Encoding.UTF8)) ?? new List<GameAccountData>();
		}
		catch
		{
			return new List<GameAccountData>();
		}
	}

	private async Task SaveAccountsToFileAsync(List<GameAccountData> accounts)
	{
		try
		{
			string directoryName = Path.GetDirectoryName(_accountsFilePath);
			if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			JsonSerializerOptions options = new JsonSerializerOptions
			{
				WriteIndented = true
			};
			await File.WriteAllTextAsync(_accountsFilePath, JsonSerializer.Serialize(accounts, options), Encoding.UTF8);
		}
		catch (Exception)
		{
		}
	}

	private void PathTextBox_TextChanged(object sender, TextChangedEventArgs e)
	{
		if (ApplyPathButton != null)
		{
			ApplyPathButton.IsEnabled = !string.IsNullOrWhiteSpace(PathTextBox.Text);
		}
	}

	private string? GetGameDirectory()
	{
		if (_currentConfig == null || string.IsNullOrEmpty(_currentConfig.GamePath))
		{
			return null;
		}
		string text = _currentConfig.GamePath;
		if (File.Exists(text))
		{
			text = Path.GetDirectoryName(text) ?? text;
		}
		return text;
	}

	private async void ApplyPath_Click(object sender, RoutedEventArgs e)
	{
		await ProcessPathInput(PathTextBox.Text.Trim());
	}

	private async Task<bool> ValidateGameExecutableAsync(string path)
	{
		List<string> list = await GameExeManager.GetExeNamesAsync();
		bool flag = false;
		bool flag2 = false;
		foreach (string item in list)
		{
			if (File.Exists(Path.Combine(path, item)))
			{
				flag = true;
				if (item.Equals("GenshinImpact.exe", StringComparison.OrdinalIgnoreCase))
				{
					flag2 = true;
				}
				break;
			}
		}
		if (flag2)
		{
			return await new ContentDialog
			{
				Title = "Title_GlobalClient".GetLocalized(),
				Content = "Msg_GlobalClientInjectionWarning".GetLocalized(),
				PrimaryButtonText = "Btn_ContinueUsing".GetLocalized(),
				CloseButtonText = "Btn_DiscardAndClear".GetLocalized(),
				DefaultButton = ContentDialogButton.Primary,
				XamlRoot = base.XamlRoot
			}.ShowAsync() == ContentDialogResult.Primary;
		}
		if (flag)
		{
			return true;
		}
		await new ContentDialog
		{
			Title = "Title_InvalidGamePath".GetLocalized(),
			Content = string.Format("Err_ExeNotFoundAtPath_Format".GetLocalized(), string.Join(" / ", list)),
			CloseButtonText = "OkBtn".GetLocalized(),
			XamlRoot = base.XamlRoot
		}.ShowAsync();
		return false;
	}

	private async Task ProcessPathInput(string path)
	{
		if (string.IsNullOrWhiteSpace(path))
		{
			ShowEmptyState();
			return;
		}
		try
		{
			if (Directory.Exists(path))
			{
				if (await ValidateGameExecutableAsync(path))
				{
					await LoadGameInfoAsync(path);
					await _localSettingsService.SaveSettingAsync("GameInstallationPath", path);
					WeakReferenceMessenger.Default.Send(new GamePathChangedMessage(path));
				}
				else
				{
					PathTextBox.Text = string.Empty;
					ShowEmptyState();
				}
				return;
			}
			await new ContentDialog
			{
				Title = "Title_InvalidPath".GetLocalized(),
				Content = "Msg_PathDoesNotExist".GetLocalized(),
				PrimaryButtonText = "OkBtn".GetLocalized(),
				XamlRoot = base.XamlRoot
			}.ShowAsync();
			if (await _localSettingsService.ReadSettingAsync("GameInstallationPath") is string text)
			{
				PathTextBox.Text = text.Trim('"').Trim();
			}
			else
			{
				PathTextBox.Text = string.Empty;
			}
		}
		catch (Exception ex)
		{
			await ShowError(string.Format("Err_PathProcessingFailed_Format".GetLocalized(), ex.Message));
			PathTextBox.Text = string.Empty;
			ShowEmptyState();
		}
	}

	private async void PathTextBox_KeyDown(object sender, KeyRoutedEventArgs e)
	{
		if (e.Key == VirtualKey.Enter && ApplyPathButton.IsEnabled)
		{
			e.Handled = true;
			await ProcessPathInput(PathTextBox.Text.Trim());
		}
	}

	private async Task ShowAutoPathDialog(string foundPath)
	{
		if (string.IsNullOrEmpty(foundPath) || base.XamlRoot == null)
		{
			return;
		}
		try
		{
			if (await new ContentDialog
			{
				Title = "Title_AutoFoundGamePath".GetLocalized(),
				Content = string.Format("Msg_DetectedPossiblePath_Format".GetLocalized(), foundPath),
				PrimaryButtonText = "ApplyBtn".GetLocalized(),
				CloseButtonText = "Btn_SelectManually".GetLocalized(),
				DefaultButton = ContentDialogButton.Primary,
				XamlRoot = base.XamlRoot
			}.ShowAsync() == ContentDialogResult.Primary)
			{
				PathTextBox.Text = foundPath;
				await LoadGameInfoAsync(foundPath);
				await _localSettingsService.SaveSettingAsync("GameInstallationPath", foundPath);
				WeakReferenceMessenger.Default.Send(new GamePathChangedMessage(foundPath));
			}
			else
			{
				await PickGameFolderAsync();
			}
		}
		catch (Exception)
		{
		}
	}

	private async void SelectPath_Click(object sender, RoutedEventArgs e)
	{
		await PickGameFolderAsync();
	}

	private async void ClearPath_Click(object sender, RoutedEventArgs e)
	{
		PathTextBox.Text = string.Empty;
		_currentConfig = null;
		await _localSettingsService.SaveSettingAsync("GameInstallationPath", string.Empty);
		WeakReferenceMessenger.Default.Send(new GamePathChangedMessage(string.Empty));
		ShowEmptyState();
	}

	private async Task PickGameFolderAsync()
	{
		string text = await FilePickerService.PickOpenFileAsync(null, new(string, string[])[1] { ("Common_ExecutableFiles".GetLocalized(), new string[1] { ".exe" }) }, PickerLocationId.ComputerFolder, delegate(string msg)
		{
			WeakReferenceMessenger.Default.Send(new NotificationMessage("ErrorTitle".GetLocalized(), msg, NotificationType.Error));
		});
		if (!string.IsNullOrEmpty(text))
		{
			string directoryName = Path.GetDirectoryName(text);
			if (!string.IsNullOrEmpty(directoryName))
			{
				PathTextBox.Text = directoryName;
				await ProcessPathInput(directoryName);
			}
		}
	}

	private async Task LoadGameInfoAsync(string gamePath)
	{
		gamePath = gamePath?.Trim('"').Trim();
		if (string.IsNullOrEmpty(gamePath) || !Directory.Exists(gamePath))
		{
			ShowEmptyState();
			return;
		}
		LoadingRing.IsActive = true;
		try
		{
			GameConfigData config = new GameConfigData
			{
				GamePath = gamePath
			};
			_currentConfig = config;
			ShowInfo();
			await Task.Run(async delegate
			{
				string text = Path.Combine(gamePath, "config.ini");
				if (!File.Exists(text))
				{
					text = Directory.GetFiles(gamePath, "config.ini", SearchOption.AllDirectories).FirstOrDefault();
				}
				if (text != null && File.Exists(text))
				{
					string text2 = (await File.ReadAllTextAsync(text)).Split('\n').FirstOrDefault((string line) => line.StartsWith("game_version=", StringComparison.OrdinalIgnoreCase));
					if (text2 != null)
					{
						string[] array = text2.Split('=', 2);
						if (array.Length > 1)
						{
							config.Version = array[1].Trim();
						}
					}
				}
				else
				{
					config.Version = "Msg_VersionInfoNotFound".GetLocalized();
				}
				GameServerScheme gameServerScheme = App.GetService<GameServerConfigurationService>().TryDetectCurrentScheme(gamePath);
				config.ServerType = gameServerScheme?.DisplayName ?? "UnknownGeneric".GetLocalized();
				config.DirectorySize = CalculateDirectorySize(gamePath);
				base.DispatcherQueue.TryEnqueue(delegate
				{
					ShowInfo();
				});
			});
			GetGameBranchesInfoAsync();
			RefreshUpdateStateAsync();
		}
		catch (Exception)
		{
			ShowEmptyState();
		}
		finally
		{
			LoadingRing.IsActive = false;
		}
	}

	private void ShowInfo()
	{
		if (_currentConfig != null)
		{
			VersionText.Text = _currentConfig.Version;
			ServerText.Text = _currentConfig.ServerType;
			SizeText.Text = _currentConfig.DirectorySize;
			InfoPanel.Visibility = Visibility.Visible;
			EmptyPanel.Visibility = Visibility.Collapsed;
		}
	}

	private void ShowEmptyState()
	{
		InfoPanel.Visibility = Visibility.Collapsed;
		EmptyPanel.Visibility = Visibility.Visible;
	}

	private string CalculateDirectorySize(string path)
	{
		try
		{
			EnumerationOptions enumerationOptions = new EnumerationOptions
			{
				RecurseSubdirectories = true,
				IgnoreInaccessible = true,
				AttributesToSkip = FileAttributes.ReparsePoint
			};
			long num = 0L;
			foreach (FileInfo item in new DirectoryInfo(path).EnumerateFiles("*", enumerationOptions))
			{
				num += item.Length;
			}
			return (num >= 1048576) ? ((num < 1073741824) ? $"{(double)num / 1048576.0:F2} MB" : $"{(double)num / 1073741824.0:F2} GB") : ((num < 1024) ? $"{num} Bytes" : $"{(double)num / 1024.0:F2} KB");
		}
		catch
		{
			return "Msg_CannotCalculate".GetLocalized();
		}
	}

	private void PreDownloadGame_Click(object sender, RoutedEventArgs e)
	{
		string gameDirectory = GetGameDirectory();
		if (gameDirectory == null)
		{
			ShowError("Err_GamePathNotFound".GetLocalized());
		}
		else
		{
			new GameUpdateWindow(gameDirectory, GameUpdateOperationKind.Predownload).Activate();
		}
	}

	private void UpdateGame_Click(object sender, RoutedEventArgs e)
	{
		string gameDirectory = GetGameDirectory();
		if (gameDirectory == null)
		{
			ShowError("Err_GamePathNotFound".GetLocalized());
		}
		else
		{
			new GameUpdateWindow(gameDirectory, GameUpdateOperationKind.Update).Activate();
		}
	}

	private async Task RefreshUpdateStateAsync()
	{
		string gameDirectory = GetGameDirectory();
		if (gameDirectory != null)
		{
			PredownloadStatus status;
			bool finished = GameUpdateService.IsPredownloadFinished(gameDirectory, out status);
			base.DispatcherQueue.TryEnqueue(delegate
			{
				PredownloadFinishedBadge.Visibility = ((!finished) ? Visibility.Collapsed : Visibility.Visible);
			});
		}
	}

	private void DownloadGame_Click(object sender, RoutedEventArgs e)
	{
		string text = _currentConfig?.GamePath;
		if (string.IsNullOrWhiteSpace(text))
		{
			text = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Genshin Game");
		}
		if (!Directory.Exists(text))
		{
			try
			{
				Directory.CreateDirectory(text);
			}
			catch (Exception ex)
			{
				ContentDialog contentDialog = new ContentDialog();
				contentDialog.Title = "Title_PathError".GetLocalized();
				contentDialog.Content = string.Format("Err_CannotCreateGameDir_Format".GetLocalized(), text, ex.Message);
				contentDialog.CloseButtonText = "OkBtn".GetLocalized();
				contentDialog.XamlRoot = base.XamlRoot;
				contentDialog.ShowAsync();
				return;
			}
		}
		new DownloadWindow(text).Activate();
	}

	private async Task GetGameBranchesInfoAsync()
	{
		try
		{
			using HttpClient client = new HttpClient
			{
				Timeout = TimeSpan.FromSeconds(10.0)
			};
			string requestUri = "https://hyp-api.mihoyo.com/hyp/hyp-connect/api/getGameBranches?launcher_id=jGHBHlcOq1&language=zh-cn&game_ids[]=1Z8W5NHUQb";
			JsonElement rootElement = JsonDocument.Parse(await client.GetStringAsync(requestUri)).RootElement;
			if (rootElement.GetProperty("retcode").GetInt32() != 0)
			{
				return;
			}
			JsonElement jsonElement = rootElement.GetProperty("data").GetProperty("game_branches")[0];
			string text = jsonElement.GetProperty("main").GetProperty("tag").GetString();
			string versionText = text ?? "FetchFailedShort".GetLocalized();
			base.DispatcherQueue.TryEnqueue(delegate
			{
				LatestVersionText.Text = versionText;
			});
			if (jsonElement.TryGetProperty("pre_download", out var value) && value.ValueKind != JsonValueKind.Null)
			{
				string preVersion = value.GetProperty("tag").GetString() ?? "UnknownGeneric".GetLocalized();
				base.DispatcherQueue.TryEnqueue(delegate
				{
					PreDownloadText.Text = string.Format("Msg_HasVersion_Format".GetLocalized(), preVersion);
				});
			}
			else
			{
				base.DispatcherQueue.TryEnqueue(delegate
				{
					PreDownloadText.Text = "NotAvailableGeneric".GetLocalized();
				});
			}
		}
		catch
		{
			base.DispatcherQueue.TryEnqueue(delegate
			{
				LatestVersionText.Text = "FetchFailedShort".GetLocalized();
				PreDownloadText.Text = "FetchFailedShort".GetLocalized();
			});
		}
	}

	private async void VerifyGame_Click(object sender, RoutedEventArgs e)
	{
		if (_currentConfig == null || string.IsNullOrEmpty(_currentConfig.GamePath))
		{
			await ShowError("Err_GamePathNotFound".GetLocalized());
			return;
		}
		string text = _currentConfig.GamePath;
		if (File.Exists(text))
		{
			text = Path.GetDirectoryName(text) ?? text;
		}
		Window window = new Window();
		window.SystemBackdrop = new MicaBackdrop();
		window.ExtendsContentIntoTitleBar = true;
		window.Title = "Title_VerifyGameIntegrity".GetLocalized();
		AppWindow.GetFromWindowId(Win32Interop.GetWindowIdFromWindow(WindowNative.GetWindowHandle(window))).Resize(new SizeInt32(600, 400));
		Frame frame = new Frame();
		frame.Navigate(typeof(VerifyGamePage), new SwitchPageParams
		{
			GameDir = text,
			ParentWindow = window
		});
		window.Content = frame;
		window.Activate();
	}

	private void OpenMap_Click(object sender, RoutedEventArgs e)
	{
		Window window = new Window();
		window.Title = "Title_TeyvatMap".GetLocalized();
		AppWindow.GetFromWindowId(Win32Interop.GetWindowIdFromWindow(WindowNative.GetWindowHandle(window))).Resize(new SizeInt32(1280, 800));
		Frame frame = new Frame();
		frame.Navigate(typeof(MapPage), window);
		window.Content = frame;
		window.Activate();
	}

	private async void OpenAnnouncement_Click(object sender, RoutedEventArgs e)
	{
		await GameAnnouncementLauncher.OpenAsync();
	}

	private async Task LoadRedeemCodesAsync()
	{
		_ = 1;
		try
		{
			CodesLoadingRing.IsActive = true;
			CodesLoadingRing.Visibility = Visibility.Visible;
			NoCodesText.Visibility = Visibility.Collapsed;
			RedeemCodesList.Visibility = Visibility.Collapsed;
			bool flag = false;
			if (_currentConfig?.GamePath != null)
			{
				string text = _currentConfig.GamePath;
				if (File.Exists(text))
				{
					text = Path.GetDirectoryName(text) ?? text;
				}
				flag = text != null && File.Exists(Path.Combine(text, "GenshinImpact.exe"));
			}
			using HttpClient client = new HttpClient();
			client.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64)");
			JsonSerializerOptions options = new JsonSerializerOptions
			{
				PropertyNameCaseInsensitive = true,
				AllowTrailingCommas = true,
				ReadCommentHandling = JsonCommentHandling.Skip
			};
			List<RedeemCodeItem> list = ((!flag) ? JsonSerializer.Deserialize<List<RedeemCodeItem>>(await client.GetStringAsync("https://cnb.cool/bettergi/genshin-redeem-code/-/git/raw/main/codes.json"), options) : (from c in JsonSerializer.Deserialize<HoyoCodeResponse>(await client.GetStringAsync("https://hoyo-codes.seria.moe/codes?game=genshin"), options)?.Codes?.Where((HoyoCodeItem c) => string.Equals(c.Status, "OK", StringComparison.OrdinalIgnoreCase))
				select new RedeemCodeItem
				{
					Title = c.Rewards,
					Codes = new List<string> { c.Code }
				}).ToList());
			if (list != null && list.Count > 0)
			{
				RedeemCodesList.ItemsSource = list;
				RedeemCodesList.Visibility = Visibility.Visible;
			}
			else
			{
				NoCodesText.Text = "Msg_NoNewRedeemCodes".GetLocalized();
				NoCodesText.Visibility = Visibility.Visible;
			}
		}
		catch (Exception)
		{
			NoCodesText.Text = "Err_FetchFailedCheckNetwork".GetLocalized();
			NoCodesText.Visibility = Visibility.Visible;
		}
		finally
		{
			CodesLoadingRing.IsActive = false;
			CodesLoadingRing.Visibility = Visibility.Collapsed;
		}
	}

	private void ToggleCodes_Click(object sender, RoutedEventArgs e)
	{
		StopRedeemExpandAnimation();
		if (_redeemCodesExpanded)
		{
			double actualHeight = RedeemContentPanel.ActualHeight;
			double opacity = RedeemContentPanel.Opacity;
			RedeemContentPanel.Height = actualHeight;
			Storyboard storyboard = new Storyboard();
			storyboard.Children.Add(CreateRedeemPanelAnimation("Height", actualHeight, 0.0, 260, EasingMode.EaseIn));
			storyboard.Children.Add(CreateRedeemPanelAnimation("Opacity", opacity, 0.0, 200, EasingMode.EaseIn));
			storyboard.Children.Add(CreateChevronAnimation(RedeemChevronRotate.Angle, 0.0, 260, EasingMode.EaseIn));
			storyboard.Completed += delegate
			{
				RedeemContentPanel.Visibility = Visibility.Collapsed;
				RedeemContentPanel.Height = double.NaN;
				RedeemContentPanel.Opacity = 1.0;
				_redeemCodesExpanded = false;
				_redeemExpandStoryboard = null;
			};
			_redeemExpandStoryboard = storyboard;
			storyboard.Begin();
			return;
		}
		RedeemContentPanel.Visibility = Visibility.Visible;
		RedeemContentPanel.Height = double.NaN;
		RedeemContentPanel.UpdateLayout();
		double actualHeight2 = RedeemContentPanel.ActualHeight;
		RedeemContentPanel.Height = 0.0;
		RedeemContentPanel.Opacity = 0.0;
		Storyboard storyboard2 = new Storyboard();
		storyboard2.Children.Add(CreateRedeemPanelAnimation("Height", 0.0, actualHeight2, 300, EasingMode.EaseOut));
		storyboard2.Children.Add(CreateRedeemPanelAnimation("Opacity", 0.0, 1.0, 240, EasingMode.EaseOut));
		storyboard2.Children.Add(CreateChevronAnimation(RedeemChevronRotate.Angle, 180.0, 300, EasingMode.EaseOut));
		storyboard2.Completed += delegate
		{
			RedeemContentPanel.Height = double.NaN;
			RedeemContentPanel.Opacity = 1.0;
			_redeemCodesExpanded = true;
			_redeemExpandStoryboard = null;
		};
		_redeemExpandStoryboard = storyboard2;
		storyboard2.Begin();
	}

	private void StopRedeemExpandAnimation()
	{
		if (!(_redeemExpandStoryboard == null))
		{
			RedeemContentPanel.Height = RedeemContentPanel.ActualHeight;
			RedeemContentPanel.Opacity = RedeemContentPanel.Opacity;
			RedeemChevronRotate.Angle = RedeemChevronRotate.Angle;
			_redeemExpandStoryboard.Stop();
			_redeemExpandStoryboard = null;
		}
	}

	private DoubleAnimation CreateRedeemPanelAnimation(string property, double from, double to, int durationMs, EasingMode easing)
	{
		DoubleAnimation obj = new DoubleAnimation
		{
			EnableDependentAnimation = true,
			From = from,
			To = to,
			Duration = new Duration(TimeSpan.FromMilliseconds(durationMs)),
			EasingFunction = new CubicEase
			{
				EasingMode = easing
			}
		};
		Storyboard.SetTarget(obj, RedeemContentPanel);
		Storyboard.SetTargetProperty(obj, property);
		return obj;
	}

	private DoubleAnimation CreateChevronAnimation(double from, double to, int durationMs, EasingMode easing)
	{
		DoubleAnimation obj = new DoubleAnimation
		{
			From = from,
			To = to,
			Duration = new Duration(TimeSpan.FromMilliseconds(durationMs)),
			EasingFunction = new CubicEase
			{
				EasingMode = easing
			}
		};
		Storyboard.SetTarget(obj, RedeemChevronRotate);
		Storyboard.SetTargetProperty(obj, "Angle");
		return obj;
	}

	private void CopyCode_Click(object sender, RoutedEventArgs e)
	{
		Button btn = sender as Button;
		if ((object)btn == null || !(btn.Tag is string text))
		{
			return;
		}
		DataPackage dataPackage = new DataPackage();
		dataPackage.SetText(text);
		Clipboard.SetContent(dataPackage);
		object originalContent = btn.Content;
		btn.Content = "Btn_Copied".GetLocalized();
		btn.IsEnabled = false;
		Task.Delay(1000).ContinueWith(delegate
		{
			base.DispatcherQueue.TryEnqueue(delegate
			{
				btn.Content = originalContent;
				btn.IsEnabled = true;
			});
		});
	}

	private async void SwitchServer_Click(object sender, RoutedEventArgs e)
	{
		if (_currentConfig == null || string.IsNullOrEmpty(_currentConfig.GamePath))
		{
			await ShowError("Err_GamePathNotFound".GetLocalized());
			return;
		}
		string gameDir = _currentConfig.GamePath;
		gameDir = gameDir.Trim().Trim('"');
		if (File.Exists(gameDir))
		{
			gameDir = Path.GetDirectoryName(gameDir) ?? gameDir;
		}
		string text = Path.Combine(gameDir, "config.ini");
		if (!File.Exists(text))
		{
			await ShowError(string.Format("Err_ConfigIniNotFound_Format".GetLocalized(), text));
			return;
		}
		bool isGlobalExe = File.Exists(Path.Combine(gameDir, "GenshinImpact.exe"));
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 10.0
		};
		ContentDialog dialog = new ContentDialog
		{
			Title = "SwitchServerTitle".GetLocalized(),
			CloseButtonText = "CancelBtn".GetLocalized(),
			XamlRoot = base.XamlRoot
		};
		if (isGlobalExe)
		{
			stackPanel.Children.Add(new TextBlock
			{
				Text = "Msg_GlobalClientNoSwitchToBili".GetLocalized(),
				TextWrapping = TextWrapping.Wrap
			});
			dialog.PrimaryButtonText = "Btn_SwitchToOfficialServer".GetLocalized();
		}
		else
		{
			stackPanel.Children.Add(new TextBlock
			{
				Text = "Label_ChooseTargetServer".GetLocalized(),
				TextWrapping = TextWrapping.Wrap
			});
			dialog.PrimaryButtonText = "Btn_SwitchToBiliServer".GetLocalized();
			dialog.SecondaryButtonText = "Btn_SwitchToOfficialServer".GetLocalized();
		}
		Button button = new Button
		{
			Content = "Btn_ConvertBetweenGlobalAndCN".GetLocalized(),
			HorizontalAlignment = HorizontalAlignment.Stretch
		};
		button.Click += delegate
		{
			dialog.Hide();
			OpenAdvancedServerSwitchWindow(gameDir);
		};
		stackPanel.Children.Add(button);
		dialog.Content = stackPanel;
		ContentDialogResult contentDialogResult = await dialog.ShowAsync();
		if (isGlobalExe)
		{
			if (contentDialogResult == ContentDialogResult.Primary)
			{
				OpenAdvancedServerSwitchWindow(gameDir, "CN");
			}
			return;
		}
		switch (contentDialogResult)
		{
		case ContentDialogResult.Primary:
			OpenAdvancedServerSwitchWindow(gameDir, "Bili");
			break;
		case ContentDialogResult.Secondary:
			OpenAdvancedServerSwitchWindow(gameDir, "CN");
			break;
		}
	}

	internal static void OpenAdvancedServerSwitchWindow(string gameDir, string targetServer = "")
	{
		Window window = new Window();
		window.SystemBackdrop = new MicaBackdrop();
		window.ExtendsContentIntoTitleBar = true;
		window.Title = "SwitchServerTitle".GetLocalized();
		AppWindow fromWindowId = AppWindow.GetFromWindowId(Win32Interop.GetWindowIdFromWindow(WindowNative.GetWindowHandle(window)));
		Frame frame = new Frame();
		frame.Navigate(typeof(AdvancedServerSwitchPage), new SwitchPageParams
		{
			GameDir = gameDir,
			ParentWindow = window,
			TargetServer = targetServer
		});
		window.Content = frame;
		ApplyMainWindowBounds(fromWindowId);
		window.Activate();
	}

	private static void ApplyMainWindowBounds(AppWindow appWindow)
	{
		AppWindow appWindow2 = App.MainWindow?.AppWindow;
		if ((object)appWindow2 != null)
		{
			SizeInt32 size = appWindow2.Size;
			if (size.Width > 0 && size.Height > 0)
			{
				if (appWindow2.IsVisible && (!(appWindow2.Presenter is OverlappedPresenter overlappedPresenter) || overlappedPresenter.State != OverlappedPresenterState.Minimized))
				{
					appWindow.MoveAndResize(new RectInt32(appWindow2.Position.X, appWindow2.Position.Y, size.Width, size.Height));
					if (appWindow2.Presenter is OverlappedPresenter { State: OverlappedPresenterState.Maximized } && appWindow.Presenter is OverlappedPresenter overlappedPresenter3)
					{
						overlappedPresenter3.Maximize();
					}
				}
				else
				{
					appWindow.Resize(size);
					WindowManagerHelper.CenterWindowOnScreen(appWindow, size.Width, size.Height);
				}
				return;
			}
		}
		appWindow.Resize(new SizeInt32(1280, 720));
	}

	private async void CreateShortcut_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			ILocalSettingsService localSettings = App.GetService<ILocalSettingsService>();
			string rawPath = (await localSettings.ReadSettingAsync("GameInstallationPath")) as string;
			if (string.IsNullOrEmpty(rawPath))
			{
				await ShowError("Err_GamePathNotSet".GetLocalized());
				return;
			}
			string finalExePath = rawPath;
			if (Directory.Exists(rawPath))
			{
				List<string> obj = await GameExeManager.GetExeNamesAsync();
				bool flag = false;
				foreach (string item2 in obj)
				{
					string text = Path.Combine(rawPath, item2);
					if (File.Exists(text))
					{
						finalExePath = text;
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					await ShowError(string.Format("Err_ExeNotFoundInFolder_Format".GetLocalized(), rawPath));
					return;
				}
			}
			string appPath = Environment.ProcessPath;
			bool isLightweightMode = App.GetService<LightweightPluginService>().IsLightweightMode;
			string targetPluginFolder = (isLightweightMode ? "YuanShen-UnlockerLite" : "FuFuPlugin");
			bool includeLegacyMain = !isLightweightMode;
			IReadOnlyList<PresetModel> itemsSource = await Task.Run(delegate
			{
				string directory = PluginPresetStorage.GetDirectory(targetPluginFolder);
				IReadOnlyList<PresetModel> readOnlyList = PluginPresetStorage.ReadPresets(directory, includeLegacyMain);
				if (readOnlyList.Count > 0)
				{
					return readOnlyList;
				}
				string fallbackDirectory = PluginPresetStorage.GetFallbackDirectory(targetPluginFolder);
				return (!string.Equals(directory, fallbackDirectory, StringComparison.OrdinalIgnoreCase)) ? PluginPresetStorage.ReadPresets(fallbackDirectory, includeLegacyMain) : readOnlyList;
			});
			ComboBox presetComboBox = new ComboBox
			{
				ItemsSource = itemsSource,
				DisplayMemberPath = "Name",
				PlaceholderText = "Placeholder_DefaultUseCurrentPreset".GetLocalized(),
				Width = 300.0,
				Margin = new Thickness(0.0, 10.0, 0.0, 0.0)
			};
			string defaultShortcutName = Path.GetFileNameWithoutExtension("FileName_ShortcutName".GetLocalized());
			TextBox nameTextBox = new TextBox
			{
				Text = defaultShortcutName,
				PlaceholderText = "Placeholder_ShortcutName".GetLocalized(),
				Width = 300.0,
				Margin = new Thickness(0.0, 10.0, 0.0, 0.0)
			};
			bool nameEdited = false;
			nameTextBox.TextChanged += delegate
			{
				nameEdited = true;
			};
			presetComboBox.SelectionChanged += delegate
			{
				if (!nameEdited && presetComboBox.SelectedItem is PresetModel presetModel2)
				{
					nameTextBox.Text = (string.IsNullOrWhiteSpace(presetModel2.Name) ? defaultShortcutName : presetModel2.Name);
				}
			};
			object obj2 = await localSettings.ReadSettingAsync("IsCustomLaunchParametersEnabled");
			object obj3 = ((obj2 == null || !Convert.ToBoolean(obj2)) ? null : (await localSettings.ReadSettingAsync("CustomLaunchParameters")));
			object obj4 = obj3;
			string customLaunchParams = obj4 as string;
			string arg = (string.IsNullOrWhiteSpace(customLaunchParams) ? "None_Value".GetLocalized() : customLaunchParams);
			StackPanel stackPanel = new StackPanel
			{
				Spacing = 10.0
			};
			stackPanel.Children.Add(new TextBlock
			{
				Text = "Msg_ChooseShortcutAction".GetLocalized(),
				TextWrapping = TextWrapping.Wrap
			});
			stackPanel.Children.Add(new TextBlock
			{
				Text = string.Format("Msg_ImportedLaunchParams_Format".GetLocalized(), arg),
				Opacity = 0.7,
				TextWrapping = TextWrapping.Wrap
			});
			stackPanel.Children.Add(new TextBlock
			{
				Text = "Label_SpecifyInjectionPreset".GetLocalized(),
				Margin = new Thickness(0.0, 5.0, 0.0, 0.0)
			});
			stackPanel.Children.Add(presetComboBox);
			stackPanel.Children.Add(new TextBlock
			{
				Text = "Label_ShortcutName".GetLocalized(),
				Margin = new Thickness(0.0, 5.0, 0.0, 0.0)
			});
			stackPanel.Children.Add(nameTextBox);
			ContentDialogResult contentDialogResult = await new ContentDialog
			{
				Title = "Title_ChooseAction".GetLocalized(),
				Content = stackPanel,
				PrimaryButtonText = "Btn_CreateDesktopShortcut".GetLocalized(),
				SecondaryButtonText = "Btn_CopyLaunchCommand".GetLocalized(),
				CloseButtonText = "CancelBtn".GetLocalized(),
				DefaultButton = ContentDialogButton.Primary,
				XamlRoot = base.XamlRoot
			}.ShowAsync();
			if (contentDialogResult == ContentDialogResult.None)
			{
				return;
			}
			string value = "";
			if (presetComboBox.SelectedItem is PresetModel presetModel)
			{
				value = " --preset " + GameLauncherService.QuoteArgument(presetModel.Id, forceQuotes: true);
			}
			string value2 = "";
			if (!string.IsNullOrWhiteSpace(customLaunchParams))
			{
				value2 = " " + customLaunchParams;
			}
			string text2 = $"--elevated-inject {GameLauncherService.QuoteArgument(finalExePath)}{value} --{value2}";
			string fullCommandLine = GameLauncherService.QuoteArgument(appPath ?? string.Empty) + " " + text2;
			switch (contentDialogResult)
			{
			case ContentDialogResult.Primary:
			{
				string fullName = Directory.CreateDirectory(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "DeskBox", "自制工具")).FullName;
				string text3 = (string.IsNullOrWhiteSpace(nameTextBox.Text) ? defaultShortcutName : nameTextBox.Text.Trim());
				char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
				foreach (char c in invalidFileNameChars)
				{
					text3 = text3.Replace(c.ToString(), string.Empty);
				}
				if (string.IsNullOrWhiteSpace(text3))
				{
					text3 = defaultShortcutName;
				}
				if (!text3.EndsWith(".lnk", StringComparison.OrdinalIgnoreCase))
				{
					text3 += ".lnk";
				}
				string text4 = Path.Combine(fullName, text3);
				dynamic val = Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
				dynamic val2 = val.CreateShortcut(text4);
				val2.TargetPath = appPath;
				val2.Arguments = text2;
				val2.WorkingDirectory = AppContext.BaseDirectory;
				val2.IconLocation = finalExePath + ",0";
				val2.Description = "Desc_ShortcutDescription".GetLocalized();
				val2.Save();
				using (FileStream fileStream = new FileStream(text4, FileMode.Open, FileAccess.ReadWrite))
				{
					fileStream.Seek(21L, SeekOrigin.Begin);
					int num2 = fileStream.ReadByte();
					fileStream.Seek(21L, SeekOrigin.Begin);
					fileStream.WriteByte((byte)(num2 | 0x20));
				}
				await new ContentDialog
				{
					Title = "Title_ShortcutCreated".GetLocalized(),
					Content = "Msg_ShortcutCreated".GetLocalized(),
					CloseButtonText = "OkBtn".GetLocalized(),
					XamlRoot = base.XamlRoot
				}.ShowAsync();
				break;
			}
			case ContentDialogResult.Secondary:
			{
				TextBox item = new TextBox
				{
					Text = fullCommandLine,
					IsReadOnly = true,
					TextWrapping = TextWrapping.Wrap,
					Height = 100.0,
					AcceptsReturn = true,
					FontFamily = new FontFamily("Consolas, Courier New, Monospace")
				};
				if (await new ContentDialog
				{
					Title = "Title_LaunchCommand".GetLocalized(),
					Content = new StackPanel
					{
						Spacing = 10.0,
						Children = 
						{
							(UIElement)new TextBlock
							{
								Text = "Msg_LaunchCommandInstructions".GetLocalized(),
								TextWrapping = TextWrapping.Wrap
							},
							(UIElement)item
						}
					},
					PrimaryButtonText = "Btn_CopyAndClose".GetLocalized(),
					CloseButtonText = "CloseBtn".GetLocalized(),
					DefaultButton = ContentDialogButton.Primary,
					XamlRoot = base.XamlRoot
				}.ShowAsync() == ContentDialogResult.Primary)
				{
					DataPackage dataPackage = new DataPackage();
					dataPackage.SetText(fullCommandLine);
					Clipboard.SetContent(dataPackage);
				}
				break;
			}
			}
		}
		catch (Exception ex)
		{
			await ShowError(string.Format("Err_OperationFailed_Format".GetLocalized(), ex.Message));
		}
	}

	public GameSettingsPage()
	{
		InitializeComponent();
		_localSettingsService = App.GetService<ILocalSettingsService>();
		_accountsFilePath = AppPaths.GameAccountsFile;
		base.Loaded += GameSettingsPage_Loaded;
	}

	private async void GameSettingsPage_Loaded(object sender, RoutedEventArgs e)
	{
		EntranceStoryboard.Begin();
		try
		{
			if (await _localSettingsService.ReadSettingAsync("IsFpsOverlayEnabled") is bool isOn)
			{
				FpsOverlayToggle.Toggled -= FpsOverlayToggle_Toggled;
				FpsOverlayToggle.IsOn = isOn;
				FpsOverlayToggle.Toggled += FpsOverlayToggle_Toggled;
			}
		}
		catch (Exception)
		{
		}
		try
		{
			string text = (await _localSettingsService.ReadSettingAsync("GameInstallationPath")) as string;
			if (!string.IsNullOrWhiteSpace(text))
			{
				text = text.Trim('"').Trim();
				PathTextBox.Text = text;
				await LoadGameInfoAsync(text);
			}
			else
			{
				string foundPath = await GamePathFinder.FindGamePathAsync();
				if (!string.IsNullOrEmpty(foundPath))
				{
					base.DispatcherQueue.TryEnqueue(async delegate
					{
						await ShowAutoPathDialog(foundPath);
					});
				}
			}
			await LoadAccountsAsync();
		}
		catch (Exception)
		{
		}
		await LoadRedeemCodesAsync();
	}

	private async void FpsOverlayToggle_Toggled(object sender, RoutedEventArgs e)
	{
		if (FpsOverlayToggle.IsOn)
		{
			if (!FpsOverlayService.Instance.IsAdministrator())
			{
				FpsOverlayToggle.IsOn = false;
				await ShowError("Err_FpsMonitorNeedsAdmin".GetLocalized());
			}
			else
			{
				await _localSettingsService.SaveSettingAsync("IsFpsOverlayEnabled", value: true);
			}
		}
		else
		{
			FpsOverlayService.Instance.StopOverlay();
			await _localSettingsService.SaveSettingAsync("IsFpsOverlayEnabled", value: false);
		}
	}

	private async Task ShowError(string message)
	{
		await new ContentDialog
		{
			Title = "Title_OperationFailed".GetLocalized(),
			Content = message,
			CloseButtonText = "OkBtn".GetLocalized(),
			XamlRoot = base.XamlRoot
		}.ShowAsync();
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Pages/GameSettingsPage.xaml");
			Application.LoadComponent(this, resourceLocator, ComponentResourceLocation.Application);
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void Connect(int connectionId, object target)
	{
		switch (connectionId)
		{
		case 2:
			EntranceStoryboard = target.As<Storyboard>();
			break;
		case 3:
			ExitStoryboard = target.As<Storyboard>();
			break;
		case 14:
			RootLayoutGrid = target.As<Grid>();
			break;
		case 15:
			RootLayoutScale = target.As<ScaleTransform>();
			break;
		case 16:
			LayoutStates = target.As<VisualStateGroup>();
			break;
		case 17:
			WideState = target.As<VisualState>();
			break;
		case 18:
			NarrowState = target.As<VisualState>();
			break;
		case 19:
			MainContentGrid = target.As<Grid>();
			break;
		case 20:
			QuickActionsGrid = target.As<Grid>();
			break;
		case 21:
			FpsOverlayToggle = target.As<ToggleSwitch>();
			FpsOverlayToggle.Toggled += FpsOverlayToggle_Toggled;
			break;
		case 22:
			BtnDownloadGame = target.As<Button>();
			BtnDownloadGame.Click += DownloadGame_Click;
			break;
		case 23:
			BtnSwitchServer = target.As<Button>();
			BtnSwitchServer.Click += SwitchServer_Click;
			break;
		case 24:
			BtnMap = target.As<Button>();
			BtnMap.Click += OpenMap_Click;
			break;
		case 25:
			BtnNotice = target.As<Button>();
			BtnNotice.Click += OpenAnnouncement_Click;
			break;
		case 26:
			BtnVerifyGame = target.As<Button>();
			BtnVerifyGame.Click += VerifyGame_Click;
			break;
		case 27:
			target.As<Button>().Click += CreateShortcut_Click;
			break;
		case 28:
			BtnPredownloadGame = target.As<Button>();
			BtnPredownloadGame.Click += PreDownloadGame_Click;
			break;
		case 29:
			BtnUpdateGame = target.As<Button>();
			BtnUpdateGame.Click += UpdateGame_Click;
			break;
		case 30:
			PredownloadFinishedBadge = target.As<Border>();
			break;
		case 31:
			AccountSectionContainer = target.As<Grid>();
			break;
		case 32:
			AccountsListView = target.As<ListView>();
			break;
		case 34:
			target.As<Button>().Click += SwitchAccount_Click;
			break;
		case 35:
			target.As<Button>().Click += DeleteAccount_Click;
			break;
		case 36:
			target.As<TextBlock>().DoubleTapped += AccountName_DoubleTapped;
			break;
		case 37:
			target.As<Button>().Click += AddAccount_Click;
			break;
		case 38:
			target.As<Button>().Click += RefreshAccounts_Click;
			break;
		case 39:
			RedeemContentPanel = target.As<StackPanel>();
			break;
		case 40:
			RedeemCodesList = target.As<ItemsControl>();
			break;
		case 41:
			NoCodesText = target.As<TextBlock>();
			break;
		case 44:
			target.As<Button>().Click += CopyCode_Click;
			break;
		case 45:
			target.As<Button>().Click += ToggleCodes_Click;
			break;
		case 46:
			RedeemChevron = target.As<FontIcon>();
			break;
		case 47:
			RedeemChevronRotate = target.As<RotateTransform>();
			break;
		case 48:
			CodesLoadingRing = target.As<ProgressRing>();
			break;
		case 49:
			EmptyPanel = target.As<Grid>();
			break;
		case 50:
			InfoPanel = target.As<Grid>();
			break;
		case 51:
			StatsGrid = target.As<Grid>();
			break;
		case 52:
			StatCard_Latest = target.As<Border>();
			break;
		case 53:
			StatCard_PreDownload = target.As<Border>();
			break;
		case 54:
			PreDownloadText = target.As<TextBlock>();
			break;
		case 55:
			LatestVersionText = target.As<TextBlock>();
			break;
		case 56:
			SizeText = target.As<TextBlock>();
			break;
		case 57:
			ServerText = target.As<TextBlock>();
			break;
		case 58:
			VersionText = target.As<TextBlock>();
			break;
		case 59:
			LoadingRing = target.As<ProgressRing>();
			break;
		case 60:
			PathTextBox = target.As<TextBox>();
			PathTextBox.TextChanged += PathTextBox_TextChanged;
			PathTextBox.KeyDown += PathTextBox_KeyDown;
			break;
		case 61:
			ApplyPathButton = target.As<Button>();
			ApplyPathButton.Click += ApplyPath_Click;
			break;
		case 62:
			target.As<Button>().Click += SelectPath_Click;
			break;
		case 63:
			target.As<Button>().Click += ClearPath_Click;
			break;
		}
		_contentLoaded = true;
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public IComponentConnector GetBindingConnector(int connectionId, object target)
	{
		return null;
	}
}
