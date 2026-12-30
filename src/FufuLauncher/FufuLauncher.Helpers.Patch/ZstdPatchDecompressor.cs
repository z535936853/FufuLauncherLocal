using System;
using System.IO;
using ZstdSharp;

namespace FufuLauncher.Helpers.Patch;

internal sealed class ZstdPatchDecompressor : IPatchDecompressor
{
	public static readonly ZstdPatchDecompressor Instance = new ZstdPatchDecompressor();

	private ZstdPatchDecompressor()
	{
	}

	public bool CanOpen(string compressType)
	{
		return string.Equals(compressType, "zstd", StringComparison.Ordinal);
	}

	public Stream Open(long uncompressedSize, PatchInput diff, long codeBegin, long codeEnd)
	{
		return new DecompressionStream(new PatchSubStream(diff, codeBegin, codeEnd));
	}
}
