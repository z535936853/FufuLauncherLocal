using System;
using System.Collections.Generic;
using Windows.UI;

namespace FufuLauncher.Services.Background;

internal static class BackgroundColorAnalyzer
{
	private readonly struct ColorSample
	{
		public byte Red { get; }

		public byte Green { get; }

		public byte Blue { get; }

		public double Saturation { get; }

		public double Quality { get; }

		public bool IsFlat { get; }

		public ColorSample(byte red, byte green, byte blue, double saturation, double quality, bool isFlat)
		{
			Red = red;
			Green = green;
			Blue = blue;
			Saturation = saturation;
			Quality = quality;
			IsFlat = isFlat;
		}
	}

	private struct HueBucket
	{
		public int Count;

		public int FlatCount;

		public double QualitySum;

		public double WeightSum;

		public double WeightedRed;

		public double WeightedGreen;

		public double WeightedBlue;

		public double SaturationSum;

		public void Accumulate(ColorSample sample)
		{
			double num = ((sample.Quality > 0.0) ? sample.Quality : 0.001);
			Count++;
			QualitySum += sample.Quality;
			WeightSum += num;
			WeightedRed += (double)(int)sample.Red * num;
			WeightedGreen += (double)(int)sample.Green * num;
			WeightedBlue += (double)(int)sample.Blue * num;
			SaturationSum += sample.Saturation;
			if (sample.IsFlat)
			{
				FlatCount++;
			}
		}
	}

	private struct ColorCandidate
	{
		public Color Color;

		public double Coverage;

		public double Flatness;

		public double Saturation;

		public double Score;

		public bool IsFill;
	}

	private const int MaxSampleEdge = 160;

	private const int HueBucketCount = 18;

	private const int MinSampleCount = 64;

	private const double NeutralSaturation = 0.1;

	private const double MinThemeSaturation = 0.08;

	private const double MinAlternativeCoverage = 0.03;

	private const double MinAlternativeScoreRatio = 0.3;

	private const double MaxFillCoverage = 0.85;

	private const double CoverageScoreExponent = 0.85;

	private const int FlatDeltaThreshold = 32;

	private const double ThemeMinSaturation = 0.42;

	private const double ThemeMaxSaturation = 0.82;

	private const double ThemeMinLightness = 0.38;

	private const double ThemeMaxLightness = 0.66;

	public static BackgroundColorPalette? Analyze(byte[] bgraPixels, int width, int height)
	{
		if (bgraPixels == null || width <= 0 || height <= 0)
		{
			return null;
		}
		if ((long)width * (long)height * 4 > bgraPixels.Length)
		{
			return null;
		}
		HueBucket[] array = new HueBucket[18];
		HueBucket bucket = default(HueBucket);
		int num = 0;
		int num2 = Math.Max(1, (int)Math.Ceiling((double)Math.Max(width, height) / 160.0));
		for (int i = 0; i < height; i += num2)
		{
			long num3 = (long)i * (long)width;
			for (int j = 0; j < width; j += num2)
			{
				int num4 = (int)((num3 + j) * 4);
				if (bgraPixels[num4 + 3] >= 128)
				{
					byte blue = bgraPixels[num4];
					byte green = bgraPixels[num4 + 1];
					byte red = bgraPixels[num4 + 2];
					RgbToHsl(red, green, blue, out var hue, out var saturation, out var lightness);
					ColorSample sample = new ColorSample(red, green, blue, saturation, ComputeQuality(saturation, lightness), IsFlatArea(bgraPixels, width, height, j, i, num2, red, green, blue));
					num++;
					if (saturation < 0.1)
					{
						bucket.Accumulate(sample);
						continue;
					}
					int num5 = Math.Clamp((int)(hue / 20.0), 0, 17);
					array[num5].Accumulate(sample);
				}
			}
		}
		if (num < 64)
		{
			return null;
		}
		List<ColorCandidate> list = new List<ColorCandidate>(19);
		HueBucket[] array2 = array;
		for (int k = 0; k < array2.Length; k++)
		{
			AddCandidate(array2[k], num, list);
		}
		AddCandidate(bucket, num, list);
		if (list.Count == 0)
		{
			return null;
		}
		ColorCandidate colorCandidate = SelectCandidate(list);
		if (colorCandidate.Saturation < 0.08)
		{
			return null;
		}
		Color themeColor = NormalizeThemeColor(colorCandidate.Color);
		return new BackgroundColorPalette
		{
			SourceColor = colorCandidate.Color,
			ThemeColor = themeColor,
			Coverage = colorCandidate.Coverage,
			Flatness = colorCandidate.Flatness,
			Saturation = colorCandidate.Saturation,
			IsFillColor = colorCandidate.IsFill
		};
	}

	private static void AddCandidate(HueBucket bucket, int totalSamples, List<ColorCandidate> candidates)
	{
		if (bucket.Count >= 2 && totalSamples > 0)
		{
			double num = (double)bucket.Count / (double)totalSamples;
			if (!(num < 0.004))
			{
				double num2 = ((bucket.WeightSum <= 0.0) ? 1.0 : bucket.WeightSum);
				Color color = Color.FromArgb(byte.MaxValue, ClampByte(bucket.WeightedRed / num2), ClampByte(bucket.WeightedGreen / num2), ClampByte(bucket.WeightedBlue / num2));
				double num3 = bucket.QualitySum / (double)bucket.Count;
				double saturation = bucket.SaturationSum / (double)bucket.Count;
				double flatness = (double)bucket.FlatCount / (double)bucket.Count;
				double score = Math.Pow(num, 0.85) * num3;
				candidates.Add(new ColorCandidate
				{
					Color = color,
					Coverage = num,
					Flatness = flatness,
					Saturation = saturation,
					Score = score,
					IsFill = IsLikelyFill(num, flatness, saturation)
				});
			}
		}
	}

	private static ColorCandidate SelectCandidate(List<ColorCandidate> candidates)
	{
		candidates.Sort((ColorCandidate left, ColorCandidate right) => right.Score.CompareTo(left.Score));
		ColorCandidate result = candidates[0];
		if (!result.IsFill)
		{
			return result;
		}
		double num = 0.0;
		foreach (ColorCandidate candidate in candidates)
		{
			if (candidate.IsFill)
			{
				num += candidate.Coverage;
			}
		}
		if (num > 0.85)
		{
			return result;
		}
		foreach (ColorCandidate candidate2 in candidates)
		{
			if (!candidate2.IsFill && !(candidate2.Coverage < 0.03) && !(candidate2.Score < result.Score * 0.3))
			{
				return candidate2;
			}
		}
		return result;
	}

	private static bool IsLikelyFill(double coverage, double flatness, double saturation)
	{
		if (coverage >= 0.65)
		{
			return true;
		}
		if (coverage >= 0.35 && saturation < 0.22)
		{
			return true;
		}
		if (coverage >= 0.45 && flatness >= 0.35)
		{
			return true;
		}
		if (coverage >= 0.3 && flatness >= 0.55)
		{
			return true;
		}
		return false;
	}

	private static Color NormalizeThemeColor(Color color)
	{
		RgbToHsl(color.R, color.G, color.B, out var hue, out var saturation, out var lightness);
		double saturation2 = Math.Clamp(saturation * 1.1 + 0.1, 0.42, 0.82);
		double lightness2 = Math.Clamp(lightness, 0.38, 0.66);
		return HslToRgb(hue, saturation2, lightness2);
	}

	private static double ComputeQuality(double saturation, double lightness)
	{
		double num = SmoothStep(0.1, 0.5, saturation);
		if (num <= 0.0)
		{
			return 0.0;
		}
		double x = Math.Abs(lightness * 2.0 - 1.0);
		double num2 = 1.0 - Math.Pow(x, 2.2);
		return num * (0.35 + 0.65 * num2);
	}

	private static bool IsFlatArea(byte[] pixels, int width, int height, int x, int y, int stride, byte red, byte green, byte blue)
	{
		int num = 0;
		int num2 = 0;
		int num3 = x + stride;
		if (num3 < width)
		{
			int num4 = (y * width + num3) * 4;
			if (pixels[num4 + 3] >= 128)
			{
				num += Math.Abs(pixels[num4 + 2] - red) + Math.Abs(pixels[num4 + 1] - green) + Math.Abs(pixels[num4] - blue);
				num2++;
			}
		}
		int num5 = y + stride;
		if (num5 < height)
		{
			int num6 = (num5 * width + x) * 4;
			if (pixels[num6 + 3] >= 128)
			{
				num += Math.Abs(pixels[num6 + 2] - red) + Math.Abs(pixels[num6 + 1] - green) + Math.Abs(pixels[num6] - blue);
				num2++;
			}
		}
		if (num2 > 0)
		{
			return num / num2 <= 32;
		}
		return false;
	}

	private static void RgbToHsl(byte red, byte green, byte blue, out double hue, out double saturation, out double lightness)
	{
		double num = (double)(int)red / 255.0;
		double num2 = (double)(int)green / 255.0;
		double num3 = (double)(int)blue / 255.0;
		double num4 = Math.Max(num, Math.Max(num2, num3));
		double num5 = Math.Min(num, Math.Min(num2, num3));
		double num6 = num4 - num5;
		lightness = (num4 + num5) / 2.0;
		if (num6 <= double.Epsilon)
		{
			hue = 0.0;
			saturation = 0.0;
			return;
		}
		saturation = ((lightness <= 0.5) ? (num6 / (num4 + num5)) : (num6 / (2.0 - num4 - num5)));
		if (num4 == num)
		{
			hue = (num2 - num3) / num6 + (double)((num2 < num3) ? 6 : 0);
		}
		else if (num4 == num2)
		{
			hue = (num3 - num) / num6 + 2.0;
		}
		else
		{
			hue = (num - num2) / num6 + 4.0;
		}
		hue *= 60.0;
	}

	private static Color HslToRgb(double hue, double saturation, double lightness)
	{
		hue = (hue % 360.0 + 360.0) % 360.0;
		saturation = Math.Clamp(saturation, 0.0, 1.0);
		lightness = Math.Clamp(lightness, 0.0, 1.0);
		double num = (1.0 - Math.Abs(2.0 * lightness - 1.0)) * saturation;
		double num2 = num * (1.0 - Math.Abs(hue / 60.0 % 2.0 - 1.0));
		double num3 = lightness - num / 2.0;
		double num4;
		double num5;
		double num6;
		if (hue < 60.0)
		{
			num4 = num;
			num5 = num2;
			num6 = 0.0;
		}
		else if (hue < 120.0)
		{
			num4 = num2;
			num5 = num;
			num6 = 0.0;
		}
		else if (hue < 180.0)
		{
			num4 = 0.0;
			num5 = num;
			num6 = num2;
		}
		else if (hue < 240.0)
		{
			num4 = 0.0;
			num5 = num2;
			num6 = num;
		}
		else if (hue < 300.0)
		{
			num4 = num2;
			num5 = 0.0;
			num6 = num;
		}
		else
		{
			num4 = num;
			num5 = 0.0;
			num6 = num2;
		}
		return Color.FromArgb(byte.MaxValue, (byte)Math.Round(Math.Clamp((num4 + num3) * 255.0, 0.0, 255.0)), (byte)Math.Round(Math.Clamp((num5 + num3) * 255.0, 0.0, 255.0)), (byte)Math.Round(Math.Clamp((num6 + num3) * 255.0, 0.0, 255.0)));
	}

	private static double SmoothStep(double edge0, double edge1, double value)
	{
		if (edge1 <= edge0)
		{
			return (value >= edge1) ? 1 : 0;
		}
		double num = Math.Clamp((value - edge0) / (edge1 - edge0), 0.0, 1.0);
		return num * num * (3.0 - 2.0 * num);
	}

	private static byte ClampByte(double value)
	{
		return (byte)Math.Clamp(Math.Round(value), 0.0, 255.0);
	}
}
