using System;
using System.Collections.Generic;
using System.Numerics;
using Microsoft.UI.Composition;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Hosting;
using Windows.UI.ViewManagement;

namespace FufuLauncher.Helpers;

internal sealed class CardEntranceAnimator
{
	private const string TranslationProperty = "Translation";

	private const int StaggerMilliseconds = 26;

	private const int MaximumDelayMilliseconds = 210;

	private const int WindowMilliseconds = 700;

	private const float VerticalOffset = 16f;

	private readonly string _module;

	private readonly HashSet<UIElement> _containers = new HashSet<UIElement>();

	private bool _active;

	private bool _failed;

	private int _session;

	private long _deadline;

	private long _nextAt;

	private UISettings? _preferences;

	private ScalarKeyFrameAnimation? _fade;

	private Vector3KeyFrameAnimation? _slide;

	public CardEntranceAnimator(string module)
	{
		_module = module;
	}

	public void Begin(ItemsControl target)
	{
		Stop();
		if (!AnimationsEnabled() || target.Items.Count == 0)
		{
			return;
		}
		_active = true;
		_deadline = Environment.TickCount64 + 700;
		_nextAt = 0L;
		int num = ++_session;
		try
		{
			target.UpdateLayout();
			AnimateContainers(target, num);
		}
		catch (Exception)
		{
			_active = false;
		}
		finally
		{
			if (num == _session)
			{
				_active = false;
			}
		}
	}

	public void ObserveContainer(ContainerContentChangingEventArgs args)
	{
		if (args.Phase != 0)
		{
			return;
		}
		if (args.InRecycleQueue)
		{
			UIElement itemContainer = args.ItemContainer;
			if ((object)itemContainer != null && _containers.Remove(itemContainer))
			{
				RestoreContainer(itemContainer);
			}
		}
		else
		{
			if (!_active)
			{
				return;
			}
			if (Environment.TickCount64 > _deadline)
			{
				_active = false;
				return;
			}
			UIElement itemContainer2 = args.ItemContainer;
			if ((object)itemContainer2 != null)
			{
				TryAnimateContainer(itemContainer2);
			}
		}
	}

	public void Stop()
	{
		_active = false;
		_session++;
		if (_containers.Count > 0)
		{
			foreach (UIElement container in _containers)
			{
				RestoreContainer(container);
			}
			_containers.Clear();
		}
		_fade?.Dispose();
		_slide?.Dispose();
		_fade = null;
		_slide = null;
	}

	private void AnimateContainers(ItemsControl target, int session)
	{
		int count = target.Items.Count;
		for (int i = 0; i < count; i++)
		{
			if (session != _session)
			{
				break;
			}
			if (!_active)
			{
				break;
			}
			if (Environment.TickCount64 > _deadline)
			{
				break;
			}
			if (!(target.ContainerFromIndex(i) is UIElement container))
			{
				break;
			}
			TryAnimateContainer(container);
		}
	}

	private void TryAnimateContainer(UIElement container)
	{
		if (!_containers.Add(container))
		{
			return;
		}
		try
		{
			ElementCompositionPreview.SetIsTranslationEnabled(container, value: true);
			Visual elementVisual = ElementCompositionPreview.GetElementVisual(container);
			PrepareAnimations(elementVisual.Compositor);
			long tickCount = Environment.TickCount64;
			long num = Math.Clamp(_nextAt - tickCount, 0L, 210L);
			_nextAt = tickCount + num + 26;
			TimeSpan delayTime = TimeSpan.FromMilliseconds(num);
			ScalarKeyFrameAnimation fade = _fade;
			Vector3KeyFrameAnimation slide = _slide;
			fade.DelayTime = delayTime;
			slide.DelayTime = delayTime;
			elementVisual.Properties.InsertVector3("Translation", new Vector3(0f, 16f, 0f));
			elementVisual.Opacity = 0f;
			elementVisual.StartAnimation("Opacity", fade);
			elementVisual.Properties.StartAnimation("Translation", slide);
		}
		catch (Exception)
		{
			_containers.Remove(container);
			_active = false;
			_failed = true;
			RestoreContainer(container);
		}
	}

	private void PrepareAnimations(Compositor compositor)
	{
		if (!(_fade != null) || !(_slide != null) || !_fade.Compositor.Equals(compositor))
		{
			_fade?.Dispose();
			_slide?.Dispose();
			CubicBezierEasingFunction easingFunction = compositor.CreateCubicBezierEasingFunction(new Vector2(0.16f, 1f), new Vector2(0.3f, 1f));
			_fade = compositor.CreateScalarKeyFrameAnimation();
			_fade.InsertKeyFrame(0f, 0f);
			_fade.InsertKeyFrame(1f, 1f, easingFunction);
			_fade.Duration = TimeSpan.FromMilliseconds(240.0);
			_fade.DelayBehavior = AnimationDelayBehavior.SetInitialValueBeforeDelay;
			_fade.StopBehavior = AnimationStopBehavior.SetToFinalValue;
			_slide = compositor.CreateVector3KeyFrameAnimation();
			_slide.InsertKeyFrame(0f, new Vector3(0f, 16f, 0f));
			_slide.InsertKeyFrame(1f, Vector3.Zero, easingFunction);
			_slide.Duration = TimeSpan.FromMilliseconds(340.0);
			_slide.DelayBehavior = AnimationDelayBehavior.SetInitialValueBeforeDelay;
			_slide.StopBehavior = AnimationStopBehavior.SetToFinalValue;
		}
	}

	private bool AnimationsEnabled()
	{
		if (_failed)
		{
			return false;
		}
		try
		{
			if ((object)_preferences == null)
			{
				_preferences = new UISettings();
			}
			return _preferences.AnimationsEnabled;
		}
		catch (Exception)
		{
			_failed = true;
			return false;
		}
	}

	private static void RestoreContainer(UIElement container)
	{
		try
		{
			Visual elementVisual = ElementCompositionPreview.GetElementVisual(container);
			elementVisual.StopAnimation("Opacity");
			elementVisual.Properties.StopAnimation("Translation");
			elementVisual.Properties.InsertVector3("Translation", Vector3.Zero);
			elementVisual.Opacity = (float)container.Opacity;
		}
		catch (Exception)
		{
		}
	}
}
