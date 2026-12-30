namespace FufuLauncher.Services.Security;

internal enum CookieVaultError
{
	None,
	KeyMissing,
	KeyUnreadable,
	KeyInvalid,
	KeyDecryptFailed,
	KeyMismatch,
	FileFormat,
	FileDecryptFailed,
	HwidUnavailable
}
