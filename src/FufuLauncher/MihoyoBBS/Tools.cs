using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace MihoyoBBS;

public static class Tools
{
	public static string Md5(string input)
	{
		using MD5 mD = MD5.Create();
		byte[] bytes = Encoding.UTF8.GetBytes(input);
		return BitConverter.ToString(mD.ComputeHash(bytes)).Replace("-", "").ToLower();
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

	public static long Timestamp()
	{
		return DateTimeOffset.UtcNow.ToUnixTimeSeconds();
	}

	public static string GetDs(bool web = true)
	{
		string value = (web ? "G1ktdwFL4IyGkHuuWSmz0wUe9Db9scyK" : "idMMaGYmVgPzh3wxmWudUXKUPGidO7GM");
		string value2 = Timestamp().ToString();
		string value3 = RandomString(6);
		string value4 = Md5($"salt={value}&t={value2}&r={value3}");
		return $"{value2},{value3},{value4}";
	}

	public static string GetItem(RewardItem item)
	{
		return $"「{item.Name}」x{item.Count}";
	}

	public static string GetDeviceId(string cookie)
	{
		using MD5 mD = MD5.Create();
		byte[] bytes = Encoding.UTF8.GetBytes(cookie);
		return BitConverter.ToString(mD.ComputeHash(bytes)).Replace("-", "").ToLower();
	}

	public static string GetUserAgent(string useragent)
	{
		if (string.IsNullOrEmpty(useragent))
		{
			return "Mozilla/5.0 (Linux; Android 12; Unspecified Device) AppleWebKit/537.36 (KHTML, like Gecko) Version/4.0 Chrome/103.0.5060.129 Mobile Safari/537.36 miHoYoBBS/2.93.1";
		}
		useragent = useragent.Replace("; ", " ").Replace(";", " ");
		if (useragent.Contains("miHoYoBBS"))
		{
			int num = useragent.IndexOf("miHoYoBBS");
			if (num > 0 && useragent[num - 1] == ' ')
			{
				num--;
			}
			return useragent.Substring(0, num) + " miHoYoBBS/2.93.1";
		}
		return useragent + " miHoYoBBS/2.93.1";
	}

	public static string TidyCookie(string cookies)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		string[] array = cookies.Split(';');
		if (array.Length < 2)
		{
			return cookies;
		}
		string[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			string text = array2[i].Trim();
			if (!string.IsNullOrEmpty(text))
			{
				string[] array3 = text.Split('=', 2);
				if (array3.Length == 2)
				{
					dictionary[array3[0]] = array3[1];
				}
			}
		}
		return string.Join("; ", dictionary.Select((KeyValuePair<string, string> kv) => kv.Key + "=" + kv.Value));
	}
}
