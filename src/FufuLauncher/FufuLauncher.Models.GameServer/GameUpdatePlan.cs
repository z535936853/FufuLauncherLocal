namespace FufuLauncher.Models.GameServer;

public sealed record GameUpdatePlan(GameUpdateOperationKind Kind, string TargetTag, long DownloadTotalBytes, long InstallTotalBytes, bool UsesPatchBuild);
