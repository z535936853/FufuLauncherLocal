using System;

namespace FufuLauncher.Models;

public sealed class CloudApiResult<T>
{
	public bool Ok { get; init; }

	public int HttpStatusCode { get; init; }

	public TimeSpan? RetryAfter { get; init; }

	public string Code { get; init; } = string.Empty;

	public string Message { get; init; } = string.Empty;

	public T? Data { get; init; }

	public CloudChallengeInfo? Challenge { get; init; }

	public bool RequiresCaptcha
	{
		get
		{
			if (Challenge != null)
			{
				return string.Equals(Code, "CAPTCHA_REQUIRED", StringComparison.Ordinal);
			}
			return false;
		}
	}

	public bool IsPending => string.Equals(Code, "CHALLENGE_PENDING", StringComparison.Ordinal);

	public bool IsAccountLocked
	{
		get
		{
			if (HttpStatusCode != 423)
			{
				return string.Equals(Code, "ACCOUNT_LOCKED", StringComparison.Ordinal);
			}
			return true;
		}
	}
}
