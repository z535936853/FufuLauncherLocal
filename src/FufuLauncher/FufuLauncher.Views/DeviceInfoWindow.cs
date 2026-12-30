using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using FufuLauncher.Helpers;
using FufuLauncher.Models;
using FufuLauncher.Models.MiHoYo.Identity;
using FufuLauncher.Services.Device;
using FufuLauncher.Services.MiHoYo.Fingerprint;
using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using Windows.Graphics;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
public sealed class DeviceInfoWindow : Window, IComponentConnector
{
	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private interface IDeviceInfoWindow_Bindings
	{
		void Initialize();

		void Update();

		void StopTracking();

		void DisconnectUnloadedObject(int connectionId);
	}

	private interface IDeviceInfoWindow_BindingsScopeConnector
	{
		WeakReference Parent { get; set; }

		bool ContainsElement(int connectionId);

		void RegisterForElementConnection(int connectionId, IComponentConnector connector);
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	private static class XamlBindingSetters
	{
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
	private class DeviceInfoWindow_obj11_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IDeviceInfoWindow_Bindings
	{
		private DeviceExtFieldItem dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj11;

		private TextBlock obj12;

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 11:
				obj11 = new WeakReference(target.As<Grid>());
				break;
			case 12:
				obj12 = target.As<TextBlock>();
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
					Grid grid = obj11.Target as Grid;
					if (grid != null)
					{
						grid.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<DeviceExtFieldItem>(), 1 << phase);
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
				dataRoot = newDataRoot.As<DeviceExtFieldItem>();
				return true;
			}
			return false;
		}

		private void Update_(DeviceExtFieldItem obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_Key(obj.Key, phase);
			}
		}

		private void Update_Key(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj12, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToolTipService_ToolTip(obj12, obj, null);
			}
		}
	}

	private readonly DeviceFpService _deviceFpService;

	private readonly MobileDeviceService _deviceService;

	private readonly List<DeviceExtFieldItem> _allFields = new List<DeviceExtFieldItem>();

	private readonly ObservableCollection<DeviceExtFieldItem> _visibleFields = new ObservableCollection<DeviceExtFieldItem>();

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid RootGrid;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid AppTitleBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock StatusText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button ReloadButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button RestoreButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button ResetButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button SaveButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ItemsControl ExtFieldsList;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock ExtCountText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBox ExtFilterBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBox DeviceIdBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBox BbsDeviceIdBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBox DeviceFpBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBox SeedIdBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBox SeedTimeBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock HeaderHintText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock ScopeText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private IDeviceInfoWindow_Bindings Bindings;

	public DeviceInfoWindow()
	{
		InitializeComponent();
		_deviceFpService = App.GetService<DeviceFpService>();
		_deviceService = App.GetService<MobileDeviceService>();
		base.ExtendsContentIntoTitleBar = true;
		SetTitleBar(AppTitleBar);
		base.SystemBackdrop = new MicaBackdrop();
		SizeInt32 sizeInt = new SizeInt32(1040, 780);
		base.AppWindow.Resize(sizeInt);
		ConfigureWindow(sizeInt);
		ExtFieldsList.ItemsSource = _visibleFields;
		InitializeAsync();
	}

	private void ConfigureWindow(SizeInt32 windowSize)
	{
		try
		{
			string text = Path.Combine(AppContext.BaseDirectory, "Assets", "WindowIcon.ico");
			if (File.Exists(text))
			{
				base.AppWindow.SetIcon(text);
			}
			if (AppWindowTitleBar.IsCustomizationSupported())
			{
				base.AppWindow.TitleBar.ExtendsContentIntoTitleBar = true;
				base.AppWindow.TitleBar.ButtonBackgroundColor = Colors.Transparent;
				base.AppWindow.TitleBar.ButtonInactiveBackgroundColor = Colors.Transparent;
			}
			DisplayArea fromWindowId = DisplayArea.GetFromWindowId(base.AppWindow.Id, DisplayAreaFallback.Primary);
			if (fromWindowId != null)
			{
				RectInt32 workArea = fromWindowId.WorkArea;
				base.AppWindow.Move(new PointInt32(workArea.X + (workArea.Width - windowSize.Width) / 2, workArea.Y + (workArea.Height - windowSize.Height) / 2));
			}
		}
		catch (Exception)
		{
		}
	}

	private async Task InitializeAsync()
	{
		MobileDeviceDefinition device = _deviceService.Device;
		ScopeText.Text = $"{device.Brand} {device.Model} / Android {device.OsVersion}";
		HeaderHintText.Text = "mihoyo_device.json";
		await LoadIdentityAsync();
	}

	private async void OnReloadClick(object sender, RoutedEventArgs e)
	{
		await LoadIdentityAsync();
	}

	private async Task LoadIdentityAsync()
	{
		try
		{
			MiHoYoDeviceIdentity miHoYoDeviceIdentity = await _deviceFpService.GetIdentityAsync();
			ApplyFingerprint(miHoYoDeviceIdentity);
			SetEditingEnabled(enabled: true);
			SetStatus(string.IsNullOrEmpty(miHoYoDeviceIdentity.DeviceFp) ? "DeviceInfo_NoFingerprint".GetLocalized() : "");
		}
		catch (Exception ex)
		{
			SetEditingEnabled(enabled: false);
			SetStatus(ex.Message);
		}
	}

	private void ApplyFingerprint(MiHoYoDeviceIdentity? identity)
	{
		DeviceIdBox.Text = identity?.DeviceId ?? "";
		BbsDeviceIdBox.Text = identity?.BbsDeviceId ?? "";
		DeviceFpBox.Text = identity?.DeviceFp ?? "";
		SeedIdBox.Text = identity?.SeedId ?? "";
		SeedTimeBox.Text = identity?.SeedTime ?? "";
		LoadExtFields();
	}

	private void LoadExtFields()
	{
		_allFields.Clear();
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(_deviceFpService.BuildExtFieldsJson());
			if (jsonDocument.RootElement.ValueKind == JsonValueKind.Object)
			{
				foreach (JsonProperty item in jsonDocument.RootElement.EnumerateObject())
				{
					_allFields.Add(new DeviceExtFieldItem
					{
						Key = item.Name,
						Value = ElementToText(item.Value),
						Kind = item.Value.ValueKind
					});
				}
			}
		}
		catch (JsonException)
		{
			SetStatus("DeviceInfo_InvalidJson".GetLocalized());
		}
		ApplyFilter();
	}

	private void ApplyFilter()
	{
		string text = ExtFilterBox.Text?.Trim() ?? "";
		_visibleFields.Clear();
		foreach (DeviceExtFieldItem allField in _allFields)
		{
			if (text.Length == 0 || allField.Key.Contains(text, StringComparison.OrdinalIgnoreCase) || allField.Value.Contains(text, StringComparison.OrdinalIgnoreCase))
			{
				_visibleFields.Add(allField);
			}
		}
		ExtCountText.Text = $"{_visibleFields.Count} / {_allFields.Count}";
	}

	private void OnFilterTextChanged(object sender, TextChangedEventArgs e)
	{
		ApplyFilter();
	}

	private void OnRandomizeClick(object sender, RoutedEventArgs e)
	{
		MiHoYoDeviceIdentity miHoYoDeviceIdentity = MiHoYoDeviceIdentity.CreateNew();
		DeviceIdBox.Text = miHoYoDeviceIdentity.DeviceId;
		BbsDeviceIdBox.Text = miHoYoDeviceIdentity.BbsDeviceId;
		DeviceFpBox.Text = "";
		SeedIdBox.Text = miHoYoDeviceIdentity.SeedId;
		SeedTimeBox.Text = miHoYoDeviceIdentity.SeedTime;
		SetStatus("DeviceInfo_Randomized".GetLocalized());
	}

	private void OnRestoreDefaultsClick(object sender, RoutedEventArgs e)
	{
		LoadExtFields();
		SetStatus("DeviceInfo_DefaultsRestored".GetLocalized());
	}

	private async void OnResetToDefaultsClick(object sender, RoutedEventArgs e)
	{
		SetEditingEnabled(enabled: false);
		SetStatus("DeviceInfo_Resetting".GetLocalized());
		try
		{
			ApplyFingerprint(await _deviceFpService.ResetAndRegisterAsync());
			SetStatus("DeviceInfo_ResetDone".GetLocalized());
		}
		catch (Exception ex)
		{
			string localized = "DeviceInfo_ResetFailed".GetLocalized();
			SetStatus(localized + ": " + ex.Message);
		}
		finally
		{
			SetEditingEnabled(enabled: true);
		}
	}

	private async void OnSaveClick(object sender, RoutedEventArgs e)
	{
		string deviceId = DeviceIdBox.Text.Trim();
		if (!MiHoYoDeviceIdentity.IsValidDeviceId(deviceId))
		{
			SetStatus("DeviceInfo_DeviceIdRequired".GetLocalized());
			return;
		}
		string seedId = SeedIdBox.Text.Trim();
		if (!MiHoYoDeviceIdentity.IsValidSeedId(seedId))
		{
			SetStatus("DeviceInfo_SeedIdInvalid".GetLocalized());
			return;
		}
		string seedTime = SeedTimeBox.Text.Trim();
		if (!MiHoYoDeviceIdentity.IsValidSeedTime(seedTime))
		{
			SetStatus("DeviceInfo_SeedTimeInvalid".GetLocalized());
			return;
		}
		SaveButton.IsEnabled = false;
		try
		{
			MiHoYoDeviceIdentity identity = new MiHoYoDeviceIdentity
			{
				DeviceId = deviceId,
				DeviceFp = DeviceFpBox.Text.Trim(),
				SeedId = seedId,
				SeedTime = seedTime
			};
			await _deviceFpService.SaveIdentityAsync(identity);
			ApplyFingerprint(identity);
			SetStatus("DeviceInfo_Saved".GetLocalized());
		}
		catch (Exception ex)
		{
			string localized = "DeviceInfo_SaveFailed".GetLocalized();
			SetStatus(localized + ": " + ex.Message);
		}
		finally
		{
			SaveButton.IsEnabled = true;
		}
	}

	private static string ElementToText(JsonElement element)
	{
		return element.ValueKind switch
		{
			JsonValueKind.String => element.GetString() ?? "", 
			JsonValueKind.Null => "", 
			JsonValueKind.Undefined => "", 
			_ => element.GetRawText(), 
		};
	}

	private void SetEditingEnabled(bool enabled)
	{
		SaveButton.IsEnabled = enabled;
		RestoreButton.IsEnabled = enabled;
		ReloadButton.IsEnabled = enabled;
		ResetButton.IsEnabled = enabled;
	}

	private void SetStatus(string text)
	{
		StatusText.Text = text;
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Windows/DeviceInfoWindow.xaml");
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
		case 4:
			StatusText = target.As<TextBlock>();
			break;
		case 5:
			ReloadButton = target.As<Button>();
			ReloadButton.Click += OnReloadClick;
			break;
		case 6:
			RestoreButton = target.As<Button>();
			RestoreButton.Click += OnRestoreDefaultsClick;
			break;
		case 7:
			ResetButton = target.As<Button>();
			ResetButton.Click += OnResetToDefaultsClick;
			break;
		case 8:
			SaveButton = target.As<Button>();
			SaveButton.Click += OnSaveClick;
			break;
		case 9:
			ExtFieldsList = target.As<ItemsControl>();
			break;
		case 13:
			ExtCountText = target.As<TextBlock>();
			break;
		case 14:
			ExtFilterBox = target.As<TextBox>();
			ExtFilterBox.TextChanged += OnFilterTextChanged;
			break;
		case 15:
			DeviceIdBox = target.As<TextBox>();
			break;
		case 16:
			BbsDeviceIdBox = target.As<TextBox>();
			break;
		case 17:
			DeviceFpBox = target.As<TextBox>();
			break;
		case 18:
			SeedIdBox = target.As<TextBox>();
			break;
		case 19:
			SeedTimeBox = target.As<TextBox>();
			break;
		case 20:
			target.As<Button>().Click += OnRandomizeClick;
			break;
		case 21:
			HeaderHintText = target.As<TextBlock>();
			break;
		case 22:
			ScopeText = target.As<TextBlock>();
			break;
		}
		_contentLoaded = true;
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public IComponentConnector GetBindingConnector(int connectionId, object target)
	{
		IComponentConnector result = null;
		if (connectionId == 11)
		{
			Grid grid = (Grid)target;
			DeviceInfoWindow_obj11_Bindings deviceInfoWindow_obj11_Bindings = new DeviceInfoWindow_obj11_Bindings();
			result = deviceInfoWindow_obj11_Bindings;
			deviceInfoWindow_obj11_Bindings.SetDataRoot(grid.DataContext);
			grid.DataContextChanged += deviceInfoWindow_obj11_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(grid, deviceInfoWindow_obj11_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(grid, deviceInfoWindow_obj11_Bindings);
		}
		return result;
	}
}
