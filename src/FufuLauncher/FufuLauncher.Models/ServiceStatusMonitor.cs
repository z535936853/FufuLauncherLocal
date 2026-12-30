using System;
using System.Collections.Generic;
using System.Globalization;
using FufuLauncher.Helpers;
using Microsoft.UI.Xaml.Media;
using Windows.UI;

namespace FufuLauncher.Models;

public sealed class ServiceStatusMonitor
{
	private static readonly SolidColorBrush OperationalBrush = new SolidColorBrush(Color.FromArgb(byte.MaxValue, 46, 160, 67));

	private static readonly SolidColorBrush DegradedBrush = new SolidColorBrush(Color.FromArgb(byte.MaxValue, 210, 153, 34));

	private static readonly SolidColorBrush OutageBrush = new SolidColorBrush(Color.FromArgb(byte.MaxValue, 218, 54, 51));

	private static readonly SolidColorBrush PausedBrush = new SolidColorBrush(Color.FromArgb(byte.MaxValue, 139, 148, 158));

	private static readonly SolidColorBrush UnknownBrush = new SolidColorBrush(Color.FromArgb(byte.MaxValue, 139, 148, 158));

	public int MonitorId { get; init; }

	public string Name { get; init; } = string.Empty;

	public string StatusClass { get; init; } = string.Empty;

	public IReadOnlyList<ServiceStatusDay> Days { get; init; } = Array.Empty<ServiceStatusDay>();

	public double Uptime90 { get; init; }

	public DateTime? LastDowntime { get; init; }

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
		"paused" => PausedBrush, 
		_ => UnknownBrush, 
	};

	public string Uptime90Text => $"{Uptime90:0.00}%";

	public string CaptionText
	{
		get
		{
			string statusText = StatusText;
			DateTime? lastDowntime = LastDowntime;
			if (lastDowntime.HasValue)
			{
				DateTime valueOrDefault = lastDowntime.GetValueOrDefault();
				string text = string.Format("ServiceStatus_LastIncident".GetLocalized(), valueOrDefault.ToString("MM-dd HH:mm", CultureInfo.InvariantCulture));
				return statusText + " · " + text;
			}
			string statusClass = StatusClass;
			if ((statusClass == "success" || statusClass == "warning") ? true : false)
			{
				return statusText + " · " + "ServiceStatus_NoIncidents".GetLocalized();
			}
			return statusText;
		}
	}
}
