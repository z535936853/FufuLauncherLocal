using System;

namespace FufuLauncher.Services;

public sealed class GachaAuthKeyException : Exception
{
	public int? ReturnCode { get; }

	public bool RequiresReLogin => _003CrequiresReLogin_003EP;

	public GachaAuthKeyException(string message, int? returnCode = null, bool requiresReLogin = false)
	{
		_003CrequiresReLogin_003EP = requiresReLogin;
		ReturnCode = returnCode;
		base._002Ector(message);
	}
}
