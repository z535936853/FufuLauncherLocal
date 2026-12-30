using System;
using System.IO;

namespace FufuLauncher.Helpers.Patch;

public static class FufuPatch
{
	private readonly record struct DiffHead(long NewDataSize, long OldDataSize, long CoverCount, long CoverBufSize, long CompressedCoverBufSize, long RleCtrlBufSize, long CompressedRleCtrlBufSize, long RleCodeBufSize, long CompressedRleCodeBufSize, long NewDataDiffSize, long CompressedNewDataDiffSize, long HeadEndPos, long CoverEndPos, int CompressedCount, string CompressType);

	private readonly record struct Cover(long OldPos, long NewPos, long Length);

	private sealed class CoverReader
	{
		private readonly PatchSectionReader _stream;

		private long _coverCount;

		private long _oldPosBack;

		private long _newPosBack;

		public bool IsFinished => _stream.IsFinished;

		public CoverReader(PatchSectionReader stream, long coverCount)
		{
			_stream = stream;
			_coverCount = coverCount;
		}

		public void EnsureFinished()
		{
			if (!IsFinished)
			{
				throw new PatchFormatException("covers not fully consumed");
			}
		}

		public bool ReadCover(out Cover cover)
		{
			if (_coverCount <= 0)
			{
				cover = default(Cover);
				return false;
			}
			_coverCount--;
			bool num = (_stream.PeekByte() & 0x80) != 0;
			long num2 = _stream.ReadVarInt(1);
			long num3 = (num ? (_oldPosBack - num2) : (_oldPosBack + num2));
			long num4 = _stream.ReadVarInt();
			long num5 = _stream.ReadVarInt();
			_newPosBack += num4;
			_oldPosBack = num3 + num5;
			cover = new Cover(num3, _newPosBack, num5);
			_newPosBack += num5;
			return true;
		}
	}

	internal const int CacheSize = 4096;

	internal const int MaxPluginTypeLength = 259;

	private const string VersionMagic = "HDIFF13";

	private const int SignTagBit = 1;

	internal static Action<string>? Diagnostics { get; set; }

	internal static void Diag(string message)
	{
		Diagnostics?.Invoke(message);
	}

	public static long GetDataSize(Stream diff)
	{
		ArgumentNullException.ThrowIfNull(diff, "diff");
		if (!diff.CanSeek)
		{
			throw new ArgumentException("Patch_DiffNotSeekable".GetLocalized(), "diff");
		}
		PatchInput input = new PatchInput(diff);
		try
		{
			return ReadHead(input).NewDataSize;
		}
		catch (PatchFormatException)
		{
			throw new InvalidOperationException("Patch_ReadHeaderFailed".GetLocalized());
		}
	}

	public static bool Merge(Stream source, Stream diff, Stream target)
	{
		return Apply(source, diff, target, null);
	}

	public static bool MergeZstd(Stream source, Stream diff, Stream target)
	{
		return Apply(source, diff, target, ZstdPatchDecompressor.Instance);
	}

	public static Stream CreateSubStream(Stream stream, long offset, long length)
	{
		ArgumentNullException.ThrowIfNull(stream, "stream");
		if (!stream.CanSeek)
		{
			throw new ArgumentException("Patch_DiffNotSeekable".GetLocalized(), "stream");
		}
		return new PatchSubStream(new PatchInput(stream), offset, offset + length);
	}

	private static bool Apply(Stream source, Stream diff, Stream target, IPatchDecompressor? decompressor)
	{
		if (!source.CanSeek || !diff.CanSeek || !target.CanWrite)
		{
			Diag("Apply rejected: stream capability check failed");
			return false;
		}
		string text = "head";
		PatchSectionReader patchSectionReader = null;
		PatchSectionReader patchSectionReader2 = null;
		PatchSectionReader patchSectionReader3 = null;
		PatchSectionReader patchSectionReader4 = null;
		try
		{
			PatchInput patchInput = new PatchInput(diff);
			DiffHead diffHead = ReadHead(patchInput);
			Diag($"head ok: new={diffHead.NewDataSize} old={diffHead.OldDataSize} covers={diffHead.CoverCount} type='{diffHead.CompressType}' compressedCount={diffHead.CompressedCount} headEnd={diffHead.HeadEndPos}");
			if (diffHead.OldDataSize != source.Length)
			{
				Diag($"Apply rejected: oldDataSize {diffHead.OldDataSize} != source length {source.Length}");
				return false;
			}
			if (diffHead.CompressedCount > 0 && (decompressor == null || !decompressor.CanOpen(diffHead.CompressType)))
			{
				Diag("Apply rejected: compressed sections need plugin for '" + diffHead.CompressType + "'");
				return false;
			}
			text = "sections";
			long diffPos = diffHead.HeadEndPos;
			patchSectionReader = CreateSection(patchInput, ref diffPos, diffHead.CoverBufSize, diffHead.CompressedCoverBufSize, decompressor);
			patchSectionReader2 = CreateSection(patchInput, ref diffPos, diffHead.RleCtrlBufSize, diffHead.CompressedRleCtrlBufSize, decompressor);
			patchSectionReader3 = CreateSection(patchInput, ref diffPos, diffHead.RleCodeBufSize, diffHead.CompressedRleCodeBufSize, decompressor);
			patchSectionReader4 = CreateSection(patchInput, ref diffPos, diffHead.NewDataDiffSize, diffHead.CompressedNewDataDiffSize, decompressor);
			Diag($"sections ok: diffPos={diffPos} total={patchInput.Length}");
			if (diffPos != patchInput.Length)
			{
				Diag($"Apply rejected: sections end at {diffPos}, diff length {patchInput.Length}");
				return false;
			}
			text = "apply";
			CoverReader coverReader = new CoverReader(patchSectionReader, diffHead.CoverCount);
			RleDecoder rleDecoder = new RleDecoder(patchSectionReader2, patchSectionReader3);
			PatchOutput patchOutput = new PatchOutput(target, diffHead.NewDataSize);
			ApplyCovers(source, coverReader, patchSectionReader4, rleDecoder, patchOutput, diffHead.NewDataSize);
			bool flag = patchOutput.Written == diffHead.NewDataSize && rleDecoder.IsFinished && coverReader.IsFinished && patchSectionReader4.IsFinished;
			Diag($"apply done: written={patchOutput.Written}/{diffHead.NewDataSize} rleFinished={rleDecoder.IsFinished} coversFinished={coverReader.IsFinished} newDataFinished={patchSectionReader4.IsFinished} ok={flag}");
			return flag;
		}
		catch (PatchFormatException ex)
		{
			Diag("PatchFormatException at step '" + text + "': " + ex.Message);
			return false;
		}
		catch (IOException ex2)
		{
			Diag("IOException at step '" + text + "': " + ex2.Message);
			return false;
		}
		catch (NotSupportedException ex3)
		{
			Diag("NotSupportedException at step '" + text + "': " + ex3.Message);
			return false;
		}
		catch (ObjectDisposedException)
		{
			Diag("ObjectDisposedException at step '" + text + "'");
			return false;
		}
		finally
		{
			patchSectionReader?.Dispose();
			patchSectionReader2?.Dispose();
			patchSectionReader3?.Dispose();
			patchSectionReader4?.Dispose();
		}
	}

	private static DiffHead ReadHead(PatchInput input)
	{
		PatchSectionReader patchSectionReader = PatchSectionReader.CreateRaw(input, 0L, input.Length);
		string text = patchSectionReader.ReadTypeEnd('&');
		if (!string.Equals(text, "HDIFF13", StringComparison.Ordinal))
		{
			throw new PatchFormatException("unexpected magic '" + text + "'");
		}
		string compressType = patchSectionReader.ReadTypeEnd('\0');
		long newDataSize = patchSectionReader.ReadVarInt();
		long oldDataSize = patchSectionReader.ReadVarInt();
		long coverCount = patchSectionReader.ReadVarInt();
		long num = patchSectionReader.ReadVarInt();
		long num2 = patchSectionReader.ReadVarInt();
		long rleCtrlBufSize = patchSectionReader.ReadVarInt();
		long num3 = patchSectionReader.ReadVarInt();
		long rleCodeBufSize = patchSectionReader.ReadVarInt();
		long num4 = patchSectionReader.ReadVarInt();
		long newDataDiffSize = patchSectionReader.ReadVarInt();
		long num5 = patchSectionReader.ReadVarInt();
		long position = patchSectionReader.Position;
		long coverEndPos = position + ((num2 > 0) ? num2 : num);
		int compressedCount = ((num2 > 0) ? 1 : 0) + ((num3 > 0) ? 1 : 0) + ((num4 > 0) ? 1 : 0) + ((num5 > 0) ? 1 : 0);
		return new DiffHead(newDataSize, oldDataSize, coverCount, num, num2, rleCtrlBufSize, num3, rleCodeBufSize, num4, newDataDiffSize, num5, position, coverEndPos, compressedCount, compressType);
	}

	private static PatchSectionReader CreateSection(PatchInput input, ref long diffPos, long rawSize, long compressedSize, IPatchDecompressor? decompressor)
	{
		long num = diffPos;
		long num2 = ((compressedSize > 0) ? compressedSize : rawSize);
		if (num < 0 || num2 < 0 || num + num2 < num || num + num2 > input.Length)
		{
			throw new PatchFormatException("section out of range");
		}
		diffPos = num + num2;
		if (compressedSize > 0)
		{
			return PatchSectionReader.CreateCompressed(decompressor.Open(rawSize, input, num, num + num2), rawSize);
		}
		return PatchSectionReader.CreateRaw(input, num, num + rawSize);
	}

	private static void ApplyCovers(Stream oldData, CoverReader covers, PatchSectionReader newDataDiff, RleDecoder rle, PatchOutput output, long newDataSize)
	{
		long length = oldData.Length;
		long num = 0L;
		byte[] array = new byte[4096];
		int num2 = 0;
		Cover cover;
		while (covers.ReadCover(out cover))
		{
			num2++;
			Diag($"cover {num2}: old={cover.OldPos} new={cover.NewPos} len={cover.Length}");
			if (cover.NewPos < num || cover.Length > newDataSize - cover.NewPos || cover.OldPos > length || cover.Length > length - cover.OldPos)
			{
				throw new PatchFormatException("invalid cover bounds");
			}
			if (num < cover.NewPos)
			{
				long count = cover.NewPos - num;
				newDataDiff.CopyTo(output, count);
				rle.Skip(count);
			}
			long num3 = cover.OldPos;
			long num4 = cover.Length;
			while (num4 > 0)
			{
				int num5 = (int)Math.Min(num4, array.Length);
				ReadExactAt(oldData, num3, array, num5);
				rle.Decode(array, num5);
				output.Write(array, 0, num5);
				num3 += num5;
				num4 -= num5;
			}
			num = cover.NewPos + cover.Length;
		}
		if (num < newDataSize)
		{
			long count2 = newDataSize - num;
			newDataDiff.CopyTo(output, count2);
			rle.Skip(count2);
		}
		output.Flush();
		rle.EnsureFinished();
		covers.EnsureFinished();
		newDataDiff.EnsureFinished();
	}

	private static void ReadExactAt(Stream stream, long position, byte[] buffer, int count)
	{
		stream.Position = position;
		int num;
		for (int i = 0; i < count; i += num)
		{
			num = stream.Read(buffer, i, count - i);
			if (num <= 0)
			{
				throw new PatchFormatException("old file read failed");
			}
		}
	}
}
