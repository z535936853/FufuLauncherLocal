using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Constants;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;

namespace FufuLauncher.Services.Mcp;

public sealed class McpHostService
{
	public const int DefaultPort = 8790;

	public const int MinPort = 1024;

	public const int MaxPort = 65535;

	public const int MinTokenLength = 16;

	public const int MaxTokenLength = 128;

	private const string EnabledSettingKey = "Mcp_Enabled";

	private const string PortSettingKey = "Mcp_Port";

	private const string TokenSettingKey = "Mcp_Token";

	private const string RequireAuthSettingKey = "Mcp_RequireAuth";

	private const string TokenModeSettingKey = "Mcp_TokenMode";

	private const string CustomTokenSettingKey = "Mcp_CustomToken";

	private const string IpFilterEnabledSettingKey = "Mcp_IpFilterEnabled";

	private const string IpFilterModeSettingKey = "Mcp_IpFilterMode";

	private const string IpRulesSettingKey = "Mcp_IpRules";

	private const string AuditEnabledSettingKey = "Mcp_AuditEnabled";

	private const string ToolSettingPrefix = "Mcp_Tool_";

	private const string TokenModeAuto = "auto";

	private const string TokenModeCustom = "custom";

	private const string IpModeAllow = "allow";

	private const string IpModeDeny = "deny";

	private readonly ILocalSettingsService _settings;

	private readonly McpHttpServer _server = new McpHttpServer();

	private readonly McpProtocolHandler _protocol;

	private readonly SemaphoreSlim _initializeGate = new SemaphoreSlim(1, 1);

	private readonly SemaphoreSlim _lifecycleGate = new SemaphoreSlim(1, 1);

	private readonly Dictionary<string, bool> _toolSwitches = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);

	private readonly object _stateLock = new object();

	private bool _initialized;

	private bool _enabled;

	private int _port = 8790;

	private string _token = string.Empty;

	private bool _requireAuth = true;

	private bool _customTokenMode;

	private string _customToken = string.Empty;

	private bool _ipFilterEnabled;

	private bool _ipAllowMode = true;

	private string _ipRulesText = string.Empty;

	private List<McpIpRule> _ipRules = new List<McpIpRule>();

	private string? _lastError;

	public McpAuditLog Audit { get; } = new McpAuditLog();

	public bool IsEnabled
	{
		get
		{
			lock (_stateLock)
			{
				return _enabled;
			}
		}
	}

	public bool IsRunning => _server.IsRunning;

	public int Port
	{
		get
		{
			lock (_stateLock)
			{
				return _port;
			}
		}
	}

	public bool RequireAuth
	{
		get
		{
			lock (_stateLock)
			{
				return _requireAuth;
			}
		}
	}

	public bool IsCustomTokenMode
	{
		get
		{
			lock (_stateLock)
			{
				return _customTokenMode;
			}
		}
	}

	public string AccessToken
	{
		get
		{
			lock (_stateLock)
			{
				return _customTokenMode ? _customToken : _token;
			}
		}
	}

	public string CustomToken
	{
		get
		{
			lock (_stateLock)
			{
				return _customToken;
			}
		}
	}

	public bool IpFilterEnabled
	{
		get
		{
			lock (_stateLock)
			{
				return _ipFilterEnabled;
			}
		}
	}

	public bool IpAllowMode
	{
		get
		{
			lock (_stateLock)
			{
				return _ipAllowMode;
			}
		}
	}

	public string IpRulesText
	{
		get
		{
			lock (_stateLock)
			{
				return _ipRulesText;
			}
		}
	}

	public bool AuditEnabled => Audit.IsEnabled;

	public string? LastError
	{
		get
		{
			lock (_stateLock)
			{
				return _lastError;
			}
		}
	}

	public bool IsLocalhostOnly
	{
		get
		{
			lock (_stateLock)
			{
				return _ipFilterEnabled && _ipAllowMode && _ipRules.Count == 0;
			}
		}
	}

	public event EventHandler? StatusChanged;

	public McpHostService(ILocalSettingsService settings, McpToolInvoker invoker)
	{
		_settings = settings;
		_protocol = new McpProtocolHandler(this, invoker);
		_server.Diagnostic += delegate
		{
		};
	}

	public async Task InitializeAsync()
	{
		if (_initialized)
		{
			return;
		}
		await _initializeGate.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			if (!_initialized)
			{
				await LoadSettingsAsync().ConfigureAwait(continueOnCapturedContext: false);
				_initialized = true;
			}
		}
		finally
		{
			_initializeGate.Release();
		}
	}

	public async Task StartIfEnabledAsync()
	{
		await InitializeAsync().ConfigureAwait(continueOnCapturedContext: false);
		if (IsEnabled)
		{
			await StartAsync().ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	public async Task<bool> StartAsync()
	{
		await InitializeAsync().ConfigureAwait(continueOnCapturedContext: false);
		await _lifecycleGate.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			if (_server.IsRunning)
			{
				return true;
			}
			try
			{
				await _server.StartAsync(Port, _protocol.HandleAsync).ConfigureAwait(continueOnCapturedContext: false);
				SetLastError(null);
				RaiseStatusChanged();
				return true;
			}
			catch (Exception ex)
			{
				SetLastError(ex.Message);
				RaiseStatusChanged();
				return false;
			}
		}
		finally
		{
			_lifecycleGate.Release();
		}
	}

	public async Task StopAsync()
	{
		await _server.StopAsync().ConfigureAwait(continueOnCapturedContext: false);
		SetLastError(null);
		RaiseStatusChanged();
	}

	public async Task<bool> SetEnabledAsync(bool enabled)
	{
		await InitializeAsync().ConfigureAwait(continueOnCapturedContext: false);
		lock (_stateLock)
		{
			_enabled = enabled;
		}
		await _settings.SaveSettingAsync("Mcp_Enabled", enabled).ConfigureAwait(continueOnCapturedContext: false);
		RaiseStatusChanged();
		if (enabled)
		{
			return await StartAsync().ConfigureAwait(continueOnCapturedContext: false);
		}
		await StopAsync().ConfigureAwait(continueOnCapturedContext: false);
		return true;
	}

	public async Task<bool> SetPortAsync(int port)
	{
		await InitializeAsync().ConfigureAwait(continueOnCapturedContext: false);
		if ((port < 1024 || port > 65535) ? true : false)
		{
			SetLastError(string.Format("Mcp_PortInvalid".GetLocalized(), 1024, 65535));
			RaiseStatusChanged();
			return false;
		}
		int port2;
		lock (_stateLock)
		{
			port2 = _port;
			_port = port;
		}
		if (port2 == port)
		{
			return true;
		}
		await _settings.SaveSettingAsync("Mcp_Port", port).ConfigureAwait(continueOnCapturedContext: false);
		if (!_server.IsRunning)
		{
			SetLastError(null);
			RaiseStatusChanged();
			return true;
		}
		await _server.StopAsync().ConfigureAwait(continueOnCapturedContext: false);
		return await StartAsync().ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task<bool> SetRequireAuthAsync(bool requireAuth)
	{
		await InitializeAsync().ConfigureAwait(continueOnCapturedContext: false);
		lock (_stateLock)
		{
			_requireAuth = requireAuth;
		}
		await _settings.SaveSettingAsync("Mcp_RequireAuth", requireAuth).ConfigureAwait(continueOnCapturedContext: false);
		RaiseStatusChanged();
		return true;
	}

	public async Task<bool> SetCustomTokenModeAsync(bool custom)
	{
		await InitializeAsync().ConfigureAwait(continueOnCapturedContext: false);
		string autoToken;
		lock (_stateLock)
		{
			_customTokenMode = custom;
			if (!custom && string.IsNullOrWhiteSpace(_token))
			{
				_token = CreateToken();
			}
			autoToken = _token;
		}
		await _settings.SaveSettingAsync("Mcp_TokenMode", custom ? "custom" : "auto").ConfigureAwait(continueOnCapturedContext: false);
		await _settings.SaveSettingAsync("Mcp_Token", autoToken).ConfigureAwait(continueOnCapturedContext: false);
		RaiseStatusChanged();
		return true;
	}

	public async Task<string?> SaveCustomTokenAsync(string? token)
	{
		await InitializeAsync().ConfigureAwait(continueOnCapturedContext: false);
		string text = (token ?? string.Empty).Trim();
		if (!IsValidToken(text))
		{
			return "Mcp_TokenInvalid".GetLocalized();
		}
		lock (_stateLock)
		{
			_customToken = text;
			_customTokenMode = true;
		}
		await _settings.SaveSettingAsync("Mcp_CustomToken", text).ConfigureAwait(continueOnCapturedContext: false);
		await _settings.SaveSettingAsync("Mcp_TokenMode", "custom").ConfigureAwait(continueOnCapturedContext: false);
		RaiseStatusChanged();
		return null;
	}

	public async Task<string> RegenerateTokenAsync()
	{
		await InitializeAsync().ConfigureAwait(continueOnCapturedContext: false);
		string token = CreateToken();
		lock (_stateLock)
		{
			_token = token;
		}
		await _settings.SaveSettingAsync("Mcp_Token", token).ConfigureAwait(continueOnCapturedContext: false);
		RaiseStatusChanged();
		return token;
	}

	public async Task<(bool Ok, string? Error)> SaveIpFilterAsync(bool enabled, bool allowMode, string? rulesText)
	{
		await InitializeAsync().ConfigureAwait(continueOnCapturedContext: false);
		string text = (rulesText ?? string.Empty).Trim();
		if (!McpIpFilter.TryParse(text, out List<McpIpRule> rules, out List<string> invalid))
		{
			return (Ok: false, Error: string.Format("Mcp_IpRulesInvalid".GetLocalized(), string.Join(", ", invalid)));
		}
		lock (_stateLock)
		{
			_ipFilterEnabled = enabled;
			_ipAllowMode = allowMode;
			_ipRulesText = text;
			_ipRules = rules;
		}
		await _settings.SaveSettingAsync("Mcp_IpFilterEnabled", enabled).ConfigureAwait(continueOnCapturedContext: false);
		await _settings.SaveSettingAsync("Mcp_IpFilterMode", allowMode ? "allow" : "deny").ConfigureAwait(continueOnCapturedContext: false);
		await _settings.SaveSettingAsync("Mcp_IpRules", text).ConfigureAwait(continueOnCapturedContext: false);
		RaiseStatusChanged();
		return (Ok: true, Error: null);
	}

	public async Task SetAuditEnabledAsync(bool enabled)
	{
		await InitializeAsync().ConfigureAwait(continueOnCapturedContext: false);
		Audit.SetEnabled(enabled);
		await _settings.SaveSettingAsync("Mcp_AuditEnabled", enabled).ConfigureAwait(continueOnCapturedContext: false);
		RaiseStatusChanged();
	}

	public bool IsConnectionAllowed(IPAddress? address)
	{
		bool ipFilterEnabled;
		bool ipAllowMode;
		List<McpIpRule> ipRules;
		lock (_stateLock)
		{
			ipFilterEnabled = _ipFilterEnabled;
			ipAllowMode = _ipAllowMode;
			ipRules = _ipRules;
		}
		if (!ipFilterEnabled)
		{
			return true;
		}
		if (address == null)
		{
			return false;
		}
		IPAddress normalized = (address.IsIPv4MappedToIPv6 ? address.MapToIPv4() : address);
		bool flag = ipRules.Any((McpIpRule rule) => rule.Matches(normalized));
		if (!ipAllowMode)
		{
			return !flag;
		}
		if (!flag)
		{
			return IPAddress.IsLoopback(normalized);
		}
		return true;
	}

	public bool IsToolEnabled(string toolId)
	{
		lock (_stateLock)
		{
			bool value;
			return _toolSwitches.TryGetValue(toolId, out value) && value;
		}
	}

	public async Task SaveToolEnabledAsync(string toolId, bool enabled)
	{
		if (!(McpToolCatalog.Find(toolId) == null))
		{
			lock (_stateLock)
			{
				_toolSwitches[toolId] = enabled;
			}
			await _settings.SaveSettingAsync("Mcp_Tool_" + toolId, enabled).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	public bool ValidateToken(string? candidate)
	{
		bool requireAuth;
		string text;
		lock (_stateLock)
		{
			requireAuth = _requireAuth;
			text = (_customTokenMode ? _customToken : _token);
		}
		if (!requireAuth)
		{
			return true;
		}
		if (string.IsNullOrWhiteSpace(candidate) || string.IsNullOrEmpty(text))
		{
			return false;
		}
		byte[] bytes = Encoding.UTF8.GetBytes(text);
		byte[] bytes2 = Encoding.UTF8.GetBytes(candidate.Trim());
		if (bytes.Length == bytes2.Length)
		{
			return CryptographicOperations.FixedTimeEquals(bytes, bytes2);
		}
		return false;
	}

	public static bool IsValidToken(string? token)
	{
		if (string.IsNullOrEmpty(token))
		{
			return false;
		}
		string text = token.Trim();
		int length = text.Length;
		if ((length < 16 || length > 128) ? true : false)
		{
			return false;
		}
		string text2 = text;
		foreach (char c in text2)
		{
			bool flag = !char.IsAsciiLetterOrDigit(c);
			if (flag)
			{
				bool flag2 = ((c == '-' || c == '.' || c == '_') ? true : false);
				flag = !flag2;
			}
			if (flag)
			{
				return false;
			}
		}
		return true;
	}

	public string GetLocalEndpoint()
	{
		return ApiEndpoints.GetMcpLocalEndpointUrl(Port);
	}

	public string GetPrimaryEndpoint()
	{
		List<string> lanAddresses = GetLanAddresses();
		if (lanAddresses.Count <= 0)
		{
			return ApiEndpoints.GetMcpLocalEndpointUrl(Port);
		}
		return ApiEndpoints.GetMcpEndpointUrl(lanAddresses[0], Port);
	}

	private async Task LoadSettingsAsync()
	{
		bool enabled = false;
		int port = 8790;
		string token = string.Empty;
		bool requireAuth = true;
		bool customTokenMode = false;
		string customToken = string.Empty;
		bool ipFilterEnabled = false;
		bool ipAllowMode = true;
		string ipRulesText = string.Empty;
		bool auditEnabled = true;
		try
		{
			object obj = await _settings.ReadSettingAsync("Mcp_Enabled").ConfigureAwait(continueOnCapturedContext: false);
			enabled = obj != null && Convert.ToBoolean(obj);
			object obj2 = await _settings.ReadSettingAsync("Mcp_Port").ConfigureAwait(continueOnCapturedContext: false);
			if (obj2 != null && int.TryParse(obj2.ToString(), out var result) && result >= 1024 && result <= 65535)
			{
				port = result;
			}
			token = (await _settings.ReadSettingAsync("Mcp_Token").ConfigureAwait(continueOnCapturedContext: false))?.ToString() ?? string.Empty;
			object obj3 = await _settings.ReadSettingAsync("Mcp_RequireAuth").ConfigureAwait(continueOnCapturedContext: false);
			requireAuth = obj3 == null || Convert.ToBoolean(obj3);
			customTokenMode = string.Equals((await _settings.ReadSettingAsync("Mcp_TokenMode").ConfigureAwait(continueOnCapturedContext: false))?.ToString(), "custom", StringComparison.OrdinalIgnoreCase);
			customToken = (await _settings.ReadSettingAsync("Mcp_CustomToken").ConfigureAwait(continueOnCapturedContext: false))?.ToString() ?? string.Empty;
			object obj4 = await _settings.ReadSettingAsync("Mcp_IpFilterEnabled").ConfigureAwait(continueOnCapturedContext: false);
			ipFilterEnabled = obj4 != null && Convert.ToBoolean(obj4);
			ipAllowMode = !string.Equals((await _settings.ReadSettingAsync("Mcp_IpFilterMode").ConfigureAwait(continueOnCapturedContext: false))?.ToString(), "deny", StringComparison.OrdinalIgnoreCase);
			ipRulesText = (await _settings.ReadSettingAsync("Mcp_IpRules").ConfigureAwait(continueOnCapturedContext: false))?.ToString() ?? string.Empty;
			object obj5 = await _settings.ReadSettingAsync("Mcp_AuditEnabled").ConfigureAwait(continueOnCapturedContext: false);
			auditEnabled = obj5 == null || Convert.ToBoolean(obj5);
		}
		catch (Exception)
		{
		}
		if (string.IsNullOrWhiteSpace(token))
		{
			token = CreateToken();
			try
			{
				await _settings.SaveSettingAsync("Mcp_Token", token).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (Exception)
			{
			}
		}
		if (customTokenMode && !IsValidToken(customToken))
		{
			customTokenMode = false;
		}
		McpIpFilter.TryParse(ipRulesText, out List<McpIpRule> rules, out List<string> _);
		foreach (McpToolDefinition definition in McpToolCatalog.All)
		{
			bool toolEnabled = true;
			try
			{
				object obj6 = await _settings.ReadSettingAsync("Mcp_Tool_" + definition.Id).ConfigureAwait(continueOnCapturedContext: false);
				toolEnabled = obj6 == null || Convert.ToBoolean(obj6);
			}
			catch (Exception)
			{
			}
			lock (_stateLock)
			{
				_toolSwitches[definition.Id] = toolEnabled;
			}
		}
		lock (_stateLock)
		{
			_enabled = enabled;
			_port = port;
			_token = token;
			_requireAuth = requireAuth;
			_customTokenMode = customTokenMode;
			_customToken = customToken;
			_ipFilterEnabled = ipFilterEnabled;
			_ipAllowMode = ipAllowMode;
			_ipRulesText = ipRulesText;
			_ipRules = rules;
		}
		Audit.SetEnabled(auditEnabled);
	}

	private void SetLastError(string? message)
	{
		lock (_stateLock)
		{
			_lastError = message;
		}
	}

	private void RaiseStatusChanged()
	{
		try
		{
			this.StatusChanged?.Invoke(this, EventArgs.Empty);
		}
		catch (Exception)
		{
		}
	}

	private static string CreateToken()
	{
		Span<byte> obj = stackalloc byte[16];
		RandomNumberGenerator.Fill(obj);
		return Convert.ToHexString(obj).ToLowerInvariant();
	}

	private static List<string> GetLanAddresses()
	{
		List<string> list = new List<string>();
		try
		{
			NetworkInterface[] allNetworkInterfaces = NetworkInterface.GetAllNetworkInterfaces();
			foreach (NetworkInterface networkInterface in allNetworkInterfaces)
			{
				if (networkInterface.OperationalStatus != OperationalStatus.Up)
				{
					continue;
				}
				NetworkInterfaceType networkInterfaceType = networkInterface.NetworkInterfaceType;
				if ((networkInterfaceType == NetworkInterfaceType.Loopback || networkInterfaceType == NetworkInterfaceType.Tunnel) ? true : false)
				{
					continue;
				}
				foreach (UnicastIPAddressInformation unicastAddress in networkInterface.GetIPProperties().UnicastAddresses)
				{
					if (unicastAddress.Address.AddressFamily == AddressFamily.InterNetwork)
					{
						string text = unicastAddress.Address.ToString();
						if (!text.StartsWith("127.", StringComparison.Ordinal) && !text.StartsWith("169.254.", StringComparison.Ordinal) && !list.Contains(text))
						{
							list.Add(text);
						}
					}
				}
			}
		}
		catch (Exception)
		{
		}
		return list;
	}
}
