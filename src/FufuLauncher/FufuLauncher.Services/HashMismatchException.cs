using System;

namespace FufuLauncher.Services;

public class HashMismatchException : Exception
{
	public HashMismatchException(string message)
		: base(message)
	{
	}

	public HashMismatchException(string message, Exception inner)
		: base(message, inner)
	{
	}
}
