using System;

namespace FufuLauncher.Helpers.Patch;

internal sealed class RleDecoder
{
	private const int TypeBits = 2;

	private readonly PatchSectionReader _ctrl;

	private readonly PatchSectionReader _code;

	private readonly byte[] _scratch = new byte[4096];

	private long _memSetLength;

	private byte _memSetValue;

	private long _memCopyLength;

	public bool IsFinished
	{
		get
		{
			if (_memSetLength == 0L && _memCopyLength == 0L && _ctrl.IsFinished)
			{
				return _code.IsFinished;
			}
			return false;
		}
	}

	public RleDecoder(PatchSectionReader ctrl, PatchSectionReader code)
	{
		_ctrl = ctrl;
		_code = code;
	}

	public void EnsureFinished()
	{
		if (!IsFinished)
		{
			throw new PatchFormatException($"rle not finished: memSet={_memSetLength} memCopy={_memCopyLength} ctrlFinished={_ctrl.IsFinished} codeFinished={_code.IsFinished}");
		}
	}

	public void Decode(byte[] dst, int count)
	{
		int num = 0;
		int num2 = count;
		while (num2 > 0)
		{
			EnsureData();
			if (_memSetLength > 0)
			{
				int num3 = (int)Math.Min(_memSetLength, num2);
				if (_memSetValue != 0)
				{
					for (int i = 0; i < num3; i++)
					{
						dst[num + i] += _memSetValue;
					}
				}
				num += num3;
				num2 -= num3;
				_memSetLength -= num3;
			}
			else if (_memCopyLength > 0)
			{
				int num4 = (int)Math.Min(Math.Min(_memCopyLength, num2), _scratch.Length);
				_code.CopyTo(_scratch, 0, num4);
				for (int j = 0; j < num4; j++)
				{
					dst[num + j] += _scratch[j];
				}
				num += num4;
				num2 -= num4;
				_memCopyLength -= num4;
			}
		}
	}

	public void Skip(long count)
	{
		long num = count;
		while (num > 0)
		{
			EnsureData();
			if (_memSetLength > 0)
			{
				long num2 = Math.Min(_memSetLength, num);
				_memSetLength -= num2;
				num -= num2;
			}
			else if (_memCopyLength > 0)
			{
				long num3 = Math.Min(Math.Min(_memCopyLength, num), _scratch.Length);
				_code.Skip(num3);
				_memCopyLength -= num3;
				num -= num3;
			}
		}
	}

	private void EnsureData()
	{
		while (_memSetLength == 0L && _memCopyLength == 0L && !_ctrl.IsFinished)
		{
			byte b = _ctrl.PeekByte();
			int num = b >> 6;
			long num2 = _ctrl.ReadVarInt(2) + 1;
			FufuPatch.Diag($"rle entry: type={num} length={num2} ctrl={b:X2}");
			switch (num)
			{
			case 0:
				_memSetLength = num2;
				_memSetValue = 0;
				break;
			case 1:
				_memSetLength = num2;
				_memSetValue = byte.MaxValue;
				break;
			case 2:
				_memSetLength = num2;
				_memSetValue = _code.ReadByteValue();
				break;
			case 3:
				_memCopyLength = num2;
				break;
			default:
				throw new PatchFormatException($"invalid rle type {num}");
			}
		}
		if (_memSetLength == 0L && _memCopyLength == 0L)
		{
			throw new PatchFormatException("rle stream exhausted");
		}
	}
}
