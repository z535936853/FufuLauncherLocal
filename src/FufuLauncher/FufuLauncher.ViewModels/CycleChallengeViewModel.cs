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
using FufuLauncher.Models.CycleChallenge;
using FufuLauncher.Services;
using FufuLauncher.Services.CycleChallenge;
using Microsoft.UI.Dispatching;
using WinRT;
using WinRT.FufuLauncherVtableClasses;

namespace FufuLauncher.ViewModels;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Data.INotifyPropertyChanged")]
[WinRTExposedType(typeof(FufuLauncher_Models_FufuCloudUigfUidItemWinRTTypeDetails))]
public sealed class CycleChallengeViewModel : ObservableObject
{
	private readonly record struct SelectedRoleResult(SelectedGameRole Role);

	private readonly AccountManager _accountManager;

	private readonly GameRoleService _gameRoleService;

	private readonly CycleChallengeService _service;

	private readonly DispatcherQueue? _dispatcherQueue = DispatcherQueue.GetForCurrentThread();

	private CancellationTokenSource? _cts;

	private int _loadVersion;

	private bool _suppressPeriodReload;

	private bool _isCloudListenerAttached;

	private DateTimeOffset? _lastFetchedAt;

	private static readonly TimeSpan CacheTtl = TimeSpan.FromMinutes(30.0);

	[ObservableProperty]
	private ChallengeMode _currentMode;

	[ObservableProperty]
	private CycleChallengePeriodOption? _selectedPeriod;

	[ObservableProperty]
	private string? _payload;

	[ObservableProperty]
	private string _accountText = string.Empty;

	[ObservableProperty]
	private bool _isLoading;

	[ObservableProperty]
	private bool _hasError;

	[ObservableProperty]
	private string? _errorMessage;

	[ObservableProperty]
	private bool _isOffline;

	[ObservableProperty]
	private string? _statusText;

	[ObservableProperty]
	private bool _hasData;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? refreshCommand;

	public GameRoleScope RoleSelection { get; } = new GameRoleScope();

	public ObservableCollection<CycleChallengePeriodOption> Periods { get; } = new ObservableCollection<CycleChallengePeriodOption>();

	public bool HasBanner
	{
		get
		{
			if (!HasError)
			{
				return IsOffline;
			}
			return true;
		}
	}

	public string? CurrentRegion { get; private set; }

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public ChallengeMode CurrentMode
	{
		get
		{
			return _currentMode;
		}
		set
		{
			if (!EqualityComparer<ChallengeMode>.Default.Equals(_currentMode, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CurrentMode);
				_currentMode = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CurrentMode);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public CycleChallengePeriodOption? SelectedPeriod
	{
		get
		{
			return _selectedPeriod;
		}
		set
		{
			if (!EqualityComparer<CycleChallengePeriodOption>.Default.Equals(_selectedPeriod, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SelectedPeriod);
				_selectedPeriod = value;
				OnSelectedPeriodChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SelectedPeriod);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string? Payload
	{
		get
		{
			return _payload;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_payload, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Payload);
				_payload = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Payload);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string AccountText
	{
		get
		{
			return _accountText;
		}
		[MemberNotNull("_accountText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_accountText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AccountText);
				_accountText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AccountText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsLoading
	{
		get
		{
			return _isLoading;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isLoading, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsLoading);
				_isLoading = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsLoading);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool HasError
	{
		get
		{
			return _hasError;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_hasError, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HasError);
				_hasError = value;
				OnHasErrorChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HasError);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string? ErrorMessage
	{
		get
		{
			return _errorMessage;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_errorMessage, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ErrorMessage);
				_errorMessage = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ErrorMessage);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsOffline
	{
		get
		{
			return _isOffline;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isOffline, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsOffline);
				_isOffline = value;
				OnIsOfflineChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsOffline);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string? StatusText
	{
		get
		{
			return _statusText;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_statusText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.StatusText);
				_statusText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.StatusText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool HasData
	{
		get
		{
			return _hasData;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_hasData, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HasData);
				_hasData = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HasData);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand RefreshCommand => refreshCommand ?? (refreshCommand = new AsyncRelayCommand(RefreshAsync));

	public CycleChallengeViewModel(AccountManager accountManager, GameRoleService gameRoleService, CycleChallengeService service)
	{
		_accountManager = accountManager;
		_gameRoleService = gameRoleService;
		_service = service;
		WeakReferenceMessenger.Default.Register(this, delegate(CycleChallengeViewModel recipient, AccountChangedMessage _)
		{
			recipient.OnContextChanged();
		});
		WeakReferenceMessenger.Default.Register(this, delegate(CycleChallengeViewModel recipient, GameRoleChangedMessage _)
		{
			recipient.OnContextChanged();
		});
		WeakReferenceMessenger.Default.Register(this, delegate(CycleChallengeViewModel recipient, FeatureGameRoleChangedMessage message)
		{
			if (message.Scope == recipient.RoleSelection)
			{
				recipient.Payload = null;
				recipient.HasData = false;
				recipient.RefreshHeader();
				recipient.ReloadAfterRoleChangeAsync();
			}
		});
	}

	public async Task InitializeAsync()
	{
		RefreshHeader();
		Task.Run(async delegate
		{
			try
			{
				await RemoteImageCache.CleanupAsync().ConfigureAwait(continueOnCapturedContext: false);
			}
			catch
			{
			}
		});
		await ReloadAsync(forceRefresh: false);
		if (ShouldRefresh())
		{
			await ReloadAsync(forceRefresh: true);
		}
	}

	private bool ShouldRefresh()
	{
		if (HasData)
		{
			DateTimeOffset? lastFetchedAt = _lastFetchedAt;
			if (lastFetchedAt.HasValue)
			{
				DateTimeOffset valueOrDefault = lastFetchedAt.GetValueOrDefault();
				return DateTimeOffset.UtcNow - valueOrDefault > CacheTtl;
			}
			return false;
		}
		return true;
	}

	private async Task ReloadAfterRoleChangeAsync()
	{
		await ReloadAsync(forceRefresh: false);
		if (ShouldRefresh())
		{
			await ReloadAsync(forceRefresh: true);
		}
	}

	[RelayCommand]
	private async Task RefreshAsync()
	{
		await ReloadAsync(forceRefresh: true);
	}

	public async Task SetModeAsync(ChallengeMode mode)
	{
		if (CurrentMode != mode)
		{
			CurrentMode = mode;
			Periods.Clear();
			SelectedPeriod = null;
			Payload = null;
			HasData = false;
			await ReloadAsync(forceRefresh: false);
			if (CurrentMode == mode && ShouldRefresh())
			{
				await ReloadAsync(forceRefresh: true);
			}
		}
	}

	public void OnContextChanged()
	{
		_cts?.Cancel();
		RoleSelection.Reset();
		RefreshHeader();
		Periods.Clear();
		SelectedPeriod = null;
		Payload = null;
		HasData = false;
		ReloadAsync(forceRefresh: false);
	}

	private async Task ReloadAsync(bool forceRefresh)
	{
		_cts?.Cancel();
		CancellationTokenSource cts = (_cts = new CancellationTokenSource());
		int version = ++_loadVersion;
		IsLoading = true;
		HasError = false;
		ErrorMessage = null;
		IsOffline = false;
		StatusText = null;
		try
		{
			SelectedGameRole selectedGameRole;
			try
			{
				selectedGameRole = await _gameRoleService.GetCurrentAsync(RoleSelection).ConfigureAwait(continueOnCapturedContext: true);
				if ((object)selectedGameRole == null)
				{
					SetNoAccountState();
					return;
				}
				CurrentRegion = selectedGameRole.Role.region;
			}
			catch (Exception ex)
			{
				SetError(ChallengeErrorKind.LoginExpired, ex.Message);
				return;
			}
			ChallengeLoadResult challengeLoadResult = ((!forceRefresh) ? _service.LoadFromCache(CurrentMode, selectedGameRole, null) : (await _service.RefreshAsync(CurrentMode, selectedGameRole, cts.Token).ConfigureAwait(continueOnCapturedContext: true)));
			ChallengeLoadResult result = challengeLoadResult;
			if (version == _loadVersion)
			{
				ApplyResult(result);
			}
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception ex3)
		{
			if (version == _loadVersion)
			{
				SetError(ChallengeErrorKind.NetworkError, ex3.Message);
			}
		}
		finally
		{
			if (version == _loadVersion)
			{
				IsLoading = false;
			}
		}
	}

	private async Task LoadPeriodAsync(string scheduleId)
	{
		ChallengeMode mode = CurrentMode;
		try
		{
			SelectedGameRole selectedGameRole = await _gameRoleService.GetCurrentAsync(RoleSelection).ConfigureAwait(continueOnCapturedContext: true);
			if ((object)selectedGameRole != null && CurrentMode == mode && !(SelectedPeriod?.ScheduleId != scheduleId))
			{
				CurrentRegion = selectedGameRole.Role.region;
				ChallengeLoadResult challengeLoadResult = _service.LoadFromCache(CurrentMode, selectedGameRole, scheduleId);
				if (challengeLoadResult.Success && CurrentMode == mode && SelectedPeriod?.ScheduleId == scheduleId)
				{
					Payload = challengeLoadResult.Payload;
					HasData = !string.IsNullOrEmpty(challengeLoadResult.Payload);
					IsOffline = false;
					HasError = false;
					_lastFetchedAt = challengeLoadResult.FetchedAt;
					StatusText = "CycleChallenge_DataStatusCached".GetLocalized();
				}
			}
		}
		catch
		{
		}
	}

	private void ApplyResult(ChallengeLoadResult result)
	{
		HasData = result.Success && !string.IsNullOrEmpty(result.Payload);
		Payload = result.Payload;
		Periods.Clear();
		TimeSpan displayOffset = CycleChallengeTime.GetDisplayOffset(CurrentRegion);
		foreach (ChallengePeriod period in result.Periods)
		{
			Periods.Add(new CycleChallengePeriodOption(period, displayOffset));
		}
		CycleChallengePeriodOption cycleChallengePeriodOption = Periods.FirstOrDefault((CycleChallengePeriodOption x) => x.ScheduleId == result.ActiveScheduleId) ?? Periods.FirstOrDefault();
		if (cycleChallengePeriodOption != null && cycleChallengePeriodOption != SelectedPeriod)
		{
			_suppressPeriodReload = true;
			try
			{
				SelectedPeriod = cycleChallengePeriodOption;
			}
			finally
			{
				_suppressPeriodReload = false;
			}
		}
		if (!result.Success)
		{
			SetError(result.Kind, result.Message);
			return;
		}
		_lastFetchedAt = result.FetchedAt;
		IsOffline = result.IsFromCache && result.Kind != ChallengeErrorKind.Success;
		HasError = IsOffline;
		ErrorMessage = (HasError ? result.Message : null);
		StatusText = (result.IsFromCache ? "CycleChallenge_DataStatusCached".GetLocalized() : "CycleChallenge_DataStatusFresh".GetLocalized());
		if (!HasData)
		{
			StatusText = "CycleChallenge_NotParticipated".GetLocalized();
		}
	}

	private void SetError(ChallengeErrorKind kind, string? message)
	{
		HasData = false;
		Payload = null;
		HasError = true;
		ErrorMessage = kind switch
		{
			ChallengeErrorKind.LoginExpired => "CycleChallenge_LoginExpired".GetLocalized(), 
			ChallengeErrorKind.RiskControlRequired => "CycleChallenge_RiskControl".GetLocalized(), 
			ChallengeErrorKind.RateLimited => "CycleChallenge_RateLimited".GetLocalized(), 
			ChallengeErrorKind.Unsupported => "CycleChallenge_Unsupported".GetLocalized(), 
			ChallengeErrorKind.NotParticipated => "CycleChallenge_NotParticipated".GetLocalized(), 
			_ => message ?? "CycleChallenge_LoadFailed".GetLocalized(), 
		};
	}

	private void SetNoAccountState()
	{
		HasData = false;
		Payload = null;
		HasError = true;
		ErrorMessage = "CycleChallenge_NoAccount".GetLocalized();
		StatusText = null;
	}

	public string? GetCurrentRoleUid()
	{
		AccountEntry activeAccountEntry = _accountManager.GetActiveAccountEntry();
		if (activeAccountEntry != null)
		{
			return RoleSelection.Current(activeAccountEntry)?.game_uid;
		}
		return null;
	}

	public void AttachCloudSyncListener()
	{
		if (!_isCloudListenerAttached)
		{
			_service.ChallengesChanged += OnChallengesChanged;
			_isCloudListenerAttached = true;
		}
	}

	public void DetachCloudSyncListener()
	{
		if (_isCloudListenerAttached)
		{
			_service.ChallengesChanged -= OnChallengesChanged;
			_isCloudListenerAttached = false;
		}
	}

	public Task ReloadAfterCloudSyncAsync()
	{
		RefreshHeader();
		return ReloadAsync(forceRefresh: false);
	}

	private void OnChallengesChanged(object? sender, EventArgs e)
	{
		if ((object)_dispatcherQueue == null || _dispatcherQueue.HasThreadAccess)
		{
			ReloadAfterCloudSyncAsync();
			return;
		}
		_dispatcherQueue.TryEnqueue(delegate
		{
			ReloadAfterCloudSyncAsync();
		});
	}

	private void RefreshHeader()
	{
		AccountEntry activeAccountEntry = _accountManager.GetActiveAccountEntry();
		if (activeAccountEntry == null)
		{
			AccountText = "CycleChallenge_NoAccount".GetLocalized();
			return;
		}
		GameRoleInfo gameRoleInfo = RoleSelection.Current(activeAccountEntry);
		AccountText = (((object)gameRoleInfo == null) ? (activeAccountEntry.Nickname ?? "") : $"{activeAccountEntry.Nickname}  ·  {gameRoleInfo.game_uid}  {gameRoleInfo.region_name}");
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnSelectedPeriodChanged(CycleChallengePeriodOption? value)
	{
		if (value != null && !_suppressPeriodReload)
		{
			LoadPeriodAsync(value.ScheduleId);
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnHasErrorChanged(bool value)
	{
		OnPropertyChanged("HasBanner");
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsOfflineChanged(bool value)
	{
		OnPropertyChanged("HasBanner");
	}
}
