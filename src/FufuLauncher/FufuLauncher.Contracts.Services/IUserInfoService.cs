using System.Threading.Tasks;

namespace FufuLauncher.Contracts.Services;

public interface IUserInfoService
{
	Task<GameRolesResponse> GetUserGameRolesAsync(string cookie, string serverType);

	Task<UserFullInfoResponse> GetUserFullInfoAsync(string cookie, string serverType);

	Task<GameRecordCardResponse> GetGameRecordCardAsync(string stuid, string cookie);
}
