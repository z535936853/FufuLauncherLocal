using System;
using System.IO;
using System.IO.Hashing;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;

namespace FufuLauncher.Helpers;

public static class HashUtility
{
	public static string Md5File(string filepath)
	{
		using MD5 mD = MD5.Create();
		using FileStream inputStream = new FileStream(filepath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
		return BitConverter.ToString(mD.ComputeHash(inputStream)).Replace("-", "").ToLowerInvariant();
	}

	public static async Task<string> Md5FileAsync(string filepath, CancellationToken token = default(CancellationToken))
	{
		using MD5 md5 = MD5.Create();
		using FileStream stream = new FileStream(filepath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
		return BitConverter.ToString(await md5.ComputeHashAsync(stream, token).ConfigureAwait(continueOnCapturedContext: false)).Replace("-", "").ToLowerInvariant();
	}

	public static string Md5Bytes(byte[] data)
	{
		using MD5 mD = MD5.Create();
		return BitConverter.ToString(mD.ComputeHash(data)).Replace("-", "").ToLowerInvariant();
	}

	public static string XxHash64Hex(Stream stream)
	{
		XxHash64 xxHash = new XxHash64();
		byte[] array = new byte[81920];
		while (true)
		{
			int num = stream.Read(array, 0, array.Length);
			if (num <= 0)
			{
				break;
			}
			xxHash.Append(array.AsSpan(0, num));
		}
		return BitConverter.ToString(xxHash.GetCurrentHash()).Replace("-", "").ToLowerInvariant();
	}

	public static async Task<string> XxHash64HexAsync(Stream stream, CancellationToken token = default(CancellationToken))
	{
		XxHash64 algorithm = new XxHash64();
		byte[] buffer = new byte[81920];
		while (true)
		{
			int num = await stream.ReadAsync(buffer, token).ConfigureAwait(continueOnCapturedContext: false);
			if (num <= 0)
			{
				break;
			}
			algorithm.Append(buffer.AsSpan(0, num));
		}
		return BitConverter.ToString(algorithm.GetCurrentHash()).Replace("-", "").ToLowerInvariant();
	}
}
