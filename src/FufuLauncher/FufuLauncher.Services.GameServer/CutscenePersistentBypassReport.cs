using System.Collections.Generic;

namespace FufuLauncher.Services.GameServer;

internal sealed record CutscenePersistentBypassReport(IReadOnlyList<string> DeletedFiles, IReadOnlyList<string> PromotedFiles, IReadOnlyList<string> WrittenRevisions, IReadOnlyList<string> Notes, string BackupDirectory);
