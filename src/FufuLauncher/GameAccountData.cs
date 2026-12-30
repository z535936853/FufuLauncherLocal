using System;

public class GameAccountData
{
	public Guid Id { get; set; }

	public string Name { get; set; } = string.Empty;

	public string SdkData { get; set; } = string.Empty;

	public DateTime LastUsed { get; set; }

	public string? Remark { get; set; }
}
