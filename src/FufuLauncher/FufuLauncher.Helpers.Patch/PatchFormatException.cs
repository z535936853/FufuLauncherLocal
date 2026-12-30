using System;

namespace FufuLauncher.Helpers.Patch;

internal sealed class PatchFormatException : Exception
{
	public PatchFormatException()
	{
	}

	public PatchFormatException(string message)
		: base(message)
	{
	}
}
