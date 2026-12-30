using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Data.Entities;
using FufuLauncher.Data.Repositories;
using FufuLauncher.Helpers;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Markup;
using WinRT;
using WinRT.FufuLauncherVtableClasses;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
public sealed class DatabaseEditorWindow : Window, IComponentConnector
{
	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private interface IDatabaseEditorWindow_Bindings
	{
		void Initialize();

		void Update();

		void StopTracking();

		void DisconnectUnloadedObject(int connectionId);
	}

	private interface IDatabaseEditorWindow_BindingsScopeConnector
	{
		WeakReference Parent { get; set; }

		bool ContainsElement(int connectionId);

		void RegisterForElementConnection(int connectionId, IComponentConnector connector);
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	private static class XamlBindingSetters
	{
		public static void Set_Microsoft_UI_Xaml_Controls_TextBox_Text(TextBox obj, string value, string targetNullValue)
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
	private class DatabaseEditorWindow_obj6_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IDatabaseEditorWindow_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class DatabaseEditorWindow_obj6_BindingsTracking
		{
			private WeakReference<DatabaseEditorWindow_obj6_Bindings> weakRefToBindingObj;

			public DatabaseEditorWindow_obj6_BindingsTracking(DatabaseEditorWindow_obj6_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<DatabaseEditorWindow_obj6_Bindings>(obj);
			}

			public DatabaseEditorWindow_obj6_Bindings TryGetBindingObject()
			{
				DatabaseEditorWindow_obj6_Bindings target = null;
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
				DatabaseEditorWindow_obj6_Bindings databaseEditorWindow_obj6_Bindings = TryGetBindingObject();
				if (databaseEditorWindow_obj6_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				SettingItem settingItem = sender as SettingItem;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (settingItem != null)
					{
						databaseEditorWindow_obj6_Bindings.Update_Key(settingItem.Key, 1073741824);
						databaseEditorWindow_obj6_Bindings.Update_Value(settingItem.Value, 1073741824);
					}
				}
				else if (!(propertyName == "Key"))
				{
					if (propertyName == "Value" && settingItem != null)
					{
						databaseEditorWindow_obj6_Bindings.Update_Value(settingItem.Value, 1073741824);
					}
				}
				else if (settingItem != null)
				{
					databaseEditorWindow_obj6_Bindings.Update_Key(settingItem.Key, 1073741824);
				}
			}

			public void UpdateChildListeners_(SettingItem obj)
			{
				DatabaseEditorWindow_obj6_Bindings databaseEditorWindow_obj6_Bindings = TryGetBindingObject();
				if (databaseEditorWindow_obj6_Bindings != null)
				{
					if (databaseEditorWindow_obj6_Bindings.dataRoot != null)
					{
						((INotifyPropertyChanged)databaseEditorWindow_obj6_Bindings.dataRoot).PropertyChanged -= PropertyChanged_;
					}
					if (obj != null)
					{
						databaseEditorWindow_obj6_Bindings.dataRoot = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_;
					}
				}
			}

			public void RegisterTwoWayListener_7(TextBox sourceObject)
			{
				sourceObject.LostFocus += delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_7_Text();
				};
			}

			public void RegisterTwoWayListener_8(TextBox sourceObject)
			{
				sourceObject.LostFocus += delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_8_Text();
				};
			}
		}

		private SettingItem dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj6;

		private TextBox obj7;

		private TextBox obj8;

		private DatabaseEditorWindow_obj6_BindingsTracking bindingsTracking;

		public DatabaseEditorWindow_obj6_Bindings()
		{
			bindingsTracking = new DatabaseEditorWindow_obj6_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 6:
				obj6 = new WeakReference(target.As<Grid>());
				break;
			case 7:
				obj7 = target.As<TextBox>();
				bindingsTracking.RegisterTwoWayListener_7(obj7);
				break;
			case 8:
				obj8 = target.As<TextBox>();
				bindingsTracking.RegisterTwoWayListener_8(obj8);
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
					Grid grid = obj6.Target as Grid;
					if (grid != null)
					{
						grid.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<SettingItem>(), 1 << phase);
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
				dataRoot = newDataRoot.As<SettingItem>();
				return true;
			}
			return false;
		}

		private void Update_(SettingItem obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_(obj);
			if (obj != null && (phase & -1073741823) != 0)
			{
				Update_Key(obj.Key, phase);
				Update_Value(obj.Value, phase);
			}
		}

		private void Update_Key(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBox_Text(obj7, obj, null);
			}
		}

		private void Update_Value(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBox_Text(obj8, obj, null);
			}
		}

		private void UpdateTwoWay_7_Text()
		{
			if (initialized && dataRoot != null)
			{
				dataRoot.Key = obj7.Text;
			}
		}

		private void UpdateTwoWay_8_Text()
		{
			if (initialized && dataRoot != null)
			{
				dataRoot.Value = obj8.Text;
			}
		}
	}

	private readonly LocalSettingsRepository _repository;

	private readonly ILocalSettingsService _localSettingsService;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ListView SettingsListView;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private IDatabaseEditorWindow_Bindings Bindings;

	public ObservableCollection<SettingItem> SettingsItems { get; } = new ObservableCollection<SettingItem>();

	public DatabaseEditorWindow()
	{
		InitializeComponent();
		_repository = App.GetService<LocalSettingsRepository>();
		_localSettingsService = App.GetService<ILocalSettingsService>();
		SettingsListView.ItemsSource = SettingsItems;
		LoadData();
	}

	private void LoadData()
	{
		SettingsItems.Clear();
		try
		{
			foreach (SettingEntity item in _repository.GetAllSettingEntitiesAsync().GetAwaiter().GetResult())
			{
				SettingsItems.Add(new SettingItem
				{
					Key = item.Key,
					Value = (item.Value ?? "")
				});
			}
		}
		catch (Exception)
		{
		}
	}

	private void OnRefreshClick(object sender, RoutedEventArgs e)
	{
		LoadData();
	}

	private void OnDeleteDbClick(object sender, RoutedEventArgs e)
	{
		try
		{
			string localSettingsDb = AppPaths.LocalSettingsDb;
			if (File.Exists(localSettingsDb))
			{
				GC.Collect();
				GC.WaitForPendingFinalizers();
				File.Delete(localSettingsDb);
				SettingsItems.Clear();
				ShowDialog("Success".GetLocalized(), "DatabaseEditor_DeleteSuccess".GetLocalized());
			}
		}
		catch (Exception ex)
		{
			ShowDialog("Failure".GetLocalized(), string.Format("DatabaseEditor_DeleteFailed_Format".GetLocalized(), ex.Message));
		}
	}

	private void OnDeleteItemClick(object sender, RoutedEventArgs e)
	{
		if (sender is Button { DataContext: SettingItem dataContext })
		{
			SettingsItems.Remove(dataContext);
		}
	}

	private void OnAddNewItemClick(object sender, RoutedEventArgs e)
	{
		SettingsItems.Add(new SettingItem
		{
			Key = "NewKey",
			Value = ""
		});
	}

	private async void OnSaveChangesClick(object sender, RoutedEventArgs e)
	{
		_ = 1;
		try
		{
			List<SettingEntity> settings = (from item in SettingsItems
				where !string.IsNullOrWhiteSpace(item.Key)
				select new SettingEntity
				{
					Key = item.Key,
					Value = (item.Value ?? "")
				}).ToList();
			await _repository.ReplaceAllSettingsAsync(settings);
			if (!(await _localSettingsService.InvalidateAndReloadAsync()))
			{
				ShowDialog("Failure".GetLocalized(), "DatabaseEditor_ReloadFailed".GetLocalized());
			}
			else
			{
				ShowDialog("Success".GetLocalized(), "DatabaseEditor_SaveSuccess".GetLocalized());
			}
		}
		catch (Exception ex)
		{
			ShowDialog("Failure".GetLocalized(), ex.Message);
		}
	}

	private async void ShowDialog(string title, string content)
	{
		await new ContentDialog
		{
			Title = title,
			Content = content,
			CloseButtonText = "Dialog_OK".GetLocalized(),
			XamlRoot = base.Content.XamlRoot
		}.ShowAsync();
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Windows/DatabaseEditorWindow.xaml");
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
			SettingsListView = target.As<ListView>();
			break;
		case 3:
			target.As<Button>().Click += OnAddNewItemClick;
			break;
		case 4:
			target.As<Button>().Click += OnSaveChangesClick;
			break;
		case 9:
			target.As<Button>().Click += OnDeleteItemClick;
			break;
		case 10:
			target.As<Button>().Click += OnRefreshClick;
			break;
		case 11:
			target.As<Button>().Click += OnDeleteDbClick;
			break;
		}
		_contentLoaded = true;
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public IComponentConnector GetBindingConnector(int connectionId, object target)
	{
		IComponentConnector result = null;
		if (connectionId == 6)
		{
			Grid grid = (Grid)target;
			DatabaseEditorWindow_obj6_Bindings databaseEditorWindow_obj6_Bindings = new DatabaseEditorWindow_obj6_Bindings();
			result = databaseEditorWindow_obj6_Bindings;
			databaseEditorWindow_obj6_Bindings.SetDataRoot(grid.DataContext);
			grid.DataContextChanged += databaseEditorWindow_obj6_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(grid, databaseEditorWindow_obj6_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(grid, databaseEditorWindow_obj6_Bindings);
		}
		return result;
	}
}
