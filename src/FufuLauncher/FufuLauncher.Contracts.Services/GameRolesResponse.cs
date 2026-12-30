namespace FufuLauncher.Contracts.Services;

public record GameRolesResponse(int retcode, string message, GameRolesData? data);
