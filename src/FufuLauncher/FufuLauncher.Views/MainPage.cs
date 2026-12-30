using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Numerics;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using FufuLauncher.Messages;
using FufuLauncher.Models;
using FufuLauncher.Models.GameServer;
using FufuLauncher.Models.MiHoYo.Identity;
using FufuLauncher.Services;
using FufuLauncher.Services.Background;
using FufuLauncher.Services.GameServer;
using FufuLauncher.ViewModels;
using Microsoft.UI.Composition;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Hosting;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Media.Imaging;
using Microsoft.UI.Xaml.Navigation;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using Windows.Foundation;
using Windows.System;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
[WinRTExposedType(typeof(FufuLauncher_Views_PluginPageWinRTTypeDetails))]
public sealed class MainPage : Page, IComponentConnector
{
	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private interface IMainPage_Bindings
	{
		void Initialize();

		void Update();

		void StopTracking();

		void DisconnectUnloadedObject(int connectionId);
	}

	private interface IMainPage_BindingsScopeConnector
	{
		WeakReference Parent { get; set; }

		bool ContainsElement(int connectionId);

		void RegisterForElementConnection(int connectionId, IComponentConnector connector);
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	private static class XamlBindingSetters
	{
		public static void Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(ButtonBase obj, ICommand value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = (ICommand)XamlBindingHelper.ConvertValue(typeof(ICommand), targetNullValue);
			}
			obj.Command = value;
		}

		public static void Set_Microsoft_UI_Xaml_UIElement_Visibility(UIElement obj, Visibility value)
		{
			obj.Visibility = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(Control obj, bool value)
		{
			obj.IsEnabled = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_Border_Background(Border obj, Brush value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = (Brush)XamlBindingHelper.ConvertValue(typeof(Brush), targetNullValue);
			}
			obj.Background = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_ProgressRing_IsActive(ProgressRing obj, bool value)
		{
			obj.IsActive = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_FontIcon_FontSize(FontIcon obj, double value)
		{
			obj.FontSize = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_IconElement_Foreground(IconElement obj, Brush value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = (Brush)XamlBindingHelper.ConvertValue(typeof(Brush), targetNullValue);
			}
			obj.Foreground = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_TextBlock_Foreground(TextBlock obj, Brush value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = (Brush)XamlBindingHelper.ConvertValue(typeof(Brush), targetNullValue);
			}
			obj.Foreground = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_FontIcon_Glyph(FontIcon obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.Glyph = value ?? string.Empty;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(TextBlock obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.Text = value ?? string.Empty;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(ItemsControl obj, object value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = XamlBindingHelper.ConvertValue(typeof(object), targetNullValue);
			}
			obj.ItemsSource = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_Image_Source(Image obj, ImageSource value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = (ImageSource)XamlBindingHelper.ConvertValue(typeof(ImageSource), targetNullValue);
			}
			obj.Source = value;
		}

		public static void Set_Microsoft_UI_Xaml_UIElement_Opacity(UIElement obj, double value)
		{
			obj.Opacity = value;
		}

		public static void Set_Microsoft_UI_Xaml_Documents_Run_Text(Run obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.Text = value ?? string.Empty;
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class MainPage_obj22_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IMainPage_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class MainPage_obj22_BindingsTracking
		{
			private WeakReference<MainPage_obj22_Bindings> weakRefToBindingObj;

			public MainPage_obj22_BindingsTracking(MainPage_obj22_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<MainPage_obj22_Bindings>(obj);
			}

			public MainPage_obj22_Bindings TryGetBindingObject()
			{
				MainPage_obj22_Bindings target = null;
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
				UpdateChildListeners_(null);
			}

			public void PropertyChanged_(object sender, PropertyChangedEventArgs e)
			{
				MainPage_obj22_Bindings mainPage_obj22_Bindings = TryGetBindingObject();
				if (mainPage_obj22_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				PresetModel presetModel = sender as PresetModel;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (presetModel != null)
					{
						mainPage_obj22_Bindings.Update_IsNotActive(presetModel.IsNotActive, 1073741824);
						mainPage_obj22_Bindings.Update_IsActive(presetModel.IsActive, 1073741824);
					}
				}
				else if (!(propertyName == "IsNotActive"))
				{
					if (propertyName == "IsActive" && presetModel != null)
					{
						mainPage_obj22_Bindings.Update_IsActive(presetModel.IsActive, 1073741824);
					}
				}
				else if (presetModel != null)
				{
					mainPage_obj22_Bindings.Update_IsNotActive(presetModel.IsNotActive, 1073741824);
				}
			}

			public void UpdateChildListeners_(PresetModel obj)
			{
				MainPage_obj22_Bindings mainPage_obj22_Bindings = TryGetBindingObject();
				if (mainPage_obj22_Bindings != null)
				{
					if (mainPage_obj22_Bindings.dataRoot != null)
					{
						((INotifyPropertyChanged)mainPage_obj22_Bindings.dataRoot).PropertyChanged -= PropertyChanged_;
					}
					if (obj != null)
					{
						mainPage_obj22_Bindings.dataRoot = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_;
					}
				}
			}
		}

		private PresetModel dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private ResourceDictionary localResources;

		private WeakReference<FrameworkElement> converterLookupRoot;

		private bool removedDataContextHandler;

		private WeakReference obj22;

		private Button obj23;

		private FontIcon obj24;

		private TextBlock obj25;

		private MainPage_obj22_BindingsTracking bindingsTracking;

		public MainPage_obj22_Bindings()
		{
			bindingsTracking = new MainPage_obj22_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 22:
				obj22 = new WeakReference(target.As<Grid>());
				break;
			case 23:
				obj23 = target.As<Button>();
				break;
			case 24:
				obj24 = target.As<FontIcon>();
				break;
			case 25:
				obj25 = target.As<TextBlock>();
				break;
			}
		}

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		public IComponentConnector GetBindingConnector(int connectionId, object target)
		{
			return null;
		}

		public void DataContextChangedHandler(FrameworkElement sender, DataContextChangedEventArgs args)
		{
			if (SetDataRoot(args.NewValue))
			{
				Update();
			}
		}

		public bool ProcessBinding(uint phase)
		{
			throw new NotImplementedException();
		}

		public int ProcessBindings(ContainerContentChangingEventArgs args)
		{
			int nextPhase = -1;
			ProcessBindings(args.Item, args.ItemIndex, (int)args.Phase, out nextPhase);
			return nextPhase;
		}

		public void ResetTemplate()
		{
			Recycle();
		}

		public void ProcessBindings(object item, int itemIndex, int phase, out int nextPhase)
		{
			nextPhase = -1;
			if (phase == 0)
			{
				nextPhase = -1;
				SetDataRoot(item);
				if (!removedDataContextHandler)
				{
					removedDataContextHandler = true;
					Grid grid = obj22.Target as Grid;
					if (grid != null)
					{
						grid.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<PresetModel>(), 1 << phase);
		}

		public void Recycle()
		{
			bindingsTracking.ReleaseAllListeners();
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
				dataRoot = newDataRoot.As<PresetModel>();
				return true;
			}
			return false;
		}

		public void SetConverterLookupRoot(FrameworkElement rootElement)
		{
			converterLookupRoot = new WeakReference<FrameworkElement>(rootElement);
		}

		public IValueConverter LookupConverter(string key)
		{
			if (localResources == null)
			{
				converterLookupRoot.TryGetTarget(out var target);
				localResources = target.Resources;
				converterLookupRoot = null;
			}
			return (IValueConverter)(localResources.ContainsKey(key) ? localResources[key] : Application.Current.Resources[key]);
		}

		private void Update_(PresetModel obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_(obj);
			if (obj != null)
			{
				if ((phase & -1073741823) != 0)
				{
					Update_IsNotActive(obj.IsNotActive, phase);
					Update_IsActive(obj.IsActive, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_Name(obj.Name, phase);
				}
			}
		}

		private void Update_IsNotActive(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(obj23, obj);
			}
		}

		private void Update_IsActive(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj24, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_Name(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj25, obj, null);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class MainPage_obj50_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IMainPage_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class MainPage_obj50_BindingsTracking
		{
			private WeakReference<MainPage_obj50_Bindings> weakRefToBindingObj;

			public MainPage_obj50_BindingsTracking(MainPage_obj50_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<MainPage_obj50_Bindings>(obj);
			}

			public MainPage_obj50_Bindings TryGetBindingObject()
			{
				MainPage_obj50_Bindings target = null;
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
				UpdateChildListeners_(null);
			}

			public void PropertyChanged_(object sender, PropertyChangedEventArgs e)
			{
				MainPage_obj50_Bindings mainPage_obj50_Bindings = TryGetBindingObject();
				if (mainPage_obj50_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				InjectionModuleInfo injectionModuleInfo = sender as InjectionModuleInfo;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (injectionModuleInfo != null)
					{
						mainPage_obj50_Bindings.Update_IsSelected(injectionModuleInfo.IsSelected, 1073741824);
					}
				}
				else if (propertyName == "IsSelected" && injectionModuleInfo != null)
				{
					mainPage_obj50_Bindings.Update_IsSelected(injectionModuleInfo.IsSelected, 1073741824);
				}
			}

			public void UpdateChildListeners_(InjectionModuleInfo obj)
			{
				MainPage_obj50_Bindings mainPage_obj50_Bindings = TryGetBindingObject();
				if (mainPage_obj50_Bindings != null)
				{
					if (mainPage_obj50_Bindings.dataRoot != null)
					{
						((INotifyPropertyChanged)mainPage_obj50_Bindings.dataRoot).PropertyChanged -= PropertyChanged_;
					}
					if (obj != null)
					{
						mainPage_obj50_Bindings.dataRoot = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_;
					}
				}
			}
		}

		private InjectionModuleInfo dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj50;

		private FontIcon obj51;

		private TextBlock obj52;

		private TextBlock obj53;

		private MainPage_obj50_BindingsTracking bindingsTracking;

		public MainPage_obj50_Bindings()
		{
			bindingsTracking = new MainPage_obj50_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 50:
				obj50 = new WeakReference(target.As<Grid>());
				break;
			case 51:
				obj51 = target.As<FontIcon>();
				break;
			case 52:
				obj52 = target.As<TextBlock>();
				break;
			case 53:
				obj53 = target.As<TextBlock>();
				break;
			}
		}

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		public IComponentConnector GetBindingConnector(int connectionId, object target)
		{
			return null;
		}

		public void DataContextChangedHandler(FrameworkElement sender, DataContextChangedEventArgs args)
		{
			if (SetDataRoot(args.NewValue))
			{
				Update();
			}
		}

		public bool ProcessBinding(uint phase)
		{
			throw new NotImplementedException();
		}

		public int ProcessBindings(ContainerContentChangingEventArgs args)
		{
			int nextPhase = -1;
			ProcessBindings(args.Item, args.ItemIndex, (int)args.Phase, out nextPhase);
			return nextPhase;
		}

		public void ResetTemplate()
		{
			Recycle();
		}

		public void ProcessBindings(object item, int itemIndex, int phase, out int nextPhase)
		{
			nextPhase = -1;
			if (phase == 0)
			{
				nextPhase = -1;
				SetDataRoot(item);
				if (!removedDataContextHandler)
				{
					removedDataContextHandler = true;
					Grid grid = obj50.Target as Grid;
					if (grid != null)
					{
						grid.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<InjectionModuleInfo>(), 1 << phase);
		}

		public void Recycle()
		{
			bindingsTracking.ReleaseAllListeners();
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
				dataRoot = newDataRoot.As<InjectionModuleInfo>();
				return true;
			}
			return false;
		}

		private void Update_(InjectionModuleInfo obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_(obj);
			if (obj != null)
			{
				if ((phase & -1073741823) != 0)
				{
					Update_IsSelected(obj.IsSelected, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_Name(obj.Name, phase);
					Update_Description(obj.Description, phase);
				}
			}
		}

		private void Update_IsSelected(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				Update_IsSelected_Cast_IsSelected_To_Visibility((!obj) ? Visibility.Collapsed : Visibility.Visible, phase);
			}
		}

		private void Update_IsSelected_Cast_IsSelected_To_Visibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj51, obj);
			}
		}

		private void Update_Name(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj52, obj, null);
			}
		}

		private void Update_Description(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj53, obj, null);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class MainPage_obj58_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IMainPage_Bindings
	{
		private BackgroundUrlInfo dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj58;

		private Image obj59;

		private TextBlock obj60;

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 58:
				obj58 = new WeakReference(target.As<Grid>());
				break;
			case 59:
				obj59 = target.As<Image>();
				break;
			case 60:
				obj60 = target.As<TextBlock>();
				break;
			}
		}

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		public IComponentConnector GetBindingConnector(int connectionId, object target)
		{
			return null;
		}

		public void DataContextChangedHandler(FrameworkElement sender, DataContextChangedEventArgs args)
		{
			if (SetDataRoot(args.NewValue))
			{
				Update();
			}
		}

		public bool ProcessBinding(uint phase)
		{
			throw new NotImplementedException();
		}

		public int ProcessBindings(ContainerContentChangingEventArgs args)
		{
			int nextPhase = -1;
			ProcessBindings(args.Item, args.ItemIndex, (int)args.Phase, out nextPhase);
			return nextPhase;
		}

		public void ResetTemplate()
		{
			Recycle();
		}

		public void ProcessBindings(object item, int itemIndex, int phase, out int nextPhase)
		{
			nextPhase = -1;
			if (phase == 0)
			{
				nextPhase = -1;
				SetDataRoot(item);
				if (!removedDataContextHandler)
				{
					removedDataContextHandler = true;
					Grid grid = obj58.Target as Grid;
					if (grid != null)
					{
						grid.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<BackgroundUrlInfo>(), 1 << phase);
		}

		public void Recycle()
		{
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
		}

		public void DisconnectUnloadedObject(int connectionId)
		{
			throw new ArgumentException("No unloadable elements to disconnect.");
		}

		public bool SetDataRoot(object newDataRoot)
		{
			if (newDataRoot != null)
			{
				dataRoot = newDataRoot.As<BackgroundUrlInfo>();
				return true;
			}
			return false;
		}

		private void Update_(BackgroundUrlInfo obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_ThumbnailUrl(obj.ThumbnailUrl, phase);
				Update_TypeText(obj.TypeText, phase);
			}
		}

		private void Update_ThumbnailUrl(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Image_Source(obj59, (ImageSource)XamlBindingHelper.ConvertValue(typeof(ImageSource), obj), null);
			}
		}

		private void Update_TypeText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj60, obj, null);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
	[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
	private class MainPage_obj1_Bindings : IComponentConnector, IMainPage_Bindings
	{
		private delegate void InvokeFunctionDelegate(int phase);

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class MainPage_obj1_BindingsTracking
		{
			private WeakReference<MainPage_obj1_Bindings> weakRefToBindingObj;

			private MainViewModel cache_ViewModel;

			private ObservableCollection<PresetModel> cache_ViewModel_PinnedPresets;

			private ObservableCollection<InjectionModuleInfo> cache_ViewModel_AvailableInjectionModules;

			private ObservableCollection<BackgroundUrlInfo> cache_ViewModel_AvailableBackgrounds;

			public MainPage_obj1_BindingsTracking(MainPage_obj1_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<MainPage_obj1_Bindings>(obj);
			}

			public MainPage_obj1_Bindings TryGetBindingObject()
			{
				MainPage_obj1_Bindings target = null;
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
				UpdateChildListeners_ViewModel_PinnedPresets(null);
				UpdateChildListeners_ViewModel_AvailableInjectionModules(null);
				UpdateChildListeners_ViewModel_AvailableBackgrounds(null);
			}

			public void PropertyChanged_ViewModel(object sender, PropertyChangedEventArgs e)
			{
				MainPage_obj1_Bindings mainPage_obj1_Bindings = TryGetBindingObject();
				if (mainPage_obj1_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				MainViewModel mainViewModel = sender as MainViewModel;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (mainViewModel != null)
					{
						mainPage_obj1_Bindings.Update_ViewModel_ShowPredownloadButton(mainViewModel.ShowPredownloadButton, 1073741824);
						mainPage_obj1_Bindings.Update_ViewModel_IsLaunchButtonEnabled(mainViewModel.IsLaunchButtonEnabled, 1073741824);
						mainPage_obj1_Bindings.Update_ViewModel_LaunchButtonOverlayBrush(mainViewModel.LaunchButtonOverlayBrush, 1073741824);
						mainPage_obj1_Bindings.Update_ViewModel_IsGameLaunching(mainViewModel.IsGameLaunching, 1073741824);
						mainPage_obj1_Bindings.Update_ViewModel_LaunchButtonIconSize(mainViewModel.LaunchButtonIconSize, 1073741824);
						mainPage_obj1_Bindings.Update_ViewModel_LaunchButtonTextBrush(mainViewModel.LaunchButtonTextBrush, 1073741824);
						mainPage_obj1_Bindings.Update_ViewModel_LaunchButtonIcon(mainViewModel.LaunchButtonIcon, 1073741824);
						mainPage_obj1_Bindings.Update_ViewModel_LaunchButtonText(mainViewModel.LaunchButtonText, 1073741824);
						mainPage_obj1_Bindings.Update_ViewModel_WidgetCardVisibility(mainViewModel.WidgetCardVisibility, 1073741824);
						mainPage_obj1_Bindings.Update_ViewModel_PresetCardVisibility(mainViewModel.PresetCardVisibility, 1073741824);
						mainPage_obj1_Bindings.Update_ViewModel_PinnedPresets(mainViewModel.PinnedPresets, 1073741824);
						mainPage_obj1_Bindings.Update_ViewModel_IsPinnedPresetsEmpty(mainViewModel.IsPinnedPresetsEmpty, 1073741824);
						mainPage_obj1_Bindings.Update_ViewModel_WidgetGachaVisibility(mainViewModel.WidgetGachaVisibility, 1073741824);
						mainPage_obj1_Bindings.Update_ViewModel_WidgetAchievementVisibility(mainViewModel.WidgetAchievementVisibility, 1073741824);
						mainPage_obj1_Bindings.Update_ViewModel_WidgetInventoryVisibility(mainViewModel.WidgetInventoryVisibility, 1073741824);
						mainPage_obj1_Bindings.Update_ViewModel_WidgetPlayerRoleVisibility(mainViewModel.WidgetPlayerRoleVisibility, 1073741824);
						mainPage_obj1_Bindings.Update_ViewModel_WidgetDailyNoteWindowVisibility(mainViewModel.WidgetDailyNoteWindowVisibility, 1073741824);
						mainPage_obj1_Bindings.Update_ViewModel_WidgetVideoVisibility(mainViewModel.WidgetVideoVisibility, 1073741824);
						mainPage_obj1_Bindings.Update_ViewModel_WidgetBBSVisibility(mainViewModel.WidgetBBSVisibility, 1073741824);
						mainPage_obj1_Bindings.Update_ViewModel_IsBackgroundToggleEnabled(mainViewModel.IsBackgroundToggleEnabled, 1073741824);
						mainPage_obj1_Bindings.Update_ViewModel_AvailableInjectionModules(mainViewModel.AvailableInjectionModules, 1073741824);
						mainPage_obj1_Bindings.Update_ViewModel_AvailableBackgrounds(mainViewModel.AvailableBackgrounds, 1073741824);
						mainPage_obj1_Bindings.Update_ViewModel_GameNewsCardVisibility(mainViewModel.GameNewsCardVisibility, 1073741824);
						mainPage_obj1_Bindings.Update_ViewModel_CheckinCardVisibility(mainViewModel.CheckinCardVisibility, 1073741824);
						mainPage_obj1_Bindings.Update_ViewModel_DailyNoteCardVisibility(mainViewModel.DailyNoteCardVisibility, 1073741824);
						mainPage_obj1_Bindings.Update_ViewModel_DailyNoteStatus(mainViewModel.DailyNoteStatus, 1073741824);
						mainPage_obj1_Bindings.Update_ViewModel_ShowResin(mainViewModel.ShowResin, 1073741824);
						mainPage_obj1_Bindings.Update_ViewModel_ShowDailyTasks(mainViewModel.ShowDailyTasks, 1073741824);
						mainPage_obj1_Bindings.Update_ViewModel_ShowHomeCoin(mainViewModel.ShowHomeCoin, 1073741824);
						mainPage_obj1_Bindings.Update_ViewModel_ShowExpeditions(mainViewModel.ShowExpeditions, 1073741824);
						mainPage_obj1_Bindings.Update_ViewModel_ShowTransformer(mainViewModel.ShowTransformer, 1073741824);
						mainPage_obj1_Bindings.Update_ViewModel_TransformerRecoveryTime(mainViewModel.TransformerRecoveryTime, 1073741824);
						mainPage_obj1_Bindings.Update_ViewModel_CurrentExpeditionNum(mainViewModel.CurrentExpeditionNum, 1073741824);
						mainPage_obj1_Bindings.Update_ViewModel_MaxExpeditionNum(mainViewModel.MaxExpeditionNum, 1073741824);
						mainPage_obj1_Bindings.Update_ViewModel_CurrentHomeCoin(mainViewModel.CurrentHomeCoin, 1073741824);
						mainPage_obj1_Bindings.Update_ViewModel_MaxHomeCoin(mainViewModel.MaxHomeCoin, 1073741824);
						mainPage_obj1_Bindings.Update_ViewModel_FinishedTaskNum(mainViewModel.FinishedTaskNum, 1073741824);
						mainPage_obj1_Bindings.Update_ViewModel_TotalTaskNum(mainViewModel.TotalTaskNum, 1073741824);
						mainPage_obj1_Bindings.Update_ViewModel_CurrentResin(mainViewModel.CurrentResin, 1073741824);
						mainPage_obj1_Bindings.Update_ViewModel_MaxResin(mainViewModel.MaxResin, 1073741824);
						mainPage_obj1_Bindings.Update_ViewModel_InfoListVisibility(mainViewModel.InfoListVisibility, 1073741824);
						mainPage_obj1_Bindings.Update_ViewModel_InfoEmptyVisibility(mainViewModel.InfoEmptyVisibility, 1073741824);
						mainPage_obj1_Bindings.Update_ViewModel_AnnouncementListVisibility(mainViewModel.AnnouncementListVisibility, 1073741824);
						mainPage_obj1_Bindings.Update_ViewModel_AnnouncementEmptyVisibility(mainViewModel.AnnouncementEmptyVisibility, 1073741824);
						mainPage_obj1_Bindings.Update_ViewModel_ActivityListVisibility(mainViewModel.ActivityListVisibility, 1073741824);
						mainPage_obj1_Bindings.Update_ViewModel_ActivityEmptyVisibility(mainViewModel.ActivityEmptyVisibility, 1073741824);
						mainPage_obj1_Bindings.Update_ViewModel_InfoExpandIcon(mainViewModel.InfoExpandIcon, 1073741824);
					}
				}
				else
				{
					switch (propertyName)
					{
					case "ShowPredownloadButton":
						if (mainViewModel != null)
						{
							mainPage_obj1_Bindings.Update_ViewModel_ShowPredownloadButton(mainViewModel.ShowPredownloadButton, 1073741824);
						}
						break;
					case "IsLaunchButtonEnabled":
						if (mainViewModel != null)
						{
							mainPage_obj1_Bindings.Update_ViewModel_IsLaunchButtonEnabled(mainViewModel.IsLaunchButtonEnabled, 1073741824);
						}
						break;
					case "LaunchButtonOverlayBrush":
						if (mainViewModel != null)
						{
							mainPage_obj1_Bindings.Update_ViewModel_LaunchButtonOverlayBrush(mainViewModel.LaunchButtonOverlayBrush, 1073741824);
						}
						break;
					case "IsGameLaunching":
						if (mainViewModel != null)
						{
							mainPage_obj1_Bindings.Update_ViewModel_IsGameLaunching(mainViewModel.IsGameLaunching, 1073741824);
						}
						break;
					case "LaunchButtonIconSize":
						if (mainViewModel != null)
						{
							mainPage_obj1_Bindings.Update_ViewModel_LaunchButtonIconSize(mainViewModel.LaunchButtonIconSize, 1073741824);
						}
						break;
					case "LaunchButtonTextBrush":
						if (mainViewModel != null)
						{
							mainPage_obj1_Bindings.Update_ViewModel_LaunchButtonTextBrush(mainViewModel.LaunchButtonTextBrush, 1073741824);
						}
						break;
					case "LaunchButtonIcon":
						if (mainViewModel != null)
						{
							mainPage_obj1_Bindings.Update_ViewModel_LaunchButtonIcon(mainViewModel.LaunchButtonIcon, 1073741824);
						}
						break;
					case "LaunchButtonText":
						if (mainViewModel != null)
						{
							mainPage_obj1_Bindings.Update_ViewModel_LaunchButtonText(mainViewModel.LaunchButtonText, 1073741824);
						}
						break;
					case "WidgetCardVisibility":
						if (mainViewModel != null)
						{
							mainPage_obj1_Bindings.Update_ViewModel_WidgetCardVisibility(mainViewModel.WidgetCardVisibility, 1073741824);
						}
						break;
					case "PresetCardVisibility":
						if (mainViewModel != null)
						{
							mainPage_obj1_Bindings.Update_ViewModel_PresetCardVisibility(mainViewModel.PresetCardVisibility, 1073741824);
						}
						break;
					case "PinnedPresets":
						if (mainViewModel != null)
						{
							mainPage_obj1_Bindings.Update_ViewModel_PinnedPresets(mainViewModel.PinnedPresets, 1073741824);
						}
						break;
					case "IsPinnedPresetsEmpty":
						if (mainViewModel != null)
						{
							mainPage_obj1_Bindings.Update_ViewModel_IsPinnedPresetsEmpty(mainViewModel.IsPinnedPresetsEmpty, 1073741824);
						}
						break;
					case "WidgetGachaVisibility":
						if (mainViewModel != null)
						{
							mainPage_obj1_Bindings.Update_ViewModel_WidgetGachaVisibility(mainViewModel.WidgetGachaVisibility, 1073741824);
						}
						break;
					case "WidgetAchievementVisibility":
						if (mainViewModel != null)
						{
							mainPage_obj1_Bindings.Update_ViewModel_WidgetAchievementVisibility(mainViewModel.WidgetAchievementVisibility, 1073741824);
						}
						break;
					case "WidgetInventoryVisibility":
						if (mainViewModel != null)
						{
							mainPage_obj1_Bindings.Update_ViewModel_WidgetInventoryVisibility(mainViewModel.WidgetInventoryVisibility, 1073741824);
						}
						break;
					case "WidgetPlayerRoleVisibility":
						if (mainViewModel != null)
						{
							mainPage_obj1_Bindings.Update_ViewModel_WidgetPlayerRoleVisibility(mainViewModel.WidgetPlayerRoleVisibility, 1073741824);
						}
						break;
					case "WidgetDailyNoteWindowVisibility":
						if (mainViewModel != null)
						{
							mainPage_obj1_Bindings.Update_ViewModel_WidgetDailyNoteWindowVisibility(mainViewModel.WidgetDailyNoteWindowVisibility, 1073741824);
						}
						break;
					case "WidgetVideoVisibility":
						if (mainViewModel != null)
						{
							mainPage_obj1_Bindings.Update_ViewModel_WidgetVideoVisibility(mainViewModel.WidgetVideoVisibility, 1073741824);
						}
						break;
					case "WidgetBBSVisibility":
						if (mainViewModel != null)
						{
							mainPage_obj1_Bindings.Update_ViewModel_WidgetBBSVisibility(mainViewModel.WidgetBBSVisibility, 1073741824);
						}
						break;
					case "IsBackgroundToggleEnabled":
						if (mainViewModel != null)
						{
							mainPage_obj1_Bindings.Update_ViewModel_IsBackgroundToggleEnabled(mainViewModel.IsBackgroundToggleEnabled, 1073741824);
						}
						break;
					case "AvailableInjectionModules":
						if (mainViewModel != null)
						{
							mainPage_obj1_Bindings.Update_ViewModel_AvailableInjectionModules(mainViewModel.AvailableInjectionModules, 1073741824);
						}
						break;
					case "AvailableBackgrounds":
						if (mainViewModel != null)
						{
							mainPage_obj1_Bindings.Update_ViewModel_AvailableBackgrounds(mainViewModel.AvailableBackgrounds, 1073741824);
						}
						break;
					case "GameNewsCardVisibility":
						if (mainViewModel != null)
						{
							mainPage_obj1_Bindings.Update_ViewModel_GameNewsCardVisibility(mainViewModel.GameNewsCardVisibility, 1073741824);
						}
						break;
					case "CheckinCardVisibility":
						if (mainViewModel != null)
						{
							mainPage_obj1_Bindings.Update_ViewModel_CheckinCardVisibility(mainViewModel.CheckinCardVisibility, 1073741824);
						}
						break;
					case "DailyNoteCardVisibility":
						if (mainViewModel != null)
						{
							mainPage_obj1_Bindings.Update_ViewModel_DailyNoteCardVisibility(mainViewModel.DailyNoteCardVisibility, 1073741824);
						}
						break;
					case "DailyNoteStatus":
						if (mainViewModel != null)
						{
							mainPage_obj1_Bindings.Update_ViewModel_DailyNoteStatus(mainViewModel.DailyNoteStatus, 1073741824);
						}
						break;
					case "ShowResin":
						if (mainViewModel != null)
						{
							mainPage_obj1_Bindings.Update_ViewModel_ShowResin(mainViewModel.ShowResin, 1073741824);
						}
						break;
					case "ShowDailyTasks":
						if (mainViewModel != null)
						{
							mainPage_obj1_Bindings.Update_ViewModel_ShowDailyTasks(mainViewModel.ShowDailyTasks, 1073741824);
						}
						break;
					case "ShowHomeCoin":
						if (mainViewModel != null)
						{
							mainPage_obj1_Bindings.Update_ViewModel_ShowHomeCoin(mainViewModel.ShowHomeCoin, 1073741824);
						}
						break;
					case "ShowExpeditions":
						if (mainViewModel != null)
						{
							mainPage_obj1_Bindings.Update_ViewModel_ShowExpeditions(mainViewModel.ShowExpeditions, 1073741824);
						}
						break;
					case "ShowTransformer":
						if (mainViewModel != null)
						{
							mainPage_obj1_Bindings.Update_ViewModel_ShowTransformer(mainViewModel.ShowTransformer, 1073741824);
						}
						break;
					case "TransformerRecoveryTime":
						if (mainViewModel != null)
						{
							mainPage_obj1_Bindings.Update_ViewModel_TransformerRecoveryTime(mainViewModel.TransformerRecoveryTime, 1073741824);
						}
						break;
					case "CurrentExpeditionNum":
						if (mainViewModel != null)
						{
							mainPage_obj1_Bindings.Update_ViewModel_CurrentExpeditionNum(mainViewModel.CurrentExpeditionNum, 1073741824);
						}
						break;
					case "MaxExpeditionNum":
						if (mainViewModel != null)
						{
							mainPage_obj1_Bindings.Update_ViewModel_MaxExpeditionNum(mainViewModel.MaxExpeditionNum, 1073741824);
						}
						break;
					case "CurrentHomeCoin":
						if (mainViewModel != null)
						{
							mainPage_obj1_Bindings.Update_ViewModel_CurrentHomeCoin(mainViewModel.CurrentHomeCoin, 1073741824);
						}
						break;
					case "MaxHomeCoin":
						if (mainViewModel != null)
						{
							mainPage_obj1_Bindings.Update_ViewModel_MaxHomeCoin(mainViewModel.MaxHomeCoin, 1073741824);
						}
						break;
					case "FinishedTaskNum":
						if (mainViewModel != null)
						{
							mainPage_obj1_Bindings.Update_ViewModel_FinishedTaskNum(mainViewModel.FinishedTaskNum, 1073741824);
						}
						break;
					case "TotalTaskNum":
						if (mainViewModel != null)
						{
							mainPage_obj1_Bindings.Update_ViewModel_TotalTaskNum(mainViewModel.TotalTaskNum, 1073741824);
						}
						break;
					case "CurrentResin":
						if (mainViewModel != null)
						{
							mainPage_obj1_Bindings.Update_ViewModel_CurrentResin(mainViewModel.CurrentResin, 1073741824);
						}
						break;
					case "MaxResin":
						if (mainViewModel != null)
						{
							mainPage_obj1_Bindings.Update_ViewModel_MaxResin(mainViewModel.MaxResin, 1073741824);
						}
						break;
					case "InfoListVisibility":
						if (mainViewModel != null)
						{
							mainPage_obj1_Bindings.Update_ViewModel_InfoListVisibility(mainViewModel.InfoListVisibility, 1073741824);
						}
						break;
					case "InfoEmptyVisibility":
						if (mainViewModel != null)
						{
							mainPage_obj1_Bindings.Update_ViewModel_InfoEmptyVisibility(mainViewModel.InfoEmptyVisibility, 1073741824);
						}
						break;
					case "AnnouncementListVisibility":
						if (mainViewModel != null)
						{
							mainPage_obj1_Bindings.Update_ViewModel_AnnouncementListVisibility(mainViewModel.AnnouncementListVisibility, 1073741824);
						}
						break;
					case "AnnouncementEmptyVisibility":
						if (mainViewModel != null)
						{
							mainPage_obj1_Bindings.Update_ViewModel_AnnouncementEmptyVisibility(mainViewModel.AnnouncementEmptyVisibility, 1073741824);
						}
						break;
					case "ActivityListVisibility":
						if (mainViewModel != null)
						{
							mainPage_obj1_Bindings.Update_ViewModel_ActivityListVisibility(mainViewModel.ActivityListVisibility, 1073741824);
						}
						break;
					case "ActivityEmptyVisibility":
						if (mainViewModel != null)
						{
							mainPage_obj1_Bindings.Update_ViewModel_ActivityEmptyVisibility(mainViewModel.ActivityEmptyVisibility, 1073741824);
						}
						break;
					case "InfoExpandIcon":
						if (mainViewModel != null)
						{
							mainPage_obj1_Bindings.Update_ViewModel_InfoExpandIcon(mainViewModel.InfoExpandIcon, 1073741824);
						}
						break;
					}
				}
				mainPage_obj1_Bindings.CompleteUpdate(1073741824);
			}

			public void UpdateChildListeners_ViewModel(MainViewModel obj)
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

			public void PropertyChanged_ViewModel_PinnedPresets(object sender, PropertyChangedEventArgs e)
			{
				MainPage_obj1_Bindings mainPage_obj1_Bindings = TryGetBindingObject();
				if (mainPage_obj1_Bindings != null)
				{
					string.IsNullOrEmpty(e.PropertyName);
					mainPage_obj1_Bindings.CompleteUpdate(1073741824);
				}
			}

			public void CollectionChanged_ViewModel_PinnedPresets(object sender, NotifyCollectionChangedEventArgs e)
			{
				TryGetBindingObject()?.CompleteUpdate(1073741824);
			}

			public void UpdateChildListeners_ViewModel_PinnedPresets(ObservableCollection<PresetModel> obj)
			{
				if (obj != cache_ViewModel_PinnedPresets)
				{
					if (cache_ViewModel_PinnedPresets != null)
					{
						((INotifyPropertyChanged)cache_ViewModel_PinnedPresets).PropertyChanged -= PropertyChanged_ViewModel_PinnedPresets;
						((INotifyCollectionChanged)cache_ViewModel_PinnedPresets).CollectionChanged -= CollectionChanged_ViewModel_PinnedPresets;
						cache_ViewModel_PinnedPresets = null;
					}
					if (obj != null)
					{
						cache_ViewModel_PinnedPresets = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel_PinnedPresets;
						((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ViewModel_PinnedPresets;
					}
				}
			}

			public void PropertyChanged_ViewModel_AvailableInjectionModules(object sender, PropertyChangedEventArgs e)
			{
				MainPage_obj1_Bindings mainPage_obj1_Bindings = TryGetBindingObject();
				if (mainPage_obj1_Bindings != null)
				{
					string.IsNullOrEmpty(e.PropertyName);
					mainPage_obj1_Bindings.CompleteUpdate(1073741824);
				}
			}

			public void CollectionChanged_ViewModel_AvailableInjectionModules(object sender, NotifyCollectionChangedEventArgs e)
			{
				TryGetBindingObject()?.CompleteUpdate(1073741824);
			}

			public void UpdateChildListeners_ViewModel_AvailableInjectionModules(ObservableCollection<InjectionModuleInfo> obj)
			{
				if (obj != cache_ViewModel_AvailableInjectionModules)
				{
					if (cache_ViewModel_AvailableInjectionModules != null)
					{
						((INotifyPropertyChanged)cache_ViewModel_AvailableInjectionModules).PropertyChanged -= PropertyChanged_ViewModel_AvailableInjectionModules;
						((INotifyCollectionChanged)cache_ViewModel_AvailableInjectionModules).CollectionChanged -= CollectionChanged_ViewModel_AvailableInjectionModules;
						cache_ViewModel_AvailableInjectionModules = null;
					}
					if (obj != null)
					{
						cache_ViewModel_AvailableInjectionModules = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel_AvailableInjectionModules;
						((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ViewModel_AvailableInjectionModules;
					}
				}
			}

			public void PropertyChanged_ViewModel_AvailableBackgrounds(object sender, PropertyChangedEventArgs e)
			{
				MainPage_obj1_Bindings mainPage_obj1_Bindings = TryGetBindingObject();
				if (mainPage_obj1_Bindings != null)
				{
					string.IsNullOrEmpty(e.PropertyName);
					mainPage_obj1_Bindings.CompleteUpdate(1073741824);
				}
			}

			public void CollectionChanged_ViewModel_AvailableBackgrounds(object sender, NotifyCollectionChangedEventArgs e)
			{
				TryGetBindingObject()?.CompleteUpdate(1073741824);
			}

			public void UpdateChildListeners_ViewModel_AvailableBackgrounds(ObservableCollection<BackgroundUrlInfo> obj)
			{
				if (obj != cache_ViewModel_AvailableBackgrounds)
				{
					if (cache_ViewModel_AvailableBackgrounds != null)
					{
						((INotifyPropertyChanged)cache_ViewModel_AvailableBackgrounds).PropertyChanged -= PropertyChanged_ViewModel_AvailableBackgrounds;
						((INotifyCollectionChanged)cache_ViewModel_AvailableBackgrounds).CollectionChanged -= CollectionChanged_ViewModel_AvailableBackgrounds;
						cache_ViewModel_AvailableBackgrounds = null;
					}
					if (obj != null)
					{
						cache_ViewModel_AvailableBackgrounds = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel_AvailableBackgrounds;
						((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ViewModel_AvailableBackgrounds;
					}
				}
			}
		}

		private MainPage dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private ResourceDictionary localResources;

		private WeakReference<FrameworkElement> converterLookupRoot;

		private Button obj8;

		private Button obj9;

		private Border obj13;

		private ProgressRing obj14;

		private FontIcon obj15;

		private TextBlock obj16;

		private Border obj17;

		private Border obj18;

		private ItemsControl obj19;

		private TextBlock obj20;

		private Button obj26;

		private Button obj27;

		private Button obj28;

		private Button obj29;

		private Button obj30;

		private Button obj31;

		private Button obj32;

		private Button obj33;

		private Image obj38;

		private Image obj39;

		private Image obj40;

		private Image obj41;

		private Image obj42;

		private Image obj43;

		private Image obj44;

		private Button obj45;

		private Button obj46;

		private ListView obj48;

		private GridView obj55;

		private FontIcon obj61;

		private Grid obj62;

		private Grid obj63;

		private Grid obj64;

		private TextBlock obj66;

		private Grid obj68;

		private Grid obj69;

		private Grid obj70;

		private Grid obj71;

		private Grid obj72;

		private Image obj73;

		private TextBlock obj74;

		private Image obj75;

		private Run obj76;

		private Run obj77;

		private Image obj78;

		private Run obj79;

		private Run obj80;

		private Image obj81;

		private Run obj82;

		private Run obj83;

		private Image obj84;

		private Run obj85;

		private Run obj86;

		private ListView obj118;

		private StackPanel obj119;

		private ListView obj121;

		private StackPanel obj122;

		private ListView obj124;

		private StackPanel obj125;

		private FontIcon obj132;

		private MainPage_obj1_BindingsTracking bindingsTracking;

		private Dictionary<string, InvokeFunctionDelegate> PendingFunctionBindings = new Dictionary<string, InvokeFunctionDelegate>();

		public MainPage_obj1_Bindings()
		{
			bindingsTracking = new MainPage_obj1_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 8:
				obj8 = target.As<Button>();
				break;
			case 9:
				obj9 = target.As<Button>();
				break;
			case 13:
				obj13 = target.As<Border>();
				break;
			case 14:
				obj14 = target.As<ProgressRing>();
				break;
			case 15:
				obj15 = target.As<FontIcon>();
				break;
			case 16:
				obj16 = target.As<TextBlock>();
				break;
			case 17:
				obj17 = target.As<Border>();
				break;
			case 18:
				obj18 = target.As<Border>();
				break;
			case 19:
				obj19 = target.As<ItemsControl>();
				break;
			case 20:
				obj20 = target.As<TextBlock>();
				break;
			case 26:
				obj26 = target.As<Button>();
				break;
			case 27:
				obj27 = target.As<Button>();
				break;
			case 28:
				obj28 = target.As<Button>();
				break;
			case 29:
				obj29 = target.As<Button>();
				break;
			case 30:
				obj30 = target.As<Button>();
				break;
			case 31:
				obj31 = target.As<Button>();
				break;
			case 32:
				obj32 = target.As<Button>();
				break;
			case 33:
				obj33 = target.As<Button>();
				break;
			case 38:
				obj38 = target.As<Image>();
				break;
			case 39:
				obj39 = target.As<Image>();
				break;
			case 40:
				obj40 = target.As<Image>();
				break;
			case 41:
				obj41 = target.As<Image>();
				break;
			case 42:
				obj42 = target.As<Image>();
				break;
			case 43:
				obj43 = target.As<Image>();
				break;
			case 44:
				obj44 = target.As<Image>();
				break;
			case 45:
				obj45 = target.As<Button>();
				break;
			case 46:
				obj46 = target.As<Button>();
				break;
			case 48:
				obj48 = target.As<ListView>();
				break;
			case 55:
				obj55 = target.As<GridView>();
				break;
			case 61:
				obj61 = target.As<FontIcon>();
				break;
			case 62:
				obj62 = target.As<Grid>();
				break;
			case 63:
				obj63 = target.As<Grid>();
				break;
			case 64:
				obj64 = target.As<Grid>();
				break;
			case 66:
				obj66 = target.As<TextBlock>();
				break;
			case 68:
				obj68 = target.As<Grid>();
				break;
			case 69:
				obj69 = target.As<Grid>();
				break;
			case 70:
				obj70 = target.As<Grid>();
				break;
			case 71:
				obj71 = target.As<Grid>();
				break;
			case 72:
				obj72 = target.As<Grid>();
				break;
			case 73:
				obj73 = target.As<Image>();
				break;
			case 74:
				obj74 = target.As<TextBlock>();
				break;
			case 75:
				obj75 = target.As<Image>();
				break;
			case 76:
				obj76 = target.As<Run>();
				break;
			case 77:
				obj77 = target.As<Run>();
				break;
			case 78:
				obj78 = target.As<Image>();
				break;
			case 79:
				obj79 = target.As<Run>();
				break;
			case 80:
				obj80 = target.As<Run>();
				break;
			case 81:
				obj81 = target.As<Image>();
				break;
			case 82:
				obj82 = target.As<Run>();
				break;
			case 83:
				obj83 = target.As<Run>();
				break;
			case 84:
				obj84 = target.As<Image>();
				break;
			case 85:
				obj85 = target.As<Run>();
				break;
			case 86:
				obj86 = target.As<Run>();
				break;
			case 118:
				obj118 = target.As<ListView>();
				break;
			case 119:
				obj119 = target.As<StackPanel>();
				break;
			case 121:
				obj121 = target.As<ListView>();
				break;
			case 122:
				obj122 = target.As<StackPanel>();
				break;
			case 124:
				obj124 = target.As<ListView>();
				break;
			case 125:
				obj125 = target.As<StackPanel>();
				break;
			case 132:
				obj132 = target.As<FontIcon>();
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
				dataRoot = newDataRoot.As<MainPage>();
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

		public void SetConverterLookupRoot(FrameworkElement rootElement)
		{
			converterLookupRoot = new WeakReference<FrameworkElement>(rootElement);
		}

		public IValueConverter LookupConverter(string key)
		{
			if (localResources == null)
			{
				converterLookupRoot.TryGetTarget(out var target);
				localResources = target.Resources;
				converterLookupRoot = null;
			}
			return (IValueConverter)(localResources.ContainsKey(key) ? localResources[key] : Application.Current.Resources[key]);
		}

		private bool TryGet_FufuLauncher_Constants_ApiEndpoints_WidgetIconBbsUrl(out string val)
		{
			val = "https://act-upload.mihoyo.com/ys-obc/2025/01/21/73740358/aae53df95bd8d8f437729545e3a287ab_8614980669390833989.png";
			return true;
		}

		private bool TryGet_FufuLauncher_Constants_ApiEndpoints_WidgetIconVideoUrl(out string val)
		{
			val = "https://act-upload.mihoyo.com/ys-obc/2025/01/21/73740358/6ba109a0c67067ce3f16c18147c91f03_2613518829063232490.png";
			return true;
		}

		private bool TryGet_FufuLauncher_Constants_ApiEndpoints_WidgetIconDailyNoteUrl(out string val)
		{
			val = "https://act-upload.mihoyo.com/ys-obc/2025/01/21/73740358/35990ccaac57819dbaf39a47db133a59_6427418972247587857.png";
			return true;
		}

		private bool TryGet_FufuLauncher_Constants_ApiEndpoints_WidgetIconPlayerRoleUrl(out string val)
		{
			val = "https://act-upload.mihoyo.com/ys-obc/2025/01/21/73740358/816696c690ea7d95d8c13e67f794c807_6317738625095616930.png";
			return true;
		}

		private bool TryGet_FufuLauncher_Constants_ApiEndpoints_WidgetIconInventoryUrl(out string val)
		{
			val = "https://act-upload.mihoyo.com/ys-obc/2025/01/21/73740358/746e735b9968d0a7496393809653bf9b_3827123919585554136.png";
			return true;
		}

		private bool TryGet_FufuLauncher_Constants_ApiEndpoints_WidgetIconAchievementUrl(out string val)
		{
			val = "https://act-upload.mihoyo.com/ys-obc/2025/01/21/73740358/b097c597c8e957e5c29ebba956be7b77_3600296528699504897.png";
			return true;
		}

		private bool TryGet_FufuLauncher_Constants_ApiEndpoints_WidgetIconGachaUrl(out string val)
		{
			val = "https://act-upload.mihoyo.com/ys-obc/2025/01/21/73740358/4e65638b8b81ca7556f0fd42612d0be2_6482084243159257686.png";
			return true;
		}

		private bool TryGet_ViewModel_IsBackgroundToggleEnabled(out bool val)
		{
			if (TryGet_ViewModel(out var val2) && val2 != null)
			{
				val = val2.IsBackgroundToggleEnabled;
				return true;
			}
			val = false;
			return false;
		}

		private bool TryGet_ViewModel(out MainViewModel val)
		{
			if (TryGet_(out var val2) && val2 != null)
			{
				val = val2.ViewModel;
				return true;
			}
			val = null;
			return false;
		}

		private bool TryGet_(out MainPage val)
		{
			val = dataRoot;
			return true;
		}

		private bool TryGet_FufuLauncher_Constants_ApiEndpoints_DailyNoteTransformerLogoUrl(out string val)
		{
			val = "https://webstatic.mihoyo.com/app/community-game-records/images/logo-5.5feb0161.png";
			return true;
		}

		private bool TryGet_FufuLauncher_Constants_ApiEndpoints_DailyNoteExpeditionsLogoUrl(out string val)
		{
			val = "https://webstatic.mihoyo.com/app/community-game-records/images/logo-4.835b640a.png";
			return true;
		}

		private bool TryGet_FufuLauncher_Constants_ApiEndpoints_DailyNoteHomeCoinLogoUrl(out string val)
		{
			val = "https://webstatic.mihoyo.com/app/community-game-records/images/logo-2.e5225a21.png";
			return true;
		}

		private bool TryGet_FufuLauncher_Constants_ApiEndpoints_DailyNoteDailyTasksLogoUrl(out string val)
		{
			val = "https://webstatic.mihoyo.com/app/community-game-records/images/logo-3.786c15d1.png";
			return true;
		}

		private bool TryGet_FufuLauncher_Constants_ApiEndpoints_DailyNoteResinLogoUrl(out string val)
		{
			val = "https://webstatic.mihoyo.com/app/community-game-records/images/logo-1.cd77560a.png";
			return true;
		}

		private void Invoke_FufuLauncher_Helpers_EndpointImage_M_Create_4127217215(int phase)
		{
			if (TryGet_FufuLauncher_Constants_ApiEndpoints_WidgetIconBbsUrl(out var val))
			{
				ImageSource value = EndpointImage.Create(val);
				if ((phase & -2147483647) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Image_Source(obj38, value, null);
				}
			}
		}

		private void Invoke_FufuLauncher_Helpers_EndpointImage_M_Create_1211058969(int phase)
		{
			if (TryGet_FufuLauncher_Constants_ApiEndpoints_WidgetIconVideoUrl(out var val))
			{
				ImageSource value = EndpointImage.Create(val);
				if ((phase & -2147483647) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Image_Source(obj39, value, null);
				}
			}
		}

		private void Invoke_FufuLauncher_Helpers_EndpointImage_M_Create_2804313513(int phase)
		{
			if (TryGet_FufuLauncher_Constants_ApiEndpoints_WidgetIconDailyNoteUrl(out var val))
			{
				ImageSource value = EndpointImage.Create(val);
				if ((phase & -2147483647) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Image_Source(obj40, value, null);
				}
			}
		}

		private void Invoke_FufuLauncher_Helpers_EndpointImage_M_Create_748325243(int phase)
		{
			if (TryGet_FufuLauncher_Constants_ApiEndpoints_WidgetIconPlayerRoleUrl(out var val))
			{
				ImageSource value = EndpointImage.Create(val);
				if ((phase & -2147483647) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Image_Source(obj41, value, null);
				}
			}
		}

		private void Invoke_FufuLauncher_Helpers_EndpointImage_M_Create_4248223876(int phase)
		{
			if (TryGet_FufuLauncher_Constants_ApiEndpoints_WidgetIconInventoryUrl(out var val))
			{
				ImageSource value = EndpointImage.Create(val);
				if ((phase & -2147483647) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Image_Source(obj42, value, null);
				}
			}
		}

		private void Invoke_FufuLauncher_Helpers_EndpointImage_M_Create_4032928255(int phase)
		{
			if (TryGet_FufuLauncher_Constants_ApiEndpoints_WidgetIconAchievementUrl(out var val))
			{
				ImageSource value = EndpointImage.Create(val);
				if ((phase & -2147483647) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Image_Source(obj43, value, null);
				}
			}
		}

		private void Invoke_FufuLauncher_Helpers_EndpointImage_M_Create_2557529146(int phase)
		{
			if (TryGet_FufuLauncher_Constants_ApiEndpoints_WidgetIconGachaUrl(out var val))
			{
				ImageSource value = EndpointImage.Create(val);
				if ((phase & -2147483647) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Image_Source(obj44, value, null);
				}
			}
		}

		private void Invoke_M_GetIconOpacity_2893032222(int phase)
		{
			if (TryGet_ViewModel_IsBackgroundToggleEnabled(out var val))
			{
				double iconOpacity = dataRoot.GetIconOpacity(val);
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Opacity(obj61, iconOpacity);
				}
			}
		}

		private void Invoke_FufuLauncher_Helpers_EndpointImage_M_Create_4135367248(int phase)
		{
			if (TryGet_FufuLauncher_Constants_ApiEndpoints_DailyNoteTransformerLogoUrl(out var val))
			{
				ImageSource value = EndpointImage.Create(val);
				if ((phase & -2147483647) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Image_Source(obj73, value, null);
				}
			}
		}

		private void Invoke_FufuLauncher_Helpers_EndpointImage_M_Create_1316408571(int phase)
		{
			if (TryGet_FufuLauncher_Constants_ApiEndpoints_DailyNoteExpeditionsLogoUrl(out var val))
			{
				ImageSource value = EndpointImage.Create(val);
				if ((phase & -2147483647) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Image_Source(obj75, value, null);
				}
			}
		}

		private void Invoke_FufuLauncher_Helpers_EndpointImage_M_Create_4196547945(int phase)
		{
			if (TryGet_FufuLauncher_Constants_ApiEndpoints_DailyNoteHomeCoinLogoUrl(out var val))
			{
				ImageSource value = EndpointImage.Create(val);
				if ((phase & -2147483647) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Image_Source(obj78, value, null);
				}
			}
		}

		private void Invoke_FufuLauncher_Helpers_EndpointImage_M_Create_4151619564(int phase)
		{
			if (TryGet_FufuLauncher_Constants_ApiEndpoints_DailyNoteDailyTasksLogoUrl(out var val))
			{
				ImageSource value = EndpointImage.Create(val);
				if ((phase & -2147483647) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Image_Source(obj81, value, null);
				}
			}
		}

		private void Invoke_FufuLauncher_Helpers_EndpointImage_M_Create_845776898(int phase)
		{
			if (TryGet_FufuLauncher_Constants_ApiEndpoints_DailyNoteResinLogoUrl(out var val))
			{
				ImageSource value = EndpointImage.Create(val);
				if ((phase & -2147483647) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Image_Source(obj84, value, null);
				}
			}
		}

		private void CompleteUpdate(int phase)
		{
			Dictionary<string, InvokeFunctionDelegate> pendingFunctionBindings = PendingFunctionBindings;
			PendingFunctionBindings = new Dictionary<string, InvokeFunctionDelegate>();
			foreach (InvokeFunctionDelegate value in pendingFunctionBindings.Values)
			{
				value(phase);
			}
		}

		private void Update_(MainPage obj, int phase)
		{
			if (obj != null && (phase & -1073741823) != 0)
			{
				Update_ViewModel(obj.ViewModel, phase);
				Update_M_GetIconOpacity_2893032222(phase);
			}
			Update_FufuLauncher_Constants_ApiEndpoints_WidgetIconBbsUrl("https://act-upload.mihoyo.com/ys-obc/2025/01/21/73740358/aae53df95bd8d8f437729545e3a287ab_8614980669390833989.png", phase);
			Update_FufuLauncher_Helpers_EndpointImage_M_Create_4127217215(phase);
			Update_FufuLauncher_Constants_ApiEndpoints_WidgetIconVideoUrl("https://act-upload.mihoyo.com/ys-obc/2025/01/21/73740358/6ba109a0c67067ce3f16c18147c91f03_2613518829063232490.png", phase);
			Update_FufuLauncher_Helpers_EndpointImage_M_Create_1211058969(phase);
			Update_FufuLauncher_Constants_ApiEndpoints_WidgetIconDailyNoteUrl("https://act-upload.mihoyo.com/ys-obc/2025/01/21/73740358/35990ccaac57819dbaf39a47db133a59_6427418972247587857.png", phase);
			Update_FufuLauncher_Helpers_EndpointImage_M_Create_2804313513(phase);
			Update_FufuLauncher_Constants_ApiEndpoints_WidgetIconPlayerRoleUrl("https://act-upload.mihoyo.com/ys-obc/2025/01/21/73740358/816696c690ea7d95d8c13e67f794c807_6317738625095616930.png", phase);
			Update_FufuLauncher_Helpers_EndpointImage_M_Create_748325243(phase);
			Update_FufuLauncher_Constants_ApiEndpoints_WidgetIconInventoryUrl("https://act-upload.mihoyo.com/ys-obc/2025/01/21/73740358/746e735b9968d0a7496393809653bf9b_3827123919585554136.png", phase);
			Update_FufuLauncher_Helpers_EndpointImage_M_Create_4248223876(phase);
			Update_FufuLauncher_Constants_ApiEndpoints_WidgetIconAchievementUrl("https://act-upload.mihoyo.com/ys-obc/2025/01/21/73740358/b097c597c8e957e5c29ebba956be7b77_3600296528699504897.png", phase);
			Update_FufuLauncher_Helpers_EndpointImage_M_Create_4032928255(phase);
			Update_FufuLauncher_Constants_ApiEndpoints_WidgetIconGachaUrl("https://act-upload.mihoyo.com/ys-obc/2025/01/21/73740358/4e65638b8b81ca7556f0fd42612d0be2_6482084243159257686.png", phase);
			Update_FufuLauncher_Helpers_EndpointImage_M_Create_2557529146(phase);
			Update_FufuLauncher_Constants_ApiEndpoints_DailyNoteTransformerLogoUrl("https://webstatic.mihoyo.com/app/community-game-records/images/logo-5.5feb0161.png", phase);
			Update_FufuLauncher_Helpers_EndpointImage_M_Create_4135367248(phase);
			Update_FufuLauncher_Constants_ApiEndpoints_DailyNoteExpeditionsLogoUrl("https://webstatic.mihoyo.com/app/community-game-records/images/logo-4.835b640a.png", phase);
			Update_FufuLauncher_Helpers_EndpointImage_M_Create_1316408571(phase);
			Update_FufuLauncher_Constants_ApiEndpoints_DailyNoteHomeCoinLogoUrl("https://webstatic.mihoyo.com/app/community-game-records/images/logo-2.e5225a21.png", phase);
			Update_FufuLauncher_Helpers_EndpointImage_M_Create_4196547945(phase);
			Update_FufuLauncher_Constants_ApiEndpoints_DailyNoteDailyTasksLogoUrl("https://webstatic.mihoyo.com/app/community-game-records/images/logo-3.786c15d1.png", phase);
			Update_FufuLauncher_Helpers_EndpointImage_M_Create_4151619564(phase);
			Update_FufuLauncher_Constants_ApiEndpoints_DailyNoteResinLogoUrl("https://webstatic.mihoyo.com/app/community-game-records/images/logo-1.cd77560a.png", phase);
			Update_FufuLauncher_Helpers_EndpointImage_M_Create_845776898(phase);
			CompleteUpdate(phase);
		}

		private void Update_ViewModel(MainViewModel obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel(obj);
			if (obj != null)
			{
				if ((phase & -2147483647) != 0)
				{
					Update_ViewModel_HomePredownloadCommand(obj.HomePredownloadCommand, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_ShowPredownloadButton(obj.ShowPredownloadButton, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_ViewModel_HomeGameCommand(obj.HomeGameCommand, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_IsLaunchButtonEnabled(obj.IsLaunchButtonEnabled, phase);
					Update_ViewModel_LaunchButtonOverlayBrush(obj.LaunchButtonOverlayBrush, phase);
					Update_ViewModel_IsGameLaunching(obj.IsGameLaunching, phase);
					Update_ViewModel_LaunchButtonIconSize(obj.LaunchButtonIconSize, phase);
					Update_ViewModel_LaunchButtonTextBrush(obj.LaunchButtonTextBrush, phase);
					Update_ViewModel_LaunchButtonIcon(obj.LaunchButtonIcon, phase);
					Update_ViewModel_LaunchButtonText(obj.LaunchButtonText, phase);
					Update_ViewModel_WidgetCardVisibility(obj.WidgetCardVisibility, phase);
					Update_ViewModel_PresetCardVisibility(obj.PresetCardVisibility, phase);
					Update_ViewModel_PinnedPresets(obj.PinnedPresets, phase);
					Update_ViewModel_IsPinnedPresetsEmpty(obj.IsPinnedPresetsEmpty, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_ViewModel_OpenPresetManagerCommand(obj.OpenPresetManagerCommand, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_WidgetGachaVisibility(obj.WidgetGachaVisibility, phase);
					Update_ViewModel_WidgetAchievementVisibility(obj.WidgetAchievementVisibility, phase);
					Update_ViewModel_WidgetInventoryVisibility(obj.WidgetInventoryVisibility, phase);
					Update_ViewModel_WidgetPlayerRoleVisibility(obj.WidgetPlayerRoleVisibility, phase);
					Update_ViewModel_WidgetDailyNoteWindowVisibility(obj.WidgetDailyNoteWindowVisibility, phase);
					Update_ViewModel_WidgetVideoVisibility(obj.WidgetVideoVisibility, phase);
					Update_ViewModel_WidgetBBSVisibility(obj.WidgetBBSVisibility, phase);
					Update_ViewModel_IsBackgroundToggleEnabled(obj.IsBackgroundToggleEnabled, phase);
					Update_ViewModel_AvailableInjectionModules(obj.AvailableInjectionModules, phase);
					Update_ViewModel_AvailableBackgrounds(obj.AvailableBackgrounds, phase);
					Update_ViewModel_GameNewsCardVisibility(obj.GameNewsCardVisibility, phase);
					Update_ViewModel_CheckinCardVisibility(obj.CheckinCardVisibility, phase);
					Update_ViewModel_DailyNoteCardVisibility(obj.DailyNoteCardVisibility, phase);
					Update_ViewModel_DailyNoteStatus(obj.DailyNoteStatus, phase);
					Update_ViewModel_ShowResin(obj.ShowResin, phase);
					Update_ViewModel_ShowDailyTasks(obj.ShowDailyTasks, phase);
					Update_ViewModel_ShowHomeCoin(obj.ShowHomeCoin, phase);
					Update_ViewModel_ShowExpeditions(obj.ShowExpeditions, phase);
					Update_ViewModel_ShowTransformer(obj.ShowTransformer, phase);
					Update_ViewModel_TransformerRecoveryTime(obj.TransformerRecoveryTime, phase);
					Update_ViewModel_CurrentExpeditionNum(obj.CurrentExpeditionNum, phase);
					Update_ViewModel_MaxExpeditionNum(obj.MaxExpeditionNum, phase);
					Update_ViewModel_CurrentHomeCoin(obj.CurrentHomeCoin, phase);
					Update_ViewModel_MaxHomeCoin(obj.MaxHomeCoin, phase);
					Update_ViewModel_FinishedTaskNum(obj.FinishedTaskNum, phase);
					Update_ViewModel_TotalTaskNum(obj.TotalTaskNum, phase);
					Update_ViewModel_CurrentResin(obj.CurrentResin, phase);
					Update_ViewModel_MaxResin(obj.MaxResin, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_ViewModel_InfoPosts(obj.InfoPosts, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_InfoListVisibility(obj.InfoListVisibility, phase);
					Update_ViewModel_InfoEmptyVisibility(obj.InfoEmptyVisibility, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_ViewModel_AnnouncementPosts(obj.AnnouncementPosts, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_AnnouncementListVisibility(obj.AnnouncementListVisibility, phase);
					Update_ViewModel_AnnouncementEmptyVisibility(obj.AnnouncementEmptyVisibility, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_ViewModel_ActivityPosts(obj.ActivityPosts, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_ActivityListVisibility(obj.ActivityListVisibility, phase);
					Update_ViewModel_ActivityEmptyVisibility(obj.ActivityEmptyVisibility, phase);
					Update_ViewModel_InfoExpandIcon(obj.InfoExpandIcon, phase);
				}
			}
		}

		private void Update_ViewModel_HomePredownloadCommand(IAsyncRelayCommand obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj8, obj, null);
			}
		}

		private void Update_ViewModel_ShowPredownloadButton(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj8, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_ViewModel_HomeGameCommand(IAsyncRelayCommand obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj9, obj, null);
			}
		}

		private void Update_ViewModel_IsLaunchButtonEnabled(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(obj9, obj);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(obj46, obj);
			}
		}

		private void Update_ViewModel_LaunchButtonOverlayBrush(SolidColorBrush obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Border_Background(obj13, obj, null);
			}
		}

		private void Update_ViewModel_IsGameLaunching(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ProgressRing_IsActive(obj14, obj);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj14, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_ViewModel_LaunchButtonIconSize(double obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_FontIcon_FontSize(obj15, obj);
			}
		}

		private void Update_ViewModel_LaunchButtonTextBrush(SolidColorBrush obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_IconElement_Foreground(obj15, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Foreground(obj16, obj, null);
			}
		}

		private void Update_ViewModel_LaunchButtonIcon(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_FontIcon_Glyph(obj15, obj, null);
			}
		}

		private void Update_ViewModel_LaunchButtonText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj16, obj, null);
			}
		}

		private void Update_ViewModel_WidgetCardVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj17, obj);
			}
		}

		private void Update_ViewModel_PresetCardVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj18, obj);
			}
		}

		private void Update_ViewModel_PinnedPresets(ObservableCollection<PresetModel> obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel_PinnedPresets(obj);
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj19, obj, null);
			}
		}

		private void Update_ViewModel_IsPinnedPresetsEmpty(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				Update_ViewModel_IsPinnedPresetsEmpty_Cast_IsPinnedPresetsEmpty_To_Visibility((!obj) ? Visibility.Collapsed : Visibility.Visible, phase);
			}
		}

		private void Update_ViewModel_IsPinnedPresetsEmpty_Cast_IsPinnedPresetsEmpty_To_Visibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj20, obj);
			}
		}

		private void Update_ViewModel_OpenPresetManagerCommand(IAsyncRelayCommand obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj26, obj, null);
			}
		}

		private void Update_ViewModel_WidgetGachaVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj27, obj);
			}
		}

		private void Update_ViewModel_WidgetAchievementVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj28, obj);
			}
		}

		private void Update_ViewModel_WidgetInventoryVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj29, obj);
			}
		}

		private void Update_ViewModel_WidgetPlayerRoleVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj30, obj);
			}
		}

		private void Update_ViewModel_WidgetDailyNoteWindowVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj31, obj);
			}
		}

		private void Update_ViewModel_WidgetVideoVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj32, obj);
			}
		}

		private void Update_ViewModel_WidgetBBSVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj33, obj);
			}
		}

		private void Update_FufuLauncher_Constants_ApiEndpoints_WidgetIconBbsUrl(string obj, int phase)
		{
			if (obj != null)
			{
				Update_FufuLauncher_Helpers_EndpointImage_M_Create_4127217215(phase);
			}
		}

		private void Update_FufuLauncher_Helpers_EndpointImage_M_Create_4127217215(int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				PendingFunctionBindings["FufuLauncher_Helpers_EndpointImage_M_Create_4127217215"] = Invoke_FufuLauncher_Helpers_EndpointImage_M_Create_4127217215;
			}
		}

		private void Update_FufuLauncher_Constants_ApiEndpoints_WidgetIconVideoUrl(string obj, int phase)
		{
			if (obj != null)
			{
				Update_FufuLauncher_Helpers_EndpointImage_M_Create_1211058969(phase);
			}
		}

		private void Update_FufuLauncher_Helpers_EndpointImage_M_Create_1211058969(int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				PendingFunctionBindings["FufuLauncher_Helpers_EndpointImage_M_Create_1211058969"] = Invoke_FufuLauncher_Helpers_EndpointImage_M_Create_1211058969;
			}
		}

		private void Update_FufuLauncher_Constants_ApiEndpoints_WidgetIconDailyNoteUrl(string obj, int phase)
		{
			if (obj != null)
			{
				Update_FufuLauncher_Helpers_EndpointImage_M_Create_2804313513(phase);
			}
		}

		private void Update_FufuLauncher_Helpers_EndpointImage_M_Create_2804313513(int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				PendingFunctionBindings["FufuLauncher_Helpers_EndpointImage_M_Create_2804313513"] = Invoke_FufuLauncher_Helpers_EndpointImage_M_Create_2804313513;
			}
		}

		private void Update_FufuLauncher_Constants_ApiEndpoints_WidgetIconPlayerRoleUrl(string obj, int phase)
		{
			if (obj != null)
			{
				Update_FufuLauncher_Helpers_EndpointImage_M_Create_748325243(phase);
			}
		}

		private void Update_FufuLauncher_Helpers_EndpointImage_M_Create_748325243(int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				PendingFunctionBindings["FufuLauncher_Helpers_EndpointImage_M_Create_748325243"] = Invoke_FufuLauncher_Helpers_EndpointImage_M_Create_748325243;
			}
		}

		private void Update_FufuLauncher_Constants_ApiEndpoints_WidgetIconInventoryUrl(string obj, int phase)
		{
			if (obj != null)
			{
				Update_FufuLauncher_Helpers_EndpointImage_M_Create_4248223876(phase);
			}
		}

		private void Update_FufuLauncher_Helpers_EndpointImage_M_Create_4248223876(int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				PendingFunctionBindings["FufuLauncher_Helpers_EndpointImage_M_Create_4248223876"] = Invoke_FufuLauncher_Helpers_EndpointImage_M_Create_4248223876;
			}
		}

		private void Update_FufuLauncher_Constants_ApiEndpoints_WidgetIconAchievementUrl(string obj, int phase)
		{
			if (obj != null)
			{
				Update_FufuLauncher_Helpers_EndpointImage_M_Create_4032928255(phase);
			}
		}

		private void Update_FufuLauncher_Helpers_EndpointImage_M_Create_4032928255(int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				PendingFunctionBindings["FufuLauncher_Helpers_EndpointImage_M_Create_4032928255"] = Invoke_FufuLauncher_Helpers_EndpointImage_M_Create_4032928255;
			}
		}

		private void Update_FufuLauncher_Constants_ApiEndpoints_WidgetIconGachaUrl(string obj, int phase)
		{
			if (obj != null)
			{
				Update_FufuLauncher_Helpers_EndpointImage_M_Create_2557529146(phase);
			}
		}

		private void Update_FufuLauncher_Helpers_EndpointImage_M_Create_2557529146(int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				PendingFunctionBindings["FufuLauncher_Helpers_EndpointImage_M_Create_2557529146"] = Invoke_FufuLauncher_Helpers_EndpointImage_M_Create_2557529146;
			}
		}

		private void Update_ViewModel_IsBackgroundToggleEnabled(bool obj, int phase)
		{
			Update_M_GetIconOpacity_2893032222(phase);
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(obj45, obj);
			}
		}

		private void Update_ViewModel_AvailableInjectionModules(ObservableCollection<InjectionModuleInfo> obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel_AvailableInjectionModules(obj);
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj48, obj, null);
			}
		}

		private void Update_ViewModel_AvailableBackgrounds(ObservableCollection<BackgroundUrlInfo> obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel_AvailableBackgrounds(obj);
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj55, obj, null);
			}
		}

		private void Update_M_GetIconOpacity_2893032222(int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				PendingFunctionBindings["M_GetIconOpacity_2893032222"] = Invoke_M_GetIconOpacity_2893032222;
			}
		}

		private void Update_ViewModel_GameNewsCardVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj62, obj);
			}
		}

		private void Update_ViewModel_CheckinCardVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj63, obj);
			}
		}

		private void Update_ViewModel_DailyNoteCardVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj64, obj);
			}
		}

		private void Update_ViewModel_DailyNoteStatus(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj66, obj, null);
			}
		}

		private void Update_ViewModel_ShowResin(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj68, obj);
			}
		}

		private void Update_ViewModel_ShowDailyTasks(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj69, obj);
			}
		}

		private void Update_ViewModel_ShowHomeCoin(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj70, obj);
			}
		}

		private void Update_ViewModel_ShowExpeditions(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj71, obj);
			}
		}

		private void Update_ViewModel_ShowTransformer(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj72, obj);
			}
		}

		private void Update_FufuLauncher_Constants_ApiEndpoints_DailyNoteTransformerLogoUrl(string obj, int phase)
		{
			if (obj != null)
			{
				Update_FufuLauncher_Helpers_EndpointImage_M_Create_4135367248(phase);
			}
		}

		private void Update_FufuLauncher_Helpers_EndpointImage_M_Create_4135367248(int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				PendingFunctionBindings["FufuLauncher_Helpers_EndpointImage_M_Create_4135367248"] = Invoke_FufuLauncher_Helpers_EndpointImage_M_Create_4135367248;
			}
		}

		private void Update_ViewModel_TransformerRecoveryTime(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj74, obj, null);
			}
		}

		private void Update_FufuLauncher_Constants_ApiEndpoints_DailyNoteExpeditionsLogoUrl(string obj, int phase)
		{
			if (obj != null)
			{
				Update_FufuLauncher_Helpers_EndpointImage_M_Create_1316408571(phase);
			}
		}

		private void Update_FufuLauncher_Helpers_EndpointImage_M_Create_1316408571(int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				PendingFunctionBindings["FufuLauncher_Helpers_EndpointImage_M_Create_1316408571"] = Invoke_FufuLauncher_Helpers_EndpointImage_M_Create_1316408571;
			}
		}

		private void Update_ViewModel_CurrentExpeditionNum(int obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Documents_Run_Text(obj76, obj.ToString(), null);
			}
		}

		private void Update_ViewModel_MaxExpeditionNum(int obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Documents_Run_Text(obj77, obj.ToString(), null);
			}
		}

		private void Update_FufuLauncher_Constants_ApiEndpoints_DailyNoteHomeCoinLogoUrl(string obj, int phase)
		{
			if (obj != null)
			{
				Update_FufuLauncher_Helpers_EndpointImage_M_Create_4196547945(phase);
			}
		}

		private void Update_FufuLauncher_Helpers_EndpointImage_M_Create_4196547945(int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				PendingFunctionBindings["FufuLauncher_Helpers_EndpointImage_M_Create_4196547945"] = Invoke_FufuLauncher_Helpers_EndpointImage_M_Create_4196547945;
			}
		}

		private void Update_ViewModel_CurrentHomeCoin(int obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Documents_Run_Text(obj79, obj.ToString(), null);
			}
		}

		private void Update_ViewModel_MaxHomeCoin(int obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Documents_Run_Text(obj80, obj.ToString(), null);
			}
		}

		private void Update_FufuLauncher_Constants_ApiEndpoints_DailyNoteDailyTasksLogoUrl(string obj, int phase)
		{
			if (obj != null)
			{
				Update_FufuLauncher_Helpers_EndpointImage_M_Create_4151619564(phase);
			}
		}

		private void Update_FufuLauncher_Helpers_EndpointImage_M_Create_4151619564(int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				PendingFunctionBindings["FufuLauncher_Helpers_EndpointImage_M_Create_4151619564"] = Invoke_FufuLauncher_Helpers_EndpointImage_M_Create_4151619564;
			}
		}

		private void Update_ViewModel_FinishedTaskNum(int obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Documents_Run_Text(obj82, obj.ToString(), null);
			}
		}

		private void Update_ViewModel_TotalTaskNum(int obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Documents_Run_Text(obj83, obj.ToString(), null);
			}
		}

		private void Update_FufuLauncher_Constants_ApiEndpoints_DailyNoteResinLogoUrl(string obj, int phase)
		{
			if (obj != null)
			{
				Update_FufuLauncher_Helpers_EndpointImage_M_Create_845776898(phase);
			}
		}

		private void Update_FufuLauncher_Helpers_EndpointImage_M_Create_845776898(int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				PendingFunctionBindings["FufuLauncher_Helpers_EndpointImage_M_Create_845776898"] = Invoke_FufuLauncher_Helpers_EndpointImage_M_Create_845776898;
			}
		}

		private void Update_ViewModel_CurrentResin(int obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Documents_Run_Text(obj85, obj.ToString(), null);
			}
		}

		private void Update_ViewModel_MaxResin(int obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Documents_Run_Text(obj86, obj.ToString(), null);
			}
		}

		private void Update_ViewModel_InfoPosts(ObservableCollection<PostItem> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj118, obj, null);
			}
		}

		private void Update_ViewModel_InfoListVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj118, obj);
			}
		}

		private void Update_ViewModel_InfoEmptyVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj119, obj);
			}
		}

		private void Update_ViewModel_AnnouncementPosts(ObservableCollection<PostItem> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj121, obj, null);
			}
		}

		private void Update_ViewModel_AnnouncementListVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj121, obj);
			}
		}

		private void Update_ViewModel_AnnouncementEmptyVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj122, obj);
			}
		}

		private void Update_ViewModel_ActivityPosts(ObservableCollection<PostItem> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj124, obj, null);
			}
		}

		private void Update_ViewModel_ActivityListVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj124, obj);
			}
		}

		private void Update_ViewModel_ActivityEmptyVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj125, obj);
			}
		}

		private void Update_ViewModel_InfoExpandIcon(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_FontIcon_Glyph(obj132, obj, null);
			}
		}
	}

	private const double BannerSwipeThreshold = 42.0;

	private const double BannerAnimationMs = 520.0;

	private const double BannerInitialFadeMs = 560.0;

	private const double BannerInitialZoom = 1.08;

	private const float BannerClipCornerRadius = 12f;

	private BannerItem _displayedBanner;

	private BannerItem _pendingBanner;

	private bool _isBannerTransitioning;

	private bool _isBannerPointerPressed;

	private Point _bannerPointerPressedPoint;

	private Storyboard? _dailyNoteTransition;

	private bool _isInfoCardExpanded = true;

	private Microsoft.UI.Dispatching.DispatcherQueueTimer _newsSkeletonTimer;

	private Storyboard _newsSkeletonShimmerStoryboard;

	private bool _isSkeletonLayerAVisible = true;

	private bool _isSkeletonRotating;

	private int _currentNewsTabIndex;

	private Storyboard? _newsTabTransitionStoryboard;

	private bool _serverSwitchInProgress;

	private readonly Dictionary<FrameworkElement, object> _cachedToolTips = new Dictionary<FrameworkElement, object>();

	private bool _isWidgetFlyoutEnabled;

	private bool _isInitialized;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Page MainPageRoot;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Storyboard EntranceStoryboard;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Storyboard ExitStoryboard;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid RootLayoutGrid;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ScaleTransform RootLayoutScale;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock CopyrightText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button PredownloadButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button LaunchButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Border LaunchButtonHoverLayer;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Border LaunchButtonOverlayBorder;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button BtnWidgetGacha;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button BtnWidgetAchievement;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button BtnWidgetInventory;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button BtnWidgetPlayerRole;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button BtnWidgetDailyNote;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button BtnWidgetVideo;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button BtnWidgetBBS;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button WidgetEyeButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private FontIcon WidgetEyeIcon;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Flyout InjectionModuleFlyout;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Flyout BackgroundFlyout;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid InfoCardContainer;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid DailyNoteCardGrid;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock DailyNoteEmptyText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel DailyNoteDataPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid CheckinCardGrid;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button CheckinRefreshButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock CheckinEmptyText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid CheckinDataPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid InfoCardGrid;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid BannerImageArea;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid InfoCardContentPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid NewsSkeletonPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel SkeletonLayerA;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel SkeletonLayerB;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TranslateTransform SkeletonLayerBTranslate;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid SkeletonRowB1;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid SkeletonRowB2;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid SkeletonRowB3;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid SkeletonRowB4;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TranslateTransform SkeletonLayerATranslate;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid SkeletonRowA1;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid SkeletonRowA2;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid SkeletonRowA3;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid SkeletonRowA4;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TranslateTransform InfoCardContentTranslate;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private NavigationView InfoCardNavView;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid InfoCardNewsViewport;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid EventsTabPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid AnnouncementsTabPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid NewsTabPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TranslateTransform NewsListTranslate;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ListView NewsListView;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TranslateTransform AnnouncementsListTranslate;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ListView AnnouncementsListView;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TranslateTransform EventsListTranslate;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ListView EventsListView;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid BannerViewport;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid BannerCurrentLayer;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid BannerIncomingLayer;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button BannerPrevButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button BannerNextButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button InfoExpandButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TranslateTransform BannerIncomingTranslate;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Image BannerIncomingImage;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid BannerIncomingPlaceholder;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ScaleTransform BannerIncomingScale;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TranslateTransform BannerCurrentTranslate;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Image BannerCurrentImage;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid BannerCurrentPlaceholder;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ScaleTransform BannerCurrentScale;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private IMainPage_Bindings Bindings;

	public MainViewModel ViewModel { get; }

	public XamlUICommand OpenLinkCommand { get; }

	private void InitializeBannerDisplay()
	{
		if (ViewModel.Banners == null || ViewModel.Banners.Count == 0)
		{
			BannerCurrentImage.Source = null;
			BannerIncomingImage.Source = null;
			_displayedBanner = null;
			_pendingBanner = null;
			ResetBannerLayers();
			BannerCurrentLayer.Opacity = 0.0;
		}
		else if (ViewModel.CurrentBanner == null)
		{
			ViewModel.CurrentBanner = ViewModel.Banners[0];
		}
		else
		{
			TransitionToBanner(ViewModel.CurrentBanner, forceEntranceAnimation: true);
		}
	}

	private void TransitionToBanner(BannerItem targetBanner, bool forceEntranceAnimation = false)
	{
		if (ViewModel == null || targetBanner == null)
		{
			return;
		}
		if (_isBannerTransitioning)
		{
			_pendingBanner = targetBanner;
		}
		else if (forceEntranceAnimation || _displayedBanner != targetBanner || !(BannerCurrentImage.Source != null))
		{
			if (_displayedBanner == null || BannerCurrentImage.Source == null || forceEntranceAnimation)
			{
				ShowInitialBanner(targetBanner);
				return;
			}
			int direction = ResolveBannerDirection(_displayedBanner, targetBanner);
			StartBannerTransition(targetBanner, direction);
		}
	}

	private void ShowInitialBanner(BannerItem targetBanner)
	{
		_displayedBanner = targetBanner;
		ResetBannerLayers();
		BannerCurrentLayer.Opacity = 0.0;
		BannerCurrentScale.ScaleX = 1.08;
		BannerCurrentScale.ScaleY = 1.08;
		SetBannerImage(BannerCurrentImage, targetBanner);
		FadeInInitialBanner();
	}

	private void FadeInInitialBanner()
	{
		BannerCurrentTranslate.X = 0.0;
		BannerIncomingTranslate.X = 0.0;
		BannerIncomingLayer.Opacity = 0.0;
		BannerCurrentLayer.Opacity = 0.0;
		BannerCurrentScale.ScaleX = 1.08;
		BannerCurrentScale.ScaleY = 1.08;
		Storyboard storyboard = new Storyboard();
		CubicEase easing = new CubicEase
		{
			EasingMode = EasingMode.EaseOut
		};
		Duration duration = new Duration(TimeSpan.FromMilliseconds(560.0));
		storyboard.Children.Add(CreateDoubleAnimation(BannerCurrentLayer, "Opacity", 1.0, duration, easing));
		storyboard.Children.Add(CreateDoubleAnimation(BannerCurrentScale, "ScaleX", 1.0, duration, easing));
		storyboard.Children.Add(CreateDoubleAnimation(BannerCurrentScale, "ScaleY", 1.0, duration, easing));
		storyboard.Completed += delegate
		{
			if (!_isBannerTransitioning)
			{
				ResetBannerLayers();
			}
		};
		storyboard.Begin();
	}

	private int ResolveBannerDirection(BannerItem from, BannerItem to)
	{
		int num = ViewModel.Banners?.Count ?? 0;
		if (num < 2)
		{
			return 1;
		}
		int num2 = ViewModel.Banners.IndexOf(from);
		int num3 = ViewModel.Banners.IndexOf(to);
		if (num2 < 0 || num3 < 0)
		{
			return 1;
		}
		if ((num2 + 1) % num == num3)
		{
			return 1;
		}
		if ((num2 - 1 + num) % num == num3)
		{
			return -1;
		}
		if (num3 <= num2)
		{
			return -1;
		}
		return 1;
	}

	private void StartBannerTransition(BannerItem targetBanner, int direction)
	{
		double num = Math.Max(BannerViewport.ActualWidth, 1.0) * 0.18 * (double)direction;
		SetBannerImage(BannerIncomingImage, targetBanner);
		BannerIncomingTranslate.X = num;
		BannerIncomingLayer.Opacity = 0.0;
		BannerIncomingScale.ScaleX = 1.015;
		BannerIncomingScale.ScaleY = 1.015;
		BannerCurrentTranslate.X = 0.0;
		BannerCurrentLayer.Opacity = 1.0;
		BannerCurrentScale.ScaleX = 1.0;
		BannerCurrentScale.ScaleY = 1.0;
		Storyboard storyboard = new Storyboard();
		SineEase easing = new SineEase
		{
			EasingMode = EasingMode.EaseInOut
		};
		Duration duration = new Duration(TimeSpan.FromMilliseconds(520.0));
		storyboard.Children.Add(CreateDoubleAnimation(BannerCurrentTranslate, "X", 0.0 - num, duration, easing));
		storyboard.Children.Add(CreateDoubleAnimation(BannerCurrentLayer, "Opacity", 0.0, duration, easing));
		storyboard.Children.Add(CreateDoubleAnimation(BannerCurrentScale, "ScaleX", 0.985, duration, easing));
		storyboard.Children.Add(CreateDoubleAnimation(BannerCurrentScale, "ScaleY", 0.985, duration, easing));
		storyboard.Children.Add(CreateDoubleAnimation(BannerIncomingTranslate, "X", 0.0, duration, easing));
		storyboard.Children.Add(CreateDoubleAnimation(BannerIncomingLayer, "Opacity", 1.0, duration, easing));
		storyboard.Children.Add(CreateDoubleAnimation(BannerIncomingScale, "ScaleX", 1.0, duration, easing));
		storyboard.Children.Add(CreateDoubleAnimation(BannerIncomingScale, "ScaleY", 1.0, duration, easing));
		_isBannerTransitioning = true;
		storyboard.Completed += delegate
		{
			SwapBannerLayers(targetBanner);
			_isBannerTransitioning = false;
			if (_pendingBanner != null && _pendingBanner != _displayedBanner)
			{
				BannerItem pendingBanner = _pendingBanner;
				_pendingBanner = null;
				TransitionToBanner(pendingBanner);
			}
			else
			{
				_pendingBanner = null;
			}
		};
		storyboard.Begin();
	}

	private void SwapBannerLayers(BannerItem displayedBanner)
	{
		BannerCurrentImage.Source = BannerIncomingImage.Source;
		SetBannerPlaceholder(BannerCurrentImage, BannerIncomingPlaceholder.Visibility == Visibility.Visible);
		_displayedBanner = displayedBanner;
		ResetBannerLayers();
	}

	private void ResetBannerLayers()
	{
		BannerCurrentTranslate.X = 0.0;
		BannerIncomingTranslate.X = 0.0;
		BannerCurrentLayer.Opacity = 1.0;
		BannerIncomingLayer.Opacity = 0.0;
		BannerCurrentScale.ScaleX = 1.0;
		BannerCurrentScale.ScaleY = 1.0;
		BannerIncomingScale.ScaleX = 1.0;
		BannerIncomingScale.ScaleY = 1.0;
	}

	private void BannerPrev_Click(object sender, RoutedEventArgs e)
	{
		MoveBannerBy(-1);
	}

	private void BannerNext_Click(object sender, RoutedEventArgs e)
	{
		MoveBannerBy(1);
	}

	private void MoveBannerBy(int offset)
	{
		if (!_isBannerTransitioning && ViewModel.Banners != null && ViewModel.Banners.Count >= 2)
		{
			BannerItem item = ViewModel.CurrentBanner ?? _displayedBanner ?? ViewModel.Banners[0];
			int num = ViewModel.Banners.IndexOf(item);
			if (num < 0)
			{
				num = 0;
			}
			int count = ViewModel.Banners.Count;
			int index = (num + offset + count) % count;
			ViewModel.CurrentBanner = ViewModel.Banners[index];
		}
	}

	private void BannerViewport_PointerPressed(object sender, PointerRoutedEventArgs e)
	{
		_isBannerPointerPressed = true;
		_bannerPointerPressedPoint = e.GetCurrentPoint(BannerViewport).Position;
		BannerViewport.CapturePointer(e.Pointer);
	}

	private void BannerViewport_PointerReleased(object sender, PointerRoutedEventArgs e)
	{
		if (_isBannerPointerPressed)
		{
			double num = e.GetCurrentPoint(BannerViewport).Position.X - _bannerPointerPressedPoint.X;
			_isBannerPointerPressed = false;
			BannerViewport.ReleasePointerCapture(e.Pointer);
			if (Math.Abs(num) >= 42.0)
			{
				MoveBannerBy((num < 0.0) ? 1 : (-1));
			}
		}
	}

	private void BannerViewport_PointerCanceled(object sender, PointerRoutedEventArgs e)
	{
		_isBannerPointerPressed = false;
	}

	private void BannerImage_ImageOpened(object sender, RoutedEventArgs e)
	{
		if (sender is Image imageControl)
		{
			SetBannerPlaceholder(imageControl, isVisible: false);
			if ((object)BannerCurrentImage.Source == BannerIncomingImage.Source)
			{
				SetBannerPlaceholder(BannerCurrentImage, isVisible: false);
			}
		}
	}

	private void BannerImage_ImageFailed(object sender, ExceptionRoutedEventArgs e)
	{
		if (sender is Image imageControl)
		{
			SetBannerPlaceholder(imageControl, isVisible: true);
			if ((object)BannerCurrentImage.Source == BannerIncomingImage.Source)
			{
				SetBannerPlaceholder(BannerCurrentImage, isVisible: true);
			}
		}
	}

	private void SetBannerImage(Image imageControl, BannerItem banner)
	{
		SetBannerPlaceholder(imageControl, isVisible: true);
		imageControl.Source = null;
		if (string.IsNullOrWhiteSpace(banner?.Image?.Url))
		{
			return;
		}
		try
		{
			imageControl.Source = new BitmapImage(new Uri(banner.Image.Url));
		}
		catch
		{
		}
	}

	private void SetBannerPlaceholder(Image imageControl, bool isVisible)
	{
		(((object)imageControl == BannerCurrentImage) ? BannerCurrentPlaceholder : BannerIncomingPlaceholder).Visibility = ((!isVisible) ? Visibility.Collapsed : Visibility.Visible);
	}

	private void BannerImageArea_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		UpdateBannerRoundedClip();
	}

	private void UpdateBannerRoundedClip()
	{
		try
		{
			Visual elementVisual = ElementCompositionPreview.GetElementVisual(BannerImageArea);
			Compositor compositor = elementVisual.Compositor;
			CompositionRoundedRectangleGeometry compositionRoundedRectangleGeometry = compositor.CreateRoundedRectangleGeometry();
			compositionRoundedRectangleGeometry.CornerRadius = new Vector2(12f, 12f);
			compositionRoundedRectangleGeometry.Size = new Vector2((float)BannerImageArea.ActualWidth, (float)BannerImageArea.ActualHeight);
			elementVisual.Clip = compositor.CreateGeometricClip(compositionRoundedRectangleGeometry);
		}
		catch (Exception)
		{
		}
	}

	private void BannerButton_Click(object sender, RoutedEventArgs e)
	{
		if (!string.IsNullOrWhiteSpace(ViewModel.CurrentBanner?.Image?.Link))
		{
			OpenLink(ViewModel.CurrentBanner.Image.Link);
		}
	}

	private void AnimateBannerArrowsOpacity(double toOpacity)
	{
		if (!(BannerPrevButton == null) && !(BannerNextButton == null))
		{
			Storyboard storyboard = new Storyboard();
			Duration duration = new Duration(TimeSpan.FromMilliseconds(200.0));
			DoubleAnimation doubleAnimation = new DoubleAnimation
			{
				To = toOpacity,
				Duration = duration,
				EnableDependentAnimation = true
			};
			Storyboard.SetTarget(doubleAnimation, BannerPrevButton);
			Storyboard.SetTargetProperty(doubleAnimation, "Opacity");
			storyboard.Children.Add(doubleAnimation);
			DoubleAnimation doubleAnimation2 = new DoubleAnimation
			{
				To = toOpacity,
				Duration = duration,
				EnableDependentAnimation = true
			};
			Storyboard.SetTarget(doubleAnimation2, BannerNextButton);
			Storyboard.SetTargetProperty(doubleAnimation2, "Opacity");
			storyboard.Children.Add(doubleAnimation2);
			BannerPrevButton.IsHitTestVisible = toOpacity > 0.0;
			BannerNextButton.IsHitTestVisible = toOpacity > 0.0;
			storyboard.Begin();
		}
	}

	private void CheckinButton_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (!(sender is Button button))
		{
			return;
		}
		double num = Math.Min(e.NewSize.Width, e.NewSize.Height) / 2.0;
		if (Math.Abs(button.CornerRadius.TopLeft - num) > 0.1)
		{
			button.CornerRadius = new CornerRadius(num);
		}
		if (CheckinRefreshButton != null && e.NewSize.Height > 0.0)
		{
			double height = e.NewSize.Height;
			if (Math.Abs(CheckinRefreshButton.Width - height) > 0.1)
			{
				CheckinRefreshButton.Width = height;
			}
			if (Math.Abs(CheckinRefreshButton.Height - height) > 0.1)
			{
				CheckinRefreshButton.Height = height;
			}
			double num2 = height / 3.0;
			if (Math.Abs(CheckinRefreshButton.CornerRadius.TopLeft - num2) > 0.1)
			{
				CheckinRefreshButton.CornerRadius = new CornerRadius(num2);
			}
		}
	}

	private void SyncCheckinState()
	{
		if (!(CheckinDataPanel == null) && !(CheckinEmptyText == null))
		{
			if (ViewModel.IsCheckinLoaded)
			{
				CheckinDataPanel.Opacity = 1.0;
				CheckinEmptyText.Opacity = 0.0;
				CheckinDataPanel.IsHitTestVisible = true;
				CheckinEmptyText.IsHitTestVisible = false;
			}
			else
			{
				CheckinDataPanel.Opacity = 0.0;
				CheckinEmptyText.Opacity = 0.8;
				CheckinDataPanel.IsHitTestVisible = false;
				CheckinEmptyText.IsHitTestVisible = true;
			}
		}
	}

	private void AnimateCheckinTransition(bool isLoaded)
	{
		if (!(CheckinDataPanel == null) && !(CheckinEmptyText == null))
		{
			Storyboard storyboard = new Storyboard();
			Duration duration = new Duration(TimeSpan.FromMilliseconds(300.0));
			CubicEase easing = new CubicEase
			{
				EasingMode = EasingMode.EaseInOut
			};
			storyboard.Children.Add(CreateDoubleAnimation(CheckinDataPanel, "Opacity", isLoaded ? 1.0 : 0.0, duration, easing));
			storyboard.Children.Add(CreateDoubleAnimation(CheckinEmptyText, "Opacity", isLoaded ? 0.0 : 0.8, duration, easing));
			CheckinDataPanel.IsHitTestVisible = isLoaded;
			CheckinEmptyText.IsHitTestVisible = !isLoaded;
			storyboard.Begin();
		}
	}

	private async void RefreshDailyNoteButton_Click(object sender, RoutedEventArgs e)
	{
		if (sender is Button btn)
		{
			btn.IsEnabled = false;
			try
			{
				await ViewModel.LoadDailyNoteAsync(force: true);
			}
			finally
			{
				btn.IsEnabled = true;
			}
		}
	}

	private void SyncDailyNoteState()
	{
		_dailyNoteTransition?.Stop();
		_dailyNoteTransition = null;
		if (!(DailyNoteDataPanel == null) && !(DailyNoteEmptyText == null))
		{
			if (ViewModel.IsDailyNoteLoaded)
			{
				DailyNoteDataPanel.Opacity = 1.0;
				DailyNoteEmptyText.Opacity = 0.0;
				DailyNoteDataPanel.IsHitTestVisible = true;
				DailyNoteEmptyText.IsHitTestVisible = false;
			}
			else
			{
				DailyNoteDataPanel.Opacity = 0.0;
				DailyNoteEmptyText.Opacity = 0.8;
				DailyNoteDataPanel.IsHitTestVisible = false;
				DailyNoteEmptyText.IsHitTestVisible = true;
			}
		}
	}

	private void UpdateDailyNoteVisualState()
	{
		if (!ViewModel.IsDailyNoteLoaded)
		{
			SyncDailyNoteState();
		}
		else if (!(DailyNoteDataPanel == null) && !(DailyNoteEmptyText == null))
		{
			_dailyNoteTransition?.Stop();
			Storyboard storyboard = new Storyboard();
			Duration duration = new Duration(TimeSpan.FromMilliseconds(300.0));
			CubicEase easing = new CubicEase
			{
				EasingMode = EasingMode.EaseInOut
			};
			storyboard.Children.Add(CreateDoubleAnimation(DailyNoteDataPanel, "Opacity", 1.0, duration, easing));
			storyboard.Children.Add(CreateDoubleAnimation(DailyNoteEmptyText, "Opacity", 0.0, duration, easing));
			DailyNoteDataPanel.IsHitTestVisible = true;
			DailyNoteEmptyText.IsHitTestVisible = false;
			_dailyNoteTransition = storyboard;
			storyboard.Begin();
		}
	}

	private void LaunchButton_PointerEntered(object sender, PointerRoutedEventArgs e)
	{
		AnimateLaunchButtonHoverOpacity(1.0);
	}

	private void LaunchButton_PointerExited(object sender, PointerRoutedEventArgs e)
	{
		AnimateLaunchButtonHoverOpacity(0.0);
	}

	private void AnimateLaunchButtonHoverOpacity(double targetOpacity)
	{
		if (!(LaunchButtonHoverLayer == null))
		{
			Storyboard storyboard = new Storyboard();
			Duration duration = new Duration(TimeSpan.FromMilliseconds(200.0));
			CubicEase easing = new CubicEase
			{
				EasingMode = EasingMode.EaseOut
			};
			storyboard.Children.Add(CreateDoubleAnimation(LaunchButtonHoverLayer, "Opacity", targetOpacity, duration, easing));
			storyboard.Begin();
		}
	}

	private void AnimateLaunchButtonOverlay(double toOpacity)
	{
		if (LaunchButtonOverlayBorder.Opacity != toOpacity)
		{
			Storyboard storyboard = new Storyboard();
			DoubleAnimation doubleAnimation = new DoubleAnimation
			{
				To = toOpacity,
				Duration = new Duration(TimeSpan.FromSeconds(1.5)),
				EasingFunction = new CubicEase
				{
					EasingMode = EasingMode.EaseOut
				}
			};
			Storyboard.SetTarget(doubleAnimation, LaunchButtonOverlayBorder);
			Storyboard.SetTargetProperty(doubleAnimation, "Opacity");
			storyboard.Children.Add(doubleAnimation);
			storyboard.Begin();
		}
	}

	private void Copyright_PointerEntered(object sender, PointerRoutedEventArgs e)
	{
		AnimateCopyrightOpacity(0.8);
	}

	private void Copyright_PointerExited(object sender, PointerRoutedEventArgs e)
	{
		AnimateCopyrightOpacity(0.05);
	}

	private void AnimateCopyrightOpacity(double toOpacity)
	{
		Storyboard storyboard = new Storyboard();
		DoubleAnimation doubleAnimation = new DoubleAnimation
		{
			To = toOpacity,
			Duration = new Duration(TimeSpan.FromMilliseconds(300.0)),
			EnableDependentAnimation = true
		};
		Storyboard.SetTarget(doubleAnimation, CopyrightText);
		Storyboard.SetTargetProperty(doubleAnimation, "Opacity");
		storyboard.Children.Add(doubleAnimation);
		storyboard.Begin();
	}

	private void ScreenshotButton_PointerEntered(object sender, PointerRoutedEventArgs e)
	{
	}

	private void ScreenshotButton_PointerExited(object sender, PointerRoutedEventArgs e)
	{
	}

	private void InfoCard_PointerEntered(object sender, PointerRoutedEventArgs e)
	{
		AnimateInfoButtonOpacity(1.0);
		AnimateBannerArrowsOpacity(1.0);
	}

	private void InfoCard_PointerExited(object sender, PointerRoutedEventArgs e)
	{
		AnimateInfoButtonOpacity(0.0);
		AnimateBannerArrowsOpacity(0.0);
	}

	private void OnInfoCardToggledRequested(bool isExpanded)
	{
		base.DispatcherQueue.TryEnqueue(delegate
		{
			AnimateInfoCardToggle(isExpanded);
		});
	}

	private void AnimateInfoCardToggle(bool isExpanded)
	{
		_isInfoCardExpanded = isExpanded;
		double value = (isExpanded ? ViewModel.InfoCardHeight : 157.0);
		CornerRadius targetCornerRadius = new CornerRadius(12.0);
		if (NewsSkeletonPanel != null && !ViewModel.IsNewsLoaded)
		{
			NewsSkeletonPanel.Visibility = ((!isExpanded) ? Visibility.Collapsed : Visibility.Visible);
		}
		double contentTargetOpacity = ((isExpanded && ViewModel.IsNewsLoaded) ? 1.0 : 0.0);
		Storyboard storyboard = new Storyboard();
		Duration duration = new Duration(TimeSpan.FromMilliseconds(350.0));
		CubicEase easingFunction = new CubicEase
		{
			EasingMode = EasingMode.EaseInOut
		};
		DoubleAnimation doubleAnimation = new DoubleAnimation
		{
			To = value,
			Duration = duration,
			EasingFunction = easingFunction,
			EnableDependentAnimation = true
		};
		Storyboard.SetTarget(doubleAnimation, InfoCardContainer);
		Storyboard.SetTargetProperty(doubleAnimation, "Height");
		storyboard.Children.Add(doubleAnimation);
		if (InfoCardContentPanel != null)
		{
			DoubleAnimation doubleAnimation2 = new DoubleAnimation
			{
				To = contentTargetOpacity,
				Duration = new Duration(TimeSpan.FromMilliseconds(200.0)),
				EasingFunction = easingFunction,
				EnableDependentAnimation = true
			};
			Storyboard.SetTarget(doubleAnimation2, InfoCardContentPanel);
			Storyboard.SetTargetProperty(doubleAnimation2, "Opacity");
			storyboard.Children.Add(doubleAnimation2);
		}
		storyboard.Completed += delegate
		{
			if (InfoCardContentPanel != null)
			{
				InfoCardContentPanel.IsHitTestVisible = isExpanded && ViewModel.IsNewsLoaded;
				InfoCardContentPanel.Opacity = contentTargetOpacity;
			}
			BannerImageArea.CornerRadius = targetCornerRadius;
		};
		BannerImageArea.CornerRadius = targetCornerRadius;
		storyboard.Begin();
	}

	private void AnimateInfoButtonOpacity(double toOpacity)
	{
		if (!(InfoExpandButton == null))
		{
			Storyboard storyboard = new Storyboard();
			DoubleAnimation doubleAnimation = new DoubleAnimation
			{
				To = toOpacity,
				Duration = new Duration(TimeSpan.FromMilliseconds(200.0)),
				EnableDependentAnimation = true
			};
			Storyboard.SetTarget(doubleAnimation, InfoExpandButton);
			Storyboard.SetTargetProperty(doubleAnimation, "Opacity");
			storyboard.Children.Add(doubleAnimation);
			storyboard.Begin();
		}
	}

	private void InitializeNewsSkeleton()
	{
		if (NewsSkeletonPanel == null || InfoCardContentPanel == null)
		{
			return;
		}
		if (ViewModel.IsNewsLoaded)
		{
			NewsSkeletonPanel.Visibility = Visibility.Collapsed;
			InfoCardContentPanel.Opacity = (_isInfoCardExpanded ? 1.0 : 0.0);
			InfoCardContentPanel.IsHitTestVisible = _isInfoCardExpanded;
			InfoCardContentTranslate.Y = 0.0;
			return;
		}
		InfoCardContentPanel.IsHitTestVisible = false;
		if (_isInfoCardExpanded)
		{
			NewsSkeletonPanel.Visibility = Visibility.Visible;
		}
		StartNewsSkeletonEffects();
	}

	private void StartNewsSkeletonEffects()
	{
		if (_newsSkeletonShimmerStoryboard == null)
		{
			Grid[] array = new Grid[8] { SkeletonRowA1, SkeletonRowA2, SkeletonRowA3, SkeletonRowA4, SkeletonRowB1, SkeletonRowB2, SkeletonRowB3, SkeletonRowB4 };
			_newsSkeletonShimmerStoryboard = new Storyboard();
			for (int i = 0; i < array.Length; i++)
			{
				DoubleAnimation doubleAnimation = new DoubleAnimation
				{
					From = 0.45,
					To = 1.0,
					Duration = new Duration(TimeSpan.FromMilliseconds(1400.0)),
					AutoReverse = true,
					RepeatBehavior = RepeatBehavior.Forever,
					BeginTime = TimeSpan.FromMilliseconds(120 * (i % 4)),
					EnableDependentAnimation = true
				};
				Storyboard.SetTarget(doubleAnimation, array[i]);
				Storyboard.SetTargetProperty(doubleAnimation, "Opacity");
				_newsSkeletonShimmerStoryboard.Children.Add(doubleAnimation);
			}
			_newsSkeletonShimmerStoryboard.Begin();
		}
		if (_newsSkeletonTimer == null)
		{
			_newsSkeletonTimer = Microsoft.UI.Dispatching.DispatcherQueue.GetForCurrentThread().CreateTimer();
			_newsSkeletonTimer.Interval = TimeSpan.FromSeconds(5.0);
			_newsSkeletonTimer.Tick += delegate
			{
				RotateNewsSkeleton();
			};
			_newsSkeletonTimer.Start();
		}
	}

	private void RotateNewsSkeleton()
	{
		if (!_isSkeletonRotating && !ViewModel.IsNewsLoaded && NewsSkeletonPanel.Visibility == Visibility.Visible)
		{
			StackPanel currentLayer = (_isSkeletonLayerAVisible ? SkeletonLayerA : SkeletonLayerB);
			StackPanel incomingLayer = (_isSkeletonLayerAVisible ? SkeletonLayerB : SkeletonLayerA);
			TranslateTransform currentTranslate = (_isSkeletonLayerAVisible ? SkeletonLayerATranslate : SkeletonLayerBTranslate);
			TranslateTransform incomingTranslate = (_isSkeletonLayerAVisible ? SkeletonLayerBTranslate : SkeletonLayerATranslate);
			double num = Math.Max(NewsSkeletonPanel.ActualWidth, 1.0) * 0.18;
			incomingTranslate.X = num;
			incomingLayer.Opacity = 0.0;
			currentTranslate.X = 0.0;
			currentLayer.Opacity = 1.0;
			Storyboard storyboard = new Storyboard();
			Duration duration = new Duration(TimeSpan.FromMilliseconds(520.0));
			SineEase easing = new SineEase
			{
				EasingMode = EasingMode.EaseInOut
			};
			storyboard.Children.Add(CreateDoubleAnimation(currentTranslate, "X", 0.0 - num, duration, easing));
			storyboard.Children.Add(CreateDoubleAnimation(currentLayer, "Opacity", 0.0, duration, easing));
			storyboard.Children.Add(CreateDoubleAnimation(incomingTranslate, "X", 0.0, duration, easing));
			storyboard.Children.Add(CreateDoubleAnimation(incomingLayer, "Opacity", 1.0, duration, easing));
			_isSkeletonRotating = true;
			storyboard.Completed += delegate
			{
				currentTranslate.X = 0.0;
				currentLayer.Opacity = 0.0;
				incomingTranslate.X = 0.0;
				incomingLayer.Opacity = 1.0;
				_isSkeletonLayerAVisible = !_isSkeletonLayerAVisible;
				_isSkeletonRotating = false;
			};
			storyboard.Begin();
		}
	}

	private void StopNewsSkeletonEffects()
	{
		_newsSkeletonTimer?.Stop();
		_newsSkeletonShimmerStoryboard?.Stop();
	}

	private void OnNewsContentLoaded()
	{
		if (NewsSkeletonPanel == null || InfoCardContentPanel == null)
		{
			return;
		}
		StopNewsSkeletonEffects();
		Storyboard storyboard = new Storyboard();
		Duration duration = new Duration(TimeSpan.FromMilliseconds(360.0));
		CubicEase easing = new CubicEase
		{
			EasingMode = EasingMode.EaseInOut
		};
		storyboard.Children.Add(CreateDoubleAnimation(NewsSkeletonPanel, "Opacity", 0.0, duration, easing));
		storyboard.Children.Add(CreateDoubleAnimation(InfoCardContentTranslate, "Y", 0.0, duration, easing));
		if (_isInfoCardExpanded)
		{
			storyboard.Children.Add(CreateDoubleAnimation(InfoCardContentPanel, "Opacity", 1.0, duration, easing));
		}
		storyboard.Completed += delegate
		{
			NewsSkeletonPanel.Visibility = Visibility.Collapsed;
			InfoCardContentTranslate.Y = 0.0;
			if (_isInfoCardExpanded && InfoCardContentPanel != null)
			{
				InfoCardContentPanel.IsHitTestVisible = true;
				InfoCardContentPanel.Opacity = 1.0;
			}
		};
		storyboard.Begin();
	}

	private void InfoCardNewsViewport_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (!(InfoCardNewsViewport == null) && e.NewSize.Width > 0.0 && e.NewSize.Height > 0.0)
		{
			InfoCardNewsViewport.Clip = new RectangleGeometry
			{
				Rect = new Rect(0.0, 0.0, e.NewSize.Width, e.NewSize.Height)
			};
		}
	}

	private void InfoCardNavView_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
	{
		if (!(EventsTabPanel == null) && !(AnnouncementsTabPanel == null) && !(NewsTabPanel == null) && args.SelectedItem is NavigationViewItem navigationViewItem)
		{
			int num = (navigationViewItem.Tag as string) switch
			{
				"Events" => 0, 
				"Announcements" => 1, 
				"News" => 2, 
				_ => -1, 
			};
			if (num >= 0)
			{
				SwitchNewsTab(num);
			}
		}
	}

	private void SwitchNewsTab(int targetIndex)
	{
		int currentNewsTabIndex = _currentNewsTabIndex;
		if (targetIndex == currentNewsTabIndex)
		{
			return;
		}
		_newsTabTransitionStoryboard?.Stop();
		_currentNewsTabIndex = targetIndex;
		Grid targetPanel = null;
		TranslateTransform targetTranslate = null;
		for (int i = 0; i < 3; i++)
		{
			var (grid, translateTransform) = GetNewsTabParts(i);
			if (i == targetIndex)
			{
				targetPanel = grid;
				targetTranslate = translateTransform;
			}
			else
			{
				grid.Visibility = Visibility.Collapsed;
				grid.Opacity = 1.0;
				translateTransform.X = 0.0;
			}
		}
		if (targetPanel == null || targetTranslate == null)
		{
			return;
		}
		int num = ((targetIndex > currentNewsTabIndex) ? 1 : (-1));
		double num2 = InfoCardNewsViewport?.ActualWidth ?? 0.0;
		double x = Math.Min(100.0, Math.Max(num2 * 0.28, 72.0)) * (double)num;
		targetPanel.Visibility = Visibility.Visible;
		targetPanel.Opacity = 0.0;
		targetTranslate.X = x;
		Storyboard storyboard = new Storyboard();
		Duration duration = new Duration(TimeSpan.FromMilliseconds(280.0));
		Duration duration2 = new Duration(TimeSpan.FromMilliseconds(200.0));
		ExponentialEase easing = new ExponentialEase
		{
			Exponent = 5.0,
			EasingMode = EasingMode.EaseOut
		};
		CubicEase easing2 = new CubicEase
		{
			EasingMode = EasingMode.EaseOut
		};
		storyboard.Children.Add(CreateDoubleAnimation(targetTranslate, "X", 0.0, duration, easing));
		storyboard.Children.Add(CreateDoubleAnimation(targetPanel, "Opacity", 1.0, duration2, easing2));
		_newsTabTransitionStoryboard = storyboard;
		storyboard.Completed += delegate
		{
			if ((object)_newsTabTransitionStoryboard == storyboard)
			{
				targetTranslate.X = 0.0;
				targetPanel.Opacity = 1.0;
				_newsTabTransitionStoryboard = null;
			}
		};
		storyboard.Begin();
	}

	private (Grid Panel, TranslateTransform Translate) GetNewsTabParts(int index)
	{
		return index switch
		{
			0 => (Panel: EventsTabPanel, Translate: EventsListTranslate), 
			1 => (Panel: AnnouncementsTabPanel, Translate: AnnouncementsListTranslate), 
			_ => (Panel: NewsTabPanel, Translate: NewsListTranslate), 
		};
	}

	private async void RefreshTokenButton_Click(object sender, RoutedEventArgs e)
	{
		_ = 2;
		try
		{
			AccountManager accountManager = App.GetService<AccountManager>();
			AccountEntry activeAccountEntry = accountManager.GetActiveAccountEntry();
			string activeId = activeAccountEntry?.Id;
			if (activeId == null)
			{
				WeakReferenceMessenger.Default.Send(new NotificationMessage("Home_RefreshFailed".GetLocalized(), "Home_NoActiveAccount".GetLocalized(), NotificationType.Error));
				return;
			}
			FufuLauncher.Models.MiHoYo.Identity.ServerType serverType = ServerTypeExtensions.ParseServerType(activeAccountEntry.ServerType);
			Dictionary<string, string> cookies = await accountManager.LoadCookiesAsync(activeId);
			if (cookies == null || cookies.Count == 0)
			{
				WeakReferenceMessenger.Default.Send(new NotificationMessage("Home_RefreshFailed".GetLocalized(), "Home_CannotLoadCredentials".GetLocalized(), NotificationType.Error));
				return;
			}
			using TokenRefreshService tokenService = new TokenRefreshService();
			Dictionary<string, string> dictionary = await tokenService.RefreshCookieAsync(cookies, serverType, isManual: true);
			if (dictionary != null)
			{
				await accountManager.UpdateCookiesAsync(activeId, cookies, dictionary);
			}
		}
		catch (Exception)
		{
		}
	}

	private double GetIconOpacity(bool isEnabled)
	{
		if (!isEnabled)
		{
			return 0.4;
		}
		return 1.0;
	}

	private void BackgroundGridView_ItemClick(object sender, ItemClickEventArgs e)
	{
		if (e.ClickedItem is BackgroundUrlInfo parameter)
		{
			ViewModel.SelectSpecificBackgroundCommand.Execute(parameter);
			BackgroundFlyout.Hide();
		}
	}

	private void OnOpenOfficialBackgroundWindowClick(object sender, RoutedEventArgs e)
	{
		BackgroundFlyout.Hide();
		OfficialBackgroundWindow.ShowOrActivate();
	}

	private void InjectionModuleListView_ItemClick(object sender, ItemClickEventArgs e)
	{
		if (e.ClickedItem is InjectionModuleInfo parameter)
		{
			ViewModel.SelectInjectionModuleCommand.Execute(parameter);
			InjectionModuleFlyout.Hide();
		}
	}

	private async void SwitchToBilibili_Click(object sender, RoutedEventArgs e)
	{
		await PrepareAndSwitchServer(toBilibili: true);
	}

	private async void SwitchToOfficial_Click(object sender, RoutedEventArgs e)
	{
		await PrepareAndSwitchServer(toBilibili: false);
	}

	private async Task PrepareAndSwitchServer(bool toBilibili)
	{
		if (_serverSwitchInProgress)
		{
			return;
		}
		_serverSwitchInProgress = true;
		try
		{
			string text = (await App.GetService<ILocalSettingsService>().ReadSettingAsync("GameInstallationPath")) as string;
			if (!string.IsNullOrEmpty(text))
			{
				text = text.Trim('"').Trim();
				if (File.Exists(text))
				{
					text = Path.GetDirectoryName(text);
				}
			}
			if (string.IsNullOrEmpty(text) || !Directory.Exists(text))
			{
				await ShowDialog("ErrorTitle".GetLocalized(), "Home_ErrNoGamePath".GetLocalized());
				return;
			}
			if (!File.Exists(Path.Combine(text, "config.ini")))
			{
				await ShowDialog("ErrorTitle".GetLocalized(), "Home_ErrConfigNotFound".GetLocalized());
				return;
			}
			await PerformServerSwitch(text, toBilibili);
		}
		catch (Exception ex)
		{
			await ShowDialog("ErrorTitle".GetLocalized(), "Home_ErrSwitchException".GetLocalized() + ": " + ex.Message);
		}
		finally
		{
			_serverSwitchInProgress = false;
		}
	}

	private async Task PerformServerSwitch(string gameDir, bool toBilibili)
	{
		CancellationTokenSource cancellation = new CancellationTokenSource();
		try
		{
			TextBlock status = new TextBlock
			{
				TextWrapping = TextWrapping.Wrap
			};
			StackPanel stackPanel = new StackPanel
			{
				Spacing = 12.0,
				MinWidth = 320.0
			};
			stackPanel.Children.Add(status);
			stackPanel.Children.Add(new ProgressBar
			{
				IsIndeterminate = true
			});
			ContentDialog progressDialog = new ContentDialog
			{
				Title = "SwitchServerTitle".GetLocalized(),
				Content = stackPanel,
				CloseButtonText = "CancelBtn".GetLocalized(),
				XamlRoot = base.XamlRoot
			};
			progressDialog.CloseButtonClick += delegate(ContentDialog _, ContentDialogButtonClickEventArgs args)
			{
				args.Cancel = true;
				progressDialog.CloseButtonText = string.Empty;
				cancellation.Cancel();
			};
			bool canClose = false;
			progressDialog.Closing += delegate(ContentDialog _, ContentDialogClosingEventArgs args)
			{
				if (!canClose)
				{
					args.Cancel = true;
					cancellation.Cancel();
				}
			};
			IAsyncOperation<ContentDialogResult> dialogOperation = progressDialog.ShowAsync();
			Exception failure = null;
			try
			{
				GameServerScheme scheme = (toBilibili ? GameServerScheme.FromPreset("Bili") : GameServerScheme.FromPreset("CN"));
				await Task.Run(() => App.GetService<GameChannelSdkService>().SwitchSchemeAsync(gameDir, scheme, delegate(string message)
				{
					base.DispatcherQueue.TryEnqueue(delegate
					{
						status.Text = message;
					});
				}, cancellation.Token));
			}
			catch (Exception ex)
			{
				failure = ex;
			}
			finally
			{
				canClose = true;
				progressDialog.Hide();
				await dialogOperation;
			}
			if (!(failure is OperationCanceledException))
			{
				if (failure != null)
				{
					await ShowDialog("Home_SwitchFailed".GetLocalized(), failure.Message);
					return;
				}
				string arg = (toBilibili ? "Home_BilibiliServer".GetLocalized() : "Home_OfficialServer".GetLocalized());
				string arg2 = (toBilibili ? "Home_Deployed".GetLocalized() : "Home_Cleaned".GetLocalized());
				ViewModel.RefreshGameUpdateAsync();
				await ShowDialog("Home_SwitchSuccess".GetLocalized(), string.Format("Home_SwitchedTo_Format".GetLocalized(), arg, arg2));
			}
		}
		finally
		{
			if (cancellation != null)
			{
				((IDisposable)cancellation).Dispose();
			}
		}
	}

	private async Task ShowDialog(string title, string content)
	{
		await new ContentDialog
		{
			Title = title,
			Content = content,
			CloseButtonText = "OkBtn".GetLocalized(),
			XamlRoot = base.XamlRoot
		}.ShowAsync();
	}

	private async void OnWidgetSettingsClick(object sender, RoutedEventArgs e)
	{
		if (App.MainWindow is MainWindow mainWindow)
		{
			await mainWindow.NavigateToSettingsPageAsync();
		}
	}

	private void OnToggleWidgetFlyoutModeClick(object sender, RoutedEventArgs e)
	{
		_isWidgetFlyoutEnabled = !_isWidgetFlyoutEnabled;
		WidgetEyeIcon.Glyph = (_isWidgetFlyoutEnabled ? "\ue8cb" : "\ue890");
		ToolTipService.SetToolTip(BtnWidgetGacha, _isWidgetFlyoutEnabled ? "Home_GachaTooltip".GetLocalized() : "Home_WidgetGacha".GetLocalized());
		ToolTipService.SetToolTip(BtnWidgetAchievement, _isWidgetFlyoutEnabled ? "Home_AchievementTooltip".GetLocalized() : "Home_WidgetAchievement".GetLocalized());
		ToolTipService.SetToolTip(BtnWidgetInventory, _isWidgetFlyoutEnabled ? "Home_InventoryTooltip".GetLocalized() : "Home_WidgetInventory".GetLocalized());
		ToolTipService.SetToolTip(BtnWidgetPlayerRole, _isWidgetFlyoutEnabled ? "Home_PlayerRoleTooltip".GetLocalized() : "Home_WidgetPlayerRole".GetLocalized());
		ToolTipService.SetToolTip(BtnWidgetDailyNote, _isWidgetFlyoutEnabled ? "Home_NotesTooltip".GetLocalized() : "Home_WidgetNotes".GetLocalized());
		ToolTipService.SetToolTip(BtnWidgetVideo, _isWidgetFlyoutEnabled ? "Home_VideoTooltip".GetLocalized() : "Home_WidgetVideo".GetLocalized());
		ToolTipService.SetToolTip(BtnWidgetBBS, _isWidgetFlyoutEnabled ? "Home_BBSTooltip".GetLocalized() : "Home_WidgetBBS".GetLocalized());
	}

	private void WidgetButton_PointerExited(object sender, PointerRoutedEventArgs e)
	{
		if (sender is FrameworkElement frameworkElement && _cachedToolTips.TryGetValue(frameworkElement, out object value))
		{
			ToolTipService.SetToolTip(frameworkElement, value);
			_cachedToolTips.Remove(frameworkElement);
		}
	}

	private async void OpenCheckinSettings_Click(object sender, RoutedEventArgs e)
	{
		if (App.MainWindow is MainWindow mainWindow)
		{
			await mainWindow.NavigateToSettingsPageAsync();
		}
	}

	private void OnOpenGachaAnalysisClick(object sender, RoutedEventArgs e)
	{
		new GachaAnalysisWindow().Activate();
	}

	private void OnOpenAchievementsClick(object sender, RoutedEventArgs e)
	{
		new AchievementWindow().Activate();
	}

	private void OnOpenInventoryClick(object sender, RoutedEventArgs e)
	{
		new InventoryWindow().Activate();
	}

	private void OnOpenPlayerRolesClick(object sender, RoutedEventArgs e)
	{
		new PlayerInfoWindow().Activate();
	}

	private void OnOpenDailyNoteClick(object sender, RoutedEventArgs e)
	{
		new DailyNoteWindow().Activate();
	}

	private async void BBSButton_Click(object sender, RoutedEventArgs e)
	{
		if (await new ContentDialog
		{
			Title = "Home_BBSSecurityTitle".GetLocalized(),
			Content = "Home_BBSSecurityMessage".GetLocalized(),
			PrimaryButtonText = "Home_BBSConfirm".GetLocalized(),
			CloseButtonText = "CancelBtn".GetLocalized(),
			DefaultButton = ContentDialogButton.Close,
			XamlRoot = base.XamlRoot
		}.ShowAsync() == ContentDialogResult.Primary)
		{
			new BBSWindow().Activate();
		}
	}

	private void OnOpenVideoResourcesClick(object sender, RoutedEventArgs e)
	{
		new VideoResourcesWindow().Activate();
	}

	private void OpenCheckinCalendar_Click(object sender, RoutedEventArgs e)
	{
		new CheckinCalendarWindow().Activate();
	}

	public MainPage()
	{
		ViewModel = App.GetService<MainViewModel>();
		base.DataContext = ViewModel;
		InitializeComponent();
		ViewModel.PropertyChanged += ViewModel_PropertyChanged;
		base.Loaded += delegate
		{
			LaunchButtonOverlayBorder.Opacity = (ViewModel.IsGameRunning ? 0.0 : 1.0);
		};
		ViewModel.InfoCardToggledRequested += OnInfoCardToggledRequested;
		OpenLinkCommand = new XamlUICommand();
		OpenLinkCommand.ExecuteRequested += delegate(XamlUICommand sender, ExecuteRequestedEventArgs args)
		{
			if (args.Parameter is string url)
			{
				OpenLink(url);
			}
		};
	}

	protected override void OnNavigatedTo(NavigationEventArgs e)
	{
		base.OnNavigatedTo(e);
		if (_isInitialized)
		{
			ViewModel.OnPageReturnedAsync();
		}
	}

	private async void Page_Loaded(object sender, RoutedEventArgs e)
	{
		EntranceStoryboard.Begin();
		InitializeBannerDisplay();
		SyncDailyNoteState();
		SyncCheckinState();
		InitializeNewsSkeleton();
		if (!_isInitialized)
		{
			object obj = await App.GetService<ILocalSettingsService>().ReadSettingAsync("UserAgreementAccepted");
			if (obj != null && Convert.ToBoolean(obj))
			{
				await ViewModel.InitializeAsync();
				_isInitialized = true;
			}
		}
	}

	private void ViewModel_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "IsGameRunning")
		{
			AnimateLaunchButtonOverlay(ViewModel.IsGameRunning ? 0.0 : 1.0);
		}
		else if (e.PropertyName == "CurrentBanner")
		{
			base.DispatcherQueue.TryEnqueue(delegate
			{
				TransitionToBanner(ViewModel.CurrentBanner);
			});
		}
		else if (e.PropertyName == "IsDailyNoteLoaded")
		{
			if (base.DispatcherQueue.HasThreadAccess)
			{
				UpdateDailyNoteVisualState();
			}
			else
			{
				base.DispatcherQueue.TryEnqueue(UpdateDailyNoteVisualState);
			}
		}
		else if (e.PropertyName == "IsCheckinLoaded")
		{
			base.DispatcherQueue.TryEnqueue(delegate
			{
				AnimateCheckinTransition(ViewModel.IsCheckinLoaded);
			});
		}
		else if (e.PropertyName == "IsNewsLoaded")
		{
			base.DispatcherQueue.TryEnqueue(OnNewsContentLoaded);
		}
	}

	private async void OpenLink(string url)
	{
		if (!string.IsNullOrEmpty(url))
		{
			try
			{
				await Launcher.LaunchUriAsync(new Uri(url));
			}
			catch (Exception)
			{
			}
		}
	}

	private static DoubleAnimation CreateDoubleAnimation(DependencyObject target, string property, double to, Duration duration, EasingFunctionBase easing)
	{
		DoubleAnimation obj = new DoubleAnimation
		{
			To = to,
			Duration = duration,
			EasingFunction = easing,
			EnableDependentAnimation = true
		};
		Storyboard.SetTarget(obj, target);
		Storyboard.SetTargetProperty(obj, property);
		return obj;
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Pages/MainPage.xaml");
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
			MainPageRoot = target.As<Page>();
			MainPageRoot.Loaded += Page_Loaded;
			break;
		case 2:
			EntranceStoryboard = target.As<Storyboard>();
			break;
		case 3:
			ExitStoryboard = target.As<Storyboard>();
			break;
		case 5:
			RootLayoutGrid = target.As<Grid>();
			break;
		case 6:
			RootLayoutScale = target.As<ScaleTransform>();
			break;
		case 7:
			CopyrightText = target.As<TextBlock>();
			CopyrightText.PointerEntered += Copyright_PointerEntered;
			CopyrightText.PointerExited += Copyright_PointerExited;
			break;
		case 8:
			PredownloadButton = target.As<Button>();
			break;
		case 9:
			LaunchButton = target.As<Button>();
			LaunchButton.PointerEntered += LaunchButton_PointerEntered;
			LaunchButton.PointerExited += LaunchButton_PointerExited;
			break;
		case 10:
			target.As<MenuFlyoutItem>().Click += SwitchToBilibili_Click;
			break;
		case 11:
			target.As<MenuFlyoutItem>().Click += SwitchToOfficial_Click;
			break;
		case 12:
			LaunchButtonHoverLayer = target.As<Border>();
			break;
		case 13:
			LaunchButtonOverlayBorder = target.As<Border>();
			break;
		case 27:
			BtnWidgetGacha = target.As<Button>();
			BtnWidgetGacha.Click += OnOpenGachaAnalysisClick;
			break;
		case 28:
			BtnWidgetAchievement = target.As<Button>();
			BtnWidgetAchievement.Click += OnOpenAchievementsClick;
			break;
		case 29:
			BtnWidgetInventory = target.As<Button>();
			BtnWidgetInventory.Click += OnOpenInventoryClick;
			break;
		case 30:
			BtnWidgetPlayerRole = target.As<Button>();
			BtnWidgetPlayerRole.Click += OnOpenPlayerRolesClick;
			break;
		case 31:
			BtnWidgetDailyNote = target.As<Button>();
			BtnWidgetDailyNote.Click += OnOpenDailyNoteClick;
			break;
		case 32:
			BtnWidgetVideo = target.As<Button>();
			BtnWidgetVideo.Click += OnOpenVideoResourcesClick;
			break;
		case 33:
			BtnWidgetBBS = target.As<Button>();
			BtnWidgetBBS.Click += BBSButton_Click;
			break;
		case 34:
			target.As<Button>().Click += OnWidgetSettingsClick;
			break;
		case 35:
			target.As<Button>().Click += OnWidgetSettingsClick;
			break;
		case 36:
			WidgetEyeButton = target.As<Button>();
			WidgetEyeButton.Click += OnToggleWidgetFlyoutModeClick;
			break;
		case 37:
			WidgetEyeIcon = target.As<FontIcon>();
			break;
		case 46:
		{
			Button button = target.As<Button>();
			button.PointerEntered += ScreenshotButton_PointerEntered;
			button.PointerExited += ScreenshotButton_PointerExited;
			break;
		}
		case 47:
			InjectionModuleFlyout = target.As<Flyout>();
			break;
		case 48:
			target.As<ListView>().ItemClick += InjectionModuleListView_ItemClick;
			break;
		case 54:
			BackgroundFlyout = target.As<Flyout>();
			break;
		case 55:
			target.As<GridView>().ItemClick += BackgroundGridView_ItemClick;
			break;
		case 56:
			target.As<Button>().Click += OnOpenOfficialBackgroundWindowClick;
			break;
		case 62:
			InfoCardContainer = target.As<Grid>();
			InfoCardContainer.PointerEntered += InfoCard_PointerEntered;
			InfoCardContainer.PointerExited += InfoCard_PointerExited;
			break;
		case 65:
			DailyNoteCardGrid = target.As<Grid>();
			break;
		case 66:
			DailyNoteEmptyText = target.As<TextBlock>();
			break;
		case 67:
			DailyNoteDataPanel = target.As<StackPanel>();
			break;
		case 87:
			target.As<Button>().Click += RefreshDailyNoteButton_Click;
			break;
		case 88:
			CheckinCardGrid = target.As<Grid>();
			break;
		case 89:
			CheckinRefreshButton = target.As<Button>();
			CheckinRefreshButton.Click += RefreshTokenButton_Click;
			break;
		case 90:
			target.As<Button>().SizeChanged += CheckinButton_SizeChanged;
			break;
		case 91:
			CheckinEmptyText = target.As<TextBlock>();
			break;
		case 92:
			CheckinDataPanel = target.As<Grid>();
			break;
		case 93:
			target.As<Button>().Click += OpenCheckinCalendar_Click;
			break;
		case 94:
			target.As<Button>().Click += OpenCheckinSettings_Click;
			break;
		case 95:
			InfoCardGrid = target.As<Grid>();
			break;
		case 96:
			BannerImageArea = target.As<Grid>();
			BannerImageArea.SizeChanged += BannerImageArea_SizeChanged;
			break;
		case 97:
			InfoCardContentPanel = target.As<Grid>();
			break;
		case 98:
			NewsSkeletonPanel = target.As<Grid>();
			break;
		case 99:
			SkeletonLayerA = target.As<StackPanel>();
			break;
		case 100:
			SkeletonLayerB = target.As<StackPanel>();
			break;
		case 101:
			SkeletonLayerBTranslate = target.As<TranslateTransform>();
			break;
		case 102:
			SkeletonRowB1 = target.As<Grid>();
			break;
		case 103:
			SkeletonRowB2 = target.As<Grid>();
			break;
		case 104:
			SkeletonRowB3 = target.As<Grid>();
			break;
		case 105:
			SkeletonRowB4 = target.As<Grid>();
			break;
		case 106:
			SkeletonLayerATranslate = target.As<TranslateTransform>();
			break;
		case 107:
			SkeletonRowA1 = target.As<Grid>();
			break;
		case 108:
			SkeletonRowA2 = target.As<Grid>();
			break;
		case 109:
			SkeletonRowA3 = target.As<Grid>();
			break;
		case 110:
			SkeletonRowA4 = target.As<Grid>();
			break;
		case 111:
			InfoCardContentTranslate = target.As<TranslateTransform>();
			break;
		case 112:
			InfoCardNavView = target.As<NavigationView>();
			InfoCardNavView.SelectionChanged += InfoCardNavView_SelectionChanged;
			break;
		case 113:
			InfoCardNewsViewport = target.As<Grid>();
			InfoCardNewsViewport.SizeChanged += InfoCardNewsViewport_SizeChanged;
			break;
		case 114:
			EventsTabPanel = target.As<Grid>();
			break;
		case 115:
			AnnouncementsTabPanel = target.As<Grid>();
			break;
		case 116:
			NewsTabPanel = target.As<Grid>();
			break;
		case 117:
			NewsListTranslate = target.As<TranslateTransform>();
			break;
		case 118:
			NewsListView = target.As<ListView>();
			break;
		case 120:
			AnnouncementsListTranslate = target.As<TranslateTransform>();
			break;
		case 121:
			AnnouncementsListView = target.As<ListView>();
			break;
		case 123:
			EventsListTranslate = target.As<TranslateTransform>();
			break;
		case 124:
			EventsListView = target.As<ListView>();
			break;
		case 126:
			BannerViewport = target.As<Grid>();
			BannerViewport.PointerCanceled += BannerViewport_PointerCanceled;
			BannerViewport.PointerExited += BannerViewport_PointerCanceled;
			BannerViewport.PointerPressed += BannerViewport_PointerPressed;
			BannerViewport.PointerReleased += BannerViewport_PointerReleased;
			break;
		case 127:
			BannerCurrentLayer = target.As<Grid>();
			break;
		case 128:
			BannerIncomingLayer = target.As<Grid>();
			break;
		case 129:
			BannerPrevButton = target.As<Button>();
			BannerPrevButton.Click += BannerPrev_Click;
			break;
		case 130:
			BannerNextButton = target.As<Button>();
			BannerNextButton.Click += BannerNext_Click;
			break;
		case 131:
			InfoExpandButton = target.As<Button>();
			break;
		case 133:
			BannerIncomingTranslate = target.As<TranslateTransform>();
			break;
		case 134:
			BannerIncomingImage = target.As<Image>();
			BannerIncomingImage.ImageFailed += BannerImage_ImageFailed;
			BannerIncomingImage.ImageOpened += BannerImage_ImageOpened;
			break;
		case 135:
			BannerIncomingPlaceholder = target.As<Grid>();
			break;
		case 136:
			BannerIncomingScale = target.As<ScaleTransform>();
			break;
		case 137:
			BannerCurrentTranslate = target.As<TranslateTransform>();
			break;
		case 138:
			BannerCurrentImage = target.As<Image>();
			BannerCurrentImage.ImageFailed += BannerImage_ImageFailed;
			BannerCurrentImage.ImageOpened += BannerImage_ImageOpened;
			break;
		case 139:
			BannerCurrentPlaceholder = target.As<Grid>();
			break;
		case 140:
			target.As<Button>().Click += BannerButton_Click;
			break;
		case 141:
			BannerCurrentScale = target.As<ScaleTransform>();
			break;
		}
		_contentLoaded = true;
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public IComponentConnector GetBindingConnector(int connectionId, object target)
	{
		IComponentConnector result = null;
		switch (connectionId)
		{
		case 1:
		{
			Page obj = (Page)target;
			MainPage_obj1_Bindings mainPage_obj1_Bindings = new MainPage_obj1_Bindings();
			result = mainPage_obj1_Bindings;
			mainPage_obj1_Bindings.SetDataRoot(this);
			mainPage_obj1_Bindings.SetConverterLookupRoot(this);
			Bindings = mainPage_obj1_Bindings;
			obj.Loading += mainPage_obj1_Bindings.Loading;
			break;
		}
		case 22:
		{
			Grid grid3 = (Grid)target;
			MainPage_obj22_Bindings mainPage_obj22_Bindings = new MainPage_obj22_Bindings();
			result = mainPage_obj22_Bindings;
			mainPage_obj22_Bindings.SetDataRoot(grid3.DataContext);
			mainPage_obj22_Bindings.SetConverterLookupRoot(this);
			grid3.DataContextChanged += mainPage_obj22_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(grid3, mainPage_obj22_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(grid3, mainPage_obj22_Bindings);
			break;
		}
		case 50:
		{
			Grid grid2 = (Grid)target;
			MainPage_obj50_Bindings mainPage_obj50_Bindings = new MainPage_obj50_Bindings();
			result = mainPage_obj50_Bindings;
			mainPage_obj50_Bindings.SetDataRoot(grid2.DataContext);
			grid2.DataContextChanged += mainPage_obj50_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(grid2, mainPage_obj50_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(grid2, mainPage_obj50_Bindings);
			break;
		}
		case 58:
		{
			Grid grid = (Grid)target;
			MainPage_obj58_Bindings mainPage_obj58_Bindings = new MainPage_obj58_Bindings();
			result = mainPage_obj58_Bindings;
			mainPage_obj58_Bindings.SetDataRoot(grid.DataContext);
			grid.DataContextChanged += mainPage_obj58_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(grid, mainPage_obj58_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(grid, mainPage_obj58_Bindings);
			break;
		}
		}
		return result;
	}
}
