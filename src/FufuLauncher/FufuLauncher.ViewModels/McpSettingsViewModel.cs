using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Net;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using FufuLauncher.Helpers;
using FufuLauncher.Models;
using FufuLauncher.Services.Mcp;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;

namespace FufuLauncher.ViewModels;

public sealed class McpSettingsViewModel : ObservableObject
{
	private readonly McpHostService _host;

	private readonly McpAgentConfigService _agentConfigService;

	private readonly DispatcherQueue? _dispatcher;

	private readonly EventHandler _hostStatusChangedHandler;

	private readonly EventHandler _auditChangedHandler;

	private bool _initialized;

	private bool _suppressUpdates;

	private bool _isEnabled;

	private double _port;

	private string _statusText = string.Empty;

	private string _endpointText = string.Empty;

	private string _errorMessage = string.Empty;

	private bool _hasError;

	private bool _requireAuth;

	private int _tokenModeIndex;

	private string _accessToken = string.Empty;

	private string _customToken = string.Empty;

	private string _tokenError = string.Empty;

	private Visibility _tokenErrorVisibility = Visibility.Collapsed;

	private bool _ipFilterEnabled;

	private int _ipModeIndex;

	private string _ipRulesText = string.Empty;

	private string _ipError = string.Empty;

	private Visibility _ipErrorVisibility = Visibility.Collapsed;

	private string _auditSummary = string.Empty;

	private int _selectedAgentIndex;

	private int _endpointModeIndex;

	private string _dshProfileName = "web";

	private bool _dshProfileEdited;

	private string _dshProfilesCaption = string.Empty;

	private string _clientConfigPath = string.Empty;

	private string _clientConfigStatus = string.Empty;

	private string _clientConfigSnippet = string.Empty;

	private string _clientNoteText = string.Empty;

	private Visibility _clientNoteVisibility = Visibility.Collapsed;

	private Visibility _clientEndpointWarningVisibility = Visibility.Collapsed;

	private Visibility _dshProfileVisibility = Visibility.Collapsed;

	private string _clientInstallButtonText = string.Empty;

	private string _clientActionMessage = string.Empty;

	private Visibility _clientActionMessageVisibility = Visibility.Collapsed;

	private bool _clientActionIsError;

	public IReadOnlyList<McpAgentDescriptor> AgentOptions => McpAgentConfigService.Agents;

	public ObservableCollection<McpToolToggleItem> PluginTools { get; } = new ObservableCollection<McpToolToggleItem>();

	public ObservableCollection<McpToolToggleItem> GameTools { get; } = new ObservableCollection<McpToolToggleItem>();

	public ObservableCollection<McpToolToggleItem> InterfaceTools { get; } = new ObservableCollection<McpToolToggleItem>();

	public ObservableCollection<McpToolToggleItem> PlayerTools { get; } = new ObservableCollection<McpToolToggleItem>();

	public ObservableCollection<McpToolToggleItem> SystemTools { get; } = new ObservableCollection<McpToolToggleItem>();

	public bool IsEnabled
	{
		get
		{
			return _isEnabled;
		}
		set
		{
			if (SetProperty(ref _isEnabled, value, "IsEnabled") && !_suppressUpdates && _initialized)
			{
				ApplyEnabledAsync(value);
			}
		}
	}

	public double Port
	{
		get
		{
			return _port;
		}
		set
		{
			if (double.IsFinite(value) && SetProperty(ref _port, value, "Port") && !_suppressUpdates && _initialized)
			{
				ApplyPortAsync((int)Math.Round(value));
			}
		}
	}

	public bool RequireAuth
	{
		get
		{
			return _requireAuth;
		}
		set
		{
			if (SetProperty(ref _requireAuth, value, "RequireAuth") && !_suppressUpdates && _initialized)
			{
				RaiseLayout();
				ApplyRequireAuthAsync(value);
			}
		}
	}

	public int TokenModeIndex
	{
		get
		{
			return _tokenModeIndex;
		}
		set
		{
			if (SetProperty(ref _tokenModeIndex, value, "TokenModeIndex") && !_suppressUpdates && _initialized)
			{
				RaiseLayout();
				ApplyTokenModeAsync(value);
			}
		}
	}

	public string AccessToken
	{
		get
		{
			return _accessToken;
		}
		private set
		{
			SetProperty(ref _accessToken, value, "AccessToken");
		}
	}

	public string CustomToken
	{
		get
		{
			return _customToken;
		}
		set
		{
			SetProperty(ref _customToken, value, "CustomToken");
		}
	}

	public string TokenError
	{
		get
		{
			return _tokenError;
		}
		private set
		{
			SetProperty(ref _tokenError, value, "TokenError");
		}
	}

	public Visibility TokenErrorVisibility
	{
		get
		{
			return _tokenErrorVisibility;
		}
		private set
		{
			SetProperty(ref _tokenErrorVisibility, value, "TokenErrorVisibility");
		}
	}

	public bool IpFilterEnabled
	{
		get
		{
			return _ipFilterEnabled;
		}
		set
		{
			if (SetProperty(ref _ipFilterEnabled, value, "IpFilterEnabled") && !_suppressUpdates && _initialized)
			{
				RaiseLayout();
				ApplyIpFilterAsync();
			}
		}
	}

	public int IpModeIndex
	{
		get
		{
			return _ipModeIndex;
		}
		set
		{
			if (SetProperty(ref _ipModeIndex, value, "IpModeIndex") && !_suppressUpdates && _initialized)
			{
				RaiseLayout();
				ApplyIpFilterAsync();
			}
		}
	}

	public string IpRulesText
	{
		get
		{
			return _ipRulesText;
		}
		set
		{
			if (SetProperty(ref _ipRulesText, value, "IpRulesText"))
			{
				OnPropertyChanged("IpRulesHintVisibility");
			}
		}
	}

	public string IpError
	{
		get
		{
			return _ipError;
		}
		private set
		{
			SetProperty(ref _ipError, value, "IpError");
		}
	}

	public Visibility IpErrorVisibility
	{
		get
		{
			return _ipErrorVisibility;
		}
		private set
		{
			if (SetProperty(ref _ipErrorVisibility, value, "IpErrorVisibility"))
			{
				OnPropertyChanged("IpEditorVisibility");
			}
		}
	}

	public string AuditSummary
	{
		get
		{
			return _auditSummary;
		}
		private set
		{
			SetProperty(ref _auditSummary, value, "AuditSummary");
		}
	}

	public string StatusText
	{
		get
		{
			return _statusText;
		}
		private set
		{
			SetProperty(ref _statusText, value, "StatusText");
		}
	}

	public string EndpointText
	{
		get
		{
			return _endpointText;
		}
		private set
		{
			SetProperty(ref _endpointText, value, "EndpointText");
		}
	}

	public string ErrorMessage
	{
		get
		{
			return _errorMessage;
		}
		private set
		{
			SetProperty(ref _errorMessage, value, "ErrorMessage");
		}
	}

	public bool HasError
	{
		get
		{
			return _hasError;
		}
		private set
		{
			SetProperty(ref _hasError, value, "HasError");
		}
	}

	public Visibility AuthSettingsVisibility
	{
		get
		{
			if (!_requireAuth)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility AutoTokenVisibility
	{
		get
		{
			if (!_requireAuth || _tokenModeIndex != 0)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility CustomTokenVisibility
	{
		get
		{
			if (!_requireAuth || _tokenModeIndex != 1)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility AuthOffWarningVisibility
	{
		get
		{
			if (!_requireAuth)
			{
				return Visibility.Visible;
			}
			return Visibility.Collapsed;
		}
	}

	public Visibility IpEditorVisibility
	{
		get
		{
			if (!_ipFilterEnabled && _ipErrorVisibility != Visibility.Visible)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility IpRulesHintVisibility
	{
		get
		{
			if (!_ipFilterEnabled || _ipModeIndex != 0 || !string.IsNullOrWhiteSpace(_ipRulesText))
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public int SelectedAgentIndex
	{
		get
		{
			return _selectedAgentIndex;
		}
		set
		{
			if (value >= 0 && value < AgentOptions.Count && SetProperty(ref _selectedAgentIndex, value, "SelectedAgentIndex"))
			{
				ClearClientActionMessage();
				RefreshClientIntegration();
			}
		}
	}

	public int EndpointModeIndex
	{
		get
		{
			return _endpointModeIndex;
		}
		set
		{
			if (value >= 0 && value <= 1 && SetProperty(ref _endpointModeIndex, value, "EndpointModeIndex"))
			{
				ClearClientActionMessage();
				RefreshClientIntegration();
			}
		}
	}

	public string DshProfileName
	{
		get
		{
			return _dshProfileName;
		}
		set
		{
			if (SetProperty(ref _dshProfileName, value, "DshProfileName"))
			{
				if (_initialized)
				{
					_dshProfileEdited = true;
				}
				ClearClientActionMessage();
				RefreshClientIntegration();
			}
		}
	}

	public string DshProfilesCaption
	{
		get
		{
			return _dshProfilesCaption;
		}
		private set
		{
			SetProperty(ref _dshProfilesCaption, value, "DshProfilesCaption");
		}
	}

	public string ClientConfigPath
	{
		get
		{
			return _clientConfigPath;
		}
		private set
		{
			SetProperty(ref _clientConfigPath, value, "ClientConfigPath");
		}
	}

	public string ClientConfigStatus
	{
		get
		{
			return _clientConfigStatus;
		}
		private set
		{
			SetProperty(ref _clientConfigStatus, value, "ClientConfigStatus");
		}
	}

	public string ClientConfigSnippet
	{
		get
		{
			return _clientConfigSnippet;
		}
		private set
		{
			SetProperty(ref _clientConfigSnippet, value, "ClientConfigSnippet");
		}
	}

	public string ClientNoteText
	{
		get
		{
			return _clientNoteText;
		}
		private set
		{
			SetProperty(ref _clientNoteText, value, "ClientNoteText");
		}
	}

	public Visibility ClientNoteVisibility
	{
		get
		{
			return _clientNoteVisibility;
		}
		private set
		{
			SetProperty(ref _clientNoteVisibility, value, "ClientNoteVisibility");
		}
	}

	public Visibility ClientEndpointWarningVisibility
	{
		get
		{
			return _clientEndpointWarningVisibility;
		}
		private set
		{
			SetProperty(ref _clientEndpointWarningVisibility, value, "ClientEndpointWarningVisibility");
		}
	}

	public Visibility DshProfileVisibility
	{
		get
		{
			return _dshProfileVisibility;
		}
		private set
		{
			SetProperty(ref _dshProfileVisibility, value, "DshProfileVisibility");
		}
	}

	public string ClientInstallButtonText
	{
		get
		{
			return _clientInstallButtonText;
		}
		private set
		{
			SetProperty(ref _clientInstallButtonText, value, "ClientInstallButtonText");
		}
	}

	public string ClientActionMessage
	{
		get
		{
			return _clientActionMessage;
		}
		private set
		{
			SetProperty(ref _clientActionMessage, value, "ClientActionMessage");
		}
	}

	public Visibility ClientActionSuccessVisibility
	{
		get
		{
			if (_clientActionMessageVisibility != Visibility.Visible || _clientActionIsError)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility ClientActionErrorVisibility
	{
		get
		{
			if (_clientActionMessageVisibility != Visibility.Visible || !_clientActionIsError)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public bool IsClientIntegrationReady => _initialized;

	public McpSettingsViewModel(McpHostService host, DispatcherQueue? dispatcher)
		: this(host, new McpAgentConfigService(), dispatcher)
	{
	}

	public McpSettingsViewModel(McpHostService host, McpAgentConfigService agentConfigService, DispatcherQueue? dispatcher)
	{
		_host = host;
		_agentConfigService = agentConfigService;
		_dispatcher = dispatcher;
		_hostStatusChangedHandler = delegate
		{
			DispatchRefreshStatus();
		};
		_auditChangedHandler = delegate
		{
			DispatchRefreshAuditSummary();
		};
	}

	public async Task InitializeAsync()
	{
		if (_initialized)
		{
			return;
		}
		await _host.InitializeAsync();
		_host.StatusChanged += _hostStatusChangedHandler;
		_host.Audit.Changed += _auditChangedHandler;
		BuildTools();
		_suppressUpdates = true;
		try
		{
			IsEnabled = _host.IsEnabled;
			Port = _host.Port;
			RequireAuth = _host.RequireAuth;
			TokenModeIndex = (_host.IsCustomTokenMode ? 1 : 0);
			AccessToken = _host.AccessToken;
			CustomToken = _host.CustomToken;
			IpFilterEnabled = _host.IpFilterEnabled;
			IpModeIndex = ((!_host.IpAllowMode) ? 1 : 0);
			IpRulesText = _host.IpRulesText;
			IReadOnlyList<string> readOnlyList = _agentConfigService.DiscoverDshProfiles();
			if (!_dshProfileEdited)
			{
				_dshProfileName = readOnlyList[0];
				OnPropertyChanged("DshProfileName");
			}
			DshProfilesCaption = string.Format("Mcp_ClientDshProfilesDetectedFormat".GetLocalized(), string.Join(", ", readOnlyList));
		}
		finally
		{
			_suppressUpdates = false;
		}
		_initialized = true;
		OnPropertyChanged("IsClientIntegrationReady");
		RaiseLayout();
		RefreshStatus();
		RefreshAuditSummary();
	}

	public void NotifyClientConfigCopied()
	{
		ShowClientActionMessage("Mcp_ClientCopied".GetLocalized(), isError: false);
	}

	public void NotifyClientConfigCopyFailed()
	{
		ShowClientActionMessage("Mcp_ClientCopyFailed".GetLocalized(), isError: true);
	}

	public void InstallClientConfig()
	{
		if (_initialized)
		{
			McpAgentDescriptor selectedAgent = GetSelectedAgent();
			string selectedClientEndpoint = GetSelectedClientEndpoint();
			string bearerToken = (_host.RequireAuth ? _host.AccessToken : null);
			McpAgentInstallResult mcpAgentInstallResult = _agentConfigService.InstallOrUpdate(selectedAgent.Id, selectedClientEndpoint, bearerToken, DshProfileName);
			if (mcpAgentInstallResult.Succeeded)
			{
				ShowClientActionMessage(string.Format("Mcp_ClientInstallSuccessFormat".GetLocalized(), mcpAgentInstallResult.FilePath), isError: false);
			}
			else
			{
				ShowClientActionMessage(string.Format("Mcp_ClientInstallFailedFormat".GetLocalized(), mcpAgentInstallResult.ErrorMessage ?? "Unknown error"), isError: true);
			}
			RefreshClientIntegration();
		}
	}

	public async Task RegenerateTokenAsync()
	{
		try
		{
			await _host.RegenerateTokenAsync();
			RefreshStatus();
		}
		catch (Exception)
		{
		}
	}

	public async Task SaveCustomTokenAsync()
	{
		try
		{
			string text = await _host.SaveCustomTokenAsync(CustomToken);
			if (text == null)
			{
				TokenError = string.Empty;
				TokenErrorVisibility = Visibility.Collapsed;
				RefreshStatus();
			}
			else
			{
				TokenError = text;
				TokenErrorVisibility = Visibility.Visible;
			}
		}
		catch (Exception ex)
		{
			TokenError = ex.Message;
			TokenErrorVisibility = Visibility.Visible;
		}
	}

	public Task ApplyIpRulesAsync()
	{
		return ApplyIpFilterAsync();
	}

	public void Detach()
	{
		_host.StatusChanged -= _hostStatusChangedHandler;
		_host.Audit.Changed -= _auditChangedHandler;
	}

	private async Task ApplyEnabledAsync(bool enabled)
	{
		try
		{
			await _host.SetEnabledAsync(enabled);
		}
		catch (Exception)
		{
		}
		finally
		{
			RefreshStatus();
		}
	}

	private async Task ApplyPortAsync(int port)
	{
		try
		{
			await _host.SetPortAsync(port);
		}
		catch (Exception)
		{
		}
		finally
		{
			RefreshStatus();
		}
	}

	private async Task ApplyRequireAuthAsync(bool requireAuth)
	{
		try
		{
			await _host.SetRequireAuthAsync(requireAuth);
		}
		catch (Exception)
		{
		}
		finally
		{
			RefreshStatus();
		}
	}

	private async Task ApplyTokenModeAsync(int index)
	{
		try
		{
			await _host.SetCustomTokenModeAsync(index == 1);
		}
		catch (Exception)
		{
		}
		finally
		{
			RefreshStatus();
		}
	}

	private async Task ApplyIpFilterAsync()
	{
		try
		{
			var (flag, text) = await _host.SaveIpFilterAsync(IpFilterEnabled, IpModeIndex == 0, IpRulesText);
			if (flag)
			{
				IpError = string.Empty;
				IpErrorVisibility = Visibility.Collapsed;
			}
			else
			{
				IpError = text ?? string.Empty;
				IpErrorVisibility = Visibility.Visible;
			}
		}
		catch (Exception ex)
		{
			IpError = ex.Message;
			IpErrorVisibility = Visibility.Visible;
		}
		finally
		{
			RefreshStatus();
		}
	}

	private void RefreshStatus()
	{
		bool isRunning = _host.IsRunning;
		bool isEnabled = _host.IsEnabled;
		StatusText = (isRunning ? string.Format("Mcp_StatusRunning".GetLocalized(), _host.Port) : (isEnabled ? "Mcp_StatusEnabledNotRunning".GetLocalized() : "Mcp_StatusStopped".GetLocalized()));
		EndpointText = (isRunning ? _host.GetPrimaryEndpoint() : string.Format("Mcp_EndpointPending".GetLocalized(), _host.Port));
		string lastError = _host.LastError;
		ErrorMessage = lastError ?? string.Empty;
		HasError = !string.IsNullOrWhiteSpace(lastError);
		_suppressUpdates = true;
		try
		{
			if (_isEnabled != isEnabled)
			{
				IsEnabled = isEnabled;
			}
			if (Math.Abs(_port - (double)_host.Port) > 0.01)
			{
				Port = _host.Port;
			}
			if (_requireAuth != _host.RequireAuth)
			{
				RequireAuth = _host.RequireAuth;
			}
			int num = (_host.IsCustomTokenMode ? 1 : 0);
			if (_tokenModeIndex != num)
			{
				TokenModeIndex = num;
			}
			if (!string.Equals(_accessToken, _host.AccessToken, StringComparison.Ordinal))
			{
				AccessToken = _host.AccessToken;
			}
			if (!string.Equals(_customToken, _host.CustomToken, StringComparison.Ordinal))
			{
				CustomToken = _host.CustomToken;
			}
			if (_ipFilterEnabled != _host.IpFilterEnabled)
			{
				IpFilterEnabled = _host.IpFilterEnabled;
			}
			int num2 = ((!_host.IpAllowMode) ? 1 : 0);
			if (_ipModeIndex != num2)
			{
				IpModeIndex = num2;
			}
			if (!string.Equals(_ipRulesText, _host.IpRulesText, StringComparison.Ordinal))
			{
				IpRulesText = _host.IpRulesText;
			}
		}
		finally
		{
			_suppressUpdates = false;
		}
		RaiseLayout();
		RefreshClientIntegration();
	}

	private McpAgentDescriptor GetSelectedAgent()
	{
		int index = Math.Clamp(_selectedAgentIndex, 0, AgentOptions.Count - 1);
		return AgentOptions[index];
	}

	private string GetSelectedClientEndpoint()
	{
		if (_endpointModeIndex != 0)
		{
			return _host.GetPrimaryEndpoint();
		}
		return _host.GetLocalEndpoint();
	}

	private void RefreshClientIntegration()
	{
		McpAgentDescriptor selectedAgent = GetSelectedAgent();
		string selectedClientEndpoint = GetSelectedClientEndpoint();
		string bearerToken = (_host.RequireAuth ? _host.AccessToken : null);
		DshProfileVisibility = ((!selectedAgent.SupportsDshProfile) ? Visibility.Collapsed : Visibility.Visible);
		ClientEndpointWarningVisibility = ((!_host.IsLocalhostOnly || !IsNonLoopbackEndpoint(selectedClientEndpoint)) ? Visibility.Collapsed : Visibility.Visible);
		if (!string.IsNullOrEmpty(selectedAgent.NoteKey))
		{
			ClientNoteText = selectedAgent.NoteKey.GetLocalized();
			ClientNoteVisibility = Visibility.Visible;
		}
		else
		{
			ClientNoteText = string.Empty;
			ClientNoteVisibility = Visibility.Collapsed;
		}
		ClientConfigSnippet = _agentConfigService.BuildSnippet(selectedAgent.Id, selectedClientEndpoint, bearerToken);
		try
		{
			McpAgentInspection mcpAgentInspection = _agentConfigService.Inspect(selectedAgent.Id, selectedClientEndpoint, bearerToken, DshProfileName);
			ClientConfigPath = mcpAgentInspection.FilePath;
			ClientConfigStatus = mcpAgentInspection.State switch
			{
				McpAgentInstallState.FileMissing => "Mcp_ClientState_Missing".GetLocalized(), 
				McpAgentInstallState.NotConfigured => "Mcp_ClientState_NotConfigured".GetLocalized(), 
				McpAgentInstallState.Configured => "Mcp_ClientState_Configured".GetLocalized(), 
				McpAgentInstallState.NeedsUpdate => "Mcp_ClientState_NeedsUpdate".GetLocalized(), 
				McpAgentInstallState.InvalidFile => string.Format("Mcp_ClientState_InvalidFormat".GetLocalized(), mcpAgentInspection.ErrorMessage ?? string.Empty), 
				_ => string.Empty, 
			};
			McpAgentInstallState state = mcpAgentInspection.State;
			bool flag = (uint)(state - 2) <= 1u;
			ClientInstallButtonText = (flag ? "Mcp_ClientUpdateConfig".GetLocalized() : "Mcp_ClientInstallConfig".GetLocalized());
		}
		catch (Exception ex)
		{
			ClientConfigPath = string.Empty;
			ClientConfigStatus = string.Format("Mcp_ClientState_InvalidFormat".GetLocalized(), ex.Message);
			ClientInstallButtonText = "Mcp_ClientInstallConfig".GetLocalized();
		}
	}

	private static bool IsNonLoopbackEndpoint(string endpointUrl)
	{
		if (!Uri.TryCreate(endpointUrl, UriKind.Absolute, out Uri result))
		{
			return false;
		}
		if (IPAddress.TryParse(result.Host, out IPAddress address))
		{
			return !IPAddress.IsLoopback(address);
		}
		return !string.Equals(result.Host, "localhost", StringComparison.OrdinalIgnoreCase);
	}

	private void ShowClientActionMessage(string message, bool isError)
	{
		_clientActionIsError = isError;
		_clientActionMessageVisibility = Visibility.Visible;
		ClientActionMessage = message;
		OnPropertyChanged("ClientActionSuccessVisibility");
		OnPropertyChanged("ClientActionErrorVisibility");
	}

	private void ClearClientActionMessage()
	{
		_clientActionMessageVisibility = Visibility.Collapsed;
		ClientActionMessage = string.Empty;
		OnPropertyChanged("ClientActionSuccessVisibility");
		OnPropertyChanged("ClientActionErrorVisibility");
	}

	private void RefreshAuditSummary()
	{
		(int, int, int) counters = _host.Audit.GetCounters();
		string text = string.Format("Mcp_AuditSummaryFormat".GetLocalized(), counters.Item1, counters.Item2, counters.Item3);
		int archivedCount = _host.Audit.ArchivedCount;
		if (archivedCount > 0)
		{
			text = text + " · " + string.Format("Mcp_AuditArchivedCount".GetLocalized(), archivedCount);
		}
		AuditSummary = text;
	}

	private void RaiseLayout()
	{
		OnPropertyChanged("AuthSettingsVisibility");
		OnPropertyChanged("AutoTokenVisibility");
		OnPropertyChanged("CustomTokenVisibility");
		OnPropertyChanged("AuthOffWarningVisibility");
		OnPropertyChanged("IpEditorVisibility");
		OnPropertyChanged("IpRulesHintVisibility");
	}

	private void DispatchRefreshStatus()
	{
		if (_dispatcher == null || _dispatcher.HasThreadAccess)
		{
			RefreshStatus();
		}
		else
		{
			_dispatcher.TryEnqueue(RefreshStatus);
		}
	}

	private void DispatchRefreshAuditSummary()
	{
		if (_dispatcher == null || _dispatcher.HasThreadAccess)
		{
			RefreshAuditSummary();
		}
		else
		{
			_dispatcher.TryEnqueue(RefreshAuditSummary);
		}
	}

	private void BuildTools()
	{
		if (PluginTools.Count > 0 || GameTools.Count > 0 || InterfaceTools.Count > 0 || PlayerTools.Count > 0 || SystemTools.Count > 0)
		{
			return;
		}
		foreach (McpToolDefinition item2 in McpToolCatalog.All)
		{
			McpToolToggleItem item = new McpToolToggleItem(item2.Id, item2.TitleKey.GetLocalized(), item2.DescriptionKey.GetLocalized(), _host.IsToolEnabled(item2.Id), OnToolToggled);
			switch (item2.Category)
			{
			case "plugins":
				PluginTools.Add(item);
				break;
			case "game":
				GameTools.Add(item);
				break;
			case "interface":
				InterfaceTools.Add(item);
				break;
			case "player":
				PlayerTools.Add(item);
				break;
			default:
				SystemTools.Add(item);
				break;
			}
		}
	}

	private void OnToolToggled(string toolId, bool enabled)
	{
		SaveToolStateAsync(toolId, enabled);
	}

	private async Task SaveToolStateAsync(string toolId, bool enabled)
	{
		try
		{
			await _host.SaveToolEnabledAsync(toolId, enabled);
		}
		catch (Exception)
		{
		}
	}
}
