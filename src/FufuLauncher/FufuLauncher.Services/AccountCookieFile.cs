using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FufuLauncher.Services;

public sealed record AccountCookieFile([property: JsonPropertyName("cookies")] Dictionary<string, string> Cookies);
