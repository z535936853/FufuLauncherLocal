using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using FufuLauncher.Models;
using FufuLauncher.Services;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Navigation;
using Microsoft.UI.Xaml.Shapes;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using Windows.Storage;
using Windows.System;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
[WinRTExposedType(typeof(FufuLauncher_Views_PluginPageWinRTTypeDetails))]
public sealed class PluginConfigPage : Page, IComponentConnector
{
	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private interface IPluginConfigPage_Bindings
	{
		void Initialize();

		void Update();

		void StopTracking();

		void DisconnectUnloadedObject(int connectionId);
	}

	private interface IPluginConfigPage_BindingsScopeConnector
	{
		WeakReference Parent { get; set; }

		bool ContainsElement(int connectionId);

		void RegisterForElementConnection(int connectionId, IComponentConnector connector);
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	private static class XamlBindingSetters
	{
		public static void Set_Microsoft_UI_Xaml_Controls_ContentControl_Content(ContentControl obj, object value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = XamlBindingHelper.ConvertValue(typeof(object), targetNullValue);
			}
			obj.Content = value;
		}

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

		public static void Set_Microsoft_UI_Xaml_UIElement_Visibility(UIElement obj, Visibility value)
		{
			obj.Visibility = value;
		}

		public static void Set_Microsoft_UI_Xaml_Automation_AutomationProperties_Name(DependencyObject obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			AutomationProperties.SetName(obj, value);
		}

		public static void Set_Microsoft_UI_Xaml_Controls_NumberBox_Value(NumberBox obj, double value)
		{
			obj.Value = value;
		}

		public static void Set_Microsoft_UI_Xaml_FrameworkElement_Tag(FrameworkElement obj, object value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = XamlBindingHelper.ConvertValue(typeof(object), targetNullValue);
			}
			obj.Tag = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_TextBox_Text(TextBox obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.Text = value ?? string.Empty;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_NumberBox_Minimum(NumberBox obj, double value)
		{
			obj.Minimum = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_NumberBox_Maximum(NumberBox obj, double value)
		{
			obj.Maximum = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_NumberBox_SmallChange(NumberBox obj, double value)
		{
			obj.SmallChange = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(ToggleSwitch obj, bool value)
		{
			obj.IsOn = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(TextBlock obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.Text = value ?? string.Empty;
		}

		public static void Set_Microsoft_UI_Xaml_FrameworkElement_MaxWidth(FrameworkElement obj, double value)
		{
			obj.MaxWidth = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_ToolTipService_ToolTip(DependencyObject obj, object value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = XamlBindingHelper.ConvertValue(typeof(object), targetNullValue);
			}
			ToolTipService.SetToolTip(obj, value);
		}

		public static void Set_Microsoft_UI_Xaml_UIElement_Opacity(UIElement obj, double value)
		{
			obj.Opacity = value;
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
	private class PluginConfigPage_obj6_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IPluginConfigPage_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class PluginConfigPage_obj6_BindingsTracking
		{
			private WeakReference<PluginConfigPage_obj6_Bindings> weakRefToBindingObj;

			public PluginConfigPage_obj6_BindingsTracking(PluginConfigPage_obj6_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<PluginConfigPage_obj6_Bindings>(obj);
			}

			public PluginConfigPage_obj6_Bindings TryGetBindingObject()
			{
				PluginConfigPage_obj6_Bindings target = null;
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
				PluginConfigPage_obj6_Bindings pluginConfigPage_obj6_Bindings = TryGetBindingObject();
				if (pluginConfigPage_obj6_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				PluginConfigOption pluginConfigOption = sender as PluginConfigOption;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (pluginConfigOption != null)
					{
						pluginConfigPage_obj6_Bindings.Update_Choices(pluginConfigOption.Choices, 1073741824);
						pluginConfigPage_obj6_Bindings.Update_SelectedChoice(pluginConfigOption.SelectedChoice, 1073741824);
						pluginConfigPage_obj6_Bindings.Update_ShowChoiceList(pluginConfigOption.ShowChoiceList, 1073741824);
						pluginConfigPage_obj6_Bindings.Update_DisplayName(pluginConfigOption.DisplayName, 1073741824);
						pluginConfigPage_obj6_Bindings.Update_KeyNumberValue(pluginConfigOption.KeyNumberValue, 1073741824);
						pluginConfigPage_obj6_Bindings.Update_ShowKeyNumber(pluginConfigOption.ShowKeyNumber, 1073741824);
					}
					return;
				}
				switch (propertyName)
				{
				case "Choices":
					if (pluginConfigOption != null)
					{
						pluginConfigPage_obj6_Bindings.Update_Choices(pluginConfigOption.Choices, 1073741824);
					}
					break;
				case "SelectedChoice":
					if (pluginConfigOption != null)
					{
						pluginConfigPage_obj6_Bindings.Update_SelectedChoice(pluginConfigOption.SelectedChoice, 1073741824);
					}
					break;
				case "ShowChoiceList":
					if (pluginConfigOption != null)
					{
						pluginConfigPage_obj6_Bindings.Update_ShowChoiceList(pluginConfigOption.ShowChoiceList, 1073741824);
					}
					break;
				case "DisplayName":
					if (pluginConfigOption != null)
					{
						pluginConfigPage_obj6_Bindings.Update_DisplayName(pluginConfigOption.DisplayName, 1073741824);
					}
					break;
				case "KeyNumberValue":
					if (pluginConfigOption != null)
					{
						pluginConfigPage_obj6_Bindings.Update_KeyNumberValue(pluginConfigOption.KeyNumberValue, 1073741824);
					}
					break;
				case "ShowKeyNumber":
					if (pluginConfigOption != null)
					{
						pluginConfigPage_obj6_Bindings.Update_ShowKeyNumber(pluginConfigOption.ShowKeyNumber, 1073741824);
					}
					break;
				}
			}

			public void UpdateChildListeners_(PluginConfigOption obj)
			{
				PluginConfigPage_obj6_Bindings pluginConfigPage_obj6_Bindings = TryGetBindingObject();
				if (pluginConfigPage_obj6_Bindings != null)
				{
					if (pluginConfigPage_obj6_Bindings.dataRoot != null)
					{
						((INotifyPropertyChanged)pluginConfigPage_obj6_Bindings.dataRoot).PropertyChanged -= PropertyChanged_;
					}
					if (obj != null)
					{
						pluginConfigPage_obj6_Bindings.dataRoot = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_;
					}
				}
			}

			public void RegisterTwoWayListener_8(ComboBox sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(Selector.SelectedItemProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_8_SelectedItem();
				});
			}

			public void RegisterTwoWayListener_9(NumberBox sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(NumberBox.ValueProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_9_Value();
				});
			}
		}

		private PluginConfigOption dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private ResourceDictionary localResources;

		private WeakReference<FrameworkElement> converterLookupRoot;

		private bool removedDataContextHandler;

		private WeakReference obj6;

		private ContentControl obj7;

		private ComboBox obj8;

		private NumberBox obj9;

		private PluginConfigPage_obj6_BindingsTracking bindingsTracking;

		public PluginConfigPage_obj6_Bindings()
		{
			bindingsTracking = new PluginConfigPage_obj6_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 6:
				obj6 = new WeakReference(target.As<StackPanel>());
				break;
			case 7:
				obj7 = target.As<ContentControl>();
				break;
			case 8:
				obj8 = target.As<ComboBox>();
				bindingsTracking.RegisterTwoWayListener_8(obj8);
				break;
			case 9:
				obj9 = target.As<NumberBox>();
				bindingsTracking.RegisterTwoWayListener_9(obj9);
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
					StackPanel stackPanel = obj6.Target as StackPanel;
					if (stackPanel != null)
					{
						stackPanel.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<PluginConfigOption>(), 1 << phase);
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
				dataRoot = newDataRoot.As<PluginConfigOption>();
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

		private void Update_(PluginConfigOption obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_(obj);
			if (obj != null && (phase & -1073741823) != 0)
			{
				Update_Choices(obj.Choices, phase);
				Update_SelectedChoice(obj.SelectedChoice, phase);
				Update_ShowChoiceList(obj.ShowChoiceList, phase);
				Update_DisplayName(obj.DisplayName, phase);
				Update_KeyNumberValue(obj.KeyNumberValue, phase);
				Update_ShowKeyNumber(obj.ShowKeyNumber, phase);
			}
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ContentControl_Content(obj7, obj, null);
			}
		}

		private void Update_Choices(IReadOnlyList<PluginConfigChoice> obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj8, obj, null);
			}
		}

		private void Update_SelectedChoice(PluginConfigChoice obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_Selector_SelectedItem(obj8, obj, null);
			}
		}

		private void Update_ShowChoiceList(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj8, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_DisplayName(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Automation_AutomationProperties_Name(obj8, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Automation_AutomationProperties_Name(obj9, obj, null);
			}
		}

		private void Update_KeyNumberValue(double obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_NumberBox_Value(obj9, obj);
			}
		}

		private void Update_ShowKeyNumber(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj9, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void UpdateTwoWay_8_SelectedItem()
		{
			if (initialized && dataRoot != null)
			{
				dataRoot.SelectedChoice = (PluginConfigChoice)obj8.SelectedItem;
			}
		}

		private void UpdateTwoWay_9_Value()
		{
			if (initialized && dataRoot != null)
			{
				dataRoot.KeyNumberValue = obj9.Value;
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class PluginConfigPage_obj11_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IPluginConfigPage_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class PluginConfigPage_obj11_BindingsTracking
		{
			private WeakReference<PluginConfigPage_obj11_Bindings> weakRefToBindingObj;

			public PluginConfigPage_obj11_BindingsTracking(PluginConfigPage_obj11_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<PluginConfigPage_obj11_Bindings>(obj);
			}

			public PluginConfigPage_obj11_Bindings TryGetBindingObject()
			{
				PluginConfigPage_obj11_Bindings target = null;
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
				PluginConfigPage_obj11_Bindings pluginConfigPage_obj11_Bindings = TryGetBindingObject();
				if (pluginConfigPage_obj11_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				PluginConfigOption pluginConfigOption = sender as PluginConfigOption;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (pluginConfigOption != null)
					{
						pluginConfigPage_obj11_Bindings.Update_Value(pluginConfigOption.Value, 1073741824);
						pluginConfigPage_obj11_Bindings.Update_DisplayName(pluginConfigOption.DisplayName, 1073741824);
					}
				}
				else if (!(propertyName == "Value"))
				{
					if (propertyName == "DisplayName" && pluginConfigOption != null)
					{
						pluginConfigPage_obj11_Bindings.Update_DisplayName(pluginConfigOption.DisplayName, 1073741824);
					}
				}
				else if (pluginConfigOption != null)
				{
					pluginConfigPage_obj11_Bindings.Update_Value(pluginConfigOption.Value, 1073741824);
				}
			}

			public void UpdateChildListeners_(PluginConfigOption obj)
			{
				PluginConfigPage_obj11_Bindings pluginConfigPage_obj11_Bindings = TryGetBindingObject();
				if (pluginConfigPage_obj11_Bindings != null)
				{
					if (pluginConfigPage_obj11_Bindings.dataRoot != null)
					{
						((INotifyPropertyChanged)pluginConfigPage_obj11_Bindings.dataRoot).PropertyChanged -= PropertyChanged_;
					}
					if (obj != null)
					{
						pluginConfigPage_obj11_Bindings.dataRoot = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_;
					}
				}
			}
		}

		private PluginConfigOption dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj11;

		private ContentControl obj12;

		private TextBox obj13;

		private PluginConfigPage_obj11_BindingsTracking bindingsTracking;

		public PluginConfigPage_obj11_Bindings()
		{
			bindingsTracking = new PluginConfigPage_obj11_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 11:
				obj11 = new WeakReference(target.As<StackPanel>());
				break;
			case 12:
				obj12 = target.As<ContentControl>();
				break;
			case 13:
				obj13 = target.As<TextBox>();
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
					StackPanel stackPanel = obj11.Target as StackPanel;
					if (stackPanel != null)
					{
						stackPanel.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<PluginConfigOption>(), 1 << phase);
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
				dataRoot = newDataRoot.As<PluginConfigOption>();
				return true;
			}
			return false;
		}

		private void Update_(PluginConfigOption obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_(obj);
			if (obj != null && (phase & -1073741823) != 0)
			{
				Update_Value(obj.Value, phase);
				Update_DisplayName(obj.DisplayName, phase);
			}
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ContentControl_Content(obj12, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_FrameworkElement_Tag(obj13, obj, null);
			}
		}

		private void Update_Value(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBox_Text(obj13, obj, null);
			}
		}

		private void Update_DisplayName(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Automation_AutomationProperties_Name(obj13, obj, null);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class PluginConfigPage_obj15_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IPluginConfigPage_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class PluginConfigPage_obj15_BindingsTracking
		{
			private WeakReference<PluginConfigPage_obj15_Bindings> weakRefToBindingObj;

			public PluginConfigPage_obj15_BindingsTracking(PluginConfigPage_obj15_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<PluginConfigPage_obj15_Bindings>(obj);
			}

			public PluginConfigPage_obj15_Bindings TryGetBindingObject()
			{
				PluginConfigPage_obj15_Bindings target = null;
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
				PluginConfigPage_obj15_Bindings pluginConfigPage_obj15_Bindings = TryGetBindingObject();
				if (pluginConfigPage_obj15_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				PluginConfigOption pluginConfigOption = sender as PluginConfigOption;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (pluginConfigOption != null)
					{
						pluginConfigPage_obj15_Bindings.Update_NumberValue(pluginConfigOption.NumberValue, 1073741824);
						pluginConfigPage_obj15_Bindings.Update_DisplayName(pluginConfigOption.DisplayName, 1073741824);
					}
				}
				else if (!(propertyName == "NumberValue"))
				{
					if (propertyName == "DisplayName" && pluginConfigOption != null)
					{
						pluginConfigPage_obj15_Bindings.Update_DisplayName(pluginConfigOption.DisplayName, 1073741824);
					}
				}
				else if (pluginConfigOption != null)
				{
					pluginConfigPage_obj15_Bindings.Update_NumberValue(pluginConfigOption.NumberValue, 1073741824);
				}
			}

			public void UpdateChildListeners_(PluginConfigOption obj)
			{
				PluginConfigPage_obj15_Bindings pluginConfigPage_obj15_Bindings = TryGetBindingObject();
				if (pluginConfigPage_obj15_Bindings != null)
				{
					if (pluginConfigPage_obj15_Bindings.dataRoot != null)
					{
						((INotifyPropertyChanged)pluginConfigPage_obj15_Bindings.dataRoot).PropertyChanged -= PropertyChanged_;
					}
					if (obj != null)
					{
						pluginConfigPage_obj15_Bindings.dataRoot = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_;
					}
				}
			}

			public void RegisterTwoWayListener_17(NumberBox sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(NumberBox.ValueProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_17_Value();
				});
			}
		}

		private PluginConfigOption dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj15;

		private ContentControl obj16;

		private NumberBox obj17;

		private PluginConfigPage_obj15_BindingsTracking bindingsTracking;

		public PluginConfigPage_obj15_Bindings()
		{
			bindingsTracking = new PluginConfigPage_obj15_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 15:
				obj15 = new WeakReference(target.As<StackPanel>());
				break;
			case 16:
				obj16 = target.As<ContentControl>();
				break;
			case 17:
				obj17 = target.As<NumberBox>();
				bindingsTracking.RegisterTwoWayListener_17(obj17);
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
					StackPanel stackPanel = obj15.Target as StackPanel;
					if (stackPanel != null)
					{
						stackPanel.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<PluginConfigOption>(), 1 << phase);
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
				dataRoot = newDataRoot.As<PluginConfigOption>();
				return true;
			}
			return false;
		}

		private void Update_(PluginConfigOption obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_(obj);
			if (obj != null)
			{
				if ((phase & -1073741823) != 0)
				{
					Update_NumberValue(obj.NumberValue, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_Minimum(obj.Minimum, phase);
					Update_Maximum(obj.Maximum, phase);
					Update_SmallChange(obj.SmallChange, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_DisplayName(obj.DisplayName, phase);
				}
			}
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ContentControl_Content(obj16, obj, null);
			}
		}

		private void Update_NumberValue(double obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_NumberBox_Value(obj17, obj);
			}
		}

		private void Update_Minimum(double obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_NumberBox_Minimum(obj17, obj);
			}
		}

		private void Update_Maximum(double obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_NumberBox_Maximum(obj17, obj);
			}
		}

		private void Update_SmallChange(double obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_NumberBox_SmallChange(obj17, obj);
			}
		}

		private void Update_DisplayName(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Automation_AutomationProperties_Name(obj17, obj, null);
			}
		}

		private void UpdateTwoWay_17_Value()
		{
			if (initialized && dataRoot != null)
			{
				dataRoot.NumberValue = obj17.Value;
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class PluginConfigPage_obj19_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IPluginConfigPage_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class PluginConfigPage_obj19_BindingsTracking
		{
			private WeakReference<PluginConfigPage_obj19_Bindings> weakRefToBindingObj;

			public PluginConfigPage_obj19_BindingsTracking(PluginConfigPage_obj19_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<PluginConfigPage_obj19_Bindings>(obj);
			}

			public PluginConfigPage_obj19_Bindings TryGetBindingObject()
			{
				PluginConfigPage_obj19_Bindings target = null;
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
				PluginConfigPage_obj19_Bindings pluginConfigPage_obj19_Bindings = TryGetBindingObject();
				if (pluginConfigPage_obj19_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				PluginConfigOption pluginConfigOption = sender as PluginConfigOption;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (pluginConfigOption != null)
					{
						pluginConfigPage_obj19_Bindings.Update_BooleanValue(pluginConfigOption.BooleanValue, 1073741824);
						pluginConfigPage_obj19_Bindings.Update_DisplayName(pluginConfigOption.DisplayName, 1073741824);
					}
				}
				else if (!(propertyName == "BooleanValue"))
				{
					if (propertyName == "DisplayName" && pluginConfigOption != null)
					{
						pluginConfigPage_obj19_Bindings.Update_DisplayName(pluginConfigOption.DisplayName, 1073741824);
					}
				}
				else if (pluginConfigOption != null)
				{
					pluginConfigPage_obj19_Bindings.Update_BooleanValue(pluginConfigOption.BooleanValue, 1073741824);
				}
			}

			public void UpdateChildListeners_(PluginConfigOption obj)
			{
				PluginConfigPage_obj19_Bindings pluginConfigPage_obj19_Bindings = TryGetBindingObject();
				if (pluginConfigPage_obj19_Bindings != null)
				{
					if (pluginConfigPage_obj19_Bindings.dataRoot != null)
					{
						((INotifyPropertyChanged)pluginConfigPage_obj19_Bindings.dataRoot).PropertyChanged -= PropertyChanged_;
					}
					if (obj != null)
					{
						pluginConfigPage_obj19_Bindings.dataRoot = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_;
					}
				}
			}

			public void RegisterTwoWayListener_21(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_21_IsOn();
				});
			}
		}

		private PluginConfigOption dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj19;

		private ContentControl obj20;

		private ToggleSwitch obj21;

		private PluginConfigPage_obj19_BindingsTracking bindingsTracking;

		public PluginConfigPage_obj19_Bindings()
		{
			bindingsTracking = new PluginConfigPage_obj19_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 19:
				obj19 = new WeakReference(target.As<StackPanel>());
				break;
			case 20:
				obj20 = target.As<ContentControl>();
				break;
			case 21:
				obj21 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_21(obj21);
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
					StackPanel stackPanel = obj19.Target as StackPanel;
					if (stackPanel != null)
					{
						stackPanel.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<PluginConfigOption>(), 1 << phase);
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
				dataRoot = newDataRoot.As<PluginConfigOption>();
				return true;
			}
			return false;
		}

		private void Update_(PluginConfigOption obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_(obj);
			if (obj != null && (phase & -1073741823) != 0)
			{
				Update_BooleanValue(obj.BooleanValue, phase);
				Update_DisplayName(obj.DisplayName, phase);
			}
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ContentControl_Content(obj20, obj, null);
			}
		}

		private void Update_BooleanValue(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj21, obj);
			}
		}

		private void Update_DisplayName(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Automation_AutomationProperties_Name(obj21, obj, null);
			}
		}

		private void UpdateTwoWay_21_IsOn()
		{
			if (initialized && dataRoot != null)
			{
				dataRoot.BooleanValue = obj21.IsOn;
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class PluginConfigPage_obj23_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IPluginConfigPage_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class PluginConfigPage_obj23_BindingsTracking
		{
			private WeakReference<PluginConfigPage_obj23_Bindings> weakRefToBindingObj;

			public PluginConfigPage_obj23_BindingsTracking(PluginConfigPage_obj23_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<PluginConfigPage_obj23_Bindings>(obj);
			}

			public PluginConfigPage_obj23_Bindings TryGetBindingObject()
			{
				PluginConfigPage_obj23_Bindings target = null;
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
				PluginConfigPage_obj23_Bindings pluginConfigPage_obj23_Bindings = TryGetBindingObject();
				if (pluginConfigPage_obj23_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				PluginConfigOption pluginConfigOption = sender as PluginConfigOption;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (pluginConfigOption != null)
					{
						pluginConfigPage_obj23_Bindings.Update_DisplayName(pluginConfigOption.DisplayName, 1073741824);
						pluginConfigPage_obj23_Bindings.Update_HeaderTextMaxWidth(pluginConfigOption.HeaderTextMaxWidth, 1073741824);
						pluginConfigPage_obj23_Bindings.Update_ToolTipText(pluginConfigOption.ToolTipText, 1073741824);
						pluginConfigPage_obj23_Bindings.Update_HasDescription(pluginConfigOption.HasDescription, 1073741824);
						pluginConfigPage_obj23_Bindings.Update_PinOpacity(pluginConfigOption.PinOpacity, 1073741824);
						pluginConfigPage_obj23_Bindings.Update_PinTooltip(pluginConfigOption.PinTooltip, 1073741824);
						pluginConfigPage_obj23_Bindings.Update_PinGlyph(pluginConfigOption.PinGlyph, 1073741824);
						pluginConfigPage_obj23_Bindings.Update_Description(pluginConfigOption.Description, 1073741824);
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
						switch (propertyName[1])
						{
						case 'i':
							if (propertyName == "DisplayName" && pluginConfigOption != null)
							{
								pluginConfigPage_obj23_Bindings.Update_DisplayName(pluginConfigOption.DisplayName, 1073741824);
							}
							break;
						case 'o':
							if (propertyName == "ToolTipText" && pluginConfigOption != null)
							{
								pluginConfigPage_obj23_Bindings.Update_ToolTipText(pluginConfigOption.ToolTipText, 1073741824);
							}
							break;
						case 'e':
							if (propertyName == "Description" && pluginConfigOption != null)
							{
								pluginConfigPage_obj23_Bindings.Update_Description(pluginConfigOption.Description, 1073741824);
							}
							break;
						}
						break;
					case 10:
						switch (propertyName[3])
						{
						case 'O':
							if (propertyName == "PinOpacity" && pluginConfigOption != null)
							{
								pluginConfigPage_obj23_Bindings.Update_PinOpacity(pluginConfigOption.PinOpacity, 1073741824);
							}
							break;
						case 'T':
							if (propertyName == "PinTooltip" && pluginConfigOption != null)
							{
								pluginConfigPage_obj23_Bindings.Update_PinTooltip(pluginConfigOption.PinTooltip, 1073741824);
							}
							break;
						}
						break;
					case 18:
						if (propertyName == "HeaderTextMaxWidth" && pluginConfigOption != null)
						{
							pluginConfigPage_obj23_Bindings.Update_HeaderTextMaxWidth(pluginConfigOption.HeaderTextMaxWidth, 1073741824);
						}
						break;
					case 14:
						if (propertyName == "HasDescription" && pluginConfigOption != null)
						{
							pluginConfigPage_obj23_Bindings.Update_HasDescription(pluginConfigOption.HasDescription, 1073741824);
						}
						break;
					case 8:
						if (propertyName == "PinGlyph" && pluginConfigOption != null)
						{
							pluginConfigPage_obj23_Bindings.Update_PinGlyph(pluginConfigOption.PinGlyph, 1073741824);
						}
						break;
					}
				}
			}

			public void UpdateChildListeners_(PluginConfigOption obj)
			{
				PluginConfigPage_obj23_Bindings pluginConfigPage_obj23_Bindings = TryGetBindingObject();
				if (pluginConfigPage_obj23_Bindings != null)
				{
					if (pluginConfigPage_obj23_Bindings.dataRoot != null)
					{
						((INotifyPropertyChanged)pluginConfigPage_obj23_Bindings.dataRoot).PropertyChanged -= PropertyChanged_;
					}
					if (obj != null)
					{
						pluginConfigPage_obj23_Bindings.dataRoot = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_;
					}
				}
			}
		}

		private PluginConfigOption dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private ResourceDictionary localResources;

		private WeakReference<FrameworkElement> converterLookupRoot;

		private bool removedDataContextHandler;

		private WeakReference obj23;

		private TextBlock obj24;

		private Button obj25;

		private Button obj26;

		private FontIcon obj27;

		private TextBlock obj28;

		private TextBlock obj29;

		private PluginConfigPage_obj23_BindingsTracking bindingsTracking;

		public PluginConfigPage_obj23_Bindings()
		{
			bindingsTracking = new PluginConfigPage_obj23_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 23:
				obj23 = new WeakReference(target.As<Grid>());
				break;
			case 24:
				obj24 = target.As<TextBlock>();
				break;
			case 25:
				obj25 = target.As<Button>();
				break;
			case 26:
				obj26 = target.As<Button>();
				break;
			case 27:
				obj27 = target.As<FontIcon>();
				break;
			case 28:
				obj28 = target.As<TextBlock>();
				break;
			case 29:
				obj29 = target.As<TextBlock>();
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
					Grid grid = obj23.Target as Grid;
					if (grid != null)
					{
						grid.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<PluginConfigOption>(), 1 << phase);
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
				dataRoot = newDataRoot.As<PluginConfigOption>();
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

		private void Update_(PluginConfigOption obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_(obj);
			if (obj != null && (phase & -1073741823) != 0)
			{
				Update_DisplayName(obj.DisplayName, phase);
				Update_HeaderTextMaxWidth(obj.HeaderTextMaxWidth, phase);
				Update_ToolTipText(obj.ToolTipText, phase);
				Update_HasDescription(obj.HasDescription, phase);
				Update_PinOpacity(obj.PinOpacity, phase);
				Update_PinTooltip(obj.PinTooltip, phase);
				Update_PinGlyph(obj.PinGlyph, phase);
				Update_Description(obj.Description, phase);
			}
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_FrameworkElement_Tag(obj26, obj, null);
			}
		}

		private void Update_DisplayName(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj24, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj28, obj, null);
			}
		}

		private void Update_HeaderTextMaxWidth(double obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_FrameworkElement_MaxWidth(obj24, obj);
			}
		}

		private void Update_ToolTipText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToolTipService_ToolTip(obj24, obj, null);
			}
		}

		private void Update_HasDescription(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj25, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_PinOpacity(double obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Opacity(obj26, obj);
			}
		}

		private void Update_PinTooltip(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToolTipService_ToolTip(obj26, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Automation_AutomationProperties_Name(obj26, obj, null);
			}
		}

		private void Update_PinGlyph(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_FontIcon_Glyph(obj27, obj, null);
			}
		}

		private void Update_Description(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj29, obj, null);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class PluginConfigPage_obj49_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IPluginConfigPage_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class PluginConfigPage_obj49_BindingsTracking
		{
			private WeakReference<PluginConfigPage_obj49_Bindings> weakRefToBindingObj;

			public PluginConfigPage_obj49_BindingsTracking(PluginConfigPage_obj49_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<PluginConfigPage_obj49_Bindings>(obj);
			}

			public PluginConfigPage_obj49_Bindings TryGetBindingObject()
			{
				PluginConfigPage_obj49_Bindings target = null;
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
				PluginConfigPage_obj49_Bindings pluginConfigPage_obj49_Bindings = TryGetBindingObject();
				if (pluginConfigPage_obj49_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				PluginConfigOptionGroup pluginConfigOptionGroup = sender as PluginConfigOptionGroup;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (pluginConfigOptionGroup != null)
					{
						pluginConfigPage_obj49_Bindings.Update_ShowSeparator(pluginConfigOptionGroup.ShowSeparator, 1073741824);
					}
				}
				else if (propertyName == "ShowSeparator" && pluginConfigOptionGroup != null)
				{
					pluginConfigPage_obj49_Bindings.Update_ShowSeparator(pluginConfigOptionGroup.ShowSeparator, 1073741824);
				}
			}

			public void UpdateChildListeners_(PluginConfigOptionGroup obj)
			{
				PluginConfigPage_obj49_Bindings pluginConfigPage_obj49_Bindings = TryGetBindingObject();
				if (pluginConfigPage_obj49_Bindings != null)
				{
					if (pluginConfigPage_obj49_Bindings.dataRoot != null)
					{
						((INotifyPropertyChanged)pluginConfigPage_obj49_Bindings.dataRoot).PropertyChanged -= PropertyChanged_;
					}
					if (obj != null)
					{
						pluginConfigPage_obj49_Bindings.dataRoot = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_;
					}
				}
			}
		}

		private PluginConfigOptionGroup dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private ResourceDictionary localResources;

		private WeakReference<FrameworkElement> converterLookupRoot;

		private bool removedDataContextHandler;

		private WeakReference obj49;

		private PluginConfigPage_obj49_BindingsTracking bindingsTracking;

		public PluginConfigPage_obj49_Bindings()
		{
			bindingsTracking = new PluginConfigPage_obj49_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			if (connectionId == 49)
			{
				obj49 = new WeakReference(target.As<Rectangle>());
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
					Rectangle rectangle = obj49.Target as Rectangle;
					if (rectangle != null)
					{
						rectangle.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<PluginConfigOptionGroup>(), 1 << phase);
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
				dataRoot = newDataRoot.As<PluginConfigOptionGroup>();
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

		private void Update_(PluginConfigOptionGroup obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_(obj);
			if (obj != null && (phase & -1073741823) != 0)
			{
				Update_ShowSeparator(obj.ShowSeparator, phase);
			}
		}

		private void Update_ShowSeparator(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0 && obj49.Target as Rectangle != null)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj49.Target as Rectangle, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class PluginConfigPage_obj63_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IPluginConfigPage_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class PluginConfigPage_obj63_BindingsTracking
		{
			private WeakReference<PluginConfigPage_obj63_Bindings> weakRefToBindingObj;

			public PluginConfigPage_obj63_BindingsTracking(PluginConfigPage_obj63_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<PluginConfigPage_obj63_Bindings>(obj);
			}

			public PluginConfigPage_obj63_Bindings TryGetBindingObject()
			{
				PluginConfigPage_obj63_Bindings target = null;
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
				PluginConfigPage_obj63_Bindings pluginConfigPage_obj63_Bindings = TryGetBindingObject();
				if (pluginConfigPage_obj63_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				PluginConfigInfoItem pluginConfigInfoItem = sender as PluginConfigInfoItem;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (pluginConfigInfoItem != null)
					{
						pluginConfigPage_obj63_Bindings.Update_Value(pluginConfigInfoItem.Value, 1073741824);
					}
				}
				else if (propertyName == "Value" && pluginConfigInfoItem != null)
				{
					pluginConfigPage_obj63_Bindings.Update_Value(pluginConfigInfoItem.Value, 1073741824);
				}
			}

			public void UpdateChildListeners_(PluginConfigInfoItem obj)
			{
				PluginConfigPage_obj63_Bindings pluginConfigPage_obj63_Bindings = TryGetBindingObject();
				if (pluginConfigPage_obj63_Bindings != null)
				{
					if (pluginConfigPage_obj63_Bindings.dataRoot != null)
					{
						((INotifyPropertyChanged)pluginConfigPage_obj63_Bindings.dataRoot).PropertyChanged -= PropertyChanged_;
					}
					if (obj != null)
					{
						pluginConfigPage_obj63_Bindings.dataRoot = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_;
					}
				}
			}
		}

		private PluginConfigInfoItem dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj63;

		private TextBlock obj64;

		private TextBlock obj65;

		private PluginConfigPage_obj63_BindingsTracking bindingsTracking;

		public PluginConfigPage_obj63_Bindings()
		{
			bindingsTracking = new PluginConfigPage_obj63_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 63:
				obj63 = new WeakReference(target.As<Grid>());
				break;
			case 64:
				obj64 = target.As<TextBlock>();
				break;
			case 65:
				obj65 = target.As<TextBlock>();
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
					Grid grid = obj63.Target as Grid;
					if (grid != null)
					{
						grid.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<PluginConfigInfoItem>(), 1 << phase);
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
				dataRoot = newDataRoot.As<PluginConfigInfoItem>();
				return true;
			}
			return false;
		}

		private void Update_(PluginConfigInfoItem obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_(obj);
			if (obj != null)
			{
				if ((phase & -2147483647) != 0)
				{
					Update_Key(obj.Key, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_Value(obj.Value, phase);
				}
			}
		}

		private void Update_Key(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj64, obj, null);
			}
		}

		private void Update_Value(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj65, obj, null);
			}
		}
	}

	private readonly PluginConfigPinStore _pinStore = new PluginConfigPinStore(App.GetService<ILocalSettingsService>());

	private readonly SemaphoreSlim _pinActionGate = new SemaphoreSlim(1, 1);

	private static readonly TimeSpan ExitAnimationTimeout = TimeSpan.FromMilliseconds(600.0);

	private readonly ObservableCollection<PluginConfigOption> _pinnedOptions = new ObservableCollection<PluginConfigOption>();

	private readonly ObservableCollection<PluginConfigOption> _regularOptions = new ObservableCollection<PluginConfigOption>();

	private readonly ObservableCollection<PluginConfigInfoItem> _infoItems = new ObservableCollection<PluginConfigInfoItem>();

	private PluginConfigInfoItem? _descriptionInfoItem;

	private readonly Microsoft.UI.Dispatching.DispatcherQueueTimer _autoSaveTimer;

	private PluginItem? _pluginItem;

	private PluginConfiguration? _configuration;

	private GamepadConnectionWatcher? _gamepadWatcher;

	private string? _loadedConfigPath;

	private CancellationTokenSource? _loadCancellation;

	private CancellationTokenSource? _translationCancellation;

	private string _rawDescription = string.Empty;

	private string _defaultDescription = string.Empty;

	private Task<bool>? _saveTask;

	private TaskCompletionSource<bool>? _exitAnimationCompletion;

	private Func<Task>? _retryAction;

	private bool _isActive;

	private bool _isLoading;

	private bool _isInitialized;

	private bool _isNavigatingBack;

	private bool _isRetrying;

	private bool _hasSaveError;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private CollectionViewSource ConfigOptionsViewSource;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Storyboard EntranceStoryboard;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Storyboard ExitStoryboard;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid RootLayoutGrid;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TranslateTransform PageTranslation;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private VisualState CompactLayout;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private VisualState WideLayout;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid ConfigLoadErrorOverlay;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private InfoBar ConfigLoadErrorBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private InfoBar ConfigLockInfoBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private InfoBar ConfigMessageBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ScrollViewer SettingsScrollViewer;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel EmptyStatePanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel LoadingPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ProgressRing LoadingRing;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private FontIcon EmptyStateIcon;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock EmptyStateTitleTextBlock;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock EmptyStateHintTextBlock;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button ClearSearchButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private GridView ConfigGridView;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private AutoSuggestBox SettingsSearchBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button ReloadButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock OptionCountTextBlock;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel SaveStatusPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private FontIcon SaveStatusIcon;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock SaveStatusTextBlock;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel PluginMetadataPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button PluginInfoButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ItemsControl InfoItemsControl;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock ConfigPathTextBlock;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock DeveloperTextBlock;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel ModifiedDatePanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock ModifiedDateTextBlock;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock TitleTextBlock;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock DescriptionTextBlock;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button BackButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private IPluginConfigPage_Bindings Bindings;

	private void UpdateBackButtonState()
	{
		BackButton.IsEnabled = _isActive && !_isNavigatingBack && base.Frame != null;
	}

	private bool IsCurrentPage(Frame frame)
	{
		if (_isActive && base.IsLoaded)
		{
			return frame.Content == this;
		}
		return false;
	}

	private void RestorePageInteraction()
	{
		EntranceStoryboard.Stop();
		ExitStoryboard.Stop();
		RootLayoutGrid.Opacity = 1.0;
		PageTranslation.Y = 0.0;
		RootLayoutGrid.IsHitTestVisible = true;
		UpdateBackButtonState();
	}

	private void OnExitStoryboardCompleted(object sender, object e)
	{
		_exitAnimationCompletion?.TrySetResult(result: true);
	}

	private async Task<bool> PlayExitAnimationAsync()
	{
		TaskCompletionSource<bool> completion = (_exitAnimationCompletion = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously));
		try
		{
			double opacity = RootLayoutGrid.Opacity;
			double y = PageTranslation.Y;
			EntranceStoryboard.Stop();
			ExitStoryboard.Stop();
			RootLayoutGrid.Opacity = opacity;
			PageTranslation.Y = y;
			RootLayoutGrid.IsHitTestVisible = false;
			ExitStoryboard.Begin();
			return await completion.Task.WaitAsync(ExitAnimationTimeout);
		}
		catch (Exception)
		{
			return _isActive && base.IsLoaded;
		}
		finally
		{
			if (_exitAnimationCompletion == completion)
			{
				_exitAnimationCompletion = null;
			}
		}
	}

	protected override async void OnNavigatedTo(NavigationEventArgs e)
	{
		base.OnNavigatedTo(e);
		_isActive = true;
		UpdateBackButtonState();
		if (e.Parameter is PluginItem pluginItem)
		{
			_pluginItem = pluginItem;
			UpdatePluginHeader();
		}
		PluginContentTranslationService.Instance.EnabledChanged -= OnContentTranslationSettingChanged;
		PluginContentTranslationService.Instance.EnabledChanged += OnContentTranslationSettingChanged;
		await LoadConfigAsync();
	}

	protected override void OnNavigatedFrom(NavigationEventArgs e)
	{
		_isActive = false;
		StopGamepadWatcher();
		UpdateBackButtonState();
		_exitAnimationCompletion?.TrySetResult(result: false);
		PluginContentTranslationService.Instance.EnabledChanged -= OnContentTranslationSettingChanged;
		CancelContentTranslation();
		_loadCancellation?.Cancel();
		_autoSaveTimer.Stop();
		SavePendingChangesAsync();
		base.OnNavigatedFrom(e);
	}

	private async void OnBackClick(object sender, RoutedEventArgs e)
	{
		await NavigateBackAsync();
	}

	private async Task NavigateBackAsync()
	{
		Frame frame = base.Frame;
		if (_isNavigatingBack || frame == null || !IsCurrentPage(frame))
		{
			return;
		}
		_isNavigatingBack = true;
		BackButton.Focus(FocusState.Programmatic);
		UpdateBackButtonState();
		try
		{
			if (await SavePendingChangesAsync() && IsCurrentPage(frame) && await PlayExitAnimationAsync() && IsCurrentPage(frame))
			{
				while (frame.BackStack.Count > 0 && frame.BackStack[frame.BackStack.Count - 1].SourcePageType == typeof(PluginConfigPage))
				{
					frame.BackStack.RemoveAt(frame.BackStack.Count - 1);
				}
				SuppressNavigationTransitionInfo transitionInfoOverride = new SuppressNavigationTransitionInfo();
				if (frame.CanGoBack)
				{
					frame.GoBack(transitionInfoOverride);
					return;
				}
				frame.NavigateToType(typeof(PluginPage), null, new FrameNavigationOptions
				{
					IsNavigationStackEnabled = false,
					TransitionInfoOverride = transitionInfoOverride
				});
			}
		}
		catch (Exception ex)
		{
			if (IsCurrentPage(frame))
			{
				ShowError("GameAnnouncement_Back".GetLocalized(), ex.Message, NavigateBackAsync);
			}
		}
		finally
		{
			_isNavigatingBack = false;
			if (IsCurrentPage(frame))
			{
				RestorePageInteraction();
			}
			UpdateBackButtonState();
		}
	}

	private async void OnOpenFolderClick(object sender, RoutedEventArgs e)
	{
		await OpenPluginFolderAsync();
	}

	private async Task OpenPluginFolderAsync()
	{
		if (_pluginItem == null)
		{
			return;
		}
		try
		{
			await Launcher.LaunchFolderAsync(await StorageFolder.GetFolderFromPathAsync(_pluginItem.DirectoryPath));
		}
		catch (Exception ex)
		{
			if (_isActive)
			{
				ShowError("OpenFolderLabel".GetLocalized(), ex.Message, OpenPluginFolderAsync);
			}
		}
	}

	private async Task LoadConfigAsync()
	{
		StopGamepadWatcher();
		CancelContentTranslation();
		_loadCancellation?.Cancel();
		_loadCancellation?.Dispose();
		CancellationTokenSource cancellation = (_loadCancellation = new CancellationTokenSource());
		_isLoading = true;
		_isInitialized = false;
		_autoSaveTimer.Stop();
		if (_configuration != null)
		{
			foreach (PluginConfigOption option in _configuration.Options)
			{
				option.PropertyChanged -= OnOptionPropertyChanged;
			}
		}
		_configuration = null;
		_loadedConfigPath = null;
		_saveTask = null;
		_retryAction = null;
		_hasSaveError = false;
		_pinnedOptions.Clear();
		_regularOptions.Clear();
		_infoItems.Clear();
		_descriptionInfoItem = null;
		ConfigMessageBar.IsOpen = false;
		ConfigLoadErrorBar.IsOpen = false;
		ConfigLockInfoBar.IsOpen = false;
		ConfigLoadErrorOverlay.Visibility = Visibility.Collapsed;
		SettingsSearchBox.IsEnabled = false;
		ReloadButton.IsEnabled = false;
		SaveStatusPanel.Visibility = Visibility.Collapsed;
		OptionCountTextBlock.Text = "PluginConfigPage_Title".GetLocalized();
		SettingsScrollViewer.Visibility = Visibility.Collapsed;
		EmptyStatePanel.Visibility = Visibility.Collapsed;
		LoadingPanel.Visibility = Visibility.Visible;
		LoadingRing.IsActive = true;
		try
		{
			string path = _pluginItem?.ConfigFilePath;
			if (string.IsNullOrWhiteSpace(path) || !ConfigurationFileExists(path))
			{
				throw new FileNotFoundException(string.Format(CultureInfo.CurrentCulture, "PluginConfigPage_MissingFile".GetLocalized(), path));
			}
			PluginConfiguration configuration = await PluginConfiguration.LoadAsync(path, cancellation.Token);
			HashSet<string> hashSet = await LoadPinnedOptionsAsync(path, cancellation.Token);
			foreach (PluginConfigOption option2 in configuration.Options)
			{
				option2.IsPinned = hashSet.Contains(option2.SectionName);
			}
			if (configuration.Options.Any((PluginConfigOption option) => option.Kind == PluginConfigValueKind.Key))
			{
				object obj = await App.GetService<ILocalSettingsService>().ReadSettingAsync("UseKeyListInput");
				foreach (PluginConfigOption option3 in configuration.Options)
				{
					option3.SetKeyInputMode(obj == null || Convert.ToBoolean(obj));
				}
			}
			if (cancellation.IsCancellationRequested || !_isActive)
			{
				return;
			}
			_configuration = configuration;
			_loadedConfigPath = path;
			StartGamepadWatcher();
			foreach (PluginConfigOption option4 in configuration.Options)
			{
				option4.PropertyChanged += OnOptionPropertyChanged;
			}
			foreach (KeyValuePair<string, string> item in configuration.GeneralInfo)
			{
				PluginConfigInfoItem pluginConfigInfoItem = new PluginConfigInfoItem(item.Key, item.Value);
				if (item.Key.Equals("Description", StringComparison.OrdinalIgnoreCase))
				{
					_descriptionInfoItem = pluginConfigInfoItem;
				}
				_infoItems.Add(pluginConfigInfoItem);
			}
			UpdatePluginHeader(configuration.GeneralInfo);
			ApplyCachedTranslations();
			StartContentTranslation();
			SetSaveStatus("PluginConfigPage_AutoSaveHint".GetLocalized(), "\ue73e");
			SaveStatusPanel.Visibility = ((configuration.Options.Count <= 0) ? Visibility.Collapsed : Visibility.Visible);
			UpdateVisibleOptions();
			_isInitialized = true;
		}
		catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
		{
		}
		catch (Exception ex2)
		{
			if (!cancellation.IsCancellationRequested && _isActive)
			{
				string arg = (string.IsNullOrWhiteSpace(ex2.Message) ? ex2.GetType().Name : ex2.Message);
				string text = string.Format(CultureInfo.CurrentCulture, "PluginConfigPage_LoadFailedMessage".GetLocalized(), arg);
				text = text + Environment.NewLine + "PluginConfigPage_LoadFailedHint".GetLocalized();
				ShowLoadError("PluginConfigPage_LoadFailed".GetLocalized(), text, LoadConfigAsync);
			}
		}
		finally
		{
			if (_loadCancellation == cancellation)
			{
				_loadCancellation = null;
			}
			cancellation.Dispose();
			if (_isActive)
			{
				_isLoading = false;
				LoadingRing.IsActive = false;
				LoadingPanel.Visibility = Visibility.Collapsed;
				AutoSuggestBox settingsSearchBox = SettingsSearchBox;
				PluginConfiguration? configuration2 = _configuration;
				settingsSearchBox.IsEnabled = configuration2 != null && configuration2.Options.Count > 0;
				ReloadButton.IsEnabled = true;
			}
		}
	}

	private static bool ConfigurationFileExists(string path)
	{
		try
		{
			File.GetAttributes(path);
			return true;
		}
		catch (FileNotFoundException)
		{
			return false;
		}
		catch (DirectoryNotFoundException)
		{
			return false;
		}
	}

	private void UpdatePluginHeader(IReadOnlyDictionary<string, string>? generalInfo = null)
	{
		if (_pluginItem != null)
		{
			TitleTextBlock.Text = GetInfo("Name", _pluginItem.DisplayName);
			ToolTipService.SetToolTip(TitleTextBlock, TitleTextBlock.Text);
			string text = GetInfo("Description", _pluginItem.Description);
			_rawDescription = (string.IsNullOrWhiteSpace(text) ? string.Empty : text);
			_defaultDescription = (string.IsNullOrWhiteSpace(text) ? "PluginConfigPage_AdjustParams".GetLocalized() : text);
			ApplyDescriptionText(_defaultDescription);
			DeveloperTextBlock.Text = GetInfo("Developer", _pluginItem.Developer);
			DeveloperTextBlock.Visibility = (string.IsNullOrWhiteSpace(DeveloperTextBlock.Text) ? Visibility.Collapsed : Visibility.Visible);
			ToolTipService.SetToolTip(DeveloperTextBlock, DeveloperTextBlock.Text);
			ModifiedDateTextBlock.Text = _pluginItem.DateModified.ToString("yyyy-MM-dd HH:mm", CultureInfo.CurrentCulture);
			ConfigPathTextBlock.Text = _pluginItem.ConfigFilePath ?? string.Empty;
		}
		string GetInfo(string key, string fallback)
		{
			if (generalInfo == null || !generalInfo.TryGetValue(key, out string value) || string.IsNullOrWhiteSpace(value))
			{
				return fallback;
			}
			return value;
		}
	}

	private void OnSearchTextChanged(AutoSuggestBox sender, AutoSuggestBoxTextChangedEventArgs args)
	{
		if (_configuration != null && !_isLoading)
		{
			UpdateVisibleOptions();
		}
	}

	private void UpdateVisibleOptions(bool resetScroll = true)
	{
		string query;
		if (_configuration != null)
		{
			query = SettingsSearchBox.Text.Trim();
			PluginConfigOption[] array = _configuration.Options.Where((PluginConfigOption option) => query.Length == 0 || Matches(option.DisplayName) || Matches(option.RawDisplayName) || Matches(option.SectionName) || Matches(option.Description) || Matches(option.RawDescription)).ToArray();
			_pinnedOptions.Clear();
			_regularOptions.Clear();
			PluginConfigOption[] array2 = array;
			foreach (PluginConfigOption pluginConfigOption in array2)
			{
				(pluginConfigOption.IsPinned ? _pinnedOptions : _regularOptions).Add(pluginConfigOption);
			}
			OptionCountTextBlock.Text = ((query.Length == 0) ? string.Format(CultureInfo.CurrentCulture, "PluginConfigPage_OptionCount".GetLocalized(), array.Length) : string.Format(CultureInfo.CurrentCulture, "PluginConfigPage_FilteredOptionCount".GetLocalized(), array.Length, _configuration.Options.Count));
			if (resetScroll)
			{
				SettingsScrollViewer.ChangeView(null, 0.0, null, disableAnimation: true);
			}
			SettingsScrollViewer.Visibility = ((array.Length == 0) ? Visibility.Collapsed : Visibility.Visible);
			EmptyStatePanel.Visibility = ((array.Length != 0) ? Visibility.Collapsed : Visibility.Visible);
			if (array.Length == 0)
			{
				bool flag = _configuration.Options.Count > 0;
				ShowEmptyState(flag ? "PluginConfigPage_NoResults" : "PluginConfigPage_NoOptions", flag ? "PluginConfigPage_NoResultsHint" : "PluginConfigPage_NoOptionsHint", flag ? "\ue721" : "\ue9ce", flag);
			}
		}
		bool Matches(string? value)
		{
			if (!string.IsNullOrEmpty(value))
			{
				return value.Contains(query, StringComparison.CurrentCultureIgnoreCase);
			}
			return false;
		}
	}

	private void ShowEmptyState(string titleKey, string hintKey, string glyph, bool canClearSearch)
	{
		SettingsScrollViewer.Visibility = Visibility.Collapsed;
		EmptyStatePanel.Visibility = Visibility.Visible;
		EmptyStateIcon.Glyph = glyph;
		EmptyStateTitleTextBlock.Text = titleKey.GetLocalized();
		EmptyStateHintTextBlock.Text = hintKey.GetLocalized();
		ClearSearchButton.Visibility = ((!canClearSearch) ? Visibility.Collapsed : Visibility.Visible);
	}

	private void OnClearSearchClick(object sender, RoutedEventArgs e)
	{
		SettingsSearchBox.Text = string.Empty;
		SettingsSearchBox.Focus(FocusState.Programmatic);
	}

	private void OnTextOptionChanged(object sender, TextChangedEventArgs e)
	{
		if (_isInitialized && sender is TextBox { Tag: PluginConfigOption tag } textBox)
		{
			tag.Value = textBox.Text;
		}
	}

	private void OnOptionPropertyChanged(object? sender, PropertyChangedEventArgs e)
	{
		if (_isInitialized && !(e.PropertyName != "Value"))
		{
			if (!_isActive)
			{
				SavePendingChangesAsync();
				return;
			}
			SetSaveStatus("PluginConfigPage_Saving".GetLocalized(), "\ue895");
			_autoSaveTimer.Stop();
			_autoSaveTimer.Start();
		}
	}

	private void ApplyCachedTranslations()
	{
		PluginContentTranslationService instance = PluginContentTranslationService.Instance;
		if (_configuration == null || !instance.ShouldTranslate)
		{
			return;
		}
		if (!string.IsNullOrEmpty(_rawDescription) && instance.TryGetCachedTranslation(_rawDescription, out string translated))
		{
			ApplyDescriptionText(translated);
			_descriptionInfoItem?.ApplyTranslatedValue(translated);
		}
		foreach (PluginConfigOption option in _configuration.Options)
		{
			string translated2;
			bool flag = instance.TryGetCachedTranslation(option.RawDisplayName, out translated2);
			string translated3;
			bool flag2 = instance.TryGetCachedTranslation(option.RawDescription, out translated3);
			if (flag || flag2)
			{
				option.ApplyTranslatedText(flag ? translated2 : null, flag2 ? translated3 : null);
			}
		}
	}

	private void ApplyDescriptionText(string text)
	{
		DescriptionTextBlock.Text = text;
		ToolTipService.SetToolTip(DescriptionTextBlock, text);
	}

	private void StartContentTranslation()
	{
		CancelContentTranslation();
		if (_configuration != null && PluginContentTranslationService.Instance.ShouldTranslate)
		{
			TranslateContentAsync(_translationCancellation = new CancellationTokenSource());
		}
	}

	private void CancelContentTranslation()
	{
		CancellationTokenSource? translationCancellation = _translationCancellation;
		_translationCancellation = null;
		translationCancellation?.Cancel();
	}

	private void ResetContentTranslation()
	{
		ApplyDescriptionText(_defaultDescription);
		_descriptionInfoItem?.ApplyTranslatedValue(null);
		if (_configuration == null)
		{
			return;
		}
		foreach (PluginConfigOption option in _configuration.Options)
		{
			option.ApplyTranslatedText(null, null);
		}
		UpdateVisibleOptions(resetScroll: false);
	}

	private async Task TranslateContentAsync(CancellationTokenSource cancellation)
	{
		CancellationToken token = cancellation.Token;
		PluginContentTranslationService translator = PluginContentTranslationService.Instance;
		try
		{
			if (!string.IsNullOrEmpty(_rawDescription) && !translator.TryGetCachedTranslation(_rawDescription, out string translated))
			{
				string translatedDescription;
				translated = (translatedDescription = await translator.TranslateAsync(_rawDescription, _rawDescription, token));
				if (token.IsCancellationRequested)
				{
					return;
				}
				if (!string.Equals(translatedDescription, _rawDescription, StringComparison.Ordinal))
				{
					base.DispatcherQueue.TryEnqueue(delegate
					{
						ApplyDescriptionText(translatedDescription);
						_descriptionInfoItem?.ApplyTranslatedValue(translatedDescription);
					});
				}
			}
			PluginConfigOption[] array = _configuration?.Options.ToArray() ?? Array.Empty<PluginConfigOption>();
			PluginConfigOption[] array2 = array;
			foreach (PluginConfigOption option in array2)
			{
				token.ThrowIfCancellationRequested();
				string rawDisplayName = option.RawDisplayName;
				string rawDescription = option.RawDescription;
				if (!translator.TryGetCachedTranslation(rawDisplayName, out translated) || (!string.IsNullOrWhiteSpace(rawDescription) && !translator.TryGetCachedTranslation(rawDescription, out translated)))
				{
					string name = await translator.TranslateAsync(rawDisplayName, rawDisplayName, token);
					string description;
					translated = (description = ((!string.IsNullOrWhiteSpace(rawDescription)) ? (await translator.TranslateAsync(rawDescription, rawDescription, token)) : string.Empty));
					if (token.IsCancellationRequested)
					{
						break;
					}
					base.DispatcherQueue.TryEnqueue(delegate
					{
						option.ApplyTranslatedText(name, description);
					});
				}
			}
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception)
		{
		}
		finally
		{
			if (_translationCancellation == cancellation)
			{
				_translationCancellation = null;
			}
			cancellation.Dispose();
		}
	}

	private void OnContentTranslationSettingChanged(object? sender, EventArgs e)
	{
		base.DispatcherQueue.TryEnqueue(delegate
		{
			if (_isActive && _configuration != null)
			{
				if (PluginContentTranslationService.Instance.ShouldTranslate)
				{
					StartContentTranslation();
				}
				else
				{
					CancelContentTranslation();
					ResetContentTranslation();
				}
			}
		});
	}

	private async Task<HashSet<string>> LoadPinnedOptionsAsync(string path, CancellationToken cancellationToken)
	{
		try
		{
			return await _pinStore.ReadAsync(path, cancellationToken);
		}
		catch (JsonException)
		{
			return new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		}
	}

	private async void OnPinOptionClick(object sender, RoutedEventArgs e)
	{
		if (sender is Button { Tag: PluginConfigOption tag })
		{
			await ToggleOptionPinAsync(tag);
		}
	}

	private async Task ToggleOptionPinAsync(PluginConfigOption option)
	{
		PluginConfiguration configuration = _configuration;
		string path = _loadedConfigPath;
		await _pinActionGate.WaitAsync();
		try
		{
			if (!_isActive || !_isInitialized || _isLoading || path == null || configuration == null || _configuration != configuration || !configuration.Options.Contains(option))
			{
				return;
			}
			bool pinned = !option.IsPinned;
			if (!(await _pinStore.SetPinnedAsync(path, option.SectionName, pinned)) || _configuration != configuration || !_isActive || _isLoading)
			{
				return;
			}
			foreach (PluginConfigOption item in configuration.Options.Where((PluginConfigOption item) => item.SectionName.Equals(option.SectionName, StringComparison.OrdinalIgnoreCase)))
			{
				item.IsPinned = pinned;
			}
			UpdateVisibleOptions(resetScroll: false);
		}
		catch (Exception ex)
		{
			if (_isActive && _configuration == configuration)
			{
				ShowError("PluginConfigPage_SaveFailed".GetLocalized(), ex.Message, () => ToggleOptionPinAsync(option));
			}
		}
		finally
		{
			_pinActionGate.Release();
		}
	}

	private void StartGamepadWatcher()
	{
		if (!_isActive || _configuration == null || !_configuration.Options.Any((PluginConfigOption option) => option.UsesGamepadChoices))
		{
			return;
		}
		if (_gamepadWatcher == null)
		{
			try
			{
				_gamepadWatcher = new GamepadConnectionWatcher(delegate
				{
					base.DispatcherQueue.TryEnqueue(delegate
					{
						if (_isActive && _gamepadWatcher != null)
						{
							RefreshGamepadChoices();
						}
					});
				});
			}
			catch (Exception)
			{
			}
		}
		RefreshGamepadChoices();
	}

	private void RefreshGamepadChoices()
	{
		if (_configuration == null)
		{
			return;
		}
		GamepadFamilies connectedGamepads = GamepadConnectionWatcher.ReadConnectedFamilies();
		foreach (PluginConfigOption option in _configuration.Options)
		{
			option.SetConnectedGamepads(connectedGamepads);
		}
	}

	private void StopGamepadWatcher()
	{
		_gamepadWatcher?.Dispose();
		_gamepadWatcher = null;
	}

	private async void OnAutoSaveTimerTick(Microsoft.UI.Dispatching.DispatcherQueueTimer sender, object args)
	{
		await SavePendingChangesAsync();
	}

	private Task<bool> SavePendingChangesAsync()
	{
		_autoSaveTimer.Stop();
		if (_configuration == null || _loadedConfigPath == null)
		{
			return Task.FromResult(result: true);
		}
		Task<bool> saveTask = _saveTask;
		if (saveTask != null && !saveTask.IsCompleted)
		{
			return _saveTask;
		}
		return _saveTask = SaveConfigurationAsync(_configuration, _loadedConfigPath);
	}

	private async Task<bool> SaveConfigurationAsync(PluginConfiguration configuration, string path)
	{
		try
		{
			if (configuration.HasChanges)
			{
				if (_isActive)
				{
					SetSaveStatus("PluginConfigPage_Saving".GetLocalized(), "\ue895");
				}
				await configuration.SaveAsync(path);
			}
			if (_isActive && _configuration == configuration)
			{
				SetSaveStatus("DeviceInfo_Saved".GetLocalized(), "\ue73e");
				if (_hasSaveError)
				{
					ConfigMessageBar.IsOpen = false;
					_hasSaveError = false;
				}
			}
			return true;
		}
		catch (Exception ex)
		{
			if (_isActive && _configuration == configuration)
			{
				SetSaveStatus("PluginConfigPage_SaveFailed".GetLocalized(), "\ue783");
				ShowError("PluginConfigPage_SaveFailed".GetLocalized(), string.Format(CultureInfo.CurrentCulture, "PluginConfigPage_SaveFailedMessage".GetLocalized(), ex.Message), RetrySaveAsync);
				_hasSaveError = true;
			}
			return false;
		}
	}

	private void SetSaveStatus(string text, string glyph)
	{
		SaveStatusTextBlock.Text = text;
		SaveStatusIcon.Glyph = glyph;
	}

	private void ShowError(string title, string message, Func<Task> retryAction)
	{
		_retryAction = retryAction;
		_hasSaveError = false;
		ConfigMessageBar.Title = title;
		ConfigMessageBar.Message = message;
		ConfigMessageBar.IsOpen = true;
	}

	private void ShowLoadError(string title, string message, Func<Task> retryAction)
	{
		_retryAction = retryAction;
		_hasSaveError = false;
		ConfigLoadErrorBar.Title = title;
		ConfigLoadErrorBar.Message = message;
		ConfigLoadErrorBar.IsOpen = true;
		string text = FileLockHelper.DescribeFileUsers(_pluginItem?.ConfigFilePath);
		ConfigLockInfoBar.Message = text ?? string.Empty;
		ConfigLockInfoBar.IsOpen = text != null;
		ConfigLoadErrorOverlay.Visibility = Visibility.Visible;
		ConfigMessageBar.IsOpen = false;
	}

	private async Task RetrySaveAsync()
	{
		await SavePendingChangesAsync();
	}

	private async void OnRetryClick(object sender, RoutedEventArgs e)
	{
		if (_isLoading || _isRetrying || _retryAction == null)
		{
			return;
		}
		_isRetrying = true;
		try
		{
			await _retryAction();
		}
		finally
		{
			_isRetrying = false;
		}
	}

	private async void OnReloadClick(object sender, RoutedEventArgs e)
	{
		if (!_isLoading && !_isNavigatingBack)
		{
			ReloadButton.Focus(FocusState.Programmatic);
			if (await SavePendingChangesAsync() && _isActive)
			{
				await LoadConfigAsync();
			}
		}
	}

	public PluginConfigPage()
	{
		InitializeComponent();
		ConfigOptionsViewSource.Source = new PluginConfigOptionGroup[2]
		{
			new PluginConfigOptionGroup(_pinnedOptions),
			new PluginConfigOptionGroup(_regularOptions, _pinnedOptions)
		};
		ConfigGridView.ItemsSource = ConfigOptionsViewSource.View;
		InfoItemsControl.ItemsSource = _infoItems;
		_autoSaveTimer = base.DispatcherQueue.CreateTimer();
		_autoSaveTimer.Interval = TimeSpan.FromMilliseconds(350.0);
		_autoSaveTimer.IsRepeating = false;
		_autoSaveTimer.Tick += OnAutoSaveTimerTick;
		base.Loaded += OnPageLoaded;
		base.Unloaded += OnPageUnloaded;
	}

	private void OnPageLoaded(object sender, RoutedEventArgs e)
	{
		_isActive = base.Frame?.Content == this;
		RestorePageInteraction();
		EntranceStoryboard.Begin();
		StartGamepadWatcher();
	}

	private void OnPageUnloaded(object sender, RoutedEventArgs e)
	{
		StopGamepadWatcher();
		_exitAnimationCompletion?.TrySetResult(result: false);
		EntranceStoryboard.Stop();
		ExitStoryboard.Stop();
		RootLayoutGrid.IsHitTestVisible = true;
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Pages/PluginConfigPage.xaml");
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
			ConfigOptionsViewSource = target.As<CollectionViewSource>();
			break;
		case 3:
			EntranceStoryboard = target.As<Storyboard>();
			break;
		case 4:
			ExitStoryboard = target.As<Storyboard>();
			ExitStoryboard.Completed += OnExitStoryboardCompleted;
			break;
		case 13:
			target.As<TextBox>().TextChanged += OnTextOptionChanged;
			break;
		case 26:
			target.As<Button>().Click += OnPinOptionClick;
			break;
		case 30:
			RootLayoutGrid = target.As<Grid>();
			break;
		case 31:
			PageTranslation = target.As<TranslateTransform>();
			break;
		case 32:
			CompactLayout = target.As<VisualState>();
			break;
		case 33:
			WideLayout = target.As<VisualState>();
			break;
		case 34:
			ConfigLoadErrorOverlay = target.As<Grid>();
			break;
		case 35:
			ConfigLoadErrorBar = target.As<InfoBar>();
			break;
		case 36:
			ConfigLockInfoBar = target.As<InfoBar>();
			break;
		case 37:
			target.As<Button>().Click += OnRetryClick;
			break;
		case 38:
			ConfigMessageBar = target.As<InfoBar>();
			break;
		case 39:
			SettingsScrollViewer = target.As<ScrollViewer>();
			break;
		case 40:
			EmptyStatePanel = target.As<StackPanel>();
			break;
		case 41:
			LoadingPanel = target.As<StackPanel>();
			break;
		case 42:
			LoadingRing = target.As<ProgressRing>();
			break;
		case 43:
			EmptyStateIcon = target.As<FontIcon>();
			break;
		case 44:
			EmptyStateTitleTextBlock = target.As<TextBlock>();
			break;
		case 45:
			EmptyStateHintTextBlock = target.As<TextBlock>();
			break;
		case 46:
			ClearSearchButton = target.As<Button>();
			ClearSearchButton.Click += OnClearSearchClick;
			break;
		case 47:
			ConfigGridView = target.As<GridView>();
			break;
		case 50:
			target.As<Button>().Click += OnRetryClick;
			break;
		case 51:
			SettingsSearchBox = target.As<AutoSuggestBox>();
			SettingsSearchBox.TextChanged += OnSearchTextChanged;
			break;
		case 52:
			ReloadButton = target.As<Button>();
			ReloadButton.Click += OnReloadClick;
			break;
		case 53:
			OptionCountTextBlock = target.As<TextBlock>();
			break;
		case 54:
			SaveStatusPanel = target.As<StackPanel>();
			break;
		case 55:
			SaveStatusIcon = target.As<FontIcon>();
			break;
		case 56:
			SaveStatusTextBlock = target.As<TextBlock>();
			break;
		case 57:
			PluginMetadataPanel = target.As<StackPanel>();
			break;
		case 58:
			PluginInfoButton = target.As<Button>();
			break;
		case 59:
			InfoItemsControl = target.As<ItemsControl>();
			break;
		case 60:
			target.As<Button>().Click += OnOpenFolderClick;
			break;
		case 61:
			ConfigPathTextBlock = target.As<TextBlock>();
			break;
		case 66:
			DeveloperTextBlock = target.As<TextBlock>();
			break;
		case 67:
			ModifiedDatePanel = target.As<StackPanel>();
			break;
		case 68:
			ModifiedDateTextBlock = target.As<TextBlock>();
			break;
		case 69:
			TitleTextBlock = target.As<TextBlock>();
			break;
		case 70:
			DescriptionTextBlock = target.As<TextBlock>();
			break;
		case 71:
			BackButton = target.As<Button>();
			BackButton.Click += OnBackClick;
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
		case 6:
		{
			StackPanel stackPanel4 = (StackPanel)target;
			PluginConfigPage_obj6_Bindings pluginConfigPage_obj6_Bindings = new PluginConfigPage_obj6_Bindings();
			result = pluginConfigPage_obj6_Bindings;
			pluginConfigPage_obj6_Bindings.SetDataRoot(stackPanel4.DataContext);
			pluginConfigPage_obj6_Bindings.SetConverterLookupRoot(this);
			stackPanel4.DataContextChanged += pluginConfigPage_obj6_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(stackPanel4, pluginConfigPage_obj6_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(stackPanel4, pluginConfigPage_obj6_Bindings);
			break;
		}
		case 11:
		{
			StackPanel stackPanel3 = (StackPanel)target;
			PluginConfigPage_obj11_Bindings pluginConfigPage_obj11_Bindings = new PluginConfigPage_obj11_Bindings();
			result = pluginConfigPage_obj11_Bindings;
			pluginConfigPage_obj11_Bindings.SetDataRoot(stackPanel3.DataContext);
			stackPanel3.DataContextChanged += pluginConfigPage_obj11_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(stackPanel3, pluginConfigPage_obj11_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(stackPanel3, pluginConfigPage_obj11_Bindings);
			break;
		}
		case 15:
		{
			StackPanel stackPanel2 = (StackPanel)target;
			PluginConfigPage_obj15_Bindings pluginConfigPage_obj15_Bindings = new PluginConfigPage_obj15_Bindings();
			result = pluginConfigPage_obj15_Bindings;
			pluginConfigPage_obj15_Bindings.SetDataRoot(stackPanel2.DataContext);
			stackPanel2.DataContextChanged += pluginConfigPage_obj15_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(stackPanel2, pluginConfigPage_obj15_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(stackPanel2, pluginConfigPage_obj15_Bindings);
			break;
		}
		case 19:
		{
			StackPanel stackPanel = (StackPanel)target;
			PluginConfigPage_obj19_Bindings pluginConfigPage_obj19_Bindings = new PluginConfigPage_obj19_Bindings();
			result = pluginConfigPage_obj19_Bindings;
			pluginConfigPage_obj19_Bindings.SetDataRoot(stackPanel.DataContext);
			stackPanel.DataContextChanged += pluginConfigPage_obj19_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(stackPanel, pluginConfigPage_obj19_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(stackPanel, pluginConfigPage_obj19_Bindings);
			break;
		}
		case 23:
		{
			Grid grid2 = (Grid)target;
			PluginConfigPage_obj23_Bindings pluginConfigPage_obj23_Bindings = new PluginConfigPage_obj23_Bindings();
			result = pluginConfigPage_obj23_Bindings;
			pluginConfigPage_obj23_Bindings.SetDataRoot(grid2.DataContext);
			pluginConfigPage_obj23_Bindings.SetConverterLookupRoot(this);
			grid2.DataContextChanged += pluginConfigPage_obj23_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(grid2, pluginConfigPage_obj23_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(grid2, pluginConfigPage_obj23_Bindings);
			break;
		}
		case 49:
		{
			Rectangle rectangle = (Rectangle)target;
			PluginConfigPage_obj49_Bindings pluginConfigPage_obj49_Bindings = new PluginConfigPage_obj49_Bindings();
			result = pluginConfigPage_obj49_Bindings;
			pluginConfigPage_obj49_Bindings.SetDataRoot(rectangle.DataContext);
			pluginConfigPage_obj49_Bindings.SetConverterLookupRoot(this);
			rectangle.DataContextChanged += pluginConfigPage_obj49_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(rectangle, pluginConfigPage_obj49_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(rectangle, pluginConfigPage_obj49_Bindings);
			break;
		}
		case 63:
		{
			Grid grid = (Grid)target;
			PluginConfigPage_obj63_Bindings pluginConfigPage_obj63_Bindings = new PluginConfigPage_obj63_Bindings();
			result = pluginConfigPage_obj63_Bindings;
			pluginConfigPage_obj63_Bindings.SetDataRoot(grid.DataContext);
			grid.DataContextChanged += pluginConfigPage_obj63_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(grid, pluginConfigPage_obj63_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(grid, pluginConfigPage_obj63_Bindings);
			break;
		}
		}
		return result;
	}
}
