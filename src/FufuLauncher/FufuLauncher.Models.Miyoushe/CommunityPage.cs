using System.Collections.Generic;

namespace FufuLauncher.Models.Miyoushe;

public sealed record CommunityPage<T>(IReadOnlyList<T> Items, string Cursor, bool IsLast);
