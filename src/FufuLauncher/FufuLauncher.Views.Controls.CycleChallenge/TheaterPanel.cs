using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using FufuLauncher.Models.CycleChallenge;
using FufuLauncher.Models.CycleChallenge.Mapping;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Markup;
using WinRT;
using WinRT.FufuLauncherVtableClasses;

namespace FufuLauncher.Views.Controls.CycleChallenge;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
[WinRTExposedType(typeof(FufuLauncher_Views_Controls_CycleChallenge_SpiralAbyssPanelWinRTTypeDetails))]
public sealed class TheaterPanel : UserControl, IComponentConnector
{
	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private interface ITheaterPanel_Bindings
	{
		void Initialize();

		void Update();

		void StopTracking();

		void DisconnectUnloadedObject(int connectionId);
	}

	private interface ITheaterPanel_BindingsScopeConnector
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

		public static void Set_Microsoft_UI_Xaml_Controls_ItemsRepeater_ItemsSource(ItemsRepeater obj, object value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = XamlBindingHelper.ConvertValue(typeof(object), targetNullValue);
			}
			obj.ItemsSource = value;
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

		public static void Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_AvatarId(AvatarCard obj, int value)
		{
			obj.AvatarId = value;
		}

		public static void Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_IconUrl(AvatarCard obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.IconUrl = value ?? string.Empty;
		}

		public static void Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_Rarity(AvatarCard obj, int value)
		{
			obj.Rarity = value;
		}

		public static void Set_FufuLauncher_Views_Controls_CycleChallenge_RemoteImage_Source(RemoteImage obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.Source = value ?? string.Empty;
		}

		public static void Set_Microsoft_UI_Xaml_FrameworkElement_Tag(FrameworkElement obj, object value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = XamlBindingHelper.ConvertValue(typeof(object), targetNullValue);
			}
			obj.Tag = value;
		}

		public static void Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_Caption(AvatarCard obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.Caption = value ?? string.Empty;
		}

		public static void Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_CharacterName(AvatarCard obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.CharacterName = value ?? string.Empty;
		}

		public static void Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_Level(AvatarCard obj, int value)
		{
			obj.Level = value;
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class TheaterPanel_obj17_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, ITheaterPanel_Bindings
	{
		private TheaterBuff dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private ResourceDictionary localResources;

		private WeakReference<FrameworkElement> converterLookupRoot;

		private bool removedDataContextHandler;

		private WeakReference obj17;

		private TextBlock obj18;

		private RichTextBlock obj19;

		private RemoteImage obj20;

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 17:
				obj17 = new WeakReference(target.As<Grid>());
				break;
			case 18:
				obj18 = target.As<TextBlock>();
				break;
			case 19:
				obj19 = target.As<RichTextBlock>();
				break;
			case 20:
				obj20 = target.As<RemoteImage>();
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
					Grid grid = obj17.Target as Grid;
					if (grid != null)
					{
						grid.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<TheaterBuff>(), 1 << phase);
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
				dataRoot = newDataRoot.As<TheaterBuff>();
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

		private void Update_(TheaterBuff obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_Name(obj.Name, phase);
				Update_IconUrl(obj.IconUrl, phase);
				Update_HasIcon(obj.HasIcon, phase);
			}
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_FrameworkElement_Tag(obj19, obj, null);
			}
		}

		private void Update_Name(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj18, obj, null);
			}
		}

		private void Update_IconUrl(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_RemoteImage_Source(obj20, obj, null);
			}
		}

		private void Update_HasIcon(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj20, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class TheaterPanel_obj24_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, ITheaterPanel_Bindings
	{
		private TheaterSplendourBuff dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private ResourceDictionary localResources;

		private WeakReference<FrameworkElement> converterLookupRoot;

		private bool removedDataContextHandler;

		private WeakReference obj24;

		private TextBlock obj25;

		private RichTextBlock obj26;

		private RemoteImage obj27;

		private Border obj28;

		private TextBlock obj29;

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 24:
				obj24 = new WeakReference(target.As<Grid>());
				break;
			case 25:
				obj25 = target.As<TextBlock>();
				break;
			case 26:
				obj26 = target.As<RichTextBlock>();
				break;
			case 27:
				obj27 = target.As<RemoteImage>();
				break;
			case 28:
				obj28 = target.As<Border>();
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
					Grid grid = obj24.Target as Grid;
					if (grid != null)
					{
						grid.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<TheaterSplendourBuff>(), 1 << phase);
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
				dataRoot = newDataRoot.As<TheaterSplendourBuff>();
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

		private void Update_(TheaterSplendourBuff obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_Name(obj.Name, phase);
				Update_IconUrl(obj.IconUrl, phase);
				Update_HasIcon(obj.HasIcon, phase);
				Update_HasLevel(obj.HasLevel, phase);
				Update_LevelText(obj.LevelText, phase);
			}
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_FrameworkElement_Tag(obj26, obj, null);
			}
		}

		private void Update_Name(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj25, obj, null);
			}
		}

		private void Update_IconUrl(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_RemoteImage_Source(obj27, obj, null);
			}
		}

		private void Update_HasIcon(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj27, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_HasLevel(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj28, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_LevelText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj29, obj, null);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class TheaterPanel_obj31_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, ITheaterPanel_Bindings
	{
		private TheaterAvatar dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj31;

		public void Connect(int connectionId, object target)
		{
			if (connectionId == 31)
			{
				obj31 = new WeakReference(target.As<AvatarCard>());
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
					AvatarCard avatarCard = obj31.Target as AvatarCard;
					if (avatarCard != null)
					{
						avatarCard.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<TheaterAvatar>(), 1 << phase);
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
				dataRoot = newDataRoot.As<TheaterAvatar>();
				return true;
			}
			return false;
		}

		private void Update_(TheaterAvatar obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_AvatarId(obj.AvatarId, phase);
				Update_TypeText(obj.TypeText, phase);
				Update_DisplayName(obj.DisplayName, phase);
				Update_IconUrl(obj.IconUrl, phase);
				Update_Level(obj.Level, phase);
				Update_Rarity(obj.Rarity, phase);
			}
		}

		private void Update_AvatarId(int obj, int phase)
		{
			if ((phase & -2147483647) != 0 && obj31.Target as AvatarCard != null)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_AvatarId(obj31.Target as AvatarCard, obj);
			}
		}

		private void Update_TypeText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0 && obj31.Target as AvatarCard != null)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_Caption(obj31.Target as AvatarCard, obj, null);
			}
		}

		private void Update_DisplayName(string obj, int phase)
		{
			if ((phase & -2147483647) != 0 && obj31.Target as AvatarCard != null)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_CharacterName(obj31.Target as AvatarCard, obj, null);
			}
		}

		private void Update_IconUrl(string obj, int phase)
		{
			if ((phase & -2147483647) != 0 && obj31.Target as AvatarCard != null)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_IconUrl(obj31.Target as AvatarCard, obj, null);
			}
		}

		private void Update_Level(int obj, int phase)
		{
			if ((phase & -2147483647) != 0 && obj31.Target as AvatarCard != null)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_Level(obj31.Target as AvatarCard, obj);
			}
		}

		private void Update_Rarity(int obj, int phase)
		{
			if ((phase & -2147483647) != 0 && obj31.Target as AvatarCard != null)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_Rarity(obj31.Target as AvatarCard, obj);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class TheaterPanel_obj34_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, ITheaterPanel_Bindings
	{
		private TheaterEnemy dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private ResourceDictionary localResources;

		private WeakReference<FrameworkElement> converterLookupRoot;

		private bool removedDataContextHandler;

		private WeakReference obj34;

		private RemoteImage obj35;

		private TextBlock obj36;

		private TextBlock obj37;

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 34:
				obj34 = new WeakReference(target.As<StackPanel>());
				break;
			case 35:
				obj35 = target.As<RemoteImage>();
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
					StackPanel stackPanel = obj34.Target as StackPanel;
					if (stackPanel != null)
					{
						stackPanel.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<TheaterEnemy>(), 1 << phase);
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
				dataRoot = newDataRoot.As<TheaterEnemy>();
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

		private void Update_(TheaterEnemy obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_IconUrl(obj.IconUrl, phase);
				Update_DisplayName(obj.DisplayName, phase);
				Update_LevelText(obj.LevelText, phase);
				Update_HasLevel(obj.HasLevel, phase);
			}
		}

		private void Update_IconUrl(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_RemoteImage_Source(obj35, obj, null);
			}
		}

		private void Update_DisplayName(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj36, obj, null);
			}
		}

		private void Update_LevelText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj37, obj, null);
			}
		}

		private void Update_HasLevel(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj37, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class TheaterPanel_obj10_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, ITheaterPanel_Bindings
	{
		private TheaterRound dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private ResourceDictionary localResources;

		private WeakReference<FrameworkElement> converterLookupRoot;

		private bool removedDataContextHandler;

		private WeakReference obj10;

		private StackPanel obj11;

		private ItemsControl obj12;

		private StackPanel obj13;

		private StackPanel obj14;

		private ItemsControl obj15;

		private RichTextBlock obj21;

		private ItemsControl obj22;

		private ItemsControl obj32;

		private TextBlock obj38;

		private RemoteImage obj39;

		private TextBlock obj40;

		private RemoteImage obj41;

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 10:
				obj10 = new WeakReference(target.As<Border>());
				break;
			case 11:
				obj11 = target.As<StackPanel>();
				break;
			case 12:
				obj12 = target.As<ItemsControl>();
				break;
			case 13:
				obj13 = target.As<StackPanel>();
				break;
			case 14:
				obj14 = target.As<StackPanel>();
				break;
			case 15:
				obj15 = target.As<ItemsControl>();
				break;
			case 21:
				obj21 = target.As<RichTextBlock>();
				break;
			case 22:
				obj22 = target.As<ItemsControl>();
				break;
			case 32:
				obj32 = target.As<ItemsControl>();
				break;
			case 38:
				obj38 = target.As<TextBlock>();
				break;
			case 39:
				obj39 = target.As<RemoteImage>();
				break;
			case 40:
				obj40 = target.As<TextBlock>();
				break;
			case 41:
				obj41 = target.As<RemoteImage>();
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
			Update_(item.As<TheaterRound>(), 1 << phase);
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
				dataRoot = newDataRoot.As<TheaterRound>();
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

		private void Update_(TheaterRound obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_HasEnemies(obj.HasEnemies, phase);
				Update_Avatars(obj.Avatars, phase);
				Update_HasSplendour(obj.HasSplendour, phase);
				Update_HasChoiceCards(obj.HasChoiceCards, phase);
				Update_ChoiceCards(obj.ChoiceCards, phase);
				Update_SplendourSummary(obj.SplendourSummary, phase);
				Update_HasSplendourSummary(obj.HasSplendourSummary, phase);
				Update_SplendourBuffs(obj.SplendourBuffs, phase);
				Update_Enemies(obj.Enemies, phase);
				Update_FinishTimeText(obj.FinishTimeText, phase);
				Update_HasFinishTime(obj.HasFinishTime, phase);
				Update_MedalIconPath(obj.MedalIconPath, phase);
				Update_HasMedalIcon(obj.HasMedalIcon, phase);
				Update_Title(obj.Title, phase);
				Update_TarotIconPath(obj.TarotIconPath, phase);
				Update_HasTarotIcon(obj.HasTarotIcon, phase);
			}
		}

		private void Update_HasEnemies(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj11, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_Avatars(IReadOnlyList<TheaterAvatar> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj12, obj, null);
			}
		}

		private void Update_HasSplendour(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj13, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_HasChoiceCards(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj14, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_ChoiceCards(IReadOnlyList<TheaterBuff> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj15, obj, null);
			}
		}

		private void Update_SplendourSummary(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_FrameworkElement_Tag(obj21, obj, null);
			}
		}

		private void Update_HasSplendourSummary(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj21, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_SplendourBuffs(IReadOnlyList<TheaterSplendourBuff> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj22, obj, null);
			}
		}

		private void Update_Enemies(IReadOnlyList<TheaterEnemy> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj32, obj, null);
			}
		}

		private void Update_FinishTimeText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj38, obj, null);
			}
		}

		private void Update_HasFinishTime(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj38, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_MedalIconPath(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_RemoteImage_Source(obj39, obj, null);
			}
		}

		private void Update_HasMedalIcon(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj39, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_Title(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj40, obj, null);
			}
		}

		private void Update_TarotIconPath(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_RemoteImage_Source(obj41, obj, null);
			}
		}

		private void Update_HasTarotIcon(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj41, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class TheaterPanel_obj44_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, ITheaterPanel_Bindings
	{
		private TheaterAvatar dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj44;

		public void Connect(int connectionId, object target)
		{
			if (connectionId == 44)
			{
				obj44 = new WeakReference(target.As<AvatarCard>());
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
					AvatarCard avatarCard = obj44.Target as AvatarCard;
					if (avatarCard != null)
					{
						avatarCard.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<TheaterAvatar>(), 1 << phase);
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
				dataRoot = newDataRoot.As<TheaterAvatar>();
				return true;
			}
			return false;
		}

		private void Update_(TheaterAvatar obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_AvatarId(obj.AvatarId, phase);
				Update_TypeText(obj.TypeText, phase);
				Update_DisplayName(obj.DisplayName, phase);
				Update_IconUrl(obj.IconUrl, phase);
				Update_Level(obj.Level, phase);
				Update_Rarity(obj.Rarity, phase);
			}
		}

		private void Update_AvatarId(int obj, int phase)
		{
			if ((phase & -2147483647) != 0 && obj44.Target as AvatarCard != null)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_AvatarId(obj44.Target as AvatarCard, obj);
			}
		}

		private void Update_TypeText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0 && obj44.Target as AvatarCard != null)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_Caption(obj44.Target as AvatarCard, obj, null);
			}
		}

		private void Update_DisplayName(string obj, int phase)
		{
			if ((phase & -2147483647) != 0 && obj44.Target as AvatarCard != null)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_CharacterName(obj44.Target as AvatarCard, obj, null);
			}
		}

		private void Update_IconUrl(string obj, int phase)
		{
			if ((phase & -2147483647) != 0 && obj44.Target as AvatarCard != null)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_IconUrl(obj44.Target as AvatarCard, obj, null);
			}
		}

		private void Update_Level(int obj, int phase)
		{
			if ((phase & -2147483647) != 0 && obj44.Target as AvatarCard != null)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_Level(obj44.Target as AvatarCard, obj);
			}
		}

		private void Update_Rarity(int obj, int phase)
		{
			if ((phase & -2147483647) != 0 && obj44.Target as AvatarCard != null)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_Rarity(obj44.Target as AvatarCard, obj);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class TheaterPanel_obj51_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, ITheaterPanel_Bindings
	{
		private TheaterAvatarDamage dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj51;

		public void Connect(int connectionId, object target)
		{
			if (connectionId == 51)
			{
				obj51 = new WeakReference(target.As<AvatarCard>());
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
					AvatarCard avatarCard = obj51.Target as AvatarCard;
					if (avatarCard != null)
					{
						avatarCard.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<TheaterAvatarDamage>(), 1 << phase);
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
				dataRoot = newDataRoot.As<TheaterAvatarDamage>();
				return true;
			}
			return false;
		}

		private void Update_(TheaterAvatarDamage obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_AvatarId(obj.AvatarId, phase);
				Update_IconUrl(obj.IconUrl, phase);
				Update_Rarity(obj.Rarity, phase);
			}
		}

		private void Update_AvatarId(int obj, int phase)
		{
			if ((phase & -2147483647) != 0 && obj51.Target as AvatarCard != null)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_AvatarId(obj51.Target as AvatarCard, obj);
			}
		}

		private void Update_IconUrl(string obj, int phase)
		{
			if ((phase & -2147483647) != 0 && obj51.Target as AvatarCard != null)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_IconUrl(obj51.Target as AvatarCard, obj, null);
			}
		}

		private void Update_Rarity(int obj, int phase)
		{
			if ((phase & -2147483647) != 0 && obj51.Target as AvatarCard != null)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_Rarity(obj51.Target as AvatarCard, obj);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class TheaterPanel_obj63_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, ITheaterPanel_Bindings
	{
		private TheaterMedalIcon dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj63;

		public void Connect(int connectionId, object target)
		{
			if (connectionId == 63)
			{
				obj63 = new WeakReference(target.As<RemoteImage>());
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
					RemoteImage remoteImage = obj63.Target as RemoteImage;
					if (remoteImage != null)
					{
						remoteImage.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<TheaterMedalIcon>(), 1 << phase);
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
				dataRoot = newDataRoot.As<TheaterMedalIcon>();
				return true;
			}
			return false;
		}

		private void Update_(TheaterMedalIcon obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_IconPath(obj.IconPath, phase);
			}
		}

		private void Update_IconPath(string obj, int phase)
		{
			if ((phase & -2147483647) != 0 && obj63.Target as RemoteImage != null)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_RemoteImage_Source(obj63.Target as RemoteImage, obj, null);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
	[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
	private class TheaterPanel_obj1_Bindings : IComponentConnector, ITheaterPanel_Bindings
	{
		private TheaterPanel dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private ResourceDictionary localResources;

		private WeakReference<FrameworkElement> converterLookupRoot;

		private StackPanel obj2;

		private StackPanel obj3;

		private Border obj4;

		private Border obj5;

		private Border obj6;

		private TextBlock obj7;

		private ItemsRepeater obj8;

		private ItemsRepeater obj42;

		private TextBlock obj45;

		private StackPanel obj46;

		private StackPanel obj47;

		private StackPanel obj48;

		private ItemsControl obj49;

		private AvatarCard obj52;

		private TextBlock obj53;

		private AvatarCard obj54;

		private TextBlock obj55;

		private AvatarCard obj56;

		private TextBlock obj57;

		private TextBlock obj58;

		private TextBlock obj59;

		private TextBlock obj60;

		private ItemsControl obj61;

		private TextBlock obj64;

		private TextBlock obj65;

		private RemoteImage obj66;

		private TextBlock obj67;

		private TextBlock obj68;

		private TextBlock obj69;

		private TextBlock obj70;

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 2:
				obj2 = target.As<StackPanel>();
				break;
			case 3:
				obj3 = target.As<StackPanel>();
				break;
			case 4:
				obj4 = target.As<Border>();
				break;
			case 5:
				obj5 = target.As<Border>();
				break;
			case 6:
				obj6 = target.As<Border>();
				break;
			case 7:
				obj7 = target.As<TextBlock>();
				break;
			case 8:
				obj8 = target.As<ItemsRepeater>();
				break;
			case 42:
				obj42 = target.As<ItemsRepeater>();
				break;
			case 45:
				obj45 = target.As<TextBlock>();
				break;
			case 46:
				obj46 = target.As<StackPanel>();
				break;
			case 47:
				obj47 = target.As<StackPanel>();
				break;
			case 48:
				obj48 = target.As<StackPanel>();
				break;
			case 49:
				obj49 = target.As<ItemsControl>();
				break;
			case 52:
				obj52 = target.As<AvatarCard>();
				break;
			case 53:
				obj53 = target.As<TextBlock>();
				break;
			case 54:
				obj54 = target.As<AvatarCard>();
				break;
			case 55:
				obj55 = target.As<TextBlock>();
				break;
			case 56:
				obj56 = target.As<AvatarCard>();
				break;
			case 57:
				obj57 = target.As<TextBlock>();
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
				obj61 = target.As<ItemsControl>();
				break;
			case 64:
				obj64 = target.As<TextBlock>();
				break;
			case 65:
				obj65 = target.As<TextBlock>();
				break;
			case 66:
				obj66 = target.As<RemoteImage>();
				break;
			case 67:
				obj67 = target.As<TextBlock>();
				break;
			case 68:
				obj68 = target.As<TextBlock>();
				break;
			case 69:
				obj69 = target.As<TextBlock>();
				break;
			case 70:
				obj70 = target.As<TextBlock>();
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
		}

		public void DisconnectUnloadedObject(int connectionId)
		{
			throw new ArgumentException("No unloadable elements to disconnect.");
		}

		public bool SetDataRoot(object newDataRoot)
		{
			if (newDataRoot != null)
			{
				dataRoot = newDataRoot.As<TheaterPanel>();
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

		private void Update_(TheaterPanel obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_Display(obj.Display, phase);
			}
		}

		private void Update_Display(RoleCombatDisplay obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_Display_HasState(obj.HasState, phase);
				Update_Display_ShowContent(obj.ShowContent, phase);
				Update_Display_ShowBattleStats(obj.ShowBattleStats, phase);
				Update_Display_HasBackupAvatars(obj.HasBackupAvatars, phase);
				Update_Display_HasRounds(obj.HasRounds, phase);
				Update_Display_HasNoRounds(obj.HasNoRounds, phase);
				Update_Display_Rounds(obj.Rounds, phase);
				Update_Display_BackupAvatars(obj.BackupAvatars, phase);
				Update_Display_BattleTotalTimeText(obj.BattleTotalTimeText, phase);
				Update_Display_HasBattleTotalTime(obj.HasBattleTotalTime, phase);
				Update_Display_HasMaxDamage(obj.HasMaxDamage, phase);
				Update_Display_HasMaxDefeat(obj.HasMaxDefeat, phase);
				Update_Display_HasMaxTakeDamage(obj.HasMaxTakeDamage, phase);
				Update_Display_ShortestClear(obj.ShortestClear, phase);
				Update_Display_HasShortestClear(obj.HasShortestClear, phase);
				Update_Display_MaxTakeDamageAvatarId(obj.MaxTakeDamageAvatarId, phase);
				Update_Display_MaxTakeDamageIconUrl(obj.MaxTakeDamageIconUrl, phase);
				Update_Display_MaxTakeDamageRarity(obj.MaxTakeDamageRarity, phase);
				Update_Display_MaxTakeDamageValueText(obj.MaxTakeDamageValueText, phase);
				Update_Display_MaxDefeatAvatarId(obj.MaxDefeatAvatarId, phase);
				Update_Display_MaxDefeatIconUrl(obj.MaxDefeatIconUrl, phase);
				Update_Display_MaxDefeatRarity(obj.MaxDefeatRarity, phase);
				Update_Display_MaxDefeatValueText(obj.MaxDefeatValueText, phase);
				Update_Display_MaxDamageAvatarId(obj.MaxDamageAvatarId, phase);
				Update_Display_MaxDamageIconUrl(obj.MaxDamageIconUrl, phase);
				Update_Display_MaxDamageRarity(obj.MaxDamageRarity, phase);
				Update_Display_MaxDamageValueText(obj.MaxDamageValueText, phase);
				Update_Display_RentText(obj.RentText, phase);
				Update_Display_AvatarBonusText(obj.AvatarBonusText, phase);
				Update_Display_CoinText(obj.CoinText, phase);
				Update_Display_MedalIcons(obj.MedalIcons, phase);
				Update_Display_MaxRoundText(obj.MaxRoundText, phase);
				Update_Display_DifficultyName(obj.DifficultyName, phase);
				Update_Display_HeraldryIconPath(obj.HeraldryIconPath, phase);
				Update_Display_HasHeraldryIcon(obj.HasHeraldryIcon, phase);
				Update_Display_PeriodText(obj.PeriodText, phase);
				Update_Display_HasPeriod(obj.HasPeriod, phase);
				Update_Display_StateTitle(obj.StateTitle, phase);
				Update_Display_StateDetail(obj.StateDetail, phase);
				Update_Display_HasStateDetail(obj.HasStateDetail, phase);
			}
		}

		private void Update_Display_HasState(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj2, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_Display_ShowContent(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj3, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_Display_ShowBattleStats(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj4, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_Display_HasBackupAvatars(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj5, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_Display_HasRounds(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj6, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_Display_HasNoRounds(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj7, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_Display_Rounds(IReadOnlyList<TheaterRound> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsRepeater_ItemsSource(obj8, obj, null);
			}
		}

		private void Update_Display_BackupAvatars(IReadOnlyList<TheaterAvatar> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsRepeater_ItemsSource(obj42, obj, null);
			}
		}

		private void Update_Display_BattleTotalTimeText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj45, obj, null);
			}
		}

		private void Update_Display_HasBattleTotalTime(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj45, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_Display_HasMaxDamage(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj46, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_Display_HasMaxDefeat(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj47, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_Display_HasMaxTakeDamage(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj48, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_Display_ShortestClear(IReadOnlyList<TheaterAvatarDamage> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj49, obj, null);
			}
		}

		private void Update_Display_HasShortestClear(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj49, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_Display_MaxTakeDamageAvatarId(int obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_AvatarId(obj52, obj);
			}
		}

		private void Update_Display_MaxTakeDamageIconUrl(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_IconUrl(obj52, obj, null);
			}
		}

		private void Update_Display_MaxTakeDamageRarity(int obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_Rarity(obj52, obj);
			}
		}

		private void Update_Display_MaxTakeDamageValueText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj53, obj, null);
			}
		}

		private void Update_Display_MaxDefeatAvatarId(int obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_AvatarId(obj54, obj);
			}
		}

		private void Update_Display_MaxDefeatIconUrl(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_IconUrl(obj54, obj, null);
			}
		}

		private void Update_Display_MaxDefeatRarity(int obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_Rarity(obj54, obj);
			}
		}

		private void Update_Display_MaxDefeatValueText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj55, obj, null);
			}
		}

		private void Update_Display_MaxDamageAvatarId(int obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_AvatarId(obj56, obj);
			}
		}

		private void Update_Display_MaxDamageIconUrl(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_IconUrl(obj56, obj, null);
			}
		}

		private void Update_Display_MaxDamageRarity(int obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_Rarity(obj56, obj);
			}
		}

		private void Update_Display_MaxDamageValueText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj57, obj, null);
			}
		}

		private void Update_Display_RentText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj58, obj, null);
			}
		}

		private void Update_Display_AvatarBonusText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj59, obj, null);
			}
		}

		private void Update_Display_CoinText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj60, obj, null);
			}
		}

		private void Update_Display_MedalIcons(IReadOnlyList<TheaterMedalIcon> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj61, obj, null);
			}
		}

		private void Update_Display_MaxRoundText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj64, obj, null);
			}
		}

		private void Update_Display_DifficultyName(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj65, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj67, obj, null);
			}
		}

		private void Update_Display_HeraldryIconPath(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_RemoteImage_Source(obj66, obj, null);
			}
		}

		private void Update_Display_HasHeraldryIcon(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj66, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_Display_PeriodText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj68, obj, null);
			}
		}

		private void Update_Display_HasPeriod(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj68, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_Display_StateTitle(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj69, obj, null);
			}
		}

		private void Update_Display_StateDetail(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj70, obj, null);
			}
		}

		private void Update_Display_HasStateDetail(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj70, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}
	}

	private RoleCombatDisplay _display = RoleCombatDisplay.CreateState(TheaterDisplayState.NotParticipated);

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ITheaterPanel_Bindings Bindings;

	public RoleCombatDisplay Display => _display;

	public string? Region { get; set; }

	public TheaterPanel()
	{
		InitializeComponent();
	}

	public void Show(string payloadJson)
	{
		RoleCombatDisplay display;
		try
		{
			display = RoleCombatMapper.Parse(payloadJson, Region);
		}
		catch (Exception ex)
		{
			display = RoleCombatDisplay.CreateError(ex.Message);
		}
		SetDisplay(display);
	}

	private void SetDisplay(RoleCombatDisplay display)
	{
		_display = display;
		try
		{
			Bindings.Update();
		}
		catch (Exception)
		{
		}
	}

	private void OnSplendourSummaryLoaded(object sender, RoutedEventArgs e)
	{
		if (sender is RichTextBlock { Tag: string { Length: >0 } tag } richTextBlock)
		{
			CycleChallengeRichTextParser.Apply(richTextBlock, new global::_003C_003Ez__ReadOnlySingleElementList<string>(tag));
		}
	}

	private void OnSplendourTooltipLoaded(object sender, RoutedEventArgs e)
	{
		if (sender is RichTextBlock { Tag: TheaterSplendourBuff tag } richTextBlock)
		{
			CycleChallengeRichTextParser.Apply(richTextBlock, tag.Effects);
		}
	}

	private void OnBuffTooltipLoaded(object sender, RoutedEventArgs e)
	{
		if (sender is RichTextBlock { Tag: TheaterBuff { HasDescription: not false } tag } richTextBlock)
		{
			CycleChallengeRichTextParser.Apply(richTextBlock, new global::_003C_003Ez__ReadOnlySingleElementList<string>(tag.Description));
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Controls/CycleChallenge/TheaterPanel.xaml");
			Application.LoadComponent(this, resourceLocator, ComponentResourceLocation.Application);
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void Connect(int connectionId, object target)
	{
		switch (connectionId)
		{
		case 19:
			target.As<RichTextBlock>().Loaded += OnBuffTooltipLoaded;
			break;
		case 21:
			target.As<RichTextBlock>().Loaded += OnSplendourSummaryLoaded;
			break;
		case 26:
			target.As<RichTextBlock>().Loaded += OnSplendourTooltipLoaded;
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
			UserControl obj = (UserControl)target;
			TheaterPanel_obj1_Bindings theaterPanel_obj1_Bindings = new TheaterPanel_obj1_Bindings();
			result = theaterPanel_obj1_Bindings;
			theaterPanel_obj1_Bindings.SetDataRoot(this);
			theaterPanel_obj1_Bindings.SetConverterLookupRoot(this);
			Bindings = theaterPanel_obj1_Bindings;
			obj.Loading += theaterPanel_obj1_Bindings.Loading;
			break;
		}
		case 10:
		{
			Border border = (Border)target;
			TheaterPanel_obj10_Bindings theaterPanel_obj10_Bindings = new TheaterPanel_obj10_Bindings();
			result = theaterPanel_obj10_Bindings;
			theaterPanel_obj10_Bindings.SetDataRoot(border.DataContext);
			theaterPanel_obj10_Bindings.SetConverterLookupRoot(this);
			border.DataContextChanged += theaterPanel_obj10_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(border, theaterPanel_obj10_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(border, theaterPanel_obj10_Bindings);
			break;
		}
		case 17:
		{
			Grid grid2 = (Grid)target;
			TheaterPanel_obj17_Bindings theaterPanel_obj17_Bindings = new TheaterPanel_obj17_Bindings();
			result = theaterPanel_obj17_Bindings;
			theaterPanel_obj17_Bindings.SetDataRoot(grid2.DataContext);
			theaterPanel_obj17_Bindings.SetConverterLookupRoot(this);
			grid2.DataContextChanged += theaterPanel_obj17_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(grid2, theaterPanel_obj17_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(grid2, theaterPanel_obj17_Bindings);
			break;
		}
		case 24:
		{
			Grid grid = (Grid)target;
			TheaterPanel_obj24_Bindings theaterPanel_obj24_Bindings = new TheaterPanel_obj24_Bindings();
			result = theaterPanel_obj24_Bindings;
			theaterPanel_obj24_Bindings.SetDataRoot(grid.DataContext);
			theaterPanel_obj24_Bindings.SetConverterLookupRoot(this);
			grid.DataContextChanged += theaterPanel_obj24_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(grid, theaterPanel_obj24_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(grid, theaterPanel_obj24_Bindings);
			break;
		}
		case 31:
		{
			AvatarCard avatarCard3 = (AvatarCard)target;
			TheaterPanel_obj31_Bindings theaterPanel_obj31_Bindings = new TheaterPanel_obj31_Bindings();
			result = theaterPanel_obj31_Bindings;
			theaterPanel_obj31_Bindings.SetDataRoot(avatarCard3.DataContext);
			avatarCard3.DataContextChanged += theaterPanel_obj31_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(avatarCard3, theaterPanel_obj31_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(avatarCard3, theaterPanel_obj31_Bindings);
			break;
		}
		case 34:
		{
			StackPanel stackPanel = (StackPanel)target;
			TheaterPanel_obj34_Bindings theaterPanel_obj34_Bindings = new TheaterPanel_obj34_Bindings();
			result = theaterPanel_obj34_Bindings;
			theaterPanel_obj34_Bindings.SetDataRoot(stackPanel.DataContext);
			theaterPanel_obj34_Bindings.SetConverterLookupRoot(this);
			stackPanel.DataContextChanged += theaterPanel_obj34_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(stackPanel, theaterPanel_obj34_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(stackPanel, theaterPanel_obj34_Bindings);
			break;
		}
		case 44:
		{
			AvatarCard avatarCard2 = (AvatarCard)target;
			TheaterPanel_obj44_Bindings theaterPanel_obj44_Bindings = new TheaterPanel_obj44_Bindings();
			result = theaterPanel_obj44_Bindings;
			theaterPanel_obj44_Bindings.SetDataRoot(avatarCard2.DataContext);
			avatarCard2.DataContextChanged += theaterPanel_obj44_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(avatarCard2, theaterPanel_obj44_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(avatarCard2, theaterPanel_obj44_Bindings);
			break;
		}
		case 51:
		{
			AvatarCard avatarCard = (AvatarCard)target;
			TheaterPanel_obj51_Bindings theaterPanel_obj51_Bindings = new TheaterPanel_obj51_Bindings();
			result = theaterPanel_obj51_Bindings;
			theaterPanel_obj51_Bindings.SetDataRoot(avatarCard.DataContext);
			avatarCard.DataContextChanged += theaterPanel_obj51_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(avatarCard, theaterPanel_obj51_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(avatarCard, theaterPanel_obj51_Bindings);
			break;
		}
		case 63:
		{
			RemoteImage remoteImage = (RemoteImage)target;
			TheaterPanel_obj63_Bindings theaterPanel_obj63_Bindings = new TheaterPanel_obj63_Bindings();
			result = theaterPanel_obj63_Bindings;
			theaterPanel_obj63_Bindings.SetDataRoot(remoteImage.DataContext);
			remoteImage.DataContextChanged += theaterPanel_obj63_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(remoteImage, theaterPanel_obj63_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(remoteImage, theaterPanel_obj63_Bindings);
			break;
		}
		}
		return result;
	}
}
