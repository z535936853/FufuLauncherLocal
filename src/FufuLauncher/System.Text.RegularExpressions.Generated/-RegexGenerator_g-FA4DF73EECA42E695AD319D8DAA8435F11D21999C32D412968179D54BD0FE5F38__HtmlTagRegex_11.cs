using System.CodeDom.Compiler;

namespace System.Text.RegularExpressions.Generated;

[GeneratedCode("System.Text.RegularExpressions.Generator", "8.0.14.42015")]
internal sealed class _003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__HtmlTagRegex_11 : Regex
{
	private sealed class RunnerFactory : RegexRunnerFactory
	{
		private sealed class Runner : RegexRunner
		{
			protected override void Scan(ReadOnlySpan<char> inputSpan)
			{
				while (TryFindNextPossibleStartingPosition(inputSpan) && !TryMatchAtCurrentPosition(inputSpan) && runtextpos != inputSpan.Length)
				{
					runtextpos++;
					if (_003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__Utilities.s_hasTimeout)
					{
						CheckTimeout();
					}
				}
			}

			private bool TryFindNextPossibleStartingPosition(ReadOnlySpan<char> inputSpan)
			{
				int num = runtextpos;
				if (num <= inputSpan.Length - 3)
				{
					int num2 = inputSpan.Slice(num).IndexOf('<');
					if (num2 >= 0)
					{
						runtextpos = num + num2;
						return true;
					}
				}
				runtextpos = inputSpan.Length;
				return false;
			}

			private bool TryMatchAtCurrentPosition(ReadOnlySpan<char> inputSpan)
			{
				int num = runtextpos;
				int start = num;
				ReadOnlySpan<char> readOnlySpan = inputSpan.Slice(num);
				if (readOnlySpan.IsEmpty || readOnlySpan[0] != '<')
				{
					return false;
				}
				int num2 = readOnlySpan.Slice(1).IndexOf('>');
				if (num2 < 0)
				{
					num2 = readOnlySpan.Length - 1;
				}
				if (num2 == 0)
				{
					return false;
				}
				readOnlySpan = readOnlySpan.Slice(num2);
				num += num2;
				if ((uint)readOnlySpan.Length < 2u || readOnlySpan[1] != '>')
				{
					return false;
				}
				Capture(0, start, runtextpos = num + 2);
				return true;
			}
		}

		protected override RegexRunner CreateInstance()
		{
			return new Runner();
		}
	}

	internal static readonly _003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__HtmlTagRegex_11 Instance = new _003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__HtmlTagRegex_11();

	private _003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__HtmlTagRegex_11()
	{
		pattern = "<[^>]+>";
		roptions = RegexOptions.CultureInvariant;
		Regex.ValidateMatchTimeout(_003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__Utilities.s_defaultTimeout);
		internalMatchTimeout = _003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__Utilities.s_defaultTimeout;
		factory = new RunnerFactory();
		capsize = 1;
	}
}
