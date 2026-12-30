using System;
using System.CodeDom.Compiler;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Messaging;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using FufuLauncher.Messages;
using FufuLauncher.Models;
using FufuLauncher.Services;
using FufuLauncher.ViewModels;
using Microsoft.UI;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Media.Imaging;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using Windows.System;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
[WinRTExposedType(typeof(FufuLauncher_Views_PluginPageWinRTTypeDetails))]
public sealed class PluginPage : Page, IComponentConnector
{
	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private interface IPluginPage_Bindings
	{
		void Initialize();

		void Update();

		void StopTracking();

		void DisconnectUnloadedObject(int connectionId);
	}

	private interface IPluginPage_BindingsScopeConnector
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

		public static void Set_Microsoft_UI_Xaml_UIElement_Visibility(UIElement obj, Visibility value)
		{
			obj.Visibility = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(ButtonBase obj, ICommand value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = (ICommand)XamlBindingHelper.ConvertValue(typeof(ICommand), targetNullValue);
			}
			obj.Command = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_MenuFlyoutItem_Command(MenuFlyoutItem obj, ICommand value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = (ICommand)XamlBindingHelper.ConvertValue(typeof(ICommand), targetNullValue);
			}
			obj.Command = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(ToggleSwitch obj, bool value)
		{
			obj.IsOn = value;
		}

		public static void Set_Microsoft_UI_Xaml_FrameworkElement_Tag(FrameworkElement obj, object value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = XamlBindingHelper.ConvertValue(typeof(object), targetNullValue);
			}
			obj.Tag = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(TextBlock obj, string value, string targetNullValue)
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
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class PluginPage_obj5_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IPluginPage_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class PluginPage_obj5_BindingsTracking
		{
			private WeakReference<PluginPage_obj5_Bindings> weakRefToBindingObj;

			public PluginPage_obj5_BindingsTracking(PluginPage_obj5_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<PluginPage_obj5_Bindings>(obj);
			}

			public PluginPage_obj5_Bindings TryGetBindingObject()
			{
				PluginPage_obj5_Bindings target = null;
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
				PluginPage_obj5_Bindings pluginPage_obj5_Bindings = TryGetBindingObject();
				if (pluginPage_obj5_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				PluginItem pluginItem = sender as PluginItem;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (pluginItem != null)
					{
						pluginPage_obj5_Bindings.Update_GameVersionText(pluginItem.GameVersionText, 1073741824);
						pluginPage_obj5_Bindings.Update_GameVersionVisibility(pluginItem.GameVersionVisibility, 1073741824);
						pluginPage_obj5_Bindings.Update_ConfigVisibility(pluginItem.ConfigVisibility, 1073741824);
						pluginPage_obj5_Bindings.Update_IsEnabled(pluginItem.IsEnabled, 1073741824);
						pluginPage_obj5_Bindings.Update_Description(pluginItem.Description, 1073741824);
						pluginPage_obj5_Bindings.Update_DescriptionVisibility(pluginItem.DescriptionVisibility, 1073741824);
						pluginPage_obj5_Bindings.Update_VersionBlockMessage(pluginItem.VersionBlockMessage, 1073741824);
						pluginPage_obj5_Bindings.Update_VersionBlockVisibility(pluginItem.VersionBlockVisibility, 1073741824);
						pluginPage_obj5_Bindings.Update_DisplayName(pluginItem.DisplayName, 1073741824);
						pluginPage_obj5_Bindings.Update_Developer(pluginItem.Developer, 1073741824);
						pluginPage_obj5_Bindings.Update_DeveloperVisibility(pluginItem.DeveloperVisibility, 1073741824);
						pluginPage_obj5_Bindings.Update_FileSizeDisplay(pluginItem.FileSizeDisplay, 1073741824);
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
					case 15:
						switch (propertyName[0])
						{
						case 'G':
							if (propertyName == "GameVersionText" && pluginItem != null)
							{
								pluginPage_obj5_Bindings.Update_GameVersionText(pluginItem.GameVersionText, 1073741824);
							}
							break;
						case 'F':
							if (propertyName == "FileSizeDisplay" && pluginItem != null)
							{
								pluginPage_obj5_Bindings.Update_FileSizeDisplay(pluginItem.FileSizeDisplay, 1073741824);
							}
							break;
						}
						break;
					case 21:
						switch (propertyName[0])
						{
						case 'G':
							if (propertyName == "GameVersionVisibility" && pluginItem != null)
							{
								pluginPage_obj5_Bindings.Update_GameVersionVisibility(pluginItem.GameVersionVisibility, 1073741824);
							}
							break;
						case 'D':
							if (propertyName == "DescriptionVisibility" && pluginItem != null)
							{
								pluginPage_obj5_Bindings.Update_DescriptionVisibility(pluginItem.DescriptionVisibility, 1073741824);
							}
							break;
						}
						break;
					case 9:
						switch (propertyName[0])
						{
						case 'I':
							if (propertyName == "IsEnabled" && pluginItem != null)
							{
								pluginPage_obj5_Bindings.Update_IsEnabled(pluginItem.IsEnabled, 1073741824);
							}
							break;
						case 'D':
							if (propertyName == "Developer" && pluginItem != null)
							{
								pluginPage_obj5_Bindings.Update_Developer(pluginItem.Developer, 1073741824);
							}
							break;
						}
						break;
					case 11:
						switch (propertyName[1])
						{
						case 'e':
							if (propertyName == "Description" && pluginItem != null)
							{
								pluginPage_obj5_Bindings.Update_Description(pluginItem.Description, 1073741824);
							}
							break;
						case 'i':
							if (propertyName == "DisplayName" && pluginItem != null)
							{
								pluginPage_obj5_Bindings.Update_DisplayName(pluginItem.DisplayName, 1073741824);
							}
							break;
						}
						break;
					case 19:
						switch (propertyName[0])
						{
						case 'V':
							if (propertyName == "VersionBlockMessage" && pluginItem != null)
							{
								pluginPage_obj5_Bindings.Update_VersionBlockMessage(pluginItem.VersionBlockMessage, 1073741824);
							}
							break;
						case 'D':
							if (propertyName == "DeveloperVisibility" && pluginItem != null)
							{
								pluginPage_obj5_Bindings.Update_DeveloperVisibility(pluginItem.DeveloperVisibility, 1073741824);
							}
							break;
						}
						break;
					case 16:
						if (propertyName == "ConfigVisibility" && pluginItem != null)
						{
							pluginPage_obj5_Bindings.Update_ConfigVisibility(pluginItem.ConfigVisibility, 1073741824);
						}
						break;
					case 22:
						if (propertyName == "VersionBlockVisibility" && pluginItem != null)
						{
							pluginPage_obj5_Bindings.Update_VersionBlockVisibility(pluginItem.VersionBlockVisibility, 1073741824);
						}
						break;
					}
				}
			}

			public void UpdateChildListeners_(PluginItem obj)
			{
				PluginPage_obj5_Bindings pluginPage_obj5_Bindings = TryGetBindingObject();
				if (pluginPage_obj5_Bindings != null)
				{
					if (pluginPage_obj5_Bindings.dataRoot != null)
					{
						((INotifyPropertyChanged)pluginPage_obj5_Bindings.dataRoot).PropertyChanged -= PropertyChanged_;
					}
					if (obj != null)
					{
						pluginPage_obj5_Bindings.dataRoot = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_;
					}
				}
			}
		}

		private PluginItem dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj5;

		private MenuFlyoutItem obj6;

		private MenuFlyoutItem obj7;

		private TextBlock obj8;

		private Button obj9;

		private ToggleSwitch obj10;

		private TextBlock obj11;

		private TextBlock obj12;

		private TextBlock obj13;

		private TextBlock obj14;

		private TextBlock obj15;

		private TextBlock obj16;

		private PluginPage_obj5_BindingsTracking bindingsTracking;

		public PluginPage_obj5_Bindings()
		{
			bindingsTracking = new PluginPage_obj5_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 5:
				obj5 = new WeakReference(target.As<Grid>());
				break;
			case 6:
				obj6 = target.As<MenuFlyoutItem>();
				break;
			case 7:
				obj7 = target.As<MenuFlyoutItem>();
				break;
			case 8:
				obj8 = target.As<TextBlock>();
				break;
			case 9:
				obj9 = target.As<Button>();
				break;
			case 10:
				obj10 = target.As<ToggleSwitch>();
				break;
			case 11:
				obj11 = target.As<TextBlock>();
				break;
			case 12:
				obj12 = target.As<TextBlock>();
				break;
			case 13:
				obj13 = target.As<TextBlock>();
				break;
			case 14:
				obj14 = target.As<TextBlock>();
				break;
			case 15:
				obj15 = target.As<TextBlock>();
				break;
			case 16:
				obj16 = target.As<TextBlock>();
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
					Grid grid = obj5.Target as Grid;
					if (grid != null)
					{
						grid.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<PluginItem>(), 1 << phase);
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
				dataRoot = newDataRoot.As<PluginItem>();
				return true;
			}
			return false;
		}

		private void Update_(PluginItem obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_(obj);
			if (obj != null && (phase & -1073741823) != 0)
			{
				Update_GameVersionText(obj.GameVersionText, phase);
				Update_GameVersionVisibility(obj.GameVersionVisibility, phase);
				Update_ConfigVisibility(obj.ConfigVisibility, phase);
				Update_IsEnabled(obj.IsEnabled, phase);
				Update_Description(obj.Description, phase);
				Update_DescriptionVisibility(obj.DescriptionVisibility, phase);
				Update_VersionBlockMessage(obj.VersionBlockMessage, phase);
				Update_VersionBlockVisibility(obj.VersionBlockVisibility, phase);
				Update_DisplayName(obj.DisplayName, phase);
				Update_Developer(obj.Developer, phase);
				Update_DeveloperVisibility(obj.DeveloperVisibility, phase);
				Update_FileSizeDisplay(obj.FileSizeDisplay, phase);
			}
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_FrameworkElement_Tag(obj6, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_FrameworkElement_Tag(obj7, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_FrameworkElement_Tag(obj9, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_FrameworkElement_Tag(obj10, obj, null);
			}
		}

		private void Update_GameVersionText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj8, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToolTipService_ToolTip(obj8, obj, null);
			}
		}

		private void Update_GameVersionVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj8, obj);
			}
		}

		private void Update_ConfigVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj9, obj);
			}
		}

		private void Update_IsEnabled(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj10, obj);
			}
		}

		private void Update_Description(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj11, obj, null);
			}
		}

		private void Update_DescriptionVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj11, obj);
			}
		}

		private void Update_VersionBlockMessage(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj12, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToolTipService_ToolTip(obj12, obj, null);
			}
		}

		private void Update_VersionBlockVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj12, obj);
			}
		}

		private void Update_DisplayName(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj13, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToolTipService_ToolTip(obj13, obj, null);
			}
		}

		private void Update_Developer(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj14, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToolTipService_ToolTip(obj14, obj, null);
			}
		}

		private void Update_DeveloperVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj14, obj);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj15, obj);
			}
		}

		private void Update_FileSizeDisplay(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj16, obj, null);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class PluginPage_obj28_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IPluginPage_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class PluginPage_obj28_BindingsTracking
		{
			private WeakReference<PluginPage_obj28_Bindings> weakRefToBindingObj;

			public PluginPage_obj28_BindingsTracking(PluginPage_obj28_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<PluginPage_obj28_Bindings>(obj);
			}

			public PluginPage_obj28_Bindings TryGetBindingObject()
			{
				PluginPage_obj28_Bindings target = null;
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
				PluginPage_obj28_Bindings pluginPage_obj28_Bindings = TryGetBindingObject();
				if (pluginPage_obj28_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				PluginItem pluginItem = sender as PluginItem;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (pluginItem != null)
					{
						pluginPage_obj28_Bindings.Update_GameVersionText(pluginItem.GameVersionText, 1073741824);
						pluginPage_obj28_Bindings.Update_GameVersionVisibility(pluginItem.GameVersionVisibility, 1073741824);
						pluginPage_obj28_Bindings.Update_ConfigVisibility(pluginItem.ConfigVisibility, 1073741824);
						pluginPage_obj28_Bindings.Update_IsEnabled(pluginItem.IsEnabled, 1073741824);
						pluginPage_obj28_Bindings.Update_DisplayName(pluginItem.DisplayName, 1073741824);
						pluginPage_obj28_Bindings.Update_Description(pluginItem.Description, 1073741824);
						pluginPage_obj28_Bindings.Update_DescriptionVisibility(pluginItem.DescriptionVisibility, 1073741824);
						pluginPage_obj28_Bindings.Update_VersionBlockMessage(pluginItem.VersionBlockMessage, 1073741824);
						pluginPage_obj28_Bindings.Update_VersionBlockVisibility(pluginItem.VersionBlockVisibility, 1073741824);
						pluginPage_obj28_Bindings.Update_DeveloperVisibility(pluginItem.DeveloperVisibility, 1073741824);
						pluginPage_obj28_Bindings.Update_FileSizeDisplay(pluginItem.FileSizeDisplay, 1073741824);
						pluginPage_obj28_Bindings.Update_DateModified(pluginItem.DateModified, 1073741824);
						pluginPage_obj28_Bindings.Update_Developer(pluginItem.Developer, 1073741824);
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
					case 15:
						switch (propertyName[0])
						{
						case 'G':
							if (propertyName == "GameVersionText" && pluginItem != null)
							{
								pluginPage_obj28_Bindings.Update_GameVersionText(pluginItem.GameVersionText, 1073741824);
							}
							break;
						case 'F':
							if (propertyName == "FileSizeDisplay" && pluginItem != null)
							{
								pluginPage_obj28_Bindings.Update_FileSizeDisplay(pluginItem.FileSizeDisplay, 1073741824);
							}
							break;
						}
						break;
					case 21:
						switch (propertyName[0])
						{
						case 'G':
							if (propertyName == "GameVersionVisibility" && pluginItem != null)
							{
								pluginPage_obj28_Bindings.Update_GameVersionVisibility(pluginItem.GameVersionVisibility, 1073741824);
							}
							break;
						case 'D':
							if (propertyName == "DescriptionVisibility" && pluginItem != null)
							{
								pluginPage_obj28_Bindings.Update_DescriptionVisibility(pluginItem.DescriptionVisibility, 1073741824);
							}
							break;
						}
						break;
					case 9:
						switch (propertyName[0])
						{
						case 'I':
							if (propertyName == "IsEnabled" && pluginItem != null)
							{
								pluginPage_obj28_Bindings.Update_IsEnabled(pluginItem.IsEnabled, 1073741824);
							}
							break;
						case 'D':
							if (propertyName == "Developer" && pluginItem != null)
							{
								pluginPage_obj28_Bindings.Update_Developer(pluginItem.Developer, 1073741824);
							}
							break;
						}
						break;
					case 11:
						switch (propertyName[1])
						{
						case 'i':
							if (propertyName == "DisplayName" && pluginItem != null)
							{
								pluginPage_obj28_Bindings.Update_DisplayName(pluginItem.DisplayName, 1073741824);
							}
							break;
						case 'e':
							if (propertyName == "Description" && pluginItem != null)
							{
								pluginPage_obj28_Bindings.Update_Description(pluginItem.Description, 1073741824);
							}
							break;
						}
						break;
					case 19:
						switch (propertyName[0])
						{
						case 'V':
							if (propertyName == "VersionBlockMessage" && pluginItem != null)
							{
								pluginPage_obj28_Bindings.Update_VersionBlockMessage(pluginItem.VersionBlockMessage, 1073741824);
							}
							break;
						case 'D':
							if (propertyName == "DeveloperVisibility" && pluginItem != null)
							{
								pluginPage_obj28_Bindings.Update_DeveloperVisibility(pluginItem.DeveloperVisibility, 1073741824);
							}
							break;
						}
						break;
					case 16:
						if (propertyName == "ConfigVisibility" && pluginItem != null)
						{
							pluginPage_obj28_Bindings.Update_ConfigVisibility(pluginItem.ConfigVisibility, 1073741824);
						}
						break;
					case 22:
						if (propertyName == "VersionBlockVisibility" && pluginItem != null)
						{
							pluginPage_obj28_Bindings.Update_VersionBlockVisibility(pluginItem.VersionBlockVisibility, 1073741824);
						}
						break;
					case 12:
						if (propertyName == "DateModified" && pluginItem != null)
						{
							pluginPage_obj28_Bindings.Update_DateModified(pluginItem.DateModified, 1073741824);
						}
						break;
					case 10:
					case 13:
					case 14:
					case 17:
					case 18:
					case 20:
						break;
					}
				}
			}

			public void UpdateChildListeners_(PluginItem obj)
			{
				PluginPage_obj28_Bindings pluginPage_obj28_Bindings = TryGetBindingObject();
				if (pluginPage_obj28_Bindings != null)
				{
					if (pluginPage_obj28_Bindings.dataRoot != null)
					{
						((INotifyPropertyChanged)pluginPage_obj28_Bindings.dataRoot).PropertyChanged -= PropertyChanged_;
					}
					if (obj != null)
					{
						pluginPage_obj28_Bindings.dataRoot = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_;
					}
				}
			}
		}

		private PluginItem dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj28;

		private MenuFlyoutItem obj29;

		private MenuFlyoutItem obj30;

		private TextBlock obj31;

		private Button obj32;

		private ToggleSwitch obj33;

		private TextBlock obj34;

		private TextBlock obj35;

		private TextBlock obj36;

		private StackPanel obj37;

		private TextBlock obj38;

		private TextBlock obj39;

		private TextBlock obj40;

		private PluginPage_obj28_BindingsTracking bindingsTracking;

		public PluginPage_obj28_Bindings()
		{
			bindingsTracking = new PluginPage_obj28_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 28:
				obj28 = new WeakReference(target.As<Grid>());
				break;
			case 29:
				obj29 = target.As<MenuFlyoutItem>();
				break;
			case 30:
				obj30 = target.As<MenuFlyoutItem>();
				break;
			case 31:
				obj31 = target.As<TextBlock>();
				break;
			case 32:
				obj32 = target.As<Button>();
				break;
			case 33:
				obj33 = target.As<ToggleSwitch>();
				break;
			case 34:
				obj34 = target.As<TextBlock>();
				break;
			case 35:
				obj35 = target.As<TextBlock>();
				break;
			case 36:
				obj36 = target.As<TextBlock>();
				break;
			case 37:
				obj37 = target.As<StackPanel>();
				break;
			case 38:
				obj38 = target.As<TextBlock>();
				break;
			case 39:
				obj39 = target.As<TextBlock>();
				break;
			case 40:
				obj40 = target.As<TextBlock>();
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
					Grid grid = obj28.Target as Grid;
					if (grid != null)
					{
						grid.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<PluginItem>(), 1 << phase);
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
				dataRoot = newDataRoot.As<PluginItem>();
				return true;
			}
			return false;
		}

		private void Update_(PluginItem obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_(obj);
			if (obj != null && (phase & -1073741823) != 0)
			{
				Update_GameVersionText(obj.GameVersionText, phase);
				Update_GameVersionVisibility(obj.GameVersionVisibility, phase);
				Update_ConfigVisibility(obj.ConfigVisibility, phase);
				Update_IsEnabled(obj.IsEnabled, phase);
				Update_DisplayName(obj.DisplayName, phase);
				Update_Description(obj.Description, phase);
				Update_DescriptionVisibility(obj.DescriptionVisibility, phase);
				Update_VersionBlockMessage(obj.VersionBlockMessage, phase);
				Update_VersionBlockVisibility(obj.VersionBlockVisibility, phase);
				Update_DeveloperVisibility(obj.DeveloperVisibility, phase);
				Update_FileSizeDisplay(obj.FileSizeDisplay, phase);
				Update_DateModified(obj.DateModified, phase);
				Update_Developer(obj.Developer, phase);
			}
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_FrameworkElement_Tag(obj29, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_FrameworkElement_Tag(obj30, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_FrameworkElement_Tag(obj32, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_FrameworkElement_Tag(obj33, obj, null);
			}
		}

		private void Update_GameVersionText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj31, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToolTipService_ToolTip(obj31, obj, null);
			}
		}

		private void Update_GameVersionVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj31, obj);
			}
		}

		private void Update_ConfigVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj32, obj);
			}
		}

		private void Update_IsEnabled(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj33, obj);
			}
		}

		private void Update_DisplayName(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj34, obj, null);
			}
		}

		private void Update_Description(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj35, obj, null);
			}
		}

		private void Update_DescriptionVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj35, obj);
			}
		}

		private void Update_VersionBlockMessage(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj36, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToolTipService_ToolTip(obj36, obj, null);
			}
		}

		private void Update_VersionBlockVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj36, obj);
			}
		}

		private void Update_DeveloperVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj37, obj);
			}
		}

		private void Update_FileSizeDisplay(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj38, obj, null);
			}
		}

		private void Update_DateModified(DateTime obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj39, obj.ToString(), null);
			}
		}

		private void Update_Developer(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj40, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToolTipService_ToolTip(obj40, obj, null);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
	[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
	private class PluginPage_obj1_Bindings : IComponentConnector, IPluginPage_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class PluginPage_obj1_BindingsTracking
		{
			private WeakReference<PluginPage_obj1_Bindings> weakRefToBindingObj;

			private PluginViewModel cache_ViewModel;

			private ObservableCollection<PluginItem> cache_ViewModel_Plugins;

			private MainViewModel cache_MainViewModel;

			public PluginPage_obj1_BindingsTracking(PluginPage_obj1_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<PluginPage_obj1_Bindings>(obj);
			}

			public PluginPage_obj1_Bindings TryGetBindingObject()
			{
				PluginPage_obj1_Bindings target = null;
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
				UpdateChildListeners_ViewModel_Plugins(null);
				UpdateChildListeners_MainViewModel(null);
			}

			public void PropertyChanged_ViewModel(object sender, PropertyChangedEventArgs e)
			{
				PluginPage_obj1_Bindings pluginPage_obj1_Bindings = TryGetBindingObject();
				if (pluginPage_obj1_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				PluginViewModel pluginViewModel = sender as PluginViewModel;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (pluginViewModel != null)
					{
						pluginPage_obj1_Bindings.Update_ViewModel_Plugins(pluginViewModel.Plugins, 1073741824);
						pluginPage_obj1_Bindings.Update_ViewModel_IsEmpty(pluginViewModel.IsEmpty, 1073741824);
					}
				}
				else if (!(propertyName == "Plugins"))
				{
					if (propertyName == "IsEmpty" && pluginViewModel != null)
					{
						pluginPage_obj1_Bindings.Update_ViewModel_IsEmpty(pluginViewModel.IsEmpty, 1073741824);
					}
				}
				else if (pluginViewModel != null)
				{
					pluginPage_obj1_Bindings.Update_ViewModel_Plugins(pluginViewModel.Plugins, 1073741824);
				}
			}

			public void UpdateChildListeners_ViewModel(PluginViewModel obj)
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

			public void PropertyChanged_ViewModel_Plugins(object sender, PropertyChangedEventArgs e)
			{
				if (TryGetBindingObject() != null)
				{
					string.IsNullOrEmpty(e.PropertyName);
				}
			}

			public void CollectionChanged_ViewModel_Plugins(object sender, NotifyCollectionChangedEventArgs e)
			{
				TryGetBindingObject();
			}

			public void UpdateChildListeners_ViewModel_Plugins(ObservableCollection<PluginItem> obj)
			{
				if (obj != cache_ViewModel_Plugins)
				{
					if (cache_ViewModel_Plugins != null)
					{
						((INotifyPropertyChanged)cache_ViewModel_Plugins).PropertyChanged -= PropertyChanged_ViewModel_Plugins;
						((INotifyCollectionChanged)cache_ViewModel_Plugins).CollectionChanged -= CollectionChanged_ViewModel_Plugins;
						cache_ViewModel_Plugins = null;
					}
					if (obj != null)
					{
						cache_ViewModel_Plugins = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel_Plugins;
						((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ViewModel_Plugins;
					}
				}
			}

			public void PropertyChanged_MainViewModel(object sender, PropertyChangedEventArgs e)
			{
				PluginPage_obj1_Bindings pluginPage_obj1_Bindings = TryGetBindingObject();
				if (pluginPage_obj1_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				MainViewModel mainViewModel = sender as MainViewModel;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (mainViewModel != null)
					{
						pluginPage_obj1_Bindings.Update_MainViewModel_UseInjection(mainViewModel.UseInjection, 1073741824);
					}
				}
				else if (propertyName == "UseInjection" && mainViewModel != null)
				{
					pluginPage_obj1_Bindings.Update_MainViewModel_UseInjection(mainViewModel.UseInjection, 1073741824);
				}
			}

			public void UpdateChildListeners_MainViewModel(MainViewModel obj)
			{
				if (obj != cache_MainViewModel)
				{
					if (cache_MainViewModel != null)
					{
						((INotifyPropertyChanged)cache_MainViewModel).PropertyChanged -= PropertyChanged_MainViewModel;
						cache_MainViewModel = null;
					}
					if (obj != null)
					{
						cache_MainViewModel = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_MainViewModel;
					}
				}
			}
		}

		private PluginPage dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private ResourceDictionary localResources;

		private WeakReference<FrameworkElement> converterLookupRoot;

		private ListView obj24;

		private GridView obj25;

		private TextBlock obj26;

		private AppBarButton obj43;

		private AppBarButton obj44;

		private AppBarButton obj45;

		private MenuFlyoutItem obj46;

		private MenuFlyoutItem obj47;

		private MenuFlyoutItem obj48;

		private MenuFlyoutItem obj49;

		private ToggleSwitch obj52;

		private PluginPage_obj1_BindingsTracking bindingsTracking;

		public PluginPage_obj1_Bindings()
		{
			bindingsTracking = new PluginPage_obj1_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 24:
				obj24 = target.As<ListView>();
				break;
			case 25:
				obj25 = target.As<GridView>();
				break;
			case 26:
				obj26 = target.As<TextBlock>();
				break;
			case 43:
				obj43 = target.As<AppBarButton>();
				break;
			case 44:
				obj44 = target.As<AppBarButton>();
				break;
			case 45:
				obj45 = target.As<AppBarButton>();
				break;
			case 46:
				obj46 = target.As<MenuFlyoutItem>();
				break;
			case 47:
				obj47 = target.As<MenuFlyoutItem>();
				break;
			case 48:
				obj48 = target.As<MenuFlyoutItem>();
				break;
			case 49:
				obj49 = target.As<MenuFlyoutItem>();
				break;
			case 52:
				obj52 = target.As<ToggleSwitch>();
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
				dataRoot = newDataRoot.As<PluginPage>();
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

		private void Update_(PluginPage obj, int phase)
		{
			if (obj != null && (phase & -1073741823) != 0)
			{
				Update_ViewModel(obj.ViewModel, phase);
				Update_MainViewModel(obj.MainViewModel, phase);
			}
		}

		private void Update_ViewModel(PluginViewModel obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel(obj);
			if (obj != null)
			{
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_Plugins(obj.Plugins, phase);
					Update_ViewModel_IsEmpty(obj.IsEmpty, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_ViewModel_AddPluginCommand(obj.AddPluginCommand, phase);
					Update_ViewModel_RefreshCommand(obj.RefreshCommand, phase);
					Update_ViewModel_OpenFolderCommand(obj.OpenFolderCommand, phase);
					Update_ViewModel_SortCommand(obj.SortCommand, phase);
				}
			}
		}

		private void Update_ViewModel_Plugins(ObservableCollection<PluginItem> obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel_Plugins(obj);
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj24, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj25, obj, null);
			}
		}

		private void Update_ViewModel_IsEmpty(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj26, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_ViewModel_AddPluginCommand(ICommand obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj43, obj, null);
			}
		}

		private void Update_ViewModel_RefreshCommand(ICommand obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj44, obj, null);
			}
		}

		private void Update_ViewModel_OpenFolderCommand(ICommand obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj45, obj, null);
			}
		}

		private void Update_ViewModel_SortCommand(ICommand obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_MenuFlyoutItem_Command(obj46, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_MenuFlyoutItem_Command(obj47, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_MenuFlyoutItem_Command(obj48, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_MenuFlyoutItem_Command(obj49, obj, null);
			}
		}

		private void Update_MainViewModel(MainViewModel obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_MainViewModel(obj);
			if (obj != null && (phase & -1073741823) != 0)
			{
				Update_MainViewModel_UseInjection(obj.UseInjection, phase);
			}
		}

		private void Update_MainViewModel_UseInjection(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj52, obj);
			}
		}
	}

	private const string LayoutPreferenceKey = "PluginPageIsGridLayout";

	private readonly CardEntranceAnimator _cardEntrance = new CardEntranceAnimator("PluginPage.Layout");

	private bool _isGridLayout;

	private bool _layoutInitialized;

	private bool _layoutPreferenceTouched;

	private int _layoutRestoreSession;

	private Task<bool>? _layoutPreferenceLoad;

	private Task _layoutPreferenceSave = Task.CompletedTask;

	private bool _isConfigNavigating;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Storyboard EntranceStoryboard;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Storyboard ExitStoryboard;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid RootLayoutGrid;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ScaleTransform RootLayoutScale;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ScrollViewer PluginContentScroll;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ListView PluginListView;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private GridView PluginLayoutGridView;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private AppBarButton GetPluginsBtn;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ToggleButton ListViewModeButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ToggleButton GridViewModeButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private IPluginPage_Bindings Bindings;

	public PluginViewModel ViewModel { get; }

	public MainViewModel MainViewModel { get; }

	public ControlPanelViewModel ControlPanelViewModel { get; }

	private async void ViewModel_DuplicateDetected(object? sender, string message)
	{
		await Task.Delay(1000);
		base.DispatcherQueue.TryEnqueue(async delegate
		{
			if (!(base.XamlRoot == null) && base.IsLoaded)
			{
				await ShowDuplicateDialog(message);
			}
		});
	}

	private async void OnFreeCamHelpClick(object sender, RoutedEventArgs e)
	{
		_ = 1;
		try
		{
			string text = Path.Combine(AppContext.BaseDirectory, "Assets", "freecam.png");
			if (File.Exists(text))
			{
				BitmapImage source = new BitmapImage(new Uri(text));
				Image content = new Image
				{
					Source = source,
					Stretch = Stretch.Uniform
				};
				await new ContentDialog
				{
					Title = "PluginPage_FreeCamHelpTitle".GetLocalized(),
					Content = content,
					CloseButtonText = "CloseBtn".GetLocalized(),
					XamlRoot = base.XamlRoot,
					Resources = { [(object)"ContentDialogMaxWidth"] = 900.0 }
				}.ShowAsync();
			}
			else
			{
				await new ContentDialog
				{
					Title = "PluginPage_FileNotFoundTitle".GetLocalized(),
					Content = "PluginPage_FreeCamImageMissing".GetLocalized(),
					CloseButtonText = "OkBtn".GetLocalized(),
					XamlRoot = base.XamlRoot
				}.ShowAsync();
			}
		}
		catch (Exception ex)
		{
			ViewModel.StatusMessage = string.Format("PluginPage_CannotOpenGuideImage_Format".GetLocalized(), ex.Message);
		}
	}

	private async Task ShowDuplicateDialog(string message)
	{
		if (!(base.XamlRoot == null) && await new ContentDialog
		{
			Title = "PluginPage_DuplicateTitle".GetLocalized(),
			Content = new ScrollViewer
			{
				Content = new TextBlock
				{
					Text = message,
					TextWrapping = TextWrapping.Wrap
				},
				MaxHeight = 300.0
			},
			PrimaryButtonText = "PluginPage_OpenPluginFolderBtn".GetLocalized(),
			CloseButtonText = "PluginPage_IgnoreBtn".GetLocalized(),
			DefaultButton = ContentDialogButton.Primary,
			XamlRoot = base.XamlRoot
		}.ShowAsync() == ContentDialogResult.Primary)
		{
			ViewModel.OpenFolderCommand.Execute(null);
		}
	}

	private void MoveDirectorySafe(string sourceDir, string destDir)
	{
		string directoryName = Path.GetDirectoryName(destDir);
		if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		if (Path.GetPathRoot(sourceDir).Equals(Path.GetPathRoot(destDir), StringComparison.OrdinalIgnoreCase))
		{
			Directory.Move(sourceDir, destDir);
			return;
		}
		if (!Directory.Exists(destDir))
		{
			Directory.CreateDirectory(destDir);
		}
		string[] files = Directory.GetFiles(sourceDir);
		foreach (string text in files)
		{
			string destFileName = Path.Combine(destDir, Path.GetFileName(text));
			File.Copy(text, destFileName, overwrite: true);
		}
		files = Directory.GetDirectories(sourceDir);
		foreach (string text2 in files)
		{
			string destDir2 = Path.Combine(destDir, Path.GetFileName(text2));
			MoveDirectorySafe(text2, destDir2);
		}
		Directory.Delete(sourceDir, recursive: true);
	}

	private async void OnGetPluginsClick(object sender, RoutedEventArgs e)
	{
		string urlLatest = "offline://cdn/dll/FuFuPlugin.zip";
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 10.0
		};
		bool isLightweightMode = App.GetService<LightweightPluginService>().IsLightweightMode;
		RadioButton item = new RadioButton
		{
			Content = "PluginPage_DownloadLatestOption".GetLocalized(),
			IsChecked = !isLightweightMode,
			IsEnabled = !isLightweightMode,
			GroupName = "PluginSelect",
			Tag = urlLatest
		};
		RadioButton rbCustom = new RadioButton
		{
			Content = "PluginPage_DownloadCustomOption".GetLocalized(),
			IsChecked = isLightweightMode,
			GroupName = "PluginSelect",
			Tag = "Custom"
		};
		TextBox txtCustomUrl = new TextBox
		{
			PlaceholderText = "PluginPage_DownloadCustomPlaceholder".GetLocalized(),
			Visibility = ((!isLightweightMode) ? Visibility.Collapsed : Visibility.Visible),
			Margin = new Thickness(28.0, 0.0, 0.0, 0.0)
		};
		rbCustom.Checked += delegate
		{
			txtCustomUrl.Visibility = Visibility.Visible;
		};
		rbCustom.Unchecked += delegate
		{
			txtCustomUrl.Visibility = Visibility.Collapsed;
		};
		TextBlock item2 = new TextBlock
		{
			Text = "PluginPage_DownloadNotice".GetLocalized(),
			Foreground = new SolidColorBrush(Colors.Red),
			TextWrapping = TextWrapping.Wrap,
			FontSize = 13.0,
			Margin = new Thickness(0.0, 5.0, 0.0, 5.0)
		};
		stackPanel.Children.Add(new TextBlock
		{
			Text = "PluginPage_DownloadChooseHint".GetLocalized(),
			Margin = new Thickness(0.0, 0.0, 0.0, 5.0)
		});
		stackPanel.Children.Add(item);
		stackPanel.Children.Add(item2);
		if (isLightweightMode)
		{
			stackPanel.Children.Add(new TextBlock
			{
				Text = "LightweightMode_BlockMainInstall".GetLocalized(),
				Foreground = new SolidColorBrush(Colors.OrangeRed),
				TextWrapping = TextWrapping.Wrap,
				FontSize = 12.0,
				Margin = new Thickness(0.0, 0.0, 0.0, 5.0)
			});
		}
		stackPanel.Children.Add(rbCustom);
		stackPanel.Children.Add(txtCustomUrl);
		stackPanel.Children.Add(new TextBlock
		{
			Text = "PluginPage_DownloadProxyHint".GetLocalized(),
			FontSize = 12.0,
			Opacity = 0.7,
			Margin = new Thickness(0.0, 10.0, 0.0, 0.0)
		});
		if (await new ContentDialog
		{
			Title = "PluginPage_GetPluginsTitle".GetLocalized(),
			Content = stackPanel,
			PrimaryButtonText = "PluginPage_DownloadAndInstallBtn".GetLocalized(),
			CloseButtonText = "CancelBtn".GetLocalized(),
			DefaultButton = ContentDialogButton.Primary,
			XamlRoot = base.XamlRoot
		}.ShowAsync() != ContentDialogResult.Primary)
		{
			return;
		}
		string text = urlLatest;
		if (rbCustom.IsChecked == true)
		{
			text = txtCustomUrl.Text.Trim();
			if (string.IsNullOrEmpty(text))
			{
				await new ContentDialog
				{
					Title = "PluginPage_InputErrorTitle".GetLocalized(),
					Content = "PluginPage_InvalidUrlMessage".GetLocalized(),
					CloseButtonText = "OkBtn".GetLocalized(),
					XamlRoot = base.XamlRoot
				}.ShowAsync();
				return;
			}
		}
		await DownloadAndInstallPluginAsync(text);
	}

	private async Task ShowInstallBlockedDialogAsync(string message)
	{
		await new ContentDialog
		{
			Title = "AdminWarningTitle".GetLocalized(),
			Content = message,
			CloseButtonText = "CloseBtn".GetLocalized(),
			XamlRoot = base.XamlRoot
		}.ShowAsync();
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

	private async Task DownloadAndInstallPluginAsync(string proxyUrl)
	{
		LightweightPluginService lightweightPlugin = App.GetService<LightweightPluginService>();
		string text = proxyUrl.Split('/').Last();
		if (text.Contains("?"))
		{
			text = text.Split('?')[0];
		}
		if (string.IsNullOrEmpty(text) || !text.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
		{
			text = "CustomPlugin.zip";
		}
		string installBlockReason = lightweightPlugin.GetInstallBlockReason(Path.GetFileNameWithoutExtension(text), null);
		if (installBlockReason != null)
		{
			await ShowInstallBlockedDialogAsync(installBlockReason);
			return;
		}
		string rawGithubUrl = proxyUrl.Replace("https://gh-proxy.org/", "");
		if (rawGithubUrl.Contains("github.com") && rawGithubUrl.Contains("/blob/") && !rawGithubUrl.Contains("?raw=true"))
		{
			rawGithubUrl += "?raw=true";
		}
		string tempPath = Path.Combine(Path.GetTempPath(), text);
		string extractPath = Path.Combine(Path.GetTempPath(), Path.GetFileNameWithoutExtension(text) + "_Extract_" + Guid.NewGuid());
		string pluginsDir = Path.Combine(AppContext.BaseDirectory, "Plugins");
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
			Text = "PluginPage_StatusConnecting".GetLocalized(),
			HorizontalAlignment = HorizontalAlignment.Center
		};
		StackPanel stackPanel = new StackPanel();
		stackPanel.Children.Add(statusText);
		stackPanel.Children.Add(progressBar);
		ContentDialog progressDialog = new ContentDialog
		{
			Title = string.Format("PluginPage_FetchingFormat".GetLocalized(), text),
			Content = stackPanel,
			CloseButtonText = null,
			XamlRoot = base.XamlRoot
		};
		progressDialog.ShowAsync();
		string installTargetDir = null;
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
						throw new Exception("First attempt failed");
					}
				}
				catch
				{
					statusText.Text = "PluginPage_StatusSwitchingLine".GetLocalized();
					usedFallback = true;
					await Task.Delay(1000);
					response = await client.GetAsync(rawGithubUrl, HttpCompletionOption.ResponseHeadersRead);
					if (!response.IsSuccessStatusCode)
					{
						throw new Exception(string.Format("PluginPage_DownloadHttpFailedFormat".GetLocalized(), response.StatusCode));
					}
				}
				using (response)
				{
					long totalBytes = response.Content.Headers.ContentLength ?? (-1);
					long totalRead = 0L;
					byte[] buffer = new byte[8192];
					bool isMoreToRead = true;
					using Stream stream = await response.Content.ReadAsStreamAsync();
					using FileStream fileStream = new FileStream(tempPath, FileMode.Create, FileAccess.Write, FileShare.None, 8192, useAsync: true);
					while (isMoreToRead)
					{
						int num = await stream.ReadAsync(buffer, 0, buffer.Length);
						if (num == 0)
						{
							isMoreToRead = false;
							continue;
						}
						await fileStream.WriteAsync(buffer, 0, num);
						totalRead += num;
						if (totalBytes != -1)
						{
							double num2 = (progressBar.Value = Math.Round((double)totalRead / (double)totalBytes * 100.0, 0));
							string arg = (usedFallback ? "PluginPage_LineBackup".GetLocalized() : "PluginPage_LineMain".GetLocalized());
							statusText.Text = string.Format("PluginPage_StatusDownloadingFormat".GetLocalized(), arg, num2);
						}
					}
				}
			}
			statusText.Text = "PluginPage_StatusExtracting".GetLocalized();
			progressBar.IsIndeterminate = true;
			await Task.Delay(500);
			if (Directory.Exists(extractPath))
			{
				Directory.Delete(extractPath, recursive: true);
			}
			Directory.CreateDirectory(extractPath);
			await Task.Run(delegate
			{
				ZipFile.ExtractToDirectory(tempPath, extractPath);
			});
			try
			{
				File.Delete(tempPath);
			}
			catch
			{
			}
			statusText.Text = "PluginPage_StatusInstalling".GetLocalized();
			string targetFolderName = Path.GetFileNameWithoutExtension(tempPath);
			string finalDestDir = Path.Combine(pluginsDir, targetFolderName);
			string[] directories = Directory.GetDirectories(extractPath);
			string[] files = Directory.GetFiles(extractPath);
			string sourceDirToMove;
			if (directories.Length == 1 && files.Length == 0)
			{
				sourceDirToMove = directories[0];
				targetFolderName = new DirectoryInfo(sourceDirToMove).Name;
				finalDestDir = Path.Combine(pluginsDir, targetFolderName);
			}
			else
			{
				sourceDirToMove = extractPath;
			}
			string dllName = Directory.GetFiles(sourceDirToMove, "*.dll", SearchOption.AllDirectories).Select(Path.GetFileName).FirstOrDefault();
			string installBlockReason2 = lightweightPlugin.GetInstallBlockReason(targetFolderName, dllName);
			if (installBlockReason2 != null)
			{
				progressDialog.Hide();
				await ShowInstallBlockedDialogAsync(installBlockReason2);
				return;
			}
			installTargetDir = finalDestDir;
			string text2 = FileLockHelper.FindLockedFileInDirectory(finalDestDir);
			if (text2 != null)
			{
				progressDialog.Hide();
				await ShowLockedFileDialogAsync(text2);
				return;
			}
			if (Directory.Exists(finalDestDir))
			{
				Directory.Delete(finalDestDir, recursive: true);
			}
			await Task.Run(delegate
			{
				MoveDirectorySafe(sourceDirToMove, finalDestDir);
			});
			try
			{
				if (Directory.Exists(extractPath))
				{
					Directory.Delete(extractPath, recursive: true);
				}
			}
			catch
			{
			}
			ViewModel.StatusMessage = string.Format("PluginPage_InstallSuccess_Format".GetLocalized(), targetFolderName);
			ViewModel.LoadPlugins();
			progressDialog.Hide();
		}
		catch (Exception ex)
		{
			progressDialog.Hide();
			string text3 = FileLockHelper.FindLockedFileInDirectory(installTargetDir);
			if (text3 != null)
			{
				await ShowLockedFileDialogAsync(text3);
				return;
			}
			if (await new ContentDialog
			{
				Title = "PluginPage_DownloadErrorTitle".GetLocalized(),
				Content = string.Format("PluginPage_DownloadErrorContentFormat".GetLocalized(), ex.Message),
				PrimaryButtonText = "PluginPage_ManualDownloadBtn".GetLocalized(),
				CloseButtonText = "CloseBtn".GetLocalized(),
				DefaultButton = ContentDialogButton.Primary,
				XamlRoot = base.XamlRoot
			}.ShowAsync() == ContentDialogResult.Primary)
			{
				try
				{
					await Launcher.LaunchUriAsync(new Uri(rawGithubUrl));
				}
				catch
				{
				}
			}
		}
		finally
		{
			try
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
			catch
			{
			}
		}
	}

	private async void OnInjectionToggled(object sender, RoutedEventArgs e)
	{
		if (!(sender is ToggleSwitch toggleSwitch) || toggleSwitch.IsOn == MainViewModel.UseInjection)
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
		MainViewModel.UseInjection = toggleSwitch.IsOn;
	}

	private void OnOpenDiagnosticsClick(object sender, RoutedEventArgs e)
	{
		new DiagnosticsWindow().Activate();
	}

	private async Task PrepareLayoutModeAsync()
	{
		SyncLayoutTabs();
		if (_layoutInitialized || _layoutPreferenceTouched)
		{
			return;
		}
		_layoutInitialized = true;
		int session = ++_layoutRestoreSession;
		try
		{
			if (_layoutPreferenceLoad == null)
			{
				_layoutPreferenceLoad = ReadLayoutPreferenceAsync();
			}
			bool gridLayout = await _layoutPreferenceLoad;
			if (base.IsLoaded && session == _layoutRestoreSession && !_layoutPreferenceTouched)
			{
				ApplyLayoutMode(gridLayout, animate: false, persist: false);
			}
		}
		catch (Exception)
		{
			_layoutPreferenceLoad = null;
		}
	}

	private void OnListViewModeClick(object sender, RoutedEventArgs e)
	{
		if (!_isGridLayout)
		{
			ConfirmLayoutMode();
		}
		else
		{
			ApplyLayoutMode(gridLayout: false, animate: true, persist: true);
		}
	}

	private void OnGridViewModeClick(object sender, RoutedEventArgs e)
	{
		if (_isGridLayout)
		{
			ConfirmLayoutMode();
		}
		else
		{
			ApplyLayoutMode(gridLayout: true, animate: true, persist: true);
		}
	}

	private void ConfirmLayoutMode()
	{
		_layoutPreferenceTouched = true;
		_layoutPreferenceSave = SaveLayoutPreferenceAsync(_layoutPreferenceSave, _isGridLayout);
		SyncLayoutTabs();
	}

	private void ApplyLayoutMode(bool gridLayout, bool animate, bool persist)
	{
		_isGridLayout = gridLayout;
		PluginListView.Visibility = (gridLayout ? Visibility.Collapsed : Visibility.Visible);
		PluginLayoutGridView.Visibility = ((!gridLayout) ? Visibility.Collapsed : Visibility.Visible);
		SyncLayoutTabs();
		if (persist)
		{
			_layoutPreferenceTouched = true;
			_layoutPreferenceSave = SaveLayoutPreferenceAsync(_layoutPreferenceSave, gridLayout);
		}
		if (!animate)
		{
			_cardEntrance.Stop();
		}
		else
		{
			_cardEntrance.Begin(gridLayout ? ((ListViewBase)PluginLayoutGridView) : ((ListViewBase)PluginListView));
		}
	}

	private void SyncLayoutTabs()
	{
		ListViewModeButton.IsChecked = !_isGridLayout;
		GridViewModeButton.IsChecked = _isGridLayout;
	}

	private void Page_Unloaded(object sender, RoutedEventArgs e)
	{
		_layoutRestoreSession++;
		_cardEntrance.Stop();
	}

	private void OnPluginLayoutContainerChanging(ListViewBase sender, ContainerContentChangingEventArgs args)
	{
		_cardEntrance.ObserveContainer(args);
	}

	private static async Task<bool> ReadLayoutPreferenceAsync()
	{
		object obj = await App.GetService<ILocalSettingsService>().ReadSettingAsync("PluginPageIsGridLayout");
		return obj != null && Convert.ToBoolean(obj);
	}

	private static async Task SaveLayoutPreferenceAsync(Task previous, bool gridLayout)
	{
		_ = 1;
		try
		{
			await previous;
			await App.GetService<ILocalSettingsService>().SaveSettingAsync("PluginPageIsGridLayout", gridLayout);
		}
		catch (Exception)
		{
		}
	}

	private async void Page_Loaded(object sender, RoutedEventArgs e)
	{
		EntranceStoryboard.Begin();
		if (ViewModel.Plugins.Count == 0)
		{
			ViewModel.LoadPlugins();
		}
		await PrepareLayoutModeAsync();
		try
		{
			ILocalSettingsService localSettingsService = App.GetService<ILocalSettingsService>();
			object obj = await localSettingsService.ReadSettingAsync("HasShownSecurityWarning");
			bool b = default(bool);
			int num;
			if (obj is bool)
			{
				b = (bool)obj;
				num = 1;
			}
			else
			{
				num = 0;
			}
			if (((uint)num & (b ? 1u : 0u)) == 0)
			{
				await ShowSecurityWarningDialog();
				await localSettingsService.SaveSettingAsync("HasShownSecurityWarning", value: true);
			}
		}
		catch (Exception)
		{
		}
	}

	private async Task ShowSecurityWarningDialog()
	{
		if (!(base.XamlRoot == null))
		{
			TextBlock content = new TextBlock
			{
				Text = "PluginPage_SecurityWarningContent".GetLocalized(),
				Foreground = new SolidColorBrush(Colors.Red),
				FontWeight = FontWeights.Bold,
				TextWrapping = TextWrapping.Wrap,
				FontSize = 16.0,
				Margin = new Thickness(0.0, 10.0, 0.0, 0.0)
			};
			await new ContentDialog
			{
				Title = "AdminWarningTitle".GetLocalized(),
				Content = content,
				CloseButtonText = "GotItBtn".GetLocalized(),
				DefaultButton = ContentDialogButton.Close,
				XamlRoot = base.XamlRoot
			}.ShowAsync();
		}
	}

	private async void OnConfigClick(object sender, RoutedEventArgs e)
	{
		if (_isConfigNavigating || !(sender is Button { Tag: var tag }) || !(tag is PluginItem { HasConfig: not false } item))
		{
			return;
		}
		Frame frame = base.Frame;
		if (frame == null || frame.Content != this)
		{
			return;
		}
		_isConfigNavigating = true;
		try
		{
			string name = new DirectoryInfo(item.DirectoryPath).Name;
			bool flag = name.Contains("FuFuPlugin", StringComparison.OrdinalIgnoreCase) || name.Contains("FPS", StringComparison.OrdinalIgnoreCase) || name.Contains("YuanShen-UnlockerLite", StringComparison.OrdinalIgnoreCase);
			NavigationView navView = (flag ? FindParentNavigationView(this) : null);
			Type pageType = (flag ? typeof(PluginSettingsPage) : typeof(PluginConfigPage));
			ExitStoryboard.Begin();
			await Task.Delay(300);
			if (frame.Content != this)
			{
				return;
			}
			if (!frame.Navigate(pageType, item, new SuppressNavigationTransitionInfo()))
			{
				ExitStoryboard.Stop();
				EntranceStoryboard.Begin();
			}
			else
			{
				if (!(navView != null))
				{
					return;
				}
				foreach (object menuItem in navView.MenuItems)
				{
					if (menuItem is NavigationViewItem { Tag: var tag2 } navigationViewItem && tag2?.ToString() == "FufuLauncher.ViewModels.PluginSettingsViewModel")
					{
						navView.SelectedItem = navigationViewItem;
						break;
					}
				}
			}
		}
		finally
		{
			_isConfigNavigating = false;
		}
	}

	private NavigationView FindParentNavigationView(DependencyObject child)
	{
		DependencyObject parent = VisualTreeHelper.GetParent(child);
		if (parent == null)
		{
			return null;
		}
		if (parent is NavigationView result)
		{
			return result;
		}
		return FindParentNavigationView(parent);
	}

	private async void OnPluginToggled(object sender, RoutedEventArgs e)
	{
		if (sender is ToggleSwitch { Tag: PluginItem tag } toggleSwitch && toggleSwitch.IsOn != tag.IsEnabled)
		{
			if (toggleSwitch.IsOn && LightweightPluginService.IsMainPluginPackage(Path.GetFileName(tag.DirectoryPath), tag.FileName) && App.GetService<ConstraintService>().IsRestricted)
			{
				toggleSwitch.IsOn = tag.IsEnabled;
				await ShowConstraintBlockedDialogAsync();
			}
			else if (ViewModel.TogglePluginCommand.CanExecute(tag))
			{
				ViewModel.TogglePluginCommand.Execute(tag);
			}
			else
			{
				toggleSwitch.IsOn = tag.IsEnabled;
			}
		}
	}

	private async Task ShowConstraintBlockedDialogAsync()
	{
		string content = await App.GetService<ConstraintService>().GetBlockMessageAsync();
		await new ContentDialog
		{
			Title = "Constraint_BlockedTitle".GetLocalized(),
			Content = content,
			CloseButtonText = "GotItBtn".GetLocalized(),
			XamlRoot = base.XamlRoot
		}.ShowAsync();
	}

	private async void OnRenameClick(object sender, RoutedEventArgs e)
	{
		if (!(sender is MenuFlyoutItem { Tag: var tag }) || !(tag is PluginItem pluginItem))
		{
			return;
		}
		string currentFolderName = new DirectoryInfo(pluginItem.DirectoryPath).Name;
		ContentDialog obj = new ContentDialog
		{
			Title = "PluginPage_RenameFolderTitle".GetLocalized(),
			PrimaryButtonText = "OkBtn".GetLocalized(),
			CloseButtonText = "CancelBtn".GetLocalized(),
			DefaultButton = ContentDialogButton.Primary,
			XamlRoot = base.XamlRoot
		};
		TextBox inputTextBox = (TextBox)(obj.Content = new TextBox
		{
			Text = currentFolderName,
			AcceptsReturn = false
		});
		if (await obj.ShowAsync() == ContentDialogResult.Primary)
		{
			string text = inputTextBox.Text.Trim();
			if (!string.IsNullOrEmpty(text) && text != currentFolderName)
			{
				ViewModel.PerformRename(pluginItem, text);
			}
		}
	}

	private void OnDeleteClick(object sender, RoutedEventArgs e)
	{
		if (sender is MenuFlyoutItem { Tag: PluginItem tag } && ViewModel.DeletePluginCommand.CanExecute(tag))
		{
			ViewModel.DeletePluginCommand.Execute(tag);
		}
	}

	public PluginPage()
	{
		ViewModel = App.GetService<PluginViewModel>();
		MainViewModel = App.GetService<MainViewModel>();
		ControlPanelViewModel = App.GetService<ControlPanelViewModel>();
		InitializeComponent();
		ViewModel.DuplicateDetected += ViewModel_DuplicateDetected;
		WeakReferenceMessenger.Default.Register<ConstraintStateChangedMessage>(this, delegate
		{
			base.DispatcherQueue.TryEnqueue(delegate
			{
				if (base.IsLoaded)
				{
					ViewModel.LoadPlugins();
				}
			});
		});
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Pages/PluginPage.xaml");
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
		{
			Page page = target.As<Page>();
			page.Loaded += Page_Loaded;
			page.Unloaded += Page_Unloaded;
			break;
		}
		case 2:
			EntranceStoryboard = target.As<Storyboard>();
			break;
		case 3:
			ExitStoryboard = target.As<Storyboard>();
			break;
		case 6:
			target.As<MenuFlyoutItem>().Click += OnRenameClick;
			break;
		case 7:
			target.As<MenuFlyoutItem>().Click += OnDeleteClick;
			break;
		case 9:
			target.As<Button>().Click += OnConfigClick;
			break;
		case 10:
			target.As<ToggleSwitch>().Toggled += OnPluginToggled;
			break;
		case 20:
			RootLayoutGrid = target.As<Grid>();
			break;
		case 21:
			RootLayoutScale = target.As<ScaleTransform>();
			break;
		case 22:
			PluginContentScroll = target.As<ScrollViewer>();
			break;
		case 23:
			target.As<Button>().Click += OnOpenDiagnosticsClick;
			break;
		case 24:
			PluginListView = target.As<ListView>();
			PluginListView.ContainerContentChanging += OnPluginLayoutContainerChanging;
			break;
		case 25:
			PluginLayoutGridView = target.As<GridView>();
			PluginLayoutGridView.ContainerContentChanging += OnPluginLayoutContainerChanging;
			break;
		case 29:
			target.As<MenuFlyoutItem>().Click += OnRenameClick;
			break;
		case 30:
			target.As<MenuFlyoutItem>().Click += OnDeleteClick;
			break;
		case 32:
			target.As<Button>().Click += OnConfigClick;
			break;
		case 33:
			target.As<ToggleSwitch>().Toggled += OnPluginToggled;
			break;
		case 41:
			GetPluginsBtn = target.As<AppBarButton>();
			GetPluginsBtn.Click += OnGetPluginsClick;
			break;
		case 42:
			target.As<AppBarButton>().Click += OnFreeCamHelpClick;
			break;
		case 50:
			ListViewModeButton = target.As<ToggleButton>();
			ListViewModeButton.Click += OnListViewModeClick;
			break;
		case 51:
			GridViewModeButton = target.As<ToggleButton>();
			GridViewModeButton.Click += OnGridViewModeClick;
			break;
		case 52:
			target.As<ToggleSwitch>().Toggled += OnInjectionToggled;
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
			PluginPage_obj1_Bindings pluginPage_obj1_Bindings = new PluginPage_obj1_Bindings();
			result = pluginPage_obj1_Bindings;
			pluginPage_obj1_Bindings.SetDataRoot(this);
			pluginPage_obj1_Bindings.SetConverterLookupRoot(this);
			Bindings = pluginPage_obj1_Bindings;
			obj.Loading += pluginPage_obj1_Bindings.Loading;
			break;
		}
		case 5:
		{
			Grid grid2 = (Grid)target;
			PluginPage_obj5_Bindings pluginPage_obj5_Bindings = new PluginPage_obj5_Bindings();
			result = pluginPage_obj5_Bindings;
			pluginPage_obj5_Bindings.SetDataRoot(grid2.DataContext);
			grid2.DataContextChanged += pluginPage_obj5_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(grid2, pluginPage_obj5_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(grid2, pluginPage_obj5_Bindings);
			break;
		}
		case 28:
		{
			Grid grid = (Grid)target;
			PluginPage_obj28_Bindings pluginPage_obj28_Bindings = new PluginPage_obj28_Bindings();
			result = pluginPage_obj28_Bindings;
			pluginPage_obj28_Bindings.SetDataRoot(grid.DataContext);
			grid.DataContextChanged += pluginPage_obj28_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(grid, pluginPage_obj28_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(grid, pluginPage_obj28_Bindings);
			break;
		}
		}
		return result;
	}
}
