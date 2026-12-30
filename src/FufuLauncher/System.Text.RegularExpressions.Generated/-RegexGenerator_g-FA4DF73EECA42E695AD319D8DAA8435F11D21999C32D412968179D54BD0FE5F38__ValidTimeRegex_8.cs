using System.CodeDom.Compiler;

namespace System.Text.RegularExpressions.Generated;

[GeneratedCode("System.Text.RegularExpressions.Generator", "8.0.14.42015")]
internal sealed class _003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__ValidTimeRegex_8 : Regex
{
	private sealed class RunnerFactory : RegexRunnerFactory
	{
		private sealed class Runner : RegexRunner
		{
			protected override void Scan(ReadOnlySpan<char> inputSpan)
			{
				if (TryFindNextPossibleStartingPosition(inputSpan) && !TryMatchAtCurrentPosition(inputSpan))
				{
					runtextpos = inputSpan.Length;
				}
			}

			private bool TryFindNextPossibleStartingPosition(ReadOnlySpan<char> inputSpan)
			{
				int num = runtextpos;
				if (num <= inputSpan.Length - 19 && num == 0)
				{
					return true;
				}
				runtextpos = inputSpan.Length;
				return false;
			}

			private bool TryMatchAtCurrentPosition(ReadOnlySpan<char> inputSpan)
			{
				int num = runtextpos;
				int start = num;
				ReadOnlySpan<char> readOnlySpan = inputSpan.Slice(num);
				if (num != 0)
				{
					return false;
				}
				if ((uint)readOnlySpan.Length < 19u || !char.IsDigit(readOnlySpan[0]) || !char.IsDigit(readOnlySpan[1]) || !char.IsDigit(readOnlySpan[2]) || !char.IsDigit(readOnlySpan[3]) || readOnlySpan[4] != '-' || !char.IsDigit(readOnlySpan[5]) || !char.IsDigit(readOnlySpan[6]) || readOnlySpan[7] != '-' || !char.IsDigit(readOnlySpan[8]) || !char.IsDigit(readOnlySpan[9]) || readOnlySpan[10] != ' ' || !char.IsDigit(readOnlySpan[11]) || !char.IsDigit(readOnlySpan[12]) || readOnlySpan[13] != ':' || !char.IsDigit(readOnlySpan[14]) || !char.IsDigit(readOnlySpan[15]) || readOnlySpan[16] != ':' || !char.IsDigit(readOnlySpan[17]) || !char.IsDigit(readOnlySpan[18]))
				{
					return false;
				}
				if (20 < readOnlySpan.Length || (19 < readOnlySpan.Length && readOnlySpan[19] != '\n'))
				{
					return false;
				}
				Capture(0, start, runtextpos = num + 19);
				return true;
			}
		}

		protected override RegexRunner CreateInstance()
		{
			return new Runner();
		}
	}

	internal static readonly _003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__ValidTimeRegex_8 Instance = new _003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__ValidTimeRegex_8();

	private _003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__ValidTimeRegex_8()
	{
		pattern = "^\\d{4}-\\d{2}-\\d{2} \\d{2}:\\d{2}:\\d{2}$";
		roptions = RegexOptions.CultureInvariant;
		Regex.ValidateMatchTimeout(_003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__Utilities.s_defaultTimeout);
		internalMatchTimeout = _003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__Utilities.s_defaultTimeout;
		factory = new RunnerFactory();
		capsize = 1;
	}
}
