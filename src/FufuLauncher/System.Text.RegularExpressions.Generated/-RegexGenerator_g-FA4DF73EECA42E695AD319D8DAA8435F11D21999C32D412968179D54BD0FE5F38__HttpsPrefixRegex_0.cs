using System.CodeDom.Compiler;
using System.Collections;
using System.Runtime.CompilerServices;

namespace System.Text.RegularExpressions.Generated;

[GeneratedCode("System.Text.RegularExpressions.Generator", "8.0.14.42015")]
internal sealed class _003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__HttpsPrefixRegex_0 : Regex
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
				if (num <= inputSpan.Length - 9 && num == 0)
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
				int num2 = 0;
				int num3 = 0;
				int num4 = 0;
				int num5 = 0;
				int capturePosition = 0;
				int num6 = 0;
				int num7 = 0;
				int num8 = 0;
				int num9 = 0;
				int pos = 0;
				int num10 = 0;
				ReadOnlySpan<char> span = inputSpan.Slice(num);
				if (num != 0)
				{
					UncaptureUntil(0);
					return false;
				}
				if ((uint)span.Length < 8u || !span.StartsWith("https://".AsSpan(), StringComparison.OrdinalIgnoreCase))
				{
					UncaptureUntil(0);
					return false;
				}
				num += 8;
				span = inputSpan.Slice(num);
				num8 = 0;
				while (true)
				{
					_003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__Utilities.StackPush(ref runstack, ref pos, Crawlpos(), num);
					num8++;
					int i;
					for (i = 0; (uint)i < (uint)span.Length; i++)
					{
						char c;
						if ((((c = span[i]) < '\u0080') ? ("쇿\uffff翾\uffff\ufffe\uffff\uffff\uffff"[(int)c >> 4] & (1 << (c & 0xF))) : (RegexRunner.CharInClass(c, "\u0001\u0004\u0001/0@Ad") ? 1 : 0)) == 0)
						{
							break;
						}
					}
					if (i != 0)
					{
						span = span.Slice(i);
						num += i;
						if (!span.IsEmpty && span[0] == '@')
						{
							num++;
							span = inputSpan.Slice(num);
							if (num8 == 0)
							{
								continue;
							}
							goto IL_0164;
						}
					}
					goto IL_0124;
					IL_0278:
					UncaptureUntil(capturePosition);
					if (_003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__Utilities.s_hasTimeout)
					{
						CheckTimeout();
					}
					if (num6 >= num7)
					{
						goto IL_0124;
					}
					num = --num7;
					span = inputSpan.Slice(num);
					goto IL_02a8;
					IL_0164:
					num5 = num;
					num4 = num;
					num3 = Crawlpos();
					if (!span.IsEmpty && span[0] == '[')
					{
						int num11 = span.Slice(1).IndexOfAnyExcept(_003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__Utilities.s_ascii_FF077E0000007E000000);
						if (num11 < 0)
						{
							num11 = span.Length - 1;
						}
						if (num11 != 0)
						{
							span = span.Slice(num11);
							num += num11;
							if ((uint)span.Length >= 2u && span[1] == ']')
							{
								num2 = 0;
								num += 2;
								span = inputSpan.Slice(num);
								goto IL_02cb;
							}
						}
					}
					goto IL_01ec;
					IL_02a8:
					capturePosition = Crawlpos();
					num2 = 1;
					goto IL_02cb;
					IL_02cb:
					while (true)
					{
						Capture(1, num5, num);
						num10 = pos;
						num9 = 0;
						while (true)
						{
							_003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__Utilities.StackPush(ref runstack, ref pos, Crawlpos(), num);
							num9++;
							if (!span.IsEmpty && span[0] == ':')
							{
								num++;
								span = inputSpan.Slice(num);
								int start2 = num;
								int j;
								for (j = 0; (uint)j < (uint)span.Length && char.IsDigit(span[j]); j++)
								{
								}
								if (j != 0)
								{
									span = span.Slice(j);
									num += j;
									Capture(2, start2, num);
									if (num9 == 0)
									{
										continue;
									}
									goto IL_03a5;
								}
							}
							if (--num9 < 0)
							{
								break;
							}
							num = runstack[--pos];
							UncaptureUntil(runstack[--pos]);
							span = inputSpan.Slice(num);
							goto IL_03a5;
							IL_03a5:
							pos = num10;
							runtextpos = num;
							Capture(0, start, num);
							return true;
						}
						if (_003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__Utilities.s_hasTimeout)
						{
							CheckTimeout();
						}
						if (num2 == 0)
						{
							break;
						}
						if (num2 != 1)
						{
							continue;
						}
						goto IL_0278;
					}
					goto IL_01ec;
					IL_01ec:
					num = num4;
					span = inputSpan.Slice(num);
					UncaptureUntil(num3);
					num6 = num;
					int k;
					for (k = 0; (uint)k < (uint)span.Length; k++)
					{
						char c;
						if ((((c = span[k]) < '\u0080') ? ("쇿\uffff翶篿\uffff\uffff\uffff\uffff"[(int)c >> 4] & (1 << (c & 0xF))) : (RegexRunner.CharInClass(c, "\u0001\b\u0001#$/0:;?@d") ? 1 : 0)) == 0)
						{
							break;
						}
					}
					if (k == 0)
					{
						goto IL_0124;
					}
					span = span.Slice(k);
					num += k;
					num7 = num;
					num6++;
					goto IL_02a8;
					IL_0124:
					if (--num8 < 0)
					{
						break;
					}
					num = runstack[--pos];
					UncaptureUntil(runstack[--pos]);
					span = inputSpan.Slice(num);
					goto IL_0164;
				}
				UncaptureUntil(0);
				return false;
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				void UncaptureUntil(int num12)
				{
					while (Crawlpos() > num12)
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

	internal static readonly _003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__HttpsPrefixRegex_0 Instance = new _003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__HttpsPrefixRegex_0();

	private _003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__HttpsPrefixRegex_0()
	{
		pattern = "^https://(?:[^/@\\s]+@)?(?<host>\\[[0-9a-fA-F:]+\\]|[^/:?#\\s]+)(?::(?<port>\\d+))?";
		roptions = RegexOptions.IgnoreCase | RegexOptions.CultureInvariant;
		Regex.ValidateMatchTimeout(_003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__Utilities.s_defaultTimeout);
		internalMatchTimeout = _003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__Utilities.s_defaultTimeout;
		factory = new RunnerFactory();
		base.CapNames = new Hashtable
		{
			{ "0", 0 },
			{ "host", 1 },
			{ "port", 2 }
		};
		capslist = new string[3] { "0", "host", "port" };
		capsize = 3;
	}
}
