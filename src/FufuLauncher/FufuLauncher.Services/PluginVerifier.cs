using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using FufuLauncher.Helpers;

namespace FufuLauncher.Services;

public static class PluginVerifier
{
	public static string ComputeSha256(Stream stream)
	{
		long position = (stream.CanSeek ? stream.Position : 0);
		if (stream.CanSeek)
		{
			stream.Position = 0L;
		}
		byte[] bytes = SHA256.HashData(stream);
		if (stream.CanSeek)
		{
			stream.Position = position;
		}
		return BytesToHex(bytes);
	}

	public static string ComputeSha256(string content)
	{
		return BytesToHex(SHA256.HashData(Encoding.UTF8.GetBytes(content)));
	}

	public static string ComputeFileSha256(string filePath)
	{
		using FileStream stream = File.OpenRead(filePath);
		return ComputeSha256(stream);
	}

	public static void VerifyFileHash(string filePath, string expectedHash, string description = "file")
	{
		if (string.IsNullOrWhiteSpace(expectedHash))
		{
			return;
		}
		string a;
		try
		{
			a = ComputeFileSha256(filePath);
		}
		catch (Exception ex)
		{
			throw new HashMismatchException("Unable to read " + description + " for hash verification: " + ex.Message, ex);
		}
		if (string.Equals(a, expectedHash, StringComparison.OrdinalIgnoreCase))
		{
			return;
		}
		try
		{
			File.Delete(filePath);
		}
		catch (Exception)
		{
		}
		throw new HashMismatchException("PluginStoreHashMismatch".GetLocalized());
	}

	public static void VerifyLuaHash(string luaScript, string expectedHash)
	{
		if (string.IsNullOrWhiteSpace(expectedHash) || string.Equals(ComputeSha256(luaScript), expectedHash, StringComparison.OrdinalIgnoreCase))
		{
			return;
		}
		throw new HashMismatchException("PluginStoreLuaHashMismatch".GetLocalized());
	}

	public static SecurityValidationResult ValidateLuaSecurity(string luaScript)
	{
		if (string.IsNullOrWhiteSpace(luaScript))
		{
			return SecurityValidationResult.Fail("Lua script is empty.");
		}
		string text = luaScript.ToLowerInvariant();
		(string, string)[] array = new(string, string)[9]
		{
			("os.execute", "os.execute() — arbitrary command execution"),
			("io.popen", "io.popen() — process spawning"),
			("dofile(", "dofile() — loading external Lua files"),
			("loadfile(", "loadfile() — loading external Lua files"),
			("require(", "require() — loading modules"),
			("os.exit", "os.exit() — terminating the process"),
			("os.remove", "os.remove() — deleting files outside sandbox"),
			("os.rename", "os.rename() — moving files outside sandbox"),
			("os.tmpname", "os.tmpname() — temp file access")
		};
		for (int i = 0; i < array.Length; i++)
		{
			var (value, arg) = array[i];
			if (text.Contains(value))
			{
				return SecurityValidationResult.Fail(string.Format("PluginStoreSecurityBannedOp".GetLocalized(), arg));
			}
		}
		if (text.Contains("\"..\"") || text.Contains("'..'") || text.Contains("..\\\\") || text.Contains("../"))
		{
			bool flag = false;
			if (text.Contains("..\\\\") || text.Contains("../"))
			{
				flag = true;
			}
			if (flag)
			{
				return SecurityValidationResult.Fail("PluginStoreSecurityPathTraversalShort".GetLocalized());
			}
		}
		foreach (Match item in Regex.Matches(text, "https?://[^\\s\"']+"))
		{
			string value2 = item.Value;
			if (!value2.StartsWith("http://localhost") && !value2.StartsWith("https://localhost") && !value2.Contains("fu1.fun") && !value2.Contains("fufu.skin") && !value2.Contains("github.com/codecubist") && value2.StartsWith("http://"))
			{
				value2.StartsWith("http://localhost");
			}
		}
		if (luaScript.Length > 100000)
		{
			return SecurityValidationResult.Fail("PluginStoreSecurityScriptTooLarge".GetLocalized());
		}
		new Regex("[A-Za-z0-9+/]{200,}={0,2}").IsMatch(luaScript);
		return SecurityValidationResult.Pass();
	}

	public static string BytesToHex(byte[] bytes)
	{
		StringBuilder stringBuilder = new StringBuilder(bytes.Length * 2);
		foreach (byte b in bytes)
		{
			stringBuilder.Append(b.ToString("x2"));
		}
		return stringBuilder.ToString();
	}
}
