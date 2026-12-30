using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using FufuLauncher.ViewModels;
using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using WinRT.Interop;
using Windows.Graphics;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
public sealed class PresetManagerWindow : Window, IComponentConnector
{
	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private interface IPresetManagerWindow_Bindings
	{
		void Initialize();

		void Update();

		void StopTracking();

		void DisconnectUnloadedObject(int connectionId);
	}

	private interface IPresetManagerWindow_BindingsScopeConnector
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

		public static void Set_Microsoft_UI_Xaml_Controls_ContentControl_Content(ContentControl obj, object value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = XamlBindingHelper.ConvertValue(typeof(object), targetNullValue);
			}
			obj.Content = value;
		}

		public static void Set_Microsoft_UI_Xaml_FrameworkElement_Tag(FrameworkElement obj, object value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = XamlBindingHelper.ConvertValue(typeof(object), targetNullValue);
			}
			obj.Tag = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(ToggleButton obj, bool? value, string targetNullValue)
		{
			if (!value.HasValue && targetNullValue != null)
			{
				value = (bool)XamlBindingHelper.ConvertValue(typeof(bool), targetNullValue);
			}
			obj.IsChecked = value;
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class PresetManagerWindow_obj5_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IPresetManagerWindow_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class PresetManagerWindow_obj5_BindingsTracking
		{
			private WeakReference<PresetManagerWindow_obj5_Bindings> weakRefToBindingObj;

			public PresetManagerWindow_obj5_BindingsTracking(PresetManagerWindow_obj5_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<PresetManagerWindow_obj5_Bindings>(obj);
			}

			public PresetManagerWindow_obj5_Bindings TryGetBindingObject()
			{
				PresetManagerWindow_obj5_Bindings target = null;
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
				PresetManagerWindow_obj5_Bindings presetManagerWindow_obj5_Bindings = TryGetBindingObject();
				if (presetManagerWindow_obj5_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				PresetWrapper presetWrapper = sender as PresetWrapper;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (presetWrapper != null)
					{
						presetManagerWindow_obj5_Bindings.Update_IsPinned(presetWrapper.IsPinned, 1073741824);
					}
				}
				else if (propertyName == "IsPinned" && presetWrapper != null)
				{
					presetManagerWindow_obj5_Bindings.Update_IsPinned(presetWrapper.IsPinned, 1073741824);
				}
			}

			public void UpdateChildListeners_(PresetWrapper obj)
			{
				PresetManagerWindow_obj5_Bindings presetManagerWindow_obj5_Bindings = TryGetBindingObject();
				if (presetManagerWindow_obj5_Bindings != null)
				{
					if (presetManagerWindow_obj5_Bindings.dataRoot != null)
					{
						((INotifyPropertyChanged)presetManagerWindow_obj5_Bindings.dataRoot).PropertyChanged -= PropertyChanged_;
					}
					if (obj != null)
					{
						presetManagerWindow_obj5_Bindings.dataRoot = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_;
					}
				}
			}

			public void RegisterTwoWayListener_5(CheckBox sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleButton.IsCheckedProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_5_IsChecked();
				});
			}
		}

		private PresetWrapper dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj5;

		private PresetManagerWindow_obj5_BindingsTracking bindingsTracking;

		public PresetManagerWindow_obj5_Bindings()
		{
			bindingsTracking = new PresetManagerWindow_obj5_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			if (connectionId == 5)
			{
				obj5 = new WeakReference(target.As<CheckBox>());
				bindingsTracking.RegisterTwoWayListener_5(obj5.Target as CheckBox);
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
					CheckBox checkBox = obj5.Target as CheckBox;
					if (checkBox != null)
					{
						checkBox.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<PresetWrapper>(), 1 << phase);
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
				dataRoot = newDataRoot.As<PresetWrapper>();
				return true;
			}
			return false;
		}

		private void Update_(PresetWrapper obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_(obj);
			if (obj != null)
			{
				if ((phase & -2147483647) != 0)
				{
					Update_Name(obj.Name, phase);
					Update_Id(obj.Id, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_IsPinned(obj.IsPinned, phase);
				}
			}
		}

		private void Update_Name(string obj, int phase)
		{
			if ((phase & -2147483647) != 0 && obj5.Target as CheckBox != null)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ContentControl_Content(obj5.Target as CheckBox, obj, null);
			}
		}

		private void Update_Id(string obj, int phase)
		{
			if ((phase & -2147483647) != 0 && obj5.Target as CheckBox != null)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_FrameworkElement_Tag(obj5.Target as CheckBox, obj, null);
			}
		}

		private void Update_IsPinned(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0 && obj5.Target as CheckBox != null)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(obj5.Target as CheckBox, obj, null);
			}
		}

		private void UpdateTwoWay_5_IsChecked()
		{
			if (initialized && dataRoot != null)
			{
				dataRoot.IsPinned = (obj5.Target as CheckBox).IsChecked.Value;
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
	[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
	private class PresetManagerWindow_obj1_Bindings : IComponentConnector, IPresetManagerWindow_Bindings
	{
		private PresetManagerWindow dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private ListView obj3;

		public void Connect(int connectionId, object target)
		{
			if (connectionId == 3)
			{
				obj3 = target.As<ListView>();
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
				dataRoot = newDataRoot.As<PresetManagerWindow>();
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

		private void Update_(PresetManagerWindow obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_AllPresets(obj.AllPresets, phase);
			}
		}

		private void Update_AllPresets(ObservableCollection<PresetWrapper> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj3, obj, null);
			}
		}
	}

	private readonly ILocalSettingsService _localSettingsService;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid AppTitleBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private IPresetManagerWindow_Bindings Bindings;

	public ObservableCollection<PresetWrapper> AllPresets { get; } = new ObservableCollection<PresetWrapper>();

	public PresetManagerWindow()
	{
		InitializeComponent();
		_localSettingsService = App.GetService<ILocalSettingsService>();
		base.Title = "PresetManager_Title".GetLocalized();
		base.ExtendsContentIntoTitleBar = true;
		SetTitleBar(AppTitleBar);
		try
		{
			base.SystemBackdrop = new MicaBackdrop();
		}
		catch
		{
		}
		AppWindow fromWindowId = AppWindow.GetFromWindowId(Win32Interop.GetWindowIdFromWindow(WindowNative.GetWindowHandle(this)));
		if (fromWindowId != null)
		{
			string text = Path.Combine(AppContext.BaseDirectory, "Assets/WindowIcon.ico");
			if (File.Exists(text))
			{
				fromWindowId.SetIcon(text);
			}
			fromWindowId.Resize(new SizeInt32(400, 500));
		}
		LoadPresetsAsync();
	}

	private async void LoadPresetsAsync()
	{
		object obj = await _localSettingsService.ReadSettingAsync("PinnedPresetIds");
		List<string> pinnedIds = new List<string>();
		if (obj != null)
		{
			try
			{
				pinnedIds = JsonSerializer.Deserialize<List<string>>(obj.ToString());
			}
			catch
			{
			}
		}
		IReadOnlyList<PresetModel> obj3 = await Task.Run(() => PluginPresetStorage.ReadPresets(AppPaths.PluginPresetsDir));
		HashSet<string> hashSet = new HashSet<string>(pinnedIds, StringComparer.OrdinalIgnoreCase);
		AllPresets.Clear();
		foreach (PresetModel item in obj3)
		{
			AllPresets.Add(new PresetWrapper
			{
				Id = item.Id,
				Name = item.Name,
				IsPinned = hashSet.Contains(item.Id)
			});
		}
	}

	private async void PresetCheckBox_Click(object sender, RoutedEventArgs e)
	{
		if (!(sender is CheckBox { DataContext: PresetWrapper dataContext } checkBox))
		{
			return;
		}
		int num = AllPresets.Count((PresetWrapper p) => p.IsPinned);
		if (checkBox.IsChecked == true && num > 5)
		{
			checkBox.IsChecked = false;
			dataContext.IsPinned = false;
			await new ContentDialog
			{
				Title = "Common_Notice".GetLocalized(),
				Content = "PresetManager_MaxPinnedHint".GetLocalized(),
				CloseButtonText = "Common_Confirm".GetLocalized(),
				XamlRoot = base.Content.XamlRoot
			}.ShowAsync();
		}
		else
		{
			dataContext.IsPinned = checkBox.IsChecked == true;
			List<string> value = (from p in AllPresets
				where p.IsPinned
				select p.Id).ToList();
			await _localSettingsService.SaveSettingAsync("PinnedPresetIds", JsonSerializer.Serialize(value));
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Windows/PresetManagerWindow.xaml");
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
			AppTitleBar = target.As<Grid>();
			break;
		case 5:
			target.As<CheckBox>().Click += PresetCheckBox_Click;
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
			PresetManagerWindow_obj1_Bindings presetManagerWindow_obj1_Bindings = new PresetManagerWindow_obj1_Bindings();
			result = presetManagerWindow_obj1_Bindings;
			presetManagerWindow_obj1_Bindings.SetDataRoot(this);
			Bindings = presetManagerWindow_obj1_Bindings;
			obj.Activated += presetManagerWindow_obj1_Bindings.Activated;
			break;
		}
		case 5:
		{
			CheckBox checkBox = (CheckBox)target;
			PresetManagerWindow_obj5_Bindings presetManagerWindow_obj5_Bindings = new PresetManagerWindow_obj5_Bindings();
			result = presetManagerWindow_obj5_Bindings;
			presetManagerWindow_obj5_Bindings.SetDataRoot(checkBox.DataContext);
			checkBox.DataContextChanged += presetManagerWindow_obj5_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(checkBox, presetManagerWindow_obj5_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(checkBox, presetManagerWindow_obj5_Bindings);
			break;
		}
		}
		return result;
	}
}
