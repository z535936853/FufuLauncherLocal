namespace FufuLauncher.Contracts.Services;

public record GameRecordCardResponse(int retcode, string message, GameRecordCardData? data);
