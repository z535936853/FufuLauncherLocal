using System;
using System.Buffers.Binary;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using FufuLauncher.Helpers;

namespace FufuLauncher.Services.Security;

internal static class CookieVault
{
	private readonly record struct CookieKey(byte[] KeyBytes, byte[] KeyId);

	private sealed class ParsedKeyFile
	{
		public byte Version { get; init; }

		public byte[] KeyId { get; init; } = Array.Empty<byte>();

		public byte[]? DpapiBlob { get; set; }

		public byte[]? HwidNonce { get; set; }

		public byte[]? HwidTag { get; set; }

		public byte[]? HwidCipher { get; set; }

		public void Clear()
		{
			if (DpapiBlob != null)
			{
				CryptographicOperations.ZeroMemory(DpapiBlob);
			}
			if (HwidNonce != null)
			{
				CryptographicOperations.ZeroMemory(HwidNonce);
			}
			if (HwidTag != null)
			{
				CryptographicOperations.ZeroMemory(HwidTag);
			}
			if (HwidCipher != null)
			{
				CryptographicOperations.ZeroMemory(HwidCipher);
			}
		}
	}

	internal const string FormatName = "FufuLauncher.CookieVault";

	private const int FormatVersion = 1;

	private const string AlgorithmName = "AES-256-GCM";

	private const string KeyProtectionName = "DPAPI";

	private const string IntermediateKeyProtectionName = "DPAPI+HWID";

	private const string LegacyKeyProtectionName = "DPAPI-CurrentUser";

	private const int KeySize = 32;

	private const int KeyIdSize = 8;

	private const int NonceSize = 12;

	private const int TagSize = 16;

	private const int LengthSize = 4;

	private const byte KeyFileVersion = 2;

	private const byte LegacyKeyFileVersion = 1;

	private const byte KeyFlagDpapi = 1;

	private const byte KeyFlagHwid = 2;

	private const int KeyHeaderSize = 13;

	private const string BinaryFormatName = "FufuLauncher.CookieVault.Binary";

	private const int BinaryFormatVersion = 1;

	private const int MachineMagicSize = 8;

	private const int LegacyBinaryMagicSize = 4;

	private const int BinaryHeaderSize = 45;

	private const int LegacyBinaryHeaderSize = 41;

	private const int HwidIterations = 100000;

	private static readonly byte[] KeyMagic = Encoding.UTF8.GetBytes("FLVK");

	private static readonly byte[] LegacyBinaryMagic = Encoding.UTF8.GetBytes("FLCK");

	private static readonly Lazy<byte[]> MachineMagic = new Lazy<byte[]>(CreateMachineMagic);

	private static readonly byte[] Entropy = Encoding.UTF8.GetBytes("FufuLauncher.CookieVault.DPAPI.v1");

	private static readonly byte[] HwidSalt = Encoding.UTF8.GetBytes("FufuLauncher.CookieVault.HWID.v1");

	private static readonly object KeySync = new object();

	public static bool IsEncryptedFile(byte[] data)
	{
		if (!IsBinaryEnvelope(data))
		{
			return IsLegacyJsonEnvelope(data);
		}
		return true;
	}

	internal static bool IsLegacyJsonEnvelope(byte[] data)
	{
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(data);
			JsonElement rootElement = jsonDocument.RootElement;
			JsonElement value;
			JsonElement value2;
			JsonElement value3;
			JsonElement value4;
			return rootElement.ValueKind == JsonValueKind.Object && rootElement.TryGetProperty("format", out value) && value.ValueKind == JsonValueKind.String && string.Equals(value.GetString(), "FufuLauncher.CookieVault", StringComparison.Ordinal) && rootElement.TryGetProperty("nonce", out value2) && value2.ValueKind == JsonValueKind.String && rootElement.TryGetProperty("tag", out value3) && value3.ValueKind == JsonValueKind.String && rootElement.TryGetProperty("ciphertext", out value4) && value4.ValueKind == JsonValueKind.String;
		}
		catch (JsonException)
		{
			return false;
		}
	}

	private static bool IsBinaryEnvelope(byte[] data)
	{
		if (!IsMachineBinaryEnvelope(data))
		{
			return IsLegacyBinaryEnvelope(data);
		}
		return true;
	}

	private static bool IsMachineBinaryEnvelope(byte[] data)
	{
		if (data.Length > 45)
		{
			return data.AsSpan(0, 8).SequenceEqual(MachineMagic.Value);
		}
		return false;
	}

	internal static bool IsLegacyBinaryEnvelope(byte[] data)
	{
		if (!IsMachineBinaryEnvelope(data) && data.Length > 41)
		{
			return data.AsSpan(0, 4).SequenceEqual(LegacyBinaryMagic);
		}
		return false;
	}

	public static byte[] Encrypt(string dataDir, string fileName, byte[] plaintext)
	{
		CookieKey orCreateKey = GetOrCreateKey(dataDir);
		byte[] array = null;
		byte[] array2 = new byte[plaintext.Length];
		try
		{
			byte[] bytes = RandomNumberGenerator.GetBytes(12);
			byte[] array3 = new byte[16];
			array = BuildBinaryAssociatedData(fileName, orCreateKey.KeyId);
			using (AesGcm aesGcm = new AesGcm(orCreateKey.KeyBytes, 16))
			{
				aesGcm.Encrypt(bytes, plaintext, array2, array3, array);
			}
			byte[] value = MachineMagic.Value;
			byte[] array4 = new byte[45 + array2.Length];
			value.CopyTo(array4, 0);
			array4[8] = 1;
			orCreateKey.KeyId.CopyTo(array4, 9);
			int num = 17;
			bytes.CopyTo(array4, num);
			num += 12;
			array3.CopyTo(array4, num);
			num += 16;
			array2.CopyTo(array4, num);
			return array4;
		}
		finally
		{
			Zero(array2);
			Zero(orCreateKey.KeyBytes);
			Zero(array);
		}
	}

	public static byte[] Decrypt(string dataDir, string fileName, byte[] fileBytes)
	{
		if (IsBinaryEnvelope(fileBytes))
		{
			return DecryptBinary(dataDir, fileName, fileBytes);
		}
		CookieFileEnvelope cookieFileEnvelope;
		try
		{
			cookieFileEnvelope = JsonSerializer.Deserialize<CookieFileEnvelope>(fileBytes) ?? throw new CookieVaultException(CookieVaultError.FileFormat, "CookieVault_FileFormatInvalid".GetLocalized());
		}
		catch (JsonException innerException)
		{
			throw new CookieVaultException(CookieVaultError.FileFormat, "CookieVault_FileFormatInvalid".GetLocalized(), innerException);
		}
		if (!string.Equals(cookieFileEnvelope.Format, "FufuLauncher.CookieVault", StringComparison.Ordinal) || cookieFileEnvelope.Version != 1 || !string.Equals(cookieFileEnvelope.Algorithm, "AES-256-GCM", StringComparison.Ordinal) || (!string.Equals(cookieFileEnvelope.KeyProtection, "DPAPI", StringComparison.Ordinal) && !string.Equals(cookieFileEnvelope.KeyProtection, "DPAPI+HWID", StringComparison.Ordinal) && !string.Equals(cookieFileEnvelope.KeyProtection, "DPAPI-CurrentUser", StringComparison.Ordinal)))
		{
			throw new CookieVaultException(CookieVaultError.FileFormat, "CookieVault_FormatUnsupported".GetLocalized());
		}
		if (string.IsNullOrEmpty(cookieFileEnvelope.KeyId) || string.IsNullOrEmpty(cookieFileEnvelope.Nonce) || string.IsNullOrEmpty(cookieFileEnvelope.Tag) || string.IsNullOrEmpty(cookieFileEnvelope.Ciphertext))
		{
			throw new CookieVaultException(CookieVaultError.FileFormat, "CookieVault_ParamsMissing".GetLocalized());
		}
		byte[] array;
		byte[] array2;
		byte[] array3;
		byte[] array4;
		try
		{
			array = Convert.FromBase64String(cookieFileEnvelope.KeyId);
			array2 = Convert.FromBase64String(cookieFileEnvelope.Nonce);
			array3 = Convert.FromBase64String(cookieFileEnvelope.Tag);
			array4 = Convert.FromBase64String(cookieFileEnvelope.Ciphertext);
		}
		catch (FormatException innerException2)
		{
			throw new CookieVaultException(CookieVaultError.FileFormat, "CookieVault_ParamsEncodingInvalid".GetLocalized(), innerException2);
		}
		if (array.Length != 8 || array2.Length != 12 || array3.Length != 16)
		{
			throw new CookieVaultException(CookieVaultError.FileFormat, "CookieVault_ParamsLengthInvalid".GetLocalized());
		}
		CookieKey cookieKey = LoadKey(dataDir);
		byte[] array5 = null;
		try
		{
			if (!CryptographicOperations.FixedTimeEquals(cookieKey.KeyId, array))
			{
				throw new CookieVaultException(CookieVaultError.KeyMismatch, "CookieVault_KeyMismatch".GetLocalized());
			}
			array5 = BuildAssociatedData(fileName, array, cookieFileEnvelope.Version, cookieFileEnvelope.KeyProtection);
			byte[] array6 = new byte[array4.Length];
			try
			{
				using AesGcm aesGcm = new AesGcm(cookieKey.KeyBytes, 16);
				aesGcm.Decrypt(array2, array4, array3, array6, array5);
				return array6;
			}
			catch (Exception ex) when (((ex is CryptographicException || ex is ArgumentException) ? 1 : 0) != 0)
			{
				Zero(array6);
				throw new CookieVaultException(CookieVaultError.FileDecryptFailed, "CookieVault_IntegrityFailed".GetLocalized(), ex);
			}
		}
		finally
		{
			Zero(cookieKey.KeyBytes);
			Zero(array5);
		}
	}

	private static byte[] DecryptBinary(string dataDir, string fileName, byte[] fileBytes)
	{
		int num;
		int num2;
		if (IsMachineBinaryEnvelope(fileBytes))
		{
			num = 8;
			num2 = 45;
		}
		else
		{
			if (!IsLegacyBinaryEnvelope(fileBytes))
			{
				throw new CookieVaultException(CookieVaultError.FileFormat, "CookieVault_BinaryFormatInvalid".GetLocalized());
			}
			num = 4;
			num2 = 41;
		}
		if (fileBytes.Length <= num2 || fileBytes[num] != 1)
		{
			throw new CookieVaultException(CookieVaultError.FileFormat, "CookieVault_BinaryFormatInvalid".GetLocalized());
		}
		int num3 = num + 1;
		byte[] array = fileBytes.AsSpan(num3, 8).ToArray();
		int num4 = num3 + 8;
		byte[] nonce = fileBytes.AsSpan(num4, 12).ToArray();
		int num5 = num4 + 12;
		byte[] tag = fileBytes.AsSpan(num5, 16).ToArray();
		int start = num5 + 16;
		byte[] array2 = fileBytes.AsSpan(start).ToArray();
		if (array2.Length == 0)
		{
			throw new CookieVaultException(CookieVaultError.FileFormat, "CookieVault_BinaryFormatInvalid".GetLocalized());
		}
		CookieKey cookieKey = LoadKey(dataDir);
		byte[] array3 = null;
		try
		{
			if (!CryptographicOperations.FixedTimeEquals(cookieKey.KeyId, array))
			{
				throw new CookieVaultException(CookieVaultError.KeyMismatch, "CookieVault_KeyMismatch".GetLocalized());
			}
			array3 = BuildBinaryAssociatedData(fileName, array);
			byte[] array4 = new byte[array2.Length];
			try
			{
				using AesGcm aesGcm = new AesGcm(cookieKey.KeyBytes, 16);
				aesGcm.Decrypt(nonce, array2, tag, array4, array3);
				return array4;
			}
			catch (Exception ex) when (((ex is CryptographicException || ex is ArgumentException) ? 1 : 0) != 0)
			{
				Zero(array4);
				throw new CookieVaultException(CookieVaultError.FileDecryptFailed, "CookieVault_IntegrityFailed".GetLocalized(), ex);
			}
		}
		finally
		{
			Zero(cookieKey.KeyBytes);
			Zero(array3);
		}
	}

	private static byte[] BuildBinaryAssociatedData(string fileName, byte[] keyId)
	{
		string s = string.Join(",", "FufuLauncher.CookieVault.Binary", 1.ToString(), "AES-256-GCM", "DPAPI", Convert.ToBase64String(keyId), fileName);
		return Encoding.UTF8.GetBytes(s);
	}

	private static byte[] BuildAssociatedData(string fileName, byte[] keyId, int version, string keyProtection)
	{
		string s = string.Join(",", "FufuLauncher.CookieVault", version.ToString(), "AES-256-GCM", keyProtection, Convert.ToBase64String(keyId), fileName);
		return Encoding.UTF8.GetBytes(s);
	}

	private static void Zero(byte[]? data)
	{
		if (data != null)
		{
			CryptographicOperations.ZeroMemory(data);
		}
	}

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool GetVolumeInformation(string lpRootPathName, nint lpVolumeNameBuffer, uint nVolumeNameSize, out uint lpVolumeSerialNumber, out uint lpMaximumComponentLength, out uint lpFileSystemFlags, nint lpFileSystemNameBuffer, uint nFileSystemNameSize);

	private static (byte[] Nonce, byte[] Tag, byte[] Ciphertext) WrapHwid(byte[] keyId, byte[] keyBytes)
	{
		byte[] array = DeriveHwidKey(keyId);
		byte[] array2 = BuildHwidAssociatedData(keyId);
		byte[] bytes = RandomNumberGenerator.GetBytes(12);
		byte[] array3 = new byte[16];
		byte[] array4 = new byte[keyBytes.Length];
		try
		{
			using AesGcm aesGcm = new AesGcm(array, 16);
			aesGcm.Encrypt(bytes, keyBytes, array4, array3, array2);
			return (Nonce: bytes, Tag: array3, Ciphertext: array4);
		}
		catch
		{
			Zero(array4);
			throw;
		}
		finally
		{
			Zero(array);
			Zero(array2);
		}
	}

	private static byte[] UnwrapHwid(ParsedKeyFile parsed)
	{
		byte[] array = DeriveHwidKey(parsed.KeyId);
		byte[] array2 = BuildHwidAssociatedData(parsed.KeyId);
		byte[] array3 = new byte[parsed.HwidCipher.Length];
		try
		{
			try
			{
				using AesGcm aesGcm = new AesGcm(array, 16);
				aesGcm.Decrypt(parsed.HwidNonce, parsed.HwidCipher, parsed.HwidTag, array3, array2);
			}
			catch (Exception ex) when (((ex is CryptographicException || ex is ArgumentException) ? 1 : 0) != 0)
			{
				Zero(array3);
				throw new CookieVaultException(CookieVaultError.FileDecryptFailed, "CookieVault_HwidIntegrityFailed".GetLocalized(), ex);
			}
			if (array3.Length != 32)
			{
				Zero(array3);
				throw new CookieVaultException(CookieVaultError.KeyInvalid, "CookieVault_HwidKeyLengthInvalid".GetLocalized());
			}
			return array3;
		}
		finally
		{
			Zero(array);
			Zero(array2);
		}
	}

	private static byte[] CreateMachineMagic()
	{
		uint serial;
		string text = (TryGetSystemVolumeSerial(out serial) ? serial.ToString("X8") : Environment.MachineName);
		byte[] bytes = Encoding.UTF8.GetBytes("FufuLauncher.CookieVault.Magic.v1|" + text);
		try
		{
			byte[] array = SHA256.HashData(bytes);
			try
			{
				return array.AsSpan(0, 8).ToArray();
			}
			finally
			{
				Zero(array);
			}
		}
		finally
		{
			Zero(bytes);
		}
	}

	private static byte[] DeriveHwidKey(byte[] keyId)
	{
		if (!TryGetSystemVolumeSerial(out var serial))
		{
			throw new CookieVaultException(CookieVaultError.HwidUnavailable, "CookieVault_CannotReadSystemDriveSerial".GetLocalized());
		}
		byte[] bytes = Encoding.UTF8.GetBytes($"FufuLauncher.HWID.v1|{serial:X8}");
		byte[] array = new byte[HwidSalt.Length + keyId.Length];
		HwidSalt.CopyTo(array, 0);
		keyId.CopyTo(array, HwidSalt.Length);
		try
		{
			using Rfc2898DeriveBytes rfc2898DeriveBytes = new Rfc2898DeriveBytes(bytes, array, 100000, HashAlgorithmName.SHA256);
			return rfc2898DeriveBytes.GetBytes(32);
		}
		finally
		{
			Zero(bytes);
			Zero(array);
		}
	}

	private static bool TryGetSystemVolumeSerial(out uint serial)
	{
		if (GetVolumeInformation("C:\\", IntPtr.Zero, 0u, out serial, out var lpMaximumComponentLength, out var lpFileSystemFlags, IntPtr.Zero, 0u))
		{
			return true;
		}
		string pathRoot = Path.GetPathRoot(Environment.SystemDirectory);
		if (!string.IsNullOrEmpty(pathRoot) && !string.Equals(pathRoot, "C:\\", StringComparison.OrdinalIgnoreCase) && GetVolumeInformation(pathRoot, IntPtr.Zero, 0u, out serial, out lpFileSystemFlags, out lpMaximumComponentLength, IntPtr.Zero, 0u))
		{
			return true;
		}
		serial = 0u;
		return false;
	}

	private static byte[] BuildHwidAssociatedData(byte[] keyId)
	{
		return Encoding.UTF8.GetBytes(string.Join(",", "FufuLauncher.CookieVault", "HWID.v1", Convert.ToBase64String(keyId)));
	}

	public static void DeleteKey(string dataDir)
	{
		string keyPath = GetKeyPath(dataDir);
		lock (KeySync)
		{
			try
			{
				if (!File.Exists(keyPath))
				{
					return;
				}
				try
				{
					long length = new FileInfo(keyPath).Length;
					if (length > 0 && length <= int.MaxValue)
					{
						byte[] bytes = RandomNumberGenerator.GetBytes((int)length);
						try
						{
							using FileStream fileStream = new FileStream(keyPath, FileMode.Open, FileAccess.Write, FileShare.None);
							fileStream.Write(bytes, 0, bytes.Length);
							fileStream.Flush(flushToDisk: true);
						}
						finally
						{
							Zero(bytes);
						}
					}
				}
				catch (Exception)
				{
				}
				File.Delete(keyPath);
				string directoryName = Path.GetDirectoryName(keyPath);
				if (!string.IsNullOrEmpty(directoryName) && Directory.Exists(directoryName) && !Directory.EnumerateFileSystemEntries(directoryName).Any())
				{
					Directory.Delete(directoryName);
				}
			}
			catch (Exception)
			{
			}
		}
	}

	public static void EnsureKeyProtectionUpgrade(string dataDir)
	{
		lock (KeySync)
		{
			try
			{
				string keyPath = GetKeyPath(dataDir);
				if (!File.Exists(keyPath))
				{
					return;
				}
				byte[] array = File.ReadAllBytes(keyPath);
				try
				{
					ParsedKeyFile parsedKeyFile = ParseKeyFile(array);
					try
					{
						if (parsedKeyFile.Version == 2 && parsedKeyFile.HwidCipher != null && parsedKeyFile.DpapiBlob == null)
						{
							Zero(UnwrapKeyData(parsedKeyFile));
							return;
						}
						if (parsedKeyFile.Version == 2 && parsedKeyFile.DpapiBlob != null && TryUnprotectDpapi(parsedKeyFile.DpapiBlob, out byte[] keyBytes))
						{
							Zero(keyBytes);
							return;
						}
						byte[] array2 = UnwrapKeyData(parsedKeyFile);
						if (array2 == null)
						{
							return;
						}
						try
						{
							byte[] array3 = BuildKeyFileV2(parsedKeyFile.KeyId, array2, parsedKeyFile.Version == 1);
							try
							{
								WriteKeyFile(keyPath, array3, overwrite: true);
							}
							finally
							{
								Zero(array3);
							}
						}
						finally
						{
							Zero(array2);
						}
					}
					finally
					{
						parsedKeyFile.Clear();
					}
				}
				finally
				{
					Zero(array);
				}
			}
			catch (Exception)
			{
			}
		}
	}

	private static CookieKey GetOrCreateKey(string dataDir)
	{
		string keyPath = GetKeyPath(dataDir);
		lock (KeySync)
		{
			if (File.Exists(keyPath))
			{
				try
				{
					return LoadKey(dataDir);
				}
				catch (CookieVaultException ex) when (((Func<bool>)delegate
				{
					// Could not convert BlockContainer to single expression
					CookieVaultError error = ex.Error;
					return ((error == CookieVaultError.KeyMissing || (uint)(error - 3) <= 1u) ? 1 : 0) != 0;
				}).Invoke())
				{
					QuarantineKeyFile(keyPath);
				}
			}
			return CreateKey(keyPath);
		}
	}

	private static CookieKey CreateKey(string keyPath)
	{
		string directoryName = Path.GetDirectoryName(keyPath);
		if (string.IsNullOrEmpty(directoryName))
		{
			throw new CookieVaultException(CookieVaultError.KeyInvalid, "CookieVault_KeyPathInvalid".GetLocalized());
		}
		byte[] array = null;
		byte[] array2 = null;
		try
		{
			Directory.CreateDirectory(directoryName);
			array = RandomNumberGenerator.GetBytes(32);
			byte[] bytes = RandomNumberGenerator.GetBytes(8);
			array2 = BuildKeyFileV2(bytes, array, allowDpapi: true);
			WriteKeyFile(keyPath, array2, overwrite: false);
			CookieKey result = new CookieKey(array, bytes);
			array = null;
			return result;
		}
		catch (IOException) when (File.Exists(keyPath))
		{
			return LoadKeyFile(keyPath);
		}
		catch (Exception ex2) when (((ex2 is IOException || ex2 is UnauthorizedAccessException || ex2 is CryptographicException) ? 1 : 0) != 0)
		{
			throw new CookieVaultException(CookieVaultError.KeyInvalid, "CookieVault_KeyCreateFailed".GetLocalized(), ex2);
		}
		finally
		{
			Zero(array);
			Zero(array2);
		}
	}

	private static CookieKey LoadKey(string dataDir)
	{
		return LoadKeyFile(GetKeyPath(dataDir));
	}

	private static CookieKey LoadKeyFile(string keyPath)
	{
		byte[] array;
		try
		{
			array = File.ReadAllBytes(keyPath);
		}
		catch (Exception ex) when (((ex is FileNotFoundException || ex is DirectoryNotFoundException) ? 1 : 0) != 0)
		{
			throw new CookieVaultException(CookieVaultError.KeyMissing, "CookieVault_KeyMissing".GetLocalized(), ex);
		}
		catch (Exception ex2) when (((ex2 is IOException || ex2 is UnauthorizedAccessException) ? 1 : 0) != 0)
		{
			throw new CookieVaultException(CookieVaultError.KeyUnreadable, "CookieVault_KeyUnreadable".GetLocalized(), ex2);
		}
		try
		{
			ParsedKeyFile parsedKeyFile = ParseKeyFile(array);
			try
			{
				return new CookieKey(UnwrapKeyData(parsedKeyFile) ?? throw new CookieVaultException(CookieVaultError.KeyDecryptFailed, "CookieVault_KeyDecryptFailed".GetLocalized()), parsedKeyFile.KeyId);
			}
			finally
			{
				parsedKeyFile.Clear();
			}
		}
		finally
		{
			Zero(array);
		}
	}

	private static ParsedKeyFile ParseKeyFile(byte[] fileBytes)
	{
		if (fileBytes.Length < 13 || !fileBytes.AsSpan(0, KeyMagic.Length).SequenceEqual(KeyMagic))
		{
			throw new CookieVaultException(CookieVaultError.KeyInvalid, "CookieVault_KeyFileFormatInvalid".GetLocalized());
		}
		byte b = fileBytes[KeyMagic.Length];
		byte[] keyId = fileBytes.AsSpan(KeyMagic.Length + 1, 8).ToArray();
		switch (b)
		{
		case 1:
			if (fileBytes.Length <= 13)
			{
				throw new CookieVaultException(CookieVaultError.KeyInvalid, "CookieVault_KeyFileFormatInvalid".GetLocalized());
			}
			return new ParsedKeyFile
			{
				Version = b,
				KeyId = keyId,
				DpapiBlob = fileBytes.AsSpan(13).ToArray()
			};
		case 2:
			if (fileBytes.Length >= 14)
			{
				int num = 13;
				byte b2 = fileBytes[num++];
				if ((b2 & -4) != 0)
				{
					throw new CookieVaultException(CookieVaultError.KeyInvalid, "CookieVault_KeyProtectionFlagInvalid".GetLocalized());
				}
				ParsedKeyFile parsedKeyFile = new ParsedKeyFile
				{
					Version = b,
					KeyId = keyId
				};
				try
				{
					if ((b2 & 1) != 0)
					{
						if (fileBytes.Length < num + 4)
						{
							throw new CookieVaultException(CookieVaultError.KeyInvalid, "CookieVault_KeyFileFormatInvalid".GetLocalized());
						}
						int num2 = BinaryPrimitives.ReadInt32LittleEndian(fileBytes.AsSpan(num, 4));
						num += 4;
						if (num2 <= 0 || num2 > fileBytes.Length - num)
						{
							throw new CookieVaultException(CookieVaultError.KeyInvalid, "CookieVault_KeyFileFormatInvalid".GetLocalized());
						}
						parsedKeyFile.DpapiBlob = fileBytes.AsSpan(num, num2).ToArray();
						num += num2;
					}
					if ((b2 & 2) != 0)
					{
						if (fileBytes.Length < num + 12 + 16 + 4)
						{
							throw new CookieVaultException(CookieVaultError.KeyInvalid, "CookieVault_KeyFileFormatInvalid".GetLocalized());
						}
						parsedKeyFile.HwidNonce = fileBytes.AsSpan(num, 12).ToArray();
						num += 12;
						parsedKeyFile.HwidTag = fileBytes.AsSpan(num, 16).ToArray();
						num += 16;
						int num3 = BinaryPrimitives.ReadInt32LittleEndian(fileBytes.AsSpan(num, 4));
						num += 4;
						if (num3 != 32 || fileBytes.Length < num + num3)
						{
							throw new CookieVaultException(CookieVaultError.KeyInvalid, "CookieVault_KeyFileFormatInvalid".GetLocalized());
						}
						parsedKeyFile.HwidCipher = fileBytes.AsSpan(num, num3).ToArray();
						num += num3;
					}
					if (num != fileBytes.Length || (parsedKeyFile.DpapiBlob == null && parsedKeyFile.HwidCipher == null))
					{
						throw new CookieVaultException(CookieVaultError.KeyInvalid, "CookieVault_KeyFileFormatInvalid".GetLocalized());
					}
					return parsedKeyFile;
				}
				catch
				{
					parsedKeyFile.Clear();
					throw;
				}
			}
			goto default;
		default:
			throw new CookieVaultException(CookieVaultError.KeyInvalid, "CookieVault_KeyFileFormatInvalid".GetLocalized());
		}
	}

	private static byte[]? UnwrapKeyData(ParsedKeyFile parsed)
	{
		if (parsed.DpapiBlob != null && TryUnprotectDpapi(parsed.DpapiBlob, out byte[] keyBytes))
		{
			return keyBytes;
		}
		if (parsed.HwidNonce != null && parsed.HwidTag != null && parsed.HwidCipher != null)
		{
			try
			{
				return UnwrapHwid(parsed);
			}
			catch (Exception ex) when (((ex is CryptographicException || ex is CookieVaultException) ? 1 : 0) != 0)
			{
			}
		}
		return null;
	}

	private static bool TryUnprotectDpapi(byte[] blob, out byte[] keyBytes)
	{
		try
		{
			byte[] array = ProtectedData.Unprotect(blob, Entropy, DataProtectionScope.CurrentUser);
			if (array.Length == 32)
			{
				keyBytes = array;
				return true;
			}
			Zero(array);
		}
		catch (Exception ex) when (((ex is CryptographicException || ex is PlatformNotSupportedException || ex is ArgumentException) ? 1 : 0) != 0)
		{
		}
		keyBytes = Array.Empty<byte>();
		return false;
	}

	private static byte[] BuildKeyFileV2(byte[] keyId, byte[] keyBytes, bool allowDpapi)
	{
		byte[] array = null;
		byte[] array2 = null;
		byte[] array3 = null;
		byte[] array4 = null;
		try
		{
			if (allowDpapi)
			{
				try
				{
					array = ProtectedData.Protect(keyBytes, Entropy, DataProtectionScope.CurrentUser);
				}
				catch (Exception ex) when (((ex is CryptographicException || ex is PlatformNotSupportedException) ? 1 : 0) != 0)
				{
				}
			}
			try
			{
				(array2, array3, array4) = WrapHwid(keyId, keyBytes);
			}
			catch (Exception ex2) when (((ex2 is CookieVaultException || ex2 is CryptographicException) ? 1 : 0) != 0)
			{
			}
			byte b = 0;
			if (array != null)
			{
				b |= 1;
			}
			if (array4 != null)
			{
				b |= 2;
			}
			if (b == 0)
			{
				throw new CookieVaultException(CookieVaultError.KeyInvalid, "CookieVault_KeyProtectionUnavailable".GetLocalized());
			}
			int num = 14;
			if (array != null)
			{
				num += 4 + array.Length;
			}
			if (array4 != null)
			{
				num += 32 + array4.Length;
			}
			byte[] array5 = new byte[num];
			KeyMagic.CopyTo(array5, 0);
			array5[KeyMagic.Length] = 2;
			keyId.CopyTo(array5, KeyMagic.Length + 1);
			int num2 = 13;
			array5[num2++] = b;
			if (array != null)
			{
				BinaryPrimitives.WriteInt32LittleEndian(array5.AsSpan(num2, 4), array.Length);
				num2 += 4;
				array.CopyTo(array5, num2);
				num2 += array.Length;
			}
			if (array4 != null)
			{
				array2.CopyTo(array5, num2);
				num2 += 12;
				array3.CopyTo(array5, num2);
				num2 += 16;
				BinaryPrimitives.WriteInt32LittleEndian(array5.AsSpan(num2, 4), array4.Length);
				num2 += 4;
				array4.CopyTo(array5, num2);
			}
			return array5;
		}
		finally
		{
			Zero(array);
			Zero(array2);
			Zero(array3);
			Zero(array4);
		}
	}

	private static void QuarantineKeyFile(string keyPath)
	{
		try
		{
			if (File.Exists(keyPath))
			{
				string destFileName = keyPath + ".invalid-" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
				File.Move(keyPath, destFileName);
			}
		}
		catch (Exception)
		{
			try
			{
				if (File.Exists(keyPath))
				{
					File.Delete(keyPath);
				}
			}
			catch
			{
			}
		}
	}

	private static void WriteKeyFile(string keyPath, byte[] payload, bool overwrite)
	{
		string text = keyPath + "." + Guid.NewGuid().ToString("N") + ".tmp";
		try
		{
			using (FileStream fileStream = new FileStream(text, FileMode.CreateNew, FileAccess.Write, FileShare.None, 4096, FileOptions.WriteThrough))
			{
				fileStream.Write(payload, 0, payload.Length);
				fileStream.Flush(flushToDisk: true);
			}
			File.Move(text, keyPath, overwrite);
		}
		finally
		{
			try
			{
				if (File.Exists(text))
				{
					File.Delete(text);
				}
			}
			catch
			{
			}
		}
	}

	private static string GetKeyPath(string dataDir)
	{
		if (string.IsNullOrWhiteSpace(dataDir))
		{
			throw new CookieVaultException(CookieVaultError.KeyInvalid, "CookieVault_KeyDirInvalid".GetLocalized());
		}
		return Path.Combine(dataDir, "secrets", "cookie.key");
	}
}
