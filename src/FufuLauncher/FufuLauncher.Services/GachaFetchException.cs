using System;

namespace FufuLauncher.Services;

public sealed class GachaFetchException : Exception
{
	public int? ReturnCode { get; }

	public GachaFetchException(string message, int? returnCode)
	{
		ReturnCode = returnCode;
		base._002Ector(message);
	}
}
