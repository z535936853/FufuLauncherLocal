using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using FufuLauncher.Helpers;
using FufuLauncher.Models;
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
using Microsoft.UI.Xaml.Navigation;
using WinRT;
using WinRT.FufuLauncherVtableClasses;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
[WinRTExposedType(typeof(FufuLauncher_Views_PluginPageWinRTTypeDetails))]
public sealed class PluginStorePage : Page, IComponentConnector
{
	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private interface IPluginStorePage_Bindings
	{
		void Initialize();

		void Update();

		void StopTracking();

		void DisconnectUnloadedObject(int connectionId);
	}

	private interface IPluginStorePage_BindingsScopeConnector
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

		public static void Set_Microsoft_UI_Xaml_Controls_AutoSuggestBox_Text(AutoSuggestBox obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.Text = value ?? string.Empty;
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

		public static void Set_Microsoft_UI_Xaml_Controls_ContentControl_Content(ContentControl obj, object value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = XamlBindingHelper.ConvertValue(typeof(object), targetNullValue);
			}
			obj.Content = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_Image_Source(Image obj, ImageSource value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = (ImageSource)XamlBindingHelper.ConvertValue(typeof(ImageSource), targetNullValue);
			}
			obj.Source = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(ToggleButton obj, bool? value, string targetNullValue)
		{
			if (!value.HasValue && targetNullValue != null)
			{
				value = (bool)XamlBindingHelper.ConvertValue(typeof(bool), targetNullValue);
			}
			obj.IsChecked = value;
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
	private class PluginStorePage_obj10_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IPluginStorePage_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class PluginStorePage_obj10_BindingsTracking
		{
			private WeakReference<PluginStorePage_obj10_Bindings> weakRefToBindingObj;

			public PluginStorePage_obj10_BindingsTracking(PluginStorePage_obj10_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<PluginStorePage_obj10_Bindings>(obj);
			}

			public PluginStorePage_obj10_Bindings TryGetBindingObject()
			{
				PluginStorePage_obj10_Bindings target = null;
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
				PluginStorePage_obj10_Bindings pluginStorePage_obj10_Bindings = TryGetBindingObject();
				if (pluginStorePage_obj10_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				PluginStoreItem pluginStoreItem = sender as PluginStoreItem;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (pluginStoreItem != null)
					{
						pluginStorePage_obj10_Bindings.Update_Description(pluginStoreItem.Description, 1073741824);
						pluginStorePage_obj10_Bindings.Update_CanInstall(pluginStoreItem.CanInstall, 1073741824);
						pluginStorePage_obj10_Bindings.Update_ButtonText(pluginStoreItem.ButtonText, 1073741824);
						pluginStorePage_obj10_Bindings.Update_StateIsInstalled(pluginStoreItem.StateIsInstalled, 1073741824);
						pluginStorePage_obj10_Bindings.Update_StateIsUpdateAvailable(pluginStoreItem.StateIsUpdateAvailable, 1073741824);
						pluginStorePage_obj10_Bindings.Update_HasCategory(pluginStoreItem.HasCategory, 1073741824);
						pluginStorePage_obj10_Bindings.Update_HasUpdateType(pluginStoreItem.HasUpdateType, 1073741824);
						pluginStorePage_obj10_Bindings.Update_SizeDisplay(pluginStoreItem.SizeDisplay, 1073741824);
						pluginStorePage_obj10_Bindings.Update_DownloadsDisplay(pluginStoreItem.DownloadsDisplay, 1073741824);
						pluginStorePage_obj10_Bindings.Update_UpdateTypeDisplay(pluginStoreItem.UpdateTypeDisplay, 1073741824);
						pluginStorePage_obj10_Bindings.Update_CategoryDisplay(pluginStoreItem.CategoryDisplay, 1073741824);
						pluginStorePage_obj10_Bindings.Update_IsPrivate(pluginStoreItem.IsPrivate, 1073741824);
						pluginStorePage_obj10_Bindings.Update_Name(pluginStoreItem.Name, 1073741824);
						pluginStorePage_obj10_Bindings.Update_DeveloperVersionDisplay(pluginStoreItem.DeveloperVersionDisplay, 1073741824);
						pluginStorePage_obj10_Bindings.Update_IconUrl(pluginStoreItem.IconUrl, 1073741824);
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
						case 'D':
							if (propertyName == "Description" && pluginStoreItem != null)
							{
								pluginStorePage_obj10_Bindings.Update_Description(pluginStoreItem.Description, 1073741824);
							}
							break;
						case 'H':
							if (propertyName == "HasCategory" && pluginStoreItem != null)
							{
								pluginStorePage_obj10_Bindings.Update_HasCategory(pluginStoreItem.HasCategory, 1073741824);
							}
							break;
						case 'S':
							if (propertyName == "SizeDisplay" && pluginStoreItem != null)
							{
								pluginStorePage_obj10_Bindings.Update_SizeDisplay(pluginStoreItem.SizeDisplay, 1073741824);
							}
							break;
						}
						break;
					case 10:
						switch (propertyName[0])
						{
						case 'C':
							if (propertyName == "CanInstall" && pluginStoreItem != null)
							{
								pluginStorePage_obj10_Bindings.Update_CanInstall(pluginStoreItem.CanInstall, 1073741824);
							}
							break;
						case 'B':
							if (propertyName == "ButtonText" && pluginStoreItem != null)
							{
								pluginStorePage_obj10_Bindings.Update_ButtonText(pluginStoreItem.ButtonText, 1073741824);
							}
							break;
						}
						break;
					case 16:
						switch (propertyName[0])
						{
						case 'S':
							if (propertyName == "StateIsInstalled" && pluginStoreItem != null)
							{
								pluginStorePage_obj10_Bindings.Update_StateIsInstalled(pluginStoreItem.StateIsInstalled, 1073741824);
							}
							break;
						case 'D':
							if (propertyName == "DownloadsDisplay" && pluginStoreItem != null)
							{
								pluginStorePage_obj10_Bindings.Update_DownloadsDisplay(pluginStoreItem.DownloadsDisplay, 1073741824);
							}
							break;
						}
						break;
					case 22:
						if (propertyName == "StateIsUpdateAvailable" && pluginStoreItem != null)
						{
							pluginStorePage_obj10_Bindings.Update_StateIsUpdateAvailable(pluginStoreItem.StateIsUpdateAvailable, 1073741824);
						}
						break;
					case 13:
						if (propertyName == "HasUpdateType" && pluginStoreItem != null)
						{
							pluginStorePage_obj10_Bindings.Update_HasUpdateType(pluginStoreItem.HasUpdateType, 1073741824);
						}
						break;
					case 17:
						if (propertyName == "UpdateTypeDisplay" && pluginStoreItem != null)
						{
							pluginStorePage_obj10_Bindings.Update_UpdateTypeDisplay(pluginStoreItem.UpdateTypeDisplay, 1073741824);
						}
						break;
					case 15:
						if (propertyName == "CategoryDisplay" && pluginStoreItem != null)
						{
							pluginStorePage_obj10_Bindings.Update_CategoryDisplay(pluginStoreItem.CategoryDisplay, 1073741824);
						}
						break;
					case 9:
						if (propertyName == "IsPrivate" && pluginStoreItem != null)
						{
							pluginStorePage_obj10_Bindings.Update_IsPrivate(pluginStoreItem.IsPrivate, 1073741824);
						}
						break;
					case 4:
						if (propertyName == "Name" && pluginStoreItem != null)
						{
							pluginStorePage_obj10_Bindings.Update_Name(pluginStoreItem.Name, 1073741824);
						}
						break;
					case 23:
						if (propertyName == "DeveloperVersionDisplay" && pluginStoreItem != null)
						{
							pluginStorePage_obj10_Bindings.Update_DeveloperVersionDisplay(pluginStoreItem.DeveloperVersionDisplay, 1073741824);
						}
						break;
					case 7:
						if (propertyName == "IconUrl" && pluginStoreItem != null)
						{
							pluginStorePage_obj10_Bindings.Update_IconUrl(pluginStoreItem.IconUrl, 1073741824);
						}
						break;
					case 5:
					case 6:
					case 8:
					case 12:
					case 14:
					case 18:
					case 19:
					case 20:
					case 21:
						break;
					}
				}
			}

			public void UpdateChildListeners_(PluginStoreItem obj)
			{
				PluginStorePage_obj10_Bindings pluginStorePage_obj10_Bindings = TryGetBindingObject();
				if (pluginStorePage_obj10_Bindings != null)
				{
					if (pluginStorePage_obj10_Bindings.dataRoot != null)
					{
						((INotifyPropertyChanged)pluginStorePage_obj10_Bindings.dataRoot).PropertyChanged -= PropertyChanged_;
					}
					if (obj != null)
					{
						pluginStorePage_obj10_Bindings.dataRoot = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_;
					}
				}
			}
		}

		private PluginStoreItem dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private ResourceDictionary localResources;

		private WeakReference<FrameworkElement> converterLookupRoot;

		private bool removedDataContextHandler;

		private WeakReference obj10;

		private TextBlock obj11;

		private Button obj12;

		private Button obj13;

		private Button obj14;

		private Border obj15;

		private Border obj16;

		private TextBlock obj17;

		private TextBlock obj18;

		private TextBlock obj19;

		private TextBlock obj20;

		private Border obj21;

		private TextBlock obj22;

		private TextBlock obj23;

		private Image obj24;

		private PluginStorePage_obj10_BindingsTracking bindingsTracking;

		public PluginStorePage_obj10_Bindings()
		{
			bindingsTracking = new PluginStorePage_obj10_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 10:
				obj10 = new WeakReference(target.As<Border>());
				break;
			case 11:
				obj11 = target.As<TextBlock>();
				break;
			case 12:
				obj12 = target.As<Button>();
				break;
			case 13:
				obj13 = target.As<Button>();
				break;
			case 14:
				obj14 = target.As<Button>();
				break;
			case 15:
				obj15 = target.As<Border>();
				break;
			case 16:
				obj16 = target.As<Border>();
				break;
			case 17:
				obj17 = target.As<TextBlock>();
				break;
			case 18:
				obj18 = target.As<TextBlock>();
				break;
			case 19:
				obj19 = target.As<TextBlock>();
				break;
			case 20:
				obj20 = target.As<TextBlock>();
				break;
			case 21:
				obj21 = target.As<Border>();
				break;
			case 22:
				obj22 = target.As<TextBlock>();
				break;
			case 23:
				obj23 = target.As<TextBlock>();
				break;
			case 24:
				obj24 = target.As<Image>();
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
					Border border = obj10.Target as Border;
					if (border != null)
					{
						border.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<PluginStoreItem>(), 1 << phase);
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
				dataRoot = newDataRoot.As<PluginStoreItem>();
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

		private void Update_(PluginStoreItem obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_(obj);
			if (obj != null && (phase & -1073741823) != 0)
			{
				Update_Description(obj.Description, phase);
				Update_CanInstall(obj.CanInstall, phase);
				Update_ButtonText(obj.ButtonText, phase);
				Update_StateIsInstalled(obj.StateIsInstalled, phase);
				Update_StateIsUpdateAvailable(obj.StateIsUpdateAvailable, phase);
				Update_HasCategory(obj.HasCategory, phase);
				Update_HasUpdateType(obj.HasUpdateType, phase);
				Update_SizeDisplay(obj.SizeDisplay, phase);
				Update_DownloadsDisplay(obj.DownloadsDisplay, phase);
				Update_UpdateTypeDisplay(obj.UpdateTypeDisplay, phase);
				Update_CategoryDisplay(obj.CategoryDisplay, phase);
				Update_IsPrivate(obj.IsPrivate, phase);
				Update_Name(obj.Name, phase);
				Update_DeveloperVersionDisplay(obj.DeveloperVersionDisplay, phase);
				Update_IconUrl(obj.IconUrl, phase);
			}
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_FrameworkElement_Tag(obj12, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_FrameworkElement_Tag(obj13, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_FrameworkElement_Tag(obj14, obj, null);
			}
		}

		private void Update_Description(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj11, obj, null);
			}
		}

		private void Update_CanInstall(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				Update_CanInstall_Cast_CanInstall_To_Visibility((!obj) ? Visibility.Collapsed : Visibility.Visible, phase);
			}
		}

		private void Update_CanInstall_Cast_CanInstall_To_Visibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj12, obj);
			}
		}

		private void Update_ButtonText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ContentControl_Content(obj12, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ContentControl_Content(obj13, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ContentControl_Content(obj14, obj, null);
			}
		}

		private void Update_StateIsInstalled(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				Update_StateIsInstalled_Cast_StateIsInstalled_To_Visibility((!obj) ? Visibility.Collapsed : Visibility.Visible, phase);
			}
		}

		private void Update_StateIsInstalled_Cast_StateIsInstalled_To_Visibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj13, obj);
			}
		}

		private void Update_StateIsUpdateAvailable(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				Update_StateIsUpdateAvailable_Cast_StateIsUpdateAvailable_To_Visibility((!obj) ? Visibility.Collapsed : Visibility.Visible, phase);
			}
		}

		private void Update_StateIsUpdateAvailable_Cast_StateIsUpdateAvailable_To_Visibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj14, obj);
			}
		}

		private void Update_HasCategory(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				Update_HasCategory_Cast_HasCategory_To_Visibility((!obj) ? Visibility.Collapsed : Visibility.Visible, phase);
			}
		}

		private void Update_HasCategory_Cast_HasCategory_To_Visibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj15, obj);
			}
		}

		private void Update_HasUpdateType(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				Update_HasUpdateType_Cast_HasUpdateType_To_Visibility((!obj) ? Visibility.Collapsed : Visibility.Visible, phase);
			}
		}

		private void Update_HasUpdateType_Cast_HasUpdateType_To_Visibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj16, obj);
			}
		}

		private void Update_SizeDisplay(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj17, obj, null);
			}
		}

		private void Update_DownloadsDisplay(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj18, obj, null);
			}
		}

		private void Update_UpdateTypeDisplay(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj19, obj, null);
			}
		}

		private void Update_CategoryDisplay(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj20, obj, null);
			}
		}

		private void Update_IsPrivate(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				Update_IsPrivate_Cast_IsPrivate_To_Visibility((!obj) ? Visibility.Collapsed : Visibility.Visible, phase);
			}
		}

		private void Update_IsPrivate_Cast_IsPrivate_To_Visibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj21, obj);
			}
		}

		private void Update_Name(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj22, obj, null);
			}
		}

		private void Update_DeveloperVersionDisplay(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj23, obj, null);
			}
		}

		private void Update_IconUrl(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Image_Source(obj24, (ImageSource)LookupConverter("StringToImageSourceConverter").Convert(obj, typeof(ImageSource), null, null), null);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class PluginStorePage_obj71_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IPluginStorePage_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class PluginStorePage_obj71_BindingsTracking
		{
			private WeakReference<PluginStorePage_obj71_Bindings> weakRefToBindingObj;

			public PluginStorePage_obj71_BindingsTracking(PluginStorePage_obj71_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<PluginStorePage_obj71_Bindings>(obj);
			}

			public PluginStorePage_obj71_Bindings TryGetBindingObject()
			{
				PluginStorePage_obj71_Bindings target = null;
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
				PluginStorePage_obj71_Bindings pluginStorePage_obj71_Bindings = TryGetBindingObject();
				if (pluginStorePage_obj71_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				PluginStoreCategory pluginStoreCategory = sender as PluginStoreCategory;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (pluginStoreCategory != null)
					{
						pluginStorePage_obj71_Bindings.Update_IsSelected(pluginStoreCategory.IsSelected, 1073741824);
					}
				}
				else if (propertyName == "IsSelected" && pluginStoreCategory != null)
				{
					pluginStorePage_obj71_Bindings.Update_IsSelected(pluginStoreCategory.IsSelected, 1073741824);
				}
			}

			public void UpdateChildListeners_(PluginStoreCategory obj)
			{
				PluginStorePage_obj71_Bindings pluginStorePage_obj71_Bindings = TryGetBindingObject();
				if (pluginStorePage_obj71_Bindings != null)
				{
					if (pluginStorePage_obj71_Bindings.dataRoot != null)
					{
						((INotifyPropertyChanged)pluginStorePage_obj71_Bindings.dataRoot).PropertyChanged -= PropertyChanged_;
					}
					if (obj != null)
					{
						pluginStorePage_obj71_Bindings.dataRoot = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_;
					}
				}
			}
		}

		private PluginStoreCategory dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj71;

		private FontIcon obj72;

		private TextBlock obj73;

		private PluginStorePage_obj71_BindingsTracking bindingsTracking;

		public PluginStorePage_obj71_Bindings()
		{
			bindingsTracking = new PluginStorePage_obj71_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 71:
				obj71 = new WeakReference(target.As<ToggleButton>());
				break;
			case 72:
				obj72 = target.As<FontIcon>();
				break;
			case 73:
				obj73 = target.As<TextBlock>();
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
					ToggleButton toggleButton = obj71.Target as ToggleButton;
					if (toggleButton != null)
					{
						toggleButton.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<PluginStoreCategory>(), 1 << phase);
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
				dataRoot = newDataRoot.As<PluginStoreCategory>();
				return true;
			}
			return false;
		}

		private void Update_(PluginStoreCategory obj, int phase)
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
					Update_Icon(obj.Icon, phase);
					Update_DisplayName(obj.DisplayName, phase);
				}
			}
			if ((phase & -2147483647) != 0 && obj71.Target as ToggleButton != null)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_FrameworkElement_Tag(obj71.Target as ToggleButton, obj, null);
			}
		}

		private void Update_IsSelected(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0 && obj71.Target as ToggleButton != null)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(obj71.Target as ToggleButton, obj, null);
			}
		}

		private void Update_Icon(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_FontIcon_Glyph(obj72, obj, null);
			}
		}

		private void Update_DisplayName(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj73, obj, null);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
	[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
	private class PluginStorePage_obj1_Bindings : IComponentConnector, IPluginStorePage_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class PluginStorePage_obj1_BindingsTracking
		{
			private WeakReference<PluginStorePage_obj1_Bindings> weakRefToBindingObj;

			private PluginStoreViewModel cache_ViewModel;

			private ObservableCollection<PluginStoreItem> cache_ViewModel_Plugins;

			private ObservableCollection<PluginStoreCategory> cache_ViewModel_Categories;

			public PluginStorePage_obj1_BindingsTracking(PluginStorePage_obj1_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<PluginStorePage_obj1_Bindings>(obj);
			}

			public PluginStorePage_obj1_Bindings TryGetBindingObject()
			{
				PluginStorePage_obj1_Bindings target = null;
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
				UpdateChildListeners_ViewModel_Categories(null);
			}

			public void PropertyChanged_ViewModel(object sender, PropertyChangedEventArgs e)
			{
				PluginStorePage_obj1_Bindings pluginStorePage_obj1_Bindings = TryGetBindingObject();
				if (pluginStorePage_obj1_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				PluginStoreViewModel pluginStoreViewModel = sender as PluginStoreViewModel;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (pluginStoreViewModel != null)
					{
						pluginStorePage_obj1_Bindings.Update_ViewModel_ShowPagination(pluginStoreViewModel.ShowPagination, 1073741824);
						pluginStorePage_obj1_Bindings.Update_ViewModel_CanGoPrev(pluginStoreViewModel.CanGoPrev, 1073741824);
						pluginStorePage_obj1_Bindings.Update_ViewModel_PageInfo(pluginStoreViewModel.PageInfo, 1073741824);
						pluginStorePage_obj1_Bindings.Update_ViewModel_CanGoNext(pluginStoreViewModel.CanGoNext, 1073741824);
						pluginStorePage_obj1_Bindings.Update_ViewModel_CanInteractWithStore(pluginStoreViewModel.CanInteractWithStore, 1073741824);
						pluginStorePage_obj1_Bindings.Update_ViewModel_Plugins(pluginStoreViewModel.Plugins, 1073741824);
						pluginStorePage_obj1_Bindings.Update_ViewModel_ShowGrid(pluginStoreViewModel.ShowGrid, 1073741824);
						pluginStorePage_obj1_Bindings.Update_ViewModel_ShowSkeleton(pluginStoreViewModel.ShowSkeleton, 1073741824);
						pluginStorePage_obj1_Bindings.Update_ViewModel_ShowEmpty(pluginStoreViewModel.ShowEmpty, 1073741824);
						pluginStorePage_obj1_Bindings.Update_ViewModel_ShowError(pluginStoreViewModel.ShowError, 1073741824);
						pluginStorePage_obj1_Bindings.Update_ViewModel_ErrorMessage(pluginStoreViewModel.ErrorMessage, 1073741824);
						pluginStorePage_obj1_Bindings.Update_ViewModel_StatusMessage(pluginStoreViewModel.StatusMessage, 1073741824);
						pluginStorePage_obj1_Bindings.Update_ViewModel_Categories(pluginStoreViewModel.Categories, 1073741824);
						pluginStorePage_obj1_Bindings.Update_ViewModel_SearchText(pluginStoreViewModel.SearchText, 1073741824);
						pluginStorePage_obj1_Bindings.Update_ViewModel_IsMirrorAccelerationEnabled(pluginStoreViewModel.IsMirrorAccelerationEnabled, 1073741824);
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
						switch (propertyName[5])
						{
						case 'P':
							if (propertyName == "CanGoPrev" && pluginStoreViewModel != null)
							{
								pluginStorePage_obj1_Bindings.Update_ViewModel_CanGoPrev(pluginStoreViewModel.CanGoPrev, 1073741824);
							}
							break;
						case 'N':
							if (propertyName == "CanGoNext" && pluginStoreViewModel != null)
							{
								pluginStorePage_obj1_Bindings.Update_ViewModel_CanGoNext(pluginStoreViewModel.CanGoNext, 1073741824);
							}
							break;
						case 'm':
							if (propertyName == "ShowEmpty" && pluginStoreViewModel != null)
							{
								pluginStorePage_obj1_Bindings.Update_ViewModel_ShowEmpty(pluginStoreViewModel.ShowEmpty, 1073741824);
							}
							break;
						case 'r':
							if (propertyName == "ShowError" && pluginStoreViewModel != null)
							{
								pluginStorePage_obj1_Bindings.Update_ViewModel_ShowError(pluginStoreViewModel.ShowError, 1073741824);
							}
							break;
						}
						break;
					case 8:
						switch (propertyName[0])
						{
						case 'P':
							if (propertyName == "PageInfo" && pluginStoreViewModel != null)
							{
								pluginStorePage_obj1_Bindings.Update_ViewModel_PageInfo(pluginStoreViewModel.PageInfo, 1073741824);
							}
							break;
						case 'S':
							if (propertyName == "ShowGrid" && pluginStoreViewModel != null)
							{
								pluginStorePage_obj1_Bindings.Update_ViewModel_ShowGrid(pluginStoreViewModel.ShowGrid, 1073741824);
							}
							break;
						}
						break;
					case 12:
						switch (propertyName[0])
						{
						case 'S':
							if (propertyName == "ShowSkeleton" && pluginStoreViewModel != null)
							{
								pluginStorePage_obj1_Bindings.Update_ViewModel_ShowSkeleton(pluginStoreViewModel.ShowSkeleton, 1073741824);
							}
							break;
						case 'E':
							if (propertyName == "ErrorMessage" && pluginStoreViewModel != null)
							{
								pluginStorePage_obj1_Bindings.Update_ViewModel_ErrorMessage(pluginStoreViewModel.ErrorMessage, 1073741824);
							}
							break;
						}
						break;
					case 10:
						switch (propertyName[0])
						{
						case 'C':
							if (propertyName == "Categories" && pluginStoreViewModel != null)
							{
								pluginStorePage_obj1_Bindings.Update_ViewModel_Categories(pluginStoreViewModel.Categories, 1073741824);
							}
							break;
						case 'S':
							if (propertyName == "SearchText" && pluginStoreViewModel != null)
							{
								pluginStorePage_obj1_Bindings.Update_ViewModel_SearchText(pluginStoreViewModel.SearchText, 1073741824);
							}
							break;
						}
						break;
					case 14:
						if (propertyName == "ShowPagination" && pluginStoreViewModel != null)
						{
							pluginStorePage_obj1_Bindings.Update_ViewModel_ShowPagination(pluginStoreViewModel.ShowPagination, 1073741824);
						}
						break;
					case 20:
						if (propertyName == "CanInteractWithStore" && pluginStoreViewModel != null)
						{
							pluginStorePage_obj1_Bindings.Update_ViewModel_CanInteractWithStore(pluginStoreViewModel.CanInteractWithStore, 1073741824);
						}
						break;
					case 7:
						if (propertyName == "Plugins" && pluginStoreViewModel != null)
						{
							pluginStorePage_obj1_Bindings.Update_ViewModel_Plugins(pluginStoreViewModel.Plugins, 1073741824);
						}
						break;
					case 13:
						if (propertyName == "StatusMessage" && pluginStoreViewModel != null)
						{
							pluginStorePage_obj1_Bindings.Update_ViewModel_StatusMessage(pluginStoreViewModel.StatusMessage, 1073741824);
						}
						break;
					case 27:
						if (propertyName == "IsMirrorAccelerationEnabled" && pluginStoreViewModel != null)
						{
							pluginStorePage_obj1_Bindings.Update_ViewModel_IsMirrorAccelerationEnabled(pluginStoreViewModel.IsMirrorAccelerationEnabled, 1073741824);
						}
						break;
					}
				}
			}

			public void UpdateChildListeners_ViewModel(PluginStoreViewModel obj)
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

			public void UpdateChildListeners_ViewModel_Plugins(ObservableCollection<PluginStoreItem> obj)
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

			public void PropertyChanged_ViewModel_Categories(object sender, PropertyChangedEventArgs e)
			{
				if (TryGetBindingObject() != null)
				{
					string.IsNullOrEmpty(e.PropertyName);
				}
			}

			public void CollectionChanged_ViewModel_Categories(object sender, NotifyCollectionChangedEventArgs e)
			{
				TryGetBindingObject();
			}

			public void UpdateChildListeners_ViewModel_Categories(ObservableCollection<PluginStoreCategory> obj)
			{
				if (obj != cache_ViewModel_Categories)
				{
					if (cache_ViewModel_Categories != null)
					{
						((INotifyPropertyChanged)cache_ViewModel_Categories).PropertyChanged -= PropertyChanged_ViewModel_Categories;
						((INotifyCollectionChanged)cache_ViewModel_Categories).CollectionChanged -= CollectionChanged_ViewModel_Categories;
						cache_ViewModel_Categories = null;
					}
					if (obj != null)
					{
						cache_ViewModel_Categories = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel_Categories;
						((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ViewModel_Categories;
					}
				}
			}

			public void RegisterTwoWayListener_74(AutoSuggestBox sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(AutoSuggestBox.TextProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_74_Text();
				});
			}

			public void RegisterTwoWayListener_78(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_78_IsOn();
				});
			}
		}

		private PluginStorePage dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private Grid obj48;

		private Button obj49;

		private TextBlock obj50;

		private Button obj51;

		private GridView obj54;

		private GridView obj55;

		private StackPanel obj56;

		private StackPanel obj57;

		private TextBlock obj58;

		private TextBlock obj61;

		private ItemsControl obj69;

		private AutoSuggestBox obj74;

		private ToggleSwitch obj78;

		private PluginStorePage_obj1_BindingsTracking bindingsTracking;

		public PluginStorePage_obj1_Bindings()
		{
			bindingsTracking = new PluginStorePage_obj1_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 48:
				obj48 = target.As<Grid>();
				break;
			case 49:
				obj49 = target.As<Button>();
				break;
			case 50:
				obj50 = target.As<TextBlock>();
				break;
			case 51:
				obj51 = target.As<Button>();
				break;
			case 54:
				obj54 = target.As<GridView>();
				break;
			case 55:
				obj55 = target.As<GridView>();
				break;
			case 56:
				obj56 = target.As<StackPanel>();
				break;
			case 57:
				obj57 = target.As<StackPanel>();
				break;
			case 58:
				obj58 = target.As<TextBlock>();
				break;
			case 61:
				obj61 = target.As<TextBlock>();
				break;
			case 69:
				obj69 = target.As<ItemsControl>();
				break;
			case 74:
				obj74 = target.As<AutoSuggestBox>();
				bindingsTracking.RegisterTwoWayListener_74(obj74);
				break;
			case 78:
				obj78 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_78(obj78);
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
				dataRoot = newDataRoot.As<PluginStorePage>();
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

		private void Update_(PluginStorePage obj, int phase)
		{
			if (obj != null)
			{
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel(obj.ViewModel, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_SkeletonItems(obj.SkeletonItems, phase);
				}
			}
		}

		private void Update_ViewModel(PluginStoreViewModel obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel(obj);
			if (obj != null && (phase & -1073741823) != 0)
			{
				Update_ViewModel_ShowPagination(obj.ShowPagination, phase);
				Update_ViewModel_CanGoPrev(obj.CanGoPrev, phase);
				Update_ViewModel_PageInfo(obj.PageInfo, phase);
				Update_ViewModel_CanGoNext(obj.CanGoNext, phase);
				Update_ViewModel_CanInteractWithStore(obj.CanInteractWithStore, phase);
				Update_ViewModel_Plugins(obj.Plugins, phase);
				Update_ViewModel_ShowGrid(obj.ShowGrid, phase);
				Update_ViewModel_ShowSkeleton(obj.ShowSkeleton, phase);
				Update_ViewModel_ShowEmpty(obj.ShowEmpty, phase);
				Update_ViewModel_ShowError(obj.ShowError, phase);
				Update_ViewModel_ErrorMessage(obj.ErrorMessage, phase);
				Update_ViewModel_StatusMessage(obj.StatusMessage, phase);
				Update_ViewModel_Categories(obj.Categories, phase);
				Update_ViewModel_SearchText(obj.SearchText, phase);
				Update_ViewModel_IsMirrorAccelerationEnabled(obj.IsMirrorAccelerationEnabled, phase);
			}
		}

		private void Update_ViewModel_ShowPagination(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				Update_ViewModel_ShowPagination_Cast_ShowPagination_To_Visibility((!obj) ? Visibility.Collapsed : Visibility.Visible, phase);
			}
		}

		private void Update_ViewModel_ShowPagination_Cast_ShowPagination_To_Visibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj48, obj);
			}
		}

		private void Update_ViewModel_CanGoPrev(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(obj49, obj);
			}
		}

		private void Update_ViewModel_PageInfo(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj50, obj, null);
			}
		}

		private void Update_ViewModel_CanGoNext(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(obj51, obj);
			}
		}

		private void Update_ViewModel_CanInteractWithStore(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(obj54, obj);
			}
		}

		private void Update_ViewModel_Plugins(ObservableCollection<PluginStoreItem> obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel_Plugins(obj);
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj54, obj, null);
			}
		}

		private void Update_ViewModel_ShowGrid(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				Update_ViewModel_ShowGrid_Cast_ShowGrid_To_Visibility((!obj) ? Visibility.Collapsed : Visibility.Visible, phase);
			}
		}

		private void Update_ViewModel_ShowGrid_Cast_ShowGrid_To_Visibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj54, obj);
			}
		}

		private void Update_SkeletonItems(IReadOnlyList<int> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj55, obj, null);
			}
		}

		private void Update_ViewModel_ShowSkeleton(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				Update_ViewModel_ShowSkeleton_Cast_ShowSkeleton_To_Visibility((!obj) ? Visibility.Collapsed : Visibility.Visible, phase);
			}
		}

		private void Update_ViewModel_ShowSkeleton_Cast_ShowSkeleton_To_Visibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj55, obj);
			}
		}

		private void Update_ViewModel_ShowEmpty(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				Update_ViewModel_ShowEmpty_Cast_ShowEmpty_To_Visibility((!obj) ? Visibility.Collapsed : Visibility.Visible, phase);
			}
		}

		private void Update_ViewModel_ShowEmpty_Cast_ShowEmpty_To_Visibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj56, obj);
			}
		}

		private void Update_ViewModel_ShowError(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				Update_ViewModel_ShowError_Cast_ShowError_To_Visibility((!obj) ? Visibility.Collapsed : Visibility.Visible, phase);
			}
		}

		private void Update_ViewModel_ShowError_Cast_ShowError_To_Visibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj57, obj);
			}
		}

		private void Update_ViewModel_ErrorMessage(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj58, obj, null);
			}
		}

		private void Update_ViewModel_StatusMessage(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj61, obj, null);
			}
		}

		private void Update_ViewModel_Categories(ObservableCollection<PluginStoreCategory> obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel_Categories(obj);
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj69, obj, null);
			}
		}

		private void Update_ViewModel_SearchText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_AutoSuggestBox_Text(obj74, obj, null);
			}
		}

		private void Update_ViewModel_IsMirrorAccelerationEnabled(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj78, obj);
			}
		}

		private void UpdateTwoWay_74_Text()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.SearchText = obj74.Text;
			}
		}

		private void UpdateTwoWay_78_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.IsMirrorAccelerationEnabled = obj78.IsOn;
			}
		}
	}

	private static readonly string CurrentAppVersion = Assembly.GetEntryAssembly()?.GetName().Version?.ToString() ?? "1.0.0.0";

	private readonly CardEntranceAnimator _cardEntrance = new CardEntranceAnimator("PluginStorePage");

	private bool _isSubscribed;

	private bool _cardEntranceQueued;

	private bool _cardEntrancePending;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Storyboard EntranceStoryboard;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Storyboard ExitStoryboard;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Storyboard SkeletonPulseStoryboard;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Storyboard RefreshSpinStoryboard;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Storyboard ResultsFadeOutStoryboard;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Storyboard ResultsFadeInStoryboard;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid RootLayoutGrid;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ScaleTransform RootLayoutScale;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel ContentPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button PrevPageBtn;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock PageInfoText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button NextPageBtn;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid ResultsHost;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TranslateTransform ResultsTranslate;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private GridView PluginGridView;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private GridView SkeletonHost;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button SortButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private FontIcon RefreshIcon;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private RotateTransform RefreshIconRotate;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock SortLabel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private RadioMenuFlyoutItem SortPopularItem;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private RadioMenuFlyoutItem SortNewestItem;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private AutoSuggestBox SearchBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private IPluginStorePage_Bindings Bindings;

	public PluginStoreViewModel ViewModel { get; }

	public IReadOnlyList<int> SkeletonItems { get; } = new int[6] { 0, 1, 2, 3, 4, 5 };

	public PluginStorePage()
	{
		ViewModel = App.GetService<PluginStoreViewModel>();
		InitializeComponent();
	}

	private async void Page_Loaded(object sender, RoutedEventArgs e)
	{
		EntranceStoryboard.Begin();
		SyncSortUi();
		SubscribeViewModel();
		UpdateLoadingAnimations();
		if (ViewModel.Plugins.Count == 0)
		{
			await ViewModel.InitializeAsync();
		}
	}

	private void Page_Unloaded(object sender, RoutedEventArgs e)
	{
		UnsubscribeViewModel();
		_cardEntrance.Stop();
		SkeletonPulseStoryboard.Stop();
		RefreshSpinStoryboard.Stop();
		ResultsFadeOutStoryboard.Stop();
		ResultsFadeInStoryboard.Stop();
	}

	protected override void OnNavigatedFrom(NavigationEventArgs e)
	{
		UnsubscribeViewModel();
		base.OnNavigatedFrom(e);
	}

	private void SubscribeViewModel()
	{
		if (!_isSubscribed)
		{
			ViewModel.PropertyChanged += OnViewModelPropertyChanged;
			ViewModel.Plugins.CollectionChanged += OnPluginsCollectionChanged;
			_isSubscribed = true;
		}
	}

	private void UnsubscribeViewModel()
	{
		if (_isSubscribed)
		{
			ViewModel.PropertyChanged -= OnViewModelPropertyChanged;
			ViewModel.Plugins.CollectionChanged -= OnPluginsCollectionChanged;
			_isSubscribed = false;
		}
	}

	private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
	{
		bool flag;
		switch (e.PropertyName)
		{
		case "IsLoading":
		case "ShowSkeleton":
		case "IsRefreshing":
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		if (flag)
		{
			UpdateLoadingAnimations();
		}
		if (e.PropertyName == "ShowGrid" && _cardEntrancePending && !_cardEntranceQueued)
		{
			TryRunCardEntrance();
		}
	}

	private void OnPluginsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
	{
		_cardEntrancePending = true;
		if (e.Action == NotifyCollectionChangedAction.Reset)
		{
			ScheduleCardEntrance();
		}
	}

	private void ScheduleCardEntrance()
	{
		if (!_cardEntranceQueued)
		{
			_cardEntranceQueued = true;
			base.DispatcherQueue.TryEnqueue(delegate
			{
				_cardEntranceQueued = false;
				TryRunCardEntrance();
			});
		}
	}

	private void TryRunCardEntrance()
	{
		if (!ViewModel.ShowGrid)
		{
			_cardEntrancePending = true;
			return;
		}
		_cardEntrancePending = false;
		_cardEntrance.Begin(PluginGridView);
	}

	private void OnPluginGridContainerChanging(ListViewBase sender, ContainerContentChangingEventArgs args)
	{
		_cardEntrance.ObserveContainer(args);
	}

	private void UpdateLoadingAnimations()
	{
		if (ViewModel.ShowSkeleton)
		{
			SkeletonPulseStoryboard.Begin();
		}
		else
		{
			SkeletonPulseStoryboard.Stop();
		}
		if (ViewModel.IsLoading)
		{
			RefreshSpinStoryboard.Begin();
		}
		else
		{
			RefreshSpinStoryboard.Stop();
			RefreshIconRotate.Angle = 0.0;
		}
		if (ViewModel.IsRefreshing)
		{
			ResultsFadeOutStoryboard.Begin();
		}
		else if (!ViewModel.IsLoading)
		{
			ResultsFadeInStoryboard.Begin();
		}
	}

	private void OnContentScrollViewerSizeChanged(object sender, SizeChangedEventArgs e)
	{
		double num = ContentPanel.Margin.Left + ContentPanel.Margin.Right;
		double val = e.NewSize.Width - num;
		ContentPanel.Width = Math.Max(320.0, Math.Min(ContentPanel.MaxWidth, val));
	}

	private void SyncSortUi()
	{
		bool flag = string.Equals(ViewModel.SortMode, "newest", StringComparison.OrdinalIgnoreCase);
		SortNewestItem.IsChecked = flag;
		SortPopularItem.IsChecked = !flag;
		SortLabel.Text = (flag ? SortNewestItem.Text : SortPopularItem.Text);
	}

	private async void OnSearchQuerySubmitted(AutoSuggestBox sender, AutoSuggestBoxQuerySubmittedEventArgs args)
	{
		ViewModel.CurrentPage = 1;
		await ViewModel.LoadPluginsAsync();
	}

	private async void OnUploadPluginClick(object sender, RoutedEventArgs e)
	{
		await Task.CompletedTask;
	}

	private void OnAddPrivatePluginClick(object sender, RoutedEventArgs e)
	{
		ViewModel.AddPrivatePluginCommand.Execute(null);
	}

	private void OnLuaTestClick(object sender, RoutedEventArgs e)
	{
		ViewModel.LuaTestCommand.Execute(null);
	}

	private async void OnRefreshClick(object sender, RoutedEventArgs e)
	{
		await ViewModel.InitializeAsync();
	}

	private async void OnResetFiltersClick(object sender, RoutedEventArgs e)
	{
		ViewModel.SearchText = string.Empty;
		ViewModel.SelectedCategory = ViewModel.Categories.FirstOrDefault();
		ViewModel.CurrentPage = 1;
		await ViewModel.LoadPluginsAsync();
	}

	private async void OnSortClick(object sender, RoutedEventArgs e)
	{
		if (sender is MenuFlyoutItem { Tag: string tag } menuFlyoutItem)
		{
			SortLabel.Text = menuFlyoutItem.Text;
			ViewModel.SortMode = tag;
			ViewModel.CurrentPage = 1;
			await ViewModel.LoadPluginsAsync();
		}
	}

	private async void OnCategoryClick(object sender, RoutedEventArgs e)
	{
		if (sender is ToggleButton { Tag: PluginStoreCategory tag })
		{
			ViewModel.SelectedCategory = tag;
			ViewModel.CurrentPage = 1;
			await ViewModel.LoadPluginsAsync();
		}
	}

	private async void OnPrevPageClick(object sender, RoutedEventArgs e)
	{
		if (ViewModel.CanGoPrev)
		{
			await ViewModel.GoToPageAsync(ViewModel.CurrentPage - 1);
		}
	}

	private async void OnNextPageClick(object sender, RoutedEventArgs e)
	{
		if (ViewModel.CanGoNext)
		{
			await ViewModel.GoToPageAsync(ViewModel.CurrentPage + 1);
		}
	}

	private async void OnInstallButtonClick(object sender, RoutedEventArgs e)
	{
		if (sender is Button { Tag: PluginStoreItem tag })
		{
			await ShowPluginDetailDialogAsync(tag);
		}
	}

	private async void OnInstalledButtonClick(object sender, RoutedEventArgs e)
	{
		if (sender is Button { Tag: PluginStoreItem tag })
		{
			await ShowPluginDetailDialogAsync(tag);
		}
	}

	private async void OnPluginItemClick(object sender, ItemClickEventArgs e)
	{
		if (e.ClickedItem is PluginStoreItem item)
		{
			await ShowPluginDetailDialogAsync(item);
		}
	}

	private async Task ShowPluginDetailDialogAsync(PluginStoreItem item)
	{
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 16.0,
			Padding = new Thickness(0.0, 4.0, 0.0, 4.0)
		};
		stackPanel.Children.Add(BuildDetailHeader(item));
		stackPanel.Children.Add(BuildDetailDivider());
		if (!string.IsNullOrWhiteSpace(item.Description))
		{
			stackPanel.Children.Add(new TextBlock
			{
				Text = item.Description,
				TextWrapping = TextWrapping.Wrap,
				FontSize = 14.0,
				Opacity = 0.9,
				LineHeight = 22.0
			});
		}
		StackPanel stackPanel2 = new StackPanel
		{
			Spacing = 10.0
		};
		stackPanel2.Children.Add(CreateInfoRow("PluginStoreVersion".GetLocalized(), item.VersionDisplay));
		stackPanel2.Children.Add(CreateInfoRow("PluginStoreDeveloper".GetLocalized(), item.Developer));
		stackPanel2.Children.Add(CreateInfoRow("PluginStoreSize".GetLocalized(), item.SizeDisplay));
		stackPanel2.Children.Add(CreateInfoRow("PluginStoreDownloads".GetLocalized(), item.DownloadsDisplay));
		if (item.HasCategory)
		{
			stackPanel2.Children.Add(CreateInfoRow("PluginStoreCategoryLabel".GetLocalized(), item.CategoryDisplay));
		}
		if (item.HasUpdateType)
		{
			stackPanel2.Children.Add(CreateInfoRow("PluginStoreUpdateType".GetLocalized(), item.UpdateTypeDisplay));
		}
		if (!string.IsNullOrWhiteSpace(item.MinAppVersion))
		{
			Grid grid = CreateInfoRow("PluginStoreMinAppVersion".GetLocalized(), "v" + item.MinAppVersion);
			if (!IsVersionSatisfied(CurrentAppVersion, item.MinAppVersion) && grid.Children[1] is TextBlock textBlock)
			{
				textBlock.Text = string.Format("PluginStoreVersionTooLow".GetLocalized(), item.MinAppVersion, CurrentAppVersion);
				textBlock.Foreground = new SolidColorBrush(Colors.OrangeRed);
				textBlock.TextWrapping = TextWrapping.Wrap;
				textBlock.TextTrimming = TextTrimming.None;
			}
			stackPanel2.Children.Add(grid);
		}
		if (item.IsPrivate)
		{
			stackPanel2.Children.Add(CreateInfoRow("PluginStoreVisibility".GetLocalized(), "PluginStorePrivatePlugin".GetLocalized()));
		}
		stackPanel.Children.Add(stackPanel2);
		if (item.HasDependencies)
		{
			stackPanel.Children.Add(BuildDetailDivider());
			stackPanel.Children.Add(CreateSubHeader("PluginStoreDependencies".GetLocalized()));
			StackPanel stackPanel3 = new StackPanel
			{
				Spacing = 6.0
			};
			foreach (PluginDependency item2 in item.Dependencies.Where((PluginDependency d) => !d.IsEmpty))
			{
				stackPanel3.Children.Add(new TextBlock
				{
					Text = item2.ToString(),
					FontSize = 13.0,
					Opacity = 0.75,
					TextWrapping = TextWrapping.Wrap
				});
			}
			stackPanel.Children.Add(stackPanel3);
		}
		if (!string.IsNullOrEmpty(item.LongDescription))
		{
			stackPanel.Children.Add(BuildDetailDivider());
			stackPanel.Children.Add(CreateSubHeader("PluginStoreLongDescription".GetLocalized()));
			stackPanel.Children.Add(new TextBlock
			{
				Text = item.LongDescription,
				TextWrapping = TextWrapping.Wrap,
				FontSize = 13.0,
				Opacity = 0.75,
				LineHeight = 20.0
			});
		}
		ScrollViewer content = new ScrollViewer
		{
			MaxHeight = 520.0,
			Content = stackPanel,
			VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
			HorizontalScrollMode = ScrollMode.Disabled
		};
		bool isInstalledOrUpdate = item.State == StorePluginState.Installed || item.State == StorePluginState.UpdateAvailable;
		bool isUpdate = item.State == StorePluginState.UpdateAvailable;
		if (await new ContentDialog
		{
			Title = item.Name,
			Content = content,
			PrimaryButtonText = (isUpdate ? "PluginStoreUpdateNow".GetLocalized() : (isInstalledOrUpdate ? "PluginStoreUninstall".GetLocalized() : "PluginStoreInstallPlugin".GetLocalized())),
			SecondaryButtonText = "PluginStoreCancel".GetLocalized(),
			DefaultButton = ContentDialogButton.Primary,
			XamlRoot = base.XamlRoot
		}.ShowAsync() == ContentDialogResult.Primary)
		{
			if (isUpdate)
			{
				ViewModel.InstallCommand.Execute(item);
			}
			else if (isInstalledOrUpdate)
			{
				ViewModel.UninstallCommand.Execute(item);
			}
			else
			{
				ViewModel.InstallCommand.Execute(item);
			}
		}
	}

	private static Grid BuildDetailHeader(PluginStoreItem item)
	{
		Grid obj = new Grid
		{
			ColumnDefinitions = 
			{
				new ColumnDefinition
				{
					Width = GridLength.Auto
				},
				new ColumnDefinition
				{
					Width = new GridLength(1.0, GridUnitType.Star)
				}
			}
		};
		Border border = new Border
		{
			Width = 56.0,
			Height = 56.0,
			CornerRadius = new CornerRadius(12.0),
			VerticalAlignment = VerticalAlignment.Top,
			Background = TryGetBrush("CardBackgroundFillColorDefaultBrush")
		};
		Grid grid = new Grid
		{
			Children = { (UIElement)new FontIcon
			{
				Glyph = "\ue74c",
				FontSize = 22.0,
				Opacity = 0.6
			} }
		};
		if (!string.IsNullOrWhiteSpace(item.IconUrl) && Uri.TryCreate(item.IconUrl, UriKind.Absolute, out Uri result))
		{
			grid.Children.Add(new Image
			{
				Source = new BitmapImage(result),
				Stretch = Stretch.UniformToFill
			});
		}
		border.Child = grid;
		Grid.SetColumn(border, 0);
		obj.Children.Add(border);
		StackPanel stackPanel = new StackPanel
		{
			Margin = new Thickness(16.0, 0.0, 0.0, 0.0),
			VerticalAlignment = VerticalAlignment.Center,
			Spacing = 4.0
		};
		stackPanel.Children.Add(new TextBlock
		{
			Text = item.Name,
			FontSize = 18.0,
			FontWeight = FontWeights.SemiBold,
			TextWrapping = TextWrapping.Wrap
		});
		stackPanel.Children.Add(new TextBlock
		{
			Text = item.DeveloperVersionDisplay,
			FontSize = 12.0,
			Opacity = 0.6,
			TextWrapping = TextWrapping.Wrap
		});
		Grid.SetColumn(stackPanel, 1);
		obj.Children.Add(stackPanel);
		return obj;
	}

	private static Border BuildDetailDivider()
	{
		return new Border
		{
			Height = 1.0,
			Opacity = 0.5,
			Background = TryGetBrush("DividerStrokeColorDefaultBrush")
		};
	}

	private static Brush? TryGetBrush(string key)
	{
		if (!Application.Current.Resources.TryGetValue(key, out var value))
		{
			return null;
		}
		return value as Brush;
	}

	private static TextBlock CreateSubHeader(string text)
	{
		return new TextBlock
		{
			Text = text,
			FontSize = 14.0,
			FontWeight = FontWeights.SemiBold
		};
	}

	private static Grid CreateInfoRow(string label, string value)
	{
		Grid obj = new Grid
		{
			ColumnDefinitions = 
			{
				new ColumnDefinition
				{
					Width = new GridLength(120.0)
				},
				new ColumnDefinition
				{
					Width = new GridLength(1.0, GridUnitType.Star)
				}
			}
		};
		TextBlock textBlock = new TextBlock
		{
			Text = label,
			FontSize = 13.0,
			Opacity = 0.55,
			VerticalAlignment = VerticalAlignment.Center
		};
		Grid.SetColumn(textBlock, 0);
		TextBlock textBlock2 = new TextBlock
		{
			Text = value,
			FontSize = 13.0,
			FontWeight = FontWeights.SemiBold,
			VerticalAlignment = VerticalAlignment.Center,
			Margin = new Thickness(16.0, 0.0, 0.0, 0.0),
			TextWrapping = TextWrapping.NoWrap,
			TextTrimming = TextTrimming.CharacterEllipsis
		};
		Grid.SetColumn(textBlock2, 1);
		obj.Children.Add(textBlock);
		obj.Children.Add(textBlock2);
		return obj;
	}

	private static bool IsVersionSatisfied(string currentVersion, string minVersion)
	{
		if (!AppVersionHelper.TryParseVersion(currentVersion, out Version version) || !AppVersionHelper.TryParseVersion(minVersion, out Version version2))
		{
			return true;
		}
		return version >= version2;
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Pages/PluginStorePage.xaml");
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
		case 4:
			SkeletonPulseStoryboard = target.As<Storyboard>();
			break;
		case 5:
			RefreshSpinStoryboard = target.As<Storyboard>();
			break;
		case 6:
			ResultsFadeOutStoryboard = target.As<Storyboard>();
			break;
		case 7:
			ResultsFadeInStoryboard = target.As<Storyboard>();
			break;
		case 12:
			target.As<Button>().Click += OnInstallButtonClick;
			break;
		case 13:
			target.As<Button>().Click += OnInstalledButtonClick;
			break;
		case 14:
			target.As<Button>().Click += OnInstallButtonClick;
			break;
		case 44:
			RootLayoutGrid = target.As<Grid>();
			break;
		case 45:
			RootLayoutScale = target.As<ScaleTransform>();
			break;
		case 46:
			target.As<ScrollViewer>().SizeChanged += OnContentScrollViewerSizeChanged;
			break;
		case 47:
			ContentPanel = target.As<StackPanel>();
			break;
		case 49:
			PrevPageBtn = target.As<Button>();
			PrevPageBtn.Click += OnPrevPageClick;
			break;
		case 50:
			PageInfoText = target.As<TextBlock>();
			break;
		case 51:
			NextPageBtn = target.As<Button>();
			NextPageBtn.Click += OnNextPageClick;
			break;
		case 52:
			ResultsHost = target.As<Grid>();
			break;
		case 53:
			ResultsTranslate = target.As<TranslateTransform>();
			break;
		case 54:
			PluginGridView = target.As<GridView>();
			PluginGridView.ContainerContentChanging += OnPluginGridContainerChanging;
			PluginGridView.ItemClick += OnPluginItemClick;
			break;
		case 55:
			SkeletonHost = target.As<GridView>();
			break;
		case 59:
			target.As<Button>().Click += OnRefreshClick;
			break;
		case 60:
			target.As<Button>().Click += OnResetFiltersClick;
			break;
		case 62:
			SortButton = target.As<Button>();
			break;
		case 63:
			target.As<Button>().Click += OnRefreshClick;
			break;
		case 64:
			RefreshIcon = target.As<FontIcon>();
			break;
		case 65:
			RefreshIconRotate = target.As<RotateTransform>();
			break;
		case 66:
			SortLabel = target.As<TextBlock>();
			break;
		case 67:
			SortPopularItem = target.As<RadioMenuFlyoutItem>();
			SortPopularItem.Click += OnSortClick;
			break;
		case 68:
			SortNewestItem = target.As<RadioMenuFlyoutItem>();
			SortNewestItem.Click += OnSortClick;
			break;
		case 71:
			target.As<ToggleButton>().Click += OnCategoryClick;
			break;
		case 74:
			SearchBox = target.As<AutoSuggestBox>();
			SearchBox.QuerySubmitted += OnSearchQuerySubmitted;
			break;
		case 75:
			target.As<Button>().Click += OnUploadPluginClick;
			break;
		case 76:
			target.As<MenuFlyoutItem>().Click += OnAddPrivatePluginClick;
			break;
		case 77:
			target.As<MenuFlyoutItem>().Click += OnLuaTestClick;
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
			PluginStorePage_obj1_Bindings pluginStorePage_obj1_Bindings = new PluginStorePage_obj1_Bindings();
			result = pluginStorePage_obj1_Bindings;
			pluginStorePage_obj1_Bindings.SetDataRoot(this);
			Bindings = pluginStorePage_obj1_Bindings;
			obj.Loading += pluginStorePage_obj1_Bindings.Loading;
			break;
		}
		case 10:
		{
			Border border = (Border)target;
			PluginStorePage_obj10_Bindings pluginStorePage_obj10_Bindings = new PluginStorePage_obj10_Bindings();
			result = pluginStorePage_obj10_Bindings;
			pluginStorePage_obj10_Bindings.SetDataRoot(border.DataContext);
			pluginStorePage_obj10_Bindings.SetConverterLookupRoot(this);
			border.DataContextChanged += pluginStorePage_obj10_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(border, pluginStorePage_obj10_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(border, pluginStorePage_obj10_Bindings);
			break;
		}
		case 71:
		{
			ToggleButton toggleButton = (ToggleButton)target;
			PluginStorePage_obj71_Bindings pluginStorePage_obj71_Bindings = new PluginStorePage_obj71_Bindings();
			result = pluginStorePage_obj71_Bindings;
			pluginStorePage_obj71_Bindings.SetDataRoot(toggleButton.DataContext);
			toggleButton.DataContextChanged += pluginStorePage_obj71_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(toggleButton, pluginStorePage_obj71_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(toggleButton, pluginStorePage_obj71_Bindings);
			break;
		}
		}
		return result;
	}
}
