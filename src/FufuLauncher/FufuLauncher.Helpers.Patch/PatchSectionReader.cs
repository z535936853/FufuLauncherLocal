using System;
using System.IO;
using System.Text;
using System.Threading;

namespace FufuLauncher.Helpers.Patch;

internal sealed class PatchSectionReader : IDisposable
{
	private readonly PatchInput? _diff;

	private readonly Stream? _decompressSource;

	private long _streamPos;

	private readonly long _streamEnd;

	private readonly byte[] _cache = new byte[4096];

	private int _cacheBegin;

	private int _cacheEnd;

	private int _disposed;

	public bool IsFinished => LeaveSize == 0;

	public long Position => _streamPos - (_cacheEnd - _cacheBegin);

	private long LeaveSize => _streamEnd - _streamPos + (_cacheEnd - _cacheBegin);

	private PatchSectionReader(PatchInput? diff, Stream? decompressSource, long streamPos, long streamEnd)
	{
		_diff = diff;
		_decompressSource = decompressSource;
		_streamPos = streamPos;
		_streamEnd = streamEnd;
		_cacheBegin = _cache.Length;
		_cacheEnd = _cache.Length;
	}

	public static PatchSectionReader CreateRaw(PatchInput diff, long begin, long end)
	{
		return new PatchSectionReader(diff, null, begin, end);
	}

	public static PatchSectionReader CreateCompressed(Stream decompressSource, long uncompressedSize)
	{
		return new PatchSectionReader(null, decompressSource, 0L, uncompressedSize);
	}

	public void EnsureFinished()
	{
		if (!IsFinished)
		{
			throw new PatchFormatException("section not fully consumed");
		}
	}

	private bool UpdateCache()
	{
		long num = _streamEnd - _streamPos;
		int num2 = _cacheBegin;
		if (num2 > num)
		{
			num2 = (int)num;
		}
		if (num2 == 0)
		{
			return true;
		}
		if (_cacheEnd > _cacheBegin)
		{
			Buffer.BlockCopy(_cache, _cacheBegin, _cache, _cacheBegin - num2, _cacheEnd - _cacheBegin);
		}
		if (!ReadSource(_streamPos, _cache, _cacheEnd - num2, num2))
		{
			return false;
		}
		_cacheBegin -= num2;
		_streamPos += num2;
		return true;
	}

	private bool ReadSource(long position, byte[] buffer, int offset, int count)
	{
		if (_diff != null)
		{
			return _diff.Read(position, buffer, offset, count) == count;
		}
		int num;
		for (int i = 0; i < count; i += num)
		{
			num = _decompressSource.Read(buffer, offset + i, count - i);
			if (num <= 0)
			{
				return false;
			}
		}
		return true;
	}

	private bool EnsureCached(int need)
	{
		if (_cacheEnd - _cacheBegin >= need)
		{
			return true;
		}
		if (!UpdateCache())
		{
			FufuPatch.Diag($"EnsureCached failed: need={need} cached={_cacheEnd - _cacheBegin} leave={LeaveSize}");
			return false;
		}
		return _cacheEnd - _cacheBegin >= need;
	}

	public byte PeekByte()
	{
		if (!EnsureCached(1))
		{
			throw new PatchFormatException("stream exhausted or read failed");
		}
		return _cache[_cacheBegin];
	}

	public byte ReadByteValue()
	{
		if (!EnsureCached(1))
		{
			throw new PatchFormatException("stream exhausted or read failed");
		}
		return _cache[_cacheBegin++];
	}

	public long ReadVarInt(int tagBit = 0)
	{
		int num = 7 - tagBit;
		int num2 = (1 << num) - 1;
		int num3 = 1 << num;
		byte b = ReadByteValue();
		long num4 = b & num2;
		if ((b & num3) != 0)
		{
			do
			{
				if (num4 >> 57 != 0L)
				{
					throw new PatchFormatException("varint overflow");
				}
				b = ReadByteValue();
				num4 = (num4 << 7) | (uint)(b & 0x7F);
			}
			while ((b & 0x80) != 0);
		}
		return num4;
	}

	public string ReadTypeEnd(char endTag)
	{
		int num = 260;
		long leaveSize = LeaveSize;
		if (num > leaveSize)
		{
			num = (int)leaveSize;
		}
		if (!EnsureCached(num))
		{
			throw new PatchFormatException("type string truncated");
		}
		for (int i = 0; i < num; i++)
		{
			if (_cache[_cacheBegin + i] == endTag)
			{
				string result = Encoding.ASCII.GetString(_cache, _cacheBegin, i);
				_cacheBegin += i + 1;
				return result;
			}
		}
		throw new PatchFormatException("type string terminator not found");
	}

	public void CopyTo(PatchOutput output, long count)
	{
		while (count > 0)
		{
			int num = (int)Math.Min(count, _cache.Length);
			if (!EnsureCached(num))
			{
				throw new PatchFormatException("stream exhausted or read failed");
			}
			output.Write(_cache, _cacheBegin, num);
			_cacheBegin += num;
			count -= num;
		}
	}

	public void CopyTo(byte[] dst, int offset, long count)
	{
		while (count > 0)
		{
			int num = (int)Math.Min(count, _cache.Length);
			if (!EnsureCached(num))
			{
				throw new PatchFormatException("stream exhausted or read failed");
			}
			Buffer.BlockCopy(_cache, _cacheBegin, dst, offset, num);
			offset += num;
			_cacheBegin += num;
			count -= num;
		}
	}

	public void Skip(long count)
	{
		while (count > 0)
		{
			int num = (int)Math.Min(count, _cache.Length);
			if (!EnsureCached(num))
			{
				throw new PatchFormatException("stream exhausted or read failed");
			}
			_cacheBegin += num;
			count -= num;
		}
	}

	public void Dispose()
	{
		if (Interlocked.Exchange(ref _disposed, 1) == 0)
		{
			((IDisposable)_decompressSource)?.Dispose();
		}
	}
}
