using System.Threading.Tasks;

namespace FufuLauncher.Services.MiHoYo.DailyNote;

public class DailyNoteCardService
{
	private readonly DailyNoteService _dailyNoteService = new DailyNoteService();

	public async Task<DailyNoteCardData> LoadCardDataAsync(string roleId, string server, string? accountId = null)
	{
		return await _dailyNoteService.GetDailyNoteAsync(roleId, server, accountId);
	}
}
