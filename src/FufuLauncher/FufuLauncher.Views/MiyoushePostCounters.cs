using System.Linq;
using System.Text.RegularExpressions;
using FufuLauncher.Helpers;
using FufuLauncher.Models.Miyoushe;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;

namespace FufuLauncher.Views;

public sealed class MiyoushePostCounters : UserControl
{
	public static readonly DependencyProperty CountersProperty = DependencyProperty.Register("Counters", typeof(string), typeof(MiyoushePostCounters), new PropertyMetadata("", OnCountersChanged));

	public static readonly DependencyProperty PostProperty = DependencyProperty.Register("Post", typeof(CommunityPost), typeof(MiyoushePostCounters), new PropertyMetadata(null, OnCountersChanged));

	public static readonly DependencyProperty IsInteractiveProperty = DependencyProperty.Register("IsInteractive", typeof(bool), typeof(MiyoushePostCounters), new PropertyMetadata(false, OnCountersChanged));

	public static readonly DependencyProperty IsInteractionEnabledProperty = DependencyProperty.Register("IsInteractionEnabled", typeof(bool), typeof(MiyoushePostCounters), new PropertyMetadata(true, OnEnabledChanged));

	private readonly StackPanel _panel = new StackPanel
	{
		Orientation = Orientation.Horizontal,
		Spacing = 12.0
	};

	public CommunityPost? Post
	{
		get
		{
			return (CommunityPost)GetValue(PostProperty);
		}
		set
		{
			SetValue(PostProperty, value);
		}
	}

	public bool IsInteractive
	{
		get
		{
			return (bool)GetValue(IsInteractiveProperty);
		}
		set
		{
			SetValue(IsInteractiveProperty, value);
		}
	}

	public bool IsInteractionEnabled
	{
		get
		{
			return (bool)GetValue(IsInteractionEnabledProperty);
		}
		set
		{
			SetValue(IsInteractionEnabledProperty, value);
		}
	}

	public string Counters
	{
		get
		{
			return GetCounters(this);
		}
		set
		{
			SetCounters(this, value);
		}
	}

	public event RoutedEventHandler? LikeRequested;

	public event RoutedEventHandler? CommentRequested;

	public MiyoushePostCounters()
	{
		base.Content = _panel;
	}

	public static string GetCounters(DependencyObject target)
	{
		return (string)target.GetValue(CountersProperty);
	}

	public static void SetCounters(DependencyObject target, string value)
	{
		target.SetValue(CountersProperty, value);
	}

	private static void OnCountersChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
	{
		MiyoushePostCounters miyoushePostCounters = (MiyoushePostCounters)sender;
		miyoushePostCounters.Render(miyoushePostCounters.Post?.Counters ?? miyoushePostCounters.Counters);
	}

	private static void OnEnabledChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
	{
		foreach (ButtonBase item in ((MiyoushePostCounters)sender)._panel.Children.OfType<ButtonBase>())
		{
			item.IsEnabled = (bool)args.NewValue;
		}
	}

	private void Render(string value)
	{
		_panel.Children.Clear();
		MatchCollection matchCollection = Regex.Matches(value, "[◉♡☏]");
		for (int i = 0; i < matchCollection.Count; i++)
		{
			Match match = matchCollection[i];
			MiyousheIcon miyousheIcon = new MiyousheIcon();
			MiyousheIcon miyousheIcon2 = miyousheIcon;
			string value2 = match.Value;
			string kind = ((value2 == "◉") ? "Eye" : ((!(value2 == "♡")) ? "Comment" : "Like"));
			miyousheIcon2.Kind = kind;
			MiyousheIcon miyousheIcon3 = miyousheIcon;
			miyousheIcon3.SetBinding(Control.ForegroundProperty, new Binding
			{
				Source = this,
				Path = new PropertyPath("Foreground")
			});
			int num = ((i + 1 < matchCollection.Count) ? matchCollection[i + 1].Index : value.Length);
			TextBlock textBlock = new TextBlock();
			int num2 = match.Index + match.Length;
			textBlock.Text = value.Substring(num2, num - num2).Trim();
			textBlock.VerticalAlignment = VerticalAlignment.Center;
			TextBlock textBlock2 = textBlock;
			textBlock2.SetBinding(TextBlock.ForegroundProperty, new Binding
			{
				Source = this,
				Path = new PropertyPath("Foreground")
			});
			textBlock2.SetBinding(TextBlock.FontSizeProperty, new Binding
			{
				Source = this,
				Path = new PropertyPath("FontSize")
			});
			StackPanel stackPanel = new StackPanel
			{
				Orientation = Orientation.Horizontal,
				Spacing = 5.0
			};
			stackPanel.Children.Add(miyousheIcon3);
			stackPanel.Children.Add(textBlock2);
			if (IsInteractive && Post != null && match.Value != "◉")
			{
				ButtonBase buttonBase;
				if (match.Value == "♡")
				{
					ToggleButton like = new ToggleButton
					{
						IsChecked = Post.IsLiked
					};
					like.Click += delegate(object _, RoutedEventArgs args)
					{
						like.IsChecked = Post?.IsLiked ?? false;
						this.LikeRequested?.Invoke(this, args);
					};
					buttonBase = like;
				}
				else
				{
					Button button = new Button();
					button.Click += delegate(object _, RoutedEventArgs args)
					{
						this.CommentRequested?.Invoke(this, args);
					};
					buttonBase = button;
				}
				buttonBase.Content = stackPanel;
				ButtonBase buttonBase2 = buttonBase;
				double minWidth = (buttonBase.MinHeight = 0.0);
				buttonBase2.MinWidth = minWidth;
				buttonBase.Padding = new Thickness(3.0, 2.0, 3.0, 2.0);
				buttonBase.BorderThickness = new Thickness(0.0);
				buttonBase.CornerRadius = new CornerRadius(6.0);
				buttonBase.Background = new SolidColorBrush(Colors.Transparent);
				buttonBase.IsEnabled = IsInteractionEnabled;
				buttonBase.SetBinding(Control.ForegroundProperty, new Binding
				{
					Source = this,
					Path = new PropertyPath("Foreground")
				});
				miyousheIcon3.SetBinding(Control.ForegroundProperty, new Binding
				{
					Source = buttonBase,
					Path = new PropertyPath("Foreground")
				});
				textBlock2.SetBinding(TextBlock.ForegroundProperty, new Binding
				{
					Source = buttonBase,
					Path = new PropertyPath("Foreground")
				});
				string localized = ((!(match.Value == "♡")) ? "Miyoushe_PublishComment" : (Post.IsLiked ? "Miyoushe_Liked" : "Miyoushe_Like")).GetLocalized();
				ToolTipService.SetToolTip(buttonBase, localized);
				AutomationProperties.SetName(buttonBase, localized + " " + textBlock2.Text);
				_panel.Children.Add(buttonBase);
			}
			else
			{
				_panel.Children.Add(stackPanel);
			}
		}
	}
}
