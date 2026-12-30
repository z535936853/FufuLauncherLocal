using System.Collections.Generic;

namespace FufuLauncher.Services;

public sealed record GachaAccountRolesResult(List<GachaAccountRole> Roles, List<string> Errors);
