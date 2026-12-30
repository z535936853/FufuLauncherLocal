using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Messages;

namespace FufuLauncher.Helpers;

public class RedeemCodeReminderService
{
	private readonly ILocalSettingsService _localSettingsService;

	private const string FingerprintSettingKey = "LastRedeemCodeFingerprint";

	private const string LastReminderDateSettingKey = "LastRedeemCodeReminderDate";

	public RedeemCodeReminderService(ILocalSettingsService localSettingsService)
	{
		_localSettingsService = localSettingsService;
	}

	public async Task CheckRedeemCodesAsync(Action<NotificationMessage> showNotificationAction)
	{
		_ = 6;
		try
		{
			bool isOs = false;
			if (await _localSettingsService.ReadSettingAsync("GameInstallationPath") is string text && !string.IsNullOrEmpty(text))
			{
				string text2 = text;
				if (File.Exists(text2))
				{
					text2 = Path.GetDirectoryName(text2) ?? text2;
				}
				isOs = text2 != null && File.Exists(Path.Combine(text2, "GenshinImpact.exe"));
			}
			List<RedeemCodeItem> codesList = await FetchRedeemCodesAsync(isOs);
			if (codesList != null && codesList.Count != 0)
			{
				string currentFingerprint = ComputeFingerprint(codesList);
				string text3 = (await _localSettingsService.ReadSettingAsync("LastRedeemCodeFingerprint"))?.ToString();
				string todayStr = DateTime.Now.ToString("yyyy-MM-dd");
				if (string.IsNullOrEmpty(text3))
				{
					await _localSettingsService.SaveSettingAsync("LastRedeemCodeFingerprint", currentFingerprint);
				}
				else if (text3 != currentFingerprint)
				{
					await NotifyNewCodesAsync(codesList, showNotificationAction);
					await _localSettingsService.SaveSettingAsync("LastRedeemCodeFingerprint", currentFingerprint);
				}
				else
				{
					await CheckExpiringTodayAsync(codesList, todayStr, showNotificationAction);
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private async Task<List<RedeemCodeItem>?> FetchRedeemCodesAsync(bool isOs)
	{
		using HttpClient client = new HttpClient();
		client.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64)");
		JsonSerializerOptions options = new JsonSerializerOptions
		{
			PropertyNameCaseInsensitive = true,
			AllowTrailingCommas = true,
			ReadCommentHandling = JsonCommentHandling.Skip
		};
		if (isOs)
		{
			return (from c in JsonSerializer.Deserialize<HoyoCodeResponse>(await client.GetStringAsync("https://hoyo-codes.seria.moe/codes?game=genshin"), options)?.Codes?.Where((HoyoCodeItem c) => string.Equals(c.Status, "OK", StringComparison.OrdinalIgnoreCase))
				select new RedeemCodeItem
				{
					Title = c.Rewards,
					Codes = new List<string> { c.Code }
				}).ToList();
		}
		return JsonSerializer.Deserialize<List<RedeemCodeItem>>(await client.GetStringAsync("https://cnb.cool/bettergi/genshin-redeem-code/-/git/raw/main/codes.json"), options);
	}

	private static string ComputeFingerprint(List<RedeemCodeItem> codes)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (RedeemCodeItem item in codes.OrderBy((RedeemCodeItem c) => c.Title))
		{
			stringBuilder.Append(item.Title);
			stringBuilder.Append('|');
			foreach (string item2 in item.Codes.OrderBy((string x) => x))
			{
				stringBuilder.Append(item2);
				stringBuilder.Append(',');
			}
			stringBuilder.Append('|');
			stringBuilder.Append(item.Valid);
			stringBuilder.Append('|');
			stringBuilder.Append(item.Time);
			stringBuilder.Append(';');
		}
		return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(stringBuilder.ToString()))).ToLowerInvariant();
	}

	private static string FormatRemainingTime(string? validStr)
	{
		if (string.IsNullOrEmpty(validStr))
		{
			return "Status_Unknown".GetLocalized();
		}
		Match match = Regex.Match(validStr, "(\\d{4}[-/]\\d{1,2}[-/]\\d{1,2})");
		if (!match.Success)
		{
			return validStr;
		}
		if (DateTime.TryParse(match.Groups[1].Value, out var result))
		{
			MatchCollection matchCollection = Regex.Matches(validStr, "(\\d{4}[-/]\\d{1,2}[-/]\\d{1,2})");
			if (matchCollection.Count >= 2 && DateTime.TryParse(matchCollection[1].Value, out var result2))
			{
				result = result2;
			}
			TimeSpan timeSpan = result.Date - DateTime.Now.Date;
			if (timeSpan.TotalDays < 0.0)
			{
				return "RedeemCode_Expired".GetLocalized();
			}
			if (timeSpan.TotalDays == 0.0)
			{
				return "RedeemCode_ExpiringToday".GetLocalized();
			}
			if (timeSpan.TotalDays < 1.0)
			{
				return string.Format("RedeemCode_HoursLeft".GetLocalized(), timeSpan.Hours);
			}
			_ = timeSpan.TotalDays;
			_ = 30.0;
			return string.Format("RedeemCode_DaysLeft".GetLocalized(), (int)timeSpan.TotalDays);
		}
		return validStr;
	}

	private static async Task NotifyNewCodesAsync(List<RedeemCodeItem> codes, Action<NotificationMessage> showNotificationAction)
	{
		List<RedeemCodeItem> list = codes.Take(5).ToList();
		List<string> list2 = new List<string>();
		List<string> list3 = new List<string>();
		foreach (RedeemCodeItem item in list)
		{
			string value = FormatRemainingTime((!string.IsNullOrEmpty(item.Valid)) ? item.Valid : item.Time);
			string value2 = string.Join(", ", item.Codes.Take(3));
			list2.Add($"• {item.Title} → {value2}（{value}）");
			list3.AddRange(item.Codes.Take(3));
		}
		if (codes.Count > 5)
		{
			list2.Add(string.Format("RedeemCode_MoreEvents".GetLocalized(), codes.Count - 5));
		}
		NotificationMessage obj = new NotificationMessage("RedeemCode_NewPublished".GetLocalized(), string.Format("RedeemCode_NewContent".GetLocalized(), string.Join("\n", list2)), NotificationType.Information, 0, string.Join("\n", list3));
		showNotificationAction?.Invoke(obj);
		await Task.CompletedTask;
	}

	private async Task CheckExpiringTodayAsync(List<RedeemCodeItem> codes, string todayStr, Action<NotificationMessage> showNotificationAction)
	{
		object obj = await _localSettingsService.ReadSettingAsync("LastRedeemCodeReminderDate");
		if (obj != null && obj.ToString() == todayStr)
		{
			return;
		}
		List<RedeemCodeItem> list = codes.Where((RedeemCodeItem c) => (!string.IsNullOrEmpty(c.Valid) && c.Valid.Contains(todayStr)) || (!string.IsNullOrEmpty(c.Time) && c.Time.Contains(todayStr))).ToList();
		if (list.Count > 0)
		{
			string arg = string.Join("、", list.Select((RedeemCodeItem c) => c.Title));
			string text = string.Join("\n", list.SelectMany((RedeemCodeItem c) => c.Codes));
			NotificationMessage obj2 = new NotificationMessage("RedeemCode_ExpiringTitle".GetLocalized(), string.Format("RedeemCode_ExpiringContent".GetLocalized(), arg, text), NotificationType.Warning, 0, text);
			showNotificationAction?.Invoke(obj2);
			await _localSettingsService.SaveSettingAsync("LastRedeemCodeReminderDate", todayStr);
		}
	}
}
