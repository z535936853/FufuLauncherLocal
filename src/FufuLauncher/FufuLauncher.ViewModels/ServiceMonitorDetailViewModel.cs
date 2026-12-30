using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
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
public class ServiceMonitorDetailViewModel : ObservableObject
{
	private const int EventPageSize = 8;

	private static readonly SolidColorBrush HealthyBrush = new SolidColorBrush(Color.FromArgb(byte.MaxValue, 46, 160, 67));

	private readonly ServiceStatusService _service = new ServiceStatusService();

	private readonly List<ServiceMonitorEvent> _events = new List<ServiceMonitorEvent>();

	private CancellationTokenSource? _loadCts;

	private int _shownEvents;

	[ObservableProperty]
	private bool _isLoading;

	[ObservableProperty]
	private bool _hasError;

	[ObservableProperty]
	private string _errorMessage = string.Empty;

	[ObservableProperty]
	private ServiceMonitorDetail? _detail;

	[ObservableProperty]
	private string _statusText = string.Empty;

	[ObservableProperty]
	private Brush _statusBrush = HealthyBrush;

	[ObservableProperty]
	private string _headerCaption = string.Empty;

	[ObservableProperty]
	private string _uptime1Text = "--";

	[ObservableProperty]
	private string _uptime7Text = "--";

	[ObservableProperty]
	private string _uptime30Text = "--";

	[ObservableProperty]
	private string _uptime90Text = "--";

	[ObservableProperty]
	private string _averageResponseText = "--";

	[ObservableProperty]
	private string _maxResponseText = "--";

	[ObservableProperty]
	private string _minResponseText = "--";

	[ObservableProperty]
	private string _totalChecksText = "--";

	[ObservableProperty]
	private bool _hasEvents;

	[ObservableProperty]
	private bool _canShowMoreEvents;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? refreshCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? showMoreEventsCommand;

	public int MonitorId { get; }

	public string MonitorName { get; }

	public ObservableCollection<ServiceMonitorEvent> VisibleEvents { get; } = new ObservableCollection<ServiceMonitorEvent>();

	public bool ShowLoading
	{
		get
		{
			if (IsLoading)
			{
				return Detail == null;
			}
			return false;
		}
	}

	public bool CanRefresh => !IsLoading;

	public Visibility LoadingVisibility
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

	public Visibility ContentVisibility
	{
		get
		{
			if (!ShowLoading)
			{
				return Visibility.Visible;
			}
			return Visibility.Collapsed;
		}
	}

	public Visibility DetailVisibility
	{
		get
		{
			if (Detail == null)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility ErrorVisibility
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

	public Visibility EventsVisibility
	{
		get
		{
			if (!HasEvents)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility NoEventsVisibility
	{
		get
		{
			if (Detail == null || HasEvents)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility ShowMoreVisibility
	{
		get
		{
			if (!CanShowMoreEvents)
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
	public ServiceMonitorDetail? Detail
	{
		get
		{
			return _detail;
		}
		set
		{
			if (!EqualityComparer<ServiceMonitorDetail>.Default.Equals(_detail, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Detail);
				_detail = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Detail);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string StatusText
	{
		get
		{
			return _statusText;
		}
		[MemberNotNull("_statusText")]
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
	public Brush StatusBrush
	{
		get
		{
			return _statusBrush;
		}
		[MemberNotNull("_statusBrush")]
		set
		{
			if (!EqualityComparer<Brush>.Default.Equals(_statusBrush, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.StatusBrush);
				_statusBrush = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.StatusBrush);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string HeaderCaption
	{
		get
		{
			return _headerCaption;
		}
		[MemberNotNull("_headerCaption")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_headerCaption, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HeaderCaption);
				_headerCaption = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HeaderCaption);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string Uptime1Text
	{
		get
		{
			return _uptime1Text;
		}
		[MemberNotNull("_uptime1Text")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_uptime1Text, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Uptime1Text);
				_uptime1Text = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Uptime1Text);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string Uptime7Text
	{
		get
		{
			return _uptime7Text;
		}
		[MemberNotNull("_uptime7Text")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_uptime7Text, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Uptime7Text);
				_uptime7Text = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Uptime7Text);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string Uptime30Text
	{
		get
		{
			return _uptime30Text;
		}
		[MemberNotNull("_uptime30Text")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_uptime30Text, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Uptime30Text);
				_uptime30Text = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Uptime30Text);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string Uptime90Text
	{
		get
		{
			return _uptime90Text;
		}
		[MemberNotNull("_uptime90Text")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_uptime90Text, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Uptime90Text);
				_uptime90Text = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Uptime90Text);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string AverageResponseText
	{
		get
		{
			return _averageResponseText;
		}
		[MemberNotNull("_averageResponseText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_averageResponseText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AverageResponseText);
				_averageResponseText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AverageResponseText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string MaxResponseText
	{
		get
		{
			return _maxResponseText;
		}
		[MemberNotNull("_maxResponseText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_maxResponseText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.MaxResponseText);
				_maxResponseText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.MaxResponseText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string MinResponseText
	{
		get
		{
			return _minResponseText;
		}
		[MemberNotNull("_minResponseText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_minResponseText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.MinResponseText);
				_minResponseText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.MinResponseText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string TotalChecksText
	{
		get
		{
			return _totalChecksText;
		}
		[MemberNotNull("_totalChecksText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_totalChecksText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.TotalChecksText);
				_totalChecksText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.TotalChecksText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool HasEvents
	{
		get
		{
			return _hasEvents;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_hasEvents, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HasEvents);
				_hasEvents = value;
				OnHasEventsChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HasEvents);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool CanShowMoreEvents
	{
		get
		{
			return _canShowMoreEvents;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_canShowMoreEvents, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CanShowMoreEvents);
				_canShowMoreEvents = value;
				OnCanShowMoreEventsChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CanShowMoreEvents);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand RefreshCommand => refreshCommand ?? (refreshCommand = new AsyncRelayCommand(RefreshAsync));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand ShowMoreEventsCommand => showMoreEventsCommand ?? (showMoreEventsCommand = new RelayCommand(ShowMoreEvents));

	public ServiceMonitorDetailViewModel(int monitorId, string monitorName)
	{
		MonitorId = monitorId;
		MonitorName = monitorName;
	}

	[RelayCommand]
	private async Task RefreshAsync()
	{
		if (IsLoading)
		{
			return;
		}
		CancellationTokenSource cts = BeginLoad();
		IsLoading = true;
		HasError = false;
		ErrorMessage = string.Empty;
		try
		{
			ServiceMonitorDetail detail = await _service.GetMonitorDetailAsync(MonitorId, cts.Token);
			cts.Token.ThrowIfCancellationRequested();
			ApplyDetail(detail);
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception)
		{
			if (!cts.IsCancellationRequested)
			{
				HasError = true;
				ErrorMessage = "ServiceDetail_ErrorHint".GetLocalized();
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
	private void ShowMoreEvents()
	{
		if (CanShowMoreEvents)
		{
			AppendEvents(8);
		}
	}

	public void Cancel()
	{
		_loadCts?.Cancel();
	}

	private void ApplyDetail(ServiceMonitorDetail detail)
	{
		Detail = detail;
		StatusText = detail.StatusText;
		StatusBrush = detail.StatusBrush;
		HeaderCaption = detail.HeaderCaption;
		Uptime1Text = detail.Uptime1Text;
		Uptime7Text = detail.Uptime7Text;
		Uptime30Text = detail.Uptime30Text;
		Uptime90Text = detail.Uptime90Text;
		AverageResponseText = detail.AverageResponseText;
		MaxResponseText = detail.MaxResponseText;
		MinResponseText = detail.MinResponseText;
		TotalChecksText = detail.TotalChecksText;
		_events.Clear();
		_events.AddRange(detail.Events);
		VisibleEvents.Clear();
		_shownEvents = 0;
		HasEvents = _events.Count > 0;
		AppendEvents(8);
		OnPropertyChanged("DetailVisibility");
		OnPropertyChanged("NoEventsVisibility");
		OnPropertyChanged("ContentVisibility");
		OnPropertyChanged("LoadingVisibility");
	}

	private void AppendEvents(int count)
	{
		int num = _events.Count - _shownEvents;
		if (num <= 0)
		{
			CanShowMoreEvents = false;
			return;
		}
		int num2 = Math.Min(count, num);
		for (int i = 0; i < num2; i++)
		{
			VisibleEvents.Add(_events[_shownEvents + i]);
		}
		_shownEvents += num2;
		CanShowMoreEvents = _shownEvents < _events.Count;
	}

	private CancellationTokenSource BeginLoad()
	{
		_loadCts?.Cancel();
		_loadCts?.Dispose();
		_loadCts = new CancellationTokenSource();
		return _loadCts;
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsLoadingChanged(bool value)
	{
		OnPropertyChanged("ShowLoading");
		OnPropertyChanged("CanRefresh");
		OnPropertyChanged("LoadingVisibility");
		OnPropertyChanged("ContentVisibility");
		OnPropertyChanged("RefreshIconVisibility");
		OnPropertyChanged("RefreshProgressVisibility");
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnHasErrorChanged(bool value)
	{
		OnPropertyChanged("ErrorVisibility");
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnHasEventsChanged(bool value)
	{
		OnPropertyChanged("EventsVisibility");
		OnPropertyChanged("NoEventsVisibility");
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnCanShowMoreEventsChanged(bool value)
	{
		OnPropertyChanged("ShowMoreVisibility");
	}
}
