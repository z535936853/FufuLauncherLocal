using System.Collections.Generic;
using System.Linq;
using System.Text;
using FufuLauncher.Helpers;
using FufuLauncher.Messages;

namespace FufuLauncher.Models;

public class UnifiedCheckinResult
{
	private IEnumerable<CheckinTypeResult> ExecutedResults => new CheckinTypeResult[3] { GameResult, CommunityResult, CloudGameResult }.Where((CheckinTypeResult r) => r.Executed);

	public bool HasNewCheckinResults => ExecutedResults.Any((CheckinTypeResult r) => !r.Success || r.SuccessCount > 0 || r.FailCount > 0);

	public bool OverallSuccess
	{
		get
		{
			List<CheckinTypeResult> list = ExecutedResults.ToList();
			if (list.Count > 0)
			{
				return list.All((CheckinTypeResult r) => r.Success);
			}
			return false;
		}
	}

	public NotificationType NotificationType
	{
		get
		{
			List<CheckinTypeResult> list = ExecutedResults.ToList();
			if (list.Count == 0)
			{
				return NotificationType.Error;
			}
			if (list.All((CheckinTypeResult r) => r.Success))
			{
				return NotificationType.Success;
			}
			if (list.Any((CheckinTypeResult r) => r.Success) && list.Any((CheckinTypeResult r) => !r.Success))
			{
				return NotificationType.Warning;
			}
			return NotificationType.Error;
		}
	}

	public CheckinTypeResult GameResult { get; set; } = new CheckinTypeResult
	{
		TypeName = "Checkin_GameCheckin".GetLocalized()
	};

	public CheckinTypeResult CommunityResult { get; set; } = new CheckinTypeResult
	{
		TypeName = "Checkin_CommunityCheckin".GetLocalized()
	};

	public CheckinTypeResult CloudGameResult { get; set; } = new CheckinTypeResult
	{
		TypeName = "CheckinCloud_Title".GetLocalized()
	};

	public string SummaryMessage { get; set; } = "";

	public string GameSignDays { get; set; } = "";

	public string GameRewardItem { get; set; } = "";

	public List<AccountCheckinDetail> AccountResults { get; set; } = new List<AccountCheckinDetail>();

	public string GetDetailedSummary()
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (AccountCheckinDetail accountResult in AccountResults)
		{
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder3 = stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(2, 1, stringBuilder2);
			handler.AppendLiteral("[");
			handler.AppendFormatted(accountResult.Nickname);
			handler.AppendLiteral("]");
			stringBuilder3.AppendLine(ref handler);
			foreach (var item in accountResult.Items)
			{
				string value = ((item.Success == true) ? "Status_Completed".GetLocalized() : ((item.Success == false) ? "Status_Failure".GetLocalized() : "Status_Skipped".GetLocalized()));
				string value2 = (string.IsNullOrEmpty(item.Message) ? "" : (" - " + item.Message));
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder4 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(4, 3, stringBuilder2);
				handler.AppendLiteral("  ");
				handler.AppendFormatted(item.TypeName);
				handler.AppendLiteral(": ");
				handler.AppendFormatted(value);
				handler.AppendFormatted(value2);
				stringBuilder4.AppendLine(ref handler);
			}
		}
		stringBuilder.AppendLine(SummaryMessage);
		return stringBuilder.ToString().TrimEnd();
	}
}
