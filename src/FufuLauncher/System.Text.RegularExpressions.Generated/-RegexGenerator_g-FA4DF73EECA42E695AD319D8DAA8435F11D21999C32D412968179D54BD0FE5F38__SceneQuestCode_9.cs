using System.CodeDom.Compiler;
using System.Collections;
using System.Runtime.CompilerServices;

namespace System.Text.RegularExpressions.Generated;

[GeneratedCode("System.Text.RegularExpressions.Generator", "8.0.14.42015")]
internal sealed class _003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__SceneQuestCode_9 : Regex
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
				if (num <= inputSpan.Length - 7)
				{
					int num2 = inputSpan.Slice(num).IndexOfAny(_003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__Utilities.s_ascii_2A1080802A108000);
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
				int num2 = 0;
				int num3 = 0;
				int num4 = 0;
				int num5 = 0;
				int num6 = 0;
				int num7 = 0;
				int num8 = 0;
				int pos = 0;
				ReadOnlySpan<char> span = inputSpan.Slice(num);
				int num9 = pos;
				int num10 = num;
				int capturePosition = Crawlpos();
				num4 = num;
				num3 = Crawlpos();
				if (num != 0)
				{
					goto IL_004b;
				}
				num2 = 0;
				goto IL_00a5;
				IL_0325:
				num = num10;
				span = inputSpan.Slice(num);
				UncaptureUntil(capturePosition);
				if (num != 0)
				{
					UncaptureUntil(0);
					return false;
				}
				if ((uint)span.Length < 3u || !span.StartsWith("cs_".AsSpan(), StringComparison.OrdinalIgnoreCase))
				{
					UncaptureUntil(0);
					return false;
				}
				num += 3;
				span = inputSpan.Slice(num);
				num8 = 0;
				int num11;
				while (true)
				{
					_003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__Utilities.StackPush(ref runstack, ref pos, Crawlpos(), num);
					num8++;
					if ((uint)span.Length < 9u || !span.StartsWith("activity_".AsSpan(), StringComparison.OrdinalIgnoreCase))
					{
						goto IL_03cc;
					}
					num += 9;
					span = inputSpan.Slice(num);
					if (num8 == 0)
					{
						continue;
					}
					goto IL_040c;
					IL_03cc:
					if (--num8 < 0)
					{
						UncaptureUntil(0);
						return false;
					}
					num = runstack[--pos];
					UncaptureUntil(runstack[--pos]);
					span = inputSpan.Slice(num);
					goto IL_040c;
					IL_040c:
					num7 = num;
					int i;
					for (i = 0; i < 8 && (uint)i < (uint)span.Length && char.IsAsciiDigit(span[i]); i++)
					{
					}
					if (i >= 6)
					{
						span = span.Slice(i);
						num += i;
						Capture(2, num7, num);
						num11 = num;
						if (_003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__Utilities.s_hasTimeout)
						{
							CheckTimeout();
						}
						int num12 = num;
						if (num >= inputSpan.Length - 1 && ((uint)num >= (uint)inputSpan.Length || inputSpan[num] == '\n'))
						{
							break;
						}
						num = num12;
						span = inputSpan.Slice(num);
						char c;
						if (!span.IsEmpty && !((c = span[0]) != '-' && c != '_'))
						{
							num++;
							span = inputSpan.Slice(num);
							break;
						}
					}
					goto IL_03cc;
				}
				num = num11;
				span = inputSpan.Slice(num);
				goto IL_04e4;
				IL_00a5:
				while (true)
				{
					num5 = num;
					if (!span.IsEmpty)
					{
						char c2 = span[0];
						if ((uint)c2 <= 87u)
						{
							if ((uint)c2 <= 69u)
							{
								if (c2 == 'A')
								{
									goto IL_0112;
								}
								if (c2 == 'E')
								{
									goto IL_0145;
								}
							}
							else
							{
								if (c2 == 'L')
								{
									goto IL_0175;
								}
								if (c2 == 'W')
								{
									goto IL_01a5;
								}
							}
						}
						else if ((uint)c2 <= 101u)
						{
							if (c2 == 'a')
							{
								goto IL_0112;
							}
							if (c2 == 'e')
							{
								goto IL_0145;
							}
						}
						else
						{
							if (c2 == 'l')
							{
								goto IL_0175;
							}
							if (c2 == 'w')
							{
								goto IL_01a5;
							}
						}
					}
					goto IL_008e;
					IL_0175:
					if ((uint)span.Length < 2u || (span[1] | 0x20) != 113)
					{
						goto IL_008e;
					}
					num += 2;
					span = inputSpan.Slice(num);
					goto IL_01d3;
					IL_008e:
					if (_003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__Utilities.s_hasTimeout)
					{
						CheckTimeout();
					}
					if (num2 == 0)
					{
						goto IL_004b;
					}
					if (num2 != 1)
					{
						continue;
					}
					goto IL_0325;
					IL_0145:
					if ((uint)span.Length < 2u || (span[1] | 0x20) != 113)
					{
						goto IL_008e;
					}
					num += 2;
					span = inputSpan.Slice(num);
					goto IL_01d3;
					IL_01d3:
					Capture(1, num5, num);
					int j;
					for (j = 0; j < 6 && (uint)j < (uint)span.Length; j++)
					{
						char c;
						if ((((c = span[j]) < '\u0080') ? ("\0\0\0\0\ufffe蟿\ufffe߿"[(int)c >> 4] & (1 << (c & 0xF))) : (RegexRunner.CharInClass(c, "\0\b\0A[_`a{KÅ") ? 1 : 0)) == 0)
						{
							break;
						}
					}
					span = span.Slice(j);
					num += j;
					num6 = num;
					int k;
					for (k = 0; k < 12 && (uint)k < (uint)span.Length && char.IsAsciiDigit(span[k]); k++)
					{
					}
					if (k >= 5)
					{
						span = span.Slice(k);
						num += k;
						Capture(2, num6, num);
						int num13 = num;
						if (_003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__Utilities.s_hasTimeout)
						{
							CheckTimeout();
						}
						int num14 = num;
						if (num < inputSpan.Length - 1 || ((uint)num < (uint)inputSpan.Length && inputSpan[num] != '\n'))
						{
							num = num14;
							span = inputSpan.Slice(num);
							char c;
							if (span.IsEmpty || ((c = span[0]) != '-' && c != '_'))
							{
								goto IL_008e;
							}
							num++;
							span = inputSpan.Slice(num);
						}
						num = num13;
						span = inputSpan.Slice(num);
						break;
					}
					goto IL_008e;
					IL_01a5:
					if ((uint)span.Length < 2u || (span[1] | 0x20) != 113)
					{
						goto IL_008e;
					}
					num += 2;
					span = inputSpan.Slice(num);
					goto IL_01d3;
					IL_0112:
					if ((uint)span.Length < 2u || (span[1] | 0x20) != 113)
					{
						goto IL_008e;
					}
					num += 2;
					span = inputSpan.Slice(num);
					goto IL_01d3;
				}
				goto IL_04e4;
				IL_004b:
				num = num4;
				span = inputSpan.Slice(num);
				UncaptureUntil(num3);
				if (!span.IsEmpty && span[0] == '_')
				{
					num2 = 1;
					num++;
					span = inputSpan.Slice(num);
					goto IL_00a5;
				}
				goto IL_0325;
				IL_04e4:
				pos = num9;
				runtextpos = num;
				Capture(0, start, num);
				return true;
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				void UncaptureUntil(int num15)
				{
					while (Crawlpos() > num15)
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

	internal static readonly _003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__SceneQuestCode_9 Instance = new _003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__SceneQuestCode_9();

	private _003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__SceneQuestCode_9()
	{
		pattern = "(?:^|_)(?<type>AQ|EQ|LQ|WQ)[A-Z_]{0,6}(?<id>[0-9]{5,12})(?=$|[_-])|^CS_(?:ACTIVITY_)?(?<id>[0-9]{6,8})(?=$|[_-])";
		roptions = RegexOptions.IgnoreCase | RegexOptions.CultureInvariant;
		Regex.ValidateMatchTimeout(_003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__Utilities.s_defaultTimeout);
		internalMatchTimeout = _003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__Utilities.s_defaultTimeout;
		factory = new RunnerFactory();
		base.CapNames = new Hashtable
		{
			{ "0", 0 },
			{ "id", 2 },
			{ "type", 1 }
		};
		capslist = new string[3] { "0", "type", "id" };
		capsize = 3;
	}
}
