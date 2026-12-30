namespace FufuLauncher.Models;

public sealed class HutaoUidRankItem
{
	public string Uid { get; init; } = string.Empty;

	public HutaoRecordRankData? Rank { get; init; }

	public string DamageAvatarName { get; init; } = string.Empty;

	public string TakeDamageAvatarName { get; init; } = string.Empty;
}
