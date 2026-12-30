using System;
using System.IO;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading.Tasks;
using FufuLauncher.Models;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;

namespace FufuLauncher.Services.Background;

internal static class BackgroundImageLoader
{
	public static Task<ImageSource> LoadFileAsync(string path)
	{
		return LoadAsync(() => File.OpenRead(path));
	}

	internal static ImageSource CreatePreviewThumbnail(ImageSource source, int maxEdge)
	{
		if (!(source is WriteableBitmap { PixelWidth: var pixelWidth, PixelHeight: var pixelHeight } writeableBitmap))
		{
			return source;
		}
		int num = Math.Max(pixelWidth, pixelHeight);
		if (pixelWidth <= 0 || pixelHeight <= 0 || num <= maxEdge)
		{
			return source;
		}
		double num2 = (double)maxEdge / (double)num;
		int targetWidth = Math.Max(1, (int)Math.Round((double)pixelWidth * num2));
		int targetHeight = Math.Max(1, (int)Math.Round((double)pixelHeight * num2));
		checked
		{
			byte[] array = new byte[pixelWidth * pixelHeight * 4];
			using (Stream stream = writeableBitmap.PixelBuffer.AsStream())
			{
				stream.ReadExactly(array);
			}
			using Image<Bgra32> image = Image.LoadPixelData<Bgra32>(array, pixelWidth, pixelHeight);
			image.Mutate(delegate(IImageProcessingContext context)
			{
				context.Resize(targetWidth, targetHeight);
			});
			byte[] array2 = new byte[targetWidth * targetHeight * 4];
			image.CopyPixelDataTo(array2);
			WriteableBitmap writeableBitmap2 = new WriteableBitmap(targetWidth, targetHeight);
			using (Stream stream2 = writeableBitmap2.PixelBuffer.AsStream())
			{
				stream2.Write(array2, 0, array2.Length);
			}
			writeableBitmap2.Invalidate();
			return writeableBitmap2;
		}
	}

	public static async Task<ImageSource> LoadFallbackAsync()
	{
		try
		{
			return await LoadFileAsync(Path.Combine(AppContext.BaseDirectory, "Assets", "bg.png"));
		}
		catch (Exception)
		{
		}
		return await LoadAsync(() => typeof(BackgroundImageLoader).Assembly.GetManifestResourceStream("FufuLauncher.Assets.bg.png") ?? throw new FileNotFoundException("内嵌默认背景不存在"));
	}

	private static async Task<ImageSource> LoadAsync(Func<Stream> openStream)
	{
		_ = Environment.TickCount64;
		DispatcherQueue dispatcher = App.MainWindow?.DispatcherQueue ?? DispatcherQueue.GetForCurrentThread();
		if (dispatcher == null)
		{
			throw new InvalidOperationException("Background image loading requires the main window UI thread");
		}
		(int Width, int Height, byte[] Pixels, BackgroundColorPalette Palette) decoded = await Task.Run(async delegate
		{
			BackgroundImageQuality quality = await BackgroundImageQualitySettings.GetEffectiveQualityAsync().ConfigureAwait(continueOnCapturedContext: false);
			(bool, int) settings = await BackgroundImageAntialiasSettings.GetAsync().ConfigureAwait(continueOnCapturedContext: false);
			using Stream stream = openStream();
			using Image<Bgra32> image = Image.Load<Bgra32>(new DecoderOptions
			{
				MaxFrames = 1u
			}, stream);
			image.Mutate(delegate(IImageProcessingContext context)
			{
				context.AutoOrient();
			});
			ApplyDisplayQuality(image, quality);
			byte[] array = new byte[checked(image.Width * image.Height * 4)];
			image.CopyPixelDataTo(array);
			ApplyAntialias(array, image.Width, image.Height, settings);
			for (int num = 0; num < array.Length; num += 4)
			{
				byte b = array[num + 3];
				if (b != byte.MaxValue)
				{
					array[num] = (byte)((array[num] * b + 127) / 255);
					array[num + 1] = (byte)((array[num + 1] * b + 127) / 255);
					array[num + 2] = (byte)((array[num + 2] * b + 127) / 255);
				}
			}
			BackgroundColorPalette item = BackgroundColorAnalyzer.Analyze(array, image.Width, image.Height);
			return (Width: image.Width, Height: image.Height, Pixels: array, Palette: item);
		}).ConfigureAwait(continueOnCapturedContext: false);
		TaskCompletionSource<ImageSource> completion = new TaskCompletionSource<ImageSource>(TaskCreationOptions.RunContinuationsAsynchronously);
		if (dispatcher.HasThreadAccess)
		{
			CreateBitmap();
		}
		else if (!dispatcher.TryEnqueue(CreateBitmap))
		{
			completion.SetException(new InvalidOperationException("Background image UI dispatcher queue is closed"));
		}
		return await completion.Task.ConfigureAwait(continueOnCapturedContext: false);
		void CreateBitmap()
		{
			_ = Environment.TickCount64;
			try
			{
				WriteableBitmap writeableBitmap = new WriteableBitmap(decoded.Width, decoded.Height);
				using Stream stream = writeableBitmap.PixelBuffer.AsStream();
				stream.Write(decoded.Pixels, 0, decoded.Pixels.Length);
				writeableBitmap.Invalidate();
				BackgroundColorPaletteCache.Set(writeableBitmap, decoded.Palette);
				completion.SetResult(writeableBitmap);
			}
			catch (Exception exception)
			{
				completion.SetException(exception);
			}
		}
	}

	private static void ApplyAntialias(byte[] pixels, int width, int height, (bool Enabled, int Strength) settings)
	{
		if (settings.Enabled && settings.Strength > 0)
		{
			EdgeAntialiasProfile edgeProfile = BackgroundImageAntialiasSettings.GetEdgeProfile(settings.Strength);
			_ = Environment.TickCount64;
			BackgroundImageEdgeAntialiaser.Apply(pixels, width, height, edgeProfile);
		}
	}

	private static void ApplyDisplayQuality(Image<Bgra32> image, BackgroundImageQuality quality)
	{
		int maxDecodeEdge = BackgroundImageQualitySettings.GetMaxDecodeEdge(quality);
		if (maxDecodeEdge <= 0)
		{
			return;
		}
		int num = Math.Max(image.Width, image.Height);
		if (num > maxDecodeEdge)
		{
			double num2 = (double)maxDecodeEdge / (double)num;
			int width = Math.Max(1, (int)Math.Round((double)image.Width * num2));
			int height = Math.Max(1, (int)Math.Round((double)image.Height * num2));
			image.Mutate(delegate(IImageProcessingContext context)
			{
				context.Resize(width, height);
			});
		}
	}
}
