using System.Collections.Generic;
using System.Linq;
using FufuLauncher.Helpers;

namespace FufuLauncher.Models;

public class CheckinTypeResult
{
	public string TypeName { get; set; } = "";

	public bool Executed { get; set; }

	public bool Success { get; set; }

	public string Message { get; set; } = "";

	public int SuccessCount { get; set; }

	public int FailCount { get; set; }

	public int SkippedCount { get; set; }

	public List<string> Details { get; set; } = new List<string>();

	public string GetSummary()
	{
		string text = ((SuccessCount > 0) ? string.Format("Checkin_AccountsSuccess".GetLocalized(), SuccessCount) : "");
		string text2 = ((FailCount > 0) ? string.Format("Checkin_AccountsFailed".GetLocalized(), FailCount) : "");
		if (!string.IsNullOrEmpty(text))
		{
			string.IsNullOrEmpty(text2);
		}
		string text3 = string.Join("，", new string[2] { text, text2 }.Where((string s) => !string.IsNullOrEmpty(s)));
		if (!string.IsNullOrEmpty(Message))
		{
			text3 = text3 + " | " + Message;
		}
		return text3;
	}
}
