using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Numerics;
using FufuLauncher.Controls;
using FufuLauncher.Data.Entities;
using FufuLauncher.Data.Repositories;
using FufuLauncher.Helpers;
using Microsoft.UI.Composition;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Hosting;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using Windows.UI;

namespace FufuLauncher.Views.Controls.CycleChallenge;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
[WinRTExposedType(typeof(FufuLauncher_Views_Controls_CycleChallenge_SpiralAbyssPanelWinRTTypeDetails))]
public sealed class AvatarCard : UserControl, IComponentConnector
{
	public static readonly DependencyProperty AvatarIdProperty = DependencyProperty.Register("AvatarId", typeof(int), typeof(AvatarCard), new PropertyMetadata(0, OnViewPropertyChanged));

	public static readonly DependencyProperty IconUrlProperty = DependencyProperty.Register("IconUrl", typeof(string), typeof(AvatarCard), new PropertyMetadata(string.Empty, OnViewPropertyChanged));

	public static readonly DependencyProperty LevelProperty = DependencyProperty.Register("Level", typeof(int), typeof(AvatarCard), new PropertyMetadata(0, OnViewPropertyChanged));

	public static readonly DependencyProperty RarityProperty = DependencyProperty.Register("Rarity", typeof(int), typeof(AvatarCard), new PropertyMetadata(0, OnViewPropertyChanged));

	public static readonly DependencyProperty CharacterNameProperty = DependencyProperty.Register("CharacterName", typeof(string), typeof(AvatarCard), new PropertyMetadata(string.Empty, OnViewPropertyChanged));

	public static readonly DependencyProperty CaptionProperty = DependencyProperty.Register("Caption", typeof(string), typeof(AvatarCard), new PropertyMetadata(string.Empty, OnViewPropertyChanged));

	public static readonly DependencyProperty CardWidthProperty = DependencyProperty.Register("CardWidth", typeof(double), typeof(AvatarCard), new PropertyMetadata(66.0, OnViewPropertyChanged));

	private const double ClipCornerRadius = 9.0;

	private static readonly SolidColorBrush RarityFiveStarBrush = CreateBrush(byte.MaxValue, 216, 107);

	private static readonly SolidColorBrush RarityFourStarBrush = CreateBrush(201, 168, byte.MaxValue);

	private static readonly SolidColorBrush RarityDefaultStarBrush = CreateBrush(157, 216, 240);

	private static readonly object AvatarNamesLock = new object();

	private static Dictionary<int, string>? _avatarNames;

	private string _currentIconUrl = string.Empty;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid Root;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Border CardBorder;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid PortraitHost;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel InfoPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock NameText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock CaptionText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ItemRarityBackground RarityBackground;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock FallbackText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private RemoteImage AvatarImage;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Border RarityBadge;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Border LevelBadge;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock LevelText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private FontIcon StarGlyph;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock RarityText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	public int AvatarId
	{
		get
		{
			return (int)GetValue(AvatarIdProperty);
		}
		set
		{
			SetValue(AvatarIdProperty, value);
		}
	}

	public string? IconUrl
	{
		get
		{
			return (string)GetValue(IconUrlProperty);
		}
		set
		{
			SetValue(IconUrlProperty, value);
		}
	}

	public int Level
	{
		get
		{
			return (int)GetValue(LevelProperty);
		}
		set
		{
			SetValue(LevelProperty, value);
		}
	}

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

	public string? CharacterName
	{
		get
		{
			return (string)GetValue(CharacterNameProperty);
		}
		set
		{
			SetValue(CharacterNameProperty, value);
		}
	}

	public string? Caption
	{
		get
		{
			return (string)GetValue(CaptionProperty);
		}
		set
		{
			SetValue(CaptionProperty, value);
		}
	}

	public double CardWidth
	{
		get
		{
			return (double)GetValue(CardWidthProperty);
		}
		set
		{
			SetValue(CardWidthProperty, value);
		}
	}

	public AvatarCard()
	{
		InitializeComponent();
		PortraitHost.SizeChanged += OnPortraitHostSizeChanged;
		base.Loaded += delegate
		{
			UpdatePortraitClip();
		};
		Refresh();
	}

	private static void OnViewPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is AvatarCard avatarCard)
		{
			avatarCard.Refresh();
		}
	}

	private void Refresh()
	{
		double num = NormalizeWidth(CardWidth);
		double num2 = Math.Max(24.0, num - 2.0);
		Root.Width = num;
		PortraitHost.Width = num2;
		PortraitHost.Height = num2;
		RarityBackground.Rarity = Rarity;
		double num3 = Math.Clamp(num * 0.165, 9.5, 12.0);
		double num4 = Math.Clamp(num * 0.135, 8.5, 10.0);
		NameText.FontSize = num3;
		NameText.LineHeight = Math.Round(num3 * 1.32);
		CaptionText.FontSize = num4;
		CaptionText.LineHeight = Math.Round(num4 * 1.42);
		UpdatePortrait();
		UpdateRarityBadge();
		UpdateLevelBadge();
		UpdateTexts();
		UpdatePortraitClip();
	}

	private void UpdatePortrait()
	{
		string text = IconUrl?.Trim() ?? string.Empty;
		bool flag = text.Length > 0;
		AvatarImage.Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
		FallbackText.Visibility = (flag ? Visibility.Collapsed : Visibility.Visible);
		if (!string.Equals(_currentIconUrl, text, StringComparison.Ordinal))
		{
			_currentIconUrl = text;
			AvatarImage.Source = text;
		}
	}

	private void UpdateRarityBadge()
	{
		bool flag = Rarity > 0;
		RarityBadge.Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
		RarityText.Text = (flag ? Rarity.ToString(CultureInfo.InvariantCulture) : string.Empty);
		FontIcon starGlyph = StarGlyph;
		starGlyph.Foreground = Rarity switch
		{
			5 => RarityFiveStarBrush, 
			4 => RarityFourStarBrush, 
			_ => RarityDefaultStarBrush, 
		};
	}

	private void UpdateLevelBadge()
	{
		bool flag = Level > 0;
		LevelBadge.Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
		LevelText.Text = (flag ? Level.ToString(CultureInfo.InvariantCulture) : string.Empty);
	}

	private void UpdateTexts()
	{
		string text = CharacterName?.Trim() ?? string.Empty;
		if (text.Length == 0)
		{
			text = ResolveAvatarName(AvatarId) ?? string.Empty;
		}
		NameText.Text = text;
		string text2 = Caption?.Trim() ?? string.Empty;
		CaptionText.Text = text2;
		CaptionText.Visibility = ((text2.Length <= 0) ? Visibility.Collapsed : Visibility.Visible);
		InfoPanel.Visibility = ((text.Length <= 0 && text2.Length <= 0) ? Visibility.Collapsed : Visibility.Visible);
		UpdateToolTip(text);
	}

	private void UpdateToolTip(string name)
	{
		string localized = "PlayerInfo_Level".GetLocalized();
		string localized2 = "GachaAnalysis_Rarity".GetLocalized();
		List<string> list = new List<string>(3);
		if (name.Length > 0)
		{
			list.Add(name);
		}
		if (Level > 0)
		{
			list.Add(localized + Level.ToString(CultureInfo.InvariantCulture));
		}
		if (Rarity > 0)
		{
			list.Add(localized2 + " " + Rarity.ToString(CultureInfo.InvariantCulture) + "★");
		}
		if (list.Count == 0)
		{
			ToolTipService.SetToolTip(Root, null);
			AutomationProperties.SetName(this, string.Empty);
		}
		else
		{
			string value = string.Join(" · ", list);
			ToolTipService.SetToolTip(Root, value);
			AutomationProperties.SetName(this, value);
		}
	}

	private static string? ResolveAvatarName(int avatarId)
	{
		if (avatarId <= 0)
		{
			return null;
		}
		if (_avatarNames == null)
		{
			lock (AvatarNamesLock)
			{
				if (_avatarNames == null)
				{
					Dictionary<int, string> dictionary = new Dictionary<int, string>();
					try
					{
						foreach (MetadataEntity allMetadatum in App.GetService<MetadataRepository>().GetAllMetadata())
						{
							if (!string.IsNullOrWhiteSpace(allMetadatum.ItemId) && int.TryParse(allMetadatum.ItemId, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) && result > 0 && !string.IsNullOrWhiteSpace(allMetadatum.Name))
							{
								dictionary.TryAdd(result, allMetadatum.Name);
							}
						}
					}
					catch (Exception)
					{
					}
					if (dictionary.Count > 0)
					{
						_avatarNames = dictionary;
					}
				}
			}
		}
		if (_avatarNames == null || !_avatarNames.TryGetValue(avatarId, out string value))
		{
			return null;
		}
		return value;
	}

	private void UpdatePortraitClip()
	{
		try
		{
			double actualWidth = PortraitHost.ActualWidth;
			double actualHeight = PortraitHost.ActualHeight;
			if (!(actualWidth <= 1.0) && !(actualHeight <= 1.0))
			{
				Visual elementVisual = ElementCompositionPreview.GetElementVisual(PortraitHost);
				Compositor compositor = elementVisual.Compositor;
				CompositionRoundedRectangleGeometry compositionRoundedRectangleGeometry = compositor.CreateRoundedRectangleGeometry();
				compositionRoundedRectangleGeometry.Size = new Vector2((float)actualWidth, (float)(actualHeight + 9.0));
				compositionRoundedRectangleGeometry.CornerRadius = new Vector2(9f, 9f);
				elementVisual.Clip = compositor.CreateGeometricClip(compositionRoundedRectangleGeometry);
			}
		}
		catch (Exception)
		{
		}
	}

	private void OnPortraitHostSizeChanged(object sender, SizeChangedEventArgs e)
	{
		UpdatePortraitClip();
	}

	private static double NormalizeWidth(double width)
	{
		if (double.IsNaN(width) || double.IsInfinity(width) || width <= 0.0)
		{
			return 66.0;
		}
		return width;
	}

	private static SolidColorBrush CreateBrush(byte r, byte g, byte b)
	{
		return new SolidColorBrush(Color.FromArgb(byte.MaxValue, r, g, b));
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Controls/CycleChallenge/AvatarCard.xaml");
			Application.LoadComponent(this, resourceLocator, ComponentResourceLocation.Application);
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void Connect(int connectionId, object target)
	{
		switch (connectionId)
		{
		case 2:
			Root = target.As<Grid>();
			break;
		case 3:
			CardBorder = target.As<Border>();
			break;
		case 4:
			PortraitHost = target.As<Grid>();
			break;
		case 5:
			InfoPanel = target.As<StackPanel>();
			break;
		case 6:
			NameText = target.As<TextBlock>();
			break;
		case 7:
			CaptionText = target.As<TextBlock>();
			break;
		case 8:
			RarityBackground = target.As<ItemRarityBackground>();
			break;
		case 9:
			FallbackText = target.As<TextBlock>();
			break;
		case 10:
			AvatarImage = target.As<RemoteImage>();
			break;
		case 11:
			RarityBadge = target.As<Border>();
			break;
		case 12:
			LevelBadge = target.As<Border>();
			break;
		case 13:
			LevelText = target.As<TextBlock>();
			break;
		case 14:
			StarGlyph = target.As<FontIcon>();
			break;
		case 15:
			RarityText = target.As<TextBlock>();
			break;
		}
		_contentLoaded = true;
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public IComponentConnector GetBindingConnector(int connectionId, object target)
	{
		return null;
	}
}
