using System;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Helpers;
using FufuLauncher.Services.Yae.Proto;

namespace FufuLauncher.Services.Yae;

public static class YaeMetadataService
{
	private static readonly string[] Mirrors = new string[3] { "https://rin.holohat.work/schicksal/metadata", "https://ena-rin.holohat.work//schicksal/metadata", "https://cn-cd-1259389942.file.myqcloud.com/schicksal/metadata" };

	private static readonly HttpClient HttpClient = new HttpClient
	{
		Timeout = TimeSpan.FromSeconds(30.0)
	};

	public static async Task<AchievementInfo> GetMetadataAsync(CancellationToken cancellationToken = default(CancellationToken))
	{
		string text = Path.Combine(AppPaths.CacheDir, "Yae");
		Directory.CreateDirectory(text);
		string binPath = Path.Combine(text, "metadata.bin");
		string etagPath = Path.Combine(text, "metadata.etag");
		string text2 = null;
		string[] mirrors = Mirrors;
		foreach (string url in mirrors)
		{
			try
			{
				byte[] data = DecryptIfNeeded(await FetchWithEtagAsync(url, binPath, etagPath, cancellationToken).ConfigureAwait(continueOnCapturedContext: false));
				return AchievementInfo.Parser.ParseFrom(data);
			}
			catch (Exception ex) when (((ex is HttpRequestException || ex is TaskCanceledException || ex is IOException || ex is SocketException || ex is InvalidDataException) ? 1 : 0) != 0)
			{
				text2 = ex.Message;
			}
		}
		if (File.Exists(binPath))
		{
			try
			{
				byte[] data2 = DecryptIfNeeded(File.ReadAllBytes(binPath));
				return AchievementInfo.Parser.ParseFrom(data2);
			}
			catch (Exception)
			{
			}
		}
		throw new ApplicationException(text2 ?? "Yae_ErrFetchMetadataFailed".GetLocalized());
	}

	public static uint ComputeGameHash(string exePath)
	{
		try
		{
			Span<byte> span = stackalloc byte[65536];
			using FileStream fileStream = File.OpenRead(exePath);
			fileStream.ReadAtLeast(span, 65536, throwOnEndOfStream: false);
			return YaeCrc32.Compute(span);
		}
		catch (IOException)
		{
			return uint.MaxValue;
		}
	}

	public static YaeNativeConfiguration Resolve(AchievementInfo metadata, uint gameHash)
	{
		if (!metadata.NativeConfig.MethodRva.TryGetValue(gameHash, out MethodRvaConfig value))
		{
			throw new ApplicationException(string.Format("Yae_ErrConfigNotFound_Format".GetLocalized(), gameHash));
		}
		return new YaeNativeConfiguration
		{
			StoreCmdId = metadata.NativeConfig.StoreCmdId,
			AchievementCmdId = metadata.NativeConfig.AchievementCmdId,
			DoCmd = value.DoCmd,
			UpdateNormalProperty = value.UpdateNormalProp,
			NewString = value.NewString,
			FindGameObject = value.FindGameObject,
			EventSystemUpdate = value.EventSystemUpdate,
			SimulatePointerClick = value.SimulatePointerClick,
			ToInt32 = value.ToInt32,
			TcpStatePtr = value.TcpStatePtr,
			SharedInfoPtr = value.SharedInfoPtr,
			Decompress = value.Decompress
		};
	}

	private static async Task<byte[]> FetchWithEtagAsync(string url, string binPath, string etagPath, CancellationToken cancellationToken)
	{
		byte[] array = ((!File.Exists(binPath)) ? Array.Empty<byte>() : (await File.ReadAllBytesAsync(binPath, cancellationToken).ConfigureAwait(continueOnCapturedContext: false)));
		byte[] cached = array;
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, url);
		if (File.Exists(etagPath))
		{
			HttpRequestHeaders headers = request.Headers;
			headers.TryAddWithoutValidation("If-None-Match", await File.ReadAllTextAsync(etagPath, cancellationToken).ConfigureAwait(continueOnCapturedContext: false));
		}
		using HttpResponseMessage response = await HttpClient.SendAsync(request, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		if (response.StatusCode == HttpStatusCode.NotModified && cached.Length != 0)
		{
			return cached;
		}
		response.EnsureSuccessStatusCode();
		byte[] bytes = await response.Content.ReadAsByteArrayAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		string text = response.Headers.ETag?.Tag;
		if (text != null)
		{
			await File.WriteAllTextAsync(etagPath, text, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		await File.WriteAllBytesAsync(binPath, bytes, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		return bytes;
	}

	private static byte[] DecryptIfNeeded(byte[] data)
	{
		if (data.Length < 52 || BitConverter.ToUInt32(data, 0) != 944130375)
		{
			return data;
		}
		uint seed = BitConverter.ToUInt32(data, 44) ^ 0x1919810;
		uint num = BitConverter.ToUInt32(data, 48) - 840053810;
		Span<byte> span = data.AsSpan().Slice(52);
		byte[] array = new byte[4096];
		new Random((int)seed).NextBytes(array);
		for (int i = 0; i < span.Length; i++)
		{
			span[i] ^= array[i % 4096];
		}
		using MemoryStream memoryStream = new MemoryStream();
		using (MemoryStream stream = new MemoryStream(span.ToArray()))
		{
			using BrotliStream brotliStream = new BrotliStream(stream, CompressionMode.Decompress);
			brotliStream.CopyTo(memoryStream);
		}
		byte[] array2 = memoryStream.ToArray();
		if (YaeCrc32.Compute(array2) != num)
		{
			throw new InvalidDataException("Yae_ErrMetadataDecryptFailed".GetLocalized());
		}
		return array2;
	}
}
