namespace FufuLauncher.Services.CodeSigning;

public sealed class ModTrustDecision
{
	public required bool Allowed { get; init; }

	public required ModTrustResult Result { get; init; }

	public required ModTrustEnforcement Mode { get; init; }

	public string Reason { get; init; } = string.Empty;

	public bool ShouldNotify => Mode switch
	{
		ModTrustEnforcement.Off => false, 
		ModTrustEnforcement.Warn => !Result.IsAllowed, 
		_ => !Allowed, 
	};
}
