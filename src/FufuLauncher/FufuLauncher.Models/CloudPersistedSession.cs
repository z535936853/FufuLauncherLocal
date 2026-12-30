namespace FufuLauncher.Models;

public sealed class CloudPersistedSession
{
	public string Email { get; set; } = string.Empty;

	public string Stoken { get; set; } = string.Empty;

	public long StokenExpiresAtUnix { get; set; }
}
