using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace FufuLauncher.Services;

internal static class DynamicSecretProvider
{
	private const string Salt = "xV8v4Qu54lUKrEYFZkJhB8cuOh9Asafs";

	public static string Create(string query = "", object? body = null)
	{
		long value = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
		string randomString = GetRandomString();
		string value2 = ((body != null) ? JsonSerializer.Serialize(body, new JsonSerializerOptions
		{
			PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
			WriteIndented = false
		}) : "");
		string value3 = MD5Hash($"{value}&{randomString}&{query}&{value2}&{"xV8v4Qu54lUKrEYFZkJhB8cuOh9Asafs"}");
		return $"{value},{randomString},{value3}";
	}

	private static string GetRandomString()
	{
		Random random = new Random();
		return new string((from s in Enumerable.Repeat("abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789", 6)
			select s[random.Next(s.Length)]).ToArray());
	}

	private static string MD5Hash(string input)
	{
		using MD5 mD = MD5.Create();
		return Convert.ToHexString(mD.ComputeHash(Encoding.UTF8.GetBytes(input))).ToLowerInvariant();
	}
}
