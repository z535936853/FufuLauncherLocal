using System;
using System.Collections.Generic;
using FufuLauncher.Contracts.Services;

namespace FufuLauncher.Models;

public class AccountEntry
{
	public string Id { get; set; }

	public string Stuid { get; set; }

	public string ServerType { get; set; }

	public string CookieFilePath { get; set; }

	public string Nickname { get; set; }

	public string AvatarUrl { get; set; }

	public string? AvatarPendantUrl { get; set; }

	public string GameUid { get; set; }

	public string GameRegion { get; set; } = "";

	public List<GameRoleInfo>? GameRoles { get; set; }

	public DateTime LastLoginTime { get; set; }

	public int CookieVersion { get; set; }

	public DateTime UpdatedAt { get; set; }
}
