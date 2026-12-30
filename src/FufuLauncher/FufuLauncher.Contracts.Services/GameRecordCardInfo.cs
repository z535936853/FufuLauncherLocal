using System.Collections.Generic;

namespace FufuLauncher.Contracts.Services;

public record GameRecordCardInfo(string game_role_id, string nickname, string region_name, int level, List<GameDataItem> data);
