using System.CodeDom.Compiler;
using System.Runtime.CompilerServices;

namespace System.Text.RegularExpressions.Generated;

[GeneratedCode("System.Text.RegularExpressions.Generator", "8.0.14.42015")]
internal sealed class _003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__VersionTagRegex_12 : Regex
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
				if (num <= inputSpan.Length - 6)
				{
					ReadOnlySpan<char> readOnlySpan = inputSpan.Slice(num);
					int num2;
					for (num2 = 0; num2 < readOnlySpan.Length - 5; num2++)
					{
						int num3 = readOnlySpan.Slice(num2).IndexOfAny('R', 'r');
						if (num3 < 0)
						{
							break;
						}
						num2 += num3;
						if ((uint)(num2 + 1) >= (uint)readOnlySpan.Length)
						{
							break;
						}
						if (char.IsDigit(readOnlySpan[num2 + 1]))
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
				int num4 = 0;
				int num5 = 0;
				int num6 = 0;
				int num7 = 0;
				int num8 = 0;
				int num9 = 0;
				int num10 = 0;
				int num11 = 0;
				int num12 = 0;
				int num13 = 0;
				int num14 = 0;
				ReadOnlySpan<char> span = inputSpan.Slice(num);
				if (span.IsEmpty || (span[0] | 0x20) != 114)
				{
					UncaptureUntil(0);
					return false;
				}
				num++;
				span = inputSpan.Slice(num);
				num2 = num;
				num7 = num;
				int i;
				for (i = 0; (uint)i < (uint)span.Length && char.IsDigit(span[i]); i++)
				{
				}
				if (i == 0)
				{
					UncaptureUntil(0);
					return false;
				}
				span = span.Slice(i);
				num += i;
				num8 = num;
				num7++;
				while (true)
				{
					num5 = Crawlpos();
					Capture(1, num2, num);
					num13 = num;
					while (true)
					{
						num11 = Crawlpos();
						if (!span.IsEmpty && (span[0] | 0x20) == 115)
						{
							num++;
							span = inputSpan.Slice(num);
							num3 = num;
							num9 = num;
							int j;
							for (j = 0; (uint)j < (uint)span.Length && char.IsDigit(span[j]); j++)
							{
							}
							if (j != 0)
							{
								span = span.Slice(j);
								num += j;
								num10 = num;
								num9++;
								while (true)
								{
									num6 = Crawlpos();
									Capture(2, num3, num);
									num14 = num;
									while (true)
									{
										num12 = Crawlpos();
										if (!span.IsEmpty && (span[0] | 0x20) == 100)
										{
											num++;
											span = inputSpan.Slice(num);
											num4 = num;
											int k;
											for (k = 0; (uint)k < (uint)span.Length && char.IsDigit(span[k]); k++)
											{
											}
											if (k != 0)
											{
												span = span.Slice(k);
												num += k;
												Capture(3, num4, num);
												runtextpos = num;
												Capture(0, start, num);
												return true;
											}
										}
										UncaptureUntil(num12);
										if (_003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__Utilities.s_hasTimeout)
										{
											CheckTimeout();
										}
										num = num14;
										span = inputSpan.Slice(num);
										if (span.IsEmpty || span[0] == '\n')
										{
											break;
										}
										num++;
										span = inputSpan.Slice(num);
										num14 = span.IndexOfAny('\n', 'D', 'd');
										if ((uint)num14 >= (uint)span.Length || span[num14] == '\n')
										{
											break;
										}
										num += num14;
										span = inputSpan.Slice(num);
										num14 = num;
									}
									UncaptureUntil(num6);
									if (_003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__Utilities.s_hasTimeout)
									{
										CheckTimeout();
									}
									if (num9 >= num10)
									{
										break;
									}
									num = --num10;
									span = inputSpan.Slice(num);
								}
							}
						}
						UncaptureUntil(num11);
						if (_003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__Utilities.s_hasTimeout)
						{
							CheckTimeout();
						}
						num = num13;
						span = inputSpan.Slice(num);
						if (span.IsEmpty || span[0] == '\n')
						{
							break;
						}
						num++;
						span = inputSpan.Slice(num);
						num13 = span.IndexOfAny('\n', 'S', 's');
						if ((uint)num13 >= (uint)span.Length || span[num13] == '\n')
						{
							break;
						}
						num += num13;
						span = inputSpan.Slice(num);
						num13 = num;
					}
					UncaptureUntil(num5);
					if (_003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__Utilities.s_hasTimeout)
					{
						CheckTimeout();
					}
					if (num7 >= num8)
					{
						break;
					}
					num = --num8;
					span = inputSpan.Slice(num);
				}
				UncaptureUntil(0);
				return false;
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

	internal static readonly _003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__VersionTagRegex_12 Instance = new _003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__VersionTagRegex_12();

	private _003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__VersionTagRegex_12()
	{
		pattern = "R(\\d+).*?S(\\d+).*?D(\\d+)";
		roptions = RegexOptions.IgnoreCase | RegexOptions.CultureInvariant;
		Regex.ValidateMatchTimeout(_003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__Utilities.s_defaultTimeout);
		internalMatchTimeout = _003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__Utilities.s_defaultTimeout;
		factory = new RunnerFactory();
		capsize = 4;
	}
}
