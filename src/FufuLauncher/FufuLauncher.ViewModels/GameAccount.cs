using System;

namespace FufuLauncher.ViewModels;

public class GameAccount
{
	public Guid InnerId { get; set; } = Guid.NewGuid();

	public string Name { get; set; } = string.Empty;

	public string MihoyoSDK { get; set; } = string.Empty;

	public string? Mid { get; set; }

	public string? MacAddress { get; set; }

	public bool IsExpired { get; set; }

	public DateTime? LastUsed { get; set; }

	public static GameAccount Create(string name, string sdk, string? mid, string? mac)
	{
		return new GameAccount
		{
			Name = name,
			MihoyoSDK = sdk,
			Mid = mid,
			MacAddress = mac,
			LastUsed = DateTime.Now
		};
	}
}
