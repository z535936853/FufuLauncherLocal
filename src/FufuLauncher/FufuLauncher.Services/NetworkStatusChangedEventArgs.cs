using System;

namespace FufuLauncher.Services;

public class NetworkStatusChangedEventArgs : EventArgs
{
	public bool IsNetworkLost { get; }

	public bool IsProxyNewlyEnabled { get; }

	public NetworkStatusChangedEventArgs(bool isNetworkLost, bool isProxyNewlyEnabled)
	{
		IsNetworkLost = isNetworkLost;
		IsProxyNewlyEnabled = isProxyNewlyEnabled;
	}
}
