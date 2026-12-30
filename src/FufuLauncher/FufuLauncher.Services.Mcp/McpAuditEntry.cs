using System;

namespace FufuLauncher.Services.Mcp;

public sealed record McpAuditEntry(DateTimeOffset Timestamp, string RemoteAddress, McpAuditKind Kind, string Action, bool Success, int DurationMs, string? Detail);
