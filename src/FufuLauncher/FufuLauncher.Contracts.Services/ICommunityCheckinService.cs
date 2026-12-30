using System.Threading.Tasks;
using FufuLauncher.Models;

namespace FufuLauncher.Contracts.Services;

public interface ICommunityCheckinService
{
	Task<CheckinTypeResult> ExecuteCheckinAsync(AccountCredentials account);
}
