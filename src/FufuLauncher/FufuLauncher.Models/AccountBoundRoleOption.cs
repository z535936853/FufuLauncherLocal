namespace FufuLauncher.Models;

public sealed class AccountBoundRoleOption
{
	public bool IsAllRolesOption { get; init; }

	public string Uid { get; init; } = string.Empty;

	public string Nickname { get; init; } = string.Empty;

	public string ServerName { get; init; } = string.Empty;

	public int Level { get; init; }

	public bool IsActiveRole { get; init; }

	public string DisplayText { get; init; } = string.Empty;

	public string ShortDisplayText { get; init; } = string.Empty;

	public override string ToString()
	{
		return DisplayText;
	}
}
