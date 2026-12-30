namespace FufuLauncher.Models;

public sealed class HutaoPersistedSession
{
	public string Email { get; set; } = string.Empty;

	public string AccessToken { get; set; } = string.Empty;

	public long AccessTokenExpiresAtUnix { get; set; }

	public string RefreshToken { get; set; } = string.Empty;
}
