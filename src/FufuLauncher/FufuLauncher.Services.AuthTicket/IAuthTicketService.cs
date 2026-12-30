using System.Threading.Tasks;

namespace FufuLauncher.Services.AuthTicket;

public interface IAuthTicketService
{
	Task<AuthTicketResult> CreateAuthTicketAsync(string accountId);
}
