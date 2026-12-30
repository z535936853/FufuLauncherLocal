using System;

namespace FufuLauncher.Services.Miyoushe;

internal sealed class MiyousheShopException : Exception
{
	public MiyousheShopException(string message)
		: base(message)
	{
	}
}
