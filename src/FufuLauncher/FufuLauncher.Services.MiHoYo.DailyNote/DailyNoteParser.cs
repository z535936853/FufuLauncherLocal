using System;
using System.Text.Json;
using FufuLauncher.Helpers;

namespace FufuLauncher.Services.MiHoYo.DailyNote;

public static class DailyNoteParser
{
	public static DailyNoteCardData Parse(string json)
	{
		using JsonDocument jsonDocument = JsonDocument.Parse(json);
		JsonElement rootElement = jsonDocument.RootElement;
		JsonElement value;
		int num = (rootElement.TryGetProperty("retcode", out value) ? value.GetInt32() : (-1));
		if (num != 0)
		{
			JsonElement value3;
			string value2 = (rootElement.TryGetProperty("message", out value3) ? value3.GetString() : "Status_UnknownError".GetLocalized());
			string arg = (string.IsNullOrWhiteSpace(value2) ? string.Format("DailyNote_ApiError".GetLocalized(), num) : $"{value2}，retcode={num}");
			throw new DailyNoteApiException(num, string.Format("DailyNote_GetFailed".GetLocalized(), arg));
		}
		if (!rootElement.TryGetProperty("data", out var value4))
		{
			throw new InvalidOperationException("DailyNote_InvalidResponse".GetLocalized());
		}
		JsonElement value5;
		JsonElement value6;
		JsonElement value7;
		JsonElement value8;
		JsonElement value9;
		JsonElement value10;
		JsonElement value11;
		JsonElement value12;
		DailyNoteCardData dailyNoteCardData = new DailyNoteCardData
		{
			CurrentResin = (value4.TryGetProperty("current_resin", out value5) ? value5.GetInt32() : 0),
			MaxResin = (value4.TryGetProperty("max_resin", out value6) ? value6.GetInt32() : 160),
			FinishedTaskNum = (value4.TryGetProperty("finished_task_num", out value7) ? value7.GetInt32() : 0),
			TotalTaskNum = (value4.TryGetProperty("total_task_num", out value8) ? value8.GetInt32() : 4),
			CurrentHomeCoin = (value4.TryGetProperty("current_home_coin", out value9) ? value9.GetInt32() : 0),
			MaxHomeCoin = (value4.TryGetProperty("max_home_coin", out value10) ? value10.GetInt32() : 2400),
			CurrentExpeditionNum = (value4.TryGetProperty("current_expedition_num", out value11) ? value11.GetInt32() : 0),
			MaxExpeditionNum = (value4.TryGetProperty("max_expedition_num", out value12) ? value12.GetInt32() : 5)
		};
		if (value4.TryGetProperty("transformer", out var value13))
		{
			dailyNoteCardData.IsTransformerObtained = value13.TryGetProperty("obtained", out var value14) && value14.GetBoolean();
			if (value13.TryGetProperty("recovery_time", out var value15))
			{
				if (!value15.TryGetProperty("reached", out var value16) || !value16.GetBoolean())
				{
					JsonElement value17;
					int num2 = (value15.TryGetProperty("Day", out value17) ? value17.GetInt32() : 0);
					JsonElement value18;
					int num3 = (value15.TryGetProperty("Hour", out value18) ? value18.GetInt32() : 0);
					JsonElement value19;
					int num4 = (value15.TryGetProperty("Minute", out value19) ? value19.GetInt32() : 0);
					dailyNoteCardData.TransformerRecoveryTime = string.Format("DailyNote_TransformerTime".GetLocalized(), num2, num3, num4);
				}
				else
				{
					dailyNoteCardData.TransformerRecoveryTime = (dailyNoteCardData.IsTransformerObtained ? "DailyNote_Claimed".GetLocalized() : "DailyNote_Unclaimed".GetLocalized());
				}
			}
		}
		return dailyNoteCardData;
	}
}
