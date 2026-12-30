using System.Collections.Generic;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Models;

namespace FufuLauncher.Services;

public sealed record GachaAccountRole(AccountEntry Account, GameRoleInfo Role, Dictionary<string, string> Cookies);
