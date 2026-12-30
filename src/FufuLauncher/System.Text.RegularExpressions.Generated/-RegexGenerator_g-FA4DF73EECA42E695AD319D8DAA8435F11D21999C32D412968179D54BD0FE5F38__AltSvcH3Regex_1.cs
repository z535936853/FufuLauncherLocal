using System.CodeDom.Compiler;
using System.Collections;
using System.Runtime.CompilerServices;

namespace System.Text.RegularExpressions.Generated;

[GeneratedCode("System.Text.RegularExpressions.Generator", "8.0.14.42015")]
internal sealed class _003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__AltSvcH3Regex_1 : Regex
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
					int num2 = inputSpan.Slice(num).IndexOfNonAsciiOrAny_288E7EC2FDE023AC9D967005B36C1A7DE677B8BC79B51AD5F465B1E7E9FB18BE();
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
				int pos = 0;
				ReadOnlySpan<char> span = inputSpan.Slice(num);
				num4 = num;
				num3 = Crawlpos();
				if (num != 0)
				{
					goto IL_0036;
				}
				num2 = 0;
				goto IL_0099;
				IL_0036:
				num = num4;
				span = inputSpan.Slice(num);
				UncaptureUntil(num3);
				if (span.IsEmpty || span[0] != ',')
				{
					UncaptureUntil(0);
					return false;
				}
				num2 = 1;
				num++;
				span = inputSpan.Slice(num);
				goto IL_0099;
				IL_0099:
				while (true)
				{
					int i;
					for (i = 0; (uint)i < (uint)span.Length && char.IsWhiteSpace(span[i]); i++)
					{
					}
					span = span.Slice(i);
					num += i;
					num5 = num;
					if ((uint)span.Length >= 2u && span.StartsWith("h3".AsSpan(), StringComparison.OrdinalIgnoreCase))
					{
						num += 2;
						span = inputSpan.Slice(num);
						num6 = 0;
						while (true)
						{
							_003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__Utilities.StackPush(ref runstack, ref pos, Crawlpos(), num);
							num6++;
							if (!span.IsEmpty && span[0] == '-')
							{
								num++;
								span = inputSpan.Slice(num);
								int j;
								for (j = 0; (uint)j < (uint)span.Length; j++)
								{
									char c;
									if (!(((c = span[j]) < '\u0080') ? char.IsAsciiLetterOrDigit(c) : RegexRunner.CharInClass(c, "\0\b\00:A[a{KÅ")))
									{
										break;
									}
								}
								if (j != 0)
								{
									span = span.Slice(j);
									num += j;
									if (num6 == 0)
									{
										continue;
									}
									goto IL_01d5;
								}
							}
							goto IL_019b;
							IL_01d5:
							int k;
							for (k = 0; (uint)k < (uint)span.Length && char.IsWhiteSpace(span[k]); k++)
							{
							}
							span = span.Slice(k);
							num += k;
							if (!span.IsEmpty && span[0] == '=')
							{
								int l;
								for (l = 1; (uint)l < (uint)span.Length && char.IsWhiteSpace(span[l]); l++)
								{
								}
								span = span.Slice(l);
								num += l;
								if (!span.IsEmpty && span[0] == '"')
								{
									int num7 = span.Slice(1).IndexOf('"');
									if (num7 < 0)
									{
										num7 = span.Length - 1;
									}
									if (num7 != 0)
									{
										span = span.Slice(num7);
										num += num7;
										if ((uint)span.Length >= 2u && span[1] == '"')
										{
											num += 2;
											span = inputSpan.Slice(num);
											Capture(1, num5, num);
											runtextpos = num;
											Capture(0, start, num);
											return true;
										}
									}
								}
							}
							goto IL_019b;
							IL_019b:
							if (--num6 < 0)
							{
								break;
							}
							num = runstack[--pos];
							UncaptureUntil(runstack[--pos]);
							span = inputSpan.Slice(num);
							goto IL_01d5;
						}
					}
					if (_003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__Utilities.s_hasTimeout)
					{
						CheckTimeout();
					}
					if (num2 == 0)
					{
						break;
					}
					if (num2 == 1)
					{
						UncaptureUntil(0);
						return false;
					}
				}
				goto IL_0036;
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

	internal static readonly _003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__AltSvcH3Regex_1 Instance = new _003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__AltSvcH3Regex_1();

	private _003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__AltSvcH3Regex_1()
	{
		pattern = "(?:^|,)\\s*(?<token>h3(?:-[a-z0-9]+)?\\s*=\\s*\"[^\"]+\")";
		roptions = RegexOptions.IgnoreCase | RegexOptions.CultureInvariant;
		Regex.ValidateMatchTimeout(_003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__Utilities.s_defaultTimeout);
		internalMatchTimeout = _003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__Utilities.s_defaultTimeout;
		factory = new RunnerFactory();
		base.CapNames = new Hashtable
		{
			{ "0", 0 },
			{ "token", 1 }
		};
		capslist = new string[2] { "0", "token" };
		capsize = 2;
	}
}
