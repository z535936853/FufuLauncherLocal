using System;
using System.Security.Cryptography;
using System.Text;

namespace FufuLauncher.Helpers;

public static class SignatureHelper
{
	public static string Md5(string input)
	{
		using MD5 mD = MD5.Create();
		byte[] bytes = Encoding.UTF8.GetBytes(input);
		return BitConverter.ToString(mD.ComputeHash(bytes)).Replace("-", "").ToLower();
	}

	public static string GetDsX6(string query = "", string body = "")
	{
		string value = "t0qEgfub6cvueAPgR5m9aQWWVciEer7v";
		string value2 = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();
		string value3 = new Random().Next(100001, 200000).ToString();
		string value4 = (string.IsNullOrEmpty(body) ? "" : body);
		string value5 = (string.IsNullOrEmpty(query) ? "" : query);
		string value6 = Md5($"salt={value}&t={value2}&r={value3}&b={value4}&q={value5}");
		return $"{value2},{value3},{value6}";
	}

	public static string RandomString(int length)
	{
		Random random = new Random();
		char[] array = new char[length];
		for (int i = 0; i < length; i++)
		{
			array[i] = "abcdefghijklmnopqrstuvwxyz0123456789"[random.Next("abcdefghijklmnopqrstuvwxyz0123456789".Length)];
		}
		return new string(array);
	}
}
