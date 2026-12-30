using System;

namespace FufuLauncher.Helpers.Serialization;

public static class DateTimeOffsetExtensions
{
	public static DateTimeOffset AdjustOffsetOnly(this DateTimeOffset dateTimeOffset, TimeSpan offset)
	{
		return new DateTimeOffset(dateTimeOffset.DateTime, offset);
	}
}
