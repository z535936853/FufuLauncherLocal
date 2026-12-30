using System.IO;

namespace FufuLauncher.Helpers.Patch;

internal interface IPatchDecompressor
{
	bool CanOpen(string compressType);

	Stream Open(long uncompressedSize, PatchInput diff, long codeBegin, long codeEnd);
}
