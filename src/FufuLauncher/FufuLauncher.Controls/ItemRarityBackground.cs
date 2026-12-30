using System;
using System.IO;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Windows.Foundation;
using Windows.UI;

namespace FufuLauncher.Controls;

public sealed class ItemRarityBackground : ContentControl
{
	public static readonly DependencyProperty RarityProperty = DependencyProperty.Register("Rarity", typeof(int), typeof(ItemRarityBackground), new PropertyMetadata(3, OnRarityChanged));

	public static readonly DependencyProperty BackgroundImageSourceProperty = DependencyProperty.Register("BackgroundImageSource", typeof(ImageSource), typeof(ItemRarityBackground), new PropertyMetadata(null));

	public static readonly DependencyProperty FallbackBrushProperty = DependencyProperty.Register("FallbackBrush", typeof(Brush), typeof(ItemRarityBackground), new PropertyMetadata(null));

	public int Rarity
	{
		get
		{
			return (int)GetValue(RarityProperty);
		}
		set
		{
			SetValue(RarityProperty, value);
		}
	}

	public ImageSource BackgroundImageSource
	{
		get
		{
			return (ImageSource)GetValue(BackgroundImageSourceProperty);
		}
		private set
		{
			SetValue(BackgroundImageSourceProperty, value);
		}
	}

	public Brush FallbackBrush
	{
		get
		{
			return (Brush)GetValue(FallbackBrushProperty);
		}
		private set
		{
			SetValue(FallbackBrushProperty, value);
		}
	}

	public ItemRarityBackground()
	{
		base.DefaultStyleKey = typeof(ItemRarityBackground);
		UpdateBackground();
	}

	private static void OnRarityChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
	{
		((ItemRarityBackground)sender).UpdateBackground();
	}

	private unsafe void UpdateBackground()
	{
		int rarity = Rarity;
		int num = ((rarity >= 1 && rarity <= 5) ? Rarity : 3);
		string text = $"Assets/ItemRarity/ItemBackground{num}.png";
		string text2 = Path.Combine(AppContext.BaseDirectory, text);
		Uri uriSource = (File.Exists(text2) ? new Uri(text2) : new Uri("ms-appx:///" + text));
		BackgroundImageSource = new BitmapImage(uriSource);
		object obj = num switch
		{
			1 => (Color.FromArgb(byte.MaxValue, 88, 94, 104), Color.FromArgb(byte.MaxValue, 132, 141, 151)), 
			2 => (Color.FromArgb(byte.MaxValue, 65, 100, 83), Color.FromArgb(byte.MaxValue, 102, 156, 119)), 
			5 => (Color.FromArgb(byte.MaxValue, 148, 104, 64), Color.FromArgb(byte.MaxValue, 225, 155, 85)), 
			4 => (Color.FromArgb(byte.MaxValue, 110, 83, 145), Color.FromArgb(byte.MaxValue, 164, 127, 203)), 
			_ => (Color.FromArgb(byte.MaxValue, 63, 103, 124), Color.FromArgb(byte.MaxValue, 80, 164, 199)), 
		};
		Color item = ((ValueTuple<Color, Color>*)(&obj))->Item1;
		Color item2 = ((ValueTuple<Color, Color>*)(&obj))->Item2;
		FallbackBrush = new LinearGradientBrush
		{
			StartPoint = new Point(0f, 0f),
			EndPoint = new Point(0f, 1f),
			GradientStops = 
			{
				new GradientStop
				{
					Color = item,
					Offset = 0.0
				},
				new GradientStop
				{
					Color = item2,
					Offset = 1.0
				}
			}
		};
	}
}
