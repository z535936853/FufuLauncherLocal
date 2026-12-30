using System.Collections.Generic;

namespace FufuLauncher.Services.CodeSigning;

public sealed class ModTrustResult
{
	public required string FilePath { get; init; }

	public required ModTrustStatus Status { get; init; }

	public string SignerSubject { get; init; } = string.Empty;

	public string? SignerId { get; init; }

	public string SerialNumberHex { get; init; } = string.Empty;

	public string ThumbprintSha256 { get; init; } = string.Empty;

	public bool OsChainTrusted { get; init; }

	public List<string> Details { get; } = new List<string>();

	public bool IsAllowed
	{
		get
		{
			ModTrustStatus status = Status;
			if (status == ModTrustStatus.TrustedPlatform || status == ModTrustStatus.TrustedAllowlisted)
			{
				return true;
			}
			return false;
		}
	}

	public bool IsPlatformSigned
	{
		get
		{
			ModTrustStatus status = Status;
			if ((uint)(status - 3) <= 2u)
			{
				return true;
			}
			return false;
		}
	}

	internal ModTrustResult Clone(ModTrustStatus status)
	{
		ModTrustResult obj = new ModTrustResult
		{
			FilePath = FilePath,
			Status = status,
			SignerSubject = SignerSubject,
			SignerId = SignerId,
			SerialNumberHex = SerialNumberHex,
			ThumbprintSha256 = ThumbprintSha256,
			OsChainTrusted = OsChainTrusted
		};
		obj.Details.AddRange(Details);
		return obj;
	}
}
