using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net.Http;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Messaging;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using FufuLauncher.Messages;
using FufuLauncher.Models;
using FufuLauncher.Services;
using FufuLauncher.ViewModels;
using FufuLauncher.Views.Controls;
using Microsoft.UI;
using Microsoft.UI.Composition;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Hosting;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Media.Imaging;
using Microsoft.UI.Xaml.Navigation;
using Microsoft.UI.Xaml.Shapes;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using WinRT.Interop;
using Windows.Foundation;
using Windows.Graphics;
using Windows.System;
using Windows.UI.ViewManagement;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
[WinRTExposedType(typeof(FufuLauncher_Views_PluginPageWinRTTypeDetails))]
public sealed class PluginSettingsPage : Page, IComponentConnector
{
	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private interface IPluginSettingsPage_Bindings
	{
		void Initialize();

		void Update();

		void StopTracking();

		void DisconnectUnloadedObject(int connectionId);
	}

	private interface IPluginSettingsPage_BindingsScopeConnector
	{
		WeakReference Parent { get; set; }

		bool ContainsElement(int connectionId);

		void RegisterForElementConnection(int connectionId, IComponentConnector connector);
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	private static class XamlBindingSetters
	{
		public static void Set_Microsoft_UI_Xaml_UIElement_Visibility(UIElement obj, Visibility value)
		{
			obj.Visibility = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_InfoBar_IsOpen(InfoBar obj, bool value)
		{
			obj.IsOpen = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_InfoBar_Message(InfoBar obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.Message = value ?? string.Empty;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(Control obj, bool value)
		{
			obj.IsEnabled = value;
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

		public static void Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(ToggleSwitch obj, bool value)
		{
			obj.IsOn = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(ToggleButton obj, bool? value, string targetNullValue)
		{
			if (!value.HasValue && targetNullValue != null)
			{
				value = (bool)XamlBindingHelper.ConvertValue(typeof(bool), targetNullValue);
			}
			obj.IsChecked = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_Primitives_Selector_SelectedIndex(Selector obj, int value)
		{
			obj.SelectedIndex = value;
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

		public static void Set_Microsoft_UI_Xaml_UIElement_Opacity(UIElement obj, double value)
		{
			obj.Opacity = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_ToolTipService_ToolTip(DependencyObject obj, object value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = XamlBindingHelper.ConvertValue(typeof(object), targetNullValue);
			}
			ToolTipService.SetToolTip(obj, value);
		}

		public static void Set_Microsoft_UI_Xaml_Controls_FontIcon_Glyph(FontIcon obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.Glyph = value ?? string.Empty;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_NumberBox_Value(NumberBox obj, double value)
		{
			obj.Value = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_Primitives_Selector_SelectedValue(Selector obj, object value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = XamlBindingHelper.ConvertValue(typeof(object), targetNullValue);
			}
			obj.SelectedValue = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_ContentControl_Content(ContentControl obj, object value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = XamlBindingHelper.ConvertValue(typeof(object), targetNullValue);
			}
			obj.Content = value;
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class PluginSettingsPage_obj10_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IPluginSettingsPage_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class PluginSettingsPage_obj10_BindingsTracking
		{
			private WeakReference<PluginSettingsPage_obj10_Bindings> weakRefToBindingObj;

			public PluginSettingsPage_obj10_BindingsTracking(PluginSettingsPage_obj10_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<PluginSettingsPage_obj10_Bindings>(obj);
			}

			public PluginSettingsPage_obj10_Bindings TryGetBindingObject()
			{
				PluginSettingsPage_obj10_Bindings target = null;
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
				PluginSettingsPage_obj10_Bindings pluginSettingsPage_obj10_Bindings = TryGetBindingObject();
				if (pluginSettingsPage_obj10_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				PluginSettingItem pluginSettingItem = sender as PluginSettingItem;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (pluginSettingItem != null)
					{
						pluginSettingsPage_obj10_Bindings.Update_StringValue(pluginSettingItem.StringValue, 1073741824);
						pluginSettingsPage_obj10_Bindings.Update_DisplayName(pluginSettingItem.DisplayName, 1073741824);
						pluginSettingsPage_obj10_Bindings.Update_HelpVisibility(pluginSettingItem.HelpVisibility, 1073741824);
						pluginSettingsPage_obj10_Bindings.Update_PinOpacity(pluginSettingItem.PinOpacity, 1073741824);
						pluginSettingsPage_obj10_Bindings.Update_PinTooltip(pluginSettingItem.PinTooltip, 1073741824);
						pluginSettingsPage_obj10_Bindings.Update_SelectionMarkVisibility(pluginSettingItem.SelectionMarkVisibility, 1073741824);
						pluginSettingsPage_obj10_Bindings.Update_PinGlyph(pluginSettingItem.PinGlyph, 1073741824);
						pluginSettingsPage_obj10_Bindings.Update_GifErrorVisibility(pluginSettingItem.GifErrorVisibility, 1073741824);
						pluginSettingsPage_obj10_Bindings.Update_GifImageVisibility(pluginSettingItem.GifImageVisibility, 1073741824);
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
							if (propertyName == "StringValue" && pluginSettingItem != null)
							{
								pluginSettingsPage_obj10_Bindings.Update_StringValue(pluginSettingItem.StringValue, 1073741824);
							}
							break;
						case 'D':
							if (propertyName == "DisplayName" && pluginSettingItem != null)
							{
								pluginSettingsPage_obj10_Bindings.Update_DisplayName(pluginSettingItem.DisplayName, 1073741824);
							}
							break;
						}
						break;
					case 10:
						switch (propertyName[3])
						{
						case 'O':
							if (propertyName == "PinOpacity" && pluginSettingItem != null)
							{
								pluginSettingsPage_obj10_Bindings.Update_PinOpacity(pluginSettingItem.PinOpacity, 1073741824);
							}
							break;
						case 'T':
							if (propertyName == "PinTooltip" && pluginSettingItem != null)
							{
								pluginSettingsPage_obj10_Bindings.Update_PinTooltip(pluginSettingItem.PinTooltip, 1073741824);
							}
							break;
						}
						break;
					case 18:
						switch (propertyName[3])
						{
						case 'E':
							if (propertyName == "GifErrorVisibility" && pluginSettingItem != null)
							{
								pluginSettingsPage_obj10_Bindings.Update_GifErrorVisibility(pluginSettingItem.GifErrorVisibility, 1073741824);
							}
							break;
						case 'I':
							if (propertyName == "GifImageVisibility" && pluginSettingItem != null)
							{
								pluginSettingsPage_obj10_Bindings.Update_GifImageVisibility(pluginSettingItem.GifImageVisibility, 1073741824);
							}
							break;
						}
						break;
					case 14:
						if (propertyName == "HelpVisibility" && pluginSettingItem != null)
						{
							pluginSettingsPage_obj10_Bindings.Update_HelpVisibility(pluginSettingItem.HelpVisibility, 1073741824);
						}
						break;
					case 23:
						if (propertyName == "SelectionMarkVisibility" && pluginSettingItem != null)
						{
							pluginSettingsPage_obj10_Bindings.Update_SelectionMarkVisibility(pluginSettingItem.SelectionMarkVisibility, 1073741824);
						}
						break;
					case 8:
						if (propertyName == "PinGlyph" && pluginSettingItem != null)
						{
							pluginSettingsPage_obj10_Bindings.Update_PinGlyph(pluginSettingItem.PinGlyph, 1073741824);
						}
						break;
					}
				}
			}

			public void UpdateChildListeners_(PluginSettingItem obj)
			{
				PluginSettingsPage_obj10_Bindings pluginSettingsPage_obj10_Bindings = TryGetBindingObject();
				if (pluginSettingsPage_obj10_Bindings != null)
				{
					if (pluginSettingsPage_obj10_Bindings.dataRoot != null)
					{
						((INotifyPropertyChanged)pluginSettingsPage_obj10_Bindings.dataRoot).PropertyChanged -= PropertyChanged_;
					}
					if (obj != null)
					{
						pluginSettingsPage_obj10_Bindings.dataRoot = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_;
					}
				}
			}

			public void RegisterTwoWayListener_11(TextBox sourceObject)
			{
				sourceObject.LostFocus += delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_11_Text();
				};
			}
		}

		private PluginSettingItem dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj10;

		private TextBox obj11;

		private TextBlock obj12;

		private Button obj13;

		private Button obj14;

		private FontIcon obj15;

		private FontIcon obj16;

		private Grid obj18;

		private TextBlock obj20;

		private Image obj21;

		private PluginSettingsPage_obj10_BindingsTracking bindingsTracking;

		public PluginSettingsPage_obj10_Bindings()
		{
			bindingsTracking = new PluginSettingsPage_obj10_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 10:
				obj10 = new WeakReference(target.As<StackPanel>());
				break;
			case 11:
				obj11 = target.As<TextBox>();
				bindingsTracking.RegisterTwoWayListener_11(obj11);
				break;
			case 12:
				obj12 = target.As<TextBlock>();
				break;
			case 13:
				obj13 = target.As<Button>();
				break;
			case 14:
				obj14 = target.As<Button>();
				break;
			case 15:
				obj15 = target.As<FontIcon>();
				break;
			case 16:
				obj16 = target.As<FontIcon>();
				break;
			case 18:
				obj18 = target.As<Grid>();
				break;
			case 20:
				obj20 = target.As<TextBlock>();
				break;
			case 21:
				obj21 = target.As<Image>();
				break;
			case 17:
			case 19:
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
					StackPanel stackPanel = obj10.Target as StackPanel;
					if (stackPanel != null)
					{
						stackPanel.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<PluginSettingItem>(), 1 << phase);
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
				dataRoot = newDataRoot.As<PluginSettingItem>();
				return true;
			}
			return false;
		}

		private void Update_(PluginSettingItem obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_(obj);
			if (obj != null && (phase & -1073741823) != 0)
			{
				Update_StringValue(obj.StringValue, phase);
				Update_DisplayName(obj.DisplayName, phase);
				Update_HelpVisibility(obj.HelpVisibility, phase);
				Update_PinOpacity(obj.PinOpacity, phase);
				Update_PinTooltip(obj.PinTooltip, phase);
				Update_SelectionMarkVisibility(obj.SelectionMarkVisibility, phase);
				Update_PinGlyph(obj.PinGlyph, phase);
				Update_GifErrorVisibility(obj.GifErrorVisibility, phase);
				Update_GifImageVisibility(obj.GifImageVisibility, phase);
			}
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_FrameworkElement_Tag(obj14, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_FrameworkElement_Tag(obj18, obj, null);
			}
		}

		private void Update_StringValue(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBox_Text(obj11, obj, null);
			}
		}

		private void Update_DisplayName(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj12, obj, null);
			}
		}

		private void Update_HelpVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj13, obj);
			}
		}

		private void Update_PinOpacity(double obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Opacity(obj14, obj);
			}
		}

		private void Update_PinTooltip(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToolTipService_ToolTip(obj14, obj, null);
			}
		}

		private void Update_SelectionMarkVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj15, obj);
			}
		}

		private void Update_PinGlyph(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_FontIcon_Glyph(obj16, obj, null);
			}
		}

		private void Update_GifErrorVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj20, obj);
			}
		}

		private void Update_GifImageVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj21, obj);
			}
		}

		private void UpdateTwoWay_11_Text()
		{
			if (initialized && dataRoot != null)
			{
				dataRoot.StringValue = obj11.Text;
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class PluginSettingsPage_obj24_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IPluginSettingsPage_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class PluginSettingsPage_obj24_BindingsTracking
		{
			private WeakReference<PluginSettingsPage_obj24_Bindings> weakRefToBindingObj;

			public PluginSettingsPage_obj24_BindingsTracking(PluginSettingsPage_obj24_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<PluginSettingsPage_obj24_Bindings>(obj);
			}

			public PluginSettingsPage_obj24_Bindings TryGetBindingObject()
			{
				PluginSettingsPage_obj24_Bindings target = null;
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
				PluginSettingsPage_obj24_Bindings pluginSettingsPage_obj24_Bindings = TryGetBindingObject();
				if (pluginSettingsPage_obj24_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				PluginSettingItem pluginSettingItem = sender as PluginSettingItem;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (pluginSettingItem != null)
					{
						pluginSettingsPage_obj24_Bindings.Update_FloatValue(pluginSettingItem.FloatValue, 1073741824);
						pluginSettingsPage_obj24_Bindings.Update_DisplayName(pluginSettingItem.DisplayName, 1073741824);
						pluginSettingsPage_obj24_Bindings.Update_HelpVisibility(pluginSettingItem.HelpVisibility, 1073741824);
						pluginSettingsPage_obj24_Bindings.Update_PinOpacity(pluginSettingItem.PinOpacity, 1073741824);
						pluginSettingsPage_obj24_Bindings.Update_PinTooltip(pluginSettingItem.PinTooltip, 1073741824);
						pluginSettingsPage_obj24_Bindings.Update_SelectionMarkVisibility(pluginSettingItem.SelectionMarkVisibility, 1073741824);
						pluginSettingsPage_obj24_Bindings.Update_PinGlyph(pluginSettingItem.PinGlyph, 1073741824);
						pluginSettingsPage_obj24_Bindings.Update_GifErrorVisibility(pluginSettingItem.GifErrorVisibility, 1073741824);
						pluginSettingsPage_obj24_Bindings.Update_GifImageVisibility(pluginSettingItem.GifImageVisibility, 1073741824);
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
					case 10:
						switch (propertyName[3])
						{
						case 'a':
							if (propertyName == "FloatValue" && pluginSettingItem != null)
							{
								pluginSettingsPage_obj24_Bindings.Update_FloatValue(pluginSettingItem.FloatValue, 1073741824);
							}
							break;
						case 'O':
							if (propertyName == "PinOpacity" && pluginSettingItem != null)
							{
								pluginSettingsPage_obj24_Bindings.Update_PinOpacity(pluginSettingItem.PinOpacity, 1073741824);
							}
							break;
						case 'T':
							if (propertyName == "PinTooltip" && pluginSettingItem != null)
							{
								pluginSettingsPage_obj24_Bindings.Update_PinTooltip(pluginSettingItem.PinTooltip, 1073741824);
							}
							break;
						}
						break;
					case 18:
						switch (propertyName[3])
						{
						case 'E':
							if (propertyName == "GifErrorVisibility" && pluginSettingItem != null)
							{
								pluginSettingsPage_obj24_Bindings.Update_GifErrorVisibility(pluginSettingItem.GifErrorVisibility, 1073741824);
							}
							break;
						case 'I':
							if (propertyName == "GifImageVisibility" && pluginSettingItem != null)
							{
								pluginSettingsPage_obj24_Bindings.Update_GifImageVisibility(pluginSettingItem.GifImageVisibility, 1073741824);
							}
							break;
						}
						break;
					case 11:
						if (propertyName == "DisplayName" && pluginSettingItem != null)
						{
							pluginSettingsPage_obj24_Bindings.Update_DisplayName(pluginSettingItem.DisplayName, 1073741824);
						}
						break;
					case 14:
						if (propertyName == "HelpVisibility" && pluginSettingItem != null)
						{
							pluginSettingsPage_obj24_Bindings.Update_HelpVisibility(pluginSettingItem.HelpVisibility, 1073741824);
						}
						break;
					case 23:
						if (propertyName == "SelectionMarkVisibility" && pluginSettingItem != null)
						{
							pluginSettingsPage_obj24_Bindings.Update_SelectionMarkVisibility(pluginSettingItem.SelectionMarkVisibility, 1073741824);
						}
						break;
					case 8:
						if (propertyName == "PinGlyph" && pluginSettingItem != null)
						{
							pluginSettingsPage_obj24_Bindings.Update_PinGlyph(pluginSettingItem.PinGlyph, 1073741824);
						}
						break;
					}
				}
			}

			public void UpdateChildListeners_(PluginSettingItem obj)
			{
				PluginSettingsPage_obj24_Bindings pluginSettingsPage_obj24_Bindings = TryGetBindingObject();
				if (pluginSettingsPage_obj24_Bindings != null)
				{
					if (pluginSettingsPage_obj24_Bindings.dataRoot != null)
					{
						((INotifyPropertyChanged)pluginSettingsPage_obj24_Bindings.dataRoot).PropertyChanged -= PropertyChanged_;
					}
					if (obj != null)
					{
						pluginSettingsPage_obj24_Bindings.dataRoot = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_;
					}
				}
			}

			public void RegisterTwoWayListener_25(NumberBox sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(NumberBox.ValueProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_25_Value();
				});
			}
		}

		private PluginSettingItem dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj24;

		private NumberBox obj25;

		private TextBlock obj26;

		private Button obj27;

		private Button obj28;

		private FontIcon obj29;

		private FontIcon obj30;

		private Grid obj32;

		private TextBlock obj34;

		private Image obj35;

		private PluginSettingsPage_obj24_BindingsTracking bindingsTracking;

		public PluginSettingsPage_obj24_Bindings()
		{
			bindingsTracking = new PluginSettingsPage_obj24_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 24:
				obj24 = new WeakReference(target.As<StackPanel>());
				break;
			case 25:
				obj25 = target.As<NumberBox>();
				bindingsTracking.RegisterTwoWayListener_25(obj25);
				break;
			case 26:
				obj26 = target.As<TextBlock>();
				break;
			case 27:
				obj27 = target.As<Button>();
				break;
			case 28:
				obj28 = target.As<Button>();
				break;
			case 29:
				obj29 = target.As<FontIcon>();
				break;
			case 30:
				obj30 = target.As<FontIcon>();
				break;
			case 32:
				obj32 = target.As<Grid>();
				break;
			case 34:
				obj34 = target.As<TextBlock>();
				break;
			case 35:
				obj35 = target.As<Image>();
				break;
			case 31:
			case 33:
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
					StackPanel stackPanel = obj24.Target as StackPanel;
					if (stackPanel != null)
					{
						stackPanel.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<PluginSettingItem>(), 1 << phase);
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
				dataRoot = newDataRoot.As<PluginSettingItem>();
				return true;
			}
			return false;
		}

		private void Update_(PluginSettingItem obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_(obj);
			if (obj != null && (phase & -1073741823) != 0)
			{
				Update_FloatValue(obj.FloatValue, phase);
				Update_DisplayName(obj.DisplayName, phase);
				Update_HelpVisibility(obj.HelpVisibility, phase);
				Update_PinOpacity(obj.PinOpacity, phase);
				Update_PinTooltip(obj.PinTooltip, phase);
				Update_SelectionMarkVisibility(obj.SelectionMarkVisibility, phase);
				Update_PinGlyph(obj.PinGlyph, phase);
				Update_GifErrorVisibility(obj.GifErrorVisibility, phase);
				Update_GifImageVisibility(obj.GifImageVisibility, phase);
			}
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_FrameworkElement_Tag(obj28, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_FrameworkElement_Tag(obj32, obj, null);
			}
		}

		private void Update_FloatValue(double obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_NumberBox_Value(obj25, obj);
			}
		}

		private void Update_DisplayName(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj26, obj, null);
			}
		}

		private void Update_HelpVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj27, obj);
			}
		}

		private void Update_PinOpacity(double obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Opacity(obj28, obj);
			}
		}

		private void Update_PinTooltip(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToolTipService_ToolTip(obj28, obj, null);
			}
		}

		private void Update_SelectionMarkVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj29, obj);
			}
		}

		private void Update_PinGlyph(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_FontIcon_Glyph(obj30, obj, null);
			}
		}

		private void Update_GifErrorVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj34, obj);
			}
		}

		private void Update_GifImageVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj35, obj);
			}
		}

		private void UpdateTwoWay_25_Value()
		{
			if (initialized && dataRoot != null)
			{
				dataRoot.FloatValue = obj25.Value;
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class PluginSettingsPage_obj38_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IPluginSettingsPage_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class PluginSettingsPage_obj38_BindingsTracking
		{
			private WeakReference<PluginSettingsPage_obj38_Bindings> weakRefToBindingObj;

			public PluginSettingsPage_obj38_BindingsTracking(PluginSettingsPage_obj38_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<PluginSettingsPage_obj38_Bindings>(obj);
			}

			public PluginSettingsPage_obj38_Bindings TryGetBindingObject()
			{
				PluginSettingsPage_obj38_Bindings target = null;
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
				PluginSettingsPage_obj38_Bindings pluginSettingsPage_obj38_Bindings = TryGetBindingObject();
				if (pluginSettingsPage_obj38_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				PluginSettingItem pluginSettingItem = sender as PluginSettingItem;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (pluginSettingItem != null)
					{
						pluginSettingsPage_obj38_Bindings.Update_KeyValue(pluginSettingItem.KeyValue, 1073741824);
						pluginSettingsPage_obj38_Bindings.Update_KeyListVisibility(pluginSettingItem.KeyListVisibility, 1073741824);
						pluginSettingsPage_obj38_Bindings.Update_KeyNumberValue(pluginSettingItem.KeyNumberValue, 1073741824);
						pluginSettingsPage_obj38_Bindings.Update_KeyNumberVisibility(pluginSettingItem.KeyNumberVisibility, 1073741824);
						pluginSettingsPage_obj38_Bindings.Update_DisplayName(pluginSettingItem.DisplayName, 1073741824);
						pluginSettingsPage_obj38_Bindings.Update_HelpVisibility(pluginSettingItem.HelpVisibility, 1073741824);
						pluginSettingsPage_obj38_Bindings.Update_PinOpacity(pluginSettingItem.PinOpacity, 1073741824);
						pluginSettingsPage_obj38_Bindings.Update_PinTooltip(pluginSettingItem.PinTooltip, 1073741824);
						pluginSettingsPage_obj38_Bindings.Update_SelectionMarkVisibility(pluginSettingItem.SelectionMarkVisibility, 1073741824);
						pluginSettingsPage_obj38_Bindings.Update_PinGlyph(pluginSettingItem.PinGlyph, 1073741824);
						pluginSettingsPage_obj38_Bindings.Update_GifErrorVisibility(pluginSettingItem.GifErrorVisibility, 1073741824);
						pluginSettingsPage_obj38_Bindings.Update_GifImageVisibility(pluginSettingItem.GifImageVisibility, 1073741824);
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
					case 8:
						switch (propertyName[0])
						{
						case 'K':
							if (propertyName == "KeyValue" && pluginSettingItem != null)
							{
								pluginSettingsPage_obj38_Bindings.Update_KeyValue(pluginSettingItem.KeyValue, 1073741824);
							}
							break;
						case 'P':
							if (propertyName == "PinGlyph" && pluginSettingItem != null)
							{
								pluginSettingsPage_obj38_Bindings.Update_PinGlyph(pluginSettingItem.PinGlyph, 1073741824);
							}
							break;
						}
						break;
					case 14:
						switch (propertyName[0])
						{
						case 'K':
							if (propertyName == "KeyNumberValue" && pluginSettingItem != null)
							{
								pluginSettingsPage_obj38_Bindings.Update_KeyNumberValue(pluginSettingItem.KeyNumberValue, 1073741824);
							}
							break;
						case 'H':
							if (propertyName == "HelpVisibility" && pluginSettingItem != null)
							{
								pluginSettingsPage_obj38_Bindings.Update_HelpVisibility(pluginSettingItem.HelpVisibility, 1073741824);
							}
							break;
						}
						break;
					case 10:
						switch (propertyName[3])
						{
						case 'O':
							if (propertyName == "PinOpacity" && pluginSettingItem != null)
							{
								pluginSettingsPage_obj38_Bindings.Update_PinOpacity(pluginSettingItem.PinOpacity, 1073741824);
							}
							break;
						case 'T':
							if (propertyName == "PinTooltip" && pluginSettingItem != null)
							{
								pluginSettingsPage_obj38_Bindings.Update_PinTooltip(pluginSettingItem.PinTooltip, 1073741824);
							}
							break;
						}
						break;
					case 18:
						switch (propertyName[3])
						{
						case 'E':
							if (propertyName == "GifErrorVisibility" && pluginSettingItem != null)
							{
								pluginSettingsPage_obj38_Bindings.Update_GifErrorVisibility(pluginSettingItem.GifErrorVisibility, 1073741824);
							}
							break;
						case 'I':
							if (propertyName == "GifImageVisibility" && pluginSettingItem != null)
							{
								pluginSettingsPage_obj38_Bindings.Update_GifImageVisibility(pluginSettingItem.GifImageVisibility, 1073741824);
							}
							break;
						}
						break;
					case 17:
						if (propertyName == "KeyListVisibility" && pluginSettingItem != null)
						{
							pluginSettingsPage_obj38_Bindings.Update_KeyListVisibility(pluginSettingItem.KeyListVisibility, 1073741824);
						}
						break;
					case 19:
						if (propertyName == "KeyNumberVisibility" && pluginSettingItem != null)
						{
							pluginSettingsPage_obj38_Bindings.Update_KeyNumberVisibility(pluginSettingItem.KeyNumberVisibility, 1073741824);
						}
						break;
					case 11:
						if (propertyName == "DisplayName" && pluginSettingItem != null)
						{
							pluginSettingsPage_obj38_Bindings.Update_DisplayName(pluginSettingItem.DisplayName, 1073741824);
						}
						break;
					case 23:
						if (propertyName == "SelectionMarkVisibility" && pluginSettingItem != null)
						{
							pluginSettingsPage_obj38_Bindings.Update_SelectionMarkVisibility(pluginSettingItem.SelectionMarkVisibility, 1073741824);
						}
						break;
					}
				}
			}

			public void UpdateChildListeners_(PluginSettingItem obj)
			{
				PluginSettingsPage_obj38_Bindings pluginSettingsPage_obj38_Bindings = TryGetBindingObject();
				if (pluginSettingsPage_obj38_Bindings != null)
				{
					if (pluginSettingsPage_obj38_Bindings.dataRoot != null)
					{
						((INotifyPropertyChanged)pluginSettingsPage_obj38_Bindings.dataRoot).PropertyChanged -= PropertyChanged_;
					}
					if (obj != null)
					{
						pluginSettingsPage_obj38_Bindings.dataRoot = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_;
					}
				}
			}

			public void RegisterTwoWayListener_39(ComboBox sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(Selector.SelectedValueProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_39_SelectedValue();
				});
			}

			public void RegisterTwoWayListener_40(NumberBox sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(NumberBox.ValueProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_40_Value();
				});
			}
		}

		private PluginSettingItem dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj38;

		private ComboBox obj39;

		private NumberBox obj40;

		private TextBlock obj41;

		private Button obj42;

		private Button obj43;

		private FontIcon obj44;

		private FontIcon obj45;

		private Grid obj47;

		private TextBlock obj49;

		private Image obj50;

		private PluginSettingsPage_obj38_BindingsTracking bindingsTracking;

		public PluginSettingsPage_obj38_Bindings()
		{
			bindingsTracking = new PluginSettingsPage_obj38_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 38:
				obj38 = new WeakReference(target.As<StackPanel>());
				break;
			case 39:
				obj39 = target.As<ComboBox>();
				bindingsTracking.RegisterTwoWayListener_39(obj39);
				break;
			case 40:
				obj40 = target.As<NumberBox>();
				bindingsTracking.RegisterTwoWayListener_40(obj40);
				break;
			case 41:
				obj41 = target.As<TextBlock>();
				break;
			case 42:
				obj42 = target.As<Button>();
				break;
			case 43:
				obj43 = target.As<Button>();
				break;
			case 44:
				obj44 = target.As<FontIcon>();
				break;
			case 45:
				obj45 = target.As<FontIcon>();
				break;
			case 47:
				obj47 = target.As<Grid>();
				break;
			case 49:
				obj49 = target.As<TextBlock>();
				break;
			case 50:
				obj50 = target.As<Image>();
				break;
			case 46:
			case 48:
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
					StackPanel stackPanel = obj38.Target as StackPanel;
					if (stackPanel != null)
					{
						stackPanel.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<PluginSettingItem>(), 1 << phase);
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
				dataRoot = newDataRoot.As<PluginSettingItem>();
				return true;
			}
			return false;
		}

		private void Update_(PluginSettingItem obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_(obj);
			if (obj != null)
			{
				if ((phase & -2147483647) != 0)
				{
					Update_AvailableKeys(obj.AvailableKeys, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_KeyValue(obj.KeyValue, phase);
					Update_KeyListVisibility(obj.KeyListVisibility, phase);
					Update_KeyNumberValue(obj.KeyNumberValue, phase);
					Update_KeyNumberVisibility(obj.KeyNumberVisibility, phase);
					Update_DisplayName(obj.DisplayName, phase);
					Update_HelpVisibility(obj.HelpVisibility, phase);
					Update_PinOpacity(obj.PinOpacity, phase);
					Update_PinTooltip(obj.PinTooltip, phase);
					Update_SelectionMarkVisibility(obj.SelectionMarkVisibility, phase);
					Update_PinGlyph(obj.PinGlyph, phase);
					Update_GifErrorVisibility(obj.GifErrorVisibility, phase);
					Update_GifImageVisibility(obj.GifImageVisibility, phase);
				}
			}
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_FrameworkElement_Tag(obj43, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_FrameworkElement_Tag(obj47, obj, null);
			}
		}

		private void Update_AvailableKeys(ObservableCollection<VirtualKeyOption> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj39, obj, null);
			}
		}

		private void Update_KeyValue(int? obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_Selector_SelectedValue(obj39, obj, null);
			}
		}

		private void Update_KeyListVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj39, obj);
			}
		}

		private void Update_KeyNumberValue(double obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_NumberBox_Value(obj40, obj);
			}
		}

		private void Update_KeyNumberVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj40, obj);
			}
		}

		private void Update_DisplayName(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj41, obj, null);
			}
		}

		private void Update_HelpVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj42, obj);
			}
		}

		private void Update_PinOpacity(double obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Opacity(obj43, obj);
			}
		}

		private void Update_PinTooltip(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToolTipService_ToolTip(obj43, obj, null);
			}
		}

		private void Update_SelectionMarkVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj44, obj);
			}
		}

		private void Update_PinGlyph(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_FontIcon_Glyph(obj45, obj, null);
			}
		}

		private void Update_GifErrorVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj49, obj);
			}
		}

		private void Update_GifImageVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj50, obj);
			}
		}

		private void UpdateTwoWay_39_SelectedValue()
		{
			if (initialized && dataRoot != null)
			{
				dataRoot.KeyValue = (int?)obj39.SelectedValue;
			}
		}

		private void UpdateTwoWay_40_Value()
		{
			if (initialized && dataRoot != null)
			{
				dataRoot.KeyNumberValue = obj40.Value;
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class PluginSettingsPage_obj53_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IPluginSettingsPage_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class PluginSettingsPage_obj53_BindingsTracking
		{
			private WeakReference<PluginSettingsPage_obj53_Bindings> weakRefToBindingObj;

			public PluginSettingsPage_obj53_BindingsTracking(PluginSettingsPage_obj53_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<PluginSettingsPage_obj53_Bindings>(obj);
			}

			public PluginSettingsPage_obj53_Bindings TryGetBindingObject()
			{
				PluginSettingsPage_obj53_Bindings target = null;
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
				PluginSettingsPage_obj53_Bindings pluginSettingsPage_obj53_Bindings = TryGetBindingObject();
				if (pluginSettingsPage_obj53_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				PluginSettingItem pluginSettingItem = sender as PluginSettingItem;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (pluginSettingItem != null)
					{
						pluginSettingsPage_obj53_Bindings.Update_DisplayName(pluginSettingItem.DisplayName, 1073741824);
						pluginSettingsPage_obj53_Bindings.Update_HelpVisibility(pluginSettingItem.HelpVisibility, 1073741824);
						pluginSettingsPage_obj53_Bindings.Update_PinOpacity(pluginSettingItem.PinOpacity, 1073741824);
						pluginSettingsPage_obj53_Bindings.Update_PinTooltip(pluginSettingItem.PinTooltip, 1073741824);
						pluginSettingsPage_obj53_Bindings.Update_SelectionMarkVisibility(pluginSettingItem.SelectionMarkVisibility, 1073741824);
						pluginSettingsPage_obj53_Bindings.Update_PinGlyph(pluginSettingItem.PinGlyph, 1073741824);
						pluginSettingsPage_obj53_Bindings.Update_GifErrorVisibility(pluginSettingItem.GifErrorVisibility, 1073741824);
						pluginSettingsPage_obj53_Bindings.Update_GifImageVisibility(pluginSettingItem.GifImageVisibility, 1073741824);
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
					case 10:
						switch (propertyName[3])
						{
						case 'O':
							if (propertyName == "PinOpacity" && pluginSettingItem != null)
							{
								pluginSettingsPage_obj53_Bindings.Update_PinOpacity(pluginSettingItem.PinOpacity, 1073741824);
							}
							break;
						case 'T':
							if (propertyName == "PinTooltip" && pluginSettingItem != null)
							{
								pluginSettingsPage_obj53_Bindings.Update_PinTooltip(pluginSettingItem.PinTooltip, 1073741824);
							}
							break;
						}
						break;
					case 18:
						switch (propertyName[3])
						{
						case 'E':
							if (propertyName == "GifErrorVisibility" && pluginSettingItem != null)
							{
								pluginSettingsPage_obj53_Bindings.Update_GifErrorVisibility(pluginSettingItem.GifErrorVisibility, 1073741824);
							}
							break;
						case 'I':
							if (propertyName == "GifImageVisibility" && pluginSettingItem != null)
							{
								pluginSettingsPage_obj53_Bindings.Update_GifImageVisibility(pluginSettingItem.GifImageVisibility, 1073741824);
							}
							break;
						}
						break;
					case 11:
						if (propertyName == "DisplayName" && pluginSettingItem != null)
						{
							pluginSettingsPage_obj53_Bindings.Update_DisplayName(pluginSettingItem.DisplayName, 1073741824);
						}
						break;
					case 14:
						if (propertyName == "HelpVisibility" && pluginSettingItem != null)
						{
							pluginSettingsPage_obj53_Bindings.Update_HelpVisibility(pluginSettingItem.HelpVisibility, 1073741824);
						}
						break;
					case 23:
						if (propertyName == "SelectionMarkVisibility" && pluginSettingItem != null)
						{
							pluginSettingsPage_obj53_Bindings.Update_SelectionMarkVisibility(pluginSettingItem.SelectionMarkVisibility, 1073741824);
						}
						break;
					case 8:
						if (propertyName == "PinGlyph" && pluginSettingItem != null)
						{
							pluginSettingsPage_obj53_Bindings.Update_PinGlyph(pluginSettingItem.PinGlyph, 1073741824);
						}
						break;
					}
				}
			}

			public void UpdateChildListeners_(PluginSettingItem obj)
			{
				PluginSettingsPage_obj53_Bindings pluginSettingsPage_obj53_Bindings = TryGetBindingObject();
				if (pluginSettingsPage_obj53_Bindings != null)
				{
					if (pluginSettingsPage_obj53_Bindings.dataRoot != null)
					{
						((INotifyPropertyChanged)pluginSettingsPage_obj53_Bindings.dataRoot).PropertyChanged -= PropertyChanged_;
					}
					if (obj != null)
					{
						pluginSettingsPage_obj53_Bindings.dataRoot = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_;
					}
				}
			}
		}

		private PluginSettingItem dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj53;

		private TextBlock obj55;

		private Button obj56;

		private Button obj57;

		private FontIcon obj58;

		private FontIcon obj59;

		private Grid obj61;

		private TextBlock obj63;

		private Image obj64;

		private PluginSettingsPage_obj53_BindingsTracking bindingsTracking;

		public PluginSettingsPage_obj53_Bindings()
		{
			bindingsTracking = new PluginSettingsPage_obj53_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 53:
				obj53 = new WeakReference(target.As<StackPanel>());
				break;
			case 55:
				obj55 = target.As<TextBlock>();
				break;
			case 56:
				obj56 = target.As<Button>();
				break;
			case 57:
				obj57 = target.As<Button>();
				break;
			case 58:
				obj58 = target.As<FontIcon>();
				break;
			case 59:
				obj59 = target.As<FontIcon>();
				break;
			case 61:
				obj61 = target.As<Grid>();
				break;
			case 63:
				obj63 = target.As<TextBlock>();
				break;
			case 64:
				obj64 = target.As<Image>();
				break;
			case 54:
			case 60:
			case 62:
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
					StackPanel stackPanel = obj53.Target as StackPanel;
					if (stackPanel != null)
					{
						stackPanel.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<PluginSettingItem>(), 1 << phase);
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
				dataRoot = newDataRoot.As<PluginSettingItem>();
				return true;
			}
			return false;
		}

		private void Update_(PluginSettingItem obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_(obj);
			if (obj != null && (phase & -1073741823) != 0)
			{
				Update_DisplayName(obj.DisplayName, phase);
				Update_HelpVisibility(obj.HelpVisibility, phase);
				Update_PinOpacity(obj.PinOpacity, phase);
				Update_PinTooltip(obj.PinTooltip, phase);
				Update_SelectionMarkVisibility(obj.SelectionMarkVisibility, phase);
				Update_PinGlyph(obj.PinGlyph, phase);
				Update_GifErrorVisibility(obj.GifErrorVisibility, phase);
				Update_GifImageVisibility(obj.GifImageVisibility, phase);
			}
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_FrameworkElement_Tag(obj57, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_FrameworkElement_Tag(obj61, obj, null);
			}
		}

		private void Update_DisplayName(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj55, obj, null);
			}
		}

		private void Update_HelpVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj56, obj);
			}
		}

		private void Update_PinOpacity(double obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Opacity(obj57, obj);
			}
		}

		private void Update_PinTooltip(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToolTipService_ToolTip(obj57, obj, null);
			}
		}

		private void Update_SelectionMarkVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj58, obj);
			}
		}

		private void Update_PinGlyph(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_FontIcon_Glyph(obj59, obj, null);
			}
		}

		private void Update_GifErrorVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj63, obj);
			}
		}

		private void Update_GifImageVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj64, obj);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class PluginSettingsPage_obj94_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IPluginSettingsPage_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class PluginSettingsPage_obj94_BindingsTracking
		{
			private WeakReference<PluginSettingsPage_obj94_Bindings> weakRefToBindingObj;

			public PluginSettingsPage_obj94_BindingsTracking(PluginSettingsPage_obj94_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<PluginSettingsPage_obj94_Bindings>(obj);
			}

			public PluginSettingsPage_obj94_Bindings TryGetBindingObject()
			{
				PluginSettingsPage_obj94_Bindings target = null;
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
				PluginSettingsPage_obj94_Bindings pluginSettingsPage_obj94_Bindings = TryGetBindingObject();
				if (pluginSettingsPage_obj94_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				PresetModel presetModel = sender as PresetModel;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (presetModel != null)
					{
						pluginSettingsPage_obj94_Bindings.Update_Name(presetModel.Name, 1073741824);
						pluginSettingsPage_obj94_Bindings.Update_IsLocked(presetModel.IsLocked, 1073741824);
					}
				}
				else if (!(propertyName == "Name"))
				{
					if (propertyName == "IsLocked" && presetModel != null)
					{
						pluginSettingsPage_obj94_Bindings.Update_IsLocked(presetModel.IsLocked, 1073741824);
					}
				}
				else if (presetModel != null)
				{
					pluginSettingsPage_obj94_Bindings.Update_Name(presetModel.Name, 1073741824);
				}
			}

			public void UpdateChildListeners_(PresetModel obj)
			{
				PluginSettingsPage_obj94_Bindings pluginSettingsPage_obj94_Bindings = TryGetBindingObject();
				if (pluginSettingsPage_obj94_Bindings != null)
				{
					if (pluginSettingsPage_obj94_Bindings.dataRoot != null)
					{
						((INotifyPropertyChanged)pluginSettingsPage_obj94_Bindings.dataRoot).PropertyChanged -= PropertyChanged_;
					}
					if (obj != null)
					{
						pluginSettingsPage_obj94_Bindings.dataRoot = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_;
					}
				}
			}
		}

		private PresetModel dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj94;

		private Button obj95;

		private TextBlock obj96;

		private MenuFlyoutItem obj98;

		private PluginSettingsPage_obj94_BindingsTracking bindingsTracking;

		public PluginSettingsPage_obj94_Bindings()
		{
			bindingsTracking = new PluginSettingsPage_obj94_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 94:
				obj94 = new WeakReference(target.As<StackPanel>());
				break;
			case 95:
				obj95 = target.As<Button>();
				break;
			case 96:
				obj96 = target.As<TextBlock>();
				break;
			case 98:
				obj98 = target.As<MenuFlyoutItem>();
				break;
			case 97:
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
					StackPanel stackPanel = obj94.Target as StackPanel;
					if (stackPanel != null)
					{
						stackPanel.DataContextChanged -= DataContextChangedHandler;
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

		private void Update_(PresetModel obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_(obj);
			if (obj != null && (phase & -1073741823) != 0)
			{
				Update_Name(obj.Name, phase);
				Update_IsLocked(obj.IsLocked, phase);
			}
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_FrameworkElement_Tag(obj98, obj, null);
			}
		}

		private void Update_Name(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ContentControl_Content(obj95, obj, null);
			}
		}

		private void Update_IsLocked(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				Update_IsLocked_Cast_IsLocked_To_Visibility((!obj) ? Visibility.Collapsed : Visibility.Visible, phase);
			}
		}

		private void Update_IsLocked_Cast_IsLocked_To_Visibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj96, obj);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class PluginSettingsPage_obj101_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IPluginSettingsPage_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class PluginSettingsPage_obj101_BindingsTracking
		{
			private WeakReference<PluginSettingsPage_obj101_Bindings> weakRefToBindingObj;

			public PluginSettingsPage_obj101_BindingsTracking(PluginSettingsPage_obj101_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<PluginSettingsPage_obj101_Bindings>(obj);
			}

			public PluginSettingsPage_obj101_Bindings TryGetBindingObject()
			{
				PluginSettingsPage_obj101_Bindings target = null;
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
				PluginSettingsPage_obj101_Bindings pluginSettingsPage_obj101_Bindings = TryGetBindingObject();
				if (pluginSettingsPage_obj101_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				PluginSettingsGroup pluginSettingsGroup = sender as PluginSettingsGroup;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (pluginSettingsGroup != null)
					{
						pluginSettingsPage_obj101_Bindings.Update_SeparatorVisibility(pluginSettingsGroup.SeparatorVisibility, 1073741824);
					}
				}
				else if (propertyName == "SeparatorVisibility" && pluginSettingsGroup != null)
				{
					pluginSettingsPage_obj101_Bindings.Update_SeparatorVisibility(pluginSettingsGroup.SeparatorVisibility, 1073741824);
				}
			}

			public void UpdateChildListeners_(PluginSettingsGroup obj)
			{
				PluginSettingsPage_obj101_Bindings pluginSettingsPage_obj101_Bindings = TryGetBindingObject();
				if (pluginSettingsPage_obj101_Bindings != null)
				{
					if (pluginSettingsPage_obj101_Bindings.dataRoot != null)
					{
						((INotifyPropertyChanged)pluginSettingsPage_obj101_Bindings.dataRoot).PropertyChanged -= PropertyChanged_;
					}
					if (obj != null)
					{
						pluginSettingsPage_obj101_Bindings.dataRoot = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_;
					}
				}
			}
		}

		private PluginSettingsGroup dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj101;

		private PluginSettingsPage_obj101_BindingsTracking bindingsTracking;

		public PluginSettingsPage_obj101_Bindings()
		{
			bindingsTracking = new PluginSettingsPage_obj101_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			if (connectionId == 101)
			{
				obj101 = new WeakReference(target.As<Rectangle>());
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
					Rectangle rectangle = obj101.Target as Rectangle;
					if (rectangle != null)
					{
						rectangle.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<PluginSettingsGroup>(), 1 << phase);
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
				dataRoot = newDataRoot.As<PluginSettingsGroup>();
				return true;
			}
			return false;
		}

		private void Update_(PluginSettingsGroup obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_(obj);
			if (obj != null && (phase & -1073741823) != 0)
			{
				Update_SeparatorVisibility(obj.SeparatorVisibility, phase);
			}
		}

		private void Update_SeparatorVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0 && obj101.Target as Rectangle != null)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj101.Target as Rectangle, obj);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
	[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
	private class PluginSettingsPage_obj1_Bindings : IComponentConnector, IPluginSettingsPage_Bindings
	{
		private delegate void InvokeFunctionDelegate(int phase);

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class PluginSettingsPage_obj1_BindingsTracking
		{
			private WeakReference<PluginSettingsPage_obj1_Bindings> weakRefToBindingObj;

			private PluginSettingsViewModel cache_ViewModel;

			private ObservableCollection<PresetModel> cache_ViewModel_AvailablePresets;

			private PresetModel cache_ViewModel_CurrentPreset;

			private MainViewModel cache_MainVM;

			public PluginSettingsPage_obj1_BindingsTracking(PluginSettingsPage_obj1_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<PluginSettingsPage_obj1_Bindings>(obj);
			}

			public PluginSettingsPage_obj1_Bindings TryGetBindingObject()
			{
				PluginSettingsPage_obj1_Bindings target = null;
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
				UpdateChildListeners_ViewModel_AvailablePresets(null);
				UpdateChildListeners_ViewModel_CurrentPreset(null);
				UpdateChildListeners_MainVM(null);
			}

			public void PropertyChanged_ViewModel(object sender, PropertyChangedEventArgs e)
			{
				PluginSettingsPage_obj1_Bindings pluginSettingsPage_obj1_Bindings = TryGetBindingObject();
				if (pluginSettingsPage_obj1_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				PluginSettingsViewModel pluginSettingsViewModel = sender as PluginSettingsViewModel;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (pluginSettingsViewModel != null)
					{
						pluginSettingsPage_obj1_Bindings.Update_ViewModel_HasConfigurationLoadError(pluginSettingsViewModel.HasConfigurationLoadError, 1073741824);
						pluginSettingsPage_obj1_Bindings.Update_ViewModel_ConfigurationLoadError(pluginSettingsViewModel.ConfigurationLoadError, 1073741824);
						pluginSettingsPage_obj1_Bindings.Update_ViewModel_HasConfigurationFileLockProcesses(pluginSettingsViewModel.HasConfigurationFileLockProcesses, 1073741824);
						pluginSettingsPage_obj1_Bindings.Update_ViewModel_ConfigurationFileLockProcesses(pluginSettingsViewModel.ConfigurationFileLockProcesses, 1073741824);
						pluginSettingsPage_obj1_Bindings.Update_ViewModel_IsSettingsInteractable(pluginSettingsViewModel.IsSettingsInteractable, 1073741824);
						pluginSettingsPage_obj1_Bindings.Update_ViewModel_OverlayWarningText(pluginSettingsViewModel.OverlayWarningText, 1073741824);
						pluginSettingsPage_obj1_Bindings.Update_ViewModel_SelectionSummary(pluginSettingsViewModel.SelectionSummary, 1073741824);
						pluginSettingsPage_obj1_Bindings.Update_ViewModel_AvailablePresets(pluginSettingsViewModel.AvailablePresets, 1073741824);
						pluginSettingsPage_obj1_Bindings.Update_ViewModel_CurrentPreset(pluginSettingsViewModel.CurrentPreset, 1073741824);
						pluginSettingsPage_obj1_Bindings.Update_ViewModel_ConfigurationLoadingText(pluginSettingsViewModel.ConfigurationLoadingText, 1073741824);
						pluginSettingsPage_obj1_Bindings.Update_ViewModel_ModeTabVisibility(pluginSettingsViewModel.ModeTabVisibility, 1073741824);
						pluginSettingsPage_obj1_Bindings.Update_ViewModel_IsStandardModeTab(pluginSettingsViewModel.IsStandardModeTab, 1073741824);
						pluginSettingsPage_obj1_Bindings.Update_ViewModel_IsLightweightModeTab(pluginSettingsViewModel.IsLightweightModeTab, 1073741824);
						pluginSettingsPage_obj1_Bindings.Update_ViewModel_SelectedPluginIndex(pluginSettingsViewModel.SelectedPluginIndex, 1073741824);
						pluginSettingsPage_obj1_Bindings.Update_ViewModel_PluginDeveloper(pluginSettingsViewModel.PluginDeveloper, 1073741824);
						pluginSettingsPage_obj1_Bindings.Update_ViewModel_LastModifiedDate(pluginSettingsViewModel.LastModifiedDate, 1073741824);
						pluginSettingsPage_obj1_Bindings.Update_ViewModel_PluginName(pluginSettingsViewModel.PluginName, 1073741824);
						pluginSettingsPage_obj1_Bindings.Update_ViewModel_PluginDescription(pluginSettingsViewModel.PluginDescription, 1073741824);
						pluginSettingsPage_obj1_Bindings.Update_ViewModel_CanUseConfigurationFunctions(pluginSettingsViewModel.CanUseConfigurationFunctions, 1073741824);
						pluginSettingsPage_obj1_Bindings.Update_ViewModel_IsDevFeaturesEnabled(pluginSettingsViewModel.IsDevFeaturesEnabled, 1073741824);
						pluginSettingsPage_obj1_Bindings.Update_ViewModel_IsAutoCreatePresetEnabled(pluginSettingsViewModel.IsAutoCreatePresetEnabled, 1073741824);
						pluginSettingsPage_obj1_Bindings.Update_ViewModel_UseKeyListInput(pluginSettingsViewModel.UseKeyListInput, 1073741824);
						pluginSettingsPage_obj1_Bindings.Update_ViewModel_IsFpsPluginEnabled(pluginSettingsViewModel.IsFpsPluginEnabled, 1073741824);
						pluginSettingsPage_obj1_Bindings.Update_ViewModel_PluginToggleLabel(pluginSettingsViewModel.PluginToggleLabel, 1073741824);
						pluginSettingsPage_obj1_Bindings.Update_ViewModel_IsMainPluginEnabled(pluginSettingsViewModel.IsMainPluginEnabled, 1073741824);
						pluginSettingsPage_obj1_Bindings.Update_ViewModel_SelectedPluginComboLabel(pluginSettingsViewModel.SelectedPluginComboLabel, 1073741824);
					}
				}
				else
				{
					switch (propertyName)
					{
					case "HasConfigurationLoadError":
						if (pluginSettingsViewModel != null)
						{
							pluginSettingsPage_obj1_Bindings.Update_ViewModel_HasConfigurationLoadError(pluginSettingsViewModel.HasConfigurationLoadError, 1073741824);
						}
						break;
					case "ConfigurationLoadError":
						if (pluginSettingsViewModel != null)
						{
							pluginSettingsPage_obj1_Bindings.Update_ViewModel_ConfigurationLoadError(pluginSettingsViewModel.ConfigurationLoadError, 1073741824);
						}
						break;
					case "HasConfigurationFileLockProcesses":
						if (pluginSettingsViewModel != null)
						{
							pluginSettingsPage_obj1_Bindings.Update_ViewModel_HasConfigurationFileLockProcesses(pluginSettingsViewModel.HasConfigurationFileLockProcesses, 1073741824);
						}
						break;
					case "ConfigurationFileLockProcesses":
						if (pluginSettingsViewModel != null)
						{
							pluginSettingsPage_obj1_Bindings.Update_ViewModel_ConfigurationFileLockProcesses(pluginSettingsViewModel.ConfigurationFileLockProcesses, 1073741824);
						}
						break;
					case "IsSettingsInteractable":
						if (pluginSettingsViewModel != null)
						{
							pluginSettingsPage_obj1_Bindings.Update_ViewModel_IsSettingsInteractable(pluginSettingsViewModel.IsSettingsInteractable, 1073741824);
						}
						break;
					case "OverlayWarningText":
						if (pluginSettingsViewModel != null)
						{
							pluginSettingsPage_obj1_Bindings.Update_ViewModel_OverlayWarningText(pluginSettingsViewModel.OverlayWarningText, 1073741824);
						}
						break;
					case "SelectionSummary":
						if (pluginSettingsViewModel != null)
						{
							pluginSettingsPage_obj1_Bindings.Update_ViewModel_SelectionSummary(pluginSettingsViewModel.SelectionSummary, 1073741824);
						}
						break;
					case "AvailablePresets":
						if (pluginSettingsViewModel != null)
						{
							pluginSettingsPage_obj1_Bindings.Update_ViewModel_AvailablePresets(pluginSettingsViewModel.AvailablePresets, 1073741824);
						}
						break;
					case "CurrentPreset":
						if (pluginSettingsViewModel != null)
						{
							pluginSettingsPage_obj1_Bindings.Update_ViewModel_CurrentPreset(pluginSettingsViewModel.CurrentPreset, 1073741824);
						}
						break;
					case "ConfigurationLoadingText":
						if (pluginSettingsViewModel != null)
						{
							pluginSettingsPage_obj1_Bindings.Update_ViewModel_ConfigurationLoadingText(pluginSettingsViewModel.ConfigurationLoadingText, 1073741824);
						}
						break;
					case "ModeTabVisibility":
						if (pluginSettingsViewModel != null)
						{
							pluginSettingsPage_obj1_Bindings.Update_ViewModel_ModeTabVisibility(pluginSettingsViewModel.ModeTabVisibility, 1073741824);
						}
						break;
					case "IsStandardModeTab":
						if (pluginSettingsViewModel != null)
						{
							pluginSettingsPage_obj1_Bindings.Update_ViewModel_IsStandardModeTab(pluginSettingsViewModel.IsStandardModeTab, 1073741824);
						}
						break;
					case "IsLightweightModeTab":
						if (pluginSettingsViewModel != null)
						{
							pluginSettingsPage_obj1_Bindings.Update_ViewModel_IsLightweightModeTab(pluginSettingsViewModel.IsLightweightModeTab, 1073741824);
						}
						break;
					case "SelectedPluginIndex":
						if (pluginSettingsViewModel != null)
						{
							pluginSettingsPage_obj1_Bindings.Update_ViewModel_SelectedPluginIndex(pluginSettingsViewModel.SelectedPluginIndex, 1073741824);
						}
						break;
					case "PluginDeveloper":
						if (pluginSettingsViewModel != null)
						{
							pluginSettingsPage_obj1_Bindings.Update_ViewModel_PluginDeveloper(pluginSettingsViewModel.PluginDeveloper, 1073741824);
						}
						break;
					case "LastModifiedDate":
						if (pluginSettingsViewModel != null)
						{
							pluginSettingsPage_obj1_Bindings.Update_ViewModel_LastModifiedDate(pluginSettingsViewModel.LastModifiedDate, 1073741824);
						}
						break;
					case "PluginName":
						if (pluginSettingsViewModel != null)
						{
							pluginSettingsPage_obj1_Bindings.Update_ViewModel_PluginName(pluginSettingsViewModel.PluginName, 1073741824);
						}
						break;
					case "PluginDescription":
						if (pluginSettingsViewModel != null)
						{
							pluginSettingsPage_obj1_Bindings.Update_ViewModel_PluginDescription(pluginSettingsViewModel.PluginDescription, 1073741824);
						}
						break;
					case "CanUseConfigurationFunctions":
						if (pluginSettingsViewModel != null)
						{
							pluginSettingsPage_obj1_Bindings.Update_ViewModel_CanUseConfigurationFunctions(pluginSettingsViewModel.CanUseConfigurationFunctions, 1073741824);
						}
						break;
					case "IsDevFeaturesEnabled":
						if (pluginSettingsViewModel != null)
						{
							pluginSettingsPage_obj1_Bindings.Update_ViewModel_IsDevFeaturesEnabled(pluginSettingsViewModel.IsDevFeaturesEnabled, 1073741824);
						}
						break;
					case "IsAutoCreatePresetEnabled":
						if (pluginSettingsViewModel != null)
						{
							pluginSettingsPage_obj1_Bindings.Update_ViewModel_IsAutoCreatePresetEnabled(pluginSettingsViewModel.IsAutoCreatePresetEnabled, 1073741824);
						}
						break;
					case "UseKeyListInput":
						if (pluginSettingsViewModel != null)
						{
							pluginSettingsPage_obj1_Bindings.Update_ViewModel_UseKeyListInput(pluginSettingsViewModel.UseKeyListInput, 1073741824);
						}
						break;
					case "IsFpsPluginEnabled":
						if (pluginSettingsViewModel != null)
						{
							pluginSettingsPage_obj1_Bindings.Update_ViewModel_IsFpsPluginEnabled(pluginSettingsViewModel.IsFpsPluginEnabled, 1073741824);
						}
						break;
					case "PluginToggleLabel":
						if (pluginSettingsViewModel != null)
						{
							pluginSettingsPage_obj1_Bindings.Update_ViewModel_PluginToggleLabel(pluginSettingsViewModel.PluginToggleLabel, 1073741824);
						}
						break;
					case "IsMainPluginEnabled":
						if (pluginSettingsViewModel != null)
						{
							pluginSettingsPage_obj1_Bindings.Update_ViewModel_IsMainPluginEnabled(pluginSettingsViewModel.IsMainPluginEnabled, 1073741824);
						}
						break;
					case "SelectedPluginComboLabel":
						if (pluginSettingsViewModel != null)
						{
							pluginSettingsPage_obj1_Bindings.Update_ViewModel_SelectedPluginComboLabel(pluginSettingsViewModel.SelectedPluginComboLabel, 1073741824);
						}
						break;
					}
				}
				pluginSettingsPage_obj1_Bindings.CompleteUpdate(1073741824);
			}

			public void UpdateChildListeners_ViewModel(PluginSettingsViewModel obj)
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

			public void PropertyChanged_ViewModel_AvailablePresets(object sender, PropertyChangedEventArgs e)
			{
				PluginSettingsPage_obj1_Bindings pluginSettingsPage_obj1_Bindings = TryGetBindingObject();
				if (pluginSettingsPage_obj1_Bindings != null)
				{
					string.IsNullOrEmpty(e.PropertyName);
					pluginSettingsPage_obj1_Bindings.CompleteUpdate(1073741824);
				}
			}

			public void CollectionChanged_ViewModel_AvailablePresets(object sender, NotifyCollectionChangedEventArgs e)
			{
				TryGetBindingObject()?.CompleteUpdate(1073741824);
			}

			public void UpdateChildListeners_ViewModel_AvailablePresets(ObservableCollection<PresetModel> obj)
			{
				if (obj != cache_ViewModel_AvailablePresets)
				{
					if (cache_ViewModel_AvailablePresets != null)
					{
						((INotifyPropertyChanged)cache_ViewModel_AvailablePresets).PropertyChanged -= PropertyChanged_ViewModel_AvailablePresets;
						((INotifyCollectionChanged)cache_ViewModel_AvailablePresets).CollectionChanged -= CollectionChanged_ViewModel_AvailablePresets;
						cache_ViewModel_AvailablePresets = null;
					}
					if (obj != null)
					{
						cache_ViewModel_AvailablePresets = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel_AvailablePresets;
						((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ViewModel_AvailablePresets;
					}
				}
			}

			public void PropertyChanged_ViewModel_CurrentPreset(object sender, PropertyChangedEventArgs e)
			{
				PluginSettingsPage_obj1_Bindings pluginSettingsPage_obj1_Bindings = TryGetBindingObject();
				if (pluginSettingsPage_obj1_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				PresetModel presetModel = sender as PresetModel;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (presetModel != null)
					{
						pluginSettingsPage_obj1_Bindings.Update_ViewModel_CurrentPreset_Name(presetModel.Name, 1073741824);
					}
				}
				else if (propertyName == "Name" && presetModel != null)
				{
					pluginSettingsPage_obj1_Bindings.Update_ViewModel_CurrentPreset_Name(presetModel.Name, 1073741824);
				}
				pluginSettingsPage_obj1_Bindings.CompleteUpdate(1073741824);
			}

			public void UpdateChildListeners_ViewModel_CurrentPreset(PresetModel obj)
			{
				if (obj != cache_ViewModel_CurrentPreset)
				{
					if (cache_ViewModel_CurrentPreset != null)
					{
						((INotifyPropertyChanged)cache_ViewModel_CurrentPreset).PropertyChanged -= PropertyChanged_ViewModel_CurrentPreset;
						cache_ViewModel_CurrentPreset = null;
					}
					if (obj != null)
					{
						cache_ViewModel_CurrentPreset = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel_CurrentPreset;
					}
				}
			}

			public void PropertyChanged_MainVM(object sender, PropertyChangedEventArgs e)
			{
				PluginSettingsPage_obj1_Bindings pluginSettingsPage_obj1_Bindings = TryGetBindingObject();
				if (pluginSettingsPage_obj1_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				MainViewModel mainViewModel = sender as MainViewModel;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (mainViewModel != null)
					{
						pluginSettingsPage_obj1_Bindings.Update_MainVM_UseInjection(mainViewModel.UseInjection, 1073741824);
					}
				}
				else if (propertyName == "UseInjection" && mainViewModel != null)
				{
					pluginSettingsPage_obj1_Bindings.Update_MainVM_UseInjection(mainViewModel.UseInjection, 1073741824);
				}
				pluginSettingsPage_obj1_Bindings.CompleteUpdate(1073741824);
			}

			public void UpdateChildListeners_MainVM(MainViewModel obj)
			{
				if (obj != cache_MainVM)
				{
					if (cache_MainVM != null)
					{
						((INotifyPropertyChanged)cache_MainVM).PropertyChanged -= PropertyChanged_MainVM;
						cache_MainVM = null;
					}
					if (obj != null)
					{
						cache_MainVM = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_MainVM;
					}
				}
			}

			public void RegisterTwoWayListener_126(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_126_IsOn();
				});
			}

			public void RegisterTwoWayListener_127(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_127_IsOn();
				});
			}

			public void RegisterTwoWayListener_128(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_128_IsOn();
				});
			}

			public void RegisterTwoWayListener_129(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_129_IsOn();
				});
			}

			public void RegisterTwoWayListener_132(ComboBox sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(Selector.SelectedIndexProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_132_SelectedIndex();
				});
			}
		}

		private PluginSettingsPage dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private ResourceDictionary localResources;

		private WeakReference<FrameworkElement> converterLookupRoot;

		private Grid obj68;

		private InfoBar obj69;

		private InfoBar obj70;

		private ContentControl obj74;

		private TextBlock obj80;

		private TextBlock obj82;

		private ItemsControl obj92;

		private TextBlock obj99;

		private TextBlock obj103;

		private Border obj105;

		private ToggleSwitch obj106;

		private ToggleButton obj107;

		private ToggleButton obj108;

		private Button obj110;

		private Button obj111;

		private TextBlock obj114;

		private TextBlock obj115;

		private TextBlock obj116;

		private TextBlock obj117;

		private ContentControl obj120;

		private ToggleSwitch obj126;

		private ToggleSwitch obj127;

		private ToggleSwitch obj128;

		private ToggleSwitch obj129;

		private TextBlock obj130;

		private ToggleSwitch obj131;

		private ComboBox obj132;

		private TextBlock obj133;

		private PluginSettingsPage_obj1_BindingsTracking bindingsTracking;

		private Dictionary<string, InvokeFunctionDelegate> PendingFunctionBindings = new Dictionary<string, InvokeFunctionDelegate>();

		public PluginSettingsPage_obj1_Bindings()
		{
			bindingsTracking = new PluginSettingsPage_obj1_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 68:
				obj68 = target.As<Grid>();
				break;
			case 69:
				obj69 = target.As<InfoBar>();
				break;
			case 70:
				obj70 = target.As<InfoBar>();
				break;
			case 74:
				obj74 = target.As<ContentControl>();
				break;
			case 80:
				obj80 = target.As<TextBlock>();
				break;
			case 82:
				obj82 = target.As<TextBlock>();
				break;
			case 92:
				obj92 = target.As<ItemsControl>();
				break;
			case 99:
				obj99 = target.As<TextBlock>();
				break;
			case 103:
				obj103 = target.As<TextBlock>();
				break;
			case 105:
				obj105 = target.As<Border>();
				break;
			case 106:
				obj106 = target.As<ToggleSwitch>();
				break;
			case 107:
				obj107 = target.As<ToggleButton>();
				break;
			case 108:
				obj108 = target.As<ToggleButton>();
				break;
			case 110:
				obj110 = target.As<Button>();
				break;
			case 111:
				obj111 = target.As<Button>();
				break;
			case 114:
				obj114 = target.As<TextBlock>();
				break;
			case 115:
				obj115 = target.As<TextBlock>();
				break;
			case 116:
				obj116 = target.As<TextBlock>();
				break;
			case 117:
				obj117 = target.As<TextBlock>();
				break;
			case 120:
				obj120 = target.As<ContentControl>();
				break;
			case 126:
				obj126 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_126(obj126);
				break;
			case 127:
				obj127 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_127(obj127);
				break;
			case 128:
				obj128 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_128(obj128);
				break;
			case 129:
				obj129 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_129(obj129);
				break;
			case 130:
				obj130 = target.As<TextBlock>();
				break;
			case 131:
				obj131 = target.As<ToggleSwitch>();
				break;
			case 132:
				obj132 = target.As<ComboBox>();
				bindingsTracking.RegisterTwoWayListener_132(obj132);
				break;
			case 133:
				obj133 = target.As<TextBlock>();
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
				dataRoot = newDataRoot.As<PluginSettingsPage>();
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

		private bool TryGet_ViewModel_SelectedPluginIndex(out int val)
		{
			if (TryGet_ViewModel(out var val2) && val2 != null)
			{
				val = val2.SelectedPluginIndex;
				return true;
			}
			val = 0;
			return false;
		}

		private bool TryGet_ViewModel(out PluginSettingsViewModel val)
		{
			if (TryGet_(out var val2) && val2 != null)
			{
				val = val2.ViewModel;
				return true;
			}
			val = null;
			return false;
		}

		private bool TryGet_(out PluginSettingsPage val)
		{
			val = dataRoot;
			return true;
		}

		private void Invoke_M_MainPluginButtonVisibility_218756931(int phase)
		{
			if (TryGet_ViewModel_SelectedPluginIndex(out var val))
			{
				Visibility value = dataRoot.MainPluginButtonVisibility(val);
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj110, value);
					XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj111, value);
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

		private void Update_(PluginSettingsPage obj, int phase)
		{
			if (obj != null && (phase & -1073741823) != 0)
			{
				Update_ViewModel(obj.ViewModel, phase);
				Update_MainVM(obj.MainVM, phase);
				Update_M_MainPluginButtonVisibility_218756931(phase);
			}
			CompleteUpdate(phase);
		}

		private void Update_ViewModel(PluginSettingsViewModel obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel(obj);
			if (obj != null && (phase & -1073741823) != 0)
			{
				Update_ViewModel_HasConfigurationLoadError(obj.HasConfigurationLoadError, phase);
				Update_ViewModel_ConfigurationLoadError(obj.ConfigurationLoadError, phase);
				Update_ViewModel_HasConfigurationFileLockProcesses(obj.HasConfigurationFileLockProcesses, phase);
				Update_ViewModel_ConfigurationFileLockProcesses(obj.ConfigurationFileLockProcesses, phase);
				Update_ViewModel_IsSettingsInteractable(obj.IsSettingsInteractable, phase);
				Update_ViewModel_OverlayWarningText(obj.OverlayWarningText, phase);
				Update_ViewModel_SelectionSummary(obj.SelectionSummary, phase);
				Update_ViewModel_AvailablePresets(obj.AvailablePresets, phase);
				Update_ViewModel_CurrentPreset(obj.CurrentPreset, phase);
				Update_ViewModel_ConfigurationLoadingText(obj.ConfigurationLoadingText, phase);
				Update_ViewModel_ModeTabVisibility(obj.ModeTabVisibility, phase);
				Update_ViewModel_IsStandardModeTab(obj.IsStandardModeTab, phase);
				Update_ViewModel_IsLightweightModeTab(obj.IsLightweightModeTab, phase);
				Update_ViewModel_SelectedPluginIndex(obj.SelectedPluginIndex, phase);
				Update_ViewModel_PluginDeveloper(obj.PluginDeveloper, phase);
				Update_ViewModel_LastModifiedDate(obj.LastModifiedDate, phase);
				Update_ViewModel_PluginName(obj.PluginName, phase);
				Update_ViewModel_PluginDescription(obj.PluginDescription, phase);
				Update_ViewModel_CanUseConfigurationFunctions(obj.CanUseConfigurationFunctions, phase);
				Update_ViewModel_IsDevFeaturesEnabled(obj.IsDevFeaturesEnabled, phase);
				Update_ViewModel_IsAutoCreatePresetEnabled(obj.IsAutoCreatePresetEnabled, phase);
				Update_ViewModel_UseKeyListInput(obj.UseKeyListInput, phase);
				Update_ViewModel_IsFpsPluginEnabled(obj.IsFpsPluginEnabled, phase);
				Update_ViewModel_PluginToggleLabel(obj.PluginToggleLabel, phase);
				Update_ViewModel_IsMainPluginEnabled(obj.IsMainPluginEnabled, phase);
				Update_ViewModel_SelectedPluginComboLabel(obj.SelectedPluginComboLabel, phase);
			}
		}

		private void Update_ViewModel_HasConfigurationLoadError(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj68, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_InfoBar_IsOpen(obj69, obj);
			}
		}

		private void Update_ViewModel_ConfigurationLoadError(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_InfoBar_Message(obj69, obj, null);
			}
		}

		private void Update_ViewModel_HasConfigurationFileLockProcesses(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_InfoBar_IsOpen(obj70, obj);
			}
		}

		private void Update_ViewModel_ConfigurationFileLockProcesses(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_InfoBar_Message(obj70, obj, null);
			}
		}

		private void Update_ViewModel_IsSettingsInteractable(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(obj74, obj);
			}
		}

		private void Update_ViewModel_OverlayWarningText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj80, obj, null);
			}
		}

		private void Update_ViewModel_SelectionSummary(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj82, obj, null);
			}
		}

		private void Update_ViewModel_AvailablePresets(ObservableCollection<PresetModel> obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel_AvailablePresets(obj);
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj92, obj, null);
			}
		}

		private void Update_ViewModel_CurrentPreset(PresetModel obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel_CurrentPreset(obj);
			if (obj != null && (phase & -1073741823) != 0)
			{
				Update_ViewModel_CurrentPreset_Name(obj.Name, phase);
			}
		}

		private void Update_ViewModel_CurrentPreset_Name(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj99, obj, null);
			}
		}

		private void Update_ViewModel_ConfigurationLoadingText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj103, obj, null);
			}
		}

		private void Update_ViewModel_ModeTabVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj105, obj);
			}
		}

		private void Update_MainVM(MainViewModel obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_MainVM(obj);
			if (obj != null && (phase & -1073741823) != 0)
			{
				Update_MainVM_UseInjection(obj.UseInjection, phase);
			}
		}

		private void Update_MainVM_UseInjection(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj106, obj);
			}
		}

		private void Update_ViewModel_IsStandardModeTab(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(obj107, obj, null);
			}
		}

		private void Update_ViewModel_IsLightweightModeTab(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(obj108, obj, null);
			}
		}

		private void Update_ViewModel_SelectedPluginIndex(int obj, int phase)
		{
			Update_M_MainPluginButtonVisibility_218756931(phase);
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_Selector_SelectedIndex(obj132, obj);
			}
		}

		private void Update_M_MainPluginButtonVisibility_218756931(int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				PendingFunctionBindings["M_MainPluginButtonVisibility_218756931"] = Invoke_M_MainPluginButtonVisibility_218756931;
				PendingFunctionBindings["M_MainPluginButtonVisibility_218756931"] = Invoke_M_MainPluginButtonVisibility_218756931;
			}
		}

		private void Update_ViewModel_PluginDeveloper(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj114, obj, null);
			}
		}

		private void Update_ViewModel_LastModifiedDate(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj115, obj, null);
			}
		}

		private void Update_ViewModel_PluginName(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj116, obj, null);
			}
		}

		private void Update_ViewModel_PluginDescription(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj117, obj, null);
			}
		}

		private void Update_ViewModel_CanUseConfigurationFunctions(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(obj120, obj);
			}
		}

		private void Update_ViewModel_IsDevFeaturesEnabled(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj126, obj);
			}
		}

		private void Update_ViewModel_IsAutoCreatePresetEnabled(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj127, obj);
			}
		}

		private void Update_ViewModel_UseKeyListInput(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj128, obj);
			}
		}

		private void Update_ViewModel_IsFpsPluginEnabled(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj129, obj);
			}
		}

		private void Update_ViewModel_PluginToggleLabel(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj130, obj, null);
			}
		}

		private void Update_ViewModel_IsMainPluginEnabled(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj131, obj);
			}
		}

		private void Update_ViewModel_SelectedPluginComboLabel(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj133, obj, null);
			}
		}

		private void UpdateTwoWay_126_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.IsDevFeaturesEnabled = obj126.IsOn;
			}
		}

		private void UpdateTwoWay_127_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.IsAutoCreatePresetEnabled = obj127.IsOn;
			}
		}

		private void UpdateTwoWay_128_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.UseKeyListInput = obj128.IsOn;
			}
		}

		private void UpdateTwoWay_129_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.IsFpsPluginEnabled = obj129.IsOn;
			}
		}

		private void UpdateTwoWay_132_SelectedIndex()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.SelectedPluginIndex = obj132.SelectedIndex;
			}
		}
	}

	private const string SettingTranslationProperty = "Translation";

	private const int SettingEntranceStaggerMilliseconds = 24;

	private const int SettingEntranceMaximumDelayMilliseconds = 168;

	private const int SettingEntrancePresentationWindowMilliseconds = 250;

	private const float SettingEntranceVerticalOffset = 18f;

	private UISettings? _settingAnimationPreferences;

	private readonly HashSet<PluginSettingItem> _presentedSettings = new HashSet<PluginSettingItem>();

	private readonly Dictionary<UIElement, (PluginSettingItem Item, Visual Visual)> _settingTransitionVisuals = new Dictionary<UIElement, (PluginSettingItem, Visual)>();

	private ScalarKeyFrameAnimation? _settingEntranceFade;

	private Vector3KeyFrameAnimation? _settingEntranceSlide;

	private bool _settingEntrancePresentationActive;

	private bool _settingEntranceAnimationsEnabled;

	private long _lastSettingInsertionAt;

	private long _nextSettingEntranceAt;

	private const string HeaderCollapsedPreferenceKey = "OfficialPluginSettingsHeaderCollapsed";

	private bool _configurationChromeActive;

	private bool _settingsHeaderCollapsed;

	private bool _settingsHeaderPreferenceTouched;

	private int _configurationChromeSession;

	private Task<bool>? _settingsHeaderPreference;

	private Task _settingsHeaderPreferenceSave = Task.CompletedTask;

	private CancellationTokenSource? _settingsHeaderTransition;

	private CancellationTokenSource? _configurationLoadingTransition;

	private const string FpsPluginStoreId = "FPS";

	private const int FpsCaptchaRetryLimit = 3;

	private bool _hasShownFpsWarning;

	private bool _isEnforcingFpsDisable;

	private bool _isFpsRepairRunning;

	private FileSystemWatcher _mainPluginWatcher;

	private bool _hasShownMainPluginMissingWarning;

	private const int SettingPinFadeOutMilliseconds = 120;

	private const int SettingPinFadeInMilliseconds = 220;

	private const int SettingPinRepositionMilliseconds = 280;

	private readonly HashSet<PluginSettingItem> _settingPinAnimationItems = new HashSet<PluginSettingItem>();

	private CancellationTokenSource? _settingPinAnimationCancellation;

	private TaskCompletionSource<bool>? _settingPinAnimationCompletion;

	private bool _settingPinRevealStarted;

	private FeedbackWindow _feedbackWindow;

	private Window _prWindow;

	private ContentDialog? _settingDisableWarningDialog;

	private const double MarqueeDragThreshold = 4.0;

	private bool _isMarqueeActive;

	private bool _isMarqueeDragged;

	private bool _isBatchBarShown;

	private Point _marqueeStart;

	private readonly List<(PluginSettingItem Item, Rect Bounds)> _marqueeTargets = new List<(PluginSettingItem, Rect)>();

	private bool _isInitializing = true;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private CollectionViewSource SettingsViewSource;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Storyboard EntranceStoryboard;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Storyboard ExitStoryboard;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Storyboard SelectionRectFadeIn;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Storyboard SelectionRectFadeOut;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Storyboard BatchActionBarFadeIn;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Storyboard BatchActionBarFadeOut;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid RootLayoutGrid;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid SettingsBodyViewport;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid ConfigurationErrorOverlay;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel ConfigurationLoadingHost;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid SettingsViewport;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ContentControl SettingsContent;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Canvas SelectionCanvas;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Canvas BatchActionHost;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid SettingsOverlay;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Storyboard OverlayFadeIn;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Storyboard OverlayFadeOut;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Border BatchActionBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Rectangle SelectionRectangle;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private GridView SettingsGrid;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ProgressBar ConfigurationLoadingProgress;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel SettingsHeaderDetails;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ToggleButton StandardModeTabButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ToggleButton LightweightModeTabButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button InstallSignatureButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button LaunchConfigurationButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button QuickFpsConfigurationButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button SettingsFunctionsButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button SettingsHeaderVisibilityButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private IPluginSettingsPage_Bindings Bindings;

	private static string FpsPluginDirectory => System.IO.Path.Combine(AppContext.BaseDirectory, "Plugins", "FPS");

	private static string FpsPluginDllPath => System.IO.Path.Combine(FpsPluginDirectory, "FPS.dll");

	public PluginSettingsViewModel ViewModel { get; }

	public MainViewModel MainVM { get; }

	public ControlPanelViewModel ControlPanelVM { get; }

	private void OnSettingItemsChanged(object? sender, NotifyCollectionChangedEventArgs e)
	{
		if (e.Action == NotifyCollectionChangedAction.Reset)
		{
			ResetSettingEntranceAnimations(_settingEntrancePresentationActive);
		}
		else if (e.Action == NotifyCollectionChangedAction.Add)
		{
			_lastSettingInsertionAt = Environment.TickCount64;
		}
	}

	private void OnSettingContainerContentChanging(ListViewBase sender, ContainerContentChangingEventArgs args)
	{
		if (args.Phase != 0)
		{
			return;
		}
		SelectorItem itemContainer = args.ItemContainer;
		if (!args.InRecycleQueue && _settingTransitionVisuals.TryGetValue(itemContainer, out (PluginSettingItem, Visual) value) && value.Item1 == args.Item)
		{
			return;
		}
		if (_settingTransitionVisuals.Remove(itemContainer, out (PluginSettingItem, Visual) value2))
		{
			RestoreSettingTransitionVisual(itemContainer, value2.Item2);
		}
		if (args.InRecycleQueue || !(args.Item is PluginSettingItem item))
		{
			return;
		}
		if (_settingPinAnimationCancellation != null)
		{
			_presentedSettings.Add(item);
			HoldSettingPinContainer(itemContainer, item);
		}
		else
		{
			if (!_presentedSettings.Add(item))
			{
				return;
			}
			long tickCount = Environment.TickCount64;
			if (!_settingEntrancePresentationActive || !_settingEntranceAnimationsEnabled || !ViewModel.IsConfigurationReady || tickCount - _lastSettingInsertionAt > 250)
			{
				return;
			}
			Visual visual = null;
			try
			{
				visual = GetSettingTransitionVisual(itemContainer, item);
				PrepareSettingEntranceAnimations(visual.Compositor);
				long num = Math.Clamp(_nextSettingEntranceAt - tickCount, 0L, 168L);
				_nextSettingEntranceAt = tickCount + num + 24;
				TimeSpan delayTime = TimeSpan.FromMilliseconds(num);
				_settingEntranceFade.DelayTime = delayTime;
				_settingEntranceSlide.DelayTime = delayTime;
				visual.Properties.InsertVector3("Translation", new Vector3(0f, 18f, 0f));
				visual.Opacity = 0f;
				visual.StartAnimation("Opacity", _settingEntranceFade);
				visual.Properties.StartAnimation("Translation", _settingEntranceSlide);
			}
			catch (Exception)
			{
				_settingEntranceAnimationsEnabled = false;
				_settingTransitionVisuals.Remove(itemContainer);
				if (visual != null)
				{
					RestoreSettingTransitionVisual(itemContainer, visual);
				}
			}
		}
	}

	private void PrepareSettingEntranceAnimations(Compositor compositor)
	{
		if (!(_settingEntranceFade != null) || !(_settingEntranceSlide != null) || !_settingEntranceFade.Compositor.Equals(compositor))
		{
			_settingEntranceFade?.Dispose();
			_settingEntranceSlide?.Dispose();
			CubicBezierEasingFunction easingFunction = compositor.CreateCubicBezierEasingFunction(new Vector2(0.16f, 1f), new Vector2(0.3f, 1f));
			_settingEntranceFade = compositor.CreateScalarKeyFrameAnimation();
			_settingEntranceFade.InsertKeyFrame(0f, 0f);
			_settingEntranceFade.InsertKeyFrame(1f, 1f, easingFunction);
			_settingEntranceFade.Duration = TimeSpan.FromMilliseconds(280.0);
			_settingEntranceFade.DelayBehavior = AnimationDelayBehavior.SetInitialValueBeforeDelay;
			_settingEntranceFade.StopBehavior = AnimationStopBehavior.SetToFinalValue;
			_settingEntranceSlide = compositor.CreateVector3KeyFrameAnimation();
			_settingEntranceSlide.InsertKeyFrame(0f, new Vector3(0f, 18f, 0f));
			_settingEntranceSlide.InsertKeyFrame(1f, Vector3.Zero, easingFunction);
			_settingEntranceSlide.Duration = TimeSpan.FromMilliseconds(360.0);
			_settingEntranceSlide.DelayBehavior = AnimationDelayBehavior.SetInitialValueBeforeDelay;
			_settingEntranceSlide.StopBehavior = AnimationStopBehavior.SetToFinalValue;
		}
	}

	private void ResetSettingEntranceAnimations(bool presentationActive)
	{
		CancelSettingPinAnimations();
		_settingEntrancePresentationActive = presentationActive;
		RestoreSettingTransitionVisuals();
		_presentedSettings.Clear();
		_lastSettingInsertionAt = 0L;
		_nextSettingEntranceAt = 0L;
		_settingEntranceAnimationsEnabled = false;
		if (presentationActive)
		{
			try
			{
				if ((object)_settingAnimationPreferences == null)
				{
					_settingAnimationPreferences = new UISettings();
				}
				_settingEntranceAnimationsEnabled = _settingAnimationPreferences.AnimationsEnabled;
			}
			catch (Exception)
			{
			}
		}
		if (!presentationActive)
		{
			_settingEntranceFade?.Dispose();
			_settingEntranceSlide?.Dispose();
			_settingEntranceFade = null;
			_settingEntranceSlide = null;
		}
	}

	private Visual GetSettingTransitionVisual(UIElement container, PluginSettingItem item)
	{
		if (_settingTransitionVisuals.TryGetValue(container, out (PluginSettingItem, Visual) value))
		{
			if (value.Item1 == item)
			{
				return value.Item2;
			}
			RestoreSettingTransitionVisual(container, value.Item2);
		}
		Visual initializedTranslationVisual = GetInitializedTranslationVisual(container);
		_settingTransitionVisuals[container] = (item, initializedTranslationVisual);
		return initializedTranslationVisual;
	}

	private void RestoreSettingTransitionVisuals()
	{
		foreach (KeyValuePair<UIElement, (PluginSettingItem, Visual)> settingTransitionVisual in _settingTransitionVisuals)
		{
			RestoreSettingTransitionVisual(settingTransitionVisual.Key, settingTransitionVisual.Value.Item2);
		}
		_settingTransitionVisuals.Clear();
	}

	private static Visual GetInitializedTranslationVisual(UIElement element)
	{
		ElementCompositionPreview.SetIsTranslationEnabled(element, value: true);
		Visual elementVisual = ElementCompositionPreview.GetElementVisual(element);
		EnsureSettingTranslationProperty(elementVisual);
		return elementVisual;
	}

	private static void EnsureSettingTranslationProperty(Visual visual)
	{
		if (visual.Properties.TryGetVector3("Translation", out var _) != CompositionGetValueStatus.Succeeded)
		{
			visual.Properties.InsertVector3("Translation", Vector3.Zero);
		}
	}

	private static void ResetSettingTranslation(Visual visual)
	{
		EnsureSettingTranslationProperty(visual);
		visual.Properties.StopAnimation("Translation");
		visual.Properties.InsertVector3("Translation", Vector3.Zero);
	}

	private static void RestoreSettingTransitionVisual(UIElement container, Visual visual)
	{
		try
		{
			visual.StopAnimation("Opacity");
			ResetSettingTranslation(visual);
			visual.Opacity = (float)container.Opacity;
		}
		catch (Exception)
		{
		}
	}

	private void InitializeConfigurationChrome()
	{
		StopConfigurationChrome();
		_configurationChromeActive = true;
		ApplySectionVisibility(SettingsHeaderDetails, SettingsBodyViewport, !_settingsHeaderCollapsed);
		ApplySectionVisibility(ConfigurationLoadingHost, SettingsViewport, ViewModel.IsLoadingConfiguration);
		ConfigurationLoadingProgress.IsIndeterminate = ViewModel.IsLoadingConfiguration;
		UpdateSettingsHeaderMenu();
		RestoreSettingsHeaderPreferenceAsync(_configurationChromeSession);
	}

	private void StopConfigurationChrome()
	{
		_configurationChromeActive = false;
		_configurationChromeSession++;
		CancelChromeTransition(ref _settingsHeaderTransition);
		CancelChromeTransition(ref _configurationLoadingTransition);
		ApplySectionVisibility(SettingsHeaderDetails, SettingsBodyViewport, !_settingsHeaderCollapsed);
		ApplySectionVisibility(ConfigurationLoadingHost, SettingsViewport, visible: false);
		ConfigurationLoadingProgress.IsIndeterminate = false;
		SettingsHeaderVisibilityButton.IsEnabled = true;
	}

	private void UpdateConfigurationLoadingPresentation()
	{
		if (!_configurationChromeActive)
		{
			return;
		}
		CancelChromeTransition(ref _configurationLoadingTransition);
		RestoreChromeVisual(SettingsViewport, translation: true);
		RestoreChromeVisual(ConfigurationLoadingHost, translation: false);
		ConfigurationLoadingProgress.IsIndeterminate = ViewModel.IsLoadingConfiguration;
		if (ViewModel.IsLoadingConfiguration)
		{
			ConfigurationLoadingHost.Visibility = Visibility.Visible;
			ConfigurationLoadingProgress.Value = 0.0;
			return;
		}
		ConfigurationLoadingProgress.Value = (ViewModel.IsConfigurationReady ? ConfigurationLoadingProgress.Maximum : 0.0);
		if (ConfigurationLoadingHost.Visibility != Visibility.Collapsed)
		{
			if (!_settingEntranceAnimationsEnabled)
			{
				ApplySectionVisibility(ConfigurationLoadingHost, SettingsViewport, visible: false);
			}
			else
			{
				FinishConfigurationLoadingPresentationAsync(_configurationLoadingTransition = new CancellationTokenSource());
			}
		}
	}

	private async Task FinishConfigurationLoadingPresentationAsync(CancellationTokenSource cancellation)
	{
		CancellationToken token = cancellation.Token;
		try
		{
			await AnimateSectionVisibilityAsync(ConfigurationLoadingHost, SettingsViewport, SettingsBodyViewport, visible: false, token);
		}
		catch (OperationCanceledException) when (token.IsCancellationRequested)
		{
		}
		catch (Exception)
		{
		}
		finally
		{
			if (_configurationLoadingTransition == cancellation)
			{
				_configurationLoadingTransition = null;
				ApplySectionVisibility(ConfigurationLoadingHost, SettingsViewport, ViewModel.IsLoadingConfiguration);
			}
			cancellation.Dispose();
		}
	}

	private void OnToggleSettingsHeaderClick(object sender, RoutedEventArgs e)
	{
		if (_configurationChromeActive && _settingsHeaderTransition == null)
		{
			_settingsHeaderPreferenceTouched = true;
			_settingsHeaderCollapsed = !_settingsHeaderCollapsed;
			UpdateSettingsHeaderMenu();
			SettingsFunctionsButton.Flyout?.Hide();
			_settingsHeaderPreferenceSave = SaveSettingsHeaderPreferenceAsync(_settingsHeaderPreferenceSave, _settingsHeaderCollapsed);
			if (!_settingEntranceAnimationsEnabled)
			{
				ApplySectionVisibility(SettingsHeaderDetails, SettingsBodyViewport, !_settingsHeaderCollapsed);
				return;
			}
			CancellationTokenSource cancellation = (_settingsHeaderTransition = new CancellationTokenSource());
			SettingsHeaderVisibilityButton.IsEnabled = false;
			AnimateSettingsHeaderAsync(cancellation, !_settingsHeaderCollapsed);
		}
	}

	private async Task AnimateSettingsHeaderAsync(CancellationTokenSource cancellation, bool visible)
	{
		CancellationToken token = cancellation.Token;
		try
		{
			await AnimateSectionVisibilityAsync(SettingsHeaderDetails, SettingsBodyViewport, RootLayoutGrid, visible, token);
		}
		catch (OperationCanceledException) when (token.IsCancellationRequested)
		{
		}
		catch (Exception)
		{
		}
		finally
		{
			if (_settingsHeaderTransition == cancellation)
			{
				_settingsHeaderTransition = null;
				ApplySectionVisibility(SettingsHeaderDetails, SettingsBodyViewport, !_settingsHeaderCollapsed);
				SettingsHeaderVisibilityButton.IsEnabled = true;
			}
			cancellation.Dispose();
		}
	}

	private async Task RestoreSettingsHeaderPreferenceAsync(int session)
	{
		if (_settingsHeaderPreferenceTouched)
		{
			return;
		}
		try
		{
			if (_settingsHeaderPreference == null)
			{
				_settingsHeaderPreference = ReadSettingsHeaderPreferenceAsync();
			}
			bool flag = await _settingsHeaderPreference;
			if (_configurationChromeActive && session == _configurationChromeSession && !_settingsHeaderPreferenceTouched)
			{
				_settingsHeaderCollapsed = flag;
				ApplySectionVisibility(SettingsHeaderDetails, SettingsBodyViewport, !flag);
				UpdateSettingsHeaderMenu();
			}
		}
		catch (Exception)
		{
			_settingsHeaderPreference = null;
		}
	}

	private static async Task<bool> ReadSettingsHeaderPreferenceAsync()
	{
		object obj = await App.GetService<ILocalSettingsService>().ReadSettingAsync("OfficialPluginSettingsHeaderCollapsed");
		return obj != null && Convert.ToBoolean(obj);
	}

	private static async Task SaveSettingsHeaderPreferenceAsync(Task previous, bool collapsed)
	{
		_ = 1;
		try
		{
			await previous;
			await App.GetService<ILocalSettingsService>().SaveSettingAsync("OfficialPluginSettingsHeaderCollapsed", collapsed);
		}
		catch (Exception)
		{
		}
	}

	private void UpdateSettingsHeaderMenu()
	{
		SettingsHeaderVisibilityButton.Content = (_settingsHeaderCollapsed ? "PluginSettings_ExpandHeader" : "PluginSettings_CollapseHeader").GetLocalized();
	}

	private static void CancelChromeTransition(ref CancellationTokenSource? current)
	{
		CancellationTokenSource? obj = current;
		current = null;
		obj?.Cancel();
	}

	private static async Task AnimateSectionVisibilityAsync(FrameworkElement section, FrameworkElement following, FrameworkElement parent, bool visible, CancellationToken token)
	{
		token.ThrowIfCancellationRequested();
		Visual sectionVisual = ElementCompositionPreview.GetElementVisual(section);
		Visual followingVisual = GetInitializedTranslationVisual(following);
		Compositor compositor = sectionVisual.Compositor;
		section.IsHitTestVisible = false;
		if (!visible && section.Visibility == Visibility.Visible)
		{
			await RunSettingsAnimationBatchAsync(compositor, delegate
			{
				StartChromeFade(sectionVisual, 1f, 0f);
				return 1;
			}, token);
		}
		token.ThrowIfCancellationRequested();
		double y = following.TransformToVisual(parent).TransformPoint(new Point(0f, 0f)).Y;
		sectionVisual.Opacity = 0f;
		section.Visibility = ((!visible) ? Visibility.Collapsed : Visibility.Visible);
		parent.UpdateLayout();
		double y2 = following.TransformToVisual(parent).TransformPoint(new Point(0f, 0f)).Y;
		float offset = (float)(y - y2);
		if (float.IsFinite(offset) && Math.Abs(offset) > 0.5f)
		{
			await RunSettingsAnimationBatchAsync(compositor, delegate
			{
				StartChromeReposition(followingVisual, offset);
				return 1;
			}, token);
		}
		token.ThrowIfCancellationRequested();
		if (visible)
		{
			await RunSettingsAnimationBatchAsync(compositor, delegate
			{
				StartChromeFade(sectionVisual, 0f, 1f);
				return 1;
			}, token);
		}
	}

	private static void StartChromeFade(Visual visual, float from, float to)
	{
		using ScalarKeyFrameAnimation scalarKeyFrameAnimation = visual.Compositor.CreateScalarKeyFrameAnimation();
		using CubicBezierEasingFunction easingFunction = visual.Compositor.CreateCubicBezierEasingFunction(new Vector2(0.2f, 0f), new Vector2(0.2f, 1f));
		scalarKeyFrameAnimation.InsertKeyFrame(0f, from);
		scalarKeyFrameAnimation.InsertKeyFrame(1f, to, easingFunction);
		scalarKeyFrameAnimation.Duration = TimeSpan.FromMilliseconds(130.0);
		scalarKeyFrameAnimation.StopBehavior = AnimationStopBehavior.SetToFinalValue;
		visual.Opacity = to;
		visual.StartAnimation("Opacity", scalarKeyFrameAnimation);
	}

	private static void StartChromeReposition(Visual visual, float offset)
	{
		using Vector3KeyFrameAnimation vector3KeyFrameAnimation = visual.Compositor.CreateVector3KeyFrameAnimation();
		using CubicBezierEasingFunction easingFunction = visual.Compositor.CreateCubicBezierEasingFunction(new Vector2(0.16f, 1f), new Vector2(0.3f, 1f));
		vector3KeyFrameAnimation.InsertKeyFrame(0f, new Vector3(0f, offset, 0f));
		vector3KeyFrameAnimation.InsertKeyFrame(1f, Vector3.Zero, easingFunction);
		vector3KeyFrameAnimation.Duration = TimeSpan.FromMilliseconds(240.0);
		vector3KeyFrameAnimation.StopBehavior = AnimationStopBehavior.SetToFinalValue;
		visual.Properties.InsertVector3("Translation", Vector3.Zero);
		visual.Properties.StartAnimation("Translation", vector3KeyFrameAnimation);
	}

	private static void ApplySectionVisibility(FrameworkElement section, FrameworkElement following, bool visible)
	{
		RestoreChromeVisual(section, translation: false);
		RestoreChromeVisual(following, translation: true);
		section.Visibility = ((!visible) ? Visibility.Collapsed : Visibility.Visible);
		section.IsHitTestVisible = visible;
	}

	private static void RestoreChromeVisual(UIElement element, bool translation)
	{
		try
		{
			if (translation)
			{
				ResetSettingTranslation(GetInitializedTranslationVisual(element));
				return;
			}
			Visual elementVisual = ElementCompositionPreview.GetElementVisual(element);
			elementVisual.StopAnimation("Opacity");
			elementVisual.Opacity = (float)element.Opacity;
		}
		catch (Exception)
		{
		}
	}

	private async Task CheckAndShowFpsWarningAsync()
	{
		if (ViewModel.SelectedPluginIndex != 1 || _hasShownFpsWarning || !(base.XamlRoot != null))
		{
			return;
		}
		_hasShownFpsWarning = true;
		ILocalSettingsService localSettings = App.GetService<ILocalSettingsService>();
		if (localSettings == null)
		{
			return;
		}
		object obj = await localSettings.ReadSettingAsync("HasDismissedFpsWarning");
		if (obj == null || !Convert.ToBoolean(obj))
		{
			ContentDialog contentDialog = new ContentDialog
			{
				Title = "Fps_CompatWarning_Title".GetLocalized(),
				Content = "Fps_CompatWarning_Content".GetLocalized(),
				PrimaryButtonText = "GotItBtn".GetLocalized(),
				DefaultButton = ContentDialogButton.Primary,
				XamlRoot = base.XamlRoot
			};
			CheckBox checkBox = new CheckBox
			{
				Content = "Fps_CompatWarning_DontShow".GetLocalized(),
				Margin = new Thickness(0.0, 16.0, 0.0, 0.0)
			};
			StackPanel stackPanel = new StackPanel();
			stackPanel.Children.Add(new TextBlock
			{
				Text = contentDialog.Content.ToString(),
				TextWrapping = TextWrapping.Wrap
			});
			stackPanel.Children.Add(checkBox);
			contentDialog.Content = stackPanel;
			await contentDialog.ShowAsync();
			if (checkBox.IsChecked == true)
			{
				await localSettings.SaveSettingAsync("HasDismissedFpsWarning", value: true);
			}
		}
	}

	private Task EnforceFpsPluginDisableAsync()
	{
		return Task.CompletedTask;
	}

	private async void OnRepairFpsPluginClick(object sender, RoutedEventArgs e)
	{
		await PerformFpsPluginRepairAsync(showUI: true);
	}

	private async Task PerformFpsPluginRepairAsync(bool showUI)
	{
		if (_isFpsRepairRunning)
		{
			return;
		}
		_isFpsRepairRunning = true;
		try
		{
			string text = FileLockHelper.FindLockedFileInDirectory(FpsPluginDirectory);
			if (text != null)
			{
				if (showUI)
				{
					await ShowLockedFileDialogAsync(text);
				}
				return;
			}
			CancellationTokenSource cancellation = new CancellationTokenSource();
			try
			{
				TextBlock statusText = new TextBlock
				{
					Text = "Fps_Repair_Fetching".GetLocalized(),
					TextWrapping = TextWrapping.Wrap
				};
				ProgressBar progressBar = new ProgressBar
				{
					IsIndeterminate = true,
					Height = 20.0,
					Margin = new Thickness(0.0, 10.0, 0.0, 0.0)
				};
				ContentDialog progressDialog = null;
				if (showUI)
				{
					StackPanel stackPanel = new StackPanel
					{
						Spacing = 8.0
					};
					stackPanel.Children.Add(statusText);
					stackPanel.Children.Add(progressBar);
					progressDialog = new ContentDialog
					{
						Title = "Fps_Repair_Title".GetLocalized(),
						Content = stackPanel,
						SecondaryButtonText = "CancelBtn".GetLocalized(),
						XamlRoot = base.XamlRoot
					};
					progressDialog.SecondaryButtonClick += delegate(ContentDialog _, ContentDialogButtonClickEventArgs args)
					{
						args.Cancel = true;
						cancellation.Cancel();
						statusText.Text = "Plugin_StopRequested".GetLocalized();
					};
					progressDialog.ShowAsync();
				}
				try
				{
					IProgress<DownloadProgressInfo> progress = null;
					Action<string> reportStatus = null;
					if (showUI)
					{
						progress = new Progress<DownloadProgressInfo>(delegate(DownloadProgressInfo info)
						{
							progressBar.IsIndeterminate = false;
							progressBar.Value = Math.Clamp(info.Percent, 0.0, 100.0);
							if (!string.IsNullOrWhiteSpace(info.StatusText))
							{
								statusText.Text = info.StatusText;
							}
						});
						reportStatus = delegate(string text3)
						{
							statusText.Text = text3;
						};
					}
					await InstallFpsPluginFromStoreAsync(progress, reportStatus, showUI, cancellation.Token);
					progressDialog?.Hide();
					ViewModel.LoadConfiguration();
					ViewModel.RefreshPluginStates();
					if (showUI)
					{
						WeakReferenceMessenger.Default.Send(new NotificationMessage("Success".GetLocalized(), "Fps_Repair_Success".GetLocalized(), NotificationType.Success));
					}
				}
				catch (OperationCanceledException)
				{
					progressDialog?.Hide();
					if (showUI)
					{
						WeakReferenceMessenger.Default.Send(new NotificationMessage("DownloadWindow_Cancelled".GetLocalized(), "Fps_Repair_Cancelled".GetLocalized(), NotificationType.Warning, 4000));
					}
				}
				catch (Exception ex2)
				{
					progressDialog?.Hide();
					if (!showUI)
					{
						return;
					}
					string text2 = FileLockHelper.FindLockedFileInDirectory(FpsPluginDirectory);
					if (text2 != null)
					{
						await ShowLockedFileDialogAsync(text2);
						return;
					}
					await new ContentDialog
					{
						Title = "Fps_Repair_Fail_Title".GetLocalized(),
						Content = ex2.Message,
						CloseButtonText = "CloseBtn".GetLocalized(),
						XamlRoot = base.XamlRoot
					}.ShowAsync();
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
		finally
		{
			_isFpsRepairRunning = false;
		}
	}

	private async Task InstallFpsPluginFromStoreAsync(IProgress<DownloadProgressInfo>? progress, Action<string>? reportStatus, bool allowCaptcha, CancellationToken cancellationToken)
	{
		PluginStoreService storeService = App.GetService<PluginStoreService>();
		PluginStoreItem pluginStoreItem = await storeService.GetPluginDetailAsync("FPS");
		if (pluginStoreItem == null || string.IsNullOrWhiteSpace(pluginStoreItem.DownloadUrl))
		{
			throw new InvalidOperationException("Fps_Repair_StoreUnavailable".GetLocalized());
		}
		string packagePath = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "FPS_Store_" + Guid.NewGuid().ToString("N") + ".zip");
		string extractPath = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "FPS_Store_Extract_" + Guid.NewGuid().ToString("N"));
		try
		{
			await DownloadFpsPackageAsync(storeService, pluginStoreItem, packagePath, progress, reportStatus, allowCaptcha, cancellationToken);
			cancellationToken.ThrowIfCancellationRequested();
			reportStatus?.Invoke("PluginStoreExtracting".GetLocalized());
			Directory.CreateDirectory(extractPath);
			await new PluginArchiveExtractor().ExtractAsync(packagePath, extractPath, null, cancellationToken);
			string sourceDir = FindFpsPackageRoot(extractPath);
			string path = System.IO.Path.Combine(AppContext.BaseDirectory, "Plugins");
			if (!Directory.Exists(path))
			{
				Directory.CreateDirectory(path);
			}
			if (Directory.Exists(FpsPluginDirectory))
			{
				Directory.Delete(FpsPluginDirectory, recursive: true);
			}
			await Task.Run(delegate
			{
				MoveDirectorySafe(sourceDir, FpsPluginDirectory);
			}, cancellationToken);
		}
		finally
		{
			TryDeleteFile(packagePath);
			TryDeleteDirectory(extractPath);
		}
	}

	private static async Task DownloadFpsPackageAsync(PluginStoreService storeService, PluginStoreItem detail, string packagePath, IProgress<DownloadProgressInfo>? progress, Action<string>? reportStatus, bool allowCaptcha, CancellationToken cancellationToken)
	{
		string dlToken = null;
		for (int attempt = 0; attempt <= 3; attempt++)
		{
			cancellationToken.ThrowIfCancellationRequested();
			try
			{
				await storeService.DownloadFileAsync(detail.DownloadUrl, packagePath, progress, detail.FileHash, dlToken, null, cancellationToken);
				return;
			}
			catch (CaptchaRequiredException ex)
			{
				TryDeleteFile(packagePath);
				if (!allowCaptcha)
				{
					throw new InvalidOperationException("PluginStoreCaptchaRequired".GetLocalized(), ex);
				}
				if (attempt == 3)
				{
					throw new InvalidOperationException("PluginStoreCaptchaRetryExhausted".GetLocalized(), ex);
				}
				reportStatus?.Invoke("PluginStoreCaptchaRequired".GetLocalized());
				dlToken = await PluginCaptchaDialog.ShowAsync(ex.VerifyUrl, cancellationToken);
				if (string.IsNullOrWhiteSpace(dlToken))
				{
					throw new OperationCanceledException("PluginStoreCaptchaCancelled".GetLocalized());
				}
			}
		}
		throw new InvalidOperationException("PluginStoreCaptchaRetryExhausted".GetLocalized());
	}

	private static string FindFpsPackageRoot(string extractPath)
	{
		return System.IO.Path.GetDirectoryName(Directory.GetFiles(extractPath, "FPS.dll", SearchOption.AllDirectories).FirstOrDefault() ?? throw new InvalidOperationException("PluginStoreInstallVerifyFailed".GetLocalized()));
	}

	private static void TryDeleteFile(string path)
	{
		try
		{
			if (File.Exists(path))
			{
				File.Delete(path);
			}
		}
		catch (Exception)
		{
		}
	}

	private static void TryDeleteDirectory(string path)
	{
		try
		{
			if (Directory.Exists(path))
			{
				Directory.Delete(path, recursive: true);
			}
		}
		catch (Exception)
		{
		}
	}

	public Visibility MainPluginButtonVisibility(int pluginIndex)
	{
		if (pluginIndex != 0)
		{
			return Visibility.Collapsed;
		}
		return Visibility.Visible;
	}

	private void OnLaunchConfigurationFlyoutOpening(object sender, object e)
	{
		if (sender is Flyout flyout)
		{
			Flyout flyout2 = flyout;
			if ((object)flyout2.Content == null)
			{
				UIElement uIElement = (flyout2.Content = new LaunchConfigurationPanel());
			}
			if (flyout.Content is LaunchConfigurationPanel launchConfigurationPanel && !(base.XamlRoot == null))
			{
				launchConfigurationPanel.Width = Math.Min(820.0, Math.Max(240.0, base.XamlRoot.Size.Width - 80.0));
				launchConfigurationPanel.Height = Math.Min(560.0, Math.Max(180.0, base.XamlRoot.Size.Height - 100.0));
				launchConfigurationPanel.LoadAsync();
			}
		}
	}

	private void SyncModeTabs()
	{
		StandardModeTabButton.IsChecked = !ViewModel.IsLightweightMode;
		LightweightModeTabButton.IsChecked = ViewModel.IsLightweightMode;
	}

	private async void OnLightweightModeTabClick(object sender, RoutedEventArgs e)
	{
		if (ViewModel.IsLightweightMode)
		{
			SyncModeTabs();
			return;
		}
		if (!(await ConfirmModeSwitchAsync("LightweightMode_EnterTitle", "LightweightMode_EnterContent", "LightweightMode_EnterConfirm")))
		{
			SyncModeTabs();
			return;
		}
		if (!(await InstallLightweightPluginWithProgressAsync("LightweightMode_InstallTitle")))
		{
			SyncModeTabs();
			return;
		}
		LightweightPluginService service = App.GetService<LightweightPluginService>();
		LightweightPluginService.DisableMainPluginIfPresent();
		await service.SetLightweightModeAsync(enabled: true);
		ApplyModeChange();
		WeakReferenceMessenger.Default.Send(new NotificationMessage("Success".GetLocalized(), "LightweightMode_EnterSuccess".GetLocalized(), NotificationType.Success));
	}

	private async void OnStandardModeTabClick(object sender, RoutedEventArgs e)
	{
		if (!ViewModel.IsLightweightMode)
		{
			SyncModeTabs();
			return;
		}
		if (App.GetService<ConstraintService>().IsRestricted)
		{
			SyncModeTabs();
			await ShowConstraintBlockedDialogAsync(showModeSwitchExplanation: true);
			return;
		}
		if (!(await ConfirmModeSwitchAsync("LightweightMode_ExitTitle", "LightweightMode_ExitContent", "LightweightMode_ExitConfirm")))
		{
			SyncModeTabs();
			return;
		}
		await App.GetService<LightweightPluginService>().SetLightweightModeAsync(enabled: false);
		LightweightPluginService.RemoveOrDisableLitePlugin();
		bool flag = LightweightPluginService.TryEnableMainPlugin();
		ApplyModeChange();
		WeakReferenceMessenger.Default.Send(new NotificationMessage("Success".GetLocalized(), flag ? "LightweightMode_ExitSuccess".GetLocalized() : "LightweightMode_ExitSuccessNoMain".GetLocalized(), flag ? NotificationType.Success : NotificationType.Warning));
	}

	private async void OnReinstallLightweightPluginClick(object sender, RoutedEventArgs e)
	{
		if (!ViewModel.IsLightweightMode)
		{
			WeakReferenceMessenger.Default.Send(new NotificationMessage("AdminWarningTitle".GetLocalized(), "LightweightMode_BlockLiteInstall".GetLocalized(), NotificationType.Warning));
		}
		else if (await InstallLightweightPluginWithProgressAsync("LightweightMode_ReinstallTitle"))
		{
			ViewModel.LoadConfiguration();
			ViewModel.RefreshPluginStates();
			WeakReferenceMessenger.Default.Send(new NotificationMessage("Success".GetLocalized(), "LightweightMode_ReinstallSuccess".GetLocalized(), NotificationType.Success));
		}
	}

	private void ApplyModeChange()
	{
		ViewModel.RefreshModeState();
		RestartMainPluginWatcher();
		SyncModeTabs();
		_hasShownMainPluginMissingWarning = false;
		ShowMainPluginMissingWarningIfNeeded();
	}

	private async Task<bool> ConfirmModeSwitchAsync(string titleKey, string contentKey, string primaryKey)
	{
		return await new ContentDialog
		{
			Title = titleKey.GetLocalized(),
			Content = contentKey.GetLocalized(),
			PrimaryButtonText = primaryKey.GetLocalized(),
			CloseButtonText = "CancelBtn".GetLocalized(),
			DefaultButton = ContentDialogButton.Primary,
			XamlRoot = base.XamlRoot
		}.ShowAsync() == ContentDialogResult.Primary;
	}

	private async Task<bool> InstallLightweightPluginWithProgressAsync(string titleKey)
	{
		ProgressBar progressBar = new ProgressBar
		{
			Minimum = 0.0,
			Maximum = 100.0,
			Value = 0.0,
			Height = 20.0,
			Margin = new Thickness(0.0, 10.0, 0.0, 0.0)
		};
		TextBlock statusText = new TextBlock
		{
			Text = "LightweightMode_StatusResolving".GetLocalized(),
			HorizontalAlignment = HorizontalAlignment.Center
		};
		StackPanel stackPanel = new StackPanel();
		stackPanel.Children.Add(statusText);
		stackPanel.Children.Add(progressBar);
		CancellationTokenSource cancellation = new CancellationTokenSource();
		try
		{
			ContentDialog progressDialog = new ContentDialog
			{
				Title = titleKey.GetLocalized(),
				Content = stackPanel,
				SecondaryButtonText = "Plugin_StopSwitchBtn".GetLocalized(),
				XamlRoot = base.XamlRoot
			};
			progressDialog.SecondaryButtonClick += delegate(ContentDialog _, ContentDialogButtonClickEventArgs args)
			{
				args.Cancel = true;
				cancellation.Cancel();
				statusText.Text = "Plugin_StopRequested".GetLocalized();
			};
			progressDialog.ShowAsync();
			try
			{
				Progress<double> progress = new Progress<double>(delegate(double value)
				{
					progressBar.Value = value;
				});
				await App.GetService<LightweightPluginService>().InstallOrUpdateLitePluginAsync(progress, delegate(string text)
				{
					statusText.Text = text;
				}, cancellation.Token);
				progressDialog.Hide();
				return true;
			}
			catch (OperationCanceledException)
			{
				progressDialog.Hide();
				WeakReferenceMessenger.Default.Send(new NotificationMessage("Plugin_SwitchStopped_Title".GetLocalized(), "Plugin_SwitchStopped_Content".GetLocalized(), NotificationType.Warning, 4000));
				return false;
			}
			catch (Exception ex2)
			{
				progressDialog.Hide();
				await new ContentDialog
				{
					Title = "ErrorTitle".GetLocalized(),
					Content = string.Format("LightweightMode_InstallFailed".GetLocalized(), ex2.Message),
					CloseButtonText = "CloseBtn".GetLocalized(),
					XamlRoot = base.XamlRoot
				}.ShowAsync();
				return false;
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

	private async void OnInjectionToggled(object sender, RoutedEventArgs e)
	{
		if (!(sender is ToggleSwitch toggleSwitch) || toggleSwitch.IsOn == MainVM.UseInjection)
		{
			return;
		}
		if (toggleSwitch.IsOn)
		{
			Architecture oSArchitecture = RuntimeInformation.OSArchitecture;
			if ((oSArchitecture == Architecture.Arm || oSArchitecture == Architecture.Arm64) && await new ContentDialog
			{
				Title = "Plugin_ArchWarning_Title".GetLocalized(),
				Content = "Plugin_ArchWarning_Content".GetLocalized(),
				PrimaryButtonText = "Plugin_ArchWarning_Continue".GetLocalized(),
				CloseButtonText = "CancelBtn".GetLocalized(),
				XamlRoot = base.XamlRoot
			}.ShowAsync() != ContentDialogResult.Primary)
			{
				toggleSwitch.IsOn = false;
				return;
			}
		}
		MainVM.UseInjection = toggleSwitch.IsOn;
	}

	private async void OnMainPluginToggled(object sender, RoutedEventArgs e)
	{
		if (sender is ToggleSwitch toggleSwitch && toggleSwitch.IsOn != ViewModel.IsMainPluginEnabled)
		{
			if (toggleSwitch.IsOn && App.GetService<ConstraintService>().IsRestricted)
			{
				toggleSwitch.IsOn = false;
				await ShowConstraintBlockedDialogAsync();
			}
			else
			{
				ViewModel.IsMainPluginEnabled = toggleSwitch.IsOn;
			}
		}
	}

	private async Task ShowLockedFileDialogAsync(string lockedFilePath)
	{
		await new ContentDialog
		{
			Title = FileLockHelper.GetLockedFileTitle(),
			Content = FileLockHelper.GetLockedFileMessage(lockedFilePath),
			CloseButtonText = "CloseBtn".GetLocalized(),
			XamlRoot = base.XamlRoot
		}.ShowAsync();
	}

	private async Task ShowConstraintBlockedDialogAsync(bool showModeSwitchExplanation = false)
	{
		string text = await App.GetService<ConstraintService>().GetBlockMessageAsync();
		object content = ((!showModeSwitchExplanation) ? ((IEquatable<string?>)text) : ((IEquatable<string?>)new StackPanel
		{
			Spacing = 12.0,
			Children = 
			{
				(UIElement)new TextBlock
				{
					Text = text,
					TextWrapping = TextWrapping.Wrap
				},
				(UIElement)new TextBlock
				{
					Text = "Constraint_ModeSwitchExplanation".GetLocalized(),
					Foreground = new SolidColorBrush(Colors.DodgerBlue),
					TextWrapping = TextWrapping.Wrap,
					FontSize = 12.0
				}
			}
		}));
		await new ContentDialog
		{
			Title = "Constraint_BlockedTitle".GetLocalized(),
			Content = content,
			CloseButtonText = "GotItBtn".GetLocalized(),
			XamlRoot = base.XamlRoot
		}.ShowAsync();
	}

	private void StartMainPluginWatcher()
	{
		if (_mainPluginWatcher == null)
		{
			bool isLightweightMode = ViewModel.IsLightweightMode;
			string path = (isLightweightMode ? "YuanShen-UnlockerLite" : "FuFuPlugin");
			string text = (isLightweightMode ? "YuanShen-UnlockerLite.dll" : "FufuLauncher.UnlockerIsland.dll");
			string path2 = System.IO.Path.Combine(AppContext.BaseDirectory, "Plugins", path);
			if (!Directory.Exists(path2))
			{
				Directory.CreateDirectory(path2);
			}
			_mainPluginWatcher = new FileSystemWatcher(path2)
			{
				Filter = text + ".*",
				NotifyFilter = (NotifyFilters.FileName | NotifyFilters.Size | NotifyFilters.LastWrite),
				EnableRaisingEvents = true
			};
			_mainPluginWatcher.Created += OnMainPluginFileChanged;
			_mainPluginWatcher.Deleted += OnMainPluginFileChanged;
			_mainPluginWatcher.Renamed += OnMainPluginFileChanged;
			_mainPluginWatcher.Changed += OnMainPluginFileChanged;
		}
	}

	private void RestartMainPluginWatcher()
	{
		_mainPluginWatcher?.Dispose();
		_mainPluginWatcher = null;
		StartMainPluginWatcher();
	}

	private void OnMainPluginFileChanged(object sender, FileSystemEventArgs e)
	{
		base.DispatcherQueue.TryEnqueue(delegate
		{
			ViewModel.RefreshPluginStates();
			if (!ViewModel.IsMainPluginDllMissing())
			{
				_hasShownMainPluginMissingWarning = false;
			}
			else
			{
				ShowMainPluginMissingWarningIfNeeded();
			}
		});
	}

	private void ShowMainPluginMissingWarningIfNeeded()
	{
		if (!ViewModel.HasLocalMainConfiguration && !_hasShownMainPluginMissingWarning && ViewModel.IsMainPluginDllMissing())
		{
			_hasShownMainPluginMissingWarning = true;
			bool isLightweightMode = ViewModel.IsLightweightMode;
			WeakReferenceMessenger.Default.Send(new NotificationMessage(isLightweightMode ? "LightweightMode_LiteMissing_Title".GetLocalized() : "Plugin_MainMissing_Title".GetLocalized(), isLightweightMode ? "LightweightMode_LiteMissing_Content".GetLocalized() : "Plugin_MainMissing_Content".GetLocalized(), NotificationType.Error, 6000));
		}
	}

	private async void OnDownloadPluginClick(object sender, RoutedEventArgs e)
	{
		if (ViewModel.IsLightweightMode)
		{
			WeakReferenceMessenger.Default.Send(new NotificationMessage("AdminWarningTitle".GetLocalized(), "LightweightMode_BlockMainInstall".GetLocalized(), NotificationType.Warning));
			return;
		}
		string proxyUrl = "offline://cdn/dll/FuFuPlugin.zip";
		await DownloadAndInstallPluginAsync(proxyUrl);
	}

	private async Task DownloadAndInstallPluginAsync(string proxyUrl)
	{
		string installBlockReason = App.GetService<LightweightPluginService>().GetInstallBlockReason("FuFuPlugin", null);
		if (installBlockReason != null)
		{
			WeakReferenceMessenger.Default.Send(new NotificationMessage("AdminWarningTitle".GetLocalized(), installBlockReason, NotificationType.Warning));
			return;
		}
		string text = FileLockHelper.FindLockedFileInDirectory(LightweightPluginService.MainPluginDir);
		if (text == null)
		{
			string text2 = proxyUrl.Split('/').Last();
			if (text2.Contains("?"))
			{
				text2 = text2.Split('?')[0];
			}
			if (string.IsNullOrEmpty(text2) || !text2.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
			{
				text2 = "FuFuPlugin.zip";
			}
			string rawGithubUrl = proxyUrl.Replace("https://gh-proxy.org/", "");
			if (rawGithubUrl.Contains("github.com") && rawGithubUrl.Contains("/blob/") && !rawGithubUrl.Contains("?raw=true"))
			{
				rawGithubUrl += "?raw=true";
			}
			string tempPath = System.IO.Path.Combine(System.IO.Path.GetTempPath(), text2);
			string extractPath = System.IO.Path.Combine(System.IO.Path.GetTempPath(), System.IO.Path.GetFileNameWithoutExtension(text2) + "_Extract_" + Guid.NewGuid());
			string pluginsDir = System.IO.Path.Combine(AppContext.BaseDirectory, "Plugins");
			if (!Directory.Exists(pluginsDir))
			{
				Directory.CreateDirectory(pluginsDir);
			}
			ProgressBar progressBar = new ProgressBar
			{
				Minimum = 0.0,
				Maximum = 100.0,
				Value = 0.0,
				Height = 20.0,
				Margin = new Thickness(0.0, 10.0, 0.0, 0.0)
			};
			TextBlock statusText = new TextBlock
			{
				Text = "Plugin_Download_Connecting".GetLocalized(),
				HorizontalAlignment = HorizontalAlignment.Center
			};
			StackPanel stackPanel = new StackPanel();
			stackPanel.Children.Add(statusText);
			stackPanel.Children.Add(progressBar);
			ContentDialog progressDialog = new ContentDialog
			{
				Title = "Plugin_Download_Title".GetLocalized(),
				Content = stackPanel,
				XamlRoot = base.XamlRoot
			};
			progressDialog.ShowAsync();
			try
			{
				try
				{
					if (File.Exists(tempPath))
					{
						File.Delete(tempPath);
					}
					using (HttpClient client = new HttpClient
					{
						Timeout = TimeSpan.FromMinutes(5.0)
					})
					{
						bool usedFallback = false;
						HttpResponseMessage response;
						try
						{
							response = await client.GetAsync(proxyUrl, HttpCompletionOption.ResponseHeadersRead);
							if (!response.IsSuccessStatusCode)
							{
								throw new Exception("Plugin_Download_MainLineFailed".GetLocalized());
							}
						}
						catch
						{
							statusText.Text = "Plugin_Download_Fallback".GetLocalized();
							usedFallback = true;
							response = await client.GetAsync(rawGithubUrl, HttpCompletionOption.ResponseHeadersRead);
							if (!response.IsSuccessStatusCode)
							{
								throw new Exception(string.Format("Plugin_Download_HttpFailed_Format".GetLocalized(), response.StatusCode));
							}
						}
						using (response)
						{
							long totalBytes = response.Content.Headers.ContentLength ?? (-1);
							long totalRead = 0L;
							byte[] buffer = new byte[8192];
							using Stream stream = await response.Content.ReadAsStreamAsync();
							using FileStream fileStream = new FileStream(tempPath, FileMode.Create, FileAccess.Write, FileShare.None, 8192, useAsync: true);
							while (true)
							{
								int num2;
								int num = (num2 = await stream.ReadAsync(buffer, 0, buffer.Length));
								if (num2 <= 0)
								{
									break;
								}
								await fileStream.WriteAsync(buffer, 0, num);
								totalRead += num;
								if (totalBytes != -1)
								{
									progressBar.Value = Math.Round((double)totalRead / (double)totalBytes * 100.0, 0);
									string arg = (usedFallback ? "Plugin_Download_BackupLine".GetLocalized() : "Plugin_Download_MainLine".GetLocalized());
									statusText.Text = string.Format("Plugin_Download_Progress_Format".GetLocalized(), arg, progressBar.Value);
								}
							}
						}
					}
					statusText.Text = "Plugin_Download_Extracting".GetLocalized();
					progressBar.IsIndeterminate = true;
					if (Directory.Exists(extractPath))
					{
						Directory.Delete(extractPath, recursive: true);
					}
					Directory.CreateDirectory(extractPath);
					await Task.Run(delegate
					{
						ZipFile.ExtractToDirectory(tempPath, extractPath);
					});
					string path = "FuFuPlugin";
					string finalDestDir = System.IO.Path.Combine(pluginsDir, path);
					string[] directories = Directory.GetDirectories(extractPath);
					string sourceDirToMove = ((directories.Length == 1 && Directory.GetFiles(extractPath).Length == 0) ? directories[0] : extractPath);
					if (Directory.Exists(finalDestDir))
					{
						Directory.Delete(finalDestDir, recursive: true);
					}
					await Task.Run(delegate
					{
						MoveDirectorySafe(sourceDirToMove, finalDestDir);
					});
					progressDialog.Hide();
					ViewModel.LoadConfiguration();
					WeakReferenceMessenger.Default.Send(new NotificationMessage("Success".GetLocalized(), "Plugin_Download_Success".GetLocalized(), NotificationType.Success));
					ViewModel.RefreshPluginStates();
				}
				catch (Exception ex)
				{
					progressDialog.Hide();
					string text3 = FileLockHelper.FindLockedFileInDirectory(LightweightPluginService.MainPluginDir);
					if (text3 != null)
					{
						await ShowLockedFileDialogAsync(text3);
						return;
					}
					if (await new ContentDialog
					{
						Title = "ErrorTitle".GetLocalized(),
						Content = string.Format("Plugin_Download_Fail_Content_Format".GetLocalized(), ex.Message),
						PrimaryButtonText = "Plugin_Download_Manual".GetLocalized(),
						CloseButtonText = "CloseBtn".GetLocalized(),
						XamlRoot = base.XamlRoot
					}.ShowAsync() == ContentDialogResult.Primary)
					{
						await Launcher.LaunchUriAsync(new Uri(rawGithubUrl));
					}
				}
				return;
			}
			finally
			{
				if (File.Exists(tempPath))
				{
					File.Delete(tempPath);
				}
				if (Directory.Exists(extractPath))
				{
					Directory.Delete(extractPath, recursive: true);
				}
			}
		}
		await ShowLockedFileDialogAsync(text);
	}

	private void OnSettingHelpOpened(object sender, object e)
	{
		if (!(sender is Flyout { Content: Grid { Tag: PluginSettingItem tag } content }) || !(content.FindName("HelpImage") is Image image))
		{
			return;
		}
		image.Visibility = Visibility.Visible;
		if (content.FindName("ErrorText") is TextBlock textBlock)
		{
			textBlock.Visibility = Visibility.Collapsed;
		}
		ImageSource helpImageSource = tag.HelpImageSource;
		if (content.FindName("LoadingRing") is ProgressRing progressRing)
		{
			progressRing.IsActive = helpImageSource != null;
			progressRing.Visibility = ((!(helpImageSource != null)) ? Visibility.Collapsed : Visibility.Visible);
		}
		image.Source = helpImageSource;
		if (helpImageSource == null)
		{
			image.Visibility = Visibility.Collapsed;
			if (content.FindName("ErrorText") is TextBlock textBlock2)
			{
				textBlock2.Visibility = Visibility.Visible;
			}
		}
	}

	private void OnSettingHelpClosed(object sender, object e)
	{
		if (sender is Flyout { Content: Grid content })
		{
			if (content.FindName("HelpImage") is Image image)
			{
				image.Source = null;
			}
			if (content.FindName("LoadingRing") is ProgressRing progressRing)
			{
				progressRing.IsActive = false;
			}
		}
	}

	private void HelpImage_ImageOpened(object sender, RoutedEventArgs e)
	{
		if (sender is Image { Parent: Grid parent } && parent.FindName("LoadingRing") is ProgressRing progressRing)
		{
			progressRing.IsActive = false;
			progressRing.Visibility = Visibility.Collapsed;
		}
	}

	private void HelpImage_ImageFailed(object sender, ExceptionRoutedEventArgs e)
	{
		if (sender is Image { Parent: Grid parent } image)
		{
			image.Visibility = Visibility.Collapsed;
			if (parent.FindName("LoadingRing") is ProgressRing progressRing)
			{
				progressRing.IsActive = false;
				progressRing.Visibility = Visibility.Collapsed;
			}
			if (parent.FindName("ErrorText") is TextBlock textBlock)
			{
				textBlock.Visibility = Visibility.Visible;
			}
		}
	}

	private async Task AnimateSettingPinAsync(IReadOnlyCollection<PluginSettingItem> items, bool pinned, bool clearSelection = false)
	{
		if (!base.IsLoaded || !_settingEntrancePresentationActive || !ViewModel.IsConfigurationReady || (items.Count == 1 && !clearSelection && _settingPinAnimationItems.Contains(items.First())))
		{
			return;
		}
		PluginSettingItem[] requested = items.Distinct().ToArray();
		Action commit = ViewModel.PrepareSettingsPinChange((IReadOnlyCollection<PluginSettingItem>)(object)requested, pinned, clearSelection);
		if (commit == null)
		{
			return;
		}
		while (true)
		{
			TaskCompletionSource<bool> settingPinAnimationCompletion = _settingPinAnimationCompletion;
			if (settingPinAnimationCompletion == null)
			{
				break;
			}
			await settingPinAnimationCompletion.Task;
		}
		if (!base.IsLoaded || !_settingEntrancePresentationActive || !ViewModel.IsConfigurationReady)
		{
			return;
		}
		PluginSettingItem[] array = requested.Where((PluginSettingItem item) => item.IsPinned == pinned && ((!pinned) ? ViewModel.PinnedSettings.Contains(item) : ViewModel.Settings.Contains(item))).ToArray();
		if (array.Length == 0 || !_settingEntranceAnimationsEnabled)
		{
			commit();
			return;
		}
		CancellationTokenSource cancellation = new CancellationTokenSource();
		CancellationToken token = cancellation.Token;
		TaskCompletionSource<bool> completion = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
		_settingPinAnimationCancellation = cancellation;
		_settingPinAnimationCompletion = completion;
		_settingPinAnimationItems.UnionWith(array);
		_settingPinRevealStarted = false;
		bool committed = false;
		try
		{
			ResetSettingsSelection();
			RestoreSettingTransitionVisuals();
			Dictionary<PluginSettingItem, (GridViewItem Container, Vector3 Position)> outgoing = CaptureSettingPinLayout();
			Compositor compositor = ElementCompositionPreview.GetElementVisual(SettingsGrid).Compositor;
			await RunSettingsAnimationBatchAsync(compositor, delegate
			{
				int num = 0;
				foreach (KeyValuePair<PluginSettingItem, (GridViewItem, Vector3)> item in outgoing)
				{
					if (_settingPinAnimationItems.Contains(item.Key))
					{
						StartSettingPinFade(GetSettingTransitionVisual(item.Value.Item1, item.Key), fadeIn: false);
						num++;
					}
				}
				return num;
			}, token);
			token.ThrowIfCancellationRequested();
			Dictionary<PluginSettingItem, (GridViewItem Container, Vector3 Position)> previousLayout = CaptureSettingPinLayout();
			commit();
			committed = true;
			SettingsGrid.UpdateLayout();
			token.ThrowIfCancellationRequested();
			_settingPinRevealStarted = true;
			Dictionary<PluginSettingItem, (GridViewItem Container, Vector3 Position)> currentLayout = CaptureSettingPinLayout();
			await RunSettingsAnimationBatchAsync(compositor, delegate
			{
				int num = 0;
				foreach (KeyValuePair<PluginSettingItem, (GridViewItem, Vector3)> item2 in currentLayout)
				{
					if (_settingPinAnimationItems.Contains(item2.Key) || !previousLayout.TryGetValue(item2.Key, out (GridViewItem, Vector3) value))
					{
						StartSettingPinFade(GetSettingTransitionVisual(item2.Value.Item1, item2.Key), fadeIn: true);
					}
					else
					{
						Vector3 offset = value.Item2 - item2.Value.Item2;
						if (offset.LengthSquared() < 0.25f)
						{
							continue;
						}
						StartSettingPinReposition(GetSettingTransitionVisual(item2.Value.Item1, item2.Key), offset);
					}
					num++;
				}
				return num;
			}, token);
		}
		catch (OperationCanceledException) when (token.IsCancellationRequested)
		{
		}
		catch (Exception)
		{
			_settingEntranceAnimationsEnabled = false;
			if (!committed && !token.IsCancellationRequested && _settingPinAnimationCancellation == cancellation)
			{
				commit();
			}
		}
		finally
		{
			try
			{
				if (_settingPinAnimationCancellation == cancellation)
				{
					_settingPinAnimationCancellation = null;
					_settingPinAnimationCompletion = null;
					_settingPinAnimationItems.Clear();
					_settingPinRevealStarted = false;
					RestoreSettingTransitionVisuals();
					if (base.IsLoaded && ViewModel.IsConfigurationReady)
					{
						CacheMarqueeTargets();
						UpdateBatchBarPosition();
					}
				}
			}
			catch (Exception)
			{
			}
			finally
			{
				cancellation.Dispose();
				completion.TrySetResult(result: true);
			}
		}
	}

	private void CancelSettingPinAnimations()
	{
		CancellationTokenSource? settingPinAnimationCancellation = _settingPinAnimationCancellation;
		_settingPinAnimationCancellation = null;
		_settingPinAnimationCompletion = null;
		_settingPinAnimationItems.Clear();
		_settingPinRevealStarted = false;
		settingPinAnimationCancellation?.Cancel();
	}

	private void HoldSettingPinContainer(UIElement container, PluginSettingItem item)
	{
		if (_settingPinRevealStarted || !_settingPinAnimationItems.Contains(item))
		{
			return;
		}
		try
		{
			GetSettingTransitionVisual(container, item).Opacity = 0f;
		}
		catch (Exception)
		{
			_settingEntranceAnimationsEnabled = false;
		}
	}

	private Dictionary<PluginSettingItem, (GridViewItem Container, Vector3 Position)> CaptureSettingPinLayout()
	{
		Dictionary<PluginSettingItem, (GridViewItem, Vector3)> dictionary = new Dictionary<PluginSettingItem, (GridViewItem, Vector3)>();
		foreach (GridViewItem item in EnumerateRealizedSettingContainers())
		{
			if (item.Content is PluginSettingItem key && !(item.ActualWidth <= 0.0) && !(item.ActualHeight <= 0.0))
			{
				Point point = item.TransformToVisual(SettingsGrid).TransformPoint(new Point(0f, 0f));
				if (double.IsFinite(point.X) && double.IsFinite(point.Y))
				{
					dictionary[key] = (item, new Vector3((float)point.X, (float)point.Y, 0f));
				}
			}
		}
		return dictionary;
	}

	private IEnumerable<GridViewItem> EnumerateRealizedSettingContainers()
	{
		DependencyObject itemsPanelRoot = SettingsGrid.ItemsPanelRoot;
		if ((object)itemsPanelRoot == null)
		{
			yield break;
		}
		Stack<DependencyObject> elements = new Stack<DependencyObject>();
		elements.Push(itemsPanelRoot);
		while (elements.Count > 0)
		{
			DependencyObject dependencyObject = elements.Pop();
			if (dependencyObject is GridViewItem gridViewItem)
			{
				yield return gridViewItem;
				continue;
			}
			for (int i = 0; i < VisualTreeHelper.GetChildrenCount(dependencyObject); i++)
			{
				elements.Push(VisualTreeHelper.GetChild(dependencyObject, i));
			}
		}
	}

	private static void StartSettingPinFade(Visual visual, bool fadeIn)
	{
		Compositor compositor = visual.Compositor;
		using CubicBezierEasingFunction easingFunction = compositor.CreateCubicBezierEasingFunction(new Vector2(0.2f, 0f), new Vector2(0.2f, 1f));
		using ScalarKeyFrameAnimation scalarKeyFrameAnimation = compositor.CreateScalarKeyFrameAnimation();
		scalarKeyFrameAnimation.InsertKeyFrame(0f, (!fadeIn) ? 1 : 0);
		scalarKeyFrameAnimation.InsertKeyFrame(1f, fadeIn ? 1 : 0, easingFunction);
		scalarKeyFrameAnimation.Duration = TimeSpan.FromMilliseconds(fadeIn ? 220 : 120);
		scalarKeyFrameAnimation.StopBehavior = AnimationStopBehavior.SetToFinalValue;
		visual.Opacity = (fadeIn ? 1 : 0);
		visual.StartAnimation("Opacity", scalarKeyFrameAnimation);
	}

	private static void StartSettingPinReposition(Visual visual, Vector3 offset)
	{
		Compositor compositor = visual.Compositor;
		using CubicBezierEasingFunction easingFunction = compositor.CreateCubicBezierEasingFunction(new Vector2(0.16f, 1f), new Vector2(0.3f, 1f));
		using Vector3KeyFrameAnimation vector3KeyFrameAnimation = compositor.CreateVector3KeyFrameAnimation();
		vector3KeyFrameAnimation.InsertKeyFrame(0f, offset);
		vector3KeyFrameAnimation.InsertKeyFrame(1f, Vector3.Zero, easingFunction);
		vector3KeyFrameAnimation.Duration = TimeSpan.FromMilliseconds(280.0);
		vector3KeyFrameAnimation.StopBehavior = AnimationStopBehavior.SetToFinalValue;
		visual.Properties.InsertVector3("Translation", Vector3.Zero);
		visual.Properties.StartAnimation("Translation", vector3KeyFrameAnimation);
	}

	private static async Task RunSettingsAnimationBatchAsync(Compositor compositor, Func<int> animations, CancellationToken token)
	{
		token.ThrowIfCancellationRequested();
		TaskCompletionSource<bool> completion = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
		using (CompositionScopedBatch batch = compositor.CreateScopedBatch(CompositionBatchTypes.Animation))
		{
			batch.Completed += OnCompleted;
			try
			{
				int num = animations();
				batch.End();
				if (num == 0)
				{
					return;
				}
				try
				{
					await completion.Task.WaitAsync(TimeSpan.FromMilliseconds(800.0), token);
				}
				catch (TimeoutException)
				{
				}
			}
			finally
			{
				if (!batch.IsEnded)
				{
					batch.End();
				}
				batch.Completed -= OnCompleted;
			}
		}
		void OnCompleted(object? sender, CompositionBatchCompletedEventArgs args)
		{
			completion.TrySetResult(result: true);
		}
	}

	private void OnOpenSponsorWindowClick(object sender, RoutedEventArgs e)
	{
		SponsorWindow sponsorWindow = new SponsorWindow();
		WindowId windowIdFromWindow = Win32Interop.GetWindowIdFromWindow(WindowNative.GetWindowHandle(sponsorWindow));
		AppWindow fromWindowId = AppWindow.GetFromWindowId(windowIdFromWindow);
		if (fromWindowId != null)
		{
			string text = System.IO.Path.Combine(AppContext.BaseDirectory, "Assets/WindowIcon.ico");
			if (File.Exists(text))
			{
				fromWindowId.SetIcon(text);
			}
			SizeInt32 size = new SizeInt32(640, 520);
			fromWindowId.Resize(size);
			DisplayArea fromWindowId2 = DisplayArea.GetFromWindowId(windowIdFromWindow, DisplayAreaFallback.Primary);
			if (fromWindowId2 != null)
			{
				int x = (fromWindowId2.WorkArea.Width - size.Width) / 2;
				int y = (fromWindowId2.WorkArea.Height - size.Height) / 2;
				fromWindowId.Move(new PointInt32(x, y));
			}
			OverlappedPresenter overlappedPresenter = fromWindowId.Presenter as OverlappedPresenter;
			if (overlappedPresenter != null)
			{
				overlappedPresenter.IsMaximizable = false;
				overlappedPresenter.IsResizable = false;
			}
		}
		sponsorWindow.Activate();
	}

	private void OnFeedbackClick(object sender, RoutedEventArgs e)
	{
		if (_feedbackWindow == null)
		{
			_feedbackWindow = new FeedbackWindow();
			_feedbackWindow.Closed += delegate
			{
				_feedbackWindow = null;
			};
		}
		_feedbackWindow.Activate();
	}

	private void OnPullRequestsClick(object sender, RoutedEventArgs e)
	{
		if (_prWindow == null)
		{
			_prWindow = new Window();
			_prWindow.Title = "PR_Window_Title".GetLocalized();
			_prWindow.Closed += delegate
			{
				_prWindow = null;
			};
			_prWindow.SystemBackdrop = new MicaBackdrop();
			_prWindow.ExtendsContentIntoTitleBar = true;
			AppWindow.GetFromWindowId(Win32Interop.GetWindowIdFromWindow(WindowNative.GetWindowHandle(_prWindow))).Resize(new SizeInt32(600, 450));
			Grid grid = new Grid
			{
				Height = 32.0
			};
			TextBlock item = new TextBlock
			{
				Text = "PR_Window_Title".GetLocalized(),
				VerticalAlignment = VerticalAlignment.Center,
				Margin = new Thickness(16.0, 0.0, 0.0, 0.0),
				FontSize = 12.0
			};
			grid.Children.Add(item);
			StackPanel stackPanel = new StackPanel
			{
				Padding = new Thickness(24.0, 16.0, 24.0, 24.0),
				Spacing = 16.0
			};
			TextBlock item2 = new TextBlock
			{
				Text = "PR_Description".GetLocalized(),
				TextWrapping = TextWrapping.Wrap
			};
			Button button = new Button
			{
				Content = "PR_GitHubButton".GetLocalized(),
				HorizontalAlignment = HorizontalAlignment.Left
			};
			button.Click += async delegate
			{
				await Launcher.LaunchUriAsync(new Uri("https://github.com/FufuLauncher/FufuLauncher/pulls"));
			};
			stackPanel.Children.Add(item2);
			stackPanel.Children.Add(button);
			Grid grid2 = new Grid();
			grid2.RowDefinitions.Add(new RowDefinition
			{
				Height = new GridLength(1.0, GridUnitType.Auto)
			});
			grid2.RowDefinitions.Add(new RowDefinition
			{
				Height = new GridLength(1.0, GridUnitType.Star)
			});
			Grid.SetRow(grid, 0);
			Grid.SetRow(stackPanel, 1);
			grid2.Children.Add(grid);
			grid2.Children.Add(stackPanel);
			_prWindow.Content = grid2;
			_prWindow.SetTitleBar(grid);
		}
		_prWindow.Activate();
	}

	private async void OnSwitchPresetClick(object sender, RoutedEventArgs e)
	{
		if (!(sender is FrameworkElement { DataContext: var dataContext }) || !(dataContext is PresetModel preset))
		{
			return;
		}
		if (preset.IsLocked)
		{
			string presetLockReason = ViewModel.GetPresetLockReason(preset);
			if (await new ContentDialog
			{
				Title = "Preset_Locked_Title".GetLocalized(),
				Content = string.Format("Preset_Locked_Content_Format".GetLocalized(), presetLockReason),
				PrimaryButtonText = "Preset_Locked_Continue".GetLocalized(),
				CloseButtonText = "CancelBtn".GetLocalized(),
				DefaultButton = ContentDialogButton.Close,
				XamlRoot = base.XamlRoot
			}.ShowAsync() == ContentDialogResult.Primary)
			{
				ViewModel.ForceUnlockAndSwitchPreset(preset);
			}
		}
		else
		{
			ViewModel.SwitchPreset(preset);
		}
	}

	private async void OnCreateNewPresetClick(object sender, RoutedEventArgs e)
	{
		TextBox inputTextBox = new TextBox
		{
			PlaceholderText = "Preset_Create_Placeholder".GetLocalized()
		};
		if (await new ContentDialog
		{
			Title = "Preset_Create_Title".GetLocalized(),
			Content = inputTextBox,
			PrimaryButtonText = "LanguageSelection_Confirm".GetLocalized(),
			CloseButtonText = "CancelBtn".GetLocalized(),
			XamlRoot = base.XamlRoot
		}.ShowAsync() == ContentDialogResult.Primary && !string.IsNullOrWhiteSpace(inputTextBox.Text))
		{
			Dictionary<string, Dictionary<string, string>> dictionary = ViewModel.CurrentPreset?.ConfigData;
			string hash = ViewModel.CurrentPreset?.DllHash ?? "";
			if (dictionary != null)
			{
				PresetModel targetPreset = ViewModel.CreateNewPreset(inputTextBox.Text.Trim(), dictionary, hash);
				ViewModel.SwitchPreset(targetPreset);
			}
		}
	}

	private async void OnRenamePresetClick(object sender, RoutedEventArgs e)
	{
		if (!(sender is MenuFlyoutItem { Tag: var tag }))
		{
			return;
		}
		PresetModel preset = tag as PresetModel;
		if (preset != null)
		{
			TextBox inputTextBox = new TextBox
			{
				Text = preset.Name,
				PlaceholderText = "Preset_Create_Placeholder".GetLocalized(),
				AcceptsReturn = false
			};
			ContentDialog dialog = new ContentDialog
			{
				Title = "Preset_Rename".GetLocalized(),
				Content = inputTextBox,
				PrimaryButtonText = "LanguageSelection_Confirm".GetLocalized(),
				CloseButtonText = "CancelBtn".GetLocalized(),
				DefaultButton = ContentDialogButton.Primary,
				IsPrimaryButtonEnabled = !string.IsNullOrWhiteSpace(inputTextBox.Text),
				XamlRoot = base.XamlRoot
			};
			inputTextBox.TextChanged += delegate
			{
				dialog.IsPrimaryButtonEnabled = !string.IsNullOrWhiteSpace(inputTextBox.Text);
			};
			dialog.Opened += delegate
			{
				inputTextBox.Focus(FocusState.Programmatic);
				inputTextBox.SelectAll();
			};
			dialog.PrimaryButtonClick += delegate(ContentDialog _, ContentDialogButtonClickEventArgs args)
			{
				args.Cancel = !ViewModel.RenamePreset(preset, inputTextBox.Text);
			};
			await dialog.ShowAsync();
		}
	}

	private async void OnDeletePresetClick(object sender, RoutedEventArgs e)
	{
		if (sender is FrameworkElement { DataContext: var dataContext } && dataContext is PresetModel preset && await new ContentDialog
		{
			Title = "AdminWarningTitle".GetLocalized(),
			Content = string.Format("Preset_Delete_Confirm_Format".GetLocalized(), preset.Name),
			PrimaryButtonText = "Preset_Delete_ConfirmBtn".GetLocalized(),
			CloseButtonText = "CancelBtn".GetLocalized(),
			DefaultButton = ContentDialogButton.Close,
			XamlRoot = base.XamlRoot
		}.ShowAsync() == ContentDialogResult.Primary)
		{
			ViewModel.DeletePreset(preset);
		}
	}

	private async void OnResetAllPresetsClick(object sender, RoutedEventArgs e)
	{
		if (!ViewModel.HasLocalMainConfiguration || !ViewModel.IsSettingsInteractable || await new ContentDialog
		{
			Title = "恢复本地默认值",
			Content = "将从本地配置创建并切换到新预设。现有预设不会删除。",
			PrimaryButtonText = "恢复",
			CloseButtonText = "取消",
			DefaultButton = ContentDialogButton.Close,
			XamlRoot = base.XamlRoot
		}.ShowAsync() != ContentDialogResult.Primary)
		{
			return;
		}
		try
		{
			ViewModel.RestoreLocalDefaults();
		}
		catch (Exception ex)
		{
			await new ContentDialog
			{
				Title = "本地配置无法读取",
				Content = ex.Message,
				CloseButtonText = "关闭",
				XamlRoot = base.XamlRoot
			}.ShowAsync();
		}
	}

	private void OnQuickFpsConfigurationFlyoutOpening(object sender, object e)
	{
		if (sender is Flyout flyout)
		{
			Flyout flyout2 = flyout;
			if ((object)flyout2.Content == null)
			{
				UIElement uIElement = (flyout2.Content = new QuickFpsConfigurationPanel());
			}
			if (flyout.Content is QuickFpsConfigurationPanel quickFpsConfigurationPanel && !(base.XamlRoot == null))
			{
				quickFpsConfigurationPanel.Width = Math.Min(820.0, Math.Max(240.0, base.XamlRoot.Size.Width - 80.0));
				quickFpsConfigurationPanel.Height = Math.Min(560.0, Math.Max(180.0, base.XamlRoot.Size.Height - 100.0));
				quickFpsConfigurationPanel.Load();
			}
		}
	}

	private async void OnSettingBoolToggled(object sender, RoutedEventArgs e)
	{
		if (!(sender is ToggleSwitch { DataContext: var dataContext } toggleSwitch) || !(dataContext is PluginSettingItem item) || toggleSwitch.IsOn == item.BoolValue)
		{
			return;
		}
		bool requestedValue = toggleSwitch.IsOn;
		if (!base.IsLoaded || !ViewModel.IsSettingsInteractable || !IsCurrentSetting(item) || _settingDisableWarningDialog != null)
		{
			toggleSwitch.IsOn = item.BoolValue;
			return;
		}
		if (!requestedValue && ViewModel.RequiresSettingDisableWarning(item))
		{
			toggleSwitch.IsOn = item.BoolValue;
			if (!(await ConfirmSettingDisableAsync(new PluginSettingItem[1] { item })))
			{
				return;
			}
		}
		if (base.IsLoaded && ViewModel.IsSettingsInteractable && IsCurrentSetting(item))
		{
			item.BoolValue = requestedValue;
		}
		if (toggleSwitch.DataContext == item)
		{
			toggleSwitch.IsOn = item.BoolValue;
		}
	}

	private bool IsCurrentSetting(PluginSettingItem item)
	{
		if (!ViewModel.Settings.Contains(item))
		{
			return ViewModel.PinnedSettings.Contains(item);
		}
		return true;
	}

	private object CreateSettingDisableWarningContent(IReadOnlyList<PluginSettingItem> settings)
	{
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 12.0
		};
		foreach (PluginSettingItem setting in settings)
		{
			bool flag = ViewModel.IsPreventDetectionPopupSetting(setting);
			TextBlock textBlock = new TextBlock
			{
				Text = (flag ? string.Format("Plugin_PreventDetectionPopupDisable_Content".GetLocalized(), setting.DisplayName) : GetResinRewardDisableMessage(setting)),
				TextWrapping = TextWrapping.Wrap
			};
			if (flag)
			{
				textBlock.Foreground = new SolidColorBrush(Colors.Red);
			}
			stackPanel.Children.Add(textBlock);
		}
		if (settings.Any(ViewModel.IsResinRewardSetting))
		{
			stackPanel.Children.Add(CreateResinSkipHelpImage());
		}
		return stackPanel;
	}

	private static Image CreateResinSkipHelpImage()
	{
		return new Image
		{
			Source = new BitmapImage(new Uri("ms-appx:///Assets/HelpGifs/ResinSkip.gif")),
			MaxWidth = 400.0,
			HorizontalAlignment = HorizontalAlignment.Center,
			Stretch = Stretch.Uniform
		};
	}

	private async Task<bool> ConfirmSettingDisableAsync(IReadOnlyList<PluginSettingItem> settings)
	{
		PluginSettingItem[] warningSettings = settings.Where((PluginSettingItem item) => item.BoolValue && ViewModel.RequiresSettingDisableWarning(item)).ToArray();
		if (warningSettings.Length == 0)
		{
			return true;
		}
		if (!base.IsLoaded || base.XamlRoot == null || _settingDisableWarningDialog != null)
		{
			return false;
		}
		ContentDialog contentDialog = (_settingDisableWarningDialog = new ContentDialog
		{
			Title = (warningSettings.Any(ViewModel.IsPreventDetectionPopupSetting) ? "Plugin_PreventDetectionPopupDisable_Title".GetLocalized() : "Plugin_ResinRewardDisable_Title".GetLocalized()),
			Content = CreateSettingDisableWarningContent(warningSettings),
			PrimaryButtonText = "Plugin_ResinRewardDisable_Confirm".GetLocalized(),
			CloseButtonText = "CancelBtn".GetLocalized(),
			DefaultButton = ContentDialogButton.Close,
			XamlRoot = base.XamlRoot
		});
		try
		{
			if (await contentDialog.ShowAsync() != ContentDialogResult.Primary || !base.IsLoaded || !ViewModel.IsSettingsInteractable || !settings.All(IsCurrentSetting))
			{
				return false;
			}
			ViewModel.ConfirmSettingDisables(warningSettings);
			return true;
		}
		catch (Exception ex)
		{
			WeakReferenceMessenger.Default.Send(new NotificationMessage("ErrorTitle".GetLocalized(), string.Format("Err_OperationFailed_Format".GetLocalized(), ex.Message), NotificationType.Error, 6000));
			return false;
		}
		finally
		{
			_settingDisableWarningDialog = null;
		}
	}

	private static string GetResinRewardDisableMessage(PluginSettingItem item)
	{
		string text = item.DisplayName;
		if (text.StartsWith("使用", StringComparison.Ordinal))
		{
			int num = text.IndexOf("领取奖励", "使用".Length, StringComparison.Ordinal);
			if (num > "使用".Length)
			{
				string text2 = text;
				int length = "使用".Length;
				text = text2.Substring(length, num - length).Trim();
			}
		}
		return string.Format("Plugin_ResinRewardDisable_Content".GetLocalized(), text);
	}

	private void OnSettingsPointerPressed(object sender, PointerRoutedEventArgs e)
	{
		if (ViewModel.IsSettingsInteractable && _settingPinAnimationCancellation == null)
		{
			DependencyObject source = e.OriginalSource as DependencyObject;
			if (!IsInteractiveElement(source) && !IsWithinElement(source, BatchActionBar))
			{
				_isMarqueeActive = true;
				_isMarqueeDragged = false;
				_marqueeStart = e.GetCurrentPoint(SelectionCanvas).Position;
				CacheMarqueeTargets();
				(sender as UIElement)?.CapturePointer(e.Pointer);
			}
		}
	}

	private void OnSettingsPointerMoved(object sender, PointerRoutedEventArgs e)
	{
		if (_isMarqueeActive)
		{
			Point position = e.GetCurrentPoint(SelectionCanvas).Position;
			if (!_isMarqueeDragged && (Math.Abs(position.X - _marqueeStart.X) > 4.0 || Math.Abs(position.Y - _marqueeStart.Y) > 4.0))
			{
				_isMarqueeDragged = true;
				SelectionRectangle.Visibility = Visibility.Visible;
				SelectionRectFadeIn.Begin();
			}
			if (_isMarqueeDragged)
			{
				Rect rect = UpdateMarquee(position);
				ApplyMarqueeSelection(rect);
			}
		}
	}

	private void OnSettingsPointerReleased(object sender, PointerRoutedEventArgs e)
	{
		if (_isMarqueeActive)
		{
			if (_isMarqueeDragged)
			{
				ApplyMarqueeSelection(UpdateMarquee(e.GetCurrentPoint(SelectionCanvas).Position));
				ViewModel.NotifySelectionChanged();
				e.Handled = true;
			}
			else
			{
				ViewModel.ClearSelection();
			}
			(sender as UIElement)?.ReleasePointerCapture(e.Pointer);
			EndMarquee();
		}
	}

	private void OnSettingsPointerCaptureLost(object sender, PointerRoutedEventArgs e)
	{
		if (_isMarqueeActive)
		{
			ViewModel.NotifySelectionChanged();
			EndMarquee();
		}
	}

	private void ResetSettingsSelection()
	{
		_isMarqueeActive = false;
		_isMarqueeDragged = false;
		_marqueeTargets.Clear();
		SettingsContent.ReleasePointerCaptures();
		SelectionRectFadeIn.Stop();
		SelectionRectFadeOut.Stop();
		SelectionRectangle.Visibility = Visibility.Collapsed;
		BatchActionBarFadeIn.Stop();
		BatchActionBarFadeOut.Stop();
		BatchActionBar.Visibility = Visibility.Collapsed;
		_isBatchBarShown = false;
	}

	private void EndMarquee()
	{
		_isMarqueeActive = false;
		_isMarqueeDragged = false;
		if (SelectionRectangle.Visibility == Visibility.Visible)
		{
			SelectionRectFadeOut.Begin();
		}
	}

	private void SelectionRectFadeOut_Completed(object sender, object e)
	{
		if (!_isMarqueeDragged)
		{
			SelectionRectangle.Visibility = Visibility.Collapsed;
			SelectionRectangle.Width = 0.0;
			SelectionRectangle.Height = 0.0;
			Canvas.SetLeft(SelectionRectangle, 0.0);
			Canvas.SetTop(SelectionRectangle, 0.0);
		}
	}

	private Rect UpdateMarquee(Point current)
	{
		double num = Math.Min(_marqueeStart.X, current.X);
		double num2 = Math.Min(_marqueeStart.Y, current.Y);
		double width = Math.Abs(current.X - _marqueeStart.X);
		double height = Math.Abs(current.Y - _marqueeStart.Y);
		Canvas.SetLeft(SelectionRectangle, num);
		Canvas.SetTop(SelectionRectangle, num2);
		SelectionRectangle.Width = width;
		SelectionRectangle.Height = height;
		return new Rect(num, num2, width, height);
	}

	private void CacheMarqueeTargets()
	{
		_marqueeTargets.Clear();
		foreach (GridViewItem item3 in EnumerateRealizedSettingContainers())
		{
			if (item3.Content is PluginSettingItem item && item3.ActualWidth > 0.0 && item3.ActualHeight > 0.0)
			{
				Rect item2 = item3.TransformToVisual(SelectionCanvas).TransformBounds(new Rect(0.0, 0.0, item3.ActualWidth, item3.ActualHeight));
				_marqueeTargets.Add((item, item2));
			}
		}
	}

	private void ApplyMarqueeSelection(Rect rect)
	{
		foreach (var marqueeTarget in _marqueeTargets)
		{
			PluginSettingItem item = marqueeTarget.Item;
			Rect item2 = marqueeTarget.Bounds;
			item.IsSelected = IntersectsWith(rect, item2);
		}
		UpdateBatchBarPosition();
	}

	private void UpdateBatchBarPosition()
	{
		UpdateBatchBarVisibility();
		if (ViewModel.SelectionBarVisibility != Visibility.Visible)
		{
			return;
		}
		double num = double.MaxValue;
		double num2 = double.MaxValue;
		bool flag = false;
		foreach (var (pluginSettingItem, rect) in _marqueeTargets)
		{
			if (pluginSettingItem.IsSelected)
			{
				flag = true;
				if (rect.X < num)
				{
					num = rect.X;
				}
				if (rect.Y < num2)
				{
					num2 = rect.Y;
				}
			}
		}
		if (flag)
		{
			BatchActionBar.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
			double width = BatchActionBar.DesiredSize.Width;
			double height = BatchActionBar.DesiredSize.Height;
			double max = Math.Max(0.0, SelectionCanvas.ActualWidth - width);
			double max2 = Math.Max(0.0, SelectionCanvas.ActualHeight - height);
			Canvas.SetLeft(BatchActionBar, Math.Clamp(num, 0.0, max));
			Canvas.SetTop(BatchActionBar, Math.Clamp(num2 - height - 6.0, 0.0, max2));
		}
	}

	private void UpdateBatchBarVisibility()
	{
		bool flag = ViewModel.SelectionBarVisibility == Visibility.Visible;
		if (flag != _isBatchBarShown)
		{
			_isBatchBarShown = flag;
			if (flag)
			{
				BatchActionBar.Visibility = Visibility.Visible;
				BatchActionBarFadeIn.Begin();
			}
			else
			{
				BatchActionBarFadeOut.Begin();
			}
		}
	}

	private void BatchActionBarFadeOut_Completed(object sender, object e)
	{
		if (!_isBatchBarShown)
		{
			BatchActionBar.Visibility = Visibility.Collapsed;
		}
	}

	private static bool IntersectsWith(Rect a, Rect b)
	{
		if (a.X < b.X + b.Width && b.X < a.X + a.Width && a.Y < b.Y + b.Height)
		{
			return b.Y < a.Y + a.Height;
		}
		return false;
	}

	private static bool IsInteractiveElement(DependencyObject? source)
	{
		while (source != null)
		{
			if ((source is Button || source is ToggleSwitch || source is CheckBox || source is RadioButton || source is ComboBox || source is NumberBox || source is TextBox || source is Slider || source is ScrollBar || source is Thumb) ? true : false)
			{
				return true;
			}
			source = VisualTreeHelper.GetParent(source);
		}
		return false;
	}

	private static bool IsWithinElement(DependencyObject? source, DependencyObject ancestor)
	{
		while (source != null)
		{
			if ((object)source == ancestor)
			{
				return true;
			}
			source = VisualTreeHelper.GetParent(source);
		}
		return false;
	}

	private void OnBatchEnableClick(object sender, RoutedEventArgs e)
	{
		ViewModel.BatchSetBoolValue(value: true);
	}

	private async void OnBatchDisableClick(object sender, RoutedEventArgs e)
	{
		if (!base.IsLoaded || !ViewModel.IsSettingsInteractable || _settingDisableWarningDialog != null)
		{
			return;
		}
		PluginSettingItem[] settings = ViewModel.SelectedSettings.Where((PluginSettingItem item) => string.Equals(item.Type, "bool", StringComparison.OrdinalIgnoreCase) && item.BoolValue).ToArray();
		if (!(await ConfirmSettingDisableAsync(settings)) || !base.IsLoaded || !ViewModel.IsSettingsInteractable)
		{
			return;
		}
		PluginSettingItem[] array = settings;
		foreach (PluginSettingItem pluginSettingItem in array)
		{
			if (IsCurrentSetting(pluginSettingItem))
			{
				pluginSettingItem.BoolValue = false;
			}
		}
		ViewModel.NotifySelectionChanged();
	}

	private async void OnBatchPinClick(object sender, RoutedEventArgs e)
	{
		await AnimateSettingPinAsync((IReadOnlyCollection<PluginSettingItem>)(object)ViewModel.SelectedSettings.ToArray(), pinned: true, clearSelection: true);
	}

	private async void OnBatchUnpinClick(object sender, RoutedEventArgs e)
	{
		await AnimateSettingPinAsync((IReadOnlyCollection<PluginSettingItem>)(object)ViewModel.SelectedSettings.ToArray(), pinned: false, clearSelection: true);
	}

	private void OnBatchClearSelectionClick(object sender, RoutedEventArgs e)
	{
		ViewModel.ClearSelection();
	}

	public PluginSettingsPage()
	{
		ViewModel = new PluginSettingsViewModel(deferConfigurationLoading: true);
		MainVM = App.GetService<MainViewModel>();
		ControlPanelVM = App.GetService<ControlPanelViewModel>();
		InitializeComponent();
		ViewModel.Settings.CollectionChanged += OnSettingItemsChanged;
		ViewModel.PinnedSettings.CollectionChanged += OnSettingItemsChanged;
		SettingsViewSource.Source = ViewModel.SettingGroups;
		base.Loaded += PluginSettingsPage_Loaded;
		base.Unloaded += PluginSettingsPage_Unloaded;
		ViewModel.PropertyChanged += ViewModel_PropertyChanged;
		WeakReferenceMessenger.Default.Register<ConstraintStateChangedMessage>(this, delegate
		{
			base.DispatcherQueue.TryEnqueue(delegate
			{
				if (base.IsLoaded)
				{
					ApplyModeChange();
				}
			});
		});
		WeakReferenceMessenger.Default.Register(this, delegate(object _, QuickFpsTargetFpsChangedMessage message)
		{
			base.DispatcherQueue.TryEnqueue(delegate
			{
				ViewModel.ApplyQuickFpsTargetFps(message.Value);
			});
		});
	}

	private async void PluginSettingsPage_Loaded(object sender, RoutedEventArgs e)
	{
		_isInitializing = true;
		EntranceStoryboard.Begin();
		ResetSettingEntranceAnimations(presentationActive: true);
		InitializeConfigurationChrome();
		ViewModel.ActivateConfigurationLoading();
		StartMainPluginWatcher();
		ShowMainPluginMissingWarningIfNeeded();
		if (ViewModel.IsPluginCorrupted())
		{
			await new ContentDialog
			{
				Title = "Plugin_Corrupted_Title".GetLocalized(),
				Content = "Plugin_Corrupted_Content".GetLocalized(),
				PrimaryButtonText = "GotItBtn".GetLocalized(),
				DefaultButton = ContentDialogButton.Primary,
				XamlRoot = base.XamlRoot
			}.ShowAsync();
			if (!base.IsLoaded)
			{
				return;
			}
		}
		await CheckAndShowFpsWarningAsync();
		if (base.IsLoaded)
		{
			if (ViewModel.SettingsOverlayVisibility == Visibility.Visible)
			{
				SettingsOverlay.Visibility = Visibility.Visible;
				SettingsOverlay.Opacity = 1.0;
			}
			_isInitializing = false;
		}
	}

	private void PluginSettingsPage_Unloaded(object sender, RoutedEventArgs e)
	{
		_settingDisableWarningDialog?.Hide();
		StopConfigurationChrome();
		ViewModel.SuspendConfigurationLoading();
		ResetSettingEntranceAnimations(presentationActive: false);
		ResetSettingsSelection();
		_mainPluginWatcher?.Dispose();
		_mainPluginWatcher = null;
	}

	protected override void OnNavigatedTo(NavigationEventArgs e)
	{
		base.OnNavigatedTo(e);
		if (e.Parameter is PluginItem pluginItem)
		{
			if (new DirectoryInfo(pluginItem.DirectoryPath).Name.Contains("FPS", StringComparison.OrdinalIgnoreCase))
			{
				ViewModel.SelectedPluginIndex = 1;
			}
			else
			{
				ViewModel.SelectedPluginIndex = 0;
			}
		}
	}

	protected override void OnNavigatedFrom(NavigationEventArgs e)
	{
		StopConfigurationChrome();
		ViewModel.SuspendConfigurationLoading();
		ResetSettingEntranceAnimations(presentationActive: false);
		base.OnNavigatedFrom(e);
	}

	private async void ViewModel_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "IsLoadingConfiguration")
		{
			UpdateConfigurationLoadingPresentation();
			if (ViewModel.IsLoadingConfiguration)
			{
				ResetSettingsSelection();
			}
		}
		if (_isInitializing || !base.IsLoaded)
		{
			return;
		}
		if (e.PropertyName == "SettingsOverlayVisibility")
		{
			if (ViewModel.SettingsOverlayVisibility == Visibility.Visible)
			{
				SettingsOverlay.Visibility = Visibility.Visible;
				OverlayFadeIn.Begin();
			}
			else if (SettingsOverlay.Visibility == Visibility.Visible)
			{
				OverlayFadeOut.Begin();
			}
		}
		else if (e.PropertyName == "SelectionBarVisibility")
		{
			UpdateBatchBarVisibility();
		}
		else if (e.PropertyName == "SelectedPluginIndex")
		{
			await CheckAndShowFpsWarningAsync();
			_ = base.IsLoaded;
		}
		else if (e.PropertyName == "IsFpsPluginEnabled" && !ViewModel.IsFpsPluginEnabled && !_isEnforcingFpsDisable)
		{
			await EnforceFpsPluginDisableAsync();
		}
	}

	private void OverlayFadeOut_Completed(object sender, object e)
	{
		if (ViewModel.SettingsOverlayVisibility == Visibility.Collapsed)
		{
			SettingsOverlay.Visibility = Visibility.Collapsed;
		}
	}

	public bool InvertBool(bool value)
	{
		return !value;
	}

	private void OnRetryConfigurationClick(object sender, RoutedEventArgs e)
	{
		if (base.IsLoaded)
		{
			ViewModel.RetryConfigurationLoad();
		}
	}

	private async void OnPinSettingClick(object sender, RoutedEventArgs e)
	{
		if (sender is Button { Tag: PluginSettingItem tag })
		{
			await AnimateSettingPinAsync((IReadOnlyCollection<PluginSettingItem>)(object)new PluginSettingItem[1] { tag }, !tag.IsPinned);
		}
	}

	private async void OnInstallSignatureClick(object sender, RoutedEventArgs e)
	{
		try
		{
			if (App.MainWindow is MainWindow mainWindow)
			{
				await mainWindow.NavigateToSettingsTrustSectionAsync();
			}
		}
		catch (Exception)
		{
		}
	}

	private void MoveDirectorySafe(string sourceDir, string destDir)
	{
		Directory.CreateDirectory(destDir);
		string[] files = Directory.GetFiles(sourceDir);
		foreach (string text in files)
		{
			File.Copy(text, System.IO.Path.Combine(destDir, System.IO.Path.GetFileName(text)), overwrite: true);
		}
		files = Directory.GetDirectories(sourceDir);
		foreach (string text2 in files)
		{
			MoveDirectorySafe(text2, System.IO.Path.Combine(destDir, System.IO.Path.GetFileName(text2)));
		}
		Directory.Delete(sourceDir, recursive: true);
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Pages/PluginSettingsPage.xaml");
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
			SettingsViewSource = target.As<CollectionViewSource>();
			break;
		case 3:
			EntranceStoryboard = target.As<Storyboard>();
			break;
		case 4:
			ExitStoryboard = target.As<Storyboard>();
			break;
		case 5:
			SelectionRectFadeIn = target.As<Storyboard>();
			break;
		case 6:
			SelectionRectFadeOut = target.As<Storyboard>();
			SelectionRectFadeOut.Completed += SelectionRectFadeOut_Completed;
			break;
		case 7:
			BatchActionBarFadeIn = target.As<Storyboard>();
			break;
		case 8:
			BatchActionBarFadeOut = target.As<Storyboard>();
			BatchActionBarFadeOut.Completed += BatchActionBarFadeOut_Completed;
			break;
		case 14:
			target.As<Button>().Click += OnPinSettingClick;
			break;
		case 17:
		{
			Flyout flyout4 = target.As<Flyout>();
			flyout4.Opened += OnSettingHelpOpened;
			flyout4.Closed += OnSettingHelpClosed;
			break;
		}
		case 21:
		{
			Image image4 = target.As<Image>();
			image4.ImageFailed += HelpImage_ImageFailed;
			image4.ImageOpened += HelpImage_ImageOpened;
			break;
		}
		case 28:
			target.As<Button>().Click += OnPinSettingClick;
			break;
		case 31:
		{
			Flyout flyout3 = target.As<Flyout>();
			flyout3.Opened += OnSettingHelpOpened;
			flyout3.Closed += OnSettingHelpClosed;
			break;
		}
		case 35:
		{
			Image image3 = target.As<Image>();
			image3.ImageFailed += HelpImage_ImageFailed;
			image3.ImageOpened += HelpImage_ImageOpened;
			break;
		}
		case 43:
			target.As<Button>().Click += OnPinSettingClick;
			break;
		case 46:
		{
			Flyout flyout2 = target.As<Flyout>();
			flyout2.Opened += OnSettingHelpOpened;
			flyout2.Closed += OnSettingHelpClosed;
			break;
		}
		case 50:
		{
			Image image2 = target.As<Image>();
			image2.ImageFailed += HelpImage_ImageFailed;
			image2.ImageOpened += HelpImage_ImageOpened;
			break;
		}
		case 54:
			target.As<ToggleSwitch>().Toggled += OnSettingBoolToggled;
			break;
		case 57:
			target.As<Button>().Click += OnPinSettingClick;
			break;
		case 60:
		{
			Flyout flyout = target.As<Flyout>();
			flyout.Opened += OnSettingHelpOpened;
			flyout.Closed += OnSettingHelpClosed;
			break;
		}
		case 64:
		{
			Image image = target.As<Image>();
			image.ImageFailed += HelpImage_ImageFailed;
			image.ImageOpened += HelpImage_ImageOpened;
			break;
		}
		case 66:
			RootLayoutGrid = target.As<Grid>();
			break;
		case 67:
			SettingsBodyViewport = target.As<Grid>();
			break;
		case 68:
			ConfigurationErrorOverlay = target.As<Grid>();
			break;
		case 71:
			target.As<Button>().Click += OnRetryConfigurationClick;
			break;
		case 72:
			ConfigurationLoadingHost = target.As<StackPanel>();
			break;
		case 73:
			SettingsViewport = target.As<Grid>();
			break;
		case 74:
			SettingsContent = target.As<ContentControl>();
			SettingsContent.PointerPressed += OnSettingsPointerPressed;
			SettingsContent.PointerMoved += OnSettingsPointerMoved;
			SettingsContent.PointerReleased += OnSettingsPointerReleased;
			SettingsContent.PointerCaptureLost += OnSettingsPointerCaptureLost;
			SettingsContent.PointerCanceled += OnSettingsPointerCaptureLost;
			break;
		case 75:
			SelectionCanvas = target.As<Canvas>();
			break;
		case 76:
			BatchActionHost = target.As<Canvas>();
			break;
		case 77:
			SettingsOverlay = target.As<Grid>();
			break;
		case 78:
			OverlayFadeIn = target.As<Storyboard>();
			break;
		case 79:
			OverlayFadeOut = target.As<Storyboard>();
			OverlayFadeOut.Completed += OverlayFadeOut_Completed;
			break;
		case 81:
			BatchActionBar = target.As<Border>();
			break;
		case 83:
			target.As<Button>().Click += OnBatchEnableClick;
			break;
		case 84:
			target.As<Button>().Click += OnBatchDisableClick;
			break;
		case 85:
			target.As<Button>().Click += OnBatchPinClick;
			break;
		case 86:
			target.As<Button>().Click += OnBatchUnpinClick;
			break;
		case 87:
			target.As<Button>().Click += OnBatchClearSelectionClick;
			break;
		case 88:
			SelectionRectangle = target.As<Rectangle>();
			break;
		case 89:
			SettingsGrid = target.As<GridView>();
			SettingsGrid.ContainerContentChanging += OnSettingContainerContentChanging;
			break;
		case 90:
			target.As<Button>().Click += OnCreateNewPresetClick;
			break;
		case 91:
			target.As<Button>().Click += OnResetAllPresetsClick;
			break;
		case 95:
			target.As<Button>().Click += OnSwitchPresetClick;
			break;
		case 97:
			target.As<Button>().Click += OnDeletePresetClick;
			break;
		case 98:
			target.As<MenuFlyoutItem>().Click += OnRenamePresetClick;
			break;
		case 102:
			ConfigurationLoadingProgress = target.As<ProgressBar>();
			break;
		case 104:
			SettingsHeaderDetails = target.As<StackPanel>();
			break;
		case 106:
			target.As<ToggleSwitch>().Toggled += OnInjectionToggled;
			break;
		case 107:
			StandardModeTabButton = target.As<ToggleButton>();
			StandardModeTabButton.Click += OnStandardModeTabClick;
			break;
		case 108:
			LightweightModeTabButton = target.As<ToggleButton>();
			LightweightModeTabButton.Click += OnLightweightModeTabClick;
			break;
		case 109:
			InstallSignatureButton = target.As<Button>();
			InstallSignatureButton.Click += OnInstallSignatureClick;
			break;
		case 110:
			LaunchConfigurationButton = target.As<Button>();
			break;
		case 111:
			QuickFpsConfigurationButton = target.As<Button>();
			break;
		case 112:
			target.As<Flyout>().Opening += OnQuickFpsConfigurationFlyoutOpening;
			break;
		case 113:
			target.As<Flyout>().Opening += OnLaunchConfigurationFlyoutOpening;
			break;
		case 118:
			SettingsFunctionsButton = target.As<Button>();
			break;
		case 119:
			SettingsHeaderVisibilityButton = target.As<Button>();
			SettingsHeaderVisibilityButton.Click += OnToggleSettingsHeaderClick;
			break;
		case 121:
			target.As<Button>().Click += OnDownloadPluginClick;
			break;
		case 122:
			target.As<Button>().Click += OnReinstallLightweightPluginClick;
			break;
		case 123:
			target.As<Button>().Click += OnRepairFpsPluginClick;
			break;
		case 124:
			target.As<Button>().Click += OnFeedbackClick;
			break;
		case 125:
			target.As<Button>().Click += OnPullRequestsClick;
			break;
		case 131:
			target.As<ToggleSwitch>().Toggled += OnMainPluginToggled;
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
			PluginSettingsPage_obj1_Bindings pluginSettingsPage_obj1_Bindings = new PluginSettingsPage_obj1_Bindings();
			result = pluginSettingsPage_obj1_Bindings;
			pluginSettingsPage_obj1_Bindings.SetDataRoot(this);
			pluginSettingsPage_obj1_Bindings.SetConverterLookupRoot(this);
			Bindings = pluginSettingsPage_obj1_Bindings;
			obj.Loading += pluginSettingsPage_obj1_Bindings.Loading;
			break;
		}
		case 10:
		{
			StackPanel stackPanel5 = (StackPanel)target;
			PluginSettingsPage_obj10_Bindings pluginSettingsPage_obj10_Bindings = new PluginSettingsPage_obj10_Bindings();
			result = pluginSettingsPage_obj10_Bindings;
			pluginSettingsPage_obj10_Bindings.SetDataRoot(stackPanel5.DataContext);
			stackPanel5.DataContextChanged += pluginSettingsPage_obj10_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(stackPanel5, pluginSettingsPage_obj10_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(stackPanel5, pluginSettingsPage_obj10_Bindings);
			break;
		}
		case 24:
		{
			StackPanel stackPanel4 = (StackPanel)target;
			PluginSettingsPage_obj24_Bindings pluginSettingsPage_obj24_Bindings = new PluginSettingsPage_obj24_Bindings();
			result = pluginSettingsPage_obj24_Bindings;
			pluginSettingsPage_obj24_Bindings.SetDataRoot(stackPanel4.DataContext);
			stackPanel4.DataContextChanged += pluginSettingsPage_obj24_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(stackPanel4, pluginSettingsPage_obj24_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(stackPanel4, pluginSettingsPage_obj24_Bindings);
			break;
		}
		case 38:
		{
			StackPanel stackPanel3 = (StackPanel)target;
			PluginSettingsPage_obj38_Bindings pluginSettingsPage_obj38_Bindings = new PluginSettingsPage_obj38_Bindings();
			result = pluginSettingsPage_obj38_Bindings;
			pluginSettingsPage_obj38_Bindings.SetDataRoot(stackPanel3.DataContext);
			stackPanel3.DataContextChanged += pluginSettingsPage_obj38_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(stackPanel3, pluginSettingsPage_obj38_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(stackPanel3, pluginSettingsPage_obj38_Bindings);
			break;
		}
		case 53:
		{
			StackPanel stackPanel2 = (StackPanel)target;
			PluginSettingsPage_obj53_Bindings pluginSettingsPage_obj53_Bindings = new PluginSettingsPage_obj53_Bindings();
			result = pluginSettingsPage_obj53_Bindings;
			pluginSettingsPage_obj53_Bindings.SetDataRoot(stackPanel2.DataContext);
			stackPanel2.DataContextChanged += pluginSettingsPage_obj53_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(stackPanel2, pluginSettingsPage_obj53_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(stackPanel2, pluginSettingsPage_obj53_Bindings);
			break;
		}
		case 94:
		{
			StackPanel stackPanel = (StackPanel)target;
			PluginSettingsPage_obj94_Bindings pluginSettingsPage_obj94_Bindings = new PluginSettingsPage_obj94_Bindings();
			result = pluginSettingsPage_obj94_Bindings;
			pluginSettingsPage_obj94_Bindings.SetDataRoot(stackPanel.DataContext);
			stackPanel.DataContextChanged += pluginSettingsPage_obj94_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(stackPanel, pluginSettingsPage_obj94_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(stackPanel, pluginSettingsPage_obj94_Bindings);
			break;
		}
		case 101:
		{
			Rectangle rectangle = (Rectangle)target;
			PluginSettingsPage_obj101_Bindings pluginSettingsPage_obj101_Bindings = new PluginSettingsPage_obj101_Bindings();
			result = pluginSettingsPage_obj101_Bindings;
			pluginSettingsPage_obj101_Bindings.SetDataRoot(rectangle.DataContext);
			rectangle.DataContextChanged += pluginSettingsPage_obj101_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(rectangle, pluginSettingsPage_obj101_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(rectangle, pluginSettingsPage_obj101_Bindings);
			break;
		}
		}
		return result;
	}
}
