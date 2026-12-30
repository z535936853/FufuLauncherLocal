using System;

namespace FufuLauncher.Services.CodeSigning;

public sealed class TrustServiceStatus
{
	public bool PackageAvailable { get; init; }

	public bool PackageVerified { get; init; }

	public bool MatchesPinnedRoot { get; init; }

	public string? PackageDirectory { get; init; }

	public string? PackageError { get; init; }

	public string? RootSubject { get; init; }

	public string? RootThumbprintSha256 { get; init; }

	public DateTime? RootNotAfter { get; init; }

	public int RevokedCount { get; init; }

	public bool InstalledForCurrentUser { get; init; }

	public bool InstalledForLocalMachine { get; init; }

	public bool UserScopeManaged { get; init; }

	public bool MachineScopeManaged { get; init; }

	public bool MachineProvidesTrust { get; init; }

	public string? PinnedRootThumbprintSha256 { get; init; }

	public string? SyncEndpoint { get; init; }
}
