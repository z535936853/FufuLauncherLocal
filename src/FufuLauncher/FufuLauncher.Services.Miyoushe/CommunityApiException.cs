using System;

namespace FufuLauncher.Services.Miyoushe;

public sealed class CommunityApiException : Exception
{
	public int Code { get; }

	public bool NeedsVerification { get; }

	public bool LoginExpired { get; }

	public string? Aigis { get; }

	public CommunityApiException(string message, int code = -1, bool verification = false, bool loginExpired = false, string? aigis = null)
	{
		Code = code;
		NeedsVerification = verification;
		LoginExpired = loginExpired;
		Aigis = aigis;
		base._002Ector(message);
	}
}
