using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using FufuLauncher.Contracts.Services;

namespace FufuLauncher.Helpers;

public static class LocalAgreementConsent
{
	public const string SettingKey = "LocalV4AgreementAcceptedRevision";

	public static string GetRevision(string? baseDirectory = null)
	{
		string directory = Path.Combine(baseDirectory ?? AppContext.BaseDirectory, "LocalFiles");
		string[] array = new string[2] { "CN-UserAgreement.txt", "EN-UserAgreement.txt" }.Select((string name) => File.ReadAllText(Path.Combine(directory, name), Encoding.UTF8).TrimStart('\ufeff').Replace("\r\n", "\n")
			.Replace('\r', '\n')
			.Trim()).ToArray();
		if (array.Any((string text) => text.Length < 80))
		{
			throw new IOException("本地协议文件缺失或内容不完整。");
		}
		return "local-v4:" + Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(string.Join("\0", array))));
	}

	public static async Task<bool> IsAcceptedAsync(ILocalSettingsService settings, string? baseDirectory = null)
	{
		try
		{
			return await settings.ReadSettingAsync("LocalV4AgreementAcceptedRevision") is string a && string.Equals(a, GetRevision(baseDirectory), StringComparison.Ordinal);
		}
		catch
		{
			return false;
		}
	}

	public static Task<bool> SaveAcceptedAsync(ILocalSettingsService settings, string? baseDirectory = null)
	{
		return settings.TrySaveSettingAsync("LocalV4AgreementAcceptedRevision", GetRevision(baseDirectory));
	}
}
