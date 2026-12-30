namespace FufuLauncher.Services;

public class SecurityValidationResult
{
	public bool IsValid { get; }

	public string? Reason { get; }

	private SecurityValidationResult(bool isValid, string? reason = null)
	{
		IsValid = isValid;
		Reason = reason;
	}

	public static SecurityValidationResult Pass()
	{
		return new SecurityValidationResult(isValid: true);
	}

	public static SecurityValidationResult Fail(string reason)
	{
		return new SecurityValidationResult(isValid: false, reason);
	}
}
