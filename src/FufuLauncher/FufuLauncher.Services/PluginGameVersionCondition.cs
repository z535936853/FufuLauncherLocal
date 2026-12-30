namespace FufuLauncher.Services;

internal readonly struct PluginGameVersionCondition
{
	private readonly PluginGameVersion _lower;

	private readonly PluginGameVersion _upper;

	private readonly bool _hasLower;

	private readonly bool _hasUpper;

	private readonly bool _lowerInclusive;

	private readonly bool _upperInclusive;

	private PluginGameVersionCondition(PluginGameVersion lower, bool hasLower, bool lowerInclusive, PluginGameVersion upper, bool hasUpper, bool upperInclusive)
	{
		_lower = lower;
		_hasLower = hasLower;
		_lowerInclusive = lowerInclusive;
		_upper = upper;
		_hasUpper = hasUpper;
		_upperInclusive = upperInclusive;
	}

	public static PluginGameVersionCondition Any()
	{
		return new PluginGameVersionCondition(default(PluginGameVersion), hasLower: false, lowerInclusive: false, default(PluginGameVersion), hasUpper: false, upperInclusive: false);
	}

	public static PluginGameVersionCondition Exact(PluginGameVersion version)
	{
		return new PluginGameVersionCondition(version, hasLower: true, lowerInclusive: true, version, hasUpper: true, upperInclusive: true);
	}

	public static PluginGameVersionCondition Between(PluginGameVersion lower, PluginGameVersion upper)
	{
		return new PluginGameVersionCondition(lower, hasLower: true, lowerInclusive: true, upper, hasUpper: true, upperInclusive: true);
	}

	public static PluginGameVersionCondition AtLeast(PluginGameVersion version)
	{
		return new PluginGameVersionCondition(version, hasLower: true, lowerInclusive: true, default(PluginGameVersion), hasUpper: false, upperInclusive: false);
	}

	public static PluginGameVersionCondition GreaterThan(PluginGameVersion version)
	{
		return new PluginGameVersionCondition(version, hasLower: true, lowerInclusive: false, default(PluginGameVersion), hasUpper: false, upperInclusive: false);
	}

	public static PluginGameVersionCondition AtMost(PluginGameVersion version)
	{
		return new PluginGameVersionCondition(default(PluginGameVersion), hasLower: false, lowerInclusive: false, version, hasUpper: true, upperInclusive: true);
	}

	public static PluginGameVersionCondition LessThan(PluginGameVersion version)
	{
		return new PluginGameVersionCondition(default(PluginGameVersion), hasLower: false, lowerInclusive: false, version, hasUpper: true, upperInclusive: false);
	}

	public bool IsSatisfiedBy(PluginGameVersion version)
	{
		if (!version.IsValid)
		{
			return false;
		}
		if (_hasLower)
		{
			int num = version.CompareTo(_lower);
			if (num < 0 || (num == 0 && !_lowerInclusive))
			{
				return false;
			}
		}
		if (_hasUpper)
		{
			int num2 = version.CompareTo(_upper);
			if (num2 > 0 || (num2 == 0 && !_upperInclusive))
			{
				return false;
			}
		}
		return true;
	}
}
