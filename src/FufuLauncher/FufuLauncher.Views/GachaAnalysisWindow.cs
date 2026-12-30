using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading.Tasks;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Controls;
using FufuLauncher.Helpers;
using FufuLauncher.Models;
using FufuLauncher.Services;
using FufuLauncher.ViewModels;
using Microsoft.UI;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Media.Imaging;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using Windows.ApplicationModel.DataTransfer;
using Windows.Foundation;
using Windows.Graphics.Imaging;
using Windows.Storage.Pickers;
using Windows.Storage.Streams;
using Windows.UI;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
public sealed class GachaAnalysisWindow : Window, IComponentConnector
{
	private sealed class GachaUploadSourceOption
	{
		public string Label { get; init; } = string.Empty;

		public List<string> Uids { get; init; } = new List<string>();

		public string SuggestedSlot { get; init; } = string.Empty;
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private interface IGachaAnalysisWindow_Bindings
	{
		void Initialize();

		void Update();

		void StopTracking();

		void DisconnectUnloadedObject(int connectionId);
	}

	private interface IGachaAnalysisWindow_BindingsScopeConnector
	{
		WeakReference Parent { get; set; }

		bool ContainsElement(int connectionId);

		void RegisterForElementConnection(int connectionId, IComponentConnector connector);
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	private static class XamlBindingSetters
	{
		public static void Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(ItemsControl obj, object value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = XamlBindingHelper.ConvertValue(typeof(object), targetNullValue);
			}
			obj.ItemsSource = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_Primitives_Selector_SelectedItem(Selector obj, object value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = XamlBindingHelper.ConvertValue(typeof(object), targetNullValue);
			}
			obj.SelectedItem = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_Image_Source(Image obj, ImageSource value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = (ImageSource)XamlBindingHelper.ConvertValue(typeof(ImageSource), targetNullValue);
			}
			obj.Source = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(TextBlock obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.Text = value ?? string.Empty;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(ButtonBase obj, ICommand value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = (ICommand)XamlBindingHelper.ConvertValue(typeof(ICommand), targetNullValue);
			}
			obj.Command = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(Control obj, bool value)
		{
			obj.IsEnabled = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(ToggleButton obj, bool? value, string targetNullValue)
		{
			if (!value.HasValue && targetNullValue != null)
			{
				value = (bool)XamlBindingHelper.ConvertValue(typeof(bool), targetNullValue);
			}
			obj.IsChecked = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_ProgressRing_IsActive(ProgressRing obj, bool value)
		{
			obj.IsActive = value;
		}

		public static void Set_Microsoft_UI_Xaml_Documents_Run_Text(Run obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.Text = value ?? string.Empty;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_ToolTipService_ToolTip(DependencyObject obj, object value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = XamlBindingHelper.ConvertValue(typeof(object), targetNullValue);
			}
			ToolTipService.SetToolTip(obj, value);
		}

		public static void Set_Microsoft_UI_Xaml_Controls_MenuFlyoutItem_Command(MenuFlyoutItem obj, ICommand value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = (ICommand)XamlBindingHelper.ConvertValue(typeof(ICommand), targetNullValue);
			}
			obj.Command = value;
		}

		public static void Set_FufuLauncher_Controls_ItemRarityBackground_Rarity(ItemRarityBackground obj, int value)
		{
			obj.Rarity = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_Primitives_RangeBase_Maximum(RangeBase obj, double value)
		{
			obj.Maximum = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_Primitives_RangeBase_Value(RangeBase obj, double value)
		{
			obj.Value = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_Control_Foreground(Control obj, Brush value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = (Brush)XamlBindingHelper.ConvertValue(typeof(Brush), targetNullValue);
			}
			obj.Foreground = value;
		}

		public static void Set_Microsoft_UI_Xaml_FrameworkElement_Width(FrameworkElement obj, double value)
		{
			obj.Width = value;
		}

		public static void Set_Microsoft_UI_Xaml_FrameworkElement_Height(FrameworkElement obj, double value)
		{
			obj.Height = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_FontIcon_Glyph(FontIcon obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.Glyph = value ?? string.Empty;
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class GachaAnalysisWindow_obj4_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IGachaAnalysisWindow_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class GachaAnalysisWindow_obj4_BindingsTracking
		{
			private WeakReference<GachaAnalysisWindow_obj4_Bindings> weakRefToBindingObj;

			public GachaAnalysisWindow_obj4_BindingsTracking(GachaAnalysisWindow_obj4_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<GachaAnalysisWindow_obj4_Bindings>(obj);
			}

			public GachaAnalysisWindow_obj4_Bindings TryGetBindingObject()
			{
				GachaAnalysisWindow_obj4_Bindings target = null;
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
				GachaAnalysisWindow_obj4_Bindings gachaAnalysisWindow_obj4_Bindings = TryGetBindingObject();
				if (gachaAnalysisWindow_obj4_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				GachaDisplayItem gachaDisplayItem = sender as GachaDisplayItem;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (gachaDisplayItem != null)
					{
						gachaAnalysisWindow_obj4_Bindings.Update_Rank(gachaDisplayItem.Rank, 1073741824);
					}
				}
				else if (propertyName == "Rank" && gachaDisplayItem != null)
				{
					gachaAnalysisWindow_obj4_Bindings.Update_Rank(gachaDisplayItem.Rank, 1073741824);
				}
			}

			public void UpdateChildListeners_(GachaDisplayItem obj)
			{
				GachaAnalysisWindow_obj4_Bindings gachaAnalysisWindow_obj4_Bindings = TryGetBindingObject();
				if (gachaAnalysisWindow_obj4_Bindings != null)
				{
					if (gachaAnalysisWindow_obj4_Bindings.dataRoot != null)
					{
						((INotifyPropertyChanged)gachaAnalysisWindow_obj4_Bindings.dataRoot).PropertyChanged -= PropertyChanged_;
					}
					if (obj != null)
					{
						gachaAnalysisWindow_obj4_Bindings.dataRoot = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_;
					}
				}
			}
		}

		private GachaDisplayItem dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj4;

		private ItemRarityBackground obj6;

		private TextBlock obj7;

		private ProgressBar obj8;

		private TextBlock obj9;

		private TextBlock obj10;

		private GachaAnalysisWindow_obj4_BindingsTracking bindingsTracking;

		public GachaAnalysisWindow_obj4_Bindings()
		{
			bindingsTracking = new GachaAnalysisWindow_obj4_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 4:
				obj4 = new WeakReference(target.As<Grid>());
				break;
			case 6:
				obj6 = target.As<ItemRarityBackground>();
				break;
			case 7:
				obj7 = target.As<TextBlock>();
				break;
			case 8:
				obj8 = target.As<ProgressBar>();
				break;
			case 9:
				obj9 = target.As<TextBlock>();
				break;
			case 10:
				obj10 = target.As<TextBlock>();
				break;
			case 5:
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
					Grid grid = obj4.Target as Grid;
					if (grid != null)
					{
						grid.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<GachaDisplayItem>(), 1 << phase);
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
				dataRoot = newDataRoot.As<GachaDisplayItem>();
				return true;
			}
			return false;
		}

		private void Update_(GachaDisplayItem obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_(obj);
			if (obj != null)
			{
				if ((phase & -1073741823) != 0)
				{
					Update_Rank(obj.Rank, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_Name(obj.Name, phase);
					Update_PityMaximum(obj.PityMaximum, phase);
					Update_Count(obj.Count, phase);
					Update_ProgressBarColor(obj.ProgressBarColor, phase);
					Update_Time(obj.Time, phase);
				}
			}
		}

		private void Update_Rank(int obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_FufuLauncher_Controls_ItemRarityBackground_Rarity(obj6, obj);
			}
		}

		private void Update_Name(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj7, obj, null);
			}
		}

		private void Update_PityMaximum(int obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_RangeBase_Maximum(obj8, obj);
			}
		}

		private void Update_Count(int obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_RangeBase_Value(obj8, obj);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj10, obj.ToString(), null);
			}
		}

		private void Update_ProgressBarColor(SolidColorBrush obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_Foreground(obj8, obj, null);
			}
		}

		private void Update_Time(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj9, obj, null);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class GachaAnalysisWindow_obj12_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IGachaAnalysisWindow_Bindings
	{
		private GachaPieSlice dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj12;

		private TextBlock obj13;

		private TextBlock obj14;

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 12:
				obj12 = new WeakReference(target.As<Grid>());
				break;
			case 13:
				obj13 = target.As<TextBlock>();
				break;
			case 14:
				obj14 = target.As<TextBlock>();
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
					Grid grid = obj12.Target as Grid;
					if (grid != null)
					{
						grid.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<GachaPieSlice>(), 1 << phase);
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
				dataRoot = newDataRoot.As<GachaPieSlice>();
				return true;
			}
			return false;
		}

		private void Update_(GachaPieSlice obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_Label(obj.Label, phase);
				Update_DisplayValue(obj.DisplayValue, phase);
			}
		}

		private void Update_Label(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj13, obj, null);
			}
		}

		private void Update_DisplayValue(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj14, obj, null);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class GachaAnalysisWindow_obj18_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IGachaAnalysisWindow_Bindings
	{
		private GachaChartPoint dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj18;

		private TextBlock obj19;

		private TextBlock obj20;

		private TextBlock obj21;

		private Border obj22;

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 18:
				obj18 = new WeakReference(target.As<Grid>());
				break;
			case 19:
				obj19 = target.As<TextBlock>();
				break;
			case 20:
				obj20 = target.As<TextBlock>();
				break;
			case 21:
				obj21 = target.As<TextBlock>();
				break;
			case 22:
				obj22 = target.As<Border>();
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
					Grid grid = obj18.Target as Grid;
					if (grid != null)
					{
						grid.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<GachaChartPoint>(), 1 << phase);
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
				dataRoot = newDataRoot.As<GachaChartPoint>();
				return true;
			}
			return false;
		}

		private void Update_(GachaChartPoint obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_DisplayValue(obj.DisplayValue, phase);
				Update_Label(obj.Label, phase);
				Update_SubLabel(obj.SubLabel, phase);
				Update_BarWidth(obj.BarWidth, phase);
				Update_BarHeight(obj.BarHeight, phase);
			}
		}

		private void Update_DisplayValue(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj19, obj, null);
			}
		}

		private void Update_Label(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj20, obj, null);
			}
		}

		private void Update_SubLabel(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj21, obj, null);
			}
		}

		private void Update_BarWidth(double obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_FrameworkElement_Width(obj22, obj);
			}
		}

		private void Update_BarHeight(double obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_FrameworkElement_Height(obj22, obj);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class GachaAnalysisWindow_obj24_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IGachaAnalysisWindow_Bindings
	{
		private GachaKpiItem dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj24;

		private TextBlock obj25;

		private TextBlock obj26;

		private TextBlock obj27;

		private FontIcon obj28;

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 24:
				obj24 = new WeakReference(target.As<Border>());
				break;
			case 25:
				obj25 = target.As<TextBlock>();
				break;
			case 26:
				obj26 = target.As<TextBlock>();
				break;
			case 27:
				obj27 = target.As<TextBlock>();
				break;
			case 28:
				obj28 = target.As<FontIcon>();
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
					Border border = obj24.Target as Border;
					if (border != null)
					{
						border.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<GachaKpiItem>(), 1 << phase);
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
				dataRoot = newDataRoot.As<GachaKpiItem>();
				return true;
			}
			return false;
		}

		private void Update_(GachaKpiItem obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_Label(obj.Label, phase);
				Update_Value(obj.Value, phase);
				Update_Hint(obj.Hint, phase);
				Update_Glyph(obj.Glyph, phase);
			}
		}

		private void Update_Label(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj25, obj, null);
			}
		}

		private void Update_Value(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj26, obj, null);
			}
		}

		private void Update_Hint(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj27, obj, null);
			}
		}

		private void Update_Glyph(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_FontIcon_Glyph(obj28, obj, null);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class GachaAnalysisWindow_obj30_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IGachaAnalysisWindow_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class GachaAnalysisWindow_obj30_BindingsTracking
		{
			private WeakReference<GachaAnalysisWindow_obj30_Bindings> weakRefToBindingObj;

			public GachaAnalysisWindow_obj30_BindingsTracking(GachaAnalysisWindow_obj30_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<GachaAnalysisWindow_obj30_Bindings>(obj);
			}

			public GachaAnalysisWindow_obj30_Bindings TryGetBindingObject()
			{
				GachaAnalysisWindow_obj30_Bindings target = null;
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
				GachaAnalysisWindow_obj30_Bindings gachaAnalysisWindow_obj30_Bindings = TryGetBindingObject();
				if (gachaAnalysisWindow_obj30_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				GachaDisplayItem gachaDisplayItem = sender as GachaDisplayItem;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (gachaDisplayItem != null)
					{
						gachaAnalysisWindow_obj30_Bindings.Update_Rank(gachaDisplayItem.Rank, 1073741824);
					}
				}
				else if (propertyName == "Rank" && gachaDisplayItem != null)
				{
					gachaAnalysisWindow_obj30_Bindings.Update_Rank(gachaDisplayItem.Rank, 1073741824);
				}
			}

			public void UpdateChildListeners_(GachaDisplayItem obj)
			{
				GachaAnalysisWindow_obj30_Bindings gachaAnalysisWindow_obj30_Bindings = TryGetBindingObject();
				if (gachaAnalysisWindow_obj30_Bindings != null)
				{
					if (gachaAnalysisWindow_obj30_Bindings.dataRoot != null)
					{
						((INotifyPropertyChanged)gachaAnalysisWindow_obj30_Bindings.dataRoot).PropertyChanged -= PropertyChanged_;
					}
					if (obj != null)
					{
						gachaAnalysisWindow_obj30_Bindings.dataRoot = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_;
					}
				}
			}
		}

		private GachaDisplayItem dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj30;

		private ItemRarityBackground obj31;

		private ProgressBar obj32;

		private TextBlock obj33;

		private TextBlock obj34;

		private TextBlock obj35;

		private GachaAnalysisWindow_obj30_BindingsTracking bindingsTracking;

		public GachaAnalysisWindow_obj30_Bindings()
		{
			bindingsTracking = new GachaAnalysisWindow_obj30_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 30:
				obj30 = new WeakReference(target.As<Grid>());
				break;
			case 31:
				obj31 = target.As<ItemRarityBackground>();
				break;
			case 32:
				obj32 = target.As<ProgressBar>();
				break;
			case 33:
				obj33 = target.As<TextBlock>();
				break;
			case 34:
				obj34 = target.As<TextBlock>();
				break;
			case 35:
				obj35 = target.As<TextBlock>();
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
					Grid grid = obj30.Target as Grid;
					if (grid != null)
					{
						grid.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<GachaDisplayItem>(), 1 << phase);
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
				dataRoot = newDataRoot.As<GachaDisplayItem>();
				return true;
			}
			return false;
		}

		private void Update_(GachaDisplayItem obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_(obj);
			if (obj != null)
			{
				if ((phase & -1073741823) != 0)
				{
					Update_Rank(obj.Rank, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_PityMaximum(obj.PityMaximum, phase);
					Update_Count(obj.Count, phase);
					Update_ProgressBarColor(obj.ProgressBarColor, phase);
					Update_Time(obj.Time, phase);
					Update_Name(obj.Name, phase);
				}
			}
		}

		private void Update_Rank(int obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_FufuLauncher_Controls_ItemRarityBackground_Rarity(obj31, obj);
			}
		}

		private void Update_PityMaximum(int obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_RangeBase_Maximum(obj32, obj);
			}
		}

		private void Update_Count(int obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_RangeBase_Value(obj32, obj);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj35, obj.ToString(), null);
			}
		}

		private void Update_ProgressBarColor(SolidColorBrush obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_Foreground(obj32, obj, null);
			}
		}

		private void Update_Time(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj33, obj, null);
			}
		}

		private void Update_Name(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj34, obj, null);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class GachaAnalysisWindow_obj56_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IGachaAnalysisWindow_Bindings
	{
		private GachaHistoryPoolDisplayItem dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj56;

		private ItemsControl obj57;

		private TextBlock obj58;

		private TextBlock obj59;

		private TextBlock obj60;

		private TextBlock obj61;

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 56:
				obj56 = new WeakReference(target.As<Grid>());
				break;
			case 57:
				obj57 = target.As<ItemsControl>();
				break;
			case 58:
				obj58 = target.As<TextBlock>();
				break;
			case 59:
				obj59 = target.As<TextBlock>();
				break;
			case 60:
				obj60 = target.As<TextBlock>();
				break;
			case 61:
				obj61 = target.As<TextBlock>();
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
					Grid grid = obj56.Target as Grid;
					if (grid != null)
					{
						grid.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<GachaHistoryPoolDisplayItem>(), 1 << phase);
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
				dataRoot = newDataRoot.As<GachaHistoryPoolDisplayItem>();
				return true;
			}
			return false;
		}

		private void Update_(GachaHistoryPoolDisplayItem obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_FeaturedItems(obj.FeaturedItems, phase);
				Update_Period(obj.Period, phase);
				Update_TotalPulls(obj.TotalPulls, phase);
				Update_Version(obj.Version, phase);
				Update_Name(obj.Name, phase);
			}
		}

		private void Update_FeaturedItems(IReadOnlyList<GachaHistoryItemDisplayItem> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj57, obj, null);
			}
		}

		private void Update_Period(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj58, obj, null);
			}
		}

		private void Update_TotalPulls(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj59, obj, null);
			}
		}

		private void Update_Version(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj60, obj, null);
			}
		}

		private void Update_Name(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj61, obj, null);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class GachaAnalysisWindow_obj130_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IGachaAnalysisWindow_Bindings
	{
		private ScrapedMetadata dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj130;

		private TextBlock obj131;

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 130:
				obj130 = new WeakReference(target.As<Grid>());
				break;
			case 131:
				obj131 = target.As<TextBlock>();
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
					Grid grid = obj130.Target as Grid;
					if (grid != null)
					{
						grid.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<ScrapedMetadata>(), 1 << phase);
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
				dataRoot = newDataRoot.As<ScrapedMetadata>();
				return true;
			}
			return false;
		}

		private void Update_(ScrapedMetadata obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_Name(obj.Name, phase);
			}
		}

		private void Update_Name(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj131, obj, null);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class GachaAnalysisWindow_obj133_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IGachaAnalysisWindow_Bindings
	{
		private ScrapedMetadata dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj133;

		private TextBlock obj134;

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 133:
				obj133 = new WeakReference(target.As<Grid>());
				break;
			case 134:
				obj134 = target.As<TextBlock>();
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
					Grid grid = obj133.Target as Grid;
					if (grid != null)
					{
						grid.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<ScrapedMetadata>(), 1 << phase);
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
				dataRoot = newDataRoot.As<ScrapedMetadata>();
				return true;
			}
			return false;
		}

		private void Update_(ScrapedMetadata obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_Name(obj.Name, phase);
			}
		}

		private void Update_Name(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj134, obj, null);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
	[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
	private class GachaAnalysisWindow_obj1_Bindings : IComponentConnector, IGachaAnalysisWindow_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class GachaAnalysisWindow_obj1_BindingsTracking
		{
			private WeakReference<GachaAnalysisWindow_obj1_Bindings> weakRefToBindingObj;

			private GachaAnalysisViewModel cache_ViewModel;

			private ObservableCollection<GachaHistoryPoolDisplayItem> cache_ViewModel_HistoryPools;

			private ObservableCollection<GachaKpiItem> cache_ViewModel_AnalysisDashboard_KpiItems;

			private ObservableCollection<GachaChartPoint> cache_ViewModel_AnalysisDashboard_MonthlyPulls;

			private ObservableCollection<GachaChartPoint> cache_ViewModel_AnalysisDashboard_PityBuckets;

			private ObservableCollection<GachaChartPoint> cache_ViewModel_AnalysisDashboard_FourStarTopItems;

			private ObservableCollection<GachaChartPoint> cache_ViewModel_AnalysisDashboard_RecentFiveStarPities;

			private ObservableCollection<GachaPieSlice> cache_ViewModel_AnalysisDashboard_PoolPieSlices;

			private ObservableCollection<GachaPieSlice> cache_ViewModel_AnalysisDashboard_RarityPieSlices;

			private ObservableCollection<GachaDisplayItem> cache_ViewModel_StandardFiveStars;

			private ObservableCollection<GachaDisplayItem> cache_ViewModel_StandardFourStars;

			private ObservableCollection<GachaDisplayItem> cache_ViewModel_ChronicledFiveStars;

			private ObservableCollection<GachaDisplayItem> cache_ViewModel_ChronicledFourStars;

			private ObservableCollection<GachaDisplayItem> cache_ViewModel_WeaponFiveStars;

			private ObservableCollection<GachaDisplayItem> cache_ViewModel_WeaponFourStars;

			private ObservableCollection<GachaDisplayItem> cache_ViewModel_CharacterFiveStars;

			private ObservableCollection<GachaDisplayItem> cache_ViewModel_CharacterFourStars;

			private ObservableCollection<ScrapedMetadata> cache_ViewModel_CharacterMetadataPreview;

			private ObservableCollection<ScrapedMetadata> cache_ViewModel_WeaponMetadataPreview;

			public GachaAnalysisWindow_obj1_BindingsTracking(GachaAnalysisWindow_obj1_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<GachaAnalysisWindow_obj1_Bindings>(obj);
			}

			public GachaAnalysisWindow_obj1_Bindings TryGetBindingObject()
			{
				GachaAnalysisWindow_obj1_Bindings target = null;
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
				UpdateChildListeners_ViewModel_HistoryPools(null);
				UpdateChildListeners_ViewModel_AnalysisDashboard_KpiItems(null);
				UpdateChildListeners_ViewModel_AnalysisDashboard_MonthlyPulls(null);
				UpdateChildListeners_ViewModel_AnalysisDashboard_PityBuckets(null);
				UpdateChildListeners_ViewModel_AnalysisDashboard_FourStarTopItems(null);
				UpdateChildListeners_ViewModel_AnalysisDashboard_RecentFiveStarPities(null);
				UpdateChildListeners_ViewModel_AnalysisDashboard_PoolPieSlices(null);
				UpdateChildListeners_ViewModel_AnalysisDashboard_RarityPieSlices(null);
				UpdateChildListeners_ViewModel_StandardFiveStars(null);
				UpdateChildListeners_ViewModel_StandardFourStars(null);
				UpdateChildListeners_ViewModel_ChronicledFiveStars(null);
				UpdateChildListeners_ViewModel_ChronicledFourStars(null);
				UpdateChildListeners_ViewModel_WeaponFiveStars(null);
				UpdateChildListeners_ViewModel_WeaponFourStars(null);
				UpdateChildListeners_ViewModel_CharacterFiveStars(null);
				UpdateChildListeners_ViewModel_CharacterFourStars(null);
				UpdateChildListeners_ViewModel_CharacterMetadataPreview(null);
				UpdateChildListeners_ViewModel_WeaponMetadataPreview(null);
			}

			public void PropertyChanged_ViewModel(object sender, PropertyChangedEventArgs e)
			{
				GachaAnalysisWindow_obj1_Bindings gachaAnalysisWindow_obj1_Bindings = TryGetBindingObject();
				if (gachaAnalysisWindow_obj1_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				GachaAnalysisViewModel gachaAnalysisViewModel = sender as GachaAnalysisViewModel;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (gachaAnalysisViewModel != null)
					{
						gachaAnalysisWindow_obj1_Bindings.Update_ViewModel_SelectedUid(gachaAnalysisViewModel.SelectedUid, 1073741824);
						gachaAnalysisWindow_obj1_Bindings.Update_ViewModel_SelectedHistoryPool(gachaAnalysisViewModel.SelectedHistoryPool, 1073741824);
						gachaAnalysisWindow_obj1_Bindings.Update_ViewModel_HistoryPools(gachaAnalysisViewModel.HistoryPools, 1073741824);
						gachaAnalysisWindow_obj1_Bindings.Update_ViewModel_HasNewerHistoryPage(gachaAnalysisViewModel.HasNewerHistoryPage, 1073741824);
						gachaAnalysisWindow_obj1_Bindings.Update_ViewModel_HistoryPageSummary(gachaAnalysisViewModel.HistoryPageSummary, 1073741824);
						gachaAnalysisWindow_obj1_Bindings.Update_ViewModel_HasOlderHistoryPage(gachaAnalysisViewModel.HasOlderHistoryPage, 1073741824);
						gachaAnalysisWindow_obj1_Bindings.Update_ViewModel_HideEmptyHistoryPools(gachaAnalysisViewModel.HideEmptyHistoryPools, 1073741824);
						gachaAnalysisWindow_obj1_Bindings.Update_ViewModel_HistoryEmptyTitle(gachaAnalysisViewModel.HistoryEmptyTitle, 1073741824);
						gachaAnalysisWindow_obj1_Bindings.Update_ViewModel_HistoryEmptyDescription(gachaAnalysisViewModel.HistoryEmptyDescription, 1073741824);
						gachaAnalysisWindow_obj1_Bindings.Update_ViewModel_IsHistoryLoading(gachaAnalysisViewModel.IsHistoryLoading, 1073741824);
						gachaAnalysisWindow_obj1_Bindings.Update_ViewModel_AnalysisDashboard(gachaAnalysisViewModel.AnalysisDashboard, 1073741824);
						gachaAnalysisWindow_obj1_Bindings.Update_ViewModel_IsAnalysisLoading(gachaAnalysisViewModel.IsAnalysisLoading, 1073741824);
						gachaAnalysisWindow_obj1_Bindings.Update_ViewModel_StandardFiveStars(gachaAnalysisViewModel.StandardFiveStars, 1073741824);
						gachaAnalysisWindow_obj1_Bindings.Update_ViewModel_StandardFourStars(gachaAnalysisViewModel.StandardFourStars, 1073741824);
						gachaAnalysisWindow_obj1_Bindings.Update_ViewModel_IsStandardFourStarVisible(gachaAnalysisViewModel.IsStandardFourStarVisible, 1073741824);
						gachaAnalysisWindow_obj1_Bindings.Update_ViewModel_StandardStats(gachaAnalysisViewModel.StandardStats, 1073741824);
						gachaAnalysisWindow_obj1_Bindings.Update_ViewModel_ChronicledFiveStars(gachaAnalysisViewModel.ChronicledFiveStars, 1073741824);
						gachaAnalysisWindow_obj1_Bindings.Update_ViewModel_ChronicledFourStars(gachaAnalysisViewModel.ChronicledFourStars, 1073741824);
						gachaAnalysisWindow_obj1_Bindings.Update_ViewModel_IsChronicledFourStarVisible(gachaAnalysisViewModel.IsChronicledFourStarVisible, 1073741824);
						gachaAnalysisWindow_obj1_Bindings.Update_ViewModel_ChronicledStats(gachaAnalysisViewModel.ChronicledStats, 1073741824);
						gachaAnalysisWindow_obj1_Bindings.Update_ViewModel_WeaponFiveStars(gachaAnalysisViewModel.WeaponFiveStars, 1073741824);
						gachaAnalysisWindow_obj1_Bindings.Update_ViewModel_WeaponFourStars(gachaAnalysisViewModel.WeaponFourStars, 1073741824);
						gachaAnalysisWindow_obj1_Bindings.Update_ViewModel_IsWeaponFourStarVisible(gachaAnalysisViewModel.IsWeaponFourStarVisible, 1073741824);
						gachaAnalysisWindow_obj1_Bindings.Update_ViewModel_WeaponStats(gachaAnalysisViewModel.WeaponStats, 1073741824);
						gachaAnalysisWindow_obj1_Bindings.Update_ViewModel_CharacterFiveStars(gachaAnalysisViewModel.CharacterFiveStars, 1073741824);
						gachaAnalysisWindow_obj1_Bindings.Update_ViewModel_CharacterFourStars(gachaAnalysisViewModel.CharacterFourStars, 1073741824);
						gachaAnalysisWindow_obj1_Bindings.Update_ViewModel_IsCharacterFourStarVisible(gachaAnalysisViewModel.IsCharacterFourStarVisible, 1073741824);
						gachaAnalysisWindow_obj1_Bindings.Update_ViewModel_CharacterStats(gachaAnalysisViewModel.CharacterStats, 1073741824);
						gachaAnalysisWindow_obj1_Bindings.Update_ViewModel_CharacterMetadataPreview(gachaAnalysisViewModel.CharacterMetadataPreview, 1073741824);
						gachaAnalysisWindow_obj1_Bindings.Update_ViewModel_WeaponMetadataPreview(gachaAnalysisViewModel.WeaponMetadataPreview, 1073741824);
						gachaAnalysisWindow_obj1_Bindings.Update_ViewModel_CrawlerStatus(gachaAnalysisViewModel.CrawlerStatus, 1073741824);
						gachaAnalysisWindow_obj1_Bindings.Update_ViewModel_IsListViewMode(gachaAnalysisViewModel.IsListViewMode, 1073741824);
						gachaAnalysisWindow_obj1_Bindings.Update_ViewModel_IsCardViewMode(gachaAnalysisViewModel.IsCardViewMode, 1073741824);
					}
				}
				else
				{
					if (propertyName == null)
					{
						return;
					}
					switch (propertyName.Length)
					{
					case 11:
						switch (propertyName[0])
						{
						case 'S':
							if (propertyName == "SelectedUid" && gachaAnalysisViewModel != null)
							{
								gachaAnalysisWindow_obj1_Bindings.Update_ViewModel_SelectedUid(gachaAnalysisViewModel.SelectedUid, 1073741824);
							}
							break;
						case 'W':
							if (propertyName == "WeaponStats" && gachaAnalysisViewModel != null)
							{
								gachaAnalysisWindow_obj1_Bindings.Update_ViewModel_WeaponStats(gachaAnalysisViewModel.WeaponStats, 1073741824);
							}
							break;
						}
						break;
					case 19:
						switch (propertyName[3])
						{
						case 'e':
							if (propertyName == "SelectedHistoryPool" && gachaAnalysisViewModel != null)
							{
								gachaAnalysisWindow_obj1_Bindings.Update_ViewModel_SelectedHistoryPool(gachaAnalysisViewModel.SelectedHistoryPool, 1073741824);
							}
							break;
						case 'N':
							if (propertyName == "HasNewerHistoryPage" && gachaAnalysisViewModel != null)
							{
								gachaAnalysisWindow_obj1_Bindings.Update_ViewModel_HasNewerHistoryPage(gachaAnalysisViewModel.HasNewerHistoryPage, 1073741824);
							}
							break;
						case 'O':
							if (propertyName == "HasOlderHistoryPage" && gachaAnalysisViewModel != null)
							{
								gachaAnalysisWindow_obj1_Bindings.Update_ViewModel_HasOlderHistoryPage(gachaAnalysisViewModel.HasOlderHistoryPage, 1073741824);
							}
							break;
						case 'o':
							if (!(propertyName == "ChronicledFiveStars"))
							{
								if (propertyName == "ChronicledFourStars" && gachaAnalysisViewModel != null)
								{
									gachaAnalysisWindow_obj1_Bindings.Update_ViewModel_ChronicledFourStars(gachaAnalysisViewModel.ChronicledFourStars, 1073741824);
								}
							}
							else if (gachaAnalysisViewModel != null)
							{
								gachaAnalysisWindow_obj1_Bindings.Update_ViewModel_ChronicledFiveStars(gachaAnalysisViewModel.ChronicledFiveStars, 1073741824);
							}
							break;
						}
						break;
					case 18:
						switch (propertyName[10])
						{
						case 'e':
							if (propertyName == "HistoryPageSummary" && gachaAnalysisViewModel != null)
							{
								gachaAnalysisWindow_obj1_Bindings.Update_ViewModel_HistoryPageSummary(gachaAnalysisViewModel.HistoryPageSummary, 1073741824);
							}
							break;
						case 'i':
							if (propertyName == "CharacterFiveStars" && gachaAnalysisViewModel != null)
							{
								gachaAnalysisWindow_obj1_Bindings.Update_ViewModel_CharacterFiveStars(gachaAnalysisViewModel.CharacterFiveStars, 1073741824);
							}
							break;
						case 'o':
							if (propertyName == "CharacterFourStars" && gachaAnalysisViewModel != null)
							{
								gachaAnalysisWindow_obj1_Bindings.Update_ViewModel_CharacterFourStars(gachaAnalysisViewModel.CharacterFourStars, 1073741824);
							}
							break;
						}
						break;
					case 21:
						switch (propertyName[0])
						{
						case 'H':
							if (propertyName == "HideEmptyHistoryPools" && gachaAnalysisViewModel != null)
							{
								gachaAnalysisWindow_obj1_Bindings.Update_ViewModel_HideEmptyHistoryPools(gachaAnalysisViewModel.HideEmptyHistoryPools, 1073741824);
							}
							break;
						case 'W':
							if (propertyName == "WeaponMetadataPreview" && gachaAnalysisViewModel != null)
							{
								gachaAnalysisWindow_obj1_Bindings.Update_ViewModel_WeaponMetadataPreview(gachaAnalysisViewModel.WeaponMetadataPreview, 1073741824);
							}
							break;
						}
						break;
					case 17:
						switch (propertyName[9])
						{
						case 'p':
							if (propertyName == "HistoryEmptyTitle" && gachaAnalysisViewModel != null)
							{
								gachaAnalysisWindow_obj1_Bindings.Update_ViewModel_HistoryEmptyTitle(gachaAnalysisViewModel.HistoryEmptyTitle, 1073741824);
							}
							break;
						case 'a':
							if (propertyName == "AnalysisDashboard" && gachaAnalysisViewModel != null)
							{
								gachaAnalysisWindow_obj1_Bindings.Update_ViewModel_AnalysisDashboard(gachaAnalysisViewModel.AnalysisDashboard, 1073741824);
							}
							break;
						case 's':
							if (propertyName == "IsAnalysisLoading" && gachaAnalysisViewModel != null)
							{
								gachaAnalysisWindow_obj1_Bindings.Update_ViewModel_IsAnalysisLoading(gachaAnalysisViewModel.IsAnalysisLoading, 1073741824);
							}
							break;
						case 'i':
							if (propertyName == "StandardFiveStars" && gachaAnalysisViewModel != null)
							{
								gachaAnalysisWindow_obj1_Bindings.Update_ViewModel_StandardFiveStars(gachaAnalysisViewModel.StandardFiveStars, 1073741824);
							}
							break;
						case 'o':
							if (propertyName == "StandardFourStars" && gachaAnalysisViewModel != null)
							{
								gachaAnalysisWindow_obj1_Bindings.Update_ViewModel_StandardFourStars(gachaAnalysisViewModel.StandardFourStars, 1073741824);
							}
							break;
						}
						break;
					case 23:
						switch (propertyName[0])
						{
						case 'H':
							if (propertyName == "HistoryEmptyDescription" && gachaAnalysisViewModel != null)
							{
								gachaAnalysisWindow_obj1_Bindings.Update_ViewModel_HistoryEmptyDescription(gachaAnalysisViewModel.HistoryEmptyDescription, 1073741824);
							}
							break;
						case 'I':
							if (propertyName == "IsWeaponFourStarVisible" && gachaAnalysisViewModel != null)
							{
								gachaAnalysisWindow_obj1_Bindings.Update_ViewModel_IsWeaponFourStarVisible(gachaAnalysisViewModel.IsWeaponFourStarVisible, 1073741824);
							}
							break;
						}
						break;
					case 13:
						switch (propertyName[0])
						{
						case 'S':
							if (propertyName == "StandardStats" && gachaAnalysisViewModel != null)
							{
								gachaAnalysisWindow_obj1_Bindings.Update_ViewModel_StandardStats(gachaAnalysisViewModel.StandardStats, 1073741824);
							}
							break;
						case 'C':
							if (propertyName == "CrawlerStatus" && gachaAnalysisViewModel != null)
							{
								gachaAnalysisWindow_obj1_Bindings.Update_ViewModel_CrawlerStatus(gachaAnalysisViewModel.CrawlerStatus, 1073741824);
							}
							break;
						}
						break;
					case 15:
						switch (propertyName[7])
						{
						case 'l':
							if (propertyName == "ChronicledStats" && gachaAnalysisViewModel != null)
							{
								gachaAnalysisWindow_obj1_Bindings.Update_ViewModel_ChronicledStats(gachaAnalysisViewModel.ChronicledStats, 1073741824);
							}
							break;
						case 'i':
							if (propertyName == "WeaponFiveStars" && gachaAnalysisViewModel != null)
							{
								gachaAnalysisWindow_obj1_Bindings.Update_ViewModel_WeaponFiveStars(gachaAnalysisViewModel.WeaponFiveStars, 1073741824);
							}
							break;
						case 'o':
							if (propertyName == "WeaponFourStars" && gachaAnalysisViewModel != null)
							{
								gachaAnalysisWindow_obj1_Bindings.Update_ViewModel_WeaponFourStars(gachaAnalysisViewModel.WeaponFourStars, 1073741824);
							}
							break;
						}
						break;
					case 14:
						switch (propertyName[2])
						{
						case 'a':
							if (propertyName == "CharacterStats" && gachaAnalysisViewModel != null)
							{
								gachaAnalysisWindow_obj1_Bindings.Update_ViewModel_CharacterStats(gachaAnalysisViewModel.CharacterStats, 1073741824);
							}
							break;
						case 'L':
							if (propertyName == "IsListViewMode" && gachaAnalysisViewModel != null)
							{
								gachaAnalysisWindow_obj1_Bindings.Update_ViewModel_IsListViewMode(gachaAnalysisViewModel.IsListViewMode, 1073741824);
							}
							break;
						case 'C':
							if (propertyName == "IsCardViewMode" && gachaAnalysisViewModel != null)
							{
								gachaAnalysisWindow_obj1_Bindings.Update_ViewModel_IsCardViewMode(gachaAnalysisViewModel.IsCardViewMode, 1073741824);
							}
							break;
						}
						break;
					case 12:
						if (propertyName == "HistoryPools" && gachaAnalysisViewModel != null)
						{
							gachaAnalysisWindow_obj1_Bindings.Update_ViewModel_HistoryPools(gachaAnalysisViewModel.HistoryPools, 1073741824);
						}
						break;
					case 16:
						if (propertyName == "IsHistoryLoading" && gachaAnalysisViewModel != null)
						{
							gachaAnalysisWindow_obj1_Bindings.Update_ViewModel_IsHistoryLoading(gachaAnalysisViewModel.IsHistoryLoading, 1073741824);
						}
						break;
					case 25:
						if (propertyName == "IsStandardFourStarVisible" && gachaAnalysisViewModel != null)
						{
							gachaAnalysisWindow_obj1_Bindings.Update_ViewModel_IsStandardFourStarVisible(gachaAnalysisViewModel.IsStandardFourStarVisible, 1073741824);
						}
						break;
					case 27:
						if (propertyName == "IsChronicledFourStarVisible" && gachaAnalysisViewModel != null)
						{
							gachaAnalysisWindow_obj1_Bindings.Update_ViewModel_IsChronicledFourStarVisible(gachaAnalysisViewModel.IsChronicledFourStarVisible, 1073741824);
						}
						break;
					case 26:
						if (propertyName == "IsCharacterFourStarVisible" && gachaAnalysisViewModel != null)
						{
							gachaAnalysisWindow_obj1_Bindings.Update_ViewModel_IsCharacterFourStarVisible(gachaAnalysisViewModel.IsCharacterFourStarVisible, 1073741824);
						}
						break;
					case 24:
						if (propertyName == "CharacterMetadataPreview" && gachaAnalysisViewModel != null)
						{
							gachaAnalysisWindow_obj1_Bindings.Update_ViewModel_CharacterMetadataPreview(gachaAnalysisViewModel.CharacterMetadataPreview, 1073741824);
						}
						break;
					case 20:
					case 22:
						break;
					}
				}
			}

			public void UpdateChildListeners_ViewModel(GachaAnalysisViewModel obj)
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

			public void PropertyChanged_ViewModel_HistoryPools(object sender, PropertyChangedEventArgs e)
			{
				if (TryGetBindingObject() != null)
				{
					string.IsNullOrEmpty(e.PropertyName);
				}
			}

			public void CollectionChanged_ViewModel_HistoryPools(object sender, NotifyCollectionChangedEventArgs e)
			{
				TryGetBindingObject();
			}

			public void UpdateChildListeners_ViewModel_HistoryPools(ObservableCollection<GachaHistoryPoolDisplayItem> obj)
			{
				if (obj != cache_ViewModel_HistoryPools)
				{
					if (cache_ViewModel_HistoryPools != null)
					{
						((INotifyPropertyChanged)cache_ViewModel_HistoryPools).PropertyChanged -= PropertyChanged_ViewModel_HistoryPools;
						((INotifyCollectionChanged)cache_ViewModel_HistoryPools).CollectionChanged -= CollectionChanged_ViewModel_HistoryPools;
						cache_ViewModel_HistoryPools = null;
					}
					if (obj != null)
					{
						cache_ViewModel_HistoryPools = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel_HistoryPools;
						((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ViewModel_HistoryPools;
					}
				}
			}

			public void PropertyChanged_ViewModel_AnalysisDashboard_KpiItems(object sender, PropertyChangedEventArgs e)
			{
				if (TryGetBindingObject() != null)
				{
					string.IsNullOrEmpty(e.PropertyName);
				}
			}

			public void CollectionChanged_ViewModel_AnalysisDashboard_KpiItems(object sender, NotifyCollectionChangedEventArgs e)
			{
				TryGetBindingObject();
			}

			public void UpdateChildListeners_ViewModel_AnalysisDashboard_KpiItems(ObservableCollection<GachaKpiItem> obj)
			{
				if (obj != cache_ViewModel_AnalysisDashboard_KpiItems)
				{
					if (cache_ViewModel_AnalysisDashboard_KpiItems != null)
					{
						((INotifyPropertyChanged)cache_ViewModel_AnalysisDashboard_KpiItems).PropertyChanged -= PropertyChanged_ViewModel_AnalysisDashboard_KpiItems;
						((INotifyCollectionChanged)cache_ViewModel_AnalysisDashboard_KpiItems).CollectionChanged -= CollectionChanged_ViewModel_AnalysisDashboard_KpiItems;
						cache_ViewModel_AnalysisDashboard_KpiItems = null;
					}
					if (obj != null)
					{
						cache_ViewModel_AnalysisDashboard_KpiItems = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel_AnalysisDashboard_KpiItems;
						((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ViewModel_AnalysisDashboard_KpiItems;
					}
				}
			}

			public void PropertyChanged_ViewModel_AnalysisDashboard_MonthlyPulls(object sender, PropertyChangedEventArgs e)
			{
				if (TryGetBindingObject() != null)
				{
					string.IsNullOrEmpty(e.PropertyName);
				}
			}

			public void CollectionChanged_ViewModel_AnalysisDashboard_MonthlyPulls(object sender, NotifyCollectionChangedEventArgs e)
			{
				TryGetBindingObject();
			}

			public void UpdateChildListeners_ViewModel_AnalysisDashboard_MonthlyPulls(ObservableCollection<GachaChartPoint> obj)
			{
				if (obj != cache_ViewModel_AnalysisDashboard_MonthlyPulls)
				{
					if (cache_ViewModel_AnalysisDashboard_MonthlyPulls != null)
					{
						((INotifyPropertyChanged)cache_ViewModel_AnalysisDashboard_MonthlyPulls).PropertyChanged -= PropertyChanged_ViewModel_AnalysisDashboard_MonthlyPulls;
						((INotifyCollectionChanged)cache_ViewModel_AnalysisDashboard_MonthlyPulls).CollectionChanged -= CollectionChanged_ViewModel_AnalysisDashboard_MonthlyPulls;
						cache_ViewModel_AnalysisDashboard_MonthlyPulls = null;
					}
					if (obj != null)
					{
						cache_ViewModel_AnalysisDashboard_MonthlyPulls = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel_AnalysisDashboard_MonthlyPulls;
						((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ViewModel_AnalysisDashboard_MonthlyPulls;
					}
				}
			}

			public void PropertyChanged_ViewModel_AnalysisDashboard_PityBuckets(object sender, PropertyChangedEventArgs e)
			{
				if (TryGetBindingObject() != null)
				{
					string.IsNullOrEmpty(e.PropertyName);
				}
			}

			public void CollectionChanged_ViewModel_AnalysisDashboard_PityBuckets(object sender, NotifyCollectionChangedEventArgs e)
			{
				TryGetBindingObject();
			}

			public void UpdateChildListeners_ViewModel_AnalysisDashboard_PityBuckets(ObservableCollection<GachaChartPoint> obj)
			{
				if (obj != cache_ViewModel_AnalysisDashboard_PityBuckets)
				{
					if (cache_ViewModel_AnalysisDashboard_PityBuckets != null)
					{
						((INotifyPropertyChanged)cache_ViewModel_AnalysisDashboard_PityBuckets).PropertyChanged -= PropertyChanged_ViewModel_AnalysisDashboard_PityBuckets;
						((INotifyCollectionChanged)cache_ViewModel_AnalysisDashboard_PityBuckets).CollectionChanged -= CollectionChanged_ViewModel_AnalysisDashboard_PityBuckets;
						cache_ViewModel_AnalysisDashboard_PityBuckets = null;
					}
					if (obj != null)
					{
						cache_ViewModel_AnalysisDashboard_PityBuckets = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel_AnalysisDashboard_PityBuckets;
						((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ViewModel_AnalysisDashboard_PityBuckets;
					}
				}
			}

			public void PropertyChanged_ViewModel_AnalysisDashboard_FourStarTopItems(object sender, PropertyChangedEventArgs e)
			{
				if (TryGetBindingObject() != null)
				{
					string.IsNullOrEmpty(e.PropertyName);
				}
			}

			public void CollectionChanged_ViewModel_AnalysisDashboard_FourStarTopItems(object sender, NotifyCollectionChangedEventArgs e)
			{
				TryGetBindingObject();
			}

			public void UpdateChildListeners_ViewModel_AnalysisDashboard_FourStarTopItems(ObservableCollection<GachaChartPoint> obj)
			{
				if (obj != cache_ViewModel_AnalysisDashboard_FourStarTopItems)
				{
					if (cache_ViewModel_AnalysisDashboard_FourStarTopItems != null)
					{
						((INotifyPropertyChanged)cache_ViewModel_AnalysisDashboard_FourStarTopItems).PropertyChanged -= PropertyChanged_ViewModel_AnalysisDashboard_FourStarTopItems;
						((INotifyCollectionChanged)cache_ViewModel_AnalysisDashboard_FourStarTopItems).CollectionChanged -= CollectionChanged_ViewModel_AnalysisDashboard_FourStarTopItems;
						cache_ViewModel_AnalysisDashboard_FourStarTopItems = null;
					}
					if (obj != null)
					{
						cache_ViewModel_AnalysisDashboard_FourStarTopItems = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel_AnalysisDashboard_FourStarTopItems;
						((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ViewModel_AnalysisDashboard_FourStarTopItems;
					}
				}
			}

			public void PropertyChanged_ViewModel_AnalysisDashboard_RecentFiveStarPities(object sender, PropertyChangedEventArgs e)
			{
				if (TryGetBindingObject() != null)
				{
					string.IsNullOrEmpty(e.PropertyName);
				}
			}

			public void CollectionChanged_ViewModel_AnalysisDashboard_RecentFiveStarPities(object sender, NotifyCollectionChangedEventArgs e)
			{
				TryGetBindingObject();
			}

			public void UpdateChildListeners_ViewModel_AnalysisDashboard_RecentFiveStarPities(ObservableCollection<GachaChartPoint> obj)
			{
				if (obj != cache_ViewModel_AnalysisDashboard_RecentFiveStarPities)
				{
					if (cache_ViewModel_AnalysisDashboard_RecentFiveStarPities != null)
					{
						((INotifyPropertyChanged)cache_ViewModel_AnalysisDashboard_RecentFiveStarPities).PropertyChanged -= PropertyChanged_ViewModel_AnalysisDashboard_RecentFiveStarPities;
						((INotifyCollectionChanged)cache_ViewModel_AnalysisDashboard_RecentFiveStarPities).CollectionChanged -= CollectionChanged_ViewModel_AnalysisDashboard_RecentFiveStarPities;
						cache_ViewModel_AnalysisDashboard_RecentFiveStarPities = null;
					}
					if (obj != null)
					{
						cache_ViewModel_AnalysisDashboard_RecentFiveStarPities = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel_AnalysisDashboard_RecentFiveStarPities;
						((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ViewModel_AnalysisDashboard_RecentFiveStarPities;
					}
				}
			}

			public void PropertyChanged_ViewModel_AnalysisDashboard_PoolPieSlices(object sender, PropertyChangedEventArgs e)
			{
				if (TryGetBindingObject() != null)
				{
					string.IsNullOrEmpty(e.PropertyName);
				}
			}

			public void CollectionChanged_ViewModel_AnalysisDashboard_PoolPieSlices(object sender, NotifyCollectionChangedEventArgs e)
			{
				TryGetBindingObject();
			}

			public void UpdateChildListeners_ViewModel_AnalysisDashboard_PoolPieSlices(ObservableCollection<GachaPieSlice> obj)
			{
				if (obj != cache_ViewModel_AnalysisDashboard_PoolPieSlices)
				{
					if (cache_ViewModel_AnalysisDashboard_PoolPieSlices != null)
					{
						((INotifyPropertyChanged)cache_ViewModel_AnalysisDashboard_PoolPieSlices).PropertyChanged -= PropertyChanged_ViewModel_AnalysisDashboard_PoolPieSlices;
						((INotifyCollectionChanged)cache_ViewModel_AnalysisDashboard_PoolPieSlices).CollectionChanged -= CollectionChanged_ViewModel_AnalysisDashboard_PoolPieSlices;
						cache_ViewModel_AnalysisDashboard_PoolPieSlices = null;
					}
					if (obj != null)
					{
						cache_ViewModel_AnalysisDashboard_PoolPieSlices = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel_AnalysisDashboard_PoolPieSlices;
						((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ViewModel_AnalysisDashboard_PoolPieSlices;
					}
				}
			}

			public void PropertyChanged_ViewModel_AnalysisDashboard_RarityPieSlices(object sender, PropertyChangedEventArgs e)
			{
				if (TryGetBindingObject() != null)
				{
					string.IsNullOrEmpty(e.PropertyName);
				}
			}

			public void CollectionChanged_ViewModel_AnalysisDashboard_RarityPieSlices(object sender, NotifyCollectionChangedEventArgs e)
			{
				TryGetBindingObject();
			}

			public void UpdateChildListeners_ViewModel_AnalysisDashboard_RarityPieSlices(ObservableCollection<GachaPieSlice> obj)
			{
				if (obj != cache_ViewModel_AnalysisDashboard_RarityPieSlices)
				{
					if (cache_ViewModel_AnalysisDashboard_RarityPieSlices != null)
					{
						((INotifyPropertyChanged)cache_ViewModel_AnalysisDashboard_RarityPieSlices).PropertyChanged -= PropertyChanged_ViewModel_AnalysisDashboard_RarityPieSlices;
						((INotifyCollectionChanged)cache_ViewModel_AnalysisDashboard_RarityPieSlices).CollectionChanged -= CollectionChanged_ViewModel_AnalysisDashboard_RarityPieSlices;
						cache_ViewModel_AnalysisDashboard_RarityPieSlices = null;
					}
					if (obj != null)
					{
						cache_ViewModel_AnalysisDashboard_RarityPieSlices = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel_AnalysisDashboard_RarityPieSlices;
						((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ViewModel_AnalysisDashboard_RarityPieSlices;
					}
				}
			}

			public void PropertyChanged_ViewModel_StandardFiveStars(object sender, PropertyChangedEventArgs e)
			{
				if (TryGetBindingObject() != null)
				{
					string.IsNullOrEmpty(e.PropertyName);
				}
			}

			public void CollectionChanged_ViewModel_StandardFiveStars(object sender, NotifyCollectionChangedEventArgs e)
			{
				TryGetBindingObject();
			}

			public void UpdateChildListeners_ViewModel_StandardFiveStars(ObservableCollection<GachaDisplayItem> obj)
			{
				if (obj != cache_ViewModel_StandardFiveStars)
				{
					if (cache_ViewModel_StandardFiveStars != null)
					{
						((INotifyPropertyChanged)cache_ViewModel_StandardFiveStars).PropertyChanged -= PropertyChanged_ViewModel_StandardFiveStars;
						((INotifyCollectionChanged)cache_ViewModel_StandardFiveStars).CollectionChanged -= CollectionChanged_ViewModel_StandardFiveStars;
						cache_ViewModel_StandardFiveStars = null;
					}
					if (obj != null)
					{
						cache_ViewModel_StandardFiveStars = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel_StandardFiveStars;
						((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ViewModel_StandardFiveStars;
					}
				}
			}

			public void PropertyChanged_ViewModel_StandardFourStars(object sender, PropertyChangedEventArgs e)
			{
				if (TryGetBindingObject() != null)
				{
					string.IsNullOrEmpty(e.PropertyName);
				}
			}

			public void CollectionChanged_ViewModel_StandardFourStars(object sender, NotifyCollectionChangedEventArgs e)
			{
				TryGetBindingObject();
			}

			public void UpdateChildListeners_ViewModel_StandardFourStars(ObservableCollection<GachaDisplayItem> obj)
			{
				if (obj != cache_ViewModel_StandardFourStars)
				{
					if (cache_ViewModel_StandardFourStars != null)
					{
						((INotifyPropertyChanged)cache_ViewModel_StandardFourStars).PropertyChanged -= PropertyChanged_ViewModel_StandardFourStars;
						((INotifyCollectionChanged)cache_ViewModel_StandardFourStars).CollectionChanged -= CollectionChanged_ViewModel_StandardFourStars;
						cache_ViewModel_StandardFourStars = null;
					}
					if (obj != null)
					{
						cache_ViewModel_StandardFourStars = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel_StandardFourStars;
						((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ViewModel_StandardFourStars;
					}
				}
			}

			public void PropertyChanged_ViewModel_ChronicledFiveStars(object sender, PropertyChangedEventArgs e)
			{
				if (TryGetBindingObject() != null)
				{
					string.IsNullOrEmpty(e.PropertyName);
				}
			}

			public void CollectionChanged_ViewModel_ChronicledFiveStars(object sender, NotifyCollectionChangedEventArgs e)
			{
				TryGetBindingObject();
			}

			public void UpdateChildListeners_ViewModel_ChronicledFiveStars(ObservableCollection<GachaDisplayItem> obj)
			{
				if (obj != cache_ViewModel_ChronicledFiveStars)
				{
					if (cache_ViewModel_ChronicledFiveStars != null)
					{
						((INotifyPropertyChanged)cache_ViewModel_ChronicledFiveStars).PropertyChanged -= PropertyChanged_ViewModel_ChronicledFiveStars;
						((INotifyCollectionChanged)cache_ViewModel_ChronicledFiveStars).CollectionChanged -= CollectionChanged_ViewModel_ChronicledFiveStars;
						cache_ViewModel_ChronicledFiveStars = null;
					}
					if (obj != null)
					{
						cache_ViewModel_ChronicledFiveStars = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel_ChronicledFiveStars;
						((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ViewModel_ChronicledFiveStars;
					}
				}
			}

			public void PropertyChanged_ViewModel_ChronicledFourStars(object sender, PropertyChangedEventArgs e)
			{
				if (TryGetBindingObject() != null)
				{
					string.IsNullOrEmpty(e.PropertyName);
				}
			}

			public void CollectionChanged_ViewModel_ChronicledFourStars(object sender, NotifyCollectionChangedEventArgs e)
			{
				TryGetBindingObject();
			}

			public void UpdateChildListeners_ViewModel_ChronicledFourStars(ObservableCollection<GachaDisplayItem> obj)
			{
				if (obj != cache_ViewModel_ChronicledFourStars)
				{
					if (cache_ViewModel_ChronicledFourStars != null)
					{
						((INotifyPropertyChanged)cache_ViewModel_ChronicledFourStars).PropertyChanged -= PropertyChanged_ViewModel_ChronicledFourStars;
						((INotifyCollectionChanged)cache_ViewModel_ChronicledFourStars).CollectionChanged -= CollectionChanged_ViewModel_ChronicledFourStars;
						cache_ViewModel_ChronicledFourStars = null;
					}
					if (obj != null)
					{
						cache_ViewModel_ChronicledFourStars = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel_ChronicledFourStars;
						((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ViewModel_ChronicledFourStars;
					}
				}
			}

			public void PropertyChanged_ViewModel_WeaponFiveStars(object sender, PropertyChangedEventArgs e)
			{
				if (TryGetBindingObject() != null)
				{
					string.IsNullOrEmpty(e.PropertyName);
				}
			}

			public void CollectionChanged_ViewModel_WeaponFiveStars(object sender, NotifyCollectionChangedEventArgs e)
			{
				TryGetBindingObject();
			}

			public void UpdateChildListeners_ViewModel_WeaponFiveStars(ObservableCollection<GachaDisplayItem> obj)
			{
				if (obj != cache_ViewModel_WeaponFiveStars)
				{
					if (cache_ViewModel_WeaponFiveStars != null)
					{
						((INotifyPropertyChanged)cache_ViewModel_WeaponFiveStars).PropertyChanged -= PropertyChanged_ViewModel_WeaponFiveStars;
						((INotifyCollectionChanged)cache_ViewModel_WeaponFiveStars).CollectionChanged -= CollectionChanged_ViewModel_WeaponFiveStars;
						cache_ViewModel_WeaponFiveStars = null;
					}
					if (obj != null)
					{
						cache_ViewModel_WeaponFiveStars = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel_WeaponFiveStars;
						((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ViewModel_WeaponFiveStars;
					}
				}
			}

			public void PropertyChanged_ViewModel_WeaponFourStars(object sender, PropertyChangedEventArgs e)
			{
				if (TryGetBindingObject() != null)
				{
					string.IsNullOrEmpty(e.PropertyName);
				}
			}

			public void CollectionChanged_ViewModel_WeaponFourStars(object sender, NotifyCollectionChangedEventArgs e)
			{
				TryGetBindingObject();
			}

			public void UpdateChildListeners_ViewModel_WeaponFourStars(ObservableCollection<GachaDisplayItem> obj)
			{
				if (obj != cache_ViewModel_WeaponFourStars)
				{
					if (cache_ViewModel_WeaponFourStars != null)
					{
						((INotifyPropertyChanged)cache_ViewModel_WeaponFourStars).PropertyChanged -= PropertyChanged_ViewModel_WeaponFourStars;
						((INotifyCollectionChanged)cache_ViewModel_WeaponFourStars).CollectionChanged -= CollectionChanged_ViewModel_WeaponFourStars;
						cache_ViewModel_WeaponFourStars = null;
					}
					if (obj != null)
					{
						cache_ViewModel_WeaponFourStars = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel_WeaponFourStars;
						((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ViewModel_WeaponFourStars;
					}
				}
			}

			public void PropertyChanged_ViewModel_CharacterFiveStars(object sender, PropertyChangedEventArgs e)
			{
				if (TryGetBindingObject() != null)
				{
					string.IsNullOrEmpty(e.PropertyName);
				}
			}

			public void CollectionChanged_ViewModel_CharacterFiveStars(object sender, NotifyCollectionChangedEventArgs e)
			{
				TryGetBindingObject();
			}

			public void UpdateChildListeners_ViewModel_CharacterFiveStars(ObservableCollection<GachaDisplayItem> obj)
			{
				if (obj != cache_ViewModel_CharacterFiveStars)
				{
					if (cache_ViewModel_CharacterFiveStars != null)
					{
						((INotifyPropertyChanged)cache_ViewModel_CharacterFiveStars).PropertyChanged -= PropertyChanged_ViewModel_CharacterFiveStars;
						((INotifyCollectionChanged)cache_ViewModel_CharacterFiveStars).CollectionChanged -= CollectionChanged_ViewModel_CharacterFiveStars;
						cache_ViewModel_CharacterFiveStars = null;
					}
					if (obj != null)
					{
						cache_ViewModel_CharacterFiveStars = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel_CharacterFiveStars;
						((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ViewModel_CharacterFiveStars;
					}
				}
			}

			public void PropertyChanged_ViewModel_CharacterFourStars(object sender, PropertyChangedEventArgs e)
			{
				if (TryGetBindingObject() != null)
				{
					string.IsNullOrEmpty(e.PropertyName);
				}
			}

			public void CollectionChanged_ViewModel_CharacterFourStars(object sender, NotifyCollectionChangedEventArgs e)
			{
				TryGetBindingObject();
			}

			public void UpdateChildListeners_ViewModel_CharacterFourStars(ObservableCollection<GachaDisplayItem> obj)
			{
				if (obj != cache_ViewModel_CharacterFourStars)
				{
					if (cache_ViewModel_CharacterFourStars != null)
					{
						((INotifyPropertyChanged)cache_ViewModel_CharacterFourStars).PropertyChanged -= PropertyChanged_ViewModel_CharacterFourStars;
						((INotifyCollectionChanged)cache_ViewModel_CharacterFourStars).CollectionChanged -= CollectionChanged_ViewModel_CharacterFourStars;
						cache_ViewModel_CharacterFourStars = null;
					}
					if (obj != null)
					{
						cache_ViewModel_CharacterFourStars = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel_CharacterFourStars;
						((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ViewModel_CharacterFourStars;
					}
				}
			}

			public void PropertyChanged_ViewModel_CharacterMetadataPreview(object sender, PropertyChangedEventArgs e)
			{
				if (TryGetBindingObject() != null)
				{
					string.IsNullOrEmpty(e.PropertyName);
				}
			}

			public void CollectionChanged_ViewModel_CharacterMetadataPreview(object sender, NotifyCollectionChangedEventArgs e)
			{
				TryGetBindingObject();
			}

			public void UpdateChildListeners_ViewModel_CharacterMetadataPreview(ObservableCollection<ScrapedMetadata> obj)
			{
				if (obj != cache_ViewModel_CharacterMetadataPreview)
				{
					if (cache_ViewModel_CharacterMetadataPreview != null)
					{
						((INotifyPropertyChanged)cache_ViewModel_CharacterMetadataPreview).PropertyChanged -= PropertyChanged_ViewModel_CharacterMetadataPreview;
						((INotifyCollectionChanged)cache_ViewModel_CharacterMetadataPreview).CollectionChanged -= CollectionChanged_ViewModel_CharacterMetadataPreview;
						cache_ViewModel_CharacterMetadataPreview = null;
					}
					if (obj != null)
					{
						cache_ViewModel_CharacterMetadataPreview = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel_CharacterMetadataPreview;
						((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ViewModel_CharacterMetadataPreview;
					}
				}
			}

			public void PropertyChanged_ViewModel_WeaponMetadataPreview(object sender, PropertyChangedEventArgs e)
			{
				if (TryGetBindingObject() != null)
				{
					string.IsNullOrEmpty(e.PropertyName);
				}
			}

			public void CollectionChanged_ViewModel_WeaponMetadataPreview(object sender, NotifyCollectionChangedEventArgs e)
			{
				TryGetBindingObject();
			}

			public void UpdateChildListeners_ViewModel_WeaponMetadataPreview(ObservableCollection<ScrapedMetadata> obj)
			{
				if (obj != cache_ViewModel_WeaponMetadataPreview)
				{
					if (cache_ViewModel_WeaponMetadataPreview != null)
					{
						((INotifyPropertyChanged)cache_ViewModel_WeaponMetadataPreview).PropertyChanged -= PropertyChanged_ViewModel_WeaponMetadataPreview;
						((INotifyCollectionChanged)cache_ViewModel_WeaponMetadataPreview).CollectionChanged -= CollectionChanged_ViewModel_WeaponMetadataPreview;
						cache_ViewModel_WeaponMetadataPreview = null;
					}
					if (obj != null)
					{
						cache_ViewModel_WeaponMetadataPreview = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel_WeaponMetadataPreview;
						((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ViewModel_WeaponMetadataPreview;
					}
				}
			}

			public void RegisterTwoWayListener_36(ComboBox sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(Selector.SelectedItemProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_36_SelectedItem();
				});
			}

			public void RegisterTwoWayListener_51(ListView sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(Selector.SelectedItemProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_51_SelectedItem();
				});
			}

			public void RegisterTwoWayListener_62(ToggleButton sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleButton.IsCheckedProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_62_IsChecked();
				});
			}

			public void RegisterTwoWayListener_105(ToggleButton sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleButton.IsCheckedProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_105_IsChecked();
				});
			}

			public void RegisterTwoWayListener_111(ToggleButton sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleButton.IsCheckedProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_111_IsChecked();
				});
			}

			public void RegisterTwoWayListener_117(ToggleButton sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleButton.IsCheckedProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_117_IsChecked();
				});
			}

			public void RegisterTwoWayListener_123(ToggleButton sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleButton.IsCheckedProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_123_IsChecked();
				});
			}

			public void RegisterTwoWayListener_137(ToggleButton sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleButton.IsCheckedProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_137_IsChecked();
				});
			}

			public void RegisterTwoWayListener_143(ToggleButton sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleButton.IsCheckedProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_143_IsChecked();
				});
			}

			public void RegisterTwoWayListener_149(ToggleButton sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleButton.IsCheckedProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_149_IsChecked();
				});
			}

			public void RegisterTwoWayListener_155(ToggleButton sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleButton.IsCheckedProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_155_IsChecked();
				});
			}
		}

		private GachaAnalysisWindow dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private ComboBox obj36;

		private GridView obj43;

		private GridView obj44;

		private GridView obj45;

		private Image obj46;

		private TextBlock obj47;

		private TextBlock obj48;

		private TextBlock obj49;

		private TextBlock obj50;

		private ListView obj51;

		private Button obj52;

		private TextBlock obj53;

		private Button obj54;

		private ToggleButton obj62;

		private TextBlock obj63;

		private TextBlock obj64;

		private ProgressRing obj65;

		private ItemsControl obj68;

		private ItemsControl obj70;

		private ItemsControl obj72;

		private ItemsControl obj74;

		private ItemsControl obj76;

		private ItemsControl obj77;

		private ItemsControl obj78;

		private ItemsControl obj80;

		private ItemsControl obj81;

		private Run obj83;

		private TextBlock obj84;

		private TextBlock obj85;

		private TextBlock obj86;

		private Run obj87;

		private Run obj88;

		private Run obj89;

		private TextBlock obj90;

		private Run obj91;

		private Run obj92;

		private TextBlock obj93;

		private Run obj94;

		private Run obj95;

		private TextBlock obj100;

		private ProgressRing obj101;

		private GridView obj103;

		private GridView obj104;

		private ToggleButton obj105;

		private Run obj106;

		private Run obj107;

		private Run obj108;

		private GridView obj109;

		private GridView obj110;

		private ToggleButton obj111;

		private Run obj112;

		private Run obj113;

		private Run obj114;

		private GridView obj115;

		private GridView obj116;

		private ToggleButton obj117;

		private Run obj118;

		private Run obj119;

		private Run obj120;

		private GridView obj121;

		private GridView obj122;

		private ToggleButton obj123;

		private Run obj124;

		private Run obj125;

		private Run obj126;

		private GridView obj127;

		private GridView obj128;

		private ItemsControl obj135;

		private ItemsControl obj136;

		private ToggleButton obj137;

		private Run obj138;

		private Run obj139;

		private TextBlock obj140;

		private ItemsControl obj141;

		private ItemsControl obj142;

		private ToggleButton obj143;

		private Run obj144;

		private Run obj145;

		private TextBlock obj146;

		private ItemsControl obj147;

		private ItemsControl obj148;

		private ToggleButton obj149;

		private Run obj150;

		private Run obj151;

		private TextBlock obj152;

		private ItemsControl obj153;

		private ItemsControl obj154;

		private ToggleButton obj155;

		private Run obj156;

		private Run obj157;

		private TextBlock obj158;

		private TextBlock obj159;

		private Button obj160;

		private MenuFlyoutItem obj162;

		private MenuFlyoutItem obj163;

		private MenuFlyoutItem obj164;

		private MenuFlyoutItem obj165;

		private MenuFlyoutItem obj166;

		private MenuFlyoutItem obj167;

		private MenuFlyoutItem obj168;

		private MenuFlyoutItem obj171;

		private ToggleButton obj174;

		private ToggleButton obj175;

		private TextBlock obj177;

		private Button obj181;

		private GachaAnalysisWindow_obj1_BindingsTracking bindingsTracking;

		public GachaAnalysisWindow_obj1_Bindings()
		{
			bindingsTracking = new GachaAnalysisWindow_obj1_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 36:
				obj36 = target.As<ComboBox>();
				bindingsTracking.RegisterTwoWayListener_36(obj36);
				break;
			case 43:
				obj43 = target.As<GridView>();
				break;
			case 44:
				obj44 = target.As<GridView>();
				break;
			case 45:
				obj45 = target.As<GridView>();
				break;
			case 46:
				obj46 = target.As<Image>();
				break;
			case 47:
				obj47 = target.As<TextBlock>();
				break;
			case 48:
				obj48 = target.As<TextBlock>();
				break;
			case 49:
				obj49 = target.As<TextBlock>();
				break;
			case 50:
				obj50 = target.As<TextBlock>();
				break;
			case 51:
				obj51 = target.As<ListView>();
				bindingsTracking.RegisterTwoWayListener_51(obj51);
				break;
			case 52:
				obj52 = target.As<Button>();
				break;
			case 53:
				obj53 = target.As<TextBlock>();
				break;
			case 54:
				obj54 = target.As<Button>();
				break;
			case 62:
				obj62 = target.As<ToggleButton>();
				bindingsTracking.RegisterTwoWayListener_62(obj62);
				break;
			case 63:
				obj63 = target.As<TextBlock>();
				break;
			case 64:
				obj64 = target.As<TextBlock>();
				break;
			case 65:
				obj65 = target.As<ProgressRing>();
				break;
			case 68:
				obj68 = target.As<ItemsControl>();
				break;
			case 70:
				obj70 = target.As<ItemsControl>();
				break;
			case 72:
				obj72 = target.As<ItemsControl>();
				break;
			case 74:
				obj74 = target.As<ItemsControl>();
				break;
			case 76:
				obj76 = target.As<ItemsControl>();
				break;
			case 77:
				obj77 = target.As<ItemsControl>();
				break;
			case 78:
				obj78 = target.As<ItemsControl>();
				break;
			case 80:
				obj80 = target.As<ItemsControl>();
				break;
			case 81:
				obj81 = target.As<ItemsControl>();
				break;
			case 83:
				obj83 = target.As<Run>();
				break;
			case 84:
				obj84 = target.As<TextBlock>();
				break;
			case 85:
				obj85 = target.As<TextBlock>();
				break;
			case 86:
				obj86 = target.As<TextBlock>();
				break;
			case 87:
				obj87 = target.As<Run>();
				break;
			case 88:
				obj88 = target.As<Run>();
				break;
			case 89:
				obj89 = target.As<Run>();
				break;
			case 90:
				obj90 = target.As<TextBlock>();
				break;
			case 91:
				obj91 = target.As<Run>();
				break;
			case 92:
				obj92 = target.As<Run>();
				break;
			case 93:
				obj93 = target.As<TextBlock>();
				break;
			case 94:
				obj94 = target.As<Run>();
				break;
			case 95:
				obj95 = target.As<Run>();
				break;
			case 100:
				obj100 = target.As<TextBlock>();
				break;
			case 101:
				obj101 = target.As<ProgressRing>();
				break;
			case 103:
				obj103 = target.As<GridView>();
				break;
			case 104:
				obj104 = target.As<GridView>();
				break;
			case 105:
				obj105 = target.As<ToggleButton>();
				bindingsTracking.RegisterTwoWayListener_105(obj105);
				break;
			case 106:
				obj106 = target.As<Run>();
				break;
			case 107:
				obj107 = target.As<Run>();
				break;
			case 108:
				obj108 = target.As<Run>();
				break;
			case 109:
				obj109 = target.As<GridView>();
				break;
			case 110:
				obj110 = target.As<GridView>();
				break;
			case 111:
				obj111 = target.As<ToggleButton>();
				bindingsTracking.RegisterTwoWayListener_111(obj111);
				break;
			case 112:
				obj112 = target.As<Run>();
				break;
			case 113:
				obj113 = target.As<Run>();
				break;
			case 114:
				obj114 = target.As<Run>();
				break;
			case 115:
				obj115 = target.As<GridView>();
				break;
			case 116:
				obj116 = target.As<GridView>();
				break;
			case 117:
				obj117 = target.As<ToggleButton>();
				bindingsTracking.RegisterTwoWayListener_117(obj117);
				break;
			case 118:
				obj118 = target.As<Run>();
				break;
			case 119:
				obj119 = target.As<Run>();
				break;
			case 120:
				obj120 = target.As<Run>();
				break;
			case 121:
				obj121 = target.As<GridView>();
				break;
			case 122:
				obj122 = target.As<GridView>();
				break;
			case 123:
				obj123 = target.As<ToggleButton>();
				bindingsTracking.RegisterTwoWayListener_123(obj123);
				break;
			case 124:
				obj124 = target.As<Run>();
				break;
			case 125:
				obj125 = target.As<Run>();
				break;
			case 126:
				obj126 = target.As<Run>();
				break;
			case 127:
				obj127 = target.As<GridView>();
				break;
			case 128:
				obj128 = target.As<GridView>();
				break;
			case 135:
				obj135 = target.As<ItemsControl>();
				break;
			case 136:
				obj136 = target.As<ItemsControl>();
				break;
			case 137:
				obj137 = target.As<ToggleButton>();
				bindingsTracking.RegisterTwoWayListener_137(obj137);
				break;
			case 138:
				obj138 = target.As<Run>();
				break;
			case 139:
				obj139 = target.As<Run>();
				break;
			case 140:
				obj140 = target.As<TextBlock>();
				break;
			case 141:
				obj141 = target.As<ItemsControl>();
				break;
			case 142:
				obj142 = target.As<ItemsControl>();
				break;
			case 143:
				obj143 = target.As<ToggleButton>();
				bindingsTracking.RegisterTwoWayListener_143(obj143);
				break;
			case 144:
				obj144 = target.As<Run>();
				break;
			case 145:
				obj145 = target.As<Run>();
				break;
			case 146:
				obj146 = target.As<TextBlock>();
				break;
			case 147:
				obj147 = target.As<ItemsControl>();
				break;
			case 148:
				obj148 = target.As<ItemsControl>();
				break;
			case 149:
				obj149 = target.As<ToggleButton>();
				bindingsTracking.RegisterTwoWayListener_149(obj149);
				break;
			case 150:
				obj150 = target.As<Run>();
				break;
			case 151:
				obj151 = target.As<Run>();
				break;
			case 152:
				obj152 = target.As<TextBlock>();
				break;
			case 153:
				obj153 = target.As<ItemsControl>();
				break;
			case 154:
				obj154 = target.As<ItemsControl>();
				break;
			case 155:
				obj155 = target.As<ToggleButton>();
				bindingsTracking.RegisterTwoWayListener_155(obj155);
				break;
			case 156:
				obj156 = target.As<Run>();
				break;
			case 157:
				obj157 = target.As<Run>();
				break;
			case 158:
				obj158 = target.As<TextBlock>();
				break;
			case 159:
				obj159 = target.As<TextBlock>();
				break;
			case 160:
				obj160 = target.As<Button>();
				break;
			case 162:
				obj162 = target.As<MenuFlyoutItem>();
				break;
			case 163:
				obj163 = target.As<MenuFlyoutItem>();
				break;
			case 164:
				obj164 = target.As<MenuFlyoutItem>();
				break;
			case 165:
				obj165 = target.As<MenuFlyoutItem>();
				break;
			case 166:
				obj166 = target.As<MenuFlyoutItem>();
				break;
			case 167:
				obj167 = target.As<MenuFlyoutItem>();
				break;
			case 168:
				obj168 = target.As<MenuFlyoutItem>();
				break;
			case 171:
				obj171 = target.As<MenuFlyoutItem>();
				break;
			case 174:
				obj174 = target.As<ToggleButton>();
				break;
			case 175:
				obj175 = target.As<ToggleButton>();
				break;
			case 177:
				obj177 = target.As<TextBlock>();
				break;
			case 181:
				obj181 = target.As<Button>();
				break;
			case 37:
			case 38:
			case 39:
			case 40:
			case 41:
			case 42:
			case 55:
			case 56:
			case 57:
			case 58:
			case 59:
			case 60:
			case 61:
			case 66:
			case 67:
			case 69:
			case 71:
			case 73:
			case 75:
			case 79:
			case 82:
			case 96:
			case 97:
			case 98:
			case 99:
			case 102:
			case 129:
			case 130:
			case 131:
			case 132:
			case 133:
			case 134:
			case 161:
			case 169:
			case 170:
			case 172:
			case 173:
			case 176:
			case 178:
			case 179:
			case 180:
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
				dataRoot = newDataRoot.As<GachaAnalysisWindow>();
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

		private void Update_(GachaAnalysisWindow obj, int phase)
		{
			if (obj != null && (phase & -1073741823) != 0)
			{
				Update_ViewModel(obj.ViewModel, phase);
			}
		}

		private void Update_ViewModel(GachaAnalysisViewModel obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel(obj);
			if (obj != null)
			{
				if ((phase & -2147483647) != 0)
				{
					Update_ViewModel_UidComboItems(obj.UidComboItems, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_SelectedUid(obj.SelectedUid, phase);
					Update_ViewModel_SelectedHistoryPool(obj.SelectedHistoryPool, phase);
					Update_ViewModel_HistoryPools(obj.HistoryPools, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_ViewModel_ShowNewerHistoryPageCommand(obj.ShowNewerHistoryPageCommand, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_HasNewerHistoryPage(obj.HasNewerHistoryPage, phase);
					Update_ViewModel_HistoryPageSummary(obj.HistoryPageSummary, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_ViewModel_ShowOlderHistoryPageCommand(obj.ShowOlderHistoryPageCommand, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_HasOlderHistoryPage(obj.HasOlderHistoryPage, phase);
					Update_ViewModel_HideEmptyHistoryPools(obj.HideEmptyHistoryPools, phase);
					Update_ViewModel_HistoryEmptyTitle(obj.HistoryEmptyTitle, phase);
					Update_ViewModel_HistoryEmptyDescription(obj.HistoryEmptyDescription, phase);
					Update_ViewModel_IsHistoryLoading(obj.IsHistoryLoading, phase);
					Update_ViewModel_AnalysisDashboard(obj.AnalysisDashboard, phase);
					Update_ViewModel_IsAnalysisLoading(obj.IsAnalysisLoading, phase);
					Update_ViewModel_StandardFiveStars(obj.StandardFiveStars, phase);
					Update_ViewModel_StandardFourStars(obj.StandardFourStars, phase);
					Update_ViewModel_IsStandardFourStarVisible(obj.IsStandardFourStarVisible, phase);
					Update_ViewModel_StandardStats(obj.StandardStats, phase);
					Update_ViewModel_ChronicledFiveStars(obj.ChronicledFiveStars, phase);
					Update_ViewModel_ChronicledFourStars(obj.ChronicledFourStars, phase);
					Update_ViewModel_IsChronicledFourStarVisible(obj.IsChronicledFourStarVisible, phase);
					Update_ViewModel_ChronicledStats(obj.ChronicledStats, phase);
					Update_ViewModel_WeaponFiveStars(obj.WeaponFiveStars, phase);
					Update_ViewModel_WeaponFourStars(obj.WeaponFourStars, phase);
					Update_ViewModel_IsWeaponFourStarVisible(obj.IsWeaponFourStarVisible, phase);
					Update_ViewModel_WeaponStats(obj.WeaponStats, phase);
					Update_ViewModel_CharacterFiveStars(obj.CharacterFiveStars, phase);
					Update_ViewModel_CharacterFourStars(obj.CharacterFourStars, phase);
					Update_ViewModel_IsCharacterFourStarVisible(obj.IsCharacterFourStarVisible, phase);
					Update_ViewModel_CharacterStats(obj.CharacterStats, phase);
					Update_ViewModel_CharacterMetadataPreview(obj.CharacterMetadataPreview, phase);
					Update_ViewModel_WeaponMetadataPreview(obj.WeaponMetadataPreview, phase);
					Update_ViewModel_CrawlerStatus(obj.CrawlerStatus, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_ViewModel_PreFetchMetadataCommand(obj.PreFetchMetadataCommand, phase);
					Update_ViewModel_ExportUigfCommand(obj.ExportUigfCommand, phase);
					Update_ViewModel_ImportUigfCommand(obj.ImportUigfCommand, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_IsListViewMode(obj.IsListViewMode, phase);
					Update_ViewModel_IsCardViewMode(obj.IsCardViewMode, phase);
				}
			}
		}

		private void Update_ViewModel_UidComboItems(ObservableCollection<string> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj36, obj, null);
			}
		}

		private void Update_ViewModel_SelectedUid(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_Selector_SelectedItem(obj36, obj, null);
			}
		}

		private void Update_ViewModel_SelectedHistoryPool(GachaHistoryPoolDisplayItem obj, int phase)
		{
			if (obj != null && (phase & -1073741823) != 0)
			{
				Update_ViewModel_SelectedHistoryPool_ThreeStarItems(obj.ThreeStarItems, phase);
				Update_ViewModel_SelectedHistoryPool_FourStarItems(obj.FourStarItems, phase);
				Update_ViewModel_SelectedHistoryPool_FiveStarItems(obj.FiveStarItems, phase);
				Update_ViewModel_SelectedHistoryPool_BannerImageUrl(obj.BannerImageUrl, phase);
				Update_ViewModel_SelectedHistoryPool_TotalPulls(obj.TotalPulls, phase);
				Update_ViewModel_SelectedHistoryPool_Version(obj.Version, phase);
				Update_ViewModel_SelectedHistoryPool_Name(obj.Name, phase);
				Update_ViewModel_SelectedHistoryPool_Period(obj.Period, phase);
			}
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_Selector_SelectedItem(obj51, obj, null);
			}
		}

		private void Update_ViewModel_SelectedHistoryPool_ThreeStarItems(IReadOnlyList<GachaHistoryItemDisplayItem> obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj43, obj, null);
			}
		}

		private void Update_ViewModel_SelectedHistoryPool_FourStarItems(IReadOnlyList<GachaHistoryItemDisplayItem> obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj44, obj, null);
			}
		}

		private void Update_ViewModel_SelectedHistoryPool_FiveStarItems(IReadOnlyList<GachaHistoryItemDisplayItem> obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj45, obj, null);
			}
		}

		private void Update_ViewModel_SelectedHistoryPool_BannerImageUrl(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Image_Source(obj46, (ImageSource)XamlBindingHelper.ConvertValue(typeof(ImageSource), obj), null);
			}
		}

		private void Update_ViewModel_SelectedHistoryPool_TotalPulls(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj47, obj, null);
			}
		}

		private void Update_ViewModel_SelectedHistoryPool_Version(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj48, obj, null);
			}
		}

		private void Update_ViewModel_SelectedHistoryPool_Name(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj49, obj, null);
			}
		}

		private void Update_ViewModel_SelectedHistoryPool_Period(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj50, obj, null);
			}
		}

		private void Update_ViewModel_HistoryPools(ObservableCollection<GachaHistoryPoolDisplayItem> obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel_HistoryPools(obj);
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj51, obj, null);
			}
		}

		private void Update_ViewModel_ShowNewerHistoryPageCommand(IRelayCommand obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj52, obj, null);
			}
		}

		private void Update_ViewModel_HasNewerHistoryPage(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(obj52, obj);
			}
		}

		private void Update_ViewModel_HistoryPageSummary(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj53, obj, null);
			}
		}

		private void Update_ViewModel_ShowOlderHistoryPageCommand(IRelayCommand obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj54, obj, null);
			}
		}

		private void Update_ViewModel_HasOlderHistoryPage(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(obj54, obj);
			}
		}

		private void Update_ViewModel_HideEmptyHistoryPools(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(obj62, obj, null);
			}
		}

		private void Update_ViewModel_HistoryEmptyTitle(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj63, obj, null);
			}
		}

		private void Update_ViewModel_HistoryEmptyDescription(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj64, obj, null);
			}
		}

		private void Update_ViewModel_IsHistoryLoading(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ProgressRing_IsActive(obj65, obj);
			}
		}

		private void Update_ViewModel_AnalysisDashboard(GachaAnalysisDashboard obj, int phase)
		{
			if (obj != null && (phase & -1073741823) != 0)
			{
				Update_ViewModel_AnalysisDashboard_KpiItems(obj.KpiItems, phase);
				Update_ViewModel_AnalysisDashboard_MonthlyPulls(obj.MonthlyPulls, phase);
				Update_ViewModel_AnalysisDashboard_PityBuckets(obj.PityBuckets, phase);
				Update_ViewModel_AnalysisDashboard_FourStarTopItems(obj.FourStarTopItems, phase);
				Update_ViewModel_AnalysisDashboard_RecentFiveStarPities(obj.RecentFiveStarPities, phase);
				Update_ViewModel_AnalysisDashboard_PoolPieSlices(obj.PoolPieSlices, phase);
				Update_ViewModel_AnalysisDashboard_RarityPieSlices(obj.RarityPieSlices, phase);
				Update_ViewModel_AnalysisDashboard_AverageFiveStarPullsText(obj.AverageFiveStarPullsText, phase);
				Update_ViewModel_AnalysisDashboard_BusiestMonthText(obj.BusiestMonthText, phase);
				Update_ViewModel_AnalysisDashboard_BusiestMonthPullsText(obj.BusiestMonthPullsText, phase);
				Update_ViewModel_AnalysisDashboard_ActiveMonthCountText(obj.ActiveMonthCountText, phase);
				Update_ViewModel_AnalysisDashboard_MonthlyAveragePullsText(obj.MonthlyAveragePullsText, phase);
				Update_ViewModel_AnalysisDashboard_AverageFiveStarCharacterPrimogemsText(obj.AverageFiveStarCharacterPrimogemsText, phase);
				Update_ViewModel_AnalysisDashboard_AverageFiveStarCharacterPullsText(obj.AverageFiveStarCharacterPullsText, phase);
				Update_ViewModel_AnalysisDashboard_SinglePullGoldRateText(obj.SinglePullGoldRateText, phase);
				Update_ViewModel_AnalysisDashboard_SinglePullGoldCount(obj.SinglePullGoldCount, phase);
				Update_ViewModel_AnalysisDashboard_SinglePullCount(obj.SinglePullCount, phase);
				Update_ViewModel_AnalysisDashboard_TenPullGoldRateText(obj.TenPullGoldRateText, phase);
				Update_ViewModel_AnalysisDashboard_TenPullGoldCount(obj.TenPullGoldCount, phase);
				Update_ViewModel_AnalysisDashboard_TenPullCount(obj.TenPullCount, phase);
				Update_ViewModel_AnalysisDashboard_DateRangeText(obj.DateRangeText, phase);
			}
		}

		private void Update_ViewModel_AnalysisDashboard_KpiItems(ObservableCollection<GachaKpiItem> obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel_AnalysisDashboard_KpiItems(obj);
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj68, obj, null);
			}
		}

		private void Update_ViewModel_AnalysisDashboard_MonthlyPulls(ObservableCollection<GachaChartPoint> obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel_AnalysisDashboard_MonthlyPulls(obj);
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj70, obj, null);
			}
		}

		private void Update_ViewModel_AnalysisDashboard_PityBuckets(ObservableCollection<GachaChartPoint> obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel_AnalysisDashboard_PityBuckets(obj);
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj72, obj, null);
			}
		}

		private void Update_ViewModel_AnalysisDashboard_FourStarTopItems(ObservableCollection<GachaChartPoint> obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel_AnalysisDashboard_FourStarTopItems(obj);
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj74, obj, null);
			}
		}

		private void Update_ViewModel_AnalysisDashboard_RecentFiveStarPities(ObservableCollection<GachaChartPoint> obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel_AnalysisDashboard_RecentFiveStarPities(obj);
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj76, obj, null);
			}
		}

		private void Update_ViewModel_AnalysisDashboard_PoolPieSlices(ObservableCollection<GachaPieSlice> obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel_AnalysisDashboard_PoolPieSlices(obj);
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj77, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj78, obj, null);
			}
		}

		private void Update_ViewModel_AnalysisDashboard_RarityPieSlices(ObservableCollection<GachaPieSlice> obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel_AnalysisDashboard_RarityPieSlices(obj);
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj80, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj81, obj, null);
			}
		}

		private void Update_ViewModel_AnalysisDashboard_AverageFiveStarPullsText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Documents_Run_Text(obj83, obj, null);
			}
		}

		private void Update_ViewModel_AnalysisDashboard_BusiestMonthText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj84, obj, null);
			}
		}

		private void Update_ViewModel_AnalysisDashboard_BusiestMonthPullsText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj85, obj, null);
			}
		}

		private void Update_ViewModel_AnalysisDashboard_ActiveMonthCountText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj86, obj, null);
			}
		}

		private void Update_ViewModel_AnalysisDashboard_MonthlyAveragePullsText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Documents_Run_Text(obj87, obj, null);
			}
		}

		private void Update_ViewModel_AnalysisDashboard_AverageFiveStarCharacterPrimogemsText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Documents_Run_Text(obj88, obj, null);
			}
		}

		private void Update_ViewModel_AnalysisDashboard_AverageFiveStarCharacterPullsText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Documents_Run_Text(obj89, obj, null);
			}
		}

		private void Update_ViewModel_AnalysisDashboard_SinglePullGoldRateText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj90, obj, null);
			}
		}

		private void Update_ViewModel_AnalysisDashboard_SinglePullGoldCount(int obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Documents_Run_Text(obj91, obj.ToString(), null);
			}
		}

		private void Update_ViewModel_AnalysisDashboard_SinglePullCount(int obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Documents_Run_Text(obj92, obj.ToString(), null);
			}
		}

		private void Update_ViewModel_AnalysisDashboard_TenPullGoldRateText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj93, obj, null);
			}
		}

		private void Update_ViewModel_AnalysisDashboard_TenPullGoldCount(int obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Documents_Run_Text(obj94, obj.ToString(), null);
			}
		}

		private void Update_ViewModel_AnalysisDashboard_TenPullCount(int obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Documents_Run_Text(obj95, obj.ToString(), null);
			}
		}

		private void Update_ViewModel_AnalysisDashboard_DateRangeText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj100, obj, null);
			}
		}

		private void Update_ViewModel_IsAnalysisLoading(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ProgressRing_IsActive(obj101, obj);
			}
		}

		private void Update_ViewModel_StandardFiveStars(ObservableCollection<GachaDisplayItem> obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel_StandardFiveStars(obj);
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj103, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj135, obj, null);
			}
		}

		private void Update_ViewModel_StandardFourStars(ObservableCollection<GachaDisplayItem> obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel_StandardFourStars(obj);
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj104, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj136, obj, null);
			}
		}

		private void Update_ViewModel_IsStandardFourStarVisible(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(obj105, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(obj137, obj, null);
			}
		}

		private void Update_ViewModel_StandardStats(GachaStatistic obj, int phase)
		{
			if (obj != null && (phase & -1073741823) != 0)
			{
				Update_ViewModel_StandardStats_CurrentPity4(obj.CurrentPity4, phase);
				Update_ViewModel_StandardStats_CurrentPity(obj.CurrentPity, phase);
				Update_ViewModel_StandardStats_TotalCount(obj.TotalCount, phase);
			}
		}

		private void Update_ViewModel_StandardStats_CurrentPity4(int obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Documents_Run_Text(obj106, obj.ToString(), null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Documents_Run_Text(obj138, obj.ToString(), null);
			}
		}

		private void Update_ViewModel_StandardStats_CurrentPity(int obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Documents_Run_Text(obj107, obj.ToString(), null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Documents_Run_Text(obj139, obj.ToString(), null);
			}
		}

		private void Update_ViewModel_StandardStats_TotalCount(int obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Documents_Run_Text(obj108, obj.ToString(), null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj140, obj.ToString(), null);
			}
		}

		private void Update_ViewModel_ChronicledFiveStars(ObservableCollection<GachaDisplayItem> obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel_ChronicledFiveStars(obj);
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj109, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj141, obj, null);
			}
		}

		private void Update_ViewModel_ChronicledFourStars(ObservableCollection<GachaDisplayItem> obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel_ChronicledFourStars(obj);
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj110, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj142, obj, null);
			}
		}

		private void Update_ViewModel_IsChronicledFourStarVisible(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(obj111, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(obj143, obj, null);
			}
		}

		private void Update_ViewModel_ChronicledStats(GachaStatistic obj, int phase)
		{
			if (obj != null && (phase & -1073741823) != 0)
			{
				Update_ViewModel_ChronicledStats_CurrentPity4(obj.CurrentPity4, phase);
				Update_ViewModel_ChronicledStats_CurrentPity(obj.CurrentPity, phase);
				Update_ViewModel_ChronicledStats_TotalCount(obj.TotalCount, phase);
			}
		}

		private void Update_ViewModel_ChronicledStats_CurrentPity4(int obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Documents_Run_Text(obj112, obj.ToString(), null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Documents_Run_Text(obj144, obj.ToString(), null);
			}
		}

		private void Update_ViewModel_ChronicledStats_CurrentPity(int obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Documents_Run_Text(obj113, obj.ToString(), null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Documents_Run_Text(obj145, obj.ToString(), null);
			}
		}

		private void Update_ViewModel_ChronicledStats_TotalCount(int obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Documents_Run_Text(obj114, obj.ToString(), null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj146, obj.ToString(), null);
			}
		}

		private void Update_ViewModel_WeaponFiveStars(ObservableCollection<GachaDisplayItem> obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel_WeaponFiveStars(obj);
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj115, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj147, obj, null);
			}
		}

		private void Update_ViewModel_WeaponFourStars(ObservableCollection<GachaDisplayItem> obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel_WeaponFourStars(obj);
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj116, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj148, obj, null);
			}
		}

		private void Update_ViewModel_IsWeaponFourStarVisible(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(obj117, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(obj149, obj, null);
			}
		}

		private void Update_ViewModel_WeaponStats(GachaStatistic obj, int phase)
		{
			if (obj != null && (phase & -1073741823) != 0)
			{
				Update_ViewModel_WeaponStats_CurrentPity4(obj.CurrentPity4, phase);
				Update_ViewModel_WeaponStats_CurrentPity(obj.CurrentPity, phase);
				Update_ViewModel_WeaponStats_TotalCount(obj.TotalCount, phase);
			}
		}

		private void Update_ViewModel_WeaponStats_CurrentPity4(int obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Documents_Run_Text(obj118, obj.ToString(), null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Documents_Run_Text(obj150, obj.ToString(), null);
			}
		}

		private void Update_ViewModel_WeaponStats_CurrentPity(int obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Documents_Run_Text(obj119, obj.ToString(), null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Documents_Run_Text(obj151, obj.ToString(), null);
			}
		}

		private void Update_ViewModel_WeaponStats_TotalCount(int obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Documents_Run_Text(obj120, obj.ToString(), null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj152, obj.ToString(), null);
			}
		}

		private void Update_ViewModel_CharacterFiveStars(ObservableCollection<GachaDisplayItem> obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel_CharacterFiveStars(obj);
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj121, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj153, obj, null);
			}
		}

		private void Update_ViewModel_CharacterFourStars(ObservableCollection<GachaDisplayItem> obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel_CharacterFourStars(obj);
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj122, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj154, obj, null);
			}
		}

		private void Update_ViewModel_IsCharacterFourStarVisible(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(obj123, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(obj155, obj, null);
			}
		}

		private void Update_ViewModel_CharacterStats(GachaStatistic obj, int phase)
		{
			if (obj != null && (phase & -1073741823) != 0)
			{
				Update_ViewModel_CharacterStats_CurrentPity4(obj.CurrentPity4, phase);
				Update_ViewModel_CharacterStats_CurrentPity(obj.CurrentPity, phase);
				Update_ViewModel_CharacterStats_TotalCount(obj.TotalCount, phase);
			}
		}

		private void Update_ViewModel_CharacterStats_CurrentPity4(int obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Documents_Run_Text(obj124, obj.ToString(), null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Documents_Run_Text(obj156, obj.ToString(), null);
			}
		}

		private void Update_ViewModel_CharacterStats_CurrentPity(int obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Documents_Run_Text(obj125, obj.ToString(), null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Documents_Run_Text(obj157, obj.ToString(), null);
			}
		}

		private void Update_ViewModel_CharacterStats_TotalCount(int obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Documents_Run_Text(obj126, obj.ToString(), null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj158, obj.ToString(), null);
			}
		}

		private void Update_ViewModel_CharacterMetadataPreview(ObservableCollection<ScrapedMetadata> obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel_CharacterMetadataPreview(obj);
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj127, obj, null);
			}
		}

		private void Update_ViewModel_WeaponMetadataPreview(ObservableCollection<ScrapedMetadata> obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel_WeaponMetadataPreview(obj);
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj128, obj, null);
			}
		}

		private void Update_ViewModel_CrawlerStatus(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj159, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToolTipService_ToolTip(obj159, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj177, obj, null);
			}
		}

		private void Update_ViewModel_PreFetchMetadataCommand(IRelayCommand obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj160, obj, null);
			}
		}

		private void Update_ViewModel_ExportUigfCommand(IAsyncRelayCommand<string> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_MenuFlyoutItem_Command(obj162, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_MenuFlyoutItem_Command(obj163, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_MenuFlyoutItem_Command(obj164, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_MenuFlyoutItem_Command(obj165, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_MenuFlyoutItem_Command(obj166, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_MenuFlyoutItem_Command(obj167, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_MenuFlyoutItem_Command(obj168, obj, null);
			}
		}

		private void Update_ViewModel_ImportUigfCommand(IAsyncRelayCommand obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_MenuFlyoutItem_Command(obj171, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj181, obj, null);
			}
		}

		private void Update_ViewModel_IsListViewMode(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(obj174, obj, null);
			}
		}

		private void Update_ViewModel_IsCardViewMode(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(obj175, obj, null);
			}
		}

		private void UpdateTwoWay_36_SelectedItem()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.SelectedUid = (string)obj36.SelectedItem;
			}
		}

		private void UpdateTwoWay_51_SelectedItem()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.SelectedHistoryPool = (GachaHistoryPoolDisplayItem)obj51.SelectedItem;
			}
		}

		private void UpdateTwoWay_62_IsChecked()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.HideEmptyHistoryPools = obj62.IsChecked.Value;
			}
		}

		private void UpdateTwoWay_105_IsChecked()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.IsStandardFourStarVisible = obj105.IsChecked.Value;
			}
		}

		private void UpdateTwoWay_111_IsChecked()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.IsChronicledFourStarVisible = obj111.IsChecked.Value;
			}
		}

		private void UpdateTwoWay_117_IsChecked()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.IsWeaponFourStarVisible = obj117.IsChecked.Value;
			}
		}

		private void UpdateTwoWay_123_IsChecked()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.IsCharacterFourStarVisible = obj123.IsChecked.Value;
			}
		}

		private void UpdateTwoWay_137_IsChecked()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.IsStandardFourStarVisible = obj137.IsChecked.Value;
			}
		}

		private void UpdateTwoWay_143_IsChecked()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.IsChronicledFourStarVisible = obj143.IsChecked.Value;
			}
		}

		private void UpdateTwoWay_149_IsChecked()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.IsWeaponFourStarVisible = obj149.IsChecked.Value;
			}
		}

		private void UpdateTwoWay_155_IsChecked()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.IsCharacterFourStarVisible = obj155.IsChecked.Value;
			}
		}
	}

	private bool _updatingTabSelection = true;

	private int _lastTabIndex;

	private Storyboard? _analysisChartStoryboard;

	private Storyboard? _sectionTransitionStoryboard;

	private bool _firstActivated = true;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid RootGrid;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ComboBox UidComboBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ProgressRing LoadingRing;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel EmptyStatePanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ScrollViewer OverviewListScrollViewer;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ScrollViewer OverviewCardScrollViewer;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid AnalysisSectionRoot;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid HistorySectionRoot;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ScrollViewer AnalysisContentScrollViewer;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Border AnalysisExportTarget;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ItemsControl MonthlyPullsChart;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ItemsControl PityBucketsChart;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ItemsControl FourStarTopChart;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ItemsControl RecentFiveStarChart;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ItemsControl PoolPieChart;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ScaleTransform PoolPieScale;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ItemsControl RarityPieChart;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ScaleTransform RarityPieScale;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel AnalysisExportButtons;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel AnalysisExportLogo;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel OverviewCardRoot;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ToggleButton ListViewModeButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ToggleButton CardViewModeButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel EmptyStateStatusPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock EmptyStateStatusText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Pivot GachaTabPivot;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private IGachaAnalysisWindow_Bindings Bindings;

	public GachaAnalysisViewModel ViewModel { get; }

	private void PlayOverviewTransition(UIElement target)
	{
		PlaySectionTransition(target);
	}

	private void PlaySectionTransition(UIElement? target)
	{
		if (!(target == null))
		{
			CompositeTransform compositeTransform = target.RenderTransform as CompositeTransform;
			if ((object)compositeTransform == null)
			{
				compositeTransform = (CompositeTransform)(target.RenderTransform = new CompositeTransform());
				target.RenderTransformOrigin = new Point(0.5, 0.5);
			}
			_sectionTransitionStoryboard?.Stop();
			target.Opacity = 0.0;
			compositeTransform.TranslateY = 16.0;
			compositeTransform.ScaleX = 0.99;
			compositeTransform.ScaleY = 0.99;
			Storyboard storyboard = new Storyboard();
			AddViewModeAnimation(storyboard, target, "Opacity", 0.0, 1.0, 0, 260);
			AddViewModeAnimation(storyboard, compositeTransform, "TranslateY", 16.0, 0.0, 0, 320);
			AddViewModeAnimation(storyboard, compositeTransform, "ScaleX", 0.99, 1.0, 0, 320);
			AddViewModeAnimation(storyboard, compositeTransform, "ScaleY", 0.99, 1.0, 0, 320);
			_sectionTransitionStoryboard = storyboard;
			storyboard.Begin();
		}
	}

	private static void AddViewModeAnimation(Storyboard storyboard, DependencyObject target, string property, double from, double to, int delayMs, int durationMs)
	{
		DoubleAnimation doubleAnimation = new DoubleAnimation
		{
			From = from,
			To = to,
			BeginTime = TimeSpan.FromMilliseconds(delayMs),
			Duration = new Duration(TimeSpan.FromMilliseconds(durationMs)),
			EasingFunction = new CubicEase
			{
				EasingMode = EasingMode.EaseOut
			}
		};
		Storyboard.SetTarget(doubleAnimation, target);
		Storyboard.SetTargetProperty(doubleAnimation, property);
		storyboard.Children.Add(doubleAnimation);
	}

	private void PlayAnalysisChartAnimations()
	{
		if (ViewModel.ShowAnalysisContent)
		{
			_analysisChartStoryboard?.Stop();
			_analysisChartStoryboard = new Storyboard();
			AddPieAnimation(RarityPieChart, RarityPieScale, 0);
			AddPieAnimation(PoolPieChart, PoolPieScale, 80);
			AddChartAnimation(RecentFiveStarChart, 130);
			AddChartAnimation(FourStarTopChart, 190);
			AddChartAnimation(PityBucketsChart, 250);
			AddChartAnimation(MonthlyPullsChart, 310);
			_analysisChartStoryboard.Begin();
		}
	}

	private void AddPieAnimation(UIElement element, ScaleTransform scale, int delayMs)
	{
		if (!(element == null) && !(scale == null))
		{
			element.Opacity = 0.0;
			scale.ScaleX = 0.96;
			scale.ScaleY = 0.96;
			AddDoubleAnimation(element, "Opacity", 0.0, 1.0, delayMs, 260);
			AddDoubleAnimation(scale, "ScaleX", 0.96, 1.235, delayMs, 360);
			AddDoubleAnimation(scale, "ScaleY", 0.96, 1.235, delayMs, 360);
		}
	}

	private void AddChartAnimation(UIElement element, int delayMs)
	{
		if (!(element == null))
		{
			CompositeTransform compositeTransform = element.RenderTransform as CompositeTransform;
			if ((object)compositeTransform == null)
			{
				compositeTransform = (CompositeTransform)(element.RenderTransform = new CompositeTransform());
			}
			element.Opacity = 0.0;
			compositeTransform.TranslateY = 18.0;
			compositeTransform.ScaleY = 0.94;
			AddDoubleAnimation(element, "Opacity", 0.0, 1.0, delayMs, 240);
			AddDoubleAnimation(compositeTransform, "TranslateY", 18.0, 0.0, delayMs, 340);
			AddDoubleAnimation(compositeTransform, "ScaleY", 0.94, 1.0, delayMs, 340);
		}
	}

	private void AddDoubleAnimation(DependencyObject target, string property, double from, double to, int delayMs, int durationMs)
	{
		DoubleAnimation doubleAnimation = new DoubleAnimation
		{
			From = from,
			To = to,
			BeginTime = TimeSpan.FromMilliseconds(delayMs),
			Duration = new Duration(TimeSpan.FromMilliseconds(durationMs)),
			EasingFunction = new CubicEase
			{
				EasingMode = EasingMode.EaseOut
			}
		};
		Storyboard.SetTarget(doubleAnimation, target);
		Storyboard.SetTargetProperty(doubleAnimation, property);
		_analysisChartStoryboard.Children.Add(doubleAnimation);
	}

	private void OnChartScrollViewerLoaded(object sender, RoutedEventArgs e)
	{
		if (sender is ScrollViewer scrollViewer)
		{
			StretchChartContentToViewport(scrollViewer);
		}
	}

	private void OnChartScrollViewerSizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (sender is ScrollViewer scrollViewer)
		{
			StretchChartContentToViewport(scrollViewer);
		}
	}

	private static void StretchChartContentToViewport(ScrollViewer scrollViewer)
	{
		if (scrollViewer.Content is FrameworkElement frameworkElement)
		{
			frameworkElement.MinWidth = Math.Max(0.0, scrollViewer.ActualWidth);
			frameworkElement.MinHeight = Math.Max(0.0, scrollViewer.ActualHeight);
		}
	}

	private void OnHorizontalScrollViewerPointerWheelChanged(object sender, PointerRoutedEventArgs e)
	{
		if (sender is ScrollViewer { ScrollableWidth: 0 } scrollViewer)
		{
			int mouseWheelDelta = e.GetCurrentPoint(scrollViewer).Properties.MouseWheelDelta;
			if (mouseWheelDelta != 0)
			{
				double value = Math.Clamp(scrollViewer.HorizontalOffset - (double)mouseWheelDelta, 0.0, scrollViewer.ScrollableWidth);
				scrollViewer.ChangeView(value, null, null, disableAnimation: true);
				e.Handled = true;
			}
		}
	}

	private async Task ShowCloudGachaManagerDialogAsync(ICloudSyncService cloudSync)
	{
		List<string> availableLocalUids = ViewModel.GetAvailableLocalUids();
		List<GachaUploadSourceOption> options = new List<GachaUploadSourceOption>();
		if (availableLocalUids.Count > 1)
		{
			options.Add(new GachaUploadSourceOption
			{
				Label = string.Format("CloudSync_GachaAllUidsOption".GetLocalized(), availableLocalUids.Count),
				Uids = availableLocalUids,
				SuggestedSlot = "wishes_all"
			});
		}
		foreach (string item3 in availableLocalUids)
		{
			int localUidRecordCount = ViewModel.GetLocalUidRecordCount(item3);
			options.Add(new GachaUploadSourceOption
			{
				Label = string.Format("CloudSync_GachaUidOptionFormat".GetLocalized(), item3, localUidRecordCount),
				Uids = new List<string> { item3 },
				SuggestedSlot = cloudSync.SuggestValidSlot("uid_" + item3, "wishes")
			});
		}
		int num = 0;
		if (options.Count > 1 && !string.IsNullOrWhiteSpace(ViewModel.SelectedUid))
		{
			int num2 = options.FindIndex((GachaUploadSourceOption o) => o.Uids.Count == 1 && o.Uids[0] == ViewModel.SelectedUid);
			if (num2 >= 0)
			{
				num = num2;
			}
		}
		double num3 = base.Content.XamlRoot?.Size.Width ?? 0.0;
		double num4 = base.Content.XamlRoot?.Size.Height ?? 0.0;
		double num5 = ((num3 > 0.0) ? Math.Max(480.0, Math.Min(760.0, num3 - 64.0)) : 740.0);
		double num6 = Math.Min(680.0, num5);
		double maxWidth = Math.Max(420.0, num5 - 52.0);
		double maxHeight = ((num4 > 0.0) ? Math.Max(180.0, Math.Min(340.0, num4 - 400.0)) : 290.0);
		InfoBar feedbackBar = new InfoBar
		{
			IsOpen = false,
			IsClosable = true,
			HorizontalAlignment = HorizontalAlignment.Stretch
		};
		ComboBox sourceCombo = new ComboBox
		{
			Header = "CloudSync_GachaSourceHeader".GetLocalized(),
			HorizontalAlignment = HorizontalAlignment.Stretch,
			DisplayMemberPath = "Label",
			ItemsSource = options,
			Visibility = ((options.Count <= 0) ? Visibility.Collapsed : Visibility.Visible)
		};
		if (options.Count > 0)
		{
			sourceCombo.SelectedIndex = num;
		}
		TextBlock item = new TextBlock
		{
			Text = "CloudSync_GachaNoLocalDataHint".GetLocalized(),
			FontSize = 12.0,
			TextWrapping = TextWrapping.Wrap,
			Foreground = (Brush)Application.Current.Resources["TextFillColorSecondaryBrush"],
			Visibility = ((options.Count != 0) ? Visibility.Collapsed : Visibility.Visible)
		};
		TextBox slotBox = new TextBox
		{
			Header = "CloudSync_ArchiveNameHeader".GetLocalized(),
			Text = ((options.Count > 0) ? options[num].SuggestedSlot : "wishes"),
			MaxLength = 64,
			HorizontalAlignment = HorizontalAlignment.Stretch,
			PlaceholderText = "CloudSync_ArchiveNamePlaceholder".GetLocalized(),
			Visibility = ((options.Count <= 0) ? Visibility.Collapsed : Visibility.Visible)
		};
		bool slotEditedManually = false;
		bool suppressSlotChange = false;
		slotBox.TextChanged += delegate
		{
			if (!suppressSlotChange)
			{
				slotEditedManually = true;
			}
		};
		sourceCombo.SelectionChanged += delegate
		{
			if (!slotEditedManually && sourceCombo.SelectedItem is GachaUploadSourceOption gachaUploadSourceOption)
			{
				suppressSlotChange = true;
				slotBox.Text = gachaUploadSourceOption.SuggestedSlot;
				suppressSlotChange = false;
			}
		};
		CheckBox overwriteCheck = new CheckBox
		{
			Content = "CloudSync_OverwriteExistingCheck".GetLocalized(),
			IsChecked = true,
			Visibility = ((options.Count <= 0) ? Visibility.Collapsed : Visibility.Visible)
		};
		Button uploadBtn = new Button
		{
			Content = "CloudSync_GachaUploadBtn".GetLocalized(),
			Style = (Style)Application.Current.Resources["AccentButtonStyle"],
			HorizontalAlignment = HorizontalAlignment.Left,
			Visibility = ((options.Count <= 0) ? Visibility.Collapsed : Visibility.Visible)
		};
		TextBlock quotaSummaryText = new TextBlock
		{
			FontSize = 12.0,
			TextWrapping = TextWrapping.Wrap,
			Foreground = (Brush)Application.Current.Resources["TextFillColorSecondaryBrush"],
			Text = "CloudSync_LoadingArchivesText".GetLocalized()
		};
		StackPanel listPanel = new StackPanel
		{
			Spacing = 6.0,
			HorizontalAlignment = HorizontalAlignment.Stretch
		};
		ScrollViewer item2 = new ScrollViewer
		{
			Content = listPanel,
			MaxHeight = maxHeight,
			HorizontalAlignment = HorizontalAlignment.Stretch,
			HorizontalScrollMode = ScrollMode.Disabled,
			HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
			VerticalScrollBarVisibility = ScrollBarVisibility.Auto
		};
		Button refreshBtn = new Button
		{
			Content = "CloudSync_RefreshListBtn".GetLocalized()
		};
		Button button = new Button
		{
			Content = "CloudSync_OpenCenterBtn".GetLocalized()
		};
		Grid grid = new Grid
		{
			ColumnSpacing = 8.0,
			HorizontalAlignment = HorizontalAlignment.Stretch
		};
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		Grid.SetColumn(quotaSummaryText, 0);
		Grid.SetColumn(refreshBtn, 1);
		Grid.SetColumn(button, 2);
		quotaSummaryText.VerticalAlignment = VerticalAlignment.Center;
		grid.Children.Add(quotaSummaryText);
		grid.Children.Add(refreshBtn);
		grid.Children.Add(button);
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 10.0,
			HorizontalAlignment = HorizontalAlignment.Stretch,
			MaxWidth = maxWidth
		};
		stackPanel.Children.Add(feedbackBar);
		stackPanel.Children.Add(item);
		stackPanel.Children.Add(sourceCombo);
		stackPanel.Children.Add(slotBox);
		stackPanel.Children.Add(overwriteCheck);
		stackPanel.Children.Add(uploadBtn);
		stackPanel.Children.Add(new Border
		{
			Height = 1.0,
			Background = (Brush)Application.Current.Resources["DividerStrokeColorDefaultBrush"],
			Margin = new Thickness(0.0, 4.0, 0.0, 2.0)
		});
		stackPanel.Children.Add(grid);
		stackPanel.Children.Add(item2);
		ContentDialog obj = new ContentDialog
		{
			Title = "CloudSync_GachaTitle".GetLocalized(),
			Content = stackPanel,
			CloseButtonText = "CloudSync_CloseBtn".GetLocalized(),
			DefaultButton = ContentDialogButton.Close,
			MaxWidth = num5,
			XamlRoot = base.Content.XamlRoot,
			Resources = 
			{
				[(object)"ContentDialogMinWidth"] = num6,
				[(object)"ContentDialogMaxWidth"] = num5
			}
		};
		uploadBtn.Click += async delegate
		{
			string slot = slotBox.Text.Trim();
			if (!cloudSync.IsValidSlotName(slot))
			{
				ShowFeedback(InfoBarSeverity.Warning, "CloudSync_HintTitle".GetLocalized(), cloudSync.FormatFriendlyError("INVALID_DATA_SLOT", null, 400));
			}
			else
			{
				string text = BuildSelectedUigfJsonOrShowError();
				if (!string.IsNullOrEmpty(text))
				{
					uploadBtn.IsEnabled = false;
					try
					{
						CloudApiResult<CloudUploadResultData> cloudApiResult = await cloudSync.UploadArchiveAsync("uigf", slot, text, overwriteCheck.IsChecked == true);
						if (cloudApiResult.Ok)
						{
							string resourceKey = ((cloudApiResult.Data?.Overwritten ?? false) ? "CloudSync_MsgOverwritten" : "CloudSync_MsgUploadedNew");
							ShowFeedback(InfoBarSeverity.Success, "CloudSync_MsgUploadSuccess".GetLocalized(), string.Format(resourceKey.GetLocalized(), slot));
							await LoadCloudListAsync();
						}
						else
						{
							ShowFeedback(InfoBarSeverity.Error, "CloudSync_MsgUploadFailedTitle".GetLocalized(), cloudSync.FormatFriendlyError(cloudApiResult.Code, cloudApiResult.Message, cloudApiResult.HttpStatusCode));
						}
					}
					finally
					{
						uploadBtn.IsEnabled = true;
					}
				}
			}
		};
		refreshBtn.Click += async delegate
		{
			await LoadCloudListAsync();
		};
		button.Click += delegate
		{
			CloudSyncWindow.ShowOrActivate("Archives");
		};
		LoadCloudListAsync();
		await obj.ShowAsync();
		string BuildSelectedUigfJsonOrShowError()
		{
			List<string> list = (sourceCombo.SelectedItem as GachaUploadSourceOption)?.Uids;
			if (list == null || list.Count == 0)
			{
				ShowFeedback(InfoBarSeverity.Warning, "CloudSync_GachaExportErrorTitle".GetLocalized(), "CloudSync_GachaNoRecordsSelected".GetLocalized());
				return string.Empty;
			}
			string text = ViewModel.BuildStrictUigfV4Json(list);
			if (string.IsNullOrWhiteSpace(text))
			{
				ShowFeedback(InfoBarSeverity.Warning, "CloudSync_GachaExportErrorTitle".GetLocalized(), "CloudSync_GachaNoRecordsSelected".GetLocalized());
				return string.Empty;
			}
			return text;
		}
		async Task LoadCloudListAsync()
		{
			uploadBtn.IsEnabled = false;
			refreshBtn.IsEnabled = false;
			listPanel.Children.Clear();
			CloudApiResult<CloudArchiveListData> cloudApiResult = await cloudSync.ListArchivesAsync("uigf");
			uploadBtn.IsEnabled = options.Count > 0;
			refreshBtn.IsEnabled = true;
			if (!cloudApiResult.Ok || cloudApiResult.Data == null)
			{
				quotaSummaryText.Text = "CloudSync_ArchivesLoadFailedTitle".GetLocalized();
				ShowFeedback(cloudApiResult.IsAccountLocked ? InfoBarSeverity.Warning : InfoBarSeverity.Error, "CloudSync_ArchivesLoadFailedTitle".GetLocalized(), cloudSync.FormatFriendlyError(cloudApiResult.Code, cloudApiResult.Message, cloudApiResult.HttpStatusCode));
			}
			else
			{
				quotaSummaryText.Text = string.Format("CloudSync_GachaListSummary".GetLocalized(), cloudApiResult.Data.Archives.Count, cloudApiResult.Data.FileCount, cloudApiResult.Data.FileCountLimit, CloudArchiveItem.FormatBytes(cloudApiResult.Data.R2BytesUsed), CloudArchiveItem.FormatBytes(cloudApiResult.Data.R2BytesLimit));
				if (cloudApiResult.Data.Archives.Count != 0)
				{
					foreach (CloudArchiveItem archive in cloudApiResult.Data.Archives)
					{
						Grid grid2 = new Grid
						{
							ColumnSpacing = 10.0,
							Padding = new Thickness(6.0, 6.0, 6.0, 8.0),
							HorizontalAlignment = HorizontalAlignment.Stretch,
							BorderBrush = (Brush)Application.Current.Resources["DividerStrokeColorDefaultBrush"],
							BorderThickness = new Thickness(0.0, 0.0, 0.0, 1.0)
						};
						grid2.ColumnDefinitions.Add(new ColumnDefinition
						{
							Width = new GridLength(1.0, GridUnitType.Star)
						});
						grid2.ColumnDefinitions.Add(new ColumnDefinition
						{
							Width = GridLength.Auto
						});
						StackPanel stackPanel2 = new StackPanel
						{
							VerticalAlignment = VerticalAlignment.Center,
							MinWidth = 0.0
						};
						TextBlock textBlock = new TextBlock
						{
							Text = archive.Slot,
							FontWeight = FontWeights.SemiBold,
							TextTrimming = TextTrimming.CharacterEllipsis
						};
						ToolTipService.SetToolTip(textBlock, archive.Slot);
						stackPanel2.Children.Add(textBlock);
						stackPanel2.Children.Add(new TextBlock
						{
							Text = archive.SizeSummary + " · " + archive.UpdatedAtLocalText,
							FontSize = 11.0,
							TextTrimming = TextTrimming.CharacterEllipsis,
							Foreground = (Brush)Application.Current.Resources["TextFillColorSecondaryBrush"]
						});
						StackPanel stackPanel3 = new StackPanel
						{
							Orientation = Orientation.Horizontal,
							Spacing = 4.0,
							VerticalAlignment = VerticalAlignment.Center
						};
						Button importBtn = new Button
						{
							Content = "CloudSync_GachaImportBtn".GetLocalized(),
							FontSize = 12.0,
							Padding = new Thickness(8.0, 4.0, 8.0, 4.0)
						};
						Button overwriteBtn = new Button
						{
							Content = "CloudSync_BtnOverwrite".GetLocalized(),
							FontSize = 12.0,
							Padding = new Thickness(8.0, 4.0, 8.0, 4.0),
							IsEnabled = (options.Count > 0)
						};
						Button renameBtn = new Button
						{
							Content = "CloudSync_BtnRename".GetLocalized(),
							FontSize = 12.0,
							Padding = new Thickness(8.0, 4.0, 8.0, 4.0)
						};
						Button deleteBtn = new Button
						{
							Content = "CloudSync_BtnDelete".GetLocalized(),
							FontSize = 12.0,
							Padding = new Thickness(8.0, 4.0, 8.0, 4.0),
							Foreground = (Brush)Application.Current.Resources["SystemFillColorCriticalBrush"]
						};
						importBtn.Click += async delegate
						{
							importBtn.IsEnabled = false;
							try
							{
								CloudPullResult cloudPullResult = await cloudSync.PullArchiveAsync("uigf", archive.Slot);
								if (!cloudPullResult.Ok)
								{
									ShowFeedback(InfoBarSeverity.Error, "CloudSync_DownloadFailedTitle".GetLocalized(), cloudSync.FormatFriendlyError(cloudPullResult.Code, cloudPullResult.Message, cloudPullResult.HttpStatusCode));
								}
								else
								{
									var (flag, num7, num8, _) = await ViewModel.ImportUigfJsonFromCloudAsync(cloudPullResult.JsonContent);
									if (!flag)
									{
										ShowFeedback(InfoBarSeverity.Error, "CloudSync_AchievementImportFailedTitle".GetLocalized(), "CloudSync_ErrInvalidFormat".GetLocalized());
									}
									else
									{
										ShowFeedback(InfoBarSeverity.Success, "CloudSync_AchievementImportSuccessTitle".GetLocalized(), string.Format("CloudSync_GachaImportedMsg".GetLocalized(), archive.Slot, num7, num8));
									}
								}
							}
							finally
							{
								importBtn.IsEnabled = true;
							}
						};
						overwriteBtn.Click += delegate
						{
							StackPanel stackPanel4 = new StackPanel
							{
								Spacing = 8.0,
								MaxWidth = 240.0
							};
							stackPanel4.Children.Add(new TextBlock
							{
								Text = string.Format("CloudSync_GachaConfirmOverwriteMsg".GetLocalized(), archive.Slot),
								TextWrapping = TextWrapping.Wrap,
								FontSize = 12.0
							});
							Button button2 = new Button
							{
								Content = "CloudSync_ConfirmOverwriteBtn".GetLocalized(),
								Style = (Style)Application.Current.Resources["AccentButtonStyle"],
								HorizontalAlignment = HorizontalAlignment.Stretch
							};
							stackPanel4.Children.Add(button2);
							Flyout flyout = new Flyout
							{
								Content = stackPanel4
							};
							button2.Click += async delegate
							{
								flyout.Hide();
								string text = BuildSelectedUigfJsonOrShowError();
								if (!string.IsNullOrEmpty(text))
								{
									CloudApiResult<CloudUploadResultData> cloudApiResult2 = await cloudSync.UploadArchiveAsync("uigf", archive.Slot, text);
									if (cloudApiResult2.Ok)
									{
										ShowFeedback(InfoBarSeverity.Success, "CloudSync_OverwriteSuccessTitle".GetLocalized(), string.Format("CloudSync_MsgOverwritten".GetLocalized(), archive.Slot));
										await LoadCloudListAsync();
									}
									else
									{
										ShowFeedback(InfoBarSeverity.Error, "CloudSync_OverwriteFailedTitle".GetLocalized(), cloudSync.FormatFriendlyError(cloudApiResult2.Code, cloudApiResult2.Message, cloudApiResult2.HttpStatusCode));
									}
								}
							};
							flyout.ShowAt(overwriteBtn);
						};
						renameBtn.Click += delegate
						{
							TextBox newBox = new TextBox
							{
								Text = archive.Slot,
								MaxLength = 64,
								Width = 220.0,
								Header = "CloudSync_RenameNewHeader".GetLocalized(),
								PlaceholderText = "CloudSync_ArchiveNamePlaceholder".GetLocalized()
							};
							Button button2 = new Button
							{
								Content = "CloudSync_RenameConfirmBtn".GetLocalized(),
								Style = (Style)Application.Current.Resources["AccentButtonStyle"],
								HorizontalAlignment = HorizontalAlignment.Stretch
							};
							StackPanel content = new StackPanel
							{
								Spacing = 8.0,
								Children = 
								{
									(UIElement)newBox,
									(UIElement)button2
								}
							};
							Flyout flyout = new Flyout
							{
								Content = content
							};
							button2.Click += async delegate
							{
								string nextName = newBox.Text.Trim();
								flyout.Hide();
								if (!string.IsNullOrWhiteSpace(nextName) && !(nextName == archive.Slot))
								{
									CloudApiResult<CloudRenameResultData> cloudApiResult2 = await cloudSync.RenameArchiveAsync("uigf", archive.Slot, nextName);
									if (cloudApiResult2.Ok)
									{
										ShowFeedback(InfoBarSeverity.Success, "CloudSync_RenameSuccessTitle".GetLocalized(), string.Format("CloudSync_MsgRenameSuccess".GetLocalized(), nextName));
										await LoadCloudListAsync();
									}
									else
									{
										ShowFeedback(InfoBarSeverity.Error, "CloudSync_RenameFailedTitle".GetLocalized(), cloudSync.FormatFriendlyError(cloudApiResult2.Code, cloudApiResult2.Message, cloudApiResult2.HttpStatusCode));
									}
								}
							};
							flyout.ShowAt(renameBtn);
						};
						deleteBtn.Click += delegate
						{
							StackPanel stackPanel4 = new StackPanel
							{
								Spacing = 8.0,
								MaxWidth = 220.0
							};
							stackPanel4.Children.Add(new TextBlock
							{
								Text = string.Format("CloudSync_DeleteArchiveMsg".GetLocalized(), archive.Slot),
								TextWrapping = TextWrapping.Wrap,
								FontSize = 12.0
							});
							Button button2 = new Button
							{
								Content = "CloudSync_DeleteConfirmBtn".GetLocalized(),
								Background = new SolidColorBrush(Color.FromArgb(byte.MaxValue, 200, 50, 50)),
								Foreground = new SolidColorBrush(Colors.White),
								HorizontalAlignment = HorizontalAlignment.Stretch
							};
							stackPanel4.Children.Add(button2);
							Flyout flyout = new Flyout
							{
								Content = stackPanel4
							};
							button2.Click += async delegate
							{
								flyout.Hide();
								CloudApiResult<CloudDeleteResultData> cloudApiResult2 = await cloudSync.DeleteArchiveAsync("uigf", archive.Slot);
								if (cloudApiResult2.Ok)
								{
									ShowFeedback(InfoBarSeverity.Success, "CloudSync_DeleteSuccessTitle".GetLocalized(), string.Format("CloudSync_MsgDeleteSuccess".GetLocalized(), archive.Slot));
									await LoadCloudListAsync();
								}
								else
								{
									ShowFeedback(InfoBarSeverity.Error, "CloudSync_DeleteFailedTitle".GetLocalized(), cloudSync.FormatFriendlyError(cloudApiResult2.Code, cloudApiResult2.Message, cloudApiResult2.HttpStatusCode));
								}
							};
							flyout.ShowAt(deleteBtn);
						};
						stackPanel3.Children.Add(importBtn);
						stackPanel3.Children.Add(overwriteBtn);
						stackPanel3.Children.Add(renameBtn);
						stackPanel3.Children.Add(deleteBtn);
						Grid.SetColumn(stackPanel2, 0);
						Grid.SetColumn(stackPanel3, 1);
						grid2.Children.Add(stackPanel2);
						grid2.Children.Add(stackPanel3);
						listPanel.Children.Add(grid2);
					}
					return;
				}
				listPanel.Children.Add(new TextBlock
				{
					Text = "CloudSync_GachaEmptyCloud".GetLocalized(),
					FontSize = 12.0,
					Opacity = 0.65,
					Margin = new Thickness(0.0, 12.0, 0.0, 12.0),
					HorizontalAlignment = HorizontalAlignment.Center
				});
			}
		}
		void ShowFeedback(InfoBarSeverity severity, string title, string msg)
		{
			feedbackBar.Severity = severity;
			feedbackBar.Title = title;
			feedbackBar.Message = msg;
			feedbackBar.IsOpen = true;
		}
	}

	private async void OnAboutButtonClick(object sender, RoutedEventArgs e)
	{
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 8.0
		};
		stackPanel.Children.Add(new TextBlock
		{
			Text = "GachaAnalysis_UigfSupportDesc".GetLocalized(),
			TextWrapping = TextWrapping.Wrap
		});
		stackPanel.Children.Add(new HyperlinkButton
		{
			Content = "UIGF-Org",
			NavigateUri = new Uri("https://uigf.org/")
		});
		StackPanel stackPanel2 = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Spacing = 8.0,
			Margin = new Thickness(0.0, 4.0, 0.0, 0.0)
		};
		stackPanel2.Children.Add(new FontIcon
		{
			Glyph = "\ue734",
			FontSize = 16.0,
			Foreground = (Brush)Application.Current.Resources["SystemFillColorCautionBrush"]
		});
		stackPanel2.Children.Add(new TextBlock
		{
			Text = "GachaAnalysis_UigfPartnerBadge".GetLocalized(),
			VerticalAlignment = VerticalAlignment.Center,
			FontWeight = FontWeights.SemiBold
		});
		stackPanel.Children.Add(stackPanel2);
		await new ContentDialog
		{
			Title = "GachaAnalysis_About".GetLocalized(),
			Content = stackPanel,
			CloseButtonText = "CloseBtn".GetLocalized(),
			DefaultButton = ContentDialogButton.Close,
			XamlRoot = base.Content.XamlRoot
		}.ShowAsync();
	}

	private async void OnDeleteGachaDataClick(object sender, RoutedEventArgs e)
	{
		string deleteUid = ViewModel.SelectedUid;
		if (string.IsNullOrEmpty(ViewModel.SelectedUid))
		{
			await new ContentDialog
			{
				Title = "Common_Notice".GetLocalized(),
				Content = "GachaAnalysis_NoAccountDeleteHint".GetLocalized(),
				CloseButtonText = "Common_GotIt".GetLocalized(),
				DefaultButton = ContentDialogButton.Close,
				XamlRoot = base.Content.XamlRoot
			}.ShowAsync();
		}
		else if (await new ContentDialog
		{
			Title = "Common_Warning".GetLocalized(),
			Content = string.Format("GachaAnalysis_ConfirmDeleteRecords_Format".GetLocalized(), ViewModel.SelectedUid),
			PrimaryButtonText = "Title_ConfirmDelete".GetLocalized(),
			CloseButtonText = "CancelBtn".GetLocalized(),
			DefaultButton = ContentDialogButton.Close,
			XamlRoot = base.Content.XamlRoot
		}.ShowAsync() == ContentDialogResult.Primary)
		{
			await ViewModel.ClearGachaDataAsync(deleteUid);
		}
	}

	private async void OnMiYouSheLoginClick(object sender, RoutedEventArgs e)
	{
		await PerformMiYouSheFetchAsync(incremental: false);
	}

	private async void OnMiYouSheFullUpdateClick(object sender, RoutedEventArgs e)
	{
		await PerformMiYouSheFetchAsync(incremental: false);
	}

	private async void OnMiYouSheIncrementalUpdateClick(object sender, RoutedEventArgs e)
	{
		await PerformMiYouSheFetchAsync(incremental: true);
	}

	private async Task PerformMiYouSheFetchAsync(bool incremental)
	{
		if (ViewModel.IsFetching || ViewModel.IsScraping)
		{
			return;
		}
		AccountManager service = App.GetService<AccountManager>();
		bool flag = service.GetAllAccounts().Any((AccountEntry a) => a.ServerType == "cn");
		if (!flag && service.GetActiveAccountEntry()?.ServerType == "os")
		{
			await new ContentDialog
			{
				Title = "GachaAnalysis_OsNotSupportedTitle".GetLocalized(),
				Content = "GachaAnalysis_OsNotSupportedDesc".GetLocalized(),
				CloseButtonText = "Common_GotIt".GetLocalized(),
				DefaultButton = ContentDialogButton.Close,
				XamlRoot = base.Content.XamlRoot
			}.ShowAsync();
		}
		else if (!flag)
		{
			await new ContentDialog
			{
				Title = "GachaAnalysis_NotLoggedInTitle".GetLocalized(),
				Content = "GachaAnalysis_NotLoggedInDesc".GetLocalized(),
				CloseButtonText = "Common_GotIt".GetLocalized(),
				DefaultButton = ContentDialogButton.Close,
				XamlRoot = base.Content.XamlRoot
			}.ShowAsync();
			if (App.MainWindow is MainWindow mainWindow)
			{
				await mainWindow.NavigateToAccountPageAsync();
			}
		}
		else
		{
			await ViewModel.FetchFromMiYouSheCommand.ExecuteAsync(incremental);
		}
	}

	private async void OnGameCacheFetchClick(object sender, RoutedEventArgs e)
	{
		if (!ViewModel.IsFetching && !ViewModel.IsScraping && await new ContentDialog
		{
			Title = "GachaAnalysis_GetViaGame".GetLocalized(),
			Content = new TextBlock
			{
				Text = "GachaAnalysis_CacheInstructions".GetLocalized(),
				TextWrapping = TextWrapping.Wrap,
				MaxWidth = 440.0
			},
			PrimaryButtonText = "GachaAnalysis_CacheStart".GetLocalized(),
			CloseButtonText = "CancelBtn".GetLocalized(),
			DefaultButton = ContentDialogButton.Primary,
			XamlRoot = base.Content.XamlRoot
		}.ShowAsync() == ContentDialogResult.Primary)
		{
			await ViewModel.FetchFromGameCacheCommand.ExecuteAsync(null);
		}
	}

	private async void OnUrlFetchClick(object sender, RoutedEventArgs e)
	{
		if (!ViewModel.IsFetching && !ViewModel.IsScraping)
		{
			TextBox urlBox = new TextBox
			{
				AcceptsReturn = true,
				TextWrapping = TextWrapping.Wrap,
				Height = 120.0,
				Text = (ViewModel.GachaUrl ?? ""),
				PlaceholderText = "GachaAnalysis_UrlPlaceholder".GetLocalized()
			};
			StackPanel stackPanel = new StackPanel
			{
				Spacing = 12.0
			};
			stackPanel.Children.Add(new TextBlock
			{
				Text = "GachaAnalysis_UrlInstruction".GetLocalized(),
				FontSize = 12.0,
				Foreground = (Brush)Application.Current.Resources["TextFillColorSecondaryBrush"],
				TextWrapping = TextWrapping.Wrap
			});
			stackPanel.Children.Add(urlBox);
			if (await new ContentDialog
			{
				Title = "GachaAnalysis_UrlDialogTitle".GetLocalized(),
				Content = stackPanel,
				PrimaryButtonText = "GachaAnalysis_CacheStart".GetLocalized(),
				CloseButtonText = "CancelBtn".GetLocalized(),
				DefaultButton = ContentDialogButton.Primary,
				XamlRoot = base.Content.XamlRoot
			}.ShowAsync() == ContentDialogResult.Primary)
			{
				ViewModel.GachaUrl = urlBox.Text;
				ViewModel.FetchGachaDataCommand.Execute(null);
			}
		}
	}

	private async Task<InMemoryRandomAccessStream> RenderElementToStreamAsync(UIElement element)
	{
		AnalysisExportButtons.Visibility = Visibility.Collapsed;
		AnalysisExportLogo.Visibility = Visibility.Visible;
		AnalysisExportTarget.Background = ((Brush)Application.Current.Resources["ApplicationPageBackgroundThemeBrush"]) ?? new SolidColorBrush(Colors.Transparent);
		TaskCompletionSource tcs = new TaskCompletionSource();
		base.DispatcherQueue.TryEnqueue(delegate
		{
			tcs.SetResult();
		});
		await tcs.Task;
		try
		{
			RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap();
			await renderTargetBitmap.RenderAsync(element);
			IBuffer pixels = await renderTargetBitmap.GetPixelsAsync();
			InMemoryRandomAccessStream stream = new InMemoryRandomAccessStream();
			BitmapEncoder obj = await BitmapEncoder.CreateAsync(BitmapEncoder.PngEncoderId, stream);
			obj.SetPixelData(BitmapPixelFormat.Bgra8, BitmapAlphaMode.Premultiplied, (uint)renderTargetBitmap.PixelWidth, (uint)renderTargetBitmap.PixelHeight, 96.0, 96.0, pixels.ToArray());
			await obj.FlushAsync();
			return stream;
		}
		finally
		{
			AnalysisExportButtons.Visibility = Visibility.Visible;
			AnalysisExportLogo.Visibility = Visibility.Collapsed;
			AnalysisExportTarget.Background = null;
		}
	}

	private async void ShowDialogMessage(string title, string content)
	{
		await new ContentDialog
		{
			Title = title,
			Content = content,
			CloseButtonText = "Common_GotIt".GetLocalized(),
			DefaultButton = ContentDialogButton.Close,
			XamlRoot = base.Content.XamlRoot
		}.ShowAsync();
	}

	private async void OnCopyAnalysisImageClick(object sender, RoutedEventArgs e)
	{
		_ = 1;
		try
		{
			using InMemoryRandomAccessStream stream = await RenderElementToStreamAsync(AnalysisExportTarget);
			stream.Seek(0uL);
			DataPackage dataPackage = new DataPackage();
			dataPackage.SetBitmap(RandomAccessStreamReference.CreateFromStream(stream));
			Clipboard.SetContent(dataPackage);
			for (int i = 0; i < 5; i++)
			{
				try
				{
					Clipboard.Flush();
				}
				catch (COMException) when (i < 4)
				{
					await Task.Delay(100);
					continue;
				}
				break;
			}
			ShowDialogMessage("Common_CopySuccess".GetLocalized(), "GachaAnalysis_CopyImageSuccess".GetLocalized());
		}
		catch (Exception ex2)
		{
			ShowDialogMessage("Common_CopyFailed".GetLocalized(), ex2.Message);
		}
	}

	private async void OnSaveAnalysisImageClick(object sender, RoutedEventArgs e)
	{
		_ = 1;
		try
		{
			string path = await FilePickerService.PickSaveFileAsync(this, new(string, string[])[1] { ("GachaAnalysis_PngImage".GetLocalized(), new string[1] { ".png" }) }, string.Format("GachaAnalysis_ExportImageFilename_Format".GetLocalized(), ViewModel.SelectedUid, DateTime.Now), PickerLocationId.PicturesLibrary, delegate(string msg)
			{
				ShowDialogMessage("ErrorTitle".GetLocalized(), msg);
			});
			if (string.IsNullOrEmpty(path))
			{
				return;
			}
			using InMemoryRandomAccessStream inMemoryRandomAccessStream = await RenderElementToStreamAsync(AnalysisExportTarget);
			inMemoryRandomAccessStream.Seek(0uL);
			using FileStream destination = new FileStream(path, FileMode.Create, FileAccess.Write);
			inMemoryRandomAccessStream.AsStream().CopyTo(destination);
			ShowDialogMessage("GachaAnalysis_SaveSuccessTitle".GetLocalized(), "GachaAnalysis_SaveImageSuccess".GetLocalized());
		}
		catch (Exception ex)
		{
			ShowDialogMessage("GachaAnalysis_SaveFailedTitle".GetLocalized(), string.Format("Common_DetailInfo_Format".GetLocalized(), ex.Message));
		}
	}

	private async void OnWindowFirstActivated(object sender, WindowActivatedEventArgs e)
	{
		if (_firstActivated)
		{
			_firstActivated = false;
			base.Activated -= OnWindowFirstActivated;
			base.DispatcherQueue.TryEnqueue(DispatcherQueuePriority.Low, async delegate
			{
				await ViewModel.LoadSavedGachaDataAsync();
				await ViewModel.InitializeSharedRolesAsync();
			});
		}
	}

	private async void OnOverviewTabClick(object sender, RoutedEventArgs e)
	{
		await ViewModel.ShowOverviewAsync();
		UpdateTabIndicator();
	}

	private async void OnAnalysisTabClick(object sender, RoutedEventArgs e)
	{
		await ViewModel.ShowAnalysisAsync();
		UpdateTabIndicator();
	}

	private void UpdateTabIndicator()
	{
		if (GachaTabPivot == null)
		{
			return;
		}
		int num = (_lastTabIndex = (ViewModel.IsHistorySelected ? 2 : ((!ViewModel.IsOverviewSelected) ? 1 : 0)));
		if (GachaTabPivot.SelectedIndex == num)
		{
			return;
		}
		_updatingTabSelection = true;
		try
		{
			GachaTabPivot.SelectedIndex = num;
		}
		finally
		{
			_updatingTabSelection = false;
		}
	}

	private async void OnGachaTabPivotSelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (_updatingTabSelection)
		{
			return;
		}
		int selectedIndex = GachaTabPivot.SelectedIndex;
		if (selectedIndex < 0 || selectedIndex == _lastTabIndex)
		{
			return;
		}
		_lastTabIndex = selectedIndex;
		Task task;
		UIElement targetElement;
		switch (selectedIndex)
		{
		case 0:
			task = ViewModel.ShowOverviewAsync();
			targetElement = (ViewModel.IsCardViewMode ? OverviewCardScrollViewer : OverviewListScrollViewer);
			break;
		case 1:
			task = ViewModel.ShowAnalysisAsync();
			targetElement = AnalysisSectionRoot;
			break;
		default:
			task = ViewModel.ShowHistoryAsync();
			targetElement = HistorySectionRoot;
			break;
		}
		if (targetElement != null)
		{
			base.DispatcherQueue.TryEnqueue(delegate
			{
				PlaySectionTransition(targetElement);
			});
		}
		await task;
		if (selectedIndex == 1)
		{
			base.DispatcherQueue.TryEnqueue(PlayAnalysisChartAnimations);
		}
		UpdateTabIndicator();
	}

	private void OnListViewModeClick(object sender, RoutedEventArgs e)
	{
		if (!ViewModel.IsCardViewMode)
		{
			ListViewModeButton.IsChecked = true;
			return;
		}
		ViewModel.IsCardViewMode = false;
		base.DispatcherQueue.TryEnqueue(delegate
		{
			PlaySectionTransition(OverviewListScrollViewer);
		});
	}

	private void OnCardViewModeClick(object sender, RoutedEventArgs e)
	{
		if (ViewModel.IsCardViewMode)
		{
			CardViewModeButton.IsChecked = true;
			return;
		}
		ViewModel.IsCardViewMode = true;
		base.DispatcherQueue.TryEnqueue(delegate
		{
			PlaySectionTransition(OverviewCardScrollViewer);
		});
	}

	private async void OnUidComboBoxSelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (!ViewModel.IsUpdatingRoleList && sender is ComboBox { SelectedItem: string selectedItem } comboBox)
		{
			if (selectedItem == GachaAnalysisViewModel.AddNewUserItem)
			{
				_ = ViewModel.SelectedUid;
				comboBox.SelectedItem = null;
				await ViewModel.AddNewUserCommand.ExecuteAsync(null);
			}
			else
			{
				await ViewModel.SwitchUidCommand.ExecuteAsync(selectedItem);
			}
		}
	}

	public GachaAnalysisWindow()
	{
		ViewModel = App.GetService<GachaAnalysisViewModel>();
		InitializeComponent();
		RootGrid.DataContext = this;
		base.ExtendsContentIntoTitleBar = true;
		WindowManagerHelper.ResizeWithDpi(base.AppWindow, this, 1120, 720);
		WindowManagerHelper.CenterWindowOnScreen(base.AppWindow, 1120.0, 720.0);
		LoadingRing.IsActive = true;
		ViewModel.GetWindow = () => this;
		ViewModel.RequestMetadataScrapeAction = async delegate
		{
			await ViewModel.FetchMetadataFromApiAsync();
		};
		base.Activated += OnWindowFirstActivated;
		ViewModel.OnUidMismatchAsync = async delegate(string currentUid, string incomingUid)
		{
			TaskCompletionSource<bool> tcs = new TaskCompletionSource<bool>();
			base.DispatcherQueue.TryEnqueue(async delegate
			{
				ContentDialogResult contentDialogResult = await new ContentDialog
				{
					Title = "GachaAnalysis_DifferentAccountTitle".GetLocalized(),
					Content = string.Format("GachaAnalysis_DifferentAccountContent_Format".GetLocalized(), currentUid, incomingUid),
					PrimaryButtonText = "GachaAnalysis_CreateNewArchive".GetLocalized(),
					CloseButtonText = "CancelBtn".GetLocalized(),
					DefaultButton = ContentDialogButton.Primary,
					XamlRoot = base.Content.XamlRoot
				}.ShowAsync();
				tcs.TrySetResult(contentDialogResult == ContentDialogResult.Primary);
			});
			return await tcs.Task;
		};
		ViewModel.OnShowConfirmDialogAsync = async delegate(string title, string content, string buttonText)
		{
			TaskCompletionSource tcs = new TaskCompletionSource();
			base.DispatcherQueue.TryEnqueue(async delegate
			{
				await new ContentDialog
				{
					Title = title,
					Content = content,
					PrimaryButtonText = (buttonText ?? "Common_Confirm".GetLocalized()),
					DefaultButton = ContentDialogButton.Primary,
					XamlRoot = base.Content.XamlRoot
				}.ShowAsync();
				tcs.TrySetResult();
			});
			await tcs.Task;
		};
		ViewModel.OnErrorAction = delegate(string msg)
		{
			base.DispatcherQueue.TryEnqueue(async delegate
			{
				await new ContentDialog
				{
					Title = "GachaAnalysis_FetchFailedTitle".GetLocalized(),
					Content = msg,
					CloseButtonText = "Common_GotIt".GetLocalized(),
					DefaultButton = ContentDialogButton.Close,
					XamlRoot = base.Content.XamlRoot
				}.ShowAsync();
			});
		};
		ViewModel.OnRequireReLoginAsync = async delegate(string message)
		{
			TaskCompletionSource tcs = new TaskCompletionSource();
			base.DispatcherQueue.TryEnqueue(async delegate
			{
				_ = 1;
				try
				{
					if (await new ContentDialog
					{
						Title = "GachaAnalysis_ReloginTitle".GetLocalized(),
						Content = message,
						PrimaryButtonText = "GachaAnalysis_GoToLogin".GetLocalized(),
						CloseButtonText = "CancelBtn".GetLocalized(),
						DefaultButton = ContentDialogButton.Primary,
						XamlRoot = base.Content.XamlRoot
					}.ShowAsync() == ContentDialogResult.Primary && App.MainWindow is MainWindow mainWindow)
					{
						await mainWindow.NavigateToAccountPageAsync();
					}
				}
				finally
				{
					tcs.TrySetResult();
				}
			});
			await tcs.Task;
		};
		ViewModel.SubscribeToRoleChanges();
		base.Closed += delegate
		{
			ViewModel.CleanupRoleChanges();
		};
		ViewModel.PropertyChanged += delegate(object? s, PropertyChangedEventArgs e)
		{
			if (e.PropertyName == "IsDataLoaded" && ViewModel.IsDataLoaded)
			{
				base.DispatcherQueue.TryEnqueue(delegate
				{
					LoadingRing.IsActive = false;
					EmptyStatePanel.Visibility = (ViewModel.HasGachaData ? Visibility.Collapsed : Visibility.Visible);
					if (!string.IsNullOrEmpty(ViewModel.SelectedUid))
					{
						UidComboBox.SelectedItem = ViewModel.SelectedUid;
					}
					if (ViewModel.HasGachaData && ViewModel.IsOverviewSelected)
					{
						UIElement target = (ViewModel.IsCardViewMode ? OverviewCardScrollViewer : OverviewListScrollViewer);
						PlaySectionTransition(target);
					}
				});
			}
			else if (e.PropertyName == "HasGachaData")
			{
				base.DispatcherQueue.TryEnqueue(delegate
				{
					if (ViewModel.IsDataLoaded)
					{
						EmptyStatePanel.Visibility = (ViewModel.HasGachaData ? Visibility.Collapsed : Visibility.Visible);
					}
				});
			}
			else if (e.PropertyName == "IsOverviewSelected" || e.PropertyName == "IsHistorySelected")
			{
				base.DispatcherQueue.TryEnqueue(UpdateTabIndicator);
			}
		};
		_updatingTabSelection = false;
		UpdateTabIndicator();
		ViewModel.IsDataLoaded = false;
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Windows/GachaAnalysisWindow.xaml");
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
			RootGrid = target.As<Grid>();
			break;
		case 36:
			UidComboBox = target.As<ComboBox>();
			UidComboBox.SelectionChanged += OnUidComboBoxSelectionChanged;
			break;
		case 37:
			LoadingRing = target.As<ProgressRing>();
			break;
		case 38:
			EmptyStatePanel = target.As<StackPanel>();
			break;
		case 39:
			OverviewListScrollViewer = target.As<ScrollViewer>();
			OverviewListScrollViewer.PointerWheelChanged += OnHorizontalScrollViewerPointerWheelChanged;
			break;
		case 40:
			OverviewCardScrollViewer = target.As<ScrollViewer>();
			break;
		case 41:
			AnalysisSectionRoot = target.As<Grid>();
			break;
		case 42:
			HistorySectionRoot = target.As<Grid>();
			break;
		case 66:
			AnalysisContentScrollViewer = target.As<ScrollViewer>();
			break;
		case 67:
			AnalysisExportTarget = target.As<Border>();
			break;
		case 69:
		{
			ScrollViewer scrollViewer4 = target.As<ScrollViewer>();
			scrollViewer4.Loaded += OnChartScrollViewerLoaded;
			scrollViewer4.SizeChanged += OnChartScrollViewerSizeChanged;
			scrollViewer4.PointerWheelChanged += OnHorizontalScrollViewerPointerWheelChanged;
			break;
		}
		case 70:
			MonthlyPullsChart = target.As<ItemsControl>();
			break;
		case 71:
		{
			ScrollViewer scrollViewer3 = target.As<ScrollViewer>();
			scrollViewer3.Loaded += OnChartScrollViewerLoaded;
			scrollViewer3.SizeChanged += OnChartScrollViewerSizeChanged;
			break;
		}
		case 72:
			PityBucketsChart = target.As<ItemsControl>();
			break;
		case 73:
		{
			ScrollViewer scrollViewer2 = target.As<ScrollViewer>();
			scrollViewer2.Loaded += OnChartScrollViewerLoaded;
			scrollViewer2.SizeChanged += OnChartScrollViewerSizeChanged;
			scrollViewer2.PointerWheelChanged += OnHorizontalScrollViewerPointerWheelChanged;
			break;
		}
		case 74:
			FourStarTopChart = target.As<ItemsControl>();
			break;
		case 75:
		{
			ScrollViewer scrollViewer = target.As<ScrollViewer>();
			scrollViewer.Loaded += OnChartScrollViewerLoaded;
			scrollViewer.SizeChanged += OnChartScrollViewerSizeChanged;
			scrollViewer.PointerWheelChanged += OnHorizontalScrollViewerPointerWheelChanged;
			break;
		}
		case 76:
			RecentFiveStarChart = target.As<ItemsControl>();
			break;
		case 78:
			PoolPieChart = target.As<ItemsControl>();
			break;
		case 79:
			PoolPieScale = target.As<ScaleTransform>();
			break;
		case 81:
			RarityPieChart = target.As<ItemsControl>();
			break;
		case 82:
			RarityPieScale = target.As<ScaleTransform>();
			break;
		case 96:
			AnalysisExportButtons = target.As<StackPanel>();
			break;
		case 97:
			AnalysisExportLogo = target.As<StackPanel>();
			break;
		case 98:
			target.As<Button>().Click += OnCopyAnalysisImageClick;
			break;
		case 99:
			target.As<Button>().Click += OnSaveAnalysisImageClick;
			break;
		case 102:
			OverviewCardRoot = target.As<StackPanel>();
			break;
		case 161:
			target.As<Button>().Click += OnDeleteGachaDataClick;
			break;
		case 169:
			target.As<MenuFlyoutItem>().Click += OnGameCacheFetchClick;
			break;
		case 170:
			target.As<MenuFlyoutItem>().Click += OnUrlFetchClick;
			break;
		case 172:
			target.As<MenuFlyoutItem>().Click += OnMiYouSheIncrementalUpdateClick;
			break;
		case 173:
			target.As<MenuFlyoutItem>().Click += OnMiYouSheFullUpdateClick;
			break;
		case 174:
			ListViewModeButton = target.As<ToggleButton>();
			ListViewModeButton.Click += OnListViewModeClick;
			break;
		case 175:
			CardViewModeButton = target.As<ToggleButton>();
			CardViewModeButton.Click += OnCardViewModeClick;
			break;
		case 176:
			EmptyStateStatusPanel = target.As<StackPanel>();
			break;
		case 177:
			EmptyStateStatusText = target.As<TextBlock>();
			break;
		case 178:
			target.As<Button>().Click += OnMiYouSheLoginClick;
			break;
		case 179:
			target.As<Button>().Click += OnGameCacheFetchClick;
			break;
		case 180:
			target.As<Button>().Click += OnUrlFetchClick;
			break;
		case 183:
			GachaTabPivot = target.As<Pivot>();
			GachaTabPivot.SelectionChanged += OnGachaTabPivotSelectionChanged;
			break;
		case 184:
			target.As<Button>().Click += OnAboutButtonClick;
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
			Window obj = (Window)target;
			GachaAnalysisWindow_obj1_Bindings gachaAnalysisWindow_obj1_Bindings = new GachaAnalysisWindow_obj1_Bindings();
			result = gachaAnalysisWindow_obj1_Bindings;
			gachaAnalysisWindow_obj1_Bindings.SetDataRoot(this);
			Bindings = gachaAnalysisWindow_obj1_Bindings;
			obj.Activated += gachaAnalysisWindow_obj1_Bindings.Activated;
			break;
		}
		case 4:
		{
			Grid grid7 = (Grid)target;
			GachaAnalysisWindow_obj4_Bindings gachaAnalysisWindow_obj4_Bindings = new GachaAnalysisWindow_obj4_Bindings();
			result = gachaAnalysisWindow_obj4_Bindings;
			gachaAnalysisWindow_obj4_Bindings.SetDataRoot(grid7.DataContext);
			grid7.DataContextChanged += gachaAnalysisWindow_obj4_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(grid7, gachaAnalysisWindow_obj4_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(grid7, gachaAnalysisWindow_obj4_Bindings);
			break;
		}
		case 12:
		{
			Grid grid6 = (Grid)target;
			GachaAnalysisWindow_obj12_Bindings gachaAnalysisWindow_obj12_Bindings = new GachaAnalysisWindow_obj12_Bindings();
			result = gachaAnalysisWindow_obj12_Bindings;
			gachaAnalysisWindow_obj12_Bindings.SetDataRoot(grid6.DataContext);
			grid6.DataContextChanged += gachaAnalysisWindow_obj12_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(grid6, gachaAnalysisWindow_obj12_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(grid6, gachaAnalysisWindow_obj12_Bindings);
			break;
		}
		case 18:
		{
			Grid grid5 = (Grid)target;
			GachaAnalysisWindow_obj18_Bindings gachaAnalysisWindow_obj18_Bindings = new GachaAnalysisWindow_obj18_Bindings();
			result = gachaAnalysisWindow_obj18_Bindings;
			gachaAnalysisWindow_obj18_Bindings.SetDataRoot(grid5.DataContext);
			grid5.DataContextChanged += gachaAnalysisWindow_obj18_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(grid5, gachaAnalysisWindow_obj18_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(grid5, gachaAnalysisWindow_obj18_Bindings);
			break;
		}
		case 24:
		{
			Border border = (Border)target;
			GachaAnalysisWindow_obj24_Bindings gachaAnalysisWindow_obj24_Bindings = new GachaAnalysisWindow_obj24_Bindings();
			result = gachaAnalysisWindow_obj24_Bindings;
			gachaAnalysisWindow_obj24_Bindings.SetDataRoot(border.DataContext);
			border.DataContextChanged += gachaAnalysisWindow_obj24_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(border, gachaAnalysisWindow_obj24_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(border, gachaAnalysisWindow_obj24_Bindings);
			break;
		}
		case 30:
		{
			Grid grid4 = (Grid)target;
			GachaAnalysisWindow_obj30_Bindings gachaAnalysisWindow_obj30_Bindings = new GachaAnalysisWindow_obj30_Bindings();
			result = gachaAnalysisWindow_obj30_Bindings;
			gachaAnalysisWindow_obj30_Bindings.SetDataRoot(grid4.DataContext);
			grid4.DataContextChanged += gachaAnalysisWindow_obj30_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(grid4, gachaAnalysisWindow_obj30_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(grid4, gachaAnalysisWindow_obj30_Bindings);
			break;
		}
		case 56:
		{
			Grid grid3 = (Grid)target;
			GachaAnalysisWindow_obj56_Bindings gachaAnalysisWindow_obj56_Bindings = new GachaAnalysisWindow_obj56_Bindings();
			result = gachaAnalysisWindow_obj56_Bindings;
			gachaAnalysisWindow_obj56_Bindings.SetDataRoot(grid3.DataContext);
			grid3.DataContextChanged += gachaAnalysisWindow_obj56_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(grid3, gachaAnalysisWindow_obj56_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(grid3, gachaAnalysisWindow_obj56_Bindings);
			break;
		}
		case 130:
		{
			Grid grid2 = (Grid)target;
			GachaAnalysisWindow_obj130_Bindings gachaAnalysisWindow_obj130_Bindings = new GachaAnalysisWindow_obj130_Bindings();
			result = gachaAnalysisWindow_obj130_Bindings;
			gachaAnalysisWindow_obj130_Bindings.SetDataRoot(grid2.DataContext);
			grid2.DataContextChanged += gachaAnalysisWindow_obj130_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(grid2, gachaAnalysisWindow_obj130_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(grid2, gachaAnalysisWindow_obj130_Bindings);
			break;
		}
		case 133:
		{
			Grid grid = (Grid)target;
			GachaAnalysisWindow_obj133_Bindings gachaAnalysisWindow_obj133_Bindings = new GachaAnalysisWindow_obj133_Bindings();
			result = gachaAnalysisWindow_obj133_Bindings;
			gachaAnalysisWindow_obj133_Bindings.SetDataRoot(grid.DataContext);
			grid.DataContextChanged += gachaAnalysisWindow_obj133_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(grid, gachaAnalysisWindow_obj133_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(grid, gachaAnalysisWindow_obj133_Bindings);
			break;
		}
		}
		return result;
	}
}
