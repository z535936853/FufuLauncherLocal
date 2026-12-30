namespace FufuLauncher.Services.Mcp;

public sealed record McpAgentDescriptor(McpAgentId Id, string DisplayName, McpConfigFormat Format, bool SupportsDshProfile, string? NoteKey);
