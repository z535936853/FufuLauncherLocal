using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using FufuLauncher.Helpers;
using FufuLauncher.ViewModels;
using Microsoft.UI.Composition;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Hosting;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media.Animation;
using WinRT;
using WinRT.FufuLauncherVtableClasses;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
[WinRTExposedType(typeof(FufuLauncher_Views_PluginPageWinRTTypeDetails))]
public sealed class LanguageSelectionPage : Page, IComponentConnector
{
	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private interface ILanguageSelectionPage_Bindings
	{
		void Initialize();

		void Update();

		void StopTracking();

		void DisconnectUnloadedObject(int connectionId);
	}

	private interface ILanguageSelectionPage_BindingsScopeConnector
	{
		WeakReference Parent { get; set; }

		bool ContainsElement(int connectionId);

		void RegisterForElementConnection(int connectionId, IComponentConnector connector);
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	private static class XamlBindingSetters
	{
		public static void Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(Control obj, bool value)
		{
			obj.IsEnabled = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(ItemsControl obj, object value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = XamlBindingHelper.ConvertValue(typeof(object), targetNullValue);
			}
			obj.ItemsSource = value;
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
	[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
	private class LanguageSelectionPage_obj1_Bindings : IComponentConnector, ILanguageSelectionPage_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class LanguageSelectionPage_obj1_BindingsTracking
		{
			private WeakReference<LanguageSelectionPage_obj1_Bindings> weakRefToBindingObj;

			private LanguageSelectionViewModel cache_ViewModel;

			public LanguageSelectionPage_obj1_BindingsTracking(LanguageSelectionPage_obj1_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<LanguageSelectionPage_obj1_Bindings>(obj);
			}

			public LanguageSelectionPage_obj1_Bindings TryGetBindingObject()
			{
				LanguageSelectionPage_obj1_Bindings target = null;
				if (weakRefToBindingObj != null)
				{
					weakRefToBindingObj.TryGetTarget(out target);
					if (target == null)
					{
						weakRefToBindingObj = null;
						ReleaseAllListeners();
					}
				}
				return target;
			}

			public void ReleaseAllListeners()
			{
				UpdateChildListeners_ViewModel(null);
			}

			public void PropertyChanged_ViewModel(object sender, PropertyChangedEventArgs e)
			{
				LanguageSelectionPage_obj1_Bindings languageSelectionPage_obj1_Bindings = TryGetBindingObject();
				if (languageSelectionPage_obj1_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				LanguageSelectionViewModel languageSelectionViewModel = sender as LanguageSelectionViewModel;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (languageSelectionViewModel != null)
					{
						languageSelectionPage_obj1_Bindings.Update_ViewModel_IsLanguageSelected(languageSelectionViewModel.IsLanguageSelected, 1073741824);
					}
				}
				else if (propertyName == "IsLanguageSelected" && languageSelectionViewModel != null)
				{
					languageSelectionPage_obj1_Bindings.Update_ViewModel_IsLanguageSelected(languageSelectionViewModel.IsLanguageSelected, 1073741824);
				}
			}

			public void UpdateChildListeners_ViewModel(LanguageSelectionViewModel obj)
			{
				if (obj != cache_ViewModel)
				{
					if (cache_ViewModel != null)
					{
						((INotifyPropertyChanged)cache_ViewModel).PropertyChanged -= PropertyChanged_ViewModel;
						cache_ViewModel = null;
					}
					if (obj != null)
					{
						cache_ViewModel = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel;
					}
				}
			}
		}

		private LanguageSelectionPage dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private Button obj10;

		private GridView obj15;

		private LanguageSelectionPage_obj1_BindingsTracking bindingsTracking;

		public LanguageSelectionPage_obj1_Bindings()
		{
			bindingsTracking = new LanguageSelectionPage_obj1_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 10:
				obj10 = target.As<Button>();
				break;
			case 15:
				obj15 = target.As<GridView>();
				break;
			}
		}

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		public IComponentConnector GetBindingConnector(int connectionId, object target)
		{
			return null;
		}

		public void Initialize()
		{
			if (!initialized)
			{
				Update();
			}
		}

		public void Update()
		{
			Update_(dataRoot, int.MinValue);
			initialized = true;
		}

		public void StopTracking()
		{
			bindingsTracking.ReleaseAllListeners();
			initialized = false;
		}

		public void DisconnectUnloadedObject(int connectionId)
		{
			throw new ArgumentException("No unloadable elements to disconnect.");
		}

		public bool SetDataRoot(object newDataRoot)
		{
			bindingsTracking.ReleaseAllListeners();
			if (newDataRoot != null)
			{
				dataRoot = newDataRoot.As<LanguageSelectionPage>();
				return true;
			}
			return false;
		}

		public void Activated(object obj, WindowActivatedEventArgs data)
		{
			Initialize();
		}

		public void Loading(FrameworkElement src, object data)
		{
			Initialize();
		}

		private void Update_(LanguageSelectionPage obj, int phase)
		{
			if (obj != null && (phase & -1073741823) != 0)
			{
				Update_ViewModel(obj.ViewModel, phase);
			}
		}

		private void Update_ViewModel(LanguageSelectionViewModel obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel(obj);
			if (obj != null)
			{
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_IsLanguageSelected(obj.IsLanguageSelected, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_ViewModel_Languages(obj.Languages, phase);
				}
			}
		}

		private void Update_ViewModel_IsLanguageSelected(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(obj10, obj);
			}
		}

		private void Update_ViewModel_Languages(ObservableCollection<LanguageOption> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj15, obj, null);
			}
		}
	}

	private readonly OnboardingMotion _motion = new OnboardingMotion();

	private bool _hasEntered;

	private bool _isLeaving;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid ActionBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button ConfirmButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Image IconImage;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock TitleText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock SubtitleText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid LanguageGridArea;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ILanguageSelectionPage_Bindings Bindings;

	public LanguageSelectionViewModel ViewModel { get; }

	public LanguageSelectionPage()
	{
		ViewModel = App.GetService<LanguageSelectionViewModel>();
		InitializeComponent();
	}

	private IReadOnlyList<FrameworkElement> GetMotionItems()
	{
		return new FrameworkElement[5] { IconImage, TitleText, SubtitleText, LanguageGridArea, ActionBar };
	}

	private void OnPageLoaded(object sender, RoutedEventArgs e)
	{
		if (!_hasEntered)
		{
			_hasEntered = true;
			IReadOnlyList<FrameworkElement> motionItems = GetMotionItems();
			_motion.Prepare(motionItems);
			_motion.EnterAsync(motionItems);
		}
	}

	private void OnLanguageItemClick(object sender, ItemClickEventArgs e)
	{
		if (e.ClickedItem is LanguageOption language)
		{
			ViewModel.SelectLanguage(language);
		}
	}

	private void OnCardPointerEntered(object sender, PointerRoutedEventArgs e)
	{
		if (sender is Border border)
		{
			(border.Resources["HoverInStoryboard"] as Storyboard)?.Begin();
		}
	}

	private void OnCardPointerExited(object sender, PointerRoutedEventArgs e)
	{
		if (sender is Border border)
		{
			(border.Resources["HoverOutStoryboard"] as Storyboard)?.Begin();
		}
	}

	private void OnCardLoaded(object sender, RoutedEventArgs e)
	{
		if (!(sender is FrameworkElement frameworkElement) || (frameworkElement.Tag is string text && text == "animSet"))
		{
			return;
		}
		frameworkElement.Tag = "animSet";
		try
		{
			Visual elementVisual = ElementCompositionPreview.GetElementVisual(frameworkElement);
			if (!(elementVisual == null))
			{
				Compositor compositor = elementVisual.Compositor;
				ScalarKeyFrameAnimation scalarKeyFrameAnimation = compositor.CreateScalarKeyFrameAnimation();
				scalarKeyFrameAnimation.Target = "Opacity";
				scalarKeyFrameAnimation.InsertExpressionKeyFrame(1f, "this.FinalValue");
				scalarKeyFrameAnimation.Duration = TimeSpan.FromMilliseconds(280.0);
				ImplicitAnimationCollection implicitAnimationCollection = compositor.CreateImplicitAnimationCollection();
				implicitAnimationCollection["Opacity"] = scalarKeyFrameAnimation;
				elementVisual.ImplicitAnimations = implicitAnimationCollection;
			}
		}
		catch
		{
		}
	}

	private async void OnConfirmClick(object sender, RoutedEventArgs e)
	{
		if (ViewModel.SelectedLanguage != null && !_isLeaving)
		{
			_isLeaving = true;
			IReadOnlyList<FrameworkElement> motionItems = GetMotionItems();
			_motion.Settle(motionItems);
			await _motion.ExitAsync(motionItems);
			await ViewModel.ConfirmLanguageCommand.ExecuteAsync(null);
			if (base.Frame.CanGoBack)
			{
				base.Frame.BackStack.Clear();
			}
			base.Frame.Navigate(typeof(AgreementPage));
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Pages/LanguageSelectionPage.xaml");
			Application.LoadComponent(this, resourceLocator, ComponentResourceLocation.Application);
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void Connect(int connectionId, object target)
	{
		switch (connectionId)
		{
		case 1:
			target.As<Page>().Loaded += OnPageLoaded;
			break;
		case 5:
		{
			Border border = target.As<Border>();
			border.PointerEntered += OnCardPointerEntered;
			border.PointerExited += OnCardPointerExited;
			border.Loaded += OnCardLoaded;
			break;
		}
		case 7:
			target.As<Grid>().Loaded += OnCardLoaded;
			break;
		case 8:
			target.As<Grid>().Loaded += OnCardLoaded;
			break;
		case 9:
			ActionBar = target.As<Grid>();
			break;
		case 10:
			ConfirmButton = target.As<Button>();
			ConfirmButton.Click += OnConfirmClick;
			break;
		case 11:
			IconImage = target.As<Image>();
			break;
		case 12:
			TitleText = target.As<TextBlock>();
			break;
		case 13:
			SubtitleText = target.As<TextBlock>();
			break;
		case 14:
			LanguageGridArea = target.As<Grid>();
			break;
		case 15:
			target.As<GridView>().ItemClick += OnLanguageItemClick;
			break;
		}
		_contentLoaded = true;
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public IComponentConnector GetBindingConnector(int connectionId, object target)
	{
		IComponentConnector result = null;
		if (connectionId == 1)
		{
			Page obj = (Page)target;
			LanguageSelectionPage_obj1_Bindings languageSelectionPage_obj1_Bindings = new LanguageSelectionPage_obj1_Bindings();
			result = languageSelectionPage_obj1_Bindings;
			languageSelectionPage_obj1_Bindings.SetDataRoot(this);
			Bindings = languageSelectionPage_obj1_Bindings;
			obj.Loading += languageSelectionPage_obj1_Bindings.Loading;
		}
		return result;
	}
}
