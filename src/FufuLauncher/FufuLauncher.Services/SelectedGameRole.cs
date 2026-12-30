using System.Collections.Generic;
using FufuLauncher.Contracts.Services;

namespace FufuLauncher.Services;

public sealed record SelectedGameRole(string AccountId, string ServerType, GameRoleInfo Role, Dictionary<string, string> Cookies);
