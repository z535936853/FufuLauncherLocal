using System;

namespace FufuLauncher.Models;

public sealed class ServiceStatusDay
{
	public DateOnly Date { get; init; }

	public double Ratio { get; init; }

	public bool HasData { get; init; }
}
