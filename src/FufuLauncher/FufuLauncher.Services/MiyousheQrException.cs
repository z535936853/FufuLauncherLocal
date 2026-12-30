using System;

namespace FufuLauncher.Services;

internal sealed class MiyousheQrException(string resourceKey, int? code = null) : Exception(resourceKey)
{
	internal string ResourceKey { get; } = resourceKey;

	internal int? Code { get; } = code;
}
