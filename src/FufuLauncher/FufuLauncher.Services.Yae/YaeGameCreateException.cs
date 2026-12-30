using System;

namespace FufuLauncher.Services.Yae;

internal sealed class YaeGameCreateException : Exception
{
	public YaeGameCreateException(string message)
		: base(message)
	{
	}
}
