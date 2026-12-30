using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using FufuLauncher.Helpers;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using Windows.UI;

namespace FufuLauncher.Models;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Data.INotifyPropertyChanged")]
[WinRTExposedType(typeof(FufuLauncher_Models_FufuCloudUigfUidItemWinRTTypeDetails))]
public class GachaDisplayItem : ObservableObject
{
	[ObservableProperty]
	private string _imageUrl;

	[ObservableProperty]
	[NotifyPropertyChangedFor("ElementImageSource")]
	private string _elementUrl;

	[ObservableProperty]
	private PityStatus _pityStatus;

	public string Name { get; set; }

	public string Type { get; set; }

	public string PoolType { get; set; }

	public int Rank { get; set; }

	public int Count { get; set; }

	public string Time { get; set; }

	public string LastGetTime { get; set; }

	public ImageSource ElementImageSource
	{
		get
		{
			if (string.IsNullOrEmpty(ElementUrl))
			{
				return null;
			}
			try
			{
				return new BitmapImage(new Uri(ElementUrl));
			}
			catch
			{
				return null;
			}
		}
	}

	public SolidColorBrush RarityColorHex => Rank switch
	{
		5 => new SolidColorBrush(Color.FromArgb(byte.MaxValue, 198, 160, 96)), 
		4 => new SolidColorBrush(Color.FromArgb(byte.MaxValue, 149, 118, 193)), 
		_ => new SolidColorBrush(Color.FromArgb(byte.MaxValue, 102, 168, 209)), 
	};

	public int PityMaximum
	{
		get
		{
			if (Rank != 5)
			{
				return 10;
			}
			if (!(PoolType == "302"))
			{
				return 90;
			}
			return 80;
		}
	}

	public SolidColorBrush ProgressBarColor
	{
		get
		{
			int count = Count;
			if (count > 30)
			{
				if (count <= 60)
				{
					return new SolidColorBrush(Color.FromArgb(byte.MaxValue, byte.MaxValue, 128, 0));
				}
				return new SolidColorBrush(Color.FromArgb(byte.MaxValue, byte.MaxValue, 0, 0));
			}
			return new SolidColorBrush(Color.FromArgb(byte.MaxValue, 50, 205, 50));
		}
	}

	public SolidColorBrush PityStatusBrush => PityStatus switch
	{
		PityStatus.LostPity => new SolidColorBrush(Color.FromArgb(byte.MaxValue, byte.MaxValue, 100, 100)), 
		PityStatus.Guaranteed => new SolidColorBrush(Color.FromArgb(byte.MaxValue, byte.MaxValue, 180, 100)), 
		PityStatus.SmallPity => new SolidColorBrush(Color.FromArgb(byte.MaxValue, 46, 204, 64)), 
		PityStatus.Up => new SolidColorBrush(Color.FromArgb(byte.MaxValue, 100, 200, byte.MaxValue)), 
		_ => null, 
	};

	public string PityStatusText => PityStatus switch
	{
		PityStatus.LostPity => "Gacha_Lost5050".GetLocalized(), 
		PityStatus.Guaranteed => "Gacha_Guaranteed".GetLocalized(), 
		PityStatus.SmallPity => "Gacha_FiftyFifty".GetLocalized(), 
		PityStatus.Up => "UP", 
		_ => "", 
	};

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string ImageUrl
	{
		get
		{
			return _imageUrl;
		}
		[MemberNotNull("_imageUrl")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_imageUrl, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ImageUrl);
				_imageUrl = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ImageUrl);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string ElementUrl
	{
		get
		{
			return _elementUrl;
		}
		[MemberNotNull("_elementUrl")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_elementUrl, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ElementUrl);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ElementImageSource);
				_elementUrl = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ElementUrl);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ElementImageSource);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public PityStatus PityStatus
	{
		get
		{
			return _pityStatus;
		}
		set
		{
			if (!EqualityComparer<PityStatus>.Default.Equals(_pityStatus, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.PityStatus);
				_pityStatus = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.PityStatus);
			}
		}
	}
}
