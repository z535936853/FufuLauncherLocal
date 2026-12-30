using System;
using System.Buffers;
using System.Threading;
using System.Threading.Tasks;

namespace FufuLauncher.Services.Background;

internal static class BackgroundImageEdgeAntialiaser
{
	private const float InvByte = 0.003921569f;

	private const float HalfInvByte = 0.0019607844f;

	private const int LinearLutSize = 16384;

	private static readonly int[] StepTable = new int[12]
	{
		1, 1, 1, 1, 1, 2, 2, 2, 2, 4,
		4, 8
	};

	private static readonly float[] SrgbToLinear = BuildSrgbToLinear();

	private static readonly byte[] LinearToSrgb = BuildLinearToSrgb();

	public static int MaxSearchSteps => StepTable.Length;

	public static int Apply(byte[] pixels, int width, int height, EdgeAntialiasProfile profile)
	{
		if (width < 3 || height < 3)
		{
			return 0;
		}
		int num2;
		int steps;
		byte[] luma;
		byte[] source;
		checked
		{
			int num = width * height;
			num2 = num * 4;
			if (pixels.Length < num2)
			{
				throw new ArgumentException("Pixel buffer is smaller than width * height * 4", "pixels");
			}
			steps = Math.Clamp(profile.SearchSteps, 1, StepTable.Length);
			luma = ArrayPool<byte>.Shared.Rent(num);
			source = ArrayPool<byte>.Shared.Rent(num2);
		}
		try
		{
			Buffer.BlockCopy(pixels, 0, source, 0, num2);
			Parallel.For(0, height, delegate(int y)
			{
				int num3 = y * width;
				int num4 = num3 + width;
				for (int i = num3; i < num4; i++)
				{
					int num5 = i << 2;
					luma[i] = (byte)(source[num5 + 2] * 54 + source[num5 + 1] * 183 + source[num5] * 19 + 128 >> 8);
				}
			});
			int processed = 0;
			Parallel.For(1, height - 1, () => 0, delegate(int y, ParallelLoopState _, int local)
			{
				for (int i = 1; i < width - 1; i++)
				{
					if (ProcessPixel(source, pixels, luma, width, height, i, y, in profile, steps))
					{
						local++;
					}
				}
				return local;
			}, delegate(int local)
			{
				Interlocked.Add(ref processed, local);
			});
			return processed;
		}
		finally
		{
			ArrayPool<byte>.Shared.Return(luma);
			ArrayPool<byte>.Shared.Return(source);
		}
	}

	private static bool ProcessPixel(byte[] source, byte[] dest, byte[] luma, int width, int height, int x, int y, in EdgeAntialiasProfile profile, int steps)
	{
		int num = y * width + x;
		float num2 = (float)(int)luma[num] * 0.003921569f;
		float num3 = (float)(int)luma[num - width] * 0.003921569f;
		float num4 = (float)(int)luma[num + width] * 0.003921569f;
		float num5 = (float)(int)luma[num - 1] * 0.003921569f;
		float num6 = (float)(int)luma[num + 1] * 0.003921569f;
		float num7 = MathF.Max(MathF.Max(MathF.Max(num3, num4), MathF.Max(num5, num6)), num2);
		float num8 = MathF.Min(MathF.Min(MathF.Min(num3, num4), MathF.Min(num5, num6)), num2);
		float num9 = num7 - num8;
		if (num9 < MathF.Max(profile.EdgeThresholdMin, num7 * profile.EdgeThreshold))
		{
			return false;
		}
		float num10 = (float)(int)luma[num - width - 1] * 0.003921569f;
		float num11 = (float)(int)luma[num - width + 1] * 0.003921569f;
		float num12 = (float)(int)luma[num + width - 1] * 0.003921569f;
		float num13 = (float)(int)luma[num + width + 1] * 0.003921569f;
		float num14 = num3 + num4;
		float num15 = num5 + num6;
		float num16 = Math.Clamp(MathF.Abs((2f * (num14 + num15) + (num10 + num11 + num12 + num13)) * (1f / 12f) - num2) / num9, 0f, 1f);
		float num17 = (-2f * num16 + 3f) * num16 * num16;
		float y2 = num17 * num17 * profile.SubpixelQuality;
		float num18 = MathF.Abs(num10 + num12 - 2f * num5) + MathF.Abs(num14 - 2f * num2) * 2f + MathF.Abs(num11 + num13 - 2f * num6);
		float num19 = MathF.Abs(num10 + num11 - 2f * num3) + MathF.Abs(num15 - 2f * num2) * 2f + MathF.Abs(num12 + num13 - 2f * num4);
		bool num20 = num18 >= num19;
		float num21 = (num20 ? num3 : num5);
		float num22 = (num20 ? num4 : num6);
		float x2 = num21 - num2;
		float x3 = num22 - num2;
		bool flag = MathF.Abs(x2) >= MathF.Abs(x3);
		float num23 = MathF.Max(MathF.Abs(x2), MathF.Abs(x3)) * 0.25f;
		float num24 = 0.5f * (num2 + (flag ? num21 : num22));
		bool flag2 = num2 - num24 < 0f;
		int num25 = ((!num20) ? ((!flag) ? 1 : (-1)) : (flag ? (-width) : width));
		int num26 = (num20 ? 1 : width);
		int num27 = (num20 ? x : y);
		int num28 = (num20 ? (width - 1 - x) : (height - 1 - y));
		int num29 = 0;
		float num30 = 0f;
		bool flag3 = false;
		for (int i = 0; i < steps; i++)
		{
			if (flag3)
			{
				break;
			}
			num29 = Math.Min(num29 + StepTable[i], num27);
			int num31 = num - num29 * num26;
			num30 = (float)(luma[num31] + luma[num31 + num25]) * 0.0019607844f - num24;
			flag3 = MathF.Abs(num30) >= num23 || num29 >= num27;
		}
		int num32 = 0;
		float num33 = 0f;
		bool flag4 = false;
		for (int j = 0; j < steps; j++)
		{
			if (flag4)
			{
				break;
			}
			num32 = Math.Min(num32 + StepTable[j], num28);
			int num34 = num + num32 * num26;
			num33 = (float)(luma[num34] + luma[num34 + num25]) * 0.0019607844f - num24;
			flag4 = MathF.Abs(num33) >= num23 || num32 >= num28;
		}
		int num35 = num29 + num32;
		bool num36 = num29 < num32;
		int num37 = Math.Min(num29, num32);
		float num38 = MathF.Max(((num36 ? num30 : num33) < 0f != flag2 && num35 > 0) ? (0.5f - (float)num37 / (float)num35) : 0f, y2);
		if (num38 < 0.0019607844f)
		{
			return false;
		}
		BlendLinear(source, dest, num << 2, num + num25 << 2, num38);
		return true;
	}

	private static void BlendLinear(byte[] source, byte[] dest, int center, int neighbor, float t)
	{
		for (int i = 0; i < 3; i++)
		{
			float num = SrgbToLinear[source[center + i]];
			float num2 = SrgbToLinear[source[neighbor + i]];
			float num3 = num + (num2 - num) * t;
			dest[center + i] = LinearToSrgb[Math.Clamp((int)(num3 * 16383f + 0.5f), 0, 16383)];
		}
		byte b = source[center + 3];
		byte b2 = source[neighbor + 3];
		if (b != b2)
		{
			dest[center + 3] = (byte)Math.Clamp((int)((float)(int)b + (float)(b2 - b) * t + 0.5f), 0, 255);
		}
	}

	private static float[] BuildSrgbToLinear()
	{
		float[] array = new float[256];
		for (int i = 0; i < array.Length; i++)
		{
			double num = (double)i / 255.0;
			array[i] = (float)((num <= 0.04045) ? (num / 12.92) : Math.Pow((num + 0.055) / 1.055, 2.4));
		}
		return array;
	}

	private static byte[] BuildLinearToSrgb()
	{
		byte[] array = new byte[16384];
		for (int i = 0; i < array.Length; i++)
		{
			double num = (double)i / 16383.0;
			double num2 = ((num <= 0.0031308) ? (num * 12.92) : (1.055 * Math.Pow(num, 5.0 / 12.0) - 0.055));
			array[i] = (byte)Math.Clamp((int)Math.Round(num2 * 255.0), 0, 255);
		}
		return array;
	}
}
