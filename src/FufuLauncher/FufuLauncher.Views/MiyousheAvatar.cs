using System;
using FufuLauncher.Services.Miyoushe;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;

namespace FufuLauncher.Views;

public sealed class MiyousheAvatar : Button
{
	public static readonly DependencyProperty AvatarProperty = DependencyProperty.Register("Avatar", typeof(string), typeof(MiyousheAvatar), new PropertyMetadata("", OnAvatarChanged));

	public static readonly DependencyProperty DisplayNameProperty = DependencyProperty.Register("DisplayName", typeof(string), typeof(MiyousheAvatar), new PropertyMetadata("", OnDisplayNameChanged));

	private readonly PersonPicture _picture = new PersonPicture();

	public string Avatar
	{
		get
		{
			return (string)GetValue(AvatarProperty);
		}
		set
		{
			SetValue(AvatarProperty, value);
		}
	}

	public string DisplayName
	{
		get
		{
			return (string)GetValue(DisplayNameProperty);
		}
		set
		{
			SetValue(DisplayNameProperty, value);
		}
	}

	public MiyousheAvatar()
	{
		base.MinWidth = (base.MinHeight = 0.0);
		base.Padding = (base.BorderThickness = new Thickness(0.0));
		base.CornerRadius = new CornerRadius(100.0);
		base.Background = new SolidColorBrush(Colors.Transparent);
		base.HorizontalContentAlignment = HorizontalAlignment.Stretch;
		base.VerticalContentAlignment = VerticalAlignment.Stretch;
		_picture.SetBinding(FrameworkElement.WidthProperty, new Binding
		{
			Source = this,
			Path = new PropertyPath("Width")
		});
		_picture.SetBinding(FrameworkElement.HeightProperty, new Binding
		{
			Source = this,
			Path = new PropertyPath("Height")
		});
		base.Content = _picture;
	}

	private static void OnAvatarChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
	{
		MiyousheAvatar control = (MiyousheAvatar)sender;
		control._picture.ProfilePicture = null;
		if (!CommunityContent.TryWebUri((args.NewValue as string) ?? "", out Uri uri))
		{
			return;
		}
		BitmapImage image = new BitmapImage();
		image.ImageFailed += delegate
		{
			if (control._picture.ProfilePicture == image)
			{
				control._picture.ProfilePicture = null;
			}
		};
		control._picture.ProfilePicture = image;
		image.UriSource = uri;
	}

	private static void OnDisplayNameChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
	{
		MiyousheAvatar miyousheAvatar = (MiyousheAvatar)sender;
		miyousheAvatar._picture.DisplayName = (args.NewValue as string) ?? "";
		AutomationProperties.SetName(miyousheAvatar, miyousheAvatar._picture.DisplayName);
		ToolTipService.SetToolTip(miyousheAvatar, miyousheAvatar._picture.DisplayName);
	}
}
