using System;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;

namespace FufuLauncher.Views;

public sealed class MiyousheIcon : UserControl
{
	public static readonly DependencyProperty KindProperty = DependencyProperty.Register("Kind", typeof(string), typeof(MiyousheIcon), new PropertyMetadata("Like", OnKindChanged));

	private readonly Path _path = new Path
	{
		Width = 24.0,
		Height = 24.0,
		StrokeThickness = 1.8,
		StrokeLineJoin = PenLineJoin.Round,
		StrokeStartLineCap = PenLineCap.Round,
		StrokeEndLineCap = PenLineCap.Round
	};

	public string Kind
	{
		get
		{
			return (string)GetValue(KindProperty);
		}
		set
		{
			SetValue(KindProperty, value);
		}
	}

	public MiyousheIcon()
	{
		base.Width = (base.Height = 14.0);
		base.VerticalAlignment = VerticalAlignment.Center;
		_path.SetBinding(Shape.StrokeProperty, new Binding
		{
			Source = this,
			Path = new PropertyPath("Foreground")
		});
		base.Content = new Viewbox
		{
			Child = _path
		};
		UpdatePath();
	}

	private static void OnKindChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
	{
		((MiyousheIcon)sender).UpdatePath();
	}

	private void UpdatePath()
	{
		Path path = _path;
		Type typeFromHandle = typeof(Geometry);
		string kind = Kind;
		string value = ((kind == "Eye") ? "M2 12 C4.4 7.1 7.7 4.5 12 4.5 C16.3 4.5 19.6 7.1 22 12 C19.6 16.9 16.3 19.5 12 19.5 C7.7 19.5 4.4 16.9 2 12 Z M15.2 12 A3.2 3.2 0 1 1 8.8 12 A3.2 3.2 0 1 1 15.2 12" : ((!(kind == "Comment")) ? "M8 10 L11.5 3 C12.3 1.3 14.7 2.1 14.7 4 L14 10 H19 C20.8 10 21.7 11.6 21.3 13.2 L19.8 19.2 C19.5 20.3 18.5 21 17.4 21 H8 M8 10 H3 V21 H8 V10" : "M5 4 H19 A3 3 0 0 1 22 7 V15 A3 3 0 0 1 19 18 H9 L4 22 V18 A3 3 0 0 1 2 15 V7 A3 3 0 0 1 5 4 Z"));
		path.Data = (Geometry)XamlBindingHelper.ConvertValue(typeFromHandle, value);
	}
}
