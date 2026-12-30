using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using FufuLauncher.Messages;
using FufuLauncher.Models;
using FufuLauncher.Models.MiHoYo.Identity;
using FufuLauncher.Services;
using FufuLauncher.Views;
using Microsoft.UI.Dispatching;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using Windows.ApplicationModel.DataTransfer;

namespace FufuLauncher.ViewModels;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Data.INotifyPropertyChanged")]
[WinRTExposedType(typeof(FufuLauncher_Models_FufuCloudUigfUidItemWinRTTypeDetails))]
public class AccountViewModel : ObservableRecipient
{
	private readonly ILocalSettingsService _localSettingsService;

	private readonly IUserInfoService _userInfoService;

	private readonly INavigationService _navigationService;

	private readonly INotificationService _notificationService;

	private readonly DispatcherQueue _dispatcherQueue;

	private readonly AccountManager _accountManager;

	private int _loadVersion;

	private string? _lastNotifiedAccountId;

	private volatile bool _isDisposed;

	[ObservableProperty]
	[NotifyPropertyChangedFor("IsLoggedIn")]
	[NotifyPropertyChangedFor("IsNotLoggedIn")]
	private AccountInfo? _currentAccount;

	[ObservableProperty]
	private string _loginButtonText = "Account_LoginMiyoushe".GetLocalized();

	[ObservableProperty]
	private string _statusMessage = "";

	[ObservableProperty]
	private GameRolesResponse? _gameRolesInfo;

	[ObservableProperty]
	private UserFullInfoResponse? _userFullInfo;

	[ObservableProperty]
	private bool _isLoadingUserInfo;

	[ObservableProperty]
	private bool _isBoundRoleLoading = true;

	[ObservableProperty]
	private ObservableCollection<AccountInfo> _savedAccounts = new ObservableCollection<AccountInfo>();

	private MiyousheQrWindow? _miyousheQrWindow;

	private bool _avatarPendantSettingLoaded;

	[ObservableProperty]
	private bool _isAvatarPendantEnabled;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? openMiyousheQrCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? navigateToGachaCommand;

	public bool IsLoggedIn => CurrentAccount != null;

	public bool IsNotLoggedIn => CurrentAccount == null;

	public IRelayCommand OpenSecurityCenterCommand { get; }

	public bool HasSavedAccounts => SavedAccounts.Count > 0;

	public bool HasCommunityData => UserFullInfo?.data?.user_info?.achieve != null;

	public string CommunityLikeCount => UserFullInfo?.data?.user_info?.achieve?["like_num"]?.ToString() ?? "-";

	public string CommunityPostCount => UserFullInfo?.data?.user_info?.achieve?["post_num"]?.ToString() ?? "-";

	public string CommunityReplyCount => UserFullInfo?.data?.user_info?.achieve?["replypost_num"]?.ToString() ?? "-";

	public List<GameRoleInfo>? BoundRoles => GameRolesInfo?.data?.list;

	public bool HasBoundRoles
	{
		get
		{
			List<GameRoleInfo> boundRoles = BoundRoles;
			if (boundRoles != null)
			{
				return boundRoles.Count > 0;
			}
			return false;
		}
	}

	public bool ShowBoundRoleLoadingHint
	{
		get
		{
			if (IsBoundRoleLoading)
			{
				return !HasBoundRoles;
			}
			return false;
		}
	}

	public bool ShowBoundRoleEmptyState
	{
		get
		{
			if (!IsBoundRoleLoading)
			{
				return !HasBoundRoles;
			}
			return false;
		}
	}

	public IRelayCommand LockAccountCommand { get; }

	public IRelayCommand LoginCommand { get; }

	public IRelayCommand LogoutCommand { get; }

	public IRelayCommand LoadUserInfoCommand { get; }

	public IRelayCommand OpenGenshinDataCommand { get; }

	public IRelayCommand CopyCookieCommand { get; }

	public IRelayCommand RefreshCookieCommand { get; }

	public IRelayCommand AddAccountCommand { get; }

	public IRelayCommand<AccountInfo> SwitchAccountCommand { get; }

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public AccountInfo? CurrentAccount
	{
		get
		{
			return _currentAccount;
		}
		set
		{
			if (!EqualityComparer<AccountInfo>.Default.Equals(_currentAccount, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CurrentAccount);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsLoggedIn);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsNotLoggedIn);
				_currentAccount = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CurrentAccount);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsLoggedIn);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsNotLoggedIn);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string LoginButtonText
	{
		get
		{
			return _loginButtonText;
		}
		[MemberNotNull("_loginButtonText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_loginButtonText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.LoginButtonText);
				_loginButtonText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.LoginButtonText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string StatusMessage
	{
		get
		{
			return _statusMessage;
		}
		[MemberNotNull("_statusMessage")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_statusMessage, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.StatusMessage);
				_statusMessage = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.StatusMessage);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public GameRolesResponse? GameRolesInfo
	{
		get
		{
			return _gameRolesInfo;
		}
		set
		{
			if (!EqualityComparer<GameRolesResponse>.Default.Equals(_gameRolesInfo, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.GameRolesInfo);
				_gameRolesInfo = value;
				OnGameRolesInfoChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.GameRolesInfo);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public UserFullInfoResponse? UserFullInfo
	{
		get
		{
			return _userFullInfo;
		}
		set
		{
			if (!EqualityComparer<UserFullInfoResponse>.Default.Equals(_userFullInfo, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.UserFullInfo);
				_userFullInfo = value;
				OnUserFullInfoChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.UserFullInfo);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsLoadingUserInfo
	{
		get
		{
			return _isLoadingUserInfo;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isLoadingUserInfo, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsLoadingUserInfo);
				_isLoadingUserInfo = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsLoadingUserInfo);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsBoundRoleLoading
	{
		get
		{
			return _isBoundRoleLoading;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isBoundRoleLoading, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsBoundRoleLoading);
				_isBoundRoleLoading = value;
				OnIsBoundRoleLoadingChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsBoundRoleLoading);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public ObservableCollection<AccountInfo> SavedAccounts
	{
		get
		{
			return _savedAccounts;
		}
		[MemberNotNull("_savedAccounts")]
		set
		{
			if (!EqualityComparer<ObservableCollection<AccountInfo>>.Default.Equals(_savedAccounts, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SavedAccounts);
				_savedAccounts = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SavedAccounts);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsAvatarPendantEnabled
	{
		get
		{
			return _isAvatarPendantEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isAvatarPendantEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsAvatarPendantEnabled);
				_isAvatarPendantEnabled = value;
				OnIsAvatarPendantEnabledChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsAvatarPendantEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand OpenMiyousheQrCommand => openMiyousheQrCommand ?? (openMiyousheQrCommand = new RelayCommand(OpenMiyousheQr));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand NavigateToGachaCommand => navigateToGachaCommand ?? (navigateToGachaCommand = new RelayCommand(NavigateToGacha));

	public void Cleanup()
	{
		_isDisposed = true;
		WeakReferenceMessenger.Default.UnregisterAll(this);
		Interlocked.Increment(ref _loadVersion);
	}

	public AccountViewModel(ILocalSettingsService localSettingsService, IUserInfoService userInfoService, INavigationService navigationService, INotificationService notificationService, AccountManager accountManager)
	{
		_localSettingsService = localSettingsService;
		_userInfoService = userInfoService;
		_navigationService = navigationService;
		_notificationService = notificationService;
		_dispatcherQueue = App.MainWindow.DispatcherQueue;
		_accountManager = accountManager;
		WeakReferenceMessenger.Default.Register(this, delegate(object r, GameRoleChangedMessage m)
		{
			RunOnUIThread(delegate
			{
				if (!_isDisposed && !(CurrentAccount?.AccountId != m.AccountId) && !(_accountManager.ActiveAccountId != m.AccountId))
				{
					GameRoleInfo gameRoleInfo = GameRoleSelection.Current(_accountManager.GetActiveAccountEntry());
					CurrentAccount.GameUid = gameRoleInfo?.game_uid ?? "";
					CurrentAccount.Level = gameRoleInfo?.level.ToString() ?? "";
					CurrentAccount.Server = gameRoleInfo?.region_name ?? "";
				}
			});
		});
		WeakReferenceMessenger.Default.Register(this, delegate(object r, GameRolesUpdatedMessage m)
		{
			RunOnUIThread(delegate
			{
				if (!_isDisposed && !(_accountManager.ActiveAccountId != m.AccountId))
				{
					List<GameRoleInfo> sessionGameRoles = _accountManager.GetSessionGameRoles(m.AccountId);
					if (sessionGameRoles != null)
					{
						GameRolesInfo = new GameRolesResponse(0, string.Empty, new GameRolesData(sessionGameRoles.ToList()));
					}
				}
			});
		});
		LoginCommand = new AsyncRelayCommand(LoginAsync);
		LogoutCommand = new AsyncRelayCommand(LogoutAsync);
		LoadUserInfoCommand = new AsyncRelayCommand((Func<Task>)async delegate
		{
			await LoadUserInfoAsync();
		});
		OpenGenshinDataCommand = new AsyncRelayCommand(OpenGenshinDataAsync);
		CopyCookieCommand = new AsyncRelayCommand(CopyCookieAsync);
		RefreshCookieCommand = new AsyncRelayCommand(RefreshCookieAsync);
		AddAccountCommand = new AsyncRelayCommand(AddNewAccountAsync);
		SwitchAccountCommand = new AsyncRelayCommand<AccountInfo>(SwitchToAccountAsync);
		OpenSecurityCenterCommand = new AsyncRelayCommand(OpenSecurityCenterAsync);
		LockAccountCommand = new AsyncRelayCommand(LockAccountAsync);
	}

	private void RunOnUIThread(Action action)
	{
		if (_isDisposed || _dispatcherQueue == null)
		{
			return;
		}
		if (_dispatcherQueue.HasThreadAccess)
		{
			if (!_isDisposed)
			{
				action();
			}
			return;
		}
		_dispatcherQueue.TryEnqueue(delegate
		{
			if (!_isDisposed)
			{
				action();
			}
		});
	}

	[RelayCommand]
	private void OpenMiyousheQr()
	{
		if (_miyousheQrWindow == null)
		{
			_miyousheQrWindow = new MiyousheQrWindow();
			_miyousheQrWindow.Closed += delegate
			{
				_miyousheQrWindow = null;
			};
		}
		_miyousheQrWindow.Activate();
	}

	public async Task DeleteAccountAsync(AccountInfo account)
	{
		if (account == null)
		{
			return;
		}
		string accountId = account.AccountId;
		bool isCurrentAccount = _accountManager.ActiveAccountId == accountId;
		try
		{
			await _accountManager.DeleteAccountAsync(accountId);
			RefreshSavedAccountsList();
			if (!isCurrentAccount)
			{
				return;
			}
			string activeAccountId = _accountManager.ActiveAccountId;
			if (activeAccountId != null)
			{
				await LoadActiveAccountAsync(activeAccountId);
				return;
			}
			RunOnUIThread(delegate
			{
				IsBoundRoleLoading = false;
				CurrentAccount = null;
				GameRolesInfo = null;
				UserFullInfo = null;
				LoginButtonText = "Account_LoginMiyoushe".GetLocalized();
				StatusMessage = "Account_NoAccount".GetLocalized();
			});
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
			Exception ex3 = ex2;
			RunOnUIThread(delegate
			{
				StatusMessage = string.Format("Account_DeleteFailed_Format".GetLocalized(), ex3.Message);
			});
		}
	}

	private async Task LoginAsync()
	{
		_ = 3;
		try
		{
			RunOnUIThread(delegate
			{
				StatusMessage = "Account_OpeningLoginWindow".GetLocalized();
			});
			(Dictionary<string, string>, string) obj = await new LoginQrWindow().ShowAndWaitAsync();
			Dictionary<string, string> item = obj.Item1;
			string item2 = obj.Item2;
			AccountEntry entry = await _accountManager.AddAccountAsync(item, item2, "Account_AddAccount".GetLocalized());
			await _accountManager.SwitchAccountAsync(entry.Id);
			await LoadActiveAccountAsync(entry.Id);
			RefreshSavedAccountsList();
			RunOnUIThread(delegate
			{
				StatusMessage = "Account_LoginSuccess".GetLocalized();
			});
		}
		catch (TaskCanceledException)
		{
			RunOnUIThread(delegate
			{
				StatusMessage = "Account_LoginCancelled".GetLocalized();
			});
		}
		catch (Exception ex2)
		{
			Exception ex3 = ex2;
			Exception ex4 = ex3;
			RunOnUIThread(delegate
			{
				StatusMessage = string.Format("Account_LoginError_Format".GetLocalized(), ex4.Message);
			});
		}
	}

	private async Task LogoutAsync()
	{
		try
		{
			Interlocked.Increment(ref _loadVersion);
			await _accountManager.LogoutAsync();
			WeakReferenceMessenger.Default.Send(new AccountChangedMessage());
			RunOnUIThread(delegate
			{
				IsBoundRoleLoading = false;
				CurrentAccount = null;
				GameRolesInfo = null;
				UserFullInfo = null;
				LoginButtonText = "Account_LoginMiyoushe".GetLocalized();
				StatusMessage = "Account_Logout".GetLocalized();
			});
			_lastNotifiedAccountId = null;
			RefreshSavedAccountsList();
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
			Exception ex3 = ex2;
			RunOnUIThread(delegate
			{
				StatusMessage = string.Format("Account_LogoutFailed_Format".GetLocalized(), ex3.Message);
			});
		}
	}

	private async Task SwitchToAccountAsync(AccountInfo? targetAccount)
	{
		if (targetAccount == null)
		{
			return;
		}
		RunOnUIThread(delegate
		{
			IsBoundRoleLoading = true;
			GameRolesInfo = null;
			UserFullInfo = null;
		});
		await _accountManager.SwitchAccountAsync(targetAccount.AccountId);
		WeakReferenceMessenger.Default.Send(new AccountChangedMessage());
		await LoadActiveAccountAsync(targetAccount.AccountId);
		if (!(_accountManager.ActiveAccountId != targetAccount.AccountId) && !(_lastNotifiedAccountId == targetAccount.AccountId) && (!(UserFullInfo?.data == null) || !(GameRolesInfo?.data == null)))
		{
			_lastNotifiedAccountId = targetAccount.AccountId;
			RefreshSavedAccountsList();
			RunOnUIThread(delegate
			{
				StatusMessage = "Account_SwitchSuccess".GetLocalized();
			});
			_notificationService.Show("Account_SwitchSuccess".GetLocalized(), string.Format("Account_LoggedInTo_Format".GetLocalized(), targetAccount.Nickname), NotificationType.Success, 3000);
		}
	}

	private async Task AddNewAccountAsync()
	{
		try
		{
			(Dictionary<string, string>, string) obj = await new LoginQrWindow().ShowAndWaitAsync();
			Dictionary<string, string> item = obj.Item1;
			string item2 = obj.Item2;
			AccountEntry entry = await _accountManager.AddAccountAsync(item, item2, "Account_AddAccount".GetLocalized());
			await _accountManager.SwitchAccountAsync(entry.Id);
			await LoadActiveAccountAsync(entry.Id);
			RefreshSavedAccountsList();
		}
		catch (TaskCanceledException)
		{
		}
		catch (Exception ex2)
		{
			Exception ex3 = ex2;
			RunOnUIThread(delegate
			{
				StatusMessage = string.Format("Account_AddAccountFailed_Format".GetLocalized(), ex3.Message);
			});
		}
	}

	[RelayCommand]
	private void NavigateToGacha()
	{
		_navigationService.NavigateTo(typeof(GachaViewModel).FullName);
	}

	private async Task LockAccountAsync()
	{
		await OpenSecurityWindowInternalAsync("https://user.mihoyo.com/login-platform/index.html?app_id=dw9y09jqjpxc&theme=passport&token_type=4&game_biz=plat_cn&steps_bar=1&uc_type=3&redirect_url=https%253A%252F%252Fuser.mihoyo.com%252Fpassport%252Findex.html%253Flegacy_env%253Dproduction%2523%252Fhome%252Fsecurity&st=https%253A%252F%252Fuser.mihoyo.com%252Fpassport%252Findex.html%253Flegacy_env%253Dproduction%2523%252Fhome%252Fsecurity&succ_back_type=redirect&fail_back_type=reLogin&ux_mode=redirect#/account/lock", "Account_OpeningFreezePage".GetLocalized());
	}

	private async Task CopyCookieAsync()
	{
		try
		{
			string activeAccountId = _accountManager.ActiveAccountId;
			if (activeAccountId == null)
			{
				RunOnUIThread(delegate
				{
					StatusMessage = "Account_NoLoginInfo".GetLocalized();
					WeakReferenceMessenger.Default.Send(new NotificationMessage("Common_CopyFailed".GetLocalized(), "Account_NoLoginInfo".GetLocalized(), NotificationType.Error));
				});
				return;
			}
			Dictionary<string, string> dictionary = await _accountManager.LoadCookiesAsync(activeAccountId);
			if (dictionary == null || dictionary.Count == 0)
			{
				RunOnUIThread(delegate
				{
					StatusMessage = "Account_NoValidCookie".GetLocalized();
					WeakReferenceMessenger.Default.Send(new NotificationMessage("Common_CopyFailed".GetLocalized(), "Account_NoValidCookie".GetLocalized(), NotificationType.Error));
				});
				return;
			}
			string cookieString = string.Join("; ", dictionary.Select((KeyValuePair<string, string> kv) => kv.Key + "=" + kv.Value));
			RunOnUIThread(delegate
			{
				DataPackage dataPackage = new DataPackage();
				dataPackage.SetText(cookieString);
				Clipboard.SetContent(dataPackage);
				StatusMessage = "Account_CookieCopied".GetLocalized();
				WeakReferenceMessenger.Default.Send(new NotificationMessage("Common_CopySuccess".GetLocalized(), "Account_CookieCopySuccessDetail".GetLocalized(), NotificationType.Success));
			});
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
			Exception ex3 = ex2;
			RunOnUIThread(delegate
			{
				StatusMessage = string.Format("Common_CopyFailed_Format".GetLocalized(), ex3.Message);
				WeakReferenceMessenger.Default.Send(new NotificationMessage("Common_CopyFailed".GetLocalized(), ex3.Message, NotificationType.Error));
			});
		}
	}

	private async Task RefreshCookieAsync()
	{
		_ = 2;
		try
		{
			AccountEntry activeAccountEntry = _accountManager.GetActiveAccountEntry();
			string activeId = activeAccountEntry?.Id;
			if (activeId == null)
			{
				RunOnUIThread(delegate
				{
					StatusMessage = "Account_NoLoginInfo".GetLocalized();
					WeakReferenceMessenger.Default.Send(new NotificationMessage("Home_RefreshFailed".GetLocalized(), "Home_NoActiveAccount".GetLocalized(), NotificationType.Error));
				});
				return;
			}
			FufuLauncher.Models.MiHoYo.Identity.ServerType serverType = ServerTypeExtensions.ParseServerType(activeAccountEntry.ServerType);
			Dictionary<string, string> cookies = await _accountManager.LoadCookiesAsync(activeId);
			if (cookies == null || cookies.Count == 0)
			{
				RunOnUIThread(delegate
				{
					StatusMessage = "Account_NoValidCookie".GetLocalized();
					WeakReferenceMessenger.Default.Send(new NotificationMessage("Home_RefreshFailed".GetLocalized(), "Home_CannotLoadCredentials".GetLocalized(), NotificationType.Error));
				});
				return;
			}
			RunOnUIThread(delegate
			{
				StatusMessage = "Account_RefreshingCookie".GetLocalized();
			});
			using TokenRefreshService tokenService = new TokenRefreshService();
			Dictionary<string, string> dictionary = await tokenService.RefreshCookieAsync(cookies, serverType, isManual: true);
			if (dictionary == null || dictionary.Count == 0)
			{
				RunOnUIThread(delegate
				{
					StatusMessage = "Account_CookieRefreshFailed".GetLocalized();
				});
				return;
			}
			bool saved = await _accountManager.UpdateCookiesAsync(activeId, cookies, dictionary);
			RunOnUIThread(delegate
			{
				StatusMessage = (saved ? "Account_CookieRefreshSuccess" : "Account_CookieRefreshFailed").GetLocalized();
			});
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
			Exception ex3 = ex2;
			RunOnUIThread(delegate
			{
				StatusMessage = string.Format("Account_CookieRefreshFailed_Format".GetLocalized(), ex3.Message);
				WeakReferenceMessenger.Default.Send(new NotificationMessage("Home_RefreshFailed".GetLocalized(), ex3.Message, NotificationType.Error));
			});
		}
	}

	private async Task OpenSecurityCenterAsync()
	{
		await OpenSecurityWindowInternalAsync("https://user.mihoyo.com/passport/index.html?legacy_env=production#/home/security", "Account_OpeningSecurityCenter".GetLocalized());
	}

	private async Task OpenSecurityWindowInternalAsync(string url, string loadingMsg)
	{
		try
		{
			RunOnUIThread(delegate
			{
				StatusMessage = loadingMsg;
			});
			string activeAccountId = _accountManager.ActiveAccountId;
			if (activeAccountId == null)
			{
				return;
			}
			Dictionary<string, string> dictionary = await _accountManager.LoadCookiesAsync(activeAccountId);
			if (dictionary != null && dictionary.Count != 0)
			{
				string cookieString = string.Join("; ", dictionary.Select((KeyValuePair<string, string> kv) => kv.Key + "=" + kv.Value));
				RunOnUIThread(delegate
				{
					new SecurityWebWindow(cookieString, url).Activate();
					StatusMessage = "Common_Opened".GetLocalized();
				});
			}
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
			Exception ex3 = ex2;
			RunOnUIThread(delegate
			{
				StatusMessage = string.Format("Common_OperationFailed_Format".GetLocalized(), ex3.Message);
			});
		}
	}

	private async Task LoadActiveAccountAsync(string accountId)
	{
		Dictionary<string, string> obj = await _accountManager.LoadCookiesAsync(accountId);
		AccountEntry activeAccountEntry = _accountManager.GetActiveAccountEntry();
		if (obj == null || activeAccountEntry == null)
		{
			RunOnUIThread(delegate
			{
				CurrentAccount = null;
			});
			return;
		}
		AccountInfo info = new AccountInfo
		{
			AccountId = activeAccountEntry.Id,
			Nickname = (activeAccountEntry.Nickname ?? "Common_Unnamed".GetLocalized()),
			Stuid = activeAccountEntry.Stuid,
			AvatarUrl = (activeAccountEntry.AvatarUrl ?? "ms-appx:///Assets/DefaultAvatar.png"),
			AvatarPendantUrl = (IsAvatarPendantEnabled ? (activeAccountEntry.AvatarPendantUrl ?? "") : ""),
			GameUid = (activeAccountEntry.GameUid ?? ""),
			Server = activeAccountEntry.ServerType
		};
		RunOnUIThread(delegate
		{
			CurrentAccount = info;
			TryApplyCachedBoundRoles(accountId);
		});
		await LoadUserInfoAsync();
	}

	private void RefreshSavedAccountsList()
	{
		RunOnUIThread(delegate
		{
			SavedAccounts.Clear();
			string activeAccountId = _accountManager.ActiveAccountId;
			foreach (AccountEntry allAccount in _accountManager.GetAllAccounts())
			{
				if (!(allAccount.Id == activeAccountId))
				{
					SavedAccounts.Add(new AccountInfo
					{
						AccountId = allAccount.Id,
						Nickname = (allAccount.Nickname ?? "Common_Unnamed".GetLocalized()),
						Stuid = allAccount.Stuid,
						AvatarUrl = (allAccount.AvatarUrl ?? "ms-appx:///Assets/DefaultAvatar.png"),
						AvatarPendantUrl = (IsAvatarPendantEnabled ? (allAccount.AvatarPendantUrl ?? "") : ""),
						GameUid = (allAccount.GameUid ?? "")
					});
				}
			}
			OnPropertyChanged("HasSavedAccounts");
		});
	}

	private async Task LoadAccountInfo()
	{
		try
		{
			string activeAccountId = _accountManager.ActiveAccountId;
			if (activeAccountId == null)
			{
				IsBoundRoleLoading = false;
				RunOnUIThread(delegate
				{
					CurrentAccount = null;
					StatusMessage = "Account_NoLoginInfo".GetLocalized();
					LoginButtonText = "Account_Login".GetLocalized();
				});
				return;
			}
			IsBoundRoleLoading = true;
			Dictionary<string, string> obj = await _accountManager.LoadCookiesAsync(activeAccountId);
			AccountEntry entry = _accountManager.GetActiveAccountEntry();
			if (obj == null || entry == null)
			{
				IsBoundRoleLoading = false;
				RunOnUIThread(delegate
				{
					CurrentAccount = null;
					StatusMessage = "Account_DataReadFailed".GetLocalized();
					LoginButtonText = "Account_Login".GetLocalized();
				});
				return;
			}
			RunOnUIThread(delegate
			{
				CurrentAccount = new AccountInfo
				{
					AccountId = entry.Id,
					Nickname = (entry.Nickname ?? "Common_Unnamed".GetLocalized()),
					Stuid = entry.Stuid,
					AvatarUrl = (entry.AvatarUrl ?? "ms-appx:///Assets/DefaultAvatar.png"),
					AvatarPendantUrl = (IsAvatarPendantEnabled ? (entry.AvatarPendantUrl ?? "") : ""),
					GameUid = (entry.GameUid ?? entry.Stuid),
					Server = entry.ServerType,
					HasBoundRole = false
				};
				TryApplyCachedBoundRoles(entry.Id);
				LoginButtonText = "Account_ReLogin".GetLocalized();
				StatusMessage = "Account_LoggedIn".GetLocalized();
			});
			RefreshSavedAccountsList();
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
			Exception ex3 = ex2;
			RunOnUIThread(delegate
			{
				IsBoundRoleLoading = false;
				StatusMessage = string.Format("Account_LoadAccountFailed_Format".GetLocalized(), ex3.Message);
				CurrentAccount = null;
				LoginButtonText = "Account_Login".GetLocalized();
			});
		}
	}

	public async Task RefreshDataAsync()
	{
		if (!_avatarPendantSettingLoaded)
		{
			IsAvatarPendantEnabled = bool.TryParse((await _localSettingsService.ReadSettingAsync("IsAvatarPendantEnabled"))?.ToString(), out var result) && result;
			_avatarPendantSettingLoaded = true;
		}
		await LoadAccountInfo();
		RefreshSavedAccountsList();
	}

	public async Task<bool> LoadUserInfoAsync()
	{
		int myVersion = Interlocked.Increment(ref _loadVersion);
		try
		{
			IsLoadingUserInfo = true;
			IsBoundRoleLoading = true;
			RunOnUIThread(delegate
			{
				StatusMessage = "Account_LoadingUserInfo".GetLocalized();
			});
			string activeId = _accountManager.ActiveAccountId;
			if (activeId == null)
			{
				RunOnUIThread(delegate
				{
					StatusMessage = "Account_PleaseLogin".GetLocalized();
				});
				return false;
			}
			Dictionary<string, string> dictionary = await _accountManager.LoadCookiesAsync(activeId);
			AccountEntry entry = _accountManager.GetActiveAccountEntry();
			if (dictionary == null || entry == null || entry.Id != activeId)
			{
				RunOnUIThread(delegate
				{
					StatusMessage = "Account_PleaseLogin".GetLocalized();
				});
				return false;
			}
			RunOnUIThread(delegate
			{
				UserFullInfo = null;
				if (!TryApplyCachedBoundRoles(activeId))
				{
					GameRolesInfo = null;
				}
			});
			string cookie = string.Join("; ", dictionary.Select((KeyValuePair<string, string> kv) => kv.Key + "=" + kv.Value));
			Task<GameRolesResponse> rolesTask = _userInfoService.GetUserGameRolesAsync(cookie, entry.ServerType);
			Task<UserFullInfoResponse> userInfoTask = _userInfoService.GetUserFullInfoAsync(cookie, entry.ServerType);
			await Task.WhenAll(rolesTask, userInfoTask);
			GameRolesResponse newRolesInfo = await rolesTask;
			UserFullInfoResponse newUserFullInfo = await userInfoTask;
			if (myVersion != _loadVersion || _isDisposed || _accountManager.ActiveAccountId != activeId)
			{
				return false;
			}
			GameRolesInfo = newRolesInfo;
			UserFullInfo = newUserFullInfo;
			UserInfo userInfo = UserFullInfo?.data?.user_info;
			GameRolesResponse? gameRolesInfo = GameRolesInfo;
			bool hasBoundRole = (object)gameRolesInfo != null && gameRolesInfo.data?.list?.Count > 0;
			if (newRolesInfo.retcode == 0 && newRolesInfo.data?.list != null)
			{
				await App.GetService<GameRoleService>().UpdateBindingsAsync(entry.Id, newRolesInfo.data.list);
			}
			if (_isDisposed || myVersion != _loadVersion || _accountManager.ActiveAccountId != entry.Id)
			{
				return false;
			}
			GameRoleInfo gameRoleInfo = GameRoleSelection.Current(entry);
			string nickname = userInfo?.nickname ?? gameRoleInfo?.nickname ?? string.Format("Account_User_Format".GetLocalized(), entry.Stuid);
			string avatarUrl = userInfo?.avatar_url ?? entry.AvatarUrl ?? "ms-appx:///Assets/DefaultAvatar.png";
			string gameUid = gameRoleInfo?.game_uid ?? "";
			bool flag = entry.Id.StartsWith("os_");
			string pendantUrl = (flag ? null : ((userInfo != null && newUserFullInfo.retcode == 0) ? AccountAvatarPendant.NormalizeUrl(userInfo.pendant) : entry.AvatarPendantUrl));
			string server = gameRoleInfo?.region_name ?? (flag ? "Account_Server_Global".GetLocalized() : "Account_Server_CN".GetLocalized());
			string level = gameRoleInfo?.level.ToString() ?? "";
			string sign = (string.IsNullOrEmpty(userInfo?.introduce) ? "Account_DefaultSignature".GetLocalized() : userInfo.introduce);
			string ipRegion = userInfo?.ip_region ?? "Common_Unknown".GetLocalized();
			int gender = userInfo?.gender ?? 0;
			await _accountManager.UpdateAccountMetaAsync(entry.Id, nickname, avatarUrl, "", pendantUrl);
			AccountAvatarPendantCache.RefreshAsync(pendantUrl);
			if (_isDisposed || myVersion != _loadVersion || _accountManager.ActiveAccountId != entry.Id)
			{
				return false;
			}
			RunOnUIThread(delegate
			{
				if (CurrentAccount == null)
				{
					CurrentAccount = new AccountInfo
					{
						AccountId = entry.Id,
						Stuid = entry.Stuid
					};
				}
				CurrentAccount.Nickname = nickname;
				CurrentAccount.AvatarUrl = avatarUrl;
				CurrentAccount.AvatarPendantUrl = (IsAvatarPendantEnabled ? (pendantUrl ?? "") : "");
				CurrentAccount.GameUid = gameUid;
				CurrentAccount.Server = server;
				CurrentAccount.Level = level;
				CurrentAccount.Sign = sign;
				CurrentAccount.IpRegion = ipRegion;
				CurrentAccount.Gender = gender;
				CurrentAccount.HasBoundRole = hasBoundRole;
				StatusMessage = (hasBoundRole ? "Account_LoggedIn".GetLocalized() : "Account_LoggedInNoRole".GetLocalized());
			});
			WeakReferenceMessenger.Default.Send(new AccountAvatarChangedMessage());
			return true;
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
			Exception ex3 = ex2;
			RunOnUIThread(delegate
			{
				StatusMessage = string.Format("Common_LoadFailed_Format".GetLocalized(), ex3.Message);
				string activeAccountId = _accountManager.ActiveAccountId;
				if (activeAccountId == null || !TryApplyCachedBoundRoles(activeAccountId))
				{
					GameRolesInfo = null;
				}
				UserFullInfo = null;
			});
			return false;
		}
		finally
		{
			IsLoadingUserInfo = false;
			IsBoundRoleLoading = false;
		}
	}

	private bool TryApplyCachedBoundRoles(string accountId)
	{
		List<GameRoleInfo> sessionGameRoles = _accountManager.GetSessionGameRoles(accountId);
		if (sessionGameRoles == null || sessionGameRoles.Count <= 0)
		{
			return false;
		}
		GameRolesInfo = new GameRolesResponse(0, string.Empty, new GameRolesData(sessionGameRoles.ToList()));
		if (CurrentAccount != null)
		{
			CurrentAccount.HasBoundRole = true;
		}
		return true;
	}

	private void NotifyBoundRoleState()
	{
		OnPropertyChanged("HasBoundRoles");
		OnPropertyChanged("ShowBoundRoleLoadingHint");
		OnPropertyChanged("ShowBoundRoleEmptyState");
	}

	private async Task OpenGenshinDataAsync()
	{
		try
		{
			RunOnUIThread(delegate
			{
				StatusMessage = "Account_OpeningGenshinData".GetLocalized();
				App.GetService<GenshinDataWindow>().Activate();
				StatusMessage = "Common_Opened".GetLocalized();
			});
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
			Exception ex3 = ex2;
			RunOnUIThread(delegate
			{
				StatusMessage = string.Format("Common_OpenFailed_Format".GetLocalized(), ex3.Message);
			});
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnGameRolesInfoChanged(GameRolesResponse? value)
	{
		OnPropertyChanged("BoundRoles");
		NotifyBoundRoleState();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnUserFullInfoChanged(UserFullInfoResponse? value)
	{
		OnPropertyChanged("HasCommunityData");
		OnPropertyChanged("CommunityLikeCount");
		OnPropertyChanged("CommunityPostCount");
		OnPropertyChanged("CommunityReplyCount");
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsBoundRoleLoadingChanged(bool value)
	{
		NotifyBoundRoleState();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsAvatarPendantEnabledChanged(bool value)
	{
		if (!_avatarPendantSettingLoaded)
		{
			return;
		}
		_localSettingsService.SaveSettingAsync("IsAvatarPendantEnabled", value);
		AccountInfo currentAccount = CurrentAccount;
		if (currentAccount != null)
		{
			AccountEntry activeAccountEntry = _accountManager.GetActiveAccountEntry();
			if (activeAccountEntry?.Id == currentAccount.AccountId)
			{
				currentAccount.AvatarPendantUrl = (value ? (activeAccountEntry.AvatarPendantUrl ?? "") : "");
			}
		}
		RefreshSavedAccountsList();
		WeakReferenceMessenger.Default.Send(new AccountAvatarChangedMessage(value));
	}
}
