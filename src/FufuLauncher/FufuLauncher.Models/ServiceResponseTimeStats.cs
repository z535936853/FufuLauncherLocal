namespace FufuLauncher.Models;

public sealed class ServiceResponseTimeStats
{
	public double Average { get; init; }

	public double Min { get; init; }

	public double Max { get; init; }

	public int TotalRequests { get; init; }
}
