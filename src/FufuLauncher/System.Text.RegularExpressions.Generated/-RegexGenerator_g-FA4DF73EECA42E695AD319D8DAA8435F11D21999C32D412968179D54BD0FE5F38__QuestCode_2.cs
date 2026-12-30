using System.CodeDom.Compiler;
using System.Runtime.CompilerServices;

namespace System.Text.RegularExpressions.Generated;

[GeneratedCode("System.Text.RegularExpressions.Generator", "8.0.14.42015")]
internal sealed class _003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__QuestCode_2 : Regex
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
					ReadOnlySpan<char> readOnlySpan = inputSpan.Slice(num);
					int num2;
					for (num2 = 0; num2 < readOnlySpan.Length - 2; num2++)
					{
						int num3 = readOnlySpan.Slice(num2 + 1).IndexOf('Q');
						if (num3 < 0)
						{
							break;
						}
						num2 += num3;
						uint num4;
						if ((int)((uint)(-2012216832 << (int)(short)(num4 = (ushort)(readOnlySpan[num2] - 65))) & (num4 - 32)) < 0)
						{
							runtextpos = num + num2;
							return true;
						}
					}
				}
				runtextpos = inputSpan.Length;
				return false;
			}

			private bool TryMatchAtCurrentPosition(ReadOnlySpan<char> inputSpan)
			{
				int num = runtextpos;
				int start = num;
				int num2 = 0;
				int num3 = 0;
				ReadOnlySpan<char> readOnlySpan = inputSpan.Slice(num);
				num2 = num;
				if (readOnlySpan.IsEmpty)
				{
					UncaptureUntil(0);
					return false;
				}
				switch (readOnlySpan[0])
				{
				case 'A':
					if ((uint)readOnlySpan.Length < 2u || readOnlySpan[1] != 'Q')
					{
						UncaptureUntil(0);
						return false;
					}
					num += 2;
					readOnlySpan = inputSpan.Slice(num);
					break;
				case 'L':
					if ((uint)readOnlySpan.Length < 2u || readOnlySpan[1] != 'Q')
					{
						UncaptureUntil(0);
						return false;
					}
					num += 2;
					readOnlySpan = inputSpan.Slice(num);
					break;
				case 'E':
					if ((uint)readOnlySpan.Length < 2u || readOnlySpan[1] != 'Q')
					{
						UncaptureUntil(0);
						return false;
					}
					num += 2;
					readOnlySpan = inputSpan.Slice(num);
					break;
				case 'W':
					if ((uint)readOnlySpan.Length < 2u || readOnlySpan[1] != 'Q')
					{
						UncaptureUntil(0);
						return false;
					}
					num += 2;
					readOnlySpan = inputSpan.Slice(num);
					break;
				default:
					UncaptureUntil(0);
					return false;
				}
				Capture(1, num2, num);
				if (!readOnlySpan.IsEmpty && readOnlySpan[0] == '_')
				{
					readOnlySpan = readOnlySpan.Slice(1);
					num++;
				}
				num3 = num;
				int i;
				for (i = 0; (uint)i < (uint)readOnlySpan.Length && char.IsDigit(readOnlySpan[i]); i++)
				{
				}
				if (i == 0)
				{
					UncaptureUntil(0);
					return false;
				}
				readOnlySpan = readOnlySpan.Slice(i);
				num += i;
				Capture(2, num3, num);
				runtextpos = num;
				Capture(0, start, num);
				return true;
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				void UncaptureUntil(int capturePosition)
				{
					while (Crawlpos() > capturePosition)
					{
						Uncapture();
					}
				}
			}
		}

		protected override RegexRunner CreateInstance()
		{
			return new Runner();
		}
	}

	internal static readonly _003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__QuestCode_2 Instance = new _003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__QuestCode_2();

	private _003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__QuestCode_2()
	{
		pattern = "(AQ|LQ|EQ|WQ)_?(\\d+)";
		roptions = RegexOptions.CultureInvariant;
		Regex.ValidateMatchTimeout(_003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__Utilities.s_defaultTimeout);
		internalMatchTimeout = _003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__Utilities.s_defaultTimeout;
		factory = new RunnerFactory();
		capsize = 3;
	}
}
