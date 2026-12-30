using System;
using System.Net.NetworkInformation;
using System.Threading.Tasks;
using Microsoft.UI.Xaml;
using Microsoft.Win32;

namespace FufuLauncher.Services;

public class NetworkMonitorService
{
	private readonly DispatcherTimer _networkCheckTimer;

	private bool? _lastNetworkAvailable;

	private bool? _lastProxyEnabled;

	private bool _isChecking;

	public bool IsEnabled => _networkCheckTimer.IsEnabled;

	public event EventHandler<NetworkStatusChangedEventArgs>? NetworkStatusChanged;

	public NetworkMonitorService()
	{
		_networkCheckTimer = new DispatcherTimer
		{
			Interval = TimeSpan.FromSeconds(15.0)
		};
		_networkCheckTimer.Tick += async delegate
		{
			await CheckNetworkAndProxyStatusAsync();
		};
	}

	public void Start()
	{
		_networkCheckTimer.Start();
	}

	public void Stop()
	{
		_networkCheckTimer.Stop();
	}

	public async Task CheckNetworkAndProxyStatusAsync()
	{
		if (_isChecking)
		{
			return;
		}
		_isChecking = true;
		try
		{
			bool isNetworkAvailable = NetworkInterface.GetIsNetworkAvailable();
			bool flag = isNetworkAvailable && IsSystemProxyEnabled();
			bool flag2 = !isNetworkAvailable && (!_lastNetworkAvailable.HasValue || _lastNetworkAvailable == true);
			bool flag3 = isNetworkAvailable && flag && (!_lastProxyEnabled.HasValue || _lastProxyEnabled == false);
			if (flag2 || flag3)
			{
				this.NetworkStatusChanged?.Invoke(this, new NetworkStatusChangedEventArgs(flag2, flag3));
			}
			_lastNetworkAvailable = isNetworkAvailable;
			_lastProxyEnabled = flag;
		}
		finally
		{
			_isChecking = false;
		}
		await Task.CompletedTask;
	}

	private static bool IsSystemProxyEnabled()
	{
		using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Internet Settings");
		return registryKey?.GetValue("ProxyEnable") is int num && num != 0;
	}
}
