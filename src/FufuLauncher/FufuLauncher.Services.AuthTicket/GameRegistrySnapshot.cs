using System;
using Microsoft.Win32;

namespace FufuLauncher.Services.AuthTicket;

public sealed class GameRegistrySnapshot
{
	private const string CnRegistryKey = "HKEY_CURRENT_USER\\Software\\miHoYo\\原神";

	private const string CnRegistryValue = "MIHOYOSDK_ADL_PROD_CN_h3123967166";

	private const string OsRegistryKey = "HKEY_CURRENT_USER\\Software\\miHoYo\\Genshin Impact";

	private const string OsRegistryValue = "MIHOYOSDK_ADL_PROD_OVERSEA_h1158948810";

	private byte[]? _snapshot;

	private string? _keyName;

	private string? _valueName;

	public bool HasSnapshot
	{
		get
		{
			byte[] snapshot = _snapshot;
			if (snapshot != null)
			{
				return snapshot.Length > 0;
			}
			return false;
		}
	}

	public void TakeSnapshot(bool isOversea)
	{
		_keyName = (isOversea ? "HKEY_CURRENT_USER\\Software\\miHoYo\\Genshin Impact" : "HKEY_CURRENT_USER\\Software\\miHoYo\\原神");
		_valueName = (isOversea ? "MIHOYOSDK_ADL_PROD_OVERSEA_h1158948810" : "MIHOYOSDK_ADL_PROD_CN_h3123967166");
		try
		{
			_snapshot = Registry.GetValue(_keyName, _valueName, null) as byte[];
		}
		catch (Exception)
		{
			_snapshot = null;
		}
	}

	public void RestoreSnapshot()
	{
		if (_keyName == null || _valueName == null || _snapshot == null || _snapshot.Length == 0)
		{
			return;
		}
		try
		{
			Registry.SetValue(_keyName, _valueName, _snapshot, RegistryValueKind.Binary);
		}
		catch (Exception)
		{
		}
		finally
		{
			_snapshot = null;
			_keyName = null;
			_valueName = null;
		}
	}
}
