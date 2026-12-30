using System;
using System.Globalization;
using System.Text.Json.Serialization;
using FufuLauncher.Helpers;
using Microsoft.UI.Xaml;

namespace FufuLauncher.Models;

public sealed class CloudArchiveItem
{
	[JsonPropertyName("data_type")]
	public string DataType { get; set; } = string.Empty;

	[JsonPropertyName("slot")]
	public string Slot { get; set; } = string.Empty;

	[JsonPropertyName("compressed_size")]
	public long CompressedSize { get; set; }

	[JsonPropertyName("raw_size")]
	public long RawSize { get; set; }

	[JsonPropertyName("sha256")]
	public string Sha256 { get; set; } = string.Empty;

	[JsonPropertyName("created_at")]
	[JsonConverter(typeof(FlexibleTimestampConverter))]
	public string CreatedAt { get; set; } = string.Empty;

	[JsonPropertyName("updated_at")]
	[JsonConverter(typeof(FlexibleTimestampConverter))]
	public string UpdatedAt { get; set; } = string.Empty;

	public string TypeBadge => DataType.ToLowerInvariant() switch
	{
		"uiaf" => "CloudSync_TypeBadgeUiaf".GetLocalized(), 
		"uigf" => "CloudSync_TypeBadgeUigf".GetLocalized(), 
		"playtime" => "CloudSync_TypeBadgePlayTime".GetLocalized(), 
		"challenge" => "CloudSync_TypeBadgeChallenge".GetLocalized(), 
		_ => DataType.ToUpperInvariant(), 
	};

	public bool IsUiaf => string.Equals(DataType, "uiaf", StringComparison.OrdinalIgnoreCase);

	public bool IsUigf => string.Equals(DataType, "uigf", StringComparison.OrdinalIgnoreCase);

	public bool IsPlayTime => string.Equals(DataType, "playtime", StringComparison.OrdinalIgnoreCase);

	public bool IsChallenge => string.Equals(DataType, "challenge", StringComparison.OrdinalIgnoreCase);

	public bool CanMergeToLocal
	{
		get
		{
			if (!IsPlayTime && !IsChallenge && !IsUiaf)
			{
				return IsUigf;
			}
			return true;
		}
	}

	public Visibility PlayTimeMergeVisibility
	{
		get
		{
			if (!IsPlayTime)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility MergeToLocalVisibility
	{
		get
		{
			if (!CanMergeToLocal)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public string SizeSummary => string.Format("CloudSync_SizeSummaryFormat".GetLocalized(), FormatBytes(CompressedSize), FormatBytes(RawSize));

	public string UpdatedAtLocalText => FormatIsoTimestamp(UpdatedAt);

	public static string FormatBytes(long bytes)
	{
		if (bytes >= 1024)
		{
			if (bytes >= 1048576)
			{
				return $"{(double)bytes / 1048576.0:F2} MB";
			}
			return $"{(double)bytes / 1024.0:F2} KB";
		}
		return $"{bytes} B";
	}

	public static string FormatIsoTimestamp(string? iso)
	{
		if (string.IsNullOrWhiteSpace(iso))
		{
			return "-";
		}
		string text = iso.Trim();
		if (long.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			if (result <= 0)
			{
				return "-";
			}
			return ((result < 10000000000L) ? DateTimeOffset.FromUnixTimeSeconds(result) : DateTimeOffset.FromUnixTimeMilliseconds(result)).ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");
		}
		if (!DateTimeOffset.TryParse(text, out var result2))
		{
			return text;
		}
		return result2.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");
	}
}
