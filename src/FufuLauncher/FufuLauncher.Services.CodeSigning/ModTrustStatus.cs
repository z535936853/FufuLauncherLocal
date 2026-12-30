namespace FufuLauncher.Services.CodeSigning;

public enum ModTrustStatus
{
	PackageUnavailable,
	Unsigned,
	Tampered,
	TrustedPlatform,
	PolicyViolation,
	Revoked,
	Untrusted,
	TrustedAllowlisted,
	VerificationSkipped
}
