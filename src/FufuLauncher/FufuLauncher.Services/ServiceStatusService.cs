using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Constants;
using FufuLauncher.Models;

namespace FufuLauncher.Services;

public sealed class ServiceStatusService
{
	private static readonly HttpClient Client = CreateClient();

	private static HttpClient CreateClient()
	{
		HttpClient httpClient = new HttpClient();
		httpClient.Timeout = TimeSpan.FromSeconds(15.0);
		httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("FufuLauncher/1.7");
		httpClient.DefaultRequestHeaders.Accept.ParseAdd("application/json");
		return httpClient;
	}

	public async Task<ServiceStatusPage> GetPageAsync(int page, CancellationToken cancellationToken = default(CancellationToken))
	{
		using HttpResponseMessage response = await Client.GetAsync(ApiEndpoints.GetStatsMonitorListUrl(page), cancellationToken);
		response.EnsureSuccessStatusCode();
		ServiceStatusPage result;
		await using (Stream stream = await response.Content.ReadAsStreamAsync(cancellationToken))
		{
			using JsonDocument jsonDocument = await JsonDocument.ParseAsync(stream, default(JsonDocumentOptions), cancellationToken);
			JsonElement rootElement = jsonDocument.RootElement;
			if (rootElement.TryGetProperty("status", out var value) && !string.Equals(value.GetString(), "ok", StringComparison.OrdinalIgnoreCase))
			{
				throw new InvalidOperationException("Service status request failed.");
			}
			List<ServiceStatusMonitor> list = new List<ServiceStatusMonitor>();
			if (rootElement.TryGetProperty("data", out var value2) && value2.ValueKind == JsonValueKind.Array)
			{
				foreach (JsonElement item in value2.EnumerateArray())
				{
					ServiceStatusMonitor serviceStatusMonitor = ParseMonitor(item);
					if (serviceStatusMonitor != null)
					{
						list.Add(serviceStatusMonitor);
					}
				}
			}
			int totalMonitors = 0;
			int perPage = 30;
			if (rootElement.TryGetProperty("psp", out var value3))
			{
				totalMonitors = GetInt32(value3, "totalMonitors");
				int @int = GetInt32(value3, "perPage");
				if (@int > 0)
				{
					perPage = @int;
				}
			}
			int upCount;
			int downCount;
			int pausedCount;
			if (rootElement.TryGetProperty("statistics", out var value4) && value4.TryGetProperty("counts", out var value5))
			{
				upCount = GetInt32(value5, "up");
				downCount = GetInt32(value5, "down");
				pausedCount = GetInt32(value5, "paused");
			}
			else
			{
				upCount = list.Count((ServiceStatusMonitor m) => m.StatusClass == "success");
				downCount = list.Count((ServiceStatusMonitor m) => m.StatusClass == "danger");
				pausedCount = list.Count((ServiceStatusMonitor m) => m.StatusClass == "paused");
			}
			result = new ServiceStatusPage
			{
				Monitors = list,
				TotalMonitors = totalMonitors,
				PerPage = perPage,
				UpCount = upCount,
				DownCount = downCount,
				PausedCount = pausedCount
			};
		}
		return result;
	}

	public async Task<ServiceMonitorDetail> GetMonitorDetailAsync(int monitorId, CancellationToken cancellationToken = default(CancellationToken))
	{
		using HttpResponseMessage response = await Client.GetAsync(ApiEndpoints.GetStatsMonitorDetailUrl(monitorId), cancellationToken);
		response.EnsureSuccessStatusCode();
		ServiceMonitorDetail result2;
		await using (Stream stream = await response.Content.ReadAsStreamAsync(cancellationToken))
		{
			using JsonDocument jsonDocument = await JsonDocument.ParseAsync(stream, default(JsonDocumentOptions), cancellationToken);
			JsonElement rootElement = jsonDocument.RootElement;
			if (rootElement.TryGetProperty("status", out var value) && !string.Equals(value.GetString(), "ok", StringComparison.OrdinalIgnoreCase))
			{
				throw new InvalidOperationException("Service detail request failed.");
			}
			if (!rootElement.TryGetProperty("monitor", out var value2) || value2.ValueKind != JsonValueKind.Object)
			{
				throw new InvalidOperationException("Service detail request failed.");
			}
			List<ServiceResponseTimePoint> list = new List<ServiceResponseTimePoint>();
			if (value2.TryGetProperty("responseTimes", out var value3) && value3.ValueKind == JsonValueKind.Array)
			{
				foreach (JsonElement item in value3.EnumerateArray())
				{
					if (item.ValueKind == JsonValueKind.Object)
					{
						DateTime? time = null;
						if (TryParseResponseTime(GetString(item, "datetime"), out var value4))
						{
							time = value4;
						}
						list.Add(new ServiceResponseTimePoint
						{
							Value = GetDouble(item, "value"),
							Time = time
						});
					}
				}
			}
			List<string> list2 = new List<string>();
			if (value2.TryGetProperty("regions", out var value5) && value5.ValueKind == JsonValueKind.Array)
			{
				foreach (JsonElement item2 in value5.EnumerateArray())
				{
					string text = ((item2.ValueKind == JsonValueKind.String) ? item2.GetString() : null);
					if (!string.IsNullOrWhiteSpace(text))
					{
						list2.Add(text);
					}
				}
			}
			DateTime? createdAt = null;
			if (DateTime.TryParseExact(GetString(value2, "createdAt"), "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out var result))
			{
				createdAt = result;
			}
			string text2 = GetString(value2, "name")?.Trim();
			if (string.IsNullOrEmpty(text2))
			{
				text2 = $"#{monitorId}";
			}
			result2 = new ServiceMonitorDetail
			{
				MonitorId = monitorId,
				Name = text2,
				StatusClass = (GetString(value2, "statusClass") ?? string.Empty),
				Type = (GetString(value2, "type") ?? string.Empty),
				CheckInterval = (GetString(value2, "checkInterval") ?? string.Empty),
				CreatedAt = createdAt,
				Url = GetString(value2, "url"),
				Timezone = GetString(rootElement, "timezone"),
				Days = ParseDays(value2, "dailyRatios"),
				ResponseTimes = list,
				ResponseTimeStats = ParseResponseTimeStats(value2),
				Events = ParseEvents(value2),
				Regions = list2,
				Uptime1 = ParseRatio(value2, "1dRatio"),
				Uptime7 = ParseRatio(value2, "7dRatio"),
				Uptime30 = ParseRatio(value2, "30dRatio"),
				Uptime90 = ParseRatio(value2, "90dRatio")
			};
		}
		return result2;
	}

	private static ServiceStatusMonitor? ParseMonitor(JsonElement item)
	{
		if (item.ValueKind != JsonValueKind.Object)
		{
			return null;
		}
		int @int = GetInt32(item, "monitorId");
		if (@int <= 0)
		{
			return null;
		}
		List<ServiceStatusDay> days = ParseDays(item, "dailyRatios");
		double result = 0.0;
		if (item.TryGetProperty("90dRatio", out var value) && value.ValueKind == JsonValueKind.Object)
		{
			double.TryParse(GetString(value, "ratio"), NumberStyles.Float, CultureInfo.InvariantCulture, out result);
		}
		DateTime? lastDowntime = null;
		if (item.TryGetProperty("lastDowntime", out var value2) && value2.ValueKind == JsonValueKind.Object && DateTime.TryParseExact(GetString(value2, "date"), "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out var result2))
		{
			lastDowntime = result2;
		}
		string text = GetString(item, "name")?.Trim();
		if (string.IsNullOrEmpty(text))
		{
			text = $"#{@int}";
		}
		return new ServiceStatusMonitor
		{
			MonitorId = @int,
			Name = text,
			StatusClass = (GetString(item, "statusClass") ?? string.Empty),
			Days = days,
			Uptime90 = result,
			LastDowntime = lastDowntime
		};
	}

	private static List<ServiceStatusDay> ParseDays(JsonElement parent, string propertyName)
	{
		List<ServiceStatusDay> list = new List<ServiceStatusDay>();
		if (!parent.TryGetProperty(propertyName, out var value) || value.ValueKind != JsonValueKind.Array)
		{
			return list;
		}
		foreach (JsonElement item in value.EnumerateArray())
		{
			if (item.ValueKind == JsonValueKind.Object && DateOnly.TryParseExact(GetString(item, "date"), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var result))
			{
				double result2;
				bool flag = double.TryParse(GetString(item, "ratio"), NumberStyles.Float, CultureInfo.InvariantCulture, out result2);
				list.Add(new ServiceStatusDay
				{
					Date = result,
					Ratio = (flag ? result2 : 0.0),
					HasData = flag
				});
			}
		}
		list.Sort((ServiceStatusDay left, ServiceStatusDay right) => left.Date.CompareTo(right.Date));
		return list;
	}

	private static double ParseRatio(JsonElement parent, string propertyName)
	{
		if (!parent.TryGetProperty(propertyName, out var value) || value.ValueKind != JsonValueKind.Object)
		{
			return 0.0;
		}
		return GetDouble(value, "ratio");
	}

	private static ServiceResponseTimeStats ParseResponseTimeStats(JsonElement monitor)
	{
		if (!monitor.TryGetProperty("responseTimeStats", out var value) || value.ValueKind != JsonValueKind.Object)
		{
			return new ServiceResponseTimeStats();
		}
		return new ServiceResponseTimeStats
		{
			Average = GetDouble(value, "avg_response_time"),
			Min = GetDouble(value, "min_response_time"),
			Max = GetDouble(value, "max_response_time"),
			TotalRequests = GetInt32(value, "total_requests")
		};
	}

	private static List<ServiceMonitorEvent> ParseEvents(JsonElement monitor)
	{
		List<ServiceMonitorEvent> list = new List<ServiceMonitorEvent>();
		if (!monitor.TryGetProperty("logs", out var value) || value.ValueKind != JsonValueKind.Array)
		{
			return list;
		}
		foreach (JsonElement item in value.EnumerateArray())
		{
			if (item.ValueKind != JsonValueKind.Object)
			{
				continue;
			}
			DateTimeOffset? occurredAt = null;
			if (DateTimeOffset.TryParse(GetString(item, "dateGMTISO"), CultureInfo.InvariantCulture, DateTimeStyles.None, out var result))
			{
				occurredAt = result;
			}
			if (!occurredAt.HasValue)
			{
				long @int = GetInt64(item, "time");
				if (@int > 0)
				{
					occurredAt = DateTimeOffset.FromUnixTimeSeconds(@int);
				}
			}
			string reasonCode = null;
			string reasonShort = null;
			string reasonFull = null;
			if (item.TryGetProperty("reason", out var value2) && value2.ValueKind == JsonValueKind.Object)
			{
				reasonCode = GetString(value2, "code");
				if (value2.TryGetProperty("detail", out var value3) && value3.ValueKind == JsonValueKind.Object)
				{
					reasonShort = GetString(value3, "short");
					reasonFull = GetString(value3, "full");
				}
			}
			list.Add(new ServiceMonitorEvent
			{
				Class = (GetString(item, "class") ?? string.Empty),
				Label = (GetString(item, "label") ?? string.Empty),
				OccurredAt = occurredAt,
				DateText = (GetString(item, "date") ?? string.Empty),
				Duration = (GetString(item, "duration") ?? string.Empty),
				ReasonCode = reasonCode,
				ReasonShort = reasonShort,
				ReasonFull = reasonFull
			});
		}
		return list;
	}

	private static bool TryParseResponseTime(string? text, out DateTime value)
	{
		if (!DateTime.TryParseExact(text, "MMMM d, yyyy, HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out value))
		{
			return DateTime.TryParseExact(text, "MMMM d, yyyy, HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out value);
		}
		return true;
	}

	private static string? GetString(JsonElement element, string propertyName)
	{
		if (element.ValueKind != JsonValueKind.Object || !element.TryGetProperty(propertyName, out var value))
		{
			return null;
		}
		return value.ValueKind switch
		{
			JsonValueKind.String => value.GetString(), 
			JsonValueKind.Number => value.GetRawText(), 
			_ => null, 
		};
	}

	private static int GetInt32(JsonElement element, string propertyName)
	{
		if (element.ValueKind != JsonValueKind.Object || !element.TryGetProperty(propertyName, out var value))
		{
			return 0;
		}
		if (value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out var value2))
		{
			return value2;
		}
		if (!int.TryParse((value.ValueKind == JsonValueKind.String) ? value.GetString() : value.GetRawText(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			return 0;
		}
		return result;
	}

	private static long GetInt64(JsonElement element, string propertyName)
	{
		if (element.ValueKind != JsonValueKind.Object || !element.TryGetProperty(propertyName, out var value))
		{
			return 0L;
		}
		if (value.ValueKind == JsonValueKind.Number && value.TryGetInt64(out var value2))
		{
			return value2;
		}
		if (!long.TryParse((value.ValueKind == JsonValueKind.String) ? value.GetString() : value.GetRawText(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			return 0L;
		}
		return result;
	}

	private static double GetDouble(JsonElement element, string propertyName)
	{
		if (element.ValueKind != JsonValueKind.Object || !element.TryGetProperty(propertyName, out var value))
		{
			return 0.0;
		}
		if (value.ValueKind == JsonValueKind.Number && value.TryGetDouble(out var value2))
		{
			return value2;
		}
		if (!double.TryParse((value.ValueKind == JsonValueKind.String) ? value.GetString() : value.GetRawText(), NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
		{
			return 0.0;
		}
		return result;
	}
}
