using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using Windows.UI.ViewManagement;

namespace FufuLauncher.Helpers;

public sealed class OnboardingMotion
{
	public const double SlideOffset = 30.0;

	private static readonly TimeSpan EntranceDuration = TimeSpan.FromMilliseconds(380.0);

	private static readonly TimeSpan EntranceStagger = TimeSpan.FromMilliseconds(65.0);

	private static readonly TimeSpan ExitDuration = TimeSpan.FromMilliseconds(240.0);

	private static readonly TimeSpan ExitStagger = TimeSpan.FromMilliseconds(38.0);

	private readonly Dictionary<FrameworkElement, Storyboard> _running = new Dictionary<FrameworkElement, Storyboard>();

	private bool? _animationEnabled;

	public bool AnimationEnabled
	{
		get
		{
			bool valueOrDefault = _animationEnabled == true;
			if (!_animationEnabled.HasValue)
			{
				valueOrDefault = ResolveAnimationEnabled();
				_animationEnabled = valueOrDefault;
			}
			return _animationEnabled.Value;
		}
	}

	public static IReadOnlyList<FrameworkElement> CollectVisible(Panel panel)
	{
		List<FrameworkElement> list = new List<FrameworkElement>();
		foreach (UIElement child in panel.Children)
		{
			if (child is FrameworkElement { Visibility: Visibility.Visible } frameworkElement)
			{
				list.Add(frameworkElement);
			}
		}
		return list;
	}

	public void Settle(IEnumerable<FrameworkElement> elements)
	{
		foreach (FrameworkElement element in elements)
		{
			StopRunning(element);
			element.Opacity = 1.0;
			EnsureTranslate(element).Y = 0.0;
		}
	}

	public void Prepare(IEnumerable<FrameworkElement> elements)
	{
		foreach (FrameworkElement element in elements)
		{
			StopRunning(element);
			element.Opacity = 0.0;
			EnsureTranslate(element).Y = 30.0;
		}
	}

	public Task EnterAsync(IReadOnlyList<FrameworkElement> elements)
	{
		return PlayAsync(elements, entrance: true);
	}

	public Task ExitAsync(IReadOnlyList<FrameworkElement> elements)
	{
		return PlayAsync(elements, entrance: false);
	}

	private static bool ResolveAnimationEnabled()
	{
		try
		{
			return new UISettings().AnimationsEnabled;
		}
		catch
		{
			return true;
		}
	}

	private async Task PlayAsync(IReadOnlyList<FrameworkElement> elements, bool entrance)
	{
		if (elements.Count == 0)
		{
			return;
		}
		if (!AnimationEnabled)
		{
			ApplyFinalState(elements, entrance);
			return;
		}
		Storyboard storyboard = new Storyboard();
		CubicEase easing = (entrance ? new CubicEase
		{
			EasingMode = EasingMode.EaseOut
		} : new CubicEase
		{
			EasingMode = EasingMode.EaseIn
		});
		Duration duration = new Duration(entrance ? EntranceDuration : ExitDuration);
		TimeSpan timeSpan = (entrance ? EntranceStagger : ExitStagger);
		for (int i = 0; i < elements.Count; i++)
		{
			FrameworkElement frameworkElement = elements[i];
			StopRunning(frameworkElement);
			int num = (entrance ? i : (elements.Count - 1 - i));
			TimeSpan beginTime = TimeSpan.FromMilliseconds(timeSpan.TotalMilliseconds * (double)num);
			TranslateTransform target = EnsureTranslate(frameworkElement);
			storyboard.Children.Add(CreateAnimation(frameworkElement, "Opacity", entrance ? 1.0 : 0.0, duration, beginTime, easing));
			storyboard.Children.Add(CreateAnimation(target, "Y", entrance ? 0.0 : 30.0, duration, beginTime, easing));
			_running[frameworkElement] = storyboard;
		}
		TaskCompletionSource<bool> completion = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
		storyboard.Completed += delegate
		{
			completion.TrySetResult(result: true);
		};
		storyboard.Begin();
		await completion.Task;
		try
		{
			storyboard.Stop();
		}
		catch
		{
		}
		ApplyFinalState(elements, entrance);
		foreach (FrameworkElement element in elements)
		{
			_running.Remove(element);
		}
	}

	private static void ApplyFinalState(IReadOnlyList<FrameworkElement> elements, bool entrance)
	{
		foreach (FrameworkElement element in elements)
		{
			element.Opacity = (entrance ? 1 : 0);
			EnsureTranslate(element).Y = (entrance ? 0.0 : 30.0);
		}
	}

	private void StopRunning(FrameworkElement element)
	{
		if (!_running.Remove(element, out Storyboard value))
		{
			return;
		}
		try
		{
			value.Stop();
		}
		catch
		{
		}
	}

	private static TranslateTransform EnsureTranslate(FrameworkElement element)
	{
		if (element.RenderTransform is TranslateTransform result)
		{
			return result;
		}
		return (TranslateTransform)(element.RenderTransform = new TranslateTransform());
	}

	private static DoubleAnimation CreateAnimation(DependencyObject target, string property, double to, Duration duration, TimeSpan beginTime, EasingFunctionBase easing)
	{
		DoubleAnimation obj = new DoubleAnimation
		{
			To = to,
			Duration = duration,
			BeginTime = beginTime,
			EasingFunction = easing,
			EnableDependentAnimation = true
		};
		Storyboard.SetTarget(obj, target);
		Storyboard.SetTargetProperty(obj, property);
		return obj;
	}
}
