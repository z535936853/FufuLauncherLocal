using System;

namespace FufuLauncher.Services;

public class SecurityViolationException : Exception
{
	public SecurityViolationException(string message)
		: base(message)
	{
	}
}
