using System;

namespace FufuLauncher.Services.Yae;

internal sealed class YaeInjectionException : Exception
{
	public YaeInjectionException(string message, Exception? inner = null)
		: base(message, inner)
	{
	}
}
