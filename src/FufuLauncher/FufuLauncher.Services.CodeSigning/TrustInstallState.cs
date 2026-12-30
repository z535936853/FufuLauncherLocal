using System;

namespace FufuLauncher.Services.CodeSigning;

internal sealed class TrustInstallState
{
	public string? RootThumbprintSha256 { get; set; }

	public DateTimeOffset? UserInstalledUtc { get; set; }

	public DateTimeOffset? MachineInstalledUtc { get; set; }
}
