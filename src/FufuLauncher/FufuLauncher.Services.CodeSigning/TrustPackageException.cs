using System;

namespace FufuLauncher.Services.CodeSigning;

public sealed class TrustPackageException : Exception
{
	public TrustPackageException(string message)
		: base(message)
	{
	}
}
