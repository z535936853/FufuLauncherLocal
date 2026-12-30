using System;

namespace FufuLauncher.Services.GameServer;

internal sealed record CutscenePersistentStatus(bool Exists, string PersistentDirectory, string? CurrentResRevision, string? CurrentSilenceRevision, string? CurrentDataRevision, string? DetectedLogVersionTag, string? DetectedLogRes, string? DetectedLogSilence, string? DetectedLogData, bool HasBaseRevision, int CacheVersionsCount, bool HasResRemote, bool HasResPersist, bool HasDataRemote, bool HasDataPersist, bool HasSilenceRemote, bool HasSilencePersist, bool HasBackup, DateTimeOffset? BackupTimestamp);
