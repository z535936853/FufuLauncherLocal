using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;
using Windows.Foundation;

namespace FufuLauncher.Helpers;

public static class TrimmedToolTip
{
	private sealed class TrackState
	{
		public long TextCallbackToken { get; set; }

		public bool UpdateQueued { get; set; }

		public ToolTip? OwnedToolTip { get; set; }
	}

	public static readonly DependencyProperty IsEnabledProperty = DependencyProperty.RegisterAttached("IsEnabled", typeof(bool), typeof(TrimmedToolTip), new PropertyMetadata(false, OnIsEnabledChanged));

	private static readonly ConditionalWeakTable<TextBlock, TrackState> States = new ConditionalWeakTable<TextBlock, TrackState>();

	private const double OverflowTolerance = 0.5;

	private const double ToolTipMaxWidth = 420.0;

	public static bool GetIsEnabled(DependencyObject element)
	{
		return (bool)element.GetValue(IsEnabledProperty);
	}

	public static void SetIsEnabled(DependencyObject element, bool value)
	{
		element.SetValue(IsEnabledProperty, value);
	}

	private static void OnIsEnabledChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (!(d is TextBlock textBlock))
		{
			return;
		}
		object newValue = e.NewValue;
		if (newValue is bool && (bool)newValue)
		{
			TrackState orCreateValue = States.GetOrCreateValue(textBlock);
			if (orCreateValue.TextCallbackToken == 0L)
			{
				orCreateValue.TextCallbackToken = textBlock.RegisterPropertyChangedCallback(TextBlock.TextProperty, OnTextPropertyChanged);
			}
			textBlock.Loaded += OnTextBlockLoaded;
			textBlock.SizeChanged += OnTextBlockSizeChanged;
			ScheduleUpdate(textBlock);
		}
		else
		{
			textBlock.Loaded -= OnTextBlockLoaded;
			textBlock.SizeChanged -= OnTextBlockSizeChanged;
			if (States.TryGetValue(textBlock, out TrackState value) && value.TextCallbackToken != 0L)
			{
				textBlock.UnregisterPropertyChangedCallback(TextBlock.TextProperty, value.TextCallbackToken);
				value.TextCallbackToken = 0L;
			}
			ClearToolTip(textBlock);
		}
	}

	private static void OnTextBlockLoaded(object sender, RoutedEventArgs e)
	{
		if (sender is TextBlock textBlock)
		{
			ScheduleUpdate(textBlock);
		}
	}

	private static void OnTextBlockSizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (sender is TextBlock textBlock)
		{
			ScheduleUpdate(textBlock);
		}
	}

	private static void OnTextPropertyChanged(DependencyObject sender, DependencyProperty dp)
	{
		if (sender is TextBlock textBlock)
		{
			ScheduleUpdate(textBlock);
		}
	}

	private static void ScheduleUpdate(TextBlock textBlock)
	{
		DispatcherQueue dispatcherQueue = textBlock.DispatcherQueue;
		if ((object)dispatcherQueue == null || !dispatcherQueue.HasThreadAccess)
		{
			return;
		}
		TrackState orCreateValue = States.GetOrCreateValue(textBlock);
		if (!orCreateValue.UpdateQueued)
		{
			orCreateValue.UpdateQueued = true;
			dispatcherQueue.TryEnqueue(delegate
			{
				UpdateToolTip(textBlock);
			});
		}
	}

	private static void UpdateToolTip(TextBlock textBlock)
	{
		States.GetOrCreateValue(textBlock).UpdateQueued = false;
		if (GetIsEnabled(textBlock))
		{
			string text = ResolveText(textBlock);
			if (text.Length == 0 || !IsTextOverflowing(textBlock, text))
			{
				ClearToolTip(textBlock);
			}
			else
			{
				ApplyToolTip(textBlock, text);
			}
		}
	}

	private static void ApplyToolTip(TextBlock textBlock, string text)
	{
		TrackState orCreateValue = States.GetOrCreateValue(textBlock);
		if (!(orCreateValue.OwnedToolTip?.Content is TextBlock textBlock2) || !string.Equals(textBlock2.Text, text, StringComparison.Ordinal))
		{
			ToolTip value = (orCreateValue.OwnedToolTip = new ToolTip
			{
				Content = new TextBlock
				{
					Text = text,
					MaxWidth = 420.0,
					TextWrapping = TextWrapping.Wrap
				}
			});
			ToolTipService.SetToolTip(textBlock, value);
		}
	}

	private static void ClearToolTip(TextBlock textBlock)
	{
		if (States.TryGetValue(textBlock, out TrackState value) && (object)value.OwnedToolTip != null)
		{
			value.OwnedToolTip = null;
			ToolTipService.SetToolTip(textBlock, null);
		}
	}

	private static string ResolveText(TextBlock textBlock)
	{
		if (!string.IsNullOrEmpty(textBlock.Text))
		{
			return textBlock.Text;
		}
		if (textBlock.Inlines.Count == 0)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		AppendInlines(textBlock.Inlines, stringBuilder);
		return stringBuilder.ToString();
	}

	private static void AppendInlines(IEnumerable<Inline> inlines, StringBuilder builder)
	{
		foreach (Inline inline in inlines)
		{
			if (!(inline is Run run))
			{
				if (!(inline is Span span))
				{
					if (inline is LineBreak)
					{
						builder.Append('\n');
					}
				}
				else
				{
					AppendInlines(span.Inlines, builder);
				}
			}
			else
			{
				builder.Append(run.Text);
			}
		}
	}

	private static bool IsTextOverflowing(TextBlock textBlock, string fullText)
	{
		if (textBlock.IsTextTrimmed)
		{
			return true;
		}
		TextWrapping textWrapping = textBlock.TextWrapping;
		bool flag = (uint)(textWrapping - 2) <= 1u;
		if (!flag || textBlock.MaxLines <= 0)
		{
			return false;
		}
		double num = textBlock.ActualWidth - textBlock.Padding.Left - textBlock.Padding.Right;
		double num2 = textBlock.ActualHeight - textBlock.Padding.Top - textBlock.Padding.Bottom;
		if (num <= 0.5 || num2 <= 0.5)
		{
			return false;
		}
		TextBlock textBlock2 = CreateProbe(textBlock, fullText);
		try
		{
			textBlock2.Measure(new Size(num, double.PositiveInfinity));
		}
		catch (Exception)
		{
			return false;
		}
		return textBlock2.DesiredSize.Height > num2 + 0.5;
	}

	private static TextBlock CreateProbe(TextBlock source, string text)
	{
		return new TextBlock
		{
			Text = text,
			FlowDirection = source.FlowDirection,
			FontFamily = source.FontFamily,
			FontSize = source.FontSize,
			FontStyle = source.FontStyle,
			FontStretch = source.FontStretch,
			FontWeight = source.FontWeight,
			CharacterSpacing = source.CharacterSpacing,
			IsTextScaleFactorEnabled = source.IsTextScaleFactorEnabled,
			LineHeight = source.LineHeight,
			LineStackingStrategy = source.LineStackingStrategy,
			TextWrapping = source.TextWrapping,
			TextTrimming = TextTrimming.None,
			MaxLines = 0
		};
	}
}
