using System;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Messaging;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using FufuLauncher.Messages;

namespace FufuLauncher.Services;

public class ConstraintService
{
	public const string ActiveSettingKey = "ConstraintActive";

	public const string ForcedSettingKey = "ConstraintForced";

	public const string PreviousLightweightModeKey = "ConstraintPreviousLightweightMode";

	public const string IgnoreSettingKey = "IgnoreConstraintRestrictions";

	private const int RequestTimeoutSeconds = 15;

	private static readonly HttpClient Http = new HttpClient
	{
		Timeout = TimeSpan.FromSeconds(15.0)
	};

	private readonly ILocalSettingsService _localSettings;

	private readonly LightweightPluginService _lightweightPlugin;

	private readonly IPluginUpdateService _pluginUpdateService;

	private readonly SemaphoreSlim _refreshGate = new SemaphoreSlim(1, 1);

	private readonly object _stateLock = new object();

	private bool _policyActive;

	private bool _forced;

	private bool _ignoreRestrictions;

	public bool IsRestricted
	{
		get
		{
			lock (_stateLock)
			{
				return _policyActive && !_ignoreRestrictions;
			}
		}
	}

	public bool IgnoreRestrictions
	{
		get
		{
			lock (_stateLock)
			{
				return _ignoreRestrictions;
			}
		}
	}

	public string BlockMessage => "Constraint_BlockedDefault".GetLocalized();

	private bool IsForced
	{
		get
		{
			lock (_stateLock)
			{
				return _forced;
			}
		}
	}

	private bool IsPolicyActive
	{
		get
		{
			lock (_stateLock)
			{
				return _policyActive;
			}
		}
	}

	public ConstraintService(ILocalSettingsService localSettings, LightweightPluginService lightweightPlugin, IPluginUpdateService pluginUpdateService)
	{
		_localSettings = localSettings;
		_lightweightPlugin = lightweightPlugin;
		_pluginUpdateService = pluginUpdateService;
	}

	public async Task InitializeAsync()
	{
		bool active = false;
		bool forced = false;
		bool ignore = false;
		try
		{
			object obj = await _localSettings.ReadSettingAsync("ConstraintActive");
			active = obj != null && Convert.ToBoolean(obj);
			object obj2 = await _localSettings.ReadSettingAsync("ConstraintForced");
			forced = obj2 != null && Convert.ToBoolean(obj2);
			object obj3 = await _localSettings.ReadSettingAsync("IgnoreConstraintRestrictions");
			ignore = obj3 != null && Convert.ToBoolean(obj3);
		}
		catch (Exception)
		{
		}
		lock (_stateLock)
		{
			_policyActive = active;
			_forced = forced;
			_ignoreRestrictions = ignore;
		}
		if (IsRestricted)
		{
			await MarkForcedAsync();
			await ApplyRestrictionAsync(installIfMissing: false);
			return;
		}
		bool flag = forced;
		if (flag)
		{
			flag = await RestoreForcedModeAsync(reinstallMainPlugin: false);
		}
		if (flag)
		{
			Task.Run(async () => await _pluginUpdateService.InstallOrUpdateMainPluginAsync());
		}
	}

	public void TriggerBackgroundRefresh()
	{
		Task.Run((Func<Task?>)RefreshAsync);
	}

	public async Task RefreshAsync()
	{
		if (!(await _refreshGate.WaitAsync(0)))
		{
			return;
		}
		try
		{
			bool? flag = await FetchStatusAsync();
			if (flag.HasValue)
			{
				await ApplyAsync(flag.Value);
			}
		}
		catch (Exception)
		{
		}
		finally
		{
			_refreshGate.Release();
		}
	}

	public async Task SetIgnoreRestrictionsAsync(bool value)
	{
		bool wasRestricted = IsRestricted;
		lock (_stateLock)
		{
			if (_ignoreRestrictions == value)
			{
				return;
			}
			_ignoreRestrictions = value;
		}
		await _localSettings.SaveSettingAsync("IgnoreConstraintRestrictions", value);
		if (value)
		{
			if (IsForced)
			{
				await RestoreForcedModeAsync(reinstallMainPlugin: true);
			}
			if (wasRestricted)
			{
				NotifyStateChanged();
			}
			return;
		}
		if (IsPolicyActive)
		{
			await MarkForcedAsync();
			await ApplyRestrictionAsync(installIfMissing: true);
			await GetBlockMessageAsync();
			NotifyStateChanged();
		}
		await RefreshAsync();
	}

	public Task<string> GetBlockMessageAsync()
	{
		return Task.FromResult(BlockMessage);
	}

	private async Task ApplyAsync(bool status)
	{
		bool wasRestricted = IsRestricted;
		if (status)
		{
			if (PersistPolicyActive(value: true))
			{
				await _localSettings.SaveSettingAsync("ConstraintActive", value: true);
			}
			if (!IgnoreRestrictions)
			{
				await MarkForcedAsync();
				await ApplyRestrictionAsync(installIfMissing: true);
				await GetBlockMessageAsync();
				if (!wasRestricted)
				{
					NotifyStateChanged();
					WeakReferenceMessenger.Default.Send(new NotificationMessage("Constraint_BlockedTitle".GetLocalized(), "Constraint_AutoApplied".GetLocalized(), NotificationType.Warning, 6000));
				}
			}
		}
		else
		{
			if (PersistPolicyActive(value: false))
			{
				await _localSettings.SaveSettingAsync("ConstraintActive", value: false);
			}
			if (IsForced)
			{
				await RestoreForcedModeAsync(reinstallMainPlugin: true);
			}
			if (wasRestricted)
			{
				NotifyStateChanged();
			}
		}
	}

	private bool PersistPolicyActive(bool value)
	{
		lock (_stateLock)
		{
			if (_policyActive == value)
			{
				return false;
			}
			_policyActive = value;
			return true;
		}
	}

	private async Task MarkForcedAsync()
	{
		if (IsForced)
		{
			return;
		}
		await _localSettings.SaveSettingAsync("ConstraintPreviousLightweightMode", _lightweightPlugin.IsLightweightMode);
		await _localSettings.SaveSettingAsync("ConstraintForced", value: true);
		lock (_stateLock)
		{
			_forced = true;
		}
	}

	private async Task<bool> RestoreForcedModeAsync(bool reinstallMainPlugin)
	{
		bool previousWasLightweight = false;
		try
		{
			object obj = await _localSettings.ReadSettingAsync("ConstraintPreviousLightweightMode");
			previousWasLightweight = obj != null && Convert.ToBoolean(obj);
		}
		catch (Exception)
		{
		}
		bool restoredStandardMode = false;
		if (!previousWasLightweight)
		{
			restoredStandardMode = true;
			await _lightweightPlugin.SetLightweightModeAsync(enabled: false);
			LightweightPluginService.RemoveOrDisableLitePlugin();
			bool flag = reinstallMainPlugin;
			if (flag)
			{
				flag = await _pluginUpdateService.InstallOrUpdateMainPluginAsync();
			}
			if (!flag)
			{
				LightweightPluginService.TryEnableMainPlugin();
			}
		}
		await _localSettings.SaveSettingAsync("ConstraintForced", value: false);
		lock (_stateLock)
		{
			_forced = false;
			return restoredStandardMode;
		}
	}

	private async Task ApplyRestrictionAsync(bool installIfMissing)
	{
		try
		{
			if (!File.Exists(LightweightPluginService.LitePluginDllPath) && !LightweightPluginService.TryEnableLitePlugin() && !LightweightPluginService.IsLitePluginInstalled && installIfMissing && LocalFiles.HasOnlineStore)
			{
				await _lightweightPlugin.InstallOrUpdateLitePluginAsync();
			}
		}
		catch (Exception)
		{
		}
		LightweightPluginService.DisableMainPluginIfPresent();
		if (!_lightweightPlugin.IsLightweightMode)
		{
			await _lightweightPlugin.SetLightweightModeAsync(enabled: true);
		}
	}

	private void NotifyStateChanged()
	{
		WeakReferenceMessenger.Default.Send(new ConstraintStateChangedMessage(IsRestricted));
	}

	private static async Task<bool?> FetchStatusAsync()
	{
		string text = await FetchJsonAsync("offline://desktop/constraint.json");
		return string.IsNullOrEmpty(text) ? ((bool?)null) : ParseStatus(text);
	}

	private static async Task<string> FetchJsonAsync(string url)
	{
		try
		{
			return await LocalFiles.ReadAsync("constraint.json");
		}
		catch (Exception)
		{
			return string.Empty;
		}
	}

	private static bool? ParseStatus(string json)
	{
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(json);
			JsonElement rootElement = jsonDocument.RootElement;
			if (!rootElement.TryGetProperty("Status", out var value) && !rootElement.TryGetProperty("status", out value))
			{
				return null;
			}
			bool result;
			int value2;
			return value.ValueKind switch
			{
				JsonValueKind.True => true, 
				JsonValueKind.False => false, 
				JsonValueKind.String => bool.TryParse(value.GetString(), out result) && result, 
				JsonValueKind.Number => value.TryGetInt32(out value2) && value2 != 0, 
				_ => false, 
			};
		}
		catch (Exception)
		{
			return null;
		}
	}
}
