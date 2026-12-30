using System;
using Microsoft.UI.Xaml.Media.Imaging;

namespace FufuLauncher.Helpers;

public static class AccountAvatarPendant
{
	public const string SettingKey = "IsAvatarPendantEnabled";

	public static string? NormalizeUrl(string? value)
	{
		string text = value?.Trim();
		if (text != null && text.StartsWith("//", StringComparison.Ordinal))
		{
			text = "https:" + text;
		}
		if (!Uri.TryCreate(text, UriKind.Absolute, out Uri result) || !(result.Scheme == Uri.UriSchemeHttps) || !string.IsNullOrEmpty(result.UserInfo))
		{
			return null;
		}
		return result.AbsoluteUri;
	}

	public static BitmapImage? CreateImage(string? value)
	{
		string text = NormalizeUrl(value);
		if (text == null)
		{
			return null;
		}
		AccountAvatarPendantCache.EnsureCachedAsync(text);
		if (!AccountAvatarPendantCache.TryGetCachedFile(text, out string path))
		{
			return new BitmapImage(new Uri(text));
		}
		return new BitmapImage(new Uri(path));
	}
}
