using System;
using System.IO;

namespace FufuLauncher.Helpers.Patch;

internal sealed class PatchSubStream : Stream
{
	private readonly PatchInput _input;

	private readonly long _begin;

	private readonly long _end;

	private long _position;

	public override bool CanRead => true;

	public override bool CanSeek => true;

	public override bool CanWrite => false;

	public override long Length => _end - _begin;

	public override long Position
	{
		get
		{
			return _position - _begin;
		}
		set
		{
			Seek(value, SeekOrigin.Begin);
		}
	}

	public PatchSubStream(PatchInput input, long begin, long end)
	{
		_input = input;
		_begin = begin;
		_position = begin;
		_end = end;
	}

	public override void Flush()
	{
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		long num = _end - _position;
		if (num <= 0)
		{
			return 0;
		}
		int count2 = (int)Math.Min(num, count);
		int num2 = _input.Read(_position, buffer, offset, count2);
		if (num2 <= 0)
		{
			return 0;
		}
		_position += num2;
		return num2;
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		_position = Math.Clamp(origin switch
		{
			SeekOrigin.Begin => _begin + offset, 
			SeekOrigin.Current => _position + offset, 
			SeekOrigin.End => _end + offset, 
			_ => throw new ArgumentOutOfRangeException("origin"), 
		}, _begin, _end);
		return _position - _begin;
	}

	public override void SetLength(long value)
	{
		throw new NotSupportedException();
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
		throw new NotSupportedException();
	}
}
