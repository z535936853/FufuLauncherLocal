using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using FufuLauncher.Helpers;
using FufuLauncher.Models;
using FufuLauncher.Services.Mcp;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;

namespace FufuLauncher.ViewModels;

public sealed class McpAuditViewModel : ObservableObject
{
	private readonly McpHostService _host;

	private readonly DispatcherQueue? _dispatcher;

	private readonly EventHandler _auditChangedHandler;

	private bool _initialized;

	private bool _suppressUpdates;

	private bool _auditEnabled;

	private string _connectionsText = "0";

	private string _callsText = "0";

	private string _failuresText = "0";

	private string _archiveText = string.Empty;

	private string _archiveHint = string.Empty;

	private Visibility _emptyVisibility;

	public ObservableCollection<McpAuditEntryView> Entries { get; } = new ObservableCollection<McpAuditEntryView>();

	public string ArchiveDirectory => _host.Audit.ArchiveDirectory;

	public bool AuditEnabled
	{
		get
		{
			return _auditEnabled;
		}
		set
		{
			if (SetProperty(ref _auditEnabled, value, "AuditEnabled") && !_suppressUpdates && _initialized)
			{
				ApplyAuditAsync(value);
			}
		}
	}

	public string ConnectionsText
	{
		get
		{
			return _connectionsText;
		}
		private set
		{
			SetProperty(ref _connectionsText, value, "ConnectionsText");
		}
	}

	public string CallsText
	{
		get
		{
			return _callsText;
		}
		private set
		{
			SetProperty(ref _callsText, value, "CallsText");
		}
	}

	public string FailuresText
	{
		get
		{
			return _failuresText;
		}
		private set
		{
			SetProperty(ref _failuresText, value, "FailuresText");
		}
	}

	public string ArchiveText
	{
		get
		{
			return _archiveText;
		}
		private set
		{
			SetProperty(ref _archiveText, value, "ArchiveText");
		}
	}

	public string ArchiveHint
	{
		get
		{
			return _archiveHint;
		}
		private set
		{
			SetProperty(ref _archiveHint, value, "ArchiveHint");
		}
	}

	public Visibility EmptyVisibility
	{
		get
		{
			return _emptyVisibility;
		}
		private set
		{
			SetProperty(ref _emptyVisibility, value, "EmptyVisibility");
		}
	}

	public McpAuditViewModel(McpHostService host, DispatcherQueue? dispatcher)
	{
		_host = host;
		_dispatcher = dispatcher;
		_auditChangedHandler = delegate
		{
			DispatchRefresh();
		};
	}

	public async Task InitializeAsync()
	{
		if (!_initialized)
		{
			await _host.InitializeAsync();
			_host.Audit.Changed += _auditChangedHandler;
			_suppressUpdates = true;
			try
			{
				AuditEnabled = _host.AuditEnabled;
			}
			finally
			{
				_suppressUpdates = false;
			}
			_initialized = true;
			Refresh();
		}
	}

	public void ClearAudit()
	{
		_host.Audit.Clear();
		Refresh();
	}

	public void Detach()
	{
		_host.Audit.Changed -= _auditChangedHandler;
	}

	private async Task ApplyAuditAsync(bool enabled)
	{
		try
		{
			await _host.SetAuditEnabledAsync(enabled);
		}
		catch (Exception)
		{
		}
		finally
		{
			Refresh();
		}
	}

	private void Refresh()
	{
		IReadOnlyList<McpAuditEntry> readOnlyList = _host.Audit.Snapshot();
		Entries.Clear();
		foreach (McpAuditEntry item in readOnlyList)
		{
			Entries.Add(BuildEntry(item));
		}
		(int, int, int) counters = _host.Audit.GetCounters();
		ConnectionsText = counters.Item1.ToString();
		CallsText = counters.Item2.ToString();
		FailuresText = counters.Item3.ToString();
		ArchiveText = string.Format("Mcp_AuditArchivedCount".GetLocalized(), _host.Audit.ArchivedCount);
		ArchiveHint = string.Format("Mcp_AuditArchiveHint".GetLocalized(), 200);
		EmptyVisibility = ((Entries.Count != 0) ? Visibility.Collapsed : Visibility.Visible);
		_suppressUpdates = true;
		try
		{
			if (_auditEnabled != _host.AuditEnabled)
			{
				AuditEnabled = _host.AuditEnabled;
			}
		}
		finally
		{
			_suppressUpdates = false;
		}
	}

	private static McpAuditEntryView BuildEntry(McpAuditEntry entry)
	{
		string text = ((entry.Kind != McpAuditKind.Connection) ? (McpToolCatalog.Find(entry.Action)?.TitleKey.GetLocalized() ?? entry.Action) : (entry.Action switch
		{
			"connect" => "Mcp_AuditEventConnect".GetLocalized(), 
			"auth_failed" => "Mcp_AuditEventAuthFailed".GetLocalized(), 
			"ip_blocked" => "Mcp_AuditEventIpBlocked".GetLocalized(), 
			_ => entry.Action, 
		}));
		string title = text;
		string localized = (entry.Success ? "Mcp_AuditResultSuccess" : "Mcp_AuditResultFailure").GetLocalized();
		string text2 = $"{entry.Timestamp:HH:mm:ss} · {entry.RemoteAddress}";
		string text3 = $"{entry.Timestamp:yyyy-MM-dd HH:mm:ss} · {entry.RemoteAddress} · {localized}";
		if (entry.Kind == McpAuditKind.ToolCall)
		{
			text2 += $" · {entry.DurationMs} ms";
			text3 += $" · {entry.DurationMs} ms";
		}
		string text4 = entry.Detail ?? string.Empty;
		return new McpAuditEntryView
		{
			Title = title,
			Meta = text2,
			ResultText = localized,
			DetailMeta = text3,
			DetailMessage = text4,
			DetailMessageVisibility = (string.IsNullOrWhiteSpace(text4) ? Visibility.Collapsed : Visibility.Visible),
			SuccessVisibility = ((!entry.Success) ? Visibility.Collapsed : Visibility.Visible),
			FailureVisibility = (entry.Success ? Visibility.Collapsed : Visibility.Visible)
		};
	}

	private void DispatchRefresh()
	{
		if (_dispatcher == null || _dispatcher.HasThreadAccess)
		{
			Refresh();
		}
		else
		{
			_dispatcher.TryEnqueue(Refresh);
		}
	}
}
