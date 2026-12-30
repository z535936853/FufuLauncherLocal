using System;
using System.IO;

namespace FufuLauncher.Helpers.Patch;

internal sealed class PatchOutput
{
	private readonly Stream _target;

	private readonly byte[] _cache = new byte[4096];

	private int _cacheCur;

	private long _written;

	public long TargetSize { get; }

	public long Written => _written;

	public PatchOutput(Stream target, long targetSize)
	{
		_target = target;
		TargetSize = targetSize;
	}

	public void Write(byte[] data, int offset, int count)
	{
		while (count > 0)
		{
			int cacheCur = _cacheCur;
			if (count >= _cache.Length && cacheCur == 0)
			{
				_target.Write(data, offset, count);
				_written += count;
				break;
			}
			int num = Math.Min(_cache.Length - cacheCur, count);
			Buffer.BlockCopy(data, offset, _cache, cacheCur, num);
			_cacheCur = cacheCur + num;
			offset += num;
			count -= num;
			if (_cacheCur == _cache.Length)
			{
				Flush();
			}
		}
	}

	public void Flush()
	{
		if (_cacheCur > 0)
		{
			_target.Write(_cache, 0, _cacheCur);
			_written += _cacheCur;
			_cacheCur = 0;
		}
	}
}
