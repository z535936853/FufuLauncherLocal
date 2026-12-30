using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Runtime.InteropServices;
using ZXing;
using ZXing.Common;
using ZXing.QrCode.Internal;

namespace FufuLauncher.Services;

internal static class ScreenQrDecoder
{
	internal static string[] Decode(Bitmap bitmap)
	{
		return (from code in DecodeRegions(bitmap)
			select code.Text).Distinct<string>(StringComparer.Ordinal).ToArray();
	}

	internal static ScreenQrDetection[] DecodeRegions(Bitmap bitmap)
	{
		using Bitmap bitmap2 = new Bitmap(bitmap.Width, bitmap.Height, PixelFormat.Format32bppArgb);
		using (Graphics graphics = Graphics.FromImage(bitmap2))
		{
			graphics.DrawImageUnscaled(bitmap, 0, 0);
		}
		BitmapData bitmapData = bitmap2.LockBits(new Rectangle(0, 0, bitmap2.Width, bitmap2.Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
		byte[] array = new byte[checked(bitmap2.Width * bitmap2.Height * 4)];
		try
		{
			int num = bitmap2.Width * 4;
			for (int i = 0; i < bitmap2.Height; i++)
			{
				Marshal.Copy(bitmapData.Scan0 + i * bitmapData.Stride, array, i * num, num);
			}
		}
		finally
		{
			bitmap2.UnlockBits(bitmapData);
		}
		BarcodeReaderGeneric barcodeReaderGeneric = new BarcodeReaderGeneric();
		barcodeReaderGeneric.AutoRotate = false;
		barcodeReaderGeneric.Options = new DecodingOptions
		{
			PossibleFormats = new BarcodeFormat[1] { BarcodeFormat.QR_CODE },
			TryHarder = true
		};
		BarcodeReaderGeneric barcodeReaderGeneric2 = barcodeReaderGeneric;
		RGBLuminanceSource rGBLuminanceSource = new RGBLuminanceSource(array, bitmap2.Width, bitmap2.Height, RGBLuminanceSource.BitmapFormat.BGRA32);
		List<ScreenQrDetection> list = new List<ScreenQrDetection>();
		foreach (Result item in (barcodeReaderGeneric2.DecodeMultiple(rGBLuminanceSource) ?? Array.Empty<Result>()).Concat(barcodeReaderGeneric2.DecodeMultiple(rGBLuminanceSource.invert()) ?? Array.Empty<Result>()))
		{
			if (!string.IsNullOrWhiteSpace(item.Text))
			{
				ScreenQrDetection code = new ScreenQrDetection(item.Text, GetCorners(item, bitmap.Size));
				if (!list.Any((ScreenQrDetection existing) => existing.Text == code.Text && existing.IsSamePosition(code)))
				{
					list.Add(code);
				}
			}
		}
		return list.ToArray();
	}

	private static PointF[] GetCorners(Result result, Size imageSize)
	{
		ResultPoint[] resultPoints = result.ResultPoints;
		if (resultPoints == null || resultPoints.Length < 3)
		{
			return Array.Empty<PointF>();
		}
		ResultPoint resultPoint = resultPoints[0];
		ResultPoint resultPoint2 = resultPoints[1];
		ResultPoint resultPoint3 = resultPoints[2];
		float num = ResultPoint.distance(resultPoint2, resultPoint3);
		float num2 = ResultPoint.distance(resultPoint2, resultPoint);
		if (num <= 0f || num2 <= 0f)
		{
			return Array.Empty<PointF>();
		}
		float num3 = (from point in resultPoints.Take(3).OfType<FinderPattern>()
			select point.EstimatedModuleSize).DefaultIfEmpty(Math.Min(num, num2) / 21f).Average() * 3.5f + 2f;
		PointF pointF = new PointF((resultPoint3.X - resultPoint2.X) / num * num3, (resultPoint3.Y - resultPoint2.Y) / num * num3);
		PointF pointF2 = new PointF((resultPoint.X - resultPoint2.X) / num2 * num3, (resultPoint.Y - resultPoint2.Y) / num2 * num3);
		return new PointF[4]
		{
			new PointF(resultPoint2.X - pointF.X - pointF2.X, resultPoint2.Y - pointF.Y - pointF2.Y),
			new PointF(resultPoint3.X + pointF.X - pointF2.X, resultPoint3.Y + pointF.Y - pointF2.Y),
			new PointF(resultPoint3.X + resultPoint.X - resultPoint2.X + pointF.X + pointF2.X, resultPoint3.Y + resultPoint.Y - resultPoint2.Y + pointF.Y + pointF2.Y),
			new PointF(resultPoint.X - pointF.X + pointF2.X, resultPoint.Y - pointF.Y + pointF2.Y)
		}.Select((PointF point) => new PointF(Math.Clamp(point.X, 0f, imageSize.Width - 1), Math.Clamp(point.Y, 0f, imageSize.Height - 1))).ToArray();
	}
}
