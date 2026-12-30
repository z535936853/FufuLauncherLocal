using System;
using System.Collections.Generic;
using FufuLauncher.Helpers;
using Microsoft.UI.Xaml.Media;
using Windows.UI;

namespace FufuLauncher.Models;

public sealed class ServiceMonitorDetail
{
	private static readonly SolidColorBrush OperationalBrush = new SolidColorBrush(Color.FromArgb(byte.MaxValue, 46, 160, 67));

	private static readonly SolidColorBrush DegradedBrush = new SolidColorBrush(Color.FromArgb(byte.MaxValue, 210, 153, 34));

	private static readonly SolidColorBrush OutageBrush = new SolidColorBrush(Color.FromArgb(byte.MaxValue, 218, 54, 51));

	private static readonly SolidColorBrush UnknownBrush = new SolidColorBrush(Color.FromArgb(byte.MaxValue, 139, 148, 158));

	public int MonitorId { get; init; }

	public string Name { get; init; } = string.Empty;

	public string StatusClass { get; init; } = string.Empty;

	public string Type { get; init; } = string.Empty;

	public string CheckInterval { get; init; } = string.Empty;

	public DateTime? CreatedAt { get; init; }

	public string? Url { get; init; }

	public string? Timezone { get; init; }

	public IReadOnlyList<ServiceStatusDay> Days { get; init; } = Array.Empty<ServiceStatusDay>();

	public IReadOnlyList<ServiceResponseTimePoint> ResponseTimes { get; init; } = Array.Empty<ServiceResponseTimePoint>();

	public ServiceResponseTimeStats ResponseTimeStats { get; init; } = new ServiceResponseTimeStats();

	public IReadOnlyList<ServiceMonitorEvent> Events { get; init; } = Array.Empty<ServiceMonitorEvent>();

	public IReadOnlyList<string> Regions { get; init; } = Array.Empty<string>();

	public double Uptime1 { get; init; }

	public double Uptime7 { get; init; }

	public double Uptime30 { get; init; }

	public double Uptime90 { get; init; }

	public string StatusText => StatusClass switch
	{
		"success" => "ServiceStatus_Operational".GetLocalized(), 
		"warning" => "ServiceStatus_Degraded".GetLocalized(), 
		"danger" => "ServiceStatus_Outage".GetLocalized(), 
		"paused" => "ServiceStatus_Paused".GetLocalized(), 
		_ => "ServiceStatus_Unknown".GetLocalized(), 
	};

	public Brush StatusBrush => StatusClass switch
	{
		"success" => OperationalBrush, 
		"warning" => DegradedBrush, 
		"danger" => OutageBrush, 
		_ => UnknownBrush, 
	};

	public string HeaderCaption
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(Type))
			{
				return StatusText + " · " + Type;
			}
			return StatusText;
		}
	}

	public string Uptime1Text => $"{Uptime1:0.000}%";

	public string Uptime7Text => $"{Uptime7:0.000}%";

	public string Uptime30Text => $"{Uptime30:0.000}%";

	public string Uptime90Text => $"{Uptime90:0.000}%";

	public string AverageResponseText
	{
		get
		{
			if (!(ResponseTimeStats.Average > 0.0))
			{
				return "--";
			}
			return $"{ResponseTimeStats.Average:0}ms";
		}
	}

	public string MaxResponseText
	{
		get
		{
			if (!(ResponseTimeStats.Max > 0.0))
			{
				return "--";
			}
			return $"{ResponseTimeStats.Max:0}ms";
		}
	}

	public string MinResponseText
	{
		get
		{
			if (!(ResponseTimeStats.Min > 0.0))
			{
				return "--";
			}
			return $"{ResponseTimeStats.Min:0}ms";
		}
	}

	public string TotalChecksText
	{
		get
		{
			if (ResponseTimeStats.TotalRequests <= 0)
			{
				return "--";
			}
			return ResponseTimeStats.TotalRequests.ToString();
		}
	}

	public bool HasResponseTimes => ResponseTimes.Count > 0;

	public bool HasEvents => Events.Count > 0;
}
