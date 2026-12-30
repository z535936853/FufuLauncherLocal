using System;

namespace FufuLauncher.Services.Security;

internal sealed class CookieVaultException : Exception
{
	public CookieVaultError Error { get; }

	public CookieVaultException(CookieVaultError error, string message)
		: base(message)
	{
		Error = error;
	}

	public CookieVaultException(CookieVaultError error, string message, Exception innerException)
		: base(message, innerException)
	{
		Error = error;
	}
}
