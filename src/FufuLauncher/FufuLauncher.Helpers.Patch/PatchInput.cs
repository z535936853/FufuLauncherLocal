using System.IO;

namespace FufuLauncher.Helpers.Patch;

internal sealed class PatchInput
{
	private readonly Stream _stream;

	public long Length { get; }

	public PatchInput(Stream stream)
	{
		_stream = stream;
		Length = stream.Length;
	}

	public int Read(long position, byte[] buffer, int offset, int count)
	{
		_stream.Position = position;
		int i;
		int num;
		for (i = 0; i < count; i += num)
		{
			num = _stream.Read(buffer, offset + i, count - i);
			if (num <= 0)
			{
				break;
			}
		}
		return i;
	}
}
