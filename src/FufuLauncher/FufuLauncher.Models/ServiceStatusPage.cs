using System;
using System.Collections.Generic;

namespace FufuLauncher.Models;

public sealed class ServiceStatusPage
{
	public IReadOnlyList<ServiceStatusMonitor> Monitors { get; init; } = Array.Empty<ServiceStatusMonitor>();

	public int TotalMonitors { get; init; }

	public int PerPage { get; init; } = 30;

	public int UpCount { get; init; }

	public int DownCount { get; init; }

	public int PausedCount { get; init; }
}
