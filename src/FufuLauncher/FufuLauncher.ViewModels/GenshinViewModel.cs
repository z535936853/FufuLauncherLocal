using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using FufuLauncher.Messages;
using FufuLauncher.Models;
using FufuLauncher.Models.Genshin;
using FufuLauncher.Services;
using Microsoft.UI.Dispatching;

namespace FufuLauncher.ViewModels;

public class GenshinViewModel : INotifyPropertyChanged, IDisposable
{
	private readonly IGenshinService _genshinService;

	private readonly GameRoleService _roles;

	private int _loadVersion;

	private bool _disposed;

	private string _uid = string.Empty;

	private string _nickname = string.Empty;

	private TravelersDiarySummary? _travelersDiary;

	private bool _isLoading;

	private string _statusMessage = "GenshinData_WaitingForData".GetLocalized();

	public GameRoleScope RoleSelection { get; } = new GameRoleScope();

	public string Uid
	{
		get
		{
			return _uid;
		}
		set
		{
			_uid = value;
			OnPropertyChanged("Uid");
		}
	}

	public string Nickname
	{
		get
		{
			return _nickname;
		}
		set
		{
			_nickname = value;
			OnPropertyChanged("Nickname");
		}
	}

	public TravelersDiarySummary? TravelersDiary
	{
		get
		{
			return _travelersDiary;
		}
		set
		{
			_travelersDiary = value;
			OnPropertyChanged("TravelersDiary");
			OnPropertyChanged("FormattedDate");
			OnPropertyChanged("FormattedMonthPrimogems");
			OnPropertyChanged("FormattedMonthMora");
			OnPropertyChanged("IncomeSources");
		}
	}

	public string FormattedDate => _travelersDiary?.Data?.Date ?? "--";

	public string FormattedMonthPrimogems => _travelersDiary?.Data?.MonthData?.CurrentPrimogems.ToString("N0") ?? "0";

	public string FormattedMonthMora => _travelersDiary?.Data?.MonthData?.CurrentMora.ToString("N0") ?? "0";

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

	public List<IncomeSourceViewModel> IncomeSources
	{
		get
		{
			if (TravelersDiary?.Data?.MonthData?.GroupBy == null)
			{
				return new List<IncomeSourceViewModel>();
			}
			return (from s in TravelersDiary.Data.MonthData.GroupBy
				where s.Num > 0
				orderby s.Num descending
				select new IncomeSourceViewModel
				{
					Action = s.Action,
					Num = s.Num,
					Percent = s.Percent,
					Color = GetIncomeSourceColor(s.ActionId)
				}).ToList();
		}
	}

	public IAsyncRelayCommand LoadDataCommand { get; }

	public event PropertyChangedEventHandler? PropertyChanged;

	protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
	{
		this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	public GenshinViewModel(IGenshinService genshinService, GameRoleService roles)
	{
		_genshinService = genshinService;
		_roles = roles;
		LoadDataCommand = new AsyncRelayCommand(LoadDataAsync);
		DispatcherQueue dispatcher = DispatcherQueue.GetForCurrentThread();
		WeakReferenceMessenger.Default.Register<GameRoleChangedMessage>(this, delegate
		{
			if (!RoleSelection.HasOverride)
			{
				dispatcher.TryEnqueue(async delegate
				{
					await LoadDataAsync();
				});
			}
		});
		WeakReferenceMessenger.Default.Register(this, delegate(object r, FeatureGameRoleChangedMessage m)
		{
			if (m.Scope == RoleSelection)
			{
				dispatcher.TryEnqueue(async delegate
				{
					await LoadDataAsync();
				});
			}
		});
		WeakReferenceMessenger.Default.Register(this, delegate(object r, GameRolesUpdatedMessage m)
		{
			AccountEntry activeAccountEntry = App.GetService<AccountManager>().GetActiveAccountEntry();
			if (activeAccountEntry?.Id == m.AccountId && RoleSelection.Current(activeAccountEntry) == null)
			{
				dispatcher.TryEnqueue(async delegate
				{
					await LoadDataAsync();
				});
			}
		});
		WeakReferenceMessenger.Default.Register<AccountChangedMessage>(this, delegate
		{
			RoleSelection.Reset();
			dispatcher.TryEnqueue(async delegate
			{
				await LoadDataAsync();
			});
		});
	}

	public void Dispose()
	{
		_disposed = true;
		_loadVersion++;
		WeakReferenceMessenger.Default.UnregisterAll(this);
	}

	private async Task LoadDataAsync()
	{
		if (_disposed)
		{
			return;
		}
		int version = ++_loadVersion;
		TravelersDiary = null;
		GenshinViewModel genshinViewModel = this;
		string uid = (Nickname = "");
		genshinViewModel.Uid = uid;
		try
		{
			IsLoading = true;
			StatusMessage = "GenshinData_ConnectingMiyoushe".GetLocalized();
			SelectedGameRole selected = await _roles.GetCurrentAsync(RoleSelection);
			if (version != _loadVersion || _disposed)
			{
				return;
			}
			if (selected == null)
			{
				StatusMessage = "GenshinData_LoginRequired".GetLocalized();
				return;
			}
			string cookie = string.Join("; ", selected.Cookies.Select<KeyValuePair<string, string>, string>((KeyValuePair<string, string> kv) => kv.Key + "=" + kv.Value));
			GameRoleInfo role = selected.Role;
			Uid = role.game_uid;
			Nickname = role.nickname;
			StatusMessage = "GenshinData_AnalyzingDiary".GetLocalized();
			TravelersDiarySummary travelersDiarySummary = await _genshinService.GetTravelersDiarySummaryAsync(Uid, cookie, role.region, DateTime.Now.Month);
			if (version == _loadVersion && !_disposed && _roles.IsCurrent(selected, RoleSelection))
			{
				if (travelersDiarySummary.Retcode != 0)
				{
					throw new InvalidOperationException(string.Format("GenshinData_DiaryRequestFailed_Format".GetLocalized(), travelersDiarySummary.Retcode, travelersDiarySummary.Message));
				}
				if (travelersDiarySummary.Data.Uid.ToString() != role.game_uid || travelersDiarySummary.Data.Region != role.region)
				{
					throw new InvalidOperationException("GenshinData_DiaryRoleMismatch".GetLocalized());
				}
				TravelersDiary = travelersDiarySummary;
				StatusMessage = "";
			}
		}
		catch (Exception ex)
		{
			if (version == _loadVersion && !_disposed)
			{
				StatusMessage = string.Format("GenshinData_LoadFailed_Format".GetLocalized(), ex.Message);
			}
		}
		finally
		{
			if (version == _loadVersion && !_disposed)
			{
				IsLoading = false;
			}
		}
	}

	private string GetIncomeSourceColor(int actionId)
	{
		return actionId switch
		{
			1 => "#FF7675", 
			2 => "#FAB1A0", 
			3 => "#74B9FF", 
			4 => "#55EFC4", 
			5 => "#81ECEC", 
			6 => "#FFEAA7", 
			11 => "#A29BFE", 
			_ => "#B2BEC3", 
		};
	}
}
