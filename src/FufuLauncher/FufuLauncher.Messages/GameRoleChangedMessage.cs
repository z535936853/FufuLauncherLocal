namespace FufuLauncher.Messages;

public sealed record GameRoleChangedMessage(string AccountId, string Uid, string Region);
