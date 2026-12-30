namespace FufuLauncher.Contracts.Services;

public record UserFullInfoResponse(int retcode, string message, UserFullInfoData? data);
