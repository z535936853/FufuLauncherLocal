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
using FufuLauncher.Helpers;
using FufuLauncher.Models;
using FufuLauncher.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using Windows.UI;

namespace FufuLauncher.ViewModels;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Data.INotifyPropertyChanged")]
[WinRTExposedType(typeof(FufuLauncher_Models_FufuCloudUigfUidItemWinRTTypeDetails))]
public class ServiceStatusViewModel : ObservableObject
{
	private static readonly SolidColorBrush HealthyBrush = new SolidColorBrush(Color.FromArgb(byte.MaxValue, 46, 160, 67));

	private static readonly SolidColorBrush DegradedBrush = new SolidColorBrush(Color.FromArgb(byte.MaxValue, 210, 153, 34));

	private static readonly SolidColorBrush OutageBrush = new SolidColorBrush(Color.FromArgb(byte.MaxValue, 218, 54, 51));

	private readonly ServiceStatusService _service = new ServiceStatusService();

	private readonly HashSet<int> _seenMonitorIds = new HashSet<int>();

	private CancellationTokenSource? _loadCts;

	private int _nextPage = 1;

	private int _totalMonitors;

	private int _perPage = 30;

	private int _totalPages;

	private bool _hasLoaded;

	[ObservableProperty]
	private bool _isLoading;

	[ObservableProperty]
	private bool _isLoadingMore;

	[ObservableProperty]
	private bool _hasError;

	[ObservableProperty]
	private string _errorMessage = string.Empty;

	[ObservableProperty]
	private string _overallTitle = string.Empty;

	[ObservableProperty]
	private string _overallCaption = string.Empty;

	[ObservableProperty]
	private string _uptimeText = "--";

	[ObservableProperty]
	private string _operationalCountText = string.Empty;

	[ObservableProperty]
	private string _outageCountText = string.Empty;

	[ObservableProperty]
	private string _pausedCountText = string.Empty;

	[ObservableProperty]
	private Brush _overallBrush = HealthyBrush;

	[ObservableProperty]
	private bool _hasMore;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? refreshCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? loadMoreCommand;

	public ObservableCollection<ServiceStatusMonitor> Monitors { get; } = new ObservableCollection<ServiceStatusMonitor>();

	public bool IsBusy
	{
		get
		{
			if (!IsLoading)
			{
				return IsLoadingMore;
			}
			return true;
		}
	}

	public bool CanRefresh => !IsBusy;

	public bool CanLoadMore
	{
		get
		{
			if (HasMore)
			{
				return !IsBusy;
			}
			return false;
		}
	}

	public bool ShowLoading
	{
		get
		{
			if (IsLoading)
			{
				return Monitors.Count == 0;
			}
			return false;
		}
	}

	public bool ShowContent => !ShowLoading;

	public bool ShowSummary => Monitors.Count > 0;

	public bool ShowFooter => HasMore;

	public bool ShowEmpty
	{
		get
		{
			if (_hasLoaded && !IsLoading)
			{
				return Monitors.Count == 0;
			}
			return false;
		}
	}

	public Visibility ShowLoadingVisibility
	{
		get
		{
			if (!ShowLoading)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility ShowContentVisibility
	{
		get
		{
			if (!ShowContent)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility ShowSummaryVisibility
	{
		get
		{
			if (!ShowSummary)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility ShowFooterVisibility
	{
		get
		{
			if (!ShowFooter)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility ShowEmptyVisibility
	{
		get
		{
			if (!ShowEmpty)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility HasErrorVisibility
	{
		get
		{
			if (!HasError)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility RefreshIconVisibility
	{
		get
		{
			if (!IsLoading)
			{
				return Visibility.Visible;
			}
			return Visibility.Collapsed;
		}
	}

	public Visibility RefreshProgressVisibility
	{
		get
		{
			if (!IsLoading)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility LoadingMoreVisibility
	{
		get
		{
			if (!IsLoadingMore)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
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
				OnIsLoadingChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsLoading);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsLoadingMore
	{
		get
		{
			return _isLoadingMore;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isLoadingMore, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsLoadingMore);
				_isLoadingMore = value;
				OnIsLoadingMoreChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsLoadingMore);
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
	public string ErrorMessage
	{
		get
		{
			return _errorMessage;
		}
		[MemberNotNull("_errorMessage")]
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
	public string OverallTitle
	{
		get
		{
			return _overallTitle;
		}
		[MemberNotNull("_overallTitle")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_overallTitle, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.OverallTitle);
				_overallTitle = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.OverallTitle);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string OverallCaption
	{
		get
		{
			return _overallCaption;
		}
		[MemberNotNull("_overallCaption")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_overallCaption, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.OverallCaption);
				_overallCaption = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.OverallCaption);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string UptimeText
	{
		get
		{
			return _uptimeText;
		}
		[MemberNotNull("_uptimeText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_uptimeText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.UptimeText);
				_uptimeText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.UptimeText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string OperationalCountText
	{
		get
		{
			return _operationalCountText;
		}
		[MemberNotNull("_operationalCountText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_operationalCountText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.OperationalCountText);
				_operationalCountText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.OperationalCountText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string OutageCountText
	{
		get
		{
			return _outageCountText;
		}
		[MemberNotNull("_outageCountText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_outageCountText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.OutageCountText);
				_outageCountText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.OutageCountText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string PausedCountText
	{
		get
		{
			return _pausedCountText;
		}
		[MemberNotNull("_pausedCountText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_pausedCountText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.PausedCountText);
				_pausedCountText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.PausedCountText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public Brush OverallBrush
	{
		get
		{
			return _overallBrush;
		}
		[MemberNotNull("_overallBrush")]
		set
		{
			if (!EqualityComparer<Brush>.Default.Equals(_overallBrush, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.OverallBrush);
				_overallBrush = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.OverallBrush);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool HasMore
	{
		get
		{
			return _hasMore;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_hasMore, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HasMore);
				_hasMore = value;
				OnHasMoreChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HasMore);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand RefreshCommand => refreshCommand ?? (refreshCommand = new AsyncRelayCommand(RefreshAsync));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand LoadMoreCommand => loadMoreCommand ?? (loadMoreCommand = new AsyncRelayCommand(LoadMoreAsync));

	public ServiceStatusViewModel()
	{
		Monitors.CollectionChanged += delegate
		{
			OnPropertyChanged("ShowSummary");
			OnPropertyChanged("ShowLoading");
			OnPropertyChanged("ShowContent");
			OnPropertyChanged("ShowEmpty");
			OnPropertyChanged("ShowSummaryVisibility");
			OnPropertyChanged("ShowLoadingVisibility");
			OnPropertyChanged("ShowContentVisibility");
			OnPropertyChanged("ShowEmptyVisibility");
		};
	}

	[RelayCommand]
	private async Task RefreshAsync()
	{
		if (IsBusy)
		{
			return;
		}
		CancellationTokenSource cts = BeginLoad();
		IsLoading = true;
		HasError = false;
		ErrorMessage = string.Empty;
		_hasLoaded = false;
		OnPropertyChanged("ShowEmpty");
		OnPropertyChanged("ShowEmptyVisibility");
		try
		{
			ServiceStatusPage page = await _service.GetPageAsync(1, cts.Token);
			cts.Token.ThrowIfCancellationRequested();
			_seenMonitorIds.Clear();
			Monitors.Clear();
			_nextPage = 1;
			_totalMonitors = 0;
			_perPage = 30;
			_totalPages = 0;
			int added = MergePage(page);
			_nextPage = 2;
			ApplyPage(page, added);
			_hasLoaded = true;
			OnPropertyChanged("ShowEmpty");
			OnPropertyChanged("ShowEmptyVisibility");
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception)
		{
			if (!cts.IsCancellationRequested)
			{
				HasError = true;
				ErrorMessage = "ServiceStatus_ErrorHint".GetLocalized();
			}
		}
		finally
		{
			if (_loadCts == cts)
			{
				IsLoading = false;
				_loadCts = null;
			}
			cts.Dispose();
		}
	}

	[RelayCommand]
	private async Task LoadMoreAsync()
	{
		if (!HasMore || IsBusy)
		{
			return;
		}
		CancellationTokenSource cts = BeginLoad();
		int requestedPage = _nextPage;
		IsLoadingMore = true;
		HasError = false;
		ErrorMessage = string.Empty;
		try
		{
			ServiceStatusPage page = await _service.GetPageAsync(requestedPage, cts.Token);
			cts.Token.ThrowIfCancellationRequested();
			int added = MergePage(page);
			_nextPage = requestedPage + 1;
			ApplyPage(page, added);
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception)
		{
			if (!cts.IsCancellationRequested)
			{
				HasError = true;
				ErrorMessage = "ServiceStatus_ErrorHint".GetLocalized();
			}
		}
		finally
		{
			if (_loadCts == cts)
			{
				IsLoadingMore = false;
				_loadCts = null;
			}
			cts.Dispose();
		}
	}

	public void Cancel()
	{
		_loadCts?.Cancel();
	}

	private CancellationTokenSource BeginLoad()
	{
		_loadCts?.Cancel();
		_loadCts?.Dispose();
		_loadCts = new CancellationTokenSource();
		return _loadCts;
	}

	private int MergePage(ServiceStatusPage page)
	{
		int num = 0;
		foreach (ServiceStatusMonitor monitor in page.Monitors)
		{
			if (_seenMonitorIds.Add(monitor.MonitorId))
			{
				Monitors.Add(monitor);
				num++;
			}
		}
		return num;
	}

	private void ApplyPage(ServiceStatusPage page, int added)
	{
		if (page.TotalMonitors > 0)
		{
			_totalMonitors = page.TotalMonitors;
		}
		if (page.PerPage > 0)
		{
			_perPage = page.PerPage;
		}
		_totalPages = ((_totalMonitors > 0) ? ((int)Math.Ceiling((double)_totalMonitors / (double)_perPage)) : 0);
		HasMore = added > 0 && HasMorePages(page);
		UpdateSummary(page);
	}

	private bool HasMorePages(ServiceStatusPage page)
	{
		if (page.Monitors.Count == 0)
		{
			return false;
		}
		if (_totalPages > 0 && _nextPage > _totalPages)
		{
			return false;
		}
		if (_totalMonitors > 0)
		{
			return Monitors.Count < _totalMonitors;
		}
		if (page.PerPage > 0)
		{
			return page.Monitors.Count >= page.PerPage;
		}
		return false;
	}

	private void UpdateSummary(ServiceStatusPage page)
	{
		int num = page.UpCount;
		int num2 = page.DownCount;
		int num3 = page.PausedCount;
		if (num + num2 + num3 == 0 && Monitors.Count > 0)
		{
			num = Monitors.Count((ServiceStatusMonitor m) => m.StatusClass == "success");
			num2 = Monitors.Count((ServiceStatusMonitor m) => m.StatusClass == "danger");
			num3 = Monitors.Count((ServiceStatusMonitor m) => m.StatusClass == "paused");
		}
		int num4 = Math.Max(_totalMonitors, Monitors.Count);
		OperationalCountText = string.Format("ServiceStatus_CountOperational".GetLocalized(), num);
		OutageCountText = string.Format("ServiceStatus_CountOutage".GetLocalized(), num2);
		PausedCountText = string.Format("ServiceStatus_CountPaused".GetLocalized(), num3);
		double value = ((Monitors.Count > 0) ? Monitors.Average((ServiceStatusMonitor m) => m.Uptime90) : 0.0);
		UptimeText = ((Monitors.Count > 0) ? $"{value:0.00}%" : "--");
		bool flag = num2 > 0 || Monitors.Any((ServiceStatusMonitor m) => m.StatusClass == "danger");
		bool flag2 = Monitors.Any((ServiceStatusMonitor m) => m.StatusClass == "warning");
		OverallTitle = ((flag || flag2) ? "ServiceStatus_SomeIssues".GetLocalized() : "ServiceStatus_AllOperational".GetLocalized());
		OverallCaption = string.Format("ServiceStatus_CountFormat".GetLocalized(), num4) + " · " + string.Format("ServiceStatus_Updated".GetLocalized(), DateTime.Now.ToString("HH:mm"));
		OverallBrush = (flag ? OutageBrush : ((flag2 || (num == 0 && num3 > 0)) ? DegradedBrush : HealthyBrush));
	}

	private void RaiseStateChanged()
	{
		OnPropertyChanged("IsBusy");
		OnPropertyChanged("CanRefresh");
		OnPropertyChanged("CanLoadMore");
		OnPropertyChanged("ShowLoading");
		OnPropertyChanged("ShowContent");
		OnPropertyChanged("ShowEmpty");
		OnPropertyChanged("ShowLoadingVisibility");
		OnPropertyChanged("ShowContentVisibility");
		OnPropertyChanged("ShowEmptyVisibility");
		OnPropertyChanged("RefreshIconVisibility");
		OnPropertyChanged("RefreshProgressVisibility");
		OnPropertyChanged("LoadingMoreVisibility");
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsLoadingChanged(bool value)
	{
		RaiseStateChanged();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsLoadingMoreChanged(bool value)
	{
		RaiseStateChanged();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnHasErrorChanged(bool value)
	{
		OnPropertyChanged("HasErrorVisibility");
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnHasMoreChanged(bool value)
	{
		OnPropertyChanged("ShowFooter");
		OnPropertyChanged("ShowFooterVisibility");
		OnPropertyChanged("CanLoadMore");
	}
}
