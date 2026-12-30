using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using FufuLauncher.Models;
using FufuLauncher.Services.Mcp;
using FufuLauncher.ViewModels;
using Microsoft.UI;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using Windows.ApplicationModel.DataTransfer;
using Windows.Graphics;
using Windows.UI;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
public sealed class McpWindow : Window, IComponentConnector
{
	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private interface IMcpWindow_Bindings
	{
		void Initialize();

		void Update();

		void StopTracking();

		void DisconnectUnloadedObject(int connectionId);
	}

	private interface IMcpWindow_BindingsScopeConnector
	{
		WeakReference Parent { get; set; }

		bool ContainsElement(int connectionId);

		void RegisterForElementConnection(int connectionId, IComponentConnector connector);
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	private static class XamlBindingSetters
	{
		public static void Set_Microsoft_UI_Xaml_Controls_InfoBar_IsOpen(InfoBar obj, bool value)
		{
			obj.IsOpen = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(ToggleSwitch obj, bool value)
		{
			obj.IsOn = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_InfoBar_Message(InfoBar obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.Message = value ?? string.Empty;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(TextBlock obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.Text = value ?? string.Empty;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_ItemsRepeater_ItemsSource(ItemsRepeater obj, object value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = XamlBindingHelper.ConvertValue(typeof(object), targetNullValue);
			}
			obj.ItemsSource = value;
		}

		public static void Set_Microsoft_UI_Xaml_UIElement_Visibility(UIElement obj, Visibility value)
		{
			obj.Visibility = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(Control obj, bool value)
		{
			obj.IsEnabled = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_ContentControl_Content(ContentControl obj, object value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = XamlBindingHelper.ConvertValue(typeof(object), targetNullValue);
			}
			obj.Content = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_TextBox_Text(TextBox obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.Text = value ?? string.Empty;
		}

		public static void Set_Microsoft_UI_Xaml_Automation_AutomationProperties_LabeledBy(DependencyObject obj, UIElement value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = (UIElement)XamlBindingHelper.ConvertValue(typeof(UIElement), targetNullValue);
			}
			AutomationProperties.SetLabeledBy(obj, value);
		}

		public static void Set_Microsoft_UI_Xaml_Controls_Primitives_Selector_SelectedIndex(Selector obj, int value)
		{
			obj.SelectedIndex = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(ItemsControl obj, object value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = XamlBindingHelper.ConvertValue(typeof(object), targetNullValue);
			}
			obj.ItemsSource = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_NumberBox_Value(NumberBox obj, double value)
		{
			obj.Value = value;
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class McpWindow_obj14_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IMcpWindow_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class McpWindow_obj14_BindingsTracking
		{
			private WeakReference<McpWindow_obj14_Bindings> weakRefToBindingObj;

			public McpWindow_obj14_BindingsTracking(McpWindow_obj14_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<McpWindow_obj14_Bindings>(obj);
			}

			public McpWindow_obj14_Bindings TryGetBindingObject()
			{
				McpWindow_obj14_Bindings target = null;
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
				McpWindow_obj14_Bindings mcpWindow_obj14_Bindings = TryGetBindingObject();
				if (mcpWindow_obj14_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				McpToolToggleItem mcpToolToggleItem = sender as McpToolToggleItem;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (mcpToolToggleItem != null)
					{
						mcpWindow_obj14_Bindings.Update_IsEnabled(mcpToolToggleItem.IsEnabled, 1073741824);
					}
				}
				else if (propertyName == "IsEnabled" && mcpToolToggleItem != null)
				{
					mcpWindow_obj14_Bindings.Update_IsEnabled(mcpToolToggleItem.IsEnabled, 1073741824);
				}
			}

			public void UpdateChildListeners_(McpToolToggleItem obj)
			{
				McpWindow_obj14_Bindings mcpWindow_obj14_Bindings = TryGetBindingObject();
				if (mcpWindow_obj14_Bindings != null)
				{
					if (mcpWindow_obj14_Bindings.dataRoot != null)
					{
						((INotifyPropertyChanged)mcpWindow_obj14_Bindings.dataRoot).PropertyChanged -= PropertyChanged_;
					}
					if (obj != null)
					{
						mcpWindow_obj14_Bindings.dataRoot = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_;
					}
				}
			}

			public void RegisterTwoWayListener_15(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_15_IsOn();
				});
			}
		}

		private McpToolToggleItem dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj14;

		private ToggleSwitch obj15;

		private TextBlock obj16;

		private TextBlock obj17;

		private McpWindow_obj14_BindingsTracking bindingsTracking;

		public McpWindow_obj14_Bindings()
		{
			bindingsTracking = new McpWindow_obj14_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 14:
				obj14 = new WeakReference(target.As<Grid>());
				break;
			case 15:
				obj15 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_15(obj15);
				break;
			case 16:
				obj16 = target.As<TextBlock>();
				break;
			case 17:
				obj17 = target.As<TextBlock>();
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
					Grid grid = obj14.Target as Grid;
					if (grid != null)
					{
						grid.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<McpToolToggleItem>(), 1 << phase);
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
				dataRoot = newDataRoot.As<McpToolToggleItem>();
				return true;
			}
			return false;
		}

		private void Update_(McpToolToggleItem obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_(obj);
			if (obj != null)
			{
				if ((phase & -1073741823) != 0)
				{
					Update_IsEnabled(obj.IsEnabled, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_Title(obj.Title, phase);
					Update_Description(obj.Description, phase);
				}
			}
		}

		private void Update_IsEnabled(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj15, obj);
			}
		}

		private void Update_Title(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj16, obj, null);
			}
		}

		private void Update_Description(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj17, obj, null);
			}
		}

		private void UpdateTwoWay_15_IsOn()
		{
			if (initialized && dataRoot != null)
			{
				dataRoot.IsEnabled = obj15.IsOn;
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class McpWindow_obj19_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IMcpWindow_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class McpWindow_obj19_BindingsTracking
		{
			private WeakReference<McpWindow_obj19_Bindings> weakRefToBindingObj;

			public McpWindow_obj19_BindingsTracking(McpWindow_obj19_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<McpWindow_obj19_Bindings>(obj);
			}

			public McpWindow_obj19_Bindings TryGetBindingObject()
			{
				McpWindow_obj19_Bindings target = null;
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
				McpWindow_obj19_Bindings mcpWindow_obj19_Bindings = TryGetBindingObject();
				if (mcpWindow_obj19_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				McpToolToggleItem mcpToolToggleItem = sender as McpToolToggleItem;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (mcpToolToggleItem != null)
					{
						mcpWindow_obj19_Bindings.Update_IsEnabled(mcpToolToggleItem.IsEnabled, 1073741824);
					}
				}
				else if (propertyName == "IsEnabled" && mcpToolToggleItem != null)
				{
					mcpWindow_obj19_Bindings.Update_IsEnabled(mcpToolToggleItem.IsEnabled, 1073741824);
				}
			}

			public void UpdateChildListeners_(McpToolToggleItem obj)
			{
				McpWindow_obj19_Bindings mcpWindow_obj19_Bindings = TryGetBindingObject();
				if (mcpWindow_obj19_Bindings != null)
				{
					if (mcpWindow_obj19_Bindings.dataRoot != null)
					{
						((INotifyPropertyChanged)mcpWindow_obj19_Bindings.dataRoot).PropertyChanged -= PropertyChanged_;
					}
					if (obj != null)
					{
						mcpWindow_obj19_Bindings.dataRoot = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_;
					}
				}
			}

			public void RegisterTwoWayListener_20(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_20_IsOn();
				});
			}
		}

		private McpToolToggleItem dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj19;

		private ToggleSwitch obj20;

		private TextBlock obj21;

		private TextBlock obj22;

		private McpWindow_obj19_BindingsTracking bindingsTracking;

		public McpWindow_obj19_Bindings()
		{
			bindingsTracking = new McpWindow_obj19_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 19:
				obj19 = new WeakReference(target.As<Grid>());
				break;
			case 20:
				obj20 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_20(obj20);
				break;
			case 21:
				obj21 = target.As<TextBlock>();
				break;
			case 22:
				obj22 = target.As<TextBlock>();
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
					Grid grid = obj19.Target as Grid;
					if (grid != null)
					{
						grid.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<McpToolToggleItem>(), 1 << phase);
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
				dataRoot = newDataRoot.As<McpToolToggleItem>();
				return true;
			}
			return false;
		}

		private void Update_(McpToolToggleItem obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_(obj);
			if (obj != null)
			{
				if ((phase & -1073741823) != 0)
				{
					Update_IsEnabled(obj.IsEnabled, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_Title(obj.Title, phase);
					Update_Description(obj.Description, phase);
				}
			}
		}

		private void Update_IsEnabled(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj20, obj);
			}
		}

		private void Update_Title(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj21, obj, null);
			}
		}

		private void Update_Description(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj22, obj, null);
			}
		}

		private void UpdateTwoWay_20_IsOn()
		{
			if (initialized && dataRoot != null)
			{
				dataRoot.IsEnabled = obj20.IsOn;
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class McpWindow_obj24_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IMcpWindow_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class McpWindow_obj24_BindingsTracking
		{
			private WeakReference<McpWindow_obj24_Bindings> weakRefToBindingObj;

			public McpWindow_obj24_BindingsTracking(McpWindow_obj24_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<McpWindow_obj24_Bindings>(obj);
			}

			public McpWindow_obj24_Bindings TryGetBindingObject()
			{
				McpWindow_obj24_Bindings target = null;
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
				McpWindow_obj24_Bindings mcpWindow_obj24_Bindings = TryGetBindingObject();
				if (mcpWindow_obj24_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				McpToolToggleItem mcpToolToggleItem = sender as McpToolToggleItem;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (mcpToolToggleItem != null)
					{
						mcpWindow_obj24_Bindings.Update_IsEnabled(mcpToolToggleItem.IsEnabled, 1073741824);
					}
				}
				else if (propertyName == "IsEnabled" && mcpToolToggleItem != null)
				{
					mcpWindow_obj24_Bindings.Update_IsEnabled(mcpToolToggleItem.IsEnabled, 1073741824);
				}
			}

			public void UpdateChildListeners_(McpToolToggleItem obj)
			{
				McpWindow_obj24_Bindings mcpWindow_obj24_Bindings = TryGetBindingObject();
				if (mcpWindow_obj24_Bindings != null)
				{
					if (mcpWindow_obj24_Bindings.dataRoot != null)
					{
						((INotifyPropertyChanged)mcpWindow_obj24_Bindings.dataRoot).PropertyChanged -= PropertyChanged_;
					}
					if (obj != null)
					{
						mcpWindow_obj24_Bindings.dataRoot = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_;
					}
				}
			}

			public void RegisterTwoWayListener_25(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_25_IsOn();
				});
			}
		}

		private McpToolToggleItem dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj24;

		private ToggleSwitch obj25;

		private TextBlock obj26;

		private TextBlock obj27;

		private McpWindow_obj24_BindingsTracking bindingsTracking;

		public McpWindow_obj24_Bindings()
		{
			bindingsTracking = new McpWindow_obj24_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 24:
				obj24 = new WeakReference(target.As<Grid>());
				break;
			case 25:
				obj25 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_25(obj25);
				break;
			case 26:
				obj26 = target.As<TextBlock>();
				break;
			case 27:
				obj27 = target.As<TextBlock>();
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
					Grid grid = obj24.Target as Grid;
					if (grid != null)
					{
						grid.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<McpToolToggleItem>(), 1 << phase);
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
				dataRoot = newDataRoot.As<McpToolToggleItem>();
				return true;
			}
			return false;
		}

		private void Update_(McpToolToggleItem obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_(obj);
			if (obj != null)
			{
				if ((phase & -1073741823) != 0)
				{
					Update_IsEnabled(obj.IsEnabled, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_Title(obj.Title, phase);
					Update_Description(obj.Description, phase);
				}
			}
		}

		private void Update_IsEnabled(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj25, obj);
			}
		}

		private void Update_Title(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj26, obj, null);
			}
		}

		private void Update_Description(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj27, obj, null);
			}
		}

		private void UpdateTwoWay_25_IsOn()
		{
			if (initialized && dataRoot != null)
			{
				dataRoot.IsEnabled = obj25.IsOn;
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class McpWindow_obj29_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IMcpWindow_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class McpWindow_obj29_BindingsTracking
		{
			private WeakReference<McpWindow_obj29_Bindings> weakRefToBindingObj;

			public McpWindow_obj29_BindingsTracking(McpWindow_obj29_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<McpWindow_obj29_Bindings>(obj);
			}

			public McpWindow_obj29_Bindings TryGetBindingObject()
			{
				McpWindow_obj29_Bindings target = null;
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
				McpWindow_obj29_Bindings mcpWindow_obj29_Bindings = TryGetBindingObject();
				if (mcpWindow_obj29_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				McpToolToggleItem mcpToolToggleItem = sender as McpToolToggleItem;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (mcpToolToggleItem != null)
					{
						mcpWindow_obj29_Bindings.Update_IsEnabled(mcpToolToggleItem.IsEnabled, 1073741824);
					}
				}
				else if (propertyName == "IsEnabled" && mcpToolToggleItem != null)
				{
					mcpWindow_obj29_Bindings.Update_IsEnabled(mcpToolToggleItem.IsEnabled, 1073741824);
				}
			}

			public void UpdateChildListeners_(McpToolToggleItem obj)
			{
				McpWindow_obj29_Bindings mcpWindow_obj29_Bindings = TryGetBindingObject();
				if (mcpWindow_obj29_Bindings != null)
				{
					if (mcpWindow_obj29_Bindings.dataRoot != null)
					{
						((INotifyPropertyChanged)mcpWindow_obj29_Bindings.dataRoot).PropertyChanged -= PropertyChanged_;
					}
					if (obj != null)
					{
						mcpWindow_obj29_Bindings.dataRoot = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_;
					}
				}
			}

			public void RegisterTwoWayListener_30(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_30_IsOn();
				});
			}
		}

		private McpToolToggleItem dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj29;

		private ToggleSwitch obj30;

		private TextBlock obj31;

		private TextBlock obj32;

		private McpWindow_obj29_BindingsTracking bindingsTracking;

		public McpWindow_obj29_Bindings()
		{
			bindingsTracking = new McpWindow_obj29_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 29:
				obj29 = new WeakReference(target.As<Grid>());
				break;
			case 30:
				obj30 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_30(obj30);
				break;
			case 31:
				obj31 = target.As<TextBlock>();
				break;
			case 32:
				obj32 = target.As<TextBlock>();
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
					Grid grid = obj29.Target as Grid;
					if (grid != null)
					{
						grid.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<McpToolToggleItem>(), 1 << phase);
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
				dataRoot = newDataRoot.As<McpToolToggleItem>();
				return true;
			}
			return false;
		}

		private void Update_(McpToolToggleItem obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_(obj);
			if (obj != null)
			{
				if ((phase & -1073741823) != 0)
				{
					Update_IsEnabled(obj.IsEnabled, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_Title(obj.Title, phase);
					Update_Description(obj.Description, phase);
				}
			}
		}

		private void Update_IsEnabled(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj30, obj);
			}
		}

		private void Update_Title(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj31, obj, null);
			}
		}

		private void Update_Description(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj32, obj, null);
			}
		}

		private void UpdateTwoWay_30_IsOn()
		{
			if (initialized && dataRoot != null)
			{
				dataRoot.IsEnabled = obj30.IsOn;
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class McpWindow_obj34_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IMcpWindow_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class McpWindow_obj34_BindingsTracking
		{
			private WeakReference<McpWindow_obj34_Bindings> weakRefToBindingObj;

			public McpWindow_obj34_BindingsTracking(McpWindow_obj34_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<McpWindow_obj34_Bindings>(obj);
			}

			public McpWindow_obj34_Bindings TryGetBindingObject()
			{
				McpWindow_obj34_Bindings target = null;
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
				McpWindow_obj34_Bindings mcpWindow_obj34_Bindings = TryGetBindingObject();
				if (mcpWindow_obj34_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				McpToolToggleItem mcpToolToggleItem = sender as McpToolToggleItem;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (mcpToolToggleItem != null)
					{
						mcpWindow_obj34_Bindings.Update_IsEnabled(mcpToolToggleItem.IsEnabled, 1073741824);
					}
				}
				else if (propertyName == "IsEnabled" && mcpToolToggleItem != null)
				{
					mcpWindow_obj34_Bindings.Update_IsEnabled(mcpToolToggleItem.IsEnabled, 1073741824);
				}
			}

			public void UpdateChildListeners_(McpToolToggleItem obj)
			{
				McpWindow_obj34_Bindings mcpWindow_obj34_Bindings = TryGetBindingObject();
				if (mcpWindow_obj34_Bindings != null)
				{
					if (mcpWindow_obj34_Bindings.dataRoot != null)
					{
						((INotifyPropertyChanged)mcpWindow_obj34_Bindings.dataRoot).PropertyChanged -= PropertyChanged_;
					}
					if (obj != null)
					{
						mcpWindow_obj34_Bindings.dataRoot = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_;
					}
				}
			}

			public void RegisterTwoWayListener_35(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_35_IsOn();
				});
			}
		}

		private McpToolToggleItem dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj34;

		private ToggleSwitch obj35;

		private TextBlock obj36;

		private TextBlock obj37;

		private McpWindow_obj34_BindingsTracking bindingsTracking;

		public McpWindow_obj34_Bindings()
		{
			bindingsTracking = new McpWindow_obj34_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 34:
				obj34 = new WeakReference(target.As<Grid>());
				break;
			case 35:
				obj35 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_35(obj35);
				break;
			case 36:
				obj36 = target.As<TextBlock>();
				break;
			case 37:
				obj37 = target.As<TextBlock>();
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
					Grid grid = obj34.Target as Grid;
					if (grid != null)
					{
						grid.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<McpToolToggleItem>(), 1 << phase);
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
				dataRoot = newDataRoot.As<McpToolToggleItem>();
				return true;
			}
			return false;
		}

		private void Update_(McpToolToggleItem obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_(obj);
			if (obj != null)
			{
				if ((phase & -1073741823) != 0)
				{
					Update_IsEnabled(obj.IsEnabled, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_Title(obj.Title, phase);
					Update_Description(obj.Description, phase);
				}
			}
		}

		private void Update_IsEnabled(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj35, obj);
			}
		}

		private void Update_Title(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj36, obj, null);
			}
		}

		private void Update_Description(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj37, obj, null);
			}
		}

		private void UpdateTwoWay_35_IsOn()
		{
			if (initialized && dataRoot != null)
			{
				dataRoot.IsEnabled = obj35.IsOn;
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class McpWindow_obj57_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IMcpWindow_Bindings
	{
		private McpAgentDescriptor dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj57;

		public void Connect(int connectionId, object target)
		{
			if (connectionId == 57)
			{
				obj57 = new WeakReference(target.As<TextBlock>());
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
					TextBlock textBlock = obj57.Target as TextBlock;
					if (textBlock != null)
					{
						textBlock.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<McpAgentDescriptor>(), 1 << phase);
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
				dataRoot = newDataRoot.As<McpAgentDescriptor>();
				return true;
			}
			return false;
		}

		private void Update_(McpAgentDescriptor obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_DisplayName(obj.DisplayName, phase);
			}
		}

		private void Update_DisplayName(string obj, int phase)
		{
			if ((phase & -2147483647) != 0 && obj57.Target as TextBlock != null)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj57.Target as TextBlock, obj, null);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
	[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
	private class McpWindow_obj1_Bindings : IComponentConnector, IMcpWindow_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class McpWindow_obj1_BindingsTracking
		{
			private WeakReference<McpWindow_obj1_Bindings> weakRefToBindingObj;

			private McpSettingsViewModel cache_ViewModel;

			private ObservableCollection<McpToolToggleItem> cache_ViewModel_PluginTools;

			private ObservableCollection<McpToolToggleItem> cache_ViewModel_GameTools;

			private ObservableCollection<McpToolToggleItem> cache_ViewModel_InterfaceTools;

			private ObservableCollection<McpToolToggleItem> cache_ViewModel_PlayerTools;

			private ObservableCollection<McpToolToggleItem> cache_ViewModel_SystemTools;

			public McpWindow_obj1_BindingsTracking(McpWindow_obj1_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<McpWindow_obj1_Bindings>(obj);
			}

			public McpWindow_obj1_Bindings TryGetBindingObject()
			{
				McpWindow_obj1_Bindings target = null;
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
				UpdateChildListeners_ViewModel_PluginTools(null);
				UpdateChildListeners_ViewModel_GameTools(null);
				UpdateChildListeners_ViewModel_InterfaceTools(null);
				UpdateChildListeners_ViewModel_PlayerTools(null);
				UpdateChildListeners_ViewModel_SystemTools(null);
			}

			public void PropertyChanged_ViewModel(object sender, PropertyChangedEventArgs e)
			{
				McpWindow_obj1_Bindings mcpWindow_obj1_Bindings = TryGetBindingObject();
				if (mcpWindow_obj1_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				McpSettingsViewModel mcpSettingsViewModel = sender as McpSettingsViewModel;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (mcpSettingsViewModel != null)
					{
						mcpWindow_obj1_Bindings.Update_ViewModel_IsEnabled(mcpSettingsViewModel.IsEnabled, 1073741824);
						mcpWindow_obj1_Bindings.Update_ViewModel_HasError(mcpSettingsViewModel.HasError, 1073741824);
						mcpWindow_obj1_Bindings.Update_ViewModel_ErrorMessage(mcpSettingsViewModel.ErrorMessage, 1073741824);
						mcpWindow_obj1_Bindings.Update_ViewModel_AuditSummary(mcpSettingsViewModel.AuditSummary, 1073741824);
						mcpWindow_obj1_Bindings.Update_ViewModel_PluginTools(mcpSettingsViewModel.PluginTools, 1073741824);
						mcpWindow_obj1_Bindings.Update_ViewModel_GameTools(mcpSettingsViewModel.GameTools, 1073741824);
						mcpWindow_obj1_Bindings.Update_ViewModel_InterfaceTools(mcpSettingsViewModel.InterfaceTools, 1073741824);
						mcpWindow_obj1_Bindings.Update_ViewModel_PlayerTools(mcpSettingsViewModel.PlayerTools, 1073741824);
						mcpWindow_obj1_Bindings.Update_ViewModel_SystemTools(mcpSettingsViewModel.SystemTools, 1073741824);
						mcpWindow_obj1_Bindings.Update_ViewModel_ClientEndpointWarningVisibility(mcpSettingsViewModel.ClientEndpointWarningVisibility, 1073741824);
						mcpWindow_obj1_Bindings.Update_ViewModel_DshProfileVisibility(mcpSettingsViewModel.DshProfileVisibility, 1073741824);
						mcpWindow_obj1_Bindings.Update_ViewModel_ClientNoteText(mcpSettingsViewModel.ClientNoteText, 1073741824);
						mcpWindow_obj1_Bindings.Update_ViewModel_ClientNoteVisibility(mcpSettingsViewModel.ClientNoteVisibility, 1073741824);
						mcpWindow_obj1_Bindings.Update_ViewModel_ClientActionMessage(mcpSettingsViewModel.ClientActionMessage, 1073741824);
						mcpWindow_obj1_Bindings.Update_ViewModel_ClientActionSuccessVisibility(mcpSettingsViewModel.ClientActionSuccessVisibility, 1073741824);
						mcpWindow_obj1_Bindings.Update_ViewModel_ClientActionErrorVisibility(mcpSettingsViewModel.ClientActionErrorVisibility, 1073741824);
						mcpWindow_obj1_Bindings.Update_ViewModel_IsClientIntegrationReady(mcpSettingsViewModel.IsClientIntegrationReady, 1073741824);
						mcpWindow_obj1_Bindings.Update_ViewModel_ClientInstallButtonText(mcpSettingsViewModel.ClientInstallButtonText, 1073741824);
						mcpWindow_obj1_Bindings.Update_ViewModel_ClientConfigSnippet(mcpSettingsViewModel.ClientConfigSnippet, 1073741824);
						mcpWindow_obj1_Bindings.Update_ViewModel_ClientConfigPath(mcpSettingsViewModel.ClientConfigPath, 1073741824);
						mcpWindow_obj1_Bindings.Update_ViewModel_ClientConfigStatus(mcpSettingsViewModel.ClientConfigStatus, 1073741824);
						mcpWindow_obj1_Bindings.Update_ViewModel_DshProfilesCaption(mcpSettingsViewModel.DshProfilesCaption, 1073741824);
						mcpWindow_obj1_Bindings.Update_ViewModel_DshProfileName(mcpSettingsViewModel.DshProfileName, 1073741824);
						mcpWindow_obj1_Bindings.Update_ViewModel_EndpointModeIndex(mcpSettingsViewModel.EndpointModeIndex, 1073741824);
						mcpWindow_obj1_Bindings.Update_ViewModel_SelectedAgentIndex(mcpSettingsViewModel.SelectedAgentIndex, 1073741824);
						mcpWindow_obj1_Bindings.Update_ViewModel_AuthOffWarningVisibility(mcpSettingsViewModel.AuthOffWarningVisibility, 1073741824);
						mcpWindow_obj1_Bindings.Update_ViewModel_AuthSettingsVisibility(mcpSettingsViewModel.AuthSettingsVisibility, 1073741824);
						mcpWindow_obj1_Bindings.Update_ViewModel_IpEditorVisibility(mcpSettingsViewModel.IpEditorVisibility, 1073741824);
						mcpWindow_obj1_Bindings.Update_ViewModel_IpRulesText(mcpSettingsViewModel.IpRulesText, 1073741824);
						mcpWindow_obj1_Bindings.Update_ViewModel_IpRulesHintVisibility(mcpSettingsViewModel.IpRulesHintVisibility, 1073741824);
						mcpWindow_obj1_Bindings.Update_ViewModel_IpError(mcpSettingsViewModel.IpError, 1073741824);
						mcpWindow_obj1_Bindings.Update_ViewModel_IpErrorVisibility(mcpSettingsViewModel.IpErrorVisibility, 1073741824);
						mcpWindow_obj1_Bindings.Update_ViewModel_IpModeIndex(mcpSettingsViewModel.IpModeIndex, 1073741824);
						mcpWindow_obj1_Bindings.Update_ViewModel_IpFilterEnabled(mcpSettingsViewModel.IpFilterEnabled, 1073741824);
						mcpWindow_obj1_Bindings.Update_ViewModel_AutoTokenVisibility(mcpSettingsViewModel.AutoTokenVisibility, 1073741824);
						mcpWindow_obj1_Bindings.Update_ViewModel_CustomTokenVisibility(mcpSettingsViewModel.CustomTokenVisibility, 1073741824);
						mcpWindow_obj1_Bindings.Update_ViewModel_TokenError(mcpSettingsViewModel.TokenError, 1073741824);
						mcpWindow_obj1_Bindings.Update_ViewModel_TokenErrorVisibility(mcpSettingsViewModel.TokenErrorVisibility, 1073741824);
						mcpWindow_obj1_Bindings.Update_ViewModel_CustomToken(mcpSettingsViewModel.CustomToken, 1073741824);
						mcpWindow_obj1_Bindings.Update_ViewModel_AccessToken(mcpSettingsViewModel.AccessToken, 1073741824);
						mcpWindow_obj1_Bindings.Update_ViewModel_TokenModeIndex(mcpSettingsViewModel.TokenModeIndex, 1073741824);
						mcpWindow_obj1_Bindings.Update_ViewModel_RequireAuth(mcpSettingsViewModel.RequireAuth, 1073741824);
						mcpWindow_obj1_Bindings.Update_ViewModel_Port(mcpSettingsViewModel.Port, 1073741824);
						mcpWindow_obj1_Bindings.Update_ViewModel_StatusText(mcpSettingsViewModel.StatusText, 1073741824);
						mcpWindow_obj1_Bindings.Update_ViewModel_EndpointText(mcpSettingsViewModel.EndpointText, 1073741824);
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
					case 9:
						switch (propertyName[0])
						{
						case 'I':
							if (propertyName == "IsEnabled" && mcpSettingsViewModel != null)
							{
								mcpWindow_obj1_Bindings.Update_ViewModel_IsEnabled(mcpSettingsViewModel.IsEnabled, 1073741824);
							}
							break;
						case 'G':
							if (propertyName == "GameTools" && mcpSettingsViewModel != null)
							{
								mcpWindow_obj1_Bindings.Update_ViewModel_GameTools(mcpSettingsViewModel.GameTools, 1073741824);
							}
							break;
						}
						break;
					case 12:
						switch (propertyName[1])
						{
						case 'r':
							if (propertyName == "ErrorMessage" && mcpSettingsViewModel != null)
							{
								mcpWindow_obj1_Bindings.Update_ViewModel_ErrorMessage(mcpSettingsViewModel.ErrorMessage, 1073741824);
							}
							break;
						case 'u':
							if (propertyName == "AuditSummary" && mcpSettingsViewModel != null)
							{
								mcpWindow_obj1_Bindings.Update_ViewModel_AuditSummary(mcpSettingsViewModel.AuditSummary, 1073741824);
							}
							break;
						case 'n':
							if (propertyName == "EndpointText" && mcpSettingsViewModel != null)
							{
								mcpWindow_obj1_Bindings.Update_ViewModel_EndpointText(mcpSettingsViewModel.EndpointText, 1073741824);
							}
							break;
						}
						break;
					case 11:
						switch (propertyName[2])
						{
						case 'u':
							if (propertyName == "PluginTools" && mcpSettingsViewModel != null)
							{
								mcpWindow_obj1_Bindings.Update_ViewModel_PluginTools(mcpSettingsViewModel.PluginTools, 1073741824);
							}
							break;
						case 'a':
							if (propertyName == "PlayerTools" && mcpSettingsViewModel != null)
							{
								mcpWindow_obj1_Bindings.Update_ViewModel_PlayerTools(mcpSettingsViewModel.PlayerTools, 1073741824);
							}
							break;
						case 's':
							if (!(propertyName == "SystemTools"))
							{
								if (propertyName == "CustomToken" && mcpSettingsViewModel != null)
								{
									mcpWindow_obj1_Bindings.Update_ViewModel_CustomToken(mcpSettingsViewModel.CustomToken, 1073741824);
								}
							}
							else if (mcpSettingsViewModel != null)
							{
								mcpWindow_obj1_Bindings.Update_ViewModel_SystemTools(mcpSettingsViewModel.SystemTools, 1073741824);
							}
							break;
						case 'R':
							if (propertyName == "IpRulesText" && mcpSettingsViewModel != null)
							{
								mcpWindow_obj1_Bindings.Update_ViewModel_IpRulesText(mcpSettingsViewModel.IpRulesText, 1073741824);
							}
							break;
						case 'M':
							if (propertyName == "IpModeIndex" && mcpSettingsViewModel != null)
							{
								mcpWindow_obj1_Bindings.Update_ViewModel_IpModeIndex(mcpSettingsViewModel.IpModeIndex, 1073741824);
							}
							break;
						case 'c':
							if (propertyName == "AccessToken" && mcpSettingsViewModel != null)
							{
								mcpWindow_obj1_Bindings.Update_ViewModel_AccessToken(mcpSettingsViewModel.AccessToken, 1073741824);
							}
							break;
						case 'q':
							if (propertyName == "RequireAuth" && mcpSettingsViewModel != null)
							{
								mcpWindow_obj1_Bindings.Update_ViewModel_RequireAuth(mcpSettingsViewModel.RequireAuth, 1073741824);
							}
							break;
						}
						break;
					case 14:
						switch (propertyName[0])
						{
						case 'I':
							if (propertyName == "InterfaceTools" && mcpSettingsViewModel != null)
							{
								mcpWindow_obj1_Bindings.Update_ViewModel_InterfaceTools(mcpSettingsViewModel.InterfaceTools, 1073741824);
							}
							break;
						case 'C':
							if (propertyName == "ClientNoteText" && mcpSettingsViewModel != null)
							{
								mcpWindow_obj1_Bindings.Update_ViewModel_ClientNoteText(mcpSettingsViewModel.ClientNoteText, 1073741824);
							}
							break;
						case 'D':
							if (propertyName == "DshProfileName" && mcpSettingsViewModel != null)
							{
								mcpWindow_obj1_Bindings.Update_ViewModel_DshProfileName(mcpSettingsViewModel.DshProfileName, 1073741824);
							}
							break;
						case 'T':
							if (propertyName == "TokenModeIndex" && mcpSettingsViewModel != null)
							{
								mcpWindow_obj1_Bindings.Update_ViewModel_TokenModeIndex(mcpSettingsViewModel.TokenModeIndex, 1073741824);
							}
							break;
						}
						break;
					case 20:
						switch (propertyName[0])
						{
						case 'D':
							if (propertyName == "DshProfileVisibility" && mcpSettingsViewModel != null)
							{
								mcpWindow_obj1_Bindings.Update_ViewModel_DshProfileVisibility(mcpSettingsViewModel.DshProfileVisibility, 1073741824);
							}
							break;
						case 'C':
							if (propertyName == "ClientNoteVisibility" && mcpSettingsViewModel != null)
							{
								mcpWindow_obj1_Bindings.Update_ViewModel_ClientNoteVisibility(mcpSettingsViewModel.ClientNoteVisibility, 1073741824);
							}
							break;
						case 'T':
							if (propertyName == "TokenErrorVisibility" && mcpSettingsViewModel != null)
							{
								mcpWindow_obj1_Bindings.Update_ViewModel_TokenErrorVisibility(mcpSettingsViewModel.TokenErrorVisibility, 1073741824);
							}
							break;
						}
						break;
					case 19:
						switch (propertyName[6])
						{
						case 'A':
							if (propertyName == "ClientActionMessage" && mcpSettingsViewModel != null)
							{
								mcpWindow_obj1_Bindings.Update_ViewModel_ClientActionMessage(mcpSettingsViewModel.ClientActionMessage, 1073741824);
							}
							break;
						case 'C':
							if (propertyName == "ClientConfigSnippet" && mcpSettingsViewModel != null)
							{
								mcpWindow_obj1_Bindings.Update_ViewModel_ClientConfigSnippet(mcpSettingsViewModel.ClientConfigSnippet, 1073741824);
							}
							break;
						case 'k':
							if (propertyName == "AutoTokenVisibility" && mcpSettingsViewModel != null)
							{
								mcpWindow_obj1_Bindings.Update_ViewModel_AutoTokenVisibility(mcpSettingsViewModel.AutoTokenVisibility, 1073741824);
							}
							break;
						}
						break;
					case 24:
						switch (propertyName[0])
						{
						case 'I':
							if (propertyName == "IsClientIntegrationReady" && mcpSettingsViewModel != null)
							{
								mcpWindow_obj1_Bindings.Update_ViewModel_IsClientIntegrationReady(mcpSettingsViewModel.IsClientIntegrationReady, 1073741824);
							}
							break;
						case 'A':
							if (propertyName == "AuthOffWarningVisibility" && mcpSettingsViewModel != null)
							{
								mcpWindow_obj1_Bindings.Update_ViewModel_AuthOffWarningVisibility(mcpSettingsViewModel.AuthOffWarningVisibility, 1073741824);
							}
							break;
						}
						break;
					case 18:
						switch (propertyName[0])
						{
						case 'C':
							if (propertyName == "ClientConfigStatus" && mcpSettingsViewModel != null)
							{
								mcpWindow_obj1_Bindings.Update_ViewModel_ClientConfigStatus(mcpSettingsViewModel.ClientConfigStatus, 1073741824);
							}
							break;
						case 'D':
							if (propertyName == "DshProfilesCaption" && mcpSettingsViewModel != null)
							{
								mcpWindow_obj1_Bindings.Update_ViewModel_DshProfilesCaption(mcpSettingsViewModel.DshProfilesCaption, 1073741824);
							}
							break;
						case 'S':
							if (propertyName == "SelectedAgentIndex" && mcpSettingsViewModel != null)
							{
								mcpWindow_obj1_Bindings.Update_ViewModel_SelectedAgentIndex(mcpSettingsViewModel.SelectedAgentIndex, 1073741824);
							}
							break;
						case 'I':
							if (propertyName == "IpEditorVisibility" && mcpSettingsViewModel != null)
							{
								mcpWindow_obj1_Bindings.Update_ViewModel_IpEditorVisibility(mcpSettingsViewModel.IpEditorVisibility, 1073741824);
							}
							break;
						}
						break;
					case 17:
						switch (propertyName[0])
						{
						case 'E':
							if (propertyName == "EndpointModeIndex" && mcpSettingsViewModel != null)
							{
								mcpWindow_obj1_Bindings.Update_ViewModel_EndpointModeIndex(mcpSettingsViewModel.EndpointModeIndex, 1073741824);
							}
							break;
						case 'I':
							if (propertyName == "IpErrorVisibility" && mcpSettingsViewModel != null)
							{
								mcpWindow_obj1_Bindings.Update_ViewModel_IpErrorVisibility(mcpSettingsViewModel.IpErrorVisibility, 1073741824);
							}
							break;
						}
						break;
					case 21:
						switch (propertyName[0])
						{
						case 'I':
							if (propertyName == "IpRulesHintVisibility" && mcpSettingsViewModel != null)
							{
								mcpWindow_obj1_Bindings.Update_ViewModel_IpRulesHintVisibility(mcpSettingsViewModel.IpRulesHintVisibility, 1073741824);
							}
							break;
						case 'C':
							if (propertyName == "CustomTokenVisibility" && mcpSettingsViewModel != null)
							{
								mcpWindow_obj1_Bindings.Update_ViewModel_CustomTokenVisibility(mcpSettingsViewModel.CustomTokenVisibility, 1073741824);
							}
							break;
						}
						break;
					case 10:
						switch (propertyName[0])
						{
						case 'T':
							if (propertyName == "TokenError" && mcpSettingsViewModel != null)
							{
								mcpWindow_obj1_Bindings.Update_ViewModel_TokenError(mcpSettingsViewModel.TokenError, 1073741824);
							}
							break;
						case 'S':
							if (propertyName == "StatusText" && mcpSettingsViewModel != null)
							{
								mcpWindow_obj1_Bindings.Update_ViewModel_StatusText(mcpSettingsViewModel.StatusText, 1073741824);
							}
							break;
						}
						break;
					case 8:
						if (propertyName == "HasError" && mcpSettingsViewModel != null)
						{
							mcpWindow_obj1_Bindings.Update_ViewModel_HasError(mcpSettingsViewModel.HasError, 1073741824);
						}
						break;
					case 31:
						if (propertyName == "ClientEndpointWarningVisibility" && mcpSettingsViewModel != null)
						{
							mcpWindow_obj1_Bindings.Update_ViewModel_ClientEndpointWarningVisibility(mcpSettingsViewModel.ClientEndpointWarningVisibility, 1073741824);
						}
						break;
					case 29:
						if (propertyName == "ClientActionSuccessVisibility" && mcpSettingsViewModel != null)
						{
							mcpWindow_obj1_Bindings.Update_ViewModel_ClientActionSuccessVisibility(mcpSettingsViewModel.ClientActionSuccessVisibility, 1073741824);
						}
						break;
					case 27:
						if (propertyName == "ClientActionErrorVisibility" && mcpSettingsViewModel != null)
						{
							mcpWindow_obj1_Bindings.Update_ViewModel_ClientActionErrorVisibility(mcpSettingsViewModel.ClientActionErrorVisibility, 1073741824);
						}
						break;
					case 23:
						if (propertyName == "ClientInstallButtonText" && mcpSettingsViewModel != null)
						{
							mcpWindow_obj1_Bindings.Update_ViewModel_ClientInstallButtonText(mcpSettingsViewModel.ClientInstallButtonText, 1073741824);
						}
						break;
					case 16:
						if (propertyName == "ClientConfigPath" && mcpSettingsViewModel != null)
						{
							mcpWindow_obj1_Bindings.Update_ViewModel_ClientConfigPath(mcpSettingsViewModel.ClientConfigPath, 1073741824);
						}
						break;
					case 22:
						if (propertyName == "AuthSettingsVisibility" && mcpSettingsViewModel != null)
						{
							mcpWindow_obj1_Bindings.Update_ViewModel_AuthSettingsVisibility(mcpSettingsViewModel.AuthSettingsVisibility, 1073741824);
						}
						break;
					case 7:
						if (propertyName == "IpError" && mcpSettingsViewModel != null)
						{
							mcpWindow_obj1_Bindings.Update_ViewModel_IpError(mcpSettingsViewModel.IpError, 1073741824);
						}
						break;
					case 15:
						if (propertyName == "IpFilterEnabled" && mcpSettingsViewModel != null)
						{
							mcpWindow_obj1_Bindings.Update_ViewModel_IpFilterEnabled(mcpSettingsViewModel.IpFilterEnabled, 1073741824);
						}
						break;
					case 4:
						if (propertyName == "Port" && mcpSettingsViewModel != null)
						{
							mcpWindow_obj1_Bindings.Update_ViewModel_Port(mcpSettingsViewModel.Port, 1073741824);
						}
						break;
					case 5:
					case 6:
					case 13:
					case 25:
					case 26:
					case 28:
					case 30:
						break;
					}
				}
			}

			public void UpdateChildListeners_ViewModel(McpSettingsViewModel obj)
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

			public void PropertyChanged_ViewModel_PluginTools(object sender, PropertyChangedEventArgs e)
			{
				if (TryGetBindingObject() != null)
				{
					string.IsNullOrEmpty(e.PropertyName);
				}
			}

			public void CollectionChanged_ViewModel_PluginTools(object sender, NotifyCollectionChangedEventArgs e)
			{
				TryGetBindingObject();
			}

			public void UpdateChildListeners_ViewModel_PluginTools(ObservableCollection<McpToolToggleItem> obj)
			{
				if (obj != cache_ViewModel_PluginTools)
				{
					if (cache_ViewModel_PluginTools != null)
					{
						((INotifyPropertyChanged)cache_ViewModel_PluginTools).PropertyChanged -= PropertyChanged_ViewModel_PluginTools;
						((INotifyCollectionChanged)cache_ViewModel_PluginTools).CollectionChanged -= CollectionChanged_ViewModel_PluginTools;
						cache_ViewModel_PluginTools = null;
					}
					if (obj != null)
					{
						cache_ViewModel_PluginTools = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel_PluginTools;
						((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ViewModel_PluginTools;
					}
				}
			}

			public void PropertyChanged_ViewModel_GameTools(object sender, PropertyChangedEventArgs e)
			{
				if (TryGetBindingObject() != null)
				{
					string.IsNullOrEmpty(e.PropertyName);
				}
			}

			public void CollectionChanged_ViewModel_GameTools(object sender, NotifyCollectionChangedEventArgs e)
			{
				TryGetBindingObject();
			}

			public void UpdateChildListeners_ViewModel_GameTools(ObservableCollection<McpToolToggleItem> obj)
			{
				if (obj != cache_ViewModel_GameTools)
				{
					if (cache_ViewModel_GameTools != null)
					{
						((INotifyPropertyChanged)cache_ViewModel_GameTools).PropertyChanged -= PropertyChanged_ViewModel_GameTools;
						((INotifyCollectionChanged)cache_ViewModel_GameTools).CollectionChanged -= CollectionChanged_ViewModel_GameTools;
						cache_ViewModel_GameTools = null;
					}
					if (obj != null)
					{
						cache_ViewModel_GameTools = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel_GameTools;
						((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ViewModel_GameTools;
					}
				}
			}

			public void PropertyChanged_ViewModel_InterfaceTools(object sender, PropertyChangedEventArgs e)
			{
				if (TryGetBindingObject() != null)
				{
					string.IsNullOrEmpty(e.PropertyName);
				}
			}

			public void CollectionChanged_ViewModel_InterfaceTools(object sender, NotifyCollectionChangedEventArgs e)
			{
				TryGetBindingObject();
			}

			public void UpdateChildListeners_ViewModel_InterfaceTools(ObservableCollection<McpToolToggleItem> obj)
			{
				if (obj != cache_ViewModel_InterfaceTools)
				{
					if (cache_ViewModel_InterfaceTools != null)
					{
						((INotifyPropertyChanged)cache_ViewModel_InterfaceTools).PropertyChanged -= PropertyChanged_ViewModel_InterfaceTools;
						((INotifyCollectionChanged)cache_ViewModel_InterfaceTools).CollectionChanged -= CollectionChanged_ViewModel_InterfaceTools;
						cache_ViewModel_InterfaceTools = null;
					}
					if (obj != null)
					{
						cache_ViewModel_InterfaceTools = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel_InterfaceTools;
						((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ViewModel_InterfaceTools;
					}
				}
			}

			public void PropertyChanged_ViewModel_PlayerTools(object sender, PropertyChangedEventArgs e)
			{
				if (TryGetBindingObject() != null)
				{
					string.IsNullOrEmpty(e.PropertyName);
				}
			}

			public void CollectionChanged_ViewModel_PlayerTools(object sender, NotifyCollectionChangedEventArgs e)
			{
				TryGetBindingObject();
			}

			public void UpdateChildListeners_ViewModel_PlayerTools(ObservableCollection<McpToolToggleItem> obj)
			{
				if (obj != cache_ViewModel_PlayerTools)
				{
					if (cache_ViewModel_PlayerTools != null)
					{
						((INotifyPropertyChanged)cache_ViewModel_PlayerTools).PropertyChanged -= PropertyChanged_ViewModel_PlayerTools;
						((INotifyCollectionChanged)cache_ViewModel_PlayerTools).CollectionChanged -= CollectionChanged_ViewModel_PlayerTools;
						cache_ViewModel_PlayerTools = null;
					}
					if (obj != null)
					{
						cache_ViewModel_PlayerTools = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel_PlayerTools;
						((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ViewModel_PlayerTools;
					}
				}
			}

			public void PropertyChanged_ViewModel_SystemTools(object sender, PropertyChangedEventArgs e)
			{
				if (TryGetBindingObject() != null)
				{
					string.IsNullOrEmpty(e.PropertyName);
				}
			}

			public void CollectionChanged_ViewModel_SystemTools(object sender, NotifyCollectionChangedEventArgs e)
			{
				TryGetBindingObject();
			}

			public void UpdateChildListeners_ViewModel_SystemTools(ObservableCollection<McpToolToggleItem> obj)
			{
				if (obj != cache_ViewModel_SystemTools)
				{
					if (cache_ViewModel_SystemTools != null)
					{
						((INotifyPropertyChanged)cache_ViewModel_SystemTools).PropertyChanged -= PropertyChanged_ViewModel_SystemTools;
						((INotifyCollectionChanged)cache_ViewModel_SystemTools).CollectionChanged -= CollectionChanged_ViewModel_SystemTools;
						cache_ViewModel_SystemTools = null;
					}
					if (obj != null)
					{
						cache_ViewModel_SystemTools = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel_SystemTools;
						((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ViewModel_SystemTools;
					}
				}
			}

			public void RegisterTwoWayListener_50(TextBox sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(TextBox.TextProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_50_Text();
				});
			}

			public void RegisterTwoWayListener_53(ComboBox sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(Selector.SelectedIndexProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_53_SelectedIndex();
				});
			}

			public void RegisterTwoWayListener_55(ComboBox sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(Selector.SelectedIndexProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_55_SelectedIndex();
				});
			}

			public void RegisterTwoWayListener_61(TextBox sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(TextBox.TextProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_61_Text();
				});
			}

			public void RegisterTwoWayListener_64(ComboBox sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(Selector.SelectedIndexProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_64_SelectedIndex();
				});
			}

			public void RegisterTwoWayListener_65(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_65_IsOn();
				});
			}

			public void RegisterTwoWayListener_69(TextBox sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(TextBox.TextProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_69_Text();
				});
			}

			public void RegisterTwoWayListener_74(ComboBox sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(Selector.SelectedIndexProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_74_SelectedIndex();
				});
			}

			public void RegisterTwoWayListener_75(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_75_IsOn();
				});
			}

			public void RegisterTwoWayListener_76(NumberBox sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(NumberBox.ValueProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_76_Value();
				});
			}

			public void RegisterTwoWayListener_80(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_80_IsOn();
				});
			}
		}

		private McpWindow dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private InfoBar obj4;

		private InfoBar obj5;

		private TextBlock obj7;

		private ItemsRepeater obj8;

		private ItemsRepeater obj9;

		private ItemsRepeater obj10;

		private ItemsRepeater obj11;

		private ItemsRepeater obj12;

		private TextBlock obj38;

		private StackPanel obj39;

		private TextBlock obj40;

		private TextBlock obj41;

		private TextBlock obj42;

		private Button obj43;

		private Button obj44;

		private TextBox obj46;

		private TextBlock obj47;

		private TextBlock obj48;

		private TextBlock obj49;

		private TextBox obj50;

		private ComboBox obj53;

		private ComboBox obj55;

		private TextBlock obj58;

		private StackPanel obj59;

		private StackPanel obj60;

		private TextBox obj61;

		private TextBlock obj62;

		private TextBlock obj63;

		private ComboBox obj64;

		private ToggleSwitch obj65;

		private Grid obj66;

		private StackPanel obj67;

		private TextBlock obj68;

		private TextBox obj69;

		private TextBox obj71;

		private ComboBox obj74;

		private ToggleSwitch obj75;

		private NumberBox obj76;

		private TextBlock obj78;

		private TextBlock obj79;

		private ToggleSwitch obj80;

		private McpWindow_obj1_BindingsTracking bindingsTracking;

		public McpWindow_obj1_Bindings()
		{
			bindingsTracking = new McpWindow_obj1_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 4:
				obj4 = target.As<InfoBar>();
				break;
			case 5:
				obj5 = target.As<InfoBar>();
				break;
			case 7:
				obj7 = target.As<TextBlock>();
				break;
			case 8:
				obj8 = target.As<ItemsRepeater>();
				break;
			case 9:
				obj9 = target.As<ItemsRepeater>();
				break;
			case 10:
				obj10 = target.As<ItemsRepeater>();
				break;
			case 11:
				obj11 = target.As<ItemsRepeater>();
				break;
			case 12:
				obj12 = target.As<ItemsRepeater>();
				break;
			case 38:
				obj38 = target.As<TextBlock>();
				break;
			case 39:
				obj39 = target.As<StackPanel>();
				break;
			case 40:
				obj40 = target.As<TextBlock>();
				break;
			case 41:
				obj41 = target.As<TextBlock>();
				break;
			case 42:
				obj42 = target.As<TextBlock>();
				break;
			case 43:
				obj43 = target.As<Button>();
				break;
			case 44:
				obj44 = target.As<Button>();
				break;
			case 46:
				obj46 = target.As<TextBox>();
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
				obj50 = target.As<TextBox>();
				bindingsTracking.RegisterTwoWayListener_50(obj50);
				break;
			case 53:
				obj53 = target.As<ComboBox>();
				bindingsTracking.RegisterTwoWayListener_53(obj53);
				break;
			case 55:
				obj55 = target.As<ComboBox>();
				bindingsTracking.RegisterTwoWayListener_55(obj55);
				break;
			case 58:
				obj58 = target.As<TextBlock>();
				break;
			case 59:
				obj59 = target.As<StackPanel>();
				break;
			case 60:
				obj60 = target.As<StackPanel>();
				break;
			case 61:
				obj61 = target.As<TextBox>();
				bindingsTracking.RegisterTwoWayListener_61(obj61);
				break;
			case 62:
				obj62 = target.As<TextBlock>();
				break;
			case 63:
				obj63 = target.As<TextBlock>();
				break;
			case 64:
				obj64 = target.As<ComboBox>();
				bindingsTracking.RegisterTwoWayListener_64(obj64);
				break;
			case 65:
				obj65 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_65(obj65);
				break;
			case 66:
				obj66 = target.As<Grid>();
				break;
			case 67:
				obj67 = target.As<StackPanel>();
				break;
			case 68:
				obj68 = target.As<TextBlock>();
				break;
			case 69:
				obj69 = target.As<TextBox>();
				bindingsTracking.RegisterTwoWayListener_69(obj69);
				break;
			case 71:
				obj71 = target.As<TextBox>();
				break;
			case 74:
				obj74 = target.As<ComboBox>();
				bindingsTracking.RegisterTwoWayListener_74(obj74);
				break;
			case 75:
				obj75 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_75(obj75);
				break;
			case 76:
				obj76 = target.As<NumberBox>();
				bindingsTracking.RegisterTwoWayListener_76(obj76);
				break;
			case 78:
				obj78 = target.As<TextBlock>();
				break;
			case 79:
				obj79 = target.As<TextBlock>();
				break;
			case 80:
				obj80 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_80(obj80);
				break;
			case 6:
			case 13:
			case 14:
			case 15:
			case 16:
			case 17:
			case 18:
			case 19:
			case 20:
			case 21:
			case 22:
			case 23:
			case 24:
			case 25:
			case 26:
			case 27:
			case 28:
			case 29:
			case 30:
			case 31:
			case 32:
			case 33:
			case 34:
			case 35:
			case 36:
			case 37:
			case 45:
			case 51:
			case 52:
			case 54:
			case 56:
			case 57:
			case 70:
			case 72:
			case 73:
			case 77:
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
				dataRoot = newDataRoot.As<McpWindow>();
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

		private void Update_(McpWindow obj, int phase)
		{
			if (obj != null)
			{
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel(obj.ViewModel, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_ClientPreviewLabel(obj.ClientPreviewLabel, phase);
					Update_ClientDshProfileLabel(obj.ClientDshProfileLabel, phase);
					Update_ClientEndpointLabel(obj.ClientEndpointLabel, phase);
					Update_ClientTargetLabel(obj.ClientTargetLabel, phase);
				}
			}
		}

		private void Update_ViewModel(McpSettingsViewModel obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel(obj);
			if (obj != null)
			{
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_IsEnabled(obj.IsEnabled, phase);
					Update_ViewModel_HasError(obj.HasError, phase);
					Update_ViewModel_ErrorMessage(obj.ErrorMessage, phase);
					Update_ViewModel_AuditSummary(obj.AuditSummary, phase);
					Update_ViewModel_PluginTools(obj.PluginTools, phase);
					Update_ViewModel_GameTools(obj.GameTools, phase);
					Update_ViewModel_InterfaceTools(obj.InterfaceTools, phase);
					Update_ViewModel_PlayerTools(obj.PlayerTools, phase);
					Update_ViewModel_SystemTools(obj.SystemTools, phase);
					Update_ViewModel_ClientEndpointWarningVisibility(obj.ClientEndpointWarningVisibility, phase);
					Update_ViewModel_DshProfileVisibility(obj.DshProfileVisibility, phase);
					Update_ViewModel_ClientNoteText(obj.ClientNoteText, phase);
					Update_ViewModel_ClientNoteVisibility(obj.ClientNoteVisibility, phase);
					Update_ViewModel_ClientActionMessage(obj.ClientActionMessage, phase);
					Update_ViewModel_ClientActionSuccessVisibility(obj.ClientActionSuccessVisibility, phase);
					Update_ViewModel_ClientActionErrorVisibility(obj.ClientActionErrorVisibility, phase);
					Update_ViewModel_IsClientIntegrationReady(obj.IsClientIntegrationReady, phase);
					Update_ViewModel_ClientInstallButtonText(obj.ClientInstallButtonText, phase);
					Update_ViewModel_ClientConfigSnippet(obj.ClientConfigSnippet, phase);
					Update_ViewModel_ClientConfigPath(obj.ClientConfigPath, phase);
					Update_ViewModel_ClientConfigStatus(obj.ClientConfigStatus, phase);
					Update_ViewModel_DshProfilesCaption(obj.DshProfilesCaption, phase);
					Update_ViewModel_DshProfileName(obj.DshProfileName, phase);
					Update_ViewModel_EndpointModeIndex(obj.EndpointModeIndex, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_ViewModel_AgentOptions(obj.AgentOptions, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_SelectedAgentIndex(obj.SelectedAgentIndex, phase);
					Update_ViewModel_AuthOffWarningVisibility(obj.AuthOffWarningVisibility, phase);
					Update_ViewModel_AuthSettingsVisibility(obj.AuthSettingsVisibility, phase);
					Update_ViewModel_IpEditorVisibility(obj.IpEditorVisibility, phase);
					Update_ViewModel_IpRulesText(obj.IpRulesText, phase);
					Update_ViewModel_IpRulesHintVisibility(obj.IpRulesHintVisibility, phase);
					Update_ViewModel_IpError(obj.IpError, phase);
					Update_ViewModel_IpErrorVisibility(obj.IpErrorVisibility, phase);
					Update_ViewModel_IpModeIndex(obj.IpModeIndex, phase);
					Update_ViewModel_IpFilterEnabled(obj.IpFilterEnabled, phase);
					Update_ViewModel_AutoTokenVisibility(obj.AutoTokenVisibility, phase);
					Update_ViewModel_CustomTokenVisibility(obj.CustomTokenVisibility, phase);
					Update_ViewModel_TokenError(obj.TokenError, phase);
					Update_ViewModel_TokenErrorVisibility(obj.TokenErrorVisibility, phase);
					Update_ViewModel_CustomToken(obj.CustomToken, phase);
					Update_ViewModel_AccessToken(obj.AccessToken, phase);
					Update_ViewModel_TokenModeIndex(obj.TokenModeIndex, phase);
					Update_ViewModel_RequireAuth(obj.RequireAuth, phase);
					Update_ViewModel_Port(obj.Port, phase);
					Update_ViewModel_StatusText(obj.StatusText, phase);
					Update_ViewModel_EndpointText(obj.EndpointText, phase);
				}
			}
		}

		private void Update_ViewModel_IsEnabled(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_InfoBar_IsOpen(obj4, obj);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj80, obj);
			}
		}

		private void Update_ViewModel_HasError(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_InfoBar_IsOpen(obj5, obj);
			}
		}

		private void Update_ViewModel_ErrorMessage(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_InfoBar_Message(obj5, obj, null);
			}
		}

		private void Update_ViewModel_AuditSummary(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj7, obj, null);
			}
		}

		private void Update_ViewModel_PluginTools(ObservableCollection<McpToolToggleItem> obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel_PluginTools(obj);
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsRepeater_ItemsSource(obj8, obj, null);
			}
		}

		private void Update_ViewModel_GameTools(ObservableCollection<McpToolToggleItem> obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel_GameTools(obj);
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsRepeater_ItemsSource(obj9, obj, null);
			}
		}

		private void Update_ViewModel_InterfaceTools(ObservableCollection<McpToolToggleItem> obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel_InterfaceTools(obj);
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsRepeater_ItemsSource(obj10, obj, null);
			}
		}

		private void Update_ViewModel_PlayerTools(ObservableCollection<McpToolToggleItem> obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel_PlayerTools(obj);
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsRepeater_ItemsSource(obj11, obj, null);
			}
		}

		private void Update_ViewModel_SystemTools(ObservableCollection<McpToolToggleItem> obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel_SystemTools(obj);
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsRepeater_ItemsSource(obj12, obj, null);
			}
		}

		private void Update_ViewModel_ClientEndpointWarningVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj38, obj);
			}
		}

		private void Update_ViewModel_DshProfileVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj39, obj);
			}
		}

		private void Update_ViewModel_ClientNoteText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj40, obj, null);
			}
		}

		private void Update_ViewModel_ClientNoteVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj40, obj);
			}
		}

		private void Update_ViewModel_ClientActionMessage(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj41, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj42, obj, null);
			}
		}

		private void Update_ViewModel_ClientActionSuccessVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj41, obj);
			}
		}

		private void Update_ViewModel_ClientActionErrorVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj42, obj);
			}
		}

		private void Update_ViewModel_IsClientIntegrationReady(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(obj43, obj);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(obj44, obj);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(obj50, obj);
			}
		}

		private void Update_ViewModel_ClientInstallButtonText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ContentControl_Content(obj44, obj, null);
			}
		}

		private void Update_ViewModel_ClientConfigSnippet(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBox_Text(obj46, obj, null);
			}
		}

		private void Update_ClientPreviewLabel(TextBlock obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Automation_AutomationProperties_LabeledBy(obj46, obj, null);
			}
		}

		private void Update_ViewModel_ClientConfigPath(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj47, obj, null);
			}
		}

		private void Update_ViewModel_ClientConfigStatus(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj48, obj, null);
			}
		}

		private void Update_ViewModel_DshProfilesCaption(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj49, obj, null);
			}
		}

		private void Update_ClientDshProfileLabel(TextBlock obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Automation_AutomationProperties_LabeledBy(obj50, obj, null);
			}
		}

		private void Update_ViewModel_DshProfileName(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBox_Text(obj50, obj, null);
			}
		}

		private void Update_ClientEndpointLabel(TextBlock obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Automation_AutomationProperties_LabeledBy(obj53, obj, null);
			}
		}

		private void Update_ViewModel_EndpointModeIndex(int obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_Selector_SelectedIndex(obj53, obj);
			}
		}

		private void Update_ClientTargetLabel(TextBlock obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Automation_AutomationProperties_LabeledBy(obj55, obj, null);
			}
		}

		private void Update_ViewModel_AgentOptions(IReadOnlyList<McpAgentDescriptor> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj55, obj, null);
			}
		}

		private void Update_ViewModel_SelectedAgentIndex(int obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_Selector_SelectedIndex(obj55, obj);
			}
		}

		private void Update_ViewModel_AuthOffWarningVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj58, obj);
			}
		}

		private void Update_ViewModel_AuthSettingsVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj59, obj);
			}
		}

		private void Update_ViewModel_IpEditorVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj60, obj);
			}
		}

		private void Update_ViewModel_IpRulesText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBox_Text(obj61, obj, null);
			}
		}

		private void Update_ViewModel_IpRulesHintVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj62, obj);
			}
		}

		private void Update_ViewModel_IpError(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj63, obj, null);
			}
		}

		private void Update_ViewModel_IpErrorVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj63, obj);
			}
		}

		private void Update_ViewModel_IpModeIndex(int obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_Selector_SelectedIndex(obj64, obj);
			}
		}

		private void Update_ViewModel_IpFilterEnabled(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj65, obj);
			}
		}

		private void Update_ViewModel_AutoTokenVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj66, obj);
			}
		}

		private void Update_ViewModel_CustomTokenVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj67, obj);
			}
		}

		private void Update_ViewModel_TokenError(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj68, obj, null);
			}
		}

		private void Update_ViewModel_TokenErrorVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj68, obj);
			}
		}

		private void Update_ViewModel_CustomToken(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBox_Text(obj69, obj, null);
			}
		}

		private void Update_ViewModel_AccessToken(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBox_Text(obj71, obj, null);
			}
		}

		private void Update_ViewModel_TokenModeIndex(int obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_Selector_SelectedIndex(obj74, obj);
			}
		}

		private void Update_ViewModel_RequireAuth(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj75, obj);
			}
		}

		private void Update_ViewModel_Port(double obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_NumberBox_Value(obj76, obj);
			}
		}

		private void Update_ViewModel_StatusText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj78, obj, null);
			}
		}

		private void Update_ViewModel_EndpointText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj79, obj, null);
			}
		}

		private void UpdateTwoWay_50_Text()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.DshProfileName = obj50.Text;
			}
		}

		private void UpdateTwoWay_53_SelectedIndex()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.EndpointModeIndex = obj53.SelectedIndex;
			}
		}

		private void UpdateTwoWay_55_SelectedIndex()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.SelectedAgentIndex = obj55.SelectedIndex;
			}
		}

		private void UpdateTwoWay_61_Text()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.IpRulesText = obj61.Text;
			}
		}

		private void UpdateTwoWay_64_SelectedIndex()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.IpModeIndex = obj64.SelectedIndex;
			}
		}

		private void UpdateTwoWay_65_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.IpFilterEnabled = obj65.IsOn;
			}
		}

		private void UpdateTwoWay_69_Text()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.CustomToken = obj69.Text;
			}
		}

		private void UpdateTwoWay_74_SelectedIndex()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.TokenModeIndex = obj74.SelectedIndex;
			}
		}

		private void UpdateTwoWay_75_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.RequireAuth = obj75.IsOn;
			}
		}

		private void UpdateTwoWay_76_Value()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.Port = obj76.Value;
			}
		}

		private void UpdateTwoWay_80_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.IsEnabled = obj80.IsOn;
			}
		}
	}

	private static McpWindow? _current;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid RootGrid;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid AppTitleBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock ClientPreviewLabel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock ClientDshProfileLabel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock ClientEndpointLabel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock ClientTargetLabel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private IMcpWindow_Bindings Bindings;

	public McpSettingsViewModel ViewModel { get; }

	public static void ShowOrActivate()
	{
		if (_current != null)
		{
			_current.Activate();
			return;
		}
		McpWindow mcpWindow = new McpWindow();
		mcpWindow.Closed += delegate
		{
			_current = null;
		};
		_current = mcpWindow;
		mcpWindow.Activate();
	}

	public McpWindow()
	{
		ViewModel = new McpSettingsViewModel(App.GetService<McpHostService>(), App.GetService<McpAgentConfigService>(), DispatcherQueue.GetForCurrentThread());
		InitializeComponent();
		base.Title = "Mcp_WindowTitle".GetLocalized();
		base.ExtendsContentIntoTitleBar = true;
		SetTitleBar(AppTitleBar);
		base.Closed += OnClosed;
		ConfigureWindow();
		ApplyThemeAndChrome();
		try
		{
			base.SystemBackdrop = new MicaBackdrop();
		}
		catch
		{
			try
			{
				base.SystemBackdrop = new DesktopAcrylicBackdrop();
			}
			catch
			{
				bool flag = IsDarkTheme();
				RootGrid.Background = new SolidColorBrush(flag ? Color.FromArgb(byte.MaxValue, 32, 32, 32) : Color.FromArgb(byte.MaxValue, 243, 243, 243));
			}
		}
		ViewModel.InitializeAsync();
	}

	private void ConfigureWindow()
	{
		try
		{
			AppWindow appWindow = base.AppWindow;
			if (!(appWindow == null))
			{
				string text = Path.Combine(AppContext.BaseDirectory, "Assets", "WindowIcon.ico");
				if (File.Exists(text))
				{
					appWindow.SetIcon(text);
				}
				double scaleFactor = WindowManagerHelper.GetScaleFactor(this);
				int num = (int)Math.Round(620.0 * scaleFactor);
				int num2 = (int)Math.Round(520.0 * scaleFactor);
				int num3 = (int)Math.Round(820.0 * scaleFactor);
				int num4 = (int)Math.Round(860.0 * scaleFactor);
				DisplayArea fromWindowId = DisplayArea.GetFromWindowId(appWindow.Id, DisplayAreaFallback.Primary);
				if (fromWindowId != null)
				{
					num3 = Math.Min(num3, Math.Max(num, fromWindowId.WorkArea.Width - 24));
					num4 = Math.Min(num4, Math.Max(num2, fromWindowId.WorkArea.Height - 24));
				}
				SizeInt32 size = new SizeInt32(num3, num4);
				appWindow.Resize(size);
				WindowManagerHelper.CenterWindowOnScreen(appWindow, size.Width, size.Height);
				if (appWindow.Presenter is OverlappedPresenter overlappedPresenter)
				{
					overlappedPresenter.PreferredMinimumWidth = num;
					overlappedPresenter.PreferredMinimumHeight = num2;
				}
			}
		}
		catch
		{
		}
	}

	private void ApplyThemeAndChrome()
	{
		try
		{
			ElementTheme theme = App.GetService<IThemeSelectorService>().Theme;
			RootGrid.RequestedTheme = theme;
			bool flag = IsDarkTheme();
			AppWindowTitleBar appWindowTitleBar = base.AppWindow?.TitleBar;
			if (!(appWindowTitleBar == null))
			{
				appWindowTitleBar.BackgroundColor = Colors.Transparent;
				appWindowTitleBar.ButtonBackgroundColor = Colors.Transparent;
				appWindowTitleBar.ButtonInactiveBackgroundColor = Colors.Transparent;
				appWindowTitleBar.ButtonForegroundColor = (flag ? Colors.White : Colors.Black);
				appWindowTitleBar.ButtonInactiveForegroundColor = (flag ? Colors.White : Colors.Black);
				appWindowTitleBar.ButtonHoverForegroundColor = (flag ? Colors.White : Colors.Black);
				appWindowTitleBar.ButtonHoverBackgroundColor = (flag ? Color.FromArgb(51, byte.MaxValue, byte.MaxValue, byte.MaxValue) : Color.FromArgb(51, 0, 0, 0));
				appWindowTitleBar.ButtonPressedBackgroundColor = (flag ? Color.FromArgb(102, byte.MaxValue, byte.MaxValue, byte.MaxValue) : Color.FromArgb(102, 0, 0, 0));
			}
		}
		catch
		{
		}
	}

	private bool IsDarkTheme()
	{
		return RootGrid.RequestedTheme switch
		{
			ElementTheme.Default => Application.Current.RequestedTheme == ApplicationTheme.Dark, 
			ElementTheme.Dark => true, 
			_ => false, 
		};
	}

	private void OnCopyEndpointClick(object sender, RoutedEventArgs e)
	{
		CopyToClipboard(ViewModel.EndpointText);
	}

	private void OnCopyTokenClick(object sender, RoutedEventArgs e)
	{
		CopyToClipboard(ViewModel.AccessToken, excludeFromHistory: true);
	}

	private async void OnRegenerateTokenClick(object sender, RoutedEventArgs e)
	{
		await ViewModel.RegenerateTokenAsync();
	}

	private async void OnSaveCustomTokenClick(object sender, RoutedEventArgs e)
	{
		await ViewModel.SaveCustomTokenAsync();
	}

	private void OnIpRulesLostFocus(object sender, RoutedEventArgs e)
	{
		ViewModel.ApplyIpRulesAsync();
	}

	private void OnOpenAuditWindowClick(object sender, RoutedEventArgs e)
	{
		McpAuditWindow.ShowOrActivate();
	}

	private void OnCopyClientConfigClick(object sender, RoutedEventArgs e)
	{
		if (CopyToClipboard(ViewModel.ClientConfigSnippet, excludeFromHistory: true))
		{
			ViewModel.NotifyClientConfigCopied();
		}
		else
		{
			ViewModel.NotifyClientConfigCopyFailed();
		}
	}

	private void OnInstallClientConfigClick(object sender, RoutedEventArgs e)
	{
		ViewModel.InstallClientConfig();
	}

	private void OnPreviewCopyingToClipboard(TextBox sender, TextControlCopyingToClipboardEventArgs args)
	{
		string text = (string.IsNullOrEmpty(sender.SelectedText) ? sender.Text : sender.SelectedText);
		args.Handled = true;
		if (!CopyToClipboard(text, excludeFromHistory: true))
		{
			ViewModel.NotifyClientConfigCopyFailed();
		}
	}

	private bool CopyToClipboard(string? text, bool excludeFromHistory = false)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			return false;
		}
		try
		{
			DataPackage dataPackage = new DataPackage();
			dataPackage.SetText(text);
			if (excludeFromHistory)
			{
				Clipboard.SetContentWithOptions(dataPackage, new ClipboardContentOptions
				{
					IsAllowedInHistory = false,
					IsRoamable = false
				});
			}
			else
			{
				Clipboard.SetContent(dataPackage);
			}
			return true;
		}
		catch
		{
			return false;
		}
	}

	private void OnClosed(object sender, WindowEventArgs args)
	{
		ViewModel.Detach();
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Windows/McpWindow.xaml");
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
		case 3:
			AppTitleBar = target.As<Grid>();
			break;
		case 6:
			target.As<Button>().Click += OnOpenAuditWindowClick;
			break;
		case 43:
			target.As<Button>().Click += OnCopyClientConfigClick;
			break;
		case 44:
			target.As<Button>().Click += OnInstallClientConfigClick;
			break;
		case 45:
			ClientPreviewLabel = target.As<TextBlock>();
			break;
		case 46:
			target.As<TextBox>().CopyingToClipboard += OnPreviewCopyingToClipboard;
			break;
		case 51:
			ClientDshProfileLabel = target.As<TextBlock>();
			break;
		case 52:
			ClientEndpointLabel = target.As<TextBlock>();
			break;
		case 54:
			ClientTargetLabel = target.As<TextBlock>();
			break;
		case 61:
			target.As<TextBox>().LostFocus += OnIpRulesLostFocus;
			break;
		case 70:
			target.As<Button>().Click += OnSaveCustomTokenClick;
			break;
		case 72:
			target.As<Button>().Click += OnCopyTokenClick;
			break;
		case 73:
			target.As<Button>().Click += OnRegenerateTokenClick;
			break;
		case 77:
			target.As<Button>().Click += OnCopyEndpointClick;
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
			McpWindow_obj1_Bindings mcpWindow_obj1_Bindings = new McpWindow_obj1_Bindings();
			result = mcpWindow_obj1_Bindings;
			mcpWindow_obj1_Bindings.SetDataRoot(this);
			Bindings = mcpWindow_obj1_Bindings;
			obj.Activated += mcpWindow_obj1_Bindings.Activated;
			break;
		}
		case 14:
		{
			Grid grid5 = (Grid)target;
			McpWindow_obj14_Bindings mcpWindow_obj14_Bindings = new McpWindow_obj14_Bindings();
			result = mcpWindow_obj14_Bindings;
			mcpWindow_obj14_Bindings.SetDataRoot(grid5.DataContext);
			grid5.DataContextChanged += mcpWindow_obj14_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(grid5, mcpWindow_obj14_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(grid5, mcpWindow_obj14_Bindings);
			break;
		}
		case 19:
		{
			Grid grid4 = (Grid)target;
			McpWindow_obj19_Bindings mcpWindow_obj19_Bindings = new McpWindow_obj19_Bindings();
			result = mcpWindow_obj19_Bindings;
			mcpWindow_obj19_Bindings.SetDataRoot(grid4.DataContext);
			grid4.DataContextChanged += mcpWindow_obj19_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(grid4, mcpWindow_obj19_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(grid4, mcpWindow_obj19_Bindings);
			break;
		}
		case 24:
		{
			Grid grid3 = (Grid)target;
			McpWindow_obj24_Bindings mcpWindow_obj24_Bindings = new McpWindow_obj24_Bindings();
			result = mcpWindow_obj24_Bindings;
			mcpWindow_obj24_Bindings.SetDataRoot(grid3.DataContext);
			grid3.DataContextChanged += mcpWindow_obj24_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(grid3, mcpWindow_obj24_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(grid3, mcpWindow_obj24_Bindings);
			break;
		}
		case 29:
		{
			Grid grid2 = (Grid)target;
			McpWindow_obj29_Bindings mcpWindow_obj29_Bindings = new McpWindow_obj29_Bindings();
			result = mcpWindow_obj29_Bindings;
			mcpWindow_obj29_Bindings.SetDataRoot(grid2.DataContext);
			grid2.DataContextChanged += mcpWindow_obj29_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(grid2, mcpWindow_obj29_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(grid2, mcpWindow_obj29_Bindings);
			break;
		}
		case 34:
		{
			Grid grid = (Grid)target;
			McpWindow_obj34_Bindings mcpWindow_obj34_Bindings = new McpWindow_obj34_Bindings();
			result = mcpWindow_obj34_Bindings;
			mcpWindow_obj34_Bindings.SetDataRoot(grid.DataContext);
			grid.DataContextChanged += mcpWindow_obj34_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(grid, mcpWindow_obj34_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(grid, mcpWindow_obj34_Bindings);
			break;
		}
		case 57:
		{
			TextBlock textBlock = (TextBlock)target;
			McpWindow_obj57_Bindings mcpWindow_obj57_Bindings = new McpWindow_obj57_Bindings();
			result = mcpWindow_obj57_Bindings;
			mcpWindow_obj57_Bindings.SetDataRoot(textBlock.DataContext);
			textBlock.DataContextChanged += mcpWindow_obj57_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(textBlock, mcpWindow_obj57_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(textBlock, mcpWindow_obj57_Bindings);
			break;
		}
		}
		return result;
	}
}
