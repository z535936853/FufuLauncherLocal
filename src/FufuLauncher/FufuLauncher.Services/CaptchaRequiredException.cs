using System;

namespace FufuLauncher.Services;

public class CaptchaRequiredException : Exception
{
	public string VerifyUrl { get; }

	public string PluginId { get; }

	public CaptchaRequiredException(string verifyUrl, string pluginId)
		: base("Captcha required for plugin '" + pluginId + "'")
	{
		VerifyUrl = verifyUrl;
		PluginId = pluginId;
	}
}
