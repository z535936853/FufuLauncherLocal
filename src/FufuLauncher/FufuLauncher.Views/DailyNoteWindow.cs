using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Text.Json;
using System.Threading.Tasks;
using FufuLauncher.Helpers;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Microsoft.Web.WebView2.Core;
using WinRT;
using WinRT.FufuLauncherVtableClasses;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Data.INotifyPropertyChanged")]
[WinRTExposedType(typeof(FufuLauncher_Views_AchievementWindowWinRTTypeDetails))]
public sealed class DailyNoteWindow : Window, INotifyPropertyChanged, IComponentConnector
{
	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private interface IDailyNoteWindow_Bindings
	{
		void Initialize();

		void Update();

		void StopTracking();

		void DisconnectUnloadedObject(int connectionId);
	}

	private interface IDailyNoteWindow_BindingsScopeConnector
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

		public static void Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(TextBlock obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.Text = value ?? string.Empty;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_Image_Source(Image obj, ImageSource value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = (ImageSource)XamlBindingHelper.ConvertValue(typeof(ImageSource), targetNullValue);
			}
			obj.Source = value;
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
	[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
	private class DailyNoteWindow_obj1_Bindings : IComponentConnector, IDailyNoteWindow_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class DailyNoteWindow_obj1_BindingsTracking
		{
			private WeakReference<DailyNoteWindow_obj1_Bindings> weakRefToBindingObj;

			private ObservableCollection<ActivityItem> cache_Activities;

			private ObservableCollection<MaterialGroup> cache_MaterialGroups;

			public DailyNoteWindow_obj1_BindingsTracking(DailyNoteWindow_obj1_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<DailyNoteWindow_obj1_Bindings>(obj);
			}

			public DailyNoteWindow_obj1_Bindings TryGetBindingObject()
			{
				DailyNoteWindow_obj1_Bindings target = null;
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
				UpdateChildListeners_Activities(null);
				UpdateChildListeners_MaterialGroups(null);
			}

			public void PropertyChanged_(object sender, PropertyChangedEventArgs e)
			{
				DailyNoteWindow_obj1_Bindings dailyNoteWindow_obj1_Bindings = TryGetBindingObject();
				if (dailyNoteWindow_obj1_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				DailyNoteWindow dailyNoteWindow = sender as DailyNoteWindow;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (dailyNoteWindow != null)
					{
						dailyNoteWindow_obj1_Bindings.Update_Activities(dailyNoteWindow.Activities, 1073741824);
						dailyNoteWindow_obj1_Bindings.Update_IsLoadingActivities(dailyNoteWindow.IsLoadingActivities, 1073741824);
						dailyNoteWindow_obj1_Bindings.Update_StatusText(dailyNoteWindow.StatusText, 1073741824);
						dailyNoteWindow_obj1_Bindings.Update_IsLoadingMaterials(dailyNoteWindow.IsLoadingMaterials, 1073741824);
						dailyNoteWindow_obj1_Bindings.Update_MaterialGroups(dailyNoteWindow.MaterialGroups, 1073741824);
						dailyNoteWindow_obj1_Bindings.Update_BirthdayInfoVisibility(dailyNoteWindow.BirthdayInfoVisibility, 1073741824);
						dailyNoteWindow_obj1_Bindings.Update_BirthdayRoleName(dailyNoteWindow.BirthdayRoleName, 1073741824);
						dailyNoteWindow_obj1_Bindings.Update_BirthdayRoleIcon(dailyNoteWindow.BirthdayRoleIcon, 1073741824);
						dailyNoteWindow_obj1_Bindings.Update_TodayDate(dailyNoteWindow.TodayDate, 1073741824);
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
						switch (propertyName[0])
						{
						case 'A':
							if (propertyName == "Activities" && dailyNoteWindow != null)
							{
								dailyNoteWindow_obj1_Bindings.Update_Activities(dailyNoteWindow.Activities, 1073741824);
							}
							break;
						case 'S':
							if (propertyName == "StatusText" && dailyNoteWindow != null)
							{
								dailyNoteWindow_obj1_Bindings.Update_StatusText(dailyNoteWindow.StatusText, 1073741824);
							}
							break;
						}
						break;
					case 16:
						switch (propertyName[12])
						{
						case 'N':
							if (propertyName == "BirthdayRoleName" && dailyNoteWindow != null)
							{
								dailyNoteWindow_obj1_Bindings.Update_BirthdayRoleName(dailyNoteWindow.BirthdayRoleName, 1073741824);
							}
							break;
						case 'I':
							if (propertyName == "BirthdayRoleIcon" && dailyNoteWindow != null)
							{
								dailyNoteWindow_obj1_Bindings.Update_BirthdayRoleIcon(dailyNoteWindow.BirthdayRoleIcon, 1073741824);
							}
							break;
						}
						break;
					case 19:
						if (propertyName == "IsLoadingActivities" && dailyNoteWindow != null)
						{
							dailyNoteWindow_obj1_Bindings.Update_IsLoadingActivities(dailyNoteWindow.IsLoadingActivities, 1073741824);
						}
						break;
					case 18:
						if (propertyName == "IsLoadingMaterials" && dailyNoteWindow != null)
						{
							dailyNoteWindow_obj1_Bindings.Update_IsLoadingMaterials(dailyNoteWindow.IsLoadingMaterials, 1073741824);
						}
						break;
					case 14:
						if (propertyName == "MaterialGroups" && dailyNoteWindow != null)
						{
							dailyNoteWindow_obj1_Bindings.Update_MaterialGroups(dailyNoteWindow.MaterialGroups, 1073741824);
						}
						break;
					case 22:
						if (propertyName == "BirthdayInfoVisibility" && dailyNoteWindow != null)
						{
							dailyNoteWindow_obj1_Bindings.Update_BirthdayInfoVisibility(dailyNoteWindow.BirthdayInfoVisibility, 1073741824);
						}
						break;
					case 9:
						if (propertyName == "TodayDate" && dailyNoteWindow != null)
						{
							dailyNoteWindow_obj1_Bindings.Update_TodayDate(dailyNoteWindow.TodayDate, 1073741824);
						}
						break;
					}
				}
			}

			public void UpdateChildListeners_(DailyNoteWindow obj)
			{
				DailyNoteWindow_obj1_Bindings dailyNoteWindow_obj1_Bindings = TryGetBindingObject();
				if (dailyNoteWindow_obj1_Bindings != null)
				{
					if (dailyNoteWindow_obj1_Bindings.dataRoot != null)
					{
						((INotifyPropertyChanged)dailyNoteWindow_obj1_Bindings.dataRoot).PropertyChanged -= PropertyChanged_;
					}
					if (obj != null)
					{
						dailyNoteWindow_obj1_Bindings.dataRoot = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_;
					}
				}
			}

			public void PropertyChanged_Activities(object sender, PropertyChangedEventArgs e)
			{
				if (TryGetBindingObject() != null)
				{
					string.IsNullOrEmpty(e.PropertyName);
				}
			}

			public void CollectionChanged_Activities(object sender, NotifyCollectionChangedEventArgs e)
			{
				TryGetBindingObject();
			}

			public void UpdateChildListeners_Activities(ObservableCollection<ActivityItem> obj)
			{
				if (obj != cache_Activities)
				{
					if (cache_Activities != null)
					{
						((INotifyPropertyChanged)cache_Activities).PropertyChanged -= PropertyChanged_Activities;
						((INotifyCollectionChanged)cache_Activities).CollectionChanged -= CollectionChanged_Activities;
						cache_Activities = null;
					}
					if (obj != null)
					{
						cache_Activities = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_Activities;
						((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_Activities;
					}
				}
			}

			public void PropertyChanged_MaterialGroups(object sender, PropertyChangedEventArgs e)
			{
				if (TryGetBindingObject() != null)
				{
					string.IsNullOrEmpty(e.PropertyName);
				}
			}

			public void CollectionChanged_MaterialGroups(object sender, NotifyCollectionChangedEventArgs e)
			{
				TryGetBindingObject();
			}

			public void UpdateChildListeners_MaterialGroups(ObservableCollection<MaterialGroup> obj)
			{
				if (obj != cache_MaterialGroups)
				{
					if (cache_MaterialGroups != null)
					{
						((INotifyPropertyChanged)cache_MaterialGroups).PropertyChanged -= PropertyChanged_MaterialGroups;
						((INotifyCollectionChanged)cache_MaterialGroups).CollectionChanged -= CollectionChanged_MaterialGroups;
						cache_MaterialGroups = null;
					}
					if (obj != null)
					{
						cache_MaterialGroups = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_MaterialGroups;
						((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_MaterialGroups;
					}
				}
			}
		}

		private DailyNoteWindow dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private GridView obj5;

		private Grid obj6;

		private TextBlock obj7;

		private Grid obj9;

		private TextBlock obj10;

		private ItemsControl obj11;

		private Border obj15;

		private TextBlock obj16;

		private Image obj17;

		private TextBlock obj18;

		private TextBlock obj20;

		private DailyNoteWindow_obj1_BindingsTracking bindingsTracking;

		public DailyNoteWindow_obj1_Bindings()
		{
			bindingsTracking = new DailyNoteWindow_obj1_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 5:
				obj5 = target.As<GridView>();
				break;
			case 6:
				obj6 = target.As<Grid>();
				break;
			case 7:
				obj7 = target.As<TextBlock>();
				break;
			case 9:
				obj9 = target.As<Grid>();
				break;
			case 10:
				obj10 = target.As<TextBlock>();
				break;
			case 11:
				obj11 = target.As<ItemsControl>();
				break;
			case 15:
				obj15 = target.As<Border>();
				break;
			case 16:
				obj16 = target.As<TextBlock>();
				break;
			case 17:
				obj17 = target.As<Image>();
				break;
			case 18:
				obj18 = target.As<TextBlock>();
				break;
			case 20:
				obj20 = target.As<TextBlock>();
				break;
			case 8:
			case 12:
			case 13:
			case 14:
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
				dataRoot = newDataRoot.As<DailyNoteWindow>();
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

		private void Update_(DailyNoteWindow obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_(obj);
			if (obj != null && (phase & -1073741823) != 0)
			{
				Update_Activities(obj.Activities, phase);
				Update_IsLoadingActivities(obj.IsLoadingActivities, phase);
				Update_StatusText(obj.StatusText, phase);
				Update_IsLoadingMaterials(obj.IsLoadingMaterials, phase);
				Update_MaterialGroups(obj.MaterialGroups, phase);
				Update_BirthdayInfoVisibility(obj.BirthdayInfoVisibility, phase);
				Update_BirthdayRoleName(obj.BirthdayRoleName, phase);
				Update_BirthdayRoleIcon(obj.BirthdayRoleIcon, phase);
				Update_TodayDate(obj.TodayDate, phase);
			}
		}

		private void Update_Activities(ObservableCollection<ActivityItem> obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_Activities(obj);
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj5, obj, null);
			}
		}

		private void Update_IsLoadingActivities(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				Update_IsLoadingActivities_Cast_IsLoadingActivities_To_Visibility((!obj) ? Visibility.Collapsed : Visibility.Visible, phase);
			}
		}

		private void Update_IsLoadingActivities_Cast_IsLoadingActivities_To_Visibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj6, obj);
			}
		}

		private void Update_StatusText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj7, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj10, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj20, obj, null);
			}
		}

		private void Update_IsLoadingMaterials(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				Update_IsLoadingMaterials_Cast_IsLoadingMaterials_To_Visibility((!obj) ? Visibility.Collapsed : Visibility.Visible, phase);
			}
		}

		private void Update_IsLoadingMaterials_Cast_IsLoadingMaterials_To_Visibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj9, obj);
			}
		}

		private void Update_MaterialGroups(ObservableCollection<MaterialGroup> obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_MaterialGroups(obj);
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj11, obj, null);
			}
		}

		private void Update_BirthdayInfoVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj15, obj);
			}
		}

		private void Update_BirthdayRoleName(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj16, obj, null);
			}
		}

		private void Update_BirthdayRoleIcon(ImageSource obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Image_Source(obj17, obj, null);
			}
		}

		private void Update_TodayDate(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj18, obj, null);
			}
		}
	}

	private string _todayDate = "---";

	private string _statusText = "DailyNote_Initializing".GetLocalized();

	private string _birthdayRoleName;

	private ImageSource _birthdayRoleIcon;

	private Visibility _birthdayInfoVisibility = Visibility.Collapsed;

	private bool _isLoadingMaterials = true;

	private bool _isLoadingActivities = true;

	private bool _isWebViewInitialized;

	private bool _isRefreshing;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid AppTitleBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Pivot MainPivot;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private WebView2 ScraperWebView;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private IDailyNoteWindow_Bindings Bindings;

	public ObservableCollection<MaterialGroup> MaterialGroups { get; } = new ObservableCollection<MaterialGroup>();

	public ObservableCollection<ActivityItem> Activities { get; } = new ObservableCollection<ActivityItem>();

	public string TodayDate
	{
		get
		{
			return _todayDate;
		}
		set
		{
			_todayDate = value;
			OnPropertyChanged("TodayDate");
		}
	}

	public string StatusText
	{
		get
		{
			return _statusText;
		}
		set
		{
			_statusText = value;
			OnPropertyChanged("StatusText");
		}
	}

	public string? BirthdayRoleName
	{
		get
		{
			return _birthdayRoleName;
		}
		set
		{
			_birthdayRoleName = value;
			OnPropertyChanged("BirthdayRoleName");
			UpdateBirthdayVisibility();
		}
	}

	public ImageSource BirthdayRoleIcon
	{
		get
		{
			return _birthdayRoleIcon;
		}
		set
		{
			_birthdayRoleIcon = value;
			OnPropertyChanged("BirthdayRoleIcon");
		}
	}

	public Visibility BirthdayInfoVisibility
	{
		get
		{
			return _birthdayInfoVisibility;
		}
		set
		{
			_birthdayInfoVisibility = value;
			OnPropertyChanged("BirthdayInfoVisibility");
		}
	}

	public bool IsLoadingMaterials
	{
		get
		{
			return _isLoadingMaterials;
		}
		set
		{
			_isLoadingMaterials = value;
			OnPropertyChanged("IsLoadingMaterials");
		}
	}

	public bool IsLoadingActivities
	{
		get
		{
			return _isLoadingActivities;
		}
		set
		{
			_isLoadingActivities = value;
			OnPropertyChanged("IsLoadingActivities");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	private async Task<bool> FetchActivitiesAsync()
	{
		StatusText = "DailyNote_FetchingActivities".GetLocalized();
		string uriString = "https://baike.mihoyo.com/ys/obc/channel/position/48/53?bbs_presentation_style=no_header&visit_device=pc&no_page_view=1";
		try
		{
			Activities.Clear();
			TaskCompletionSource<bool> tcs = new TaskCompletionSource<bool>();
			ScraperWebView.NavigationCompleted += NavHandler;
			ScraperWebView.Source = new Uri(uriString);
			Task<bool> task = tcs.Task;
			Task delayTask = Task.Delay(20000);
			Task obj = await Task.WhenAny(task, delayTask);
			ScraperWebView.NavigationCompleted -= NavHandler;
			if (obj == delayTask)
			{
				return false;
			}
			if (!(await WaitForElementAsync(".hit-card-list")))
			{
				return false;
			}
			string javascriptCode = "\n            (function() {\n                var list = [];\n                try {\n                    var items = document.querySelectorAll('.hit-card-list li');\n                    items.forEach(item => {\n                       var title = item.querySelector('h5');\n                       var subtitle = item.querySelector('p');\n                       \n                       var imgDiv = item.querySelector('.item__left');\n                       var imgUrl = '';\n                       if(imgDiv) {\n                           imgUrl = imgDiv.getAttribute('data-src');\n                           if(!imgUrl && imgDiv.style.backgroundImage) {\n                               imgUrl = imgDiv.style.backgroundImage.slice(4, -1).replace(/['\"]/g, '');\n                           }\n                       }\n                       if(!imgUrl) {\n                           var imgTag = item.querySelector('img');\n                           if(imgTag) imgUrl = imgTag.getAttribute('data-src') || imgTag.src;\n                       }\n\n                       var countdown = item.querySelector('.count-down');\n                       \n                       if(title) {\n                           list.push({\n                               title: title.textContent.trim(),\n                               subtitle: subtitle ? subtitle.textContent.trim() : '',\n                               img: imgUrl || '',\n                               time: countdown ? countdown.textContent.trim() : ''\n                           });\n                       }\n                    });\n                } catch(e) { return JSON.stringify({error: e.message}); }\n                return JSON.stringify(list);\n            })();";
			string text = await ScraperWebView.ExecuteScriptAsync(javascriptCode);
			if (text != "null")
			{
				List<RawActivityItem> list = JsonSerializer.Deserialize<List<RawActivityItem>>(JsonSerializer.Deserialize<string>(text));
				if (list != null)
				{
					foreach (RawActivityItem item in list)
					{
						if (!string.IsNullOrEmpty(item.title))
						{
							ActivityItem activityItem = new ActivityItem
							{
								Title = item.title,
								Subtitle = item.subtitle,
								Countdown = item.time
							};
							if (!string.IsNullOrEmpty(item.img))
							{
								activityItem.Image = new BitmapImage(new Uri(item.img));
							}
							Activities.Add(activityItem);
						}
					}
				}
			}
			return Activities.Count > 0;
			void NavHandler(WebView2 s, CoreWebView2NavigationCompletedEventArgs e)
			{
				tcs.TrySetResult(result: true);
			}
		}
		catch (Exception)
		{
			return false;
		}
	}

	private async Task<bool> FetchDailyMaterialsAsync()
	{
		StatusText = "DailyNote_FetchingMaterials".GetLocalized();
		string uriString = "https://baike.mihoyo.com/ys/obc/channel/map/193?bbs_presentation_style=no_header&visit_device=pc";
		try
		{
			MaterialGroups.Clear();
			TaskCompletionSource<bool> tcs = new TaskCompletionSource<bool>();
			ScraperWebView.NavigationCompleted += NavHandler;
			ScraperWebView.Source = new Uri(uriString);
			Task<bool> task = tcs.Task;
			Task delayTask = Task.Delay(20000);
			Task obj = await Task.WhenAny(task, delayTask);
			ScraperWebView.NavigationCompleted -= NavHandler;
			if (obj == delayTask)
			{
				return false;
			}
			if (!(await WaitForElementAsync(".channel__calendar")))
			{
				return false;
			}
			string javascriptCode = "\n            (function() {\n                var result = { date: '', birthday: null, groups: [] };\n                try {\n                    var dateEl = document.querySelector('.calendar__today-date');\n                    if(dateEl) result.date = dateEl.innerText.trim().replace(/[\\r\\n]/g, ' ');\n                    var bdayEl = document.querySelector('.calendar__today-event-birthday');\n                    if(bdayEl) {\n                       var name = bdayEl.querySelector('.calendar__today-name');\n                       var img = bdayEl.querySelector('img');\n                       result.birthday = { \n                           name: name ? name.textContent.replace('今天是','').replace('的生日哦~','').trim() : '', \n                           img: img ? img.src : '' \n                       };\n                    }\n                    var rows = document.querySelectorAll('.cal-pc__row');\n                    rows.forEach(row => {\n                        var colName = row.querySelector('.cal-pc__col');\n                        if(!colName || colName.classList.contains('cal-pc__slider') || colName.classList.contains('cal-pc__month')) return;\n                        var catName = colName.textContent.trim();\n                        if(catName.length < 2 && '一二三四五六日'.includes(catName)) return;\n                        var group = { category: catName, items: [] };\n                        var items = row.querySelectorAll('.cal-pc__item');\n                        items.forEach(item => {\n                            var nameEl = item.querySelector('.cal-pc__name');\n                            var imgEl = item.querySelector('.cal-pc__img');\n                            var imgUrl = imgEl ? (imgEl.getAttribute('data-src') || imgEl.src) : '';\n                            var popover = item.querySelector('.cal-material-popover');\n                            var domainName = '';\n                            var matImages = [];\n                            if(popover) {\n                                var domainEl = popover.querySelector('.way__content--title');\n                                if(domainEl) domainName = domainEl.textContent.trim();\n                                popover.querySelectorAll('.cal-material-popover__item img').forEach(m => {\n                                    matImages.push(m.getAttribute('data-src') || m.src);\n                                });\n                            }\n                            if(nameEl) {\n                                group.items.push({\n                                    name: nameEl.textContent.trim(),\n                                    icon: imgUrl,\n                                    domain: domainName,\n                                    materials: matImages\n                                });\n                            }\n                        });\n                        if(group.items.length > 0) result.groups.push(group);\n                    });\n                } catch(e) { return JSON.stringify({error: e.message}); }\n                return JSON.stringify(result);\n            })();";
			string text = await ScraperWebView.ExecuteScriptAsync(javascriptCode);
			if (text != "null")
			{
				string text2 = JsonSerializer.Deserialize<string>(text);
				if (text2 != null && text2.Contains("\"error\":"))
				{
					return false;
				}
				using JsonDocument jsonDocument = JsonDocument.Parse(text2);
				JsonElement rootElement = jsonDocument.RootElement;
				if (rootElement.TryGetProperty("date", out var value))
				{
					TodayDate = value.GetString();
				}
				if (rootElement.TryGetProperty("birthday", out var value2) && value2.ValueKind != JsonValueKind.Null)
				{
					BirthdayRoleName = value2.GetProperty("name").GetString();
					string text3 = value2.GetProperty("img").GetString();
					if (!string.IsNullOrEmpty(text3))
					{
						BirthdayRoleIcon = new BitmapImage(new Uri(text3));
					}
				}
				if (rootElement.TryGetProperty("groups", out var value3))
				{
					foreach (JsonElement item in value3.EnumerateArray())
					{
						MaterialGroup materialGroup = new MaterialGroup
						{
							CategoryName = item.GetProperty("category").GetString()
						};
						foreach (JsonElement item2 in item.GetProperty("items").EnumerateArray())
						{
							RawMaterialItem rawMaterialItem = JsonSerializer.Deserialize<RawMaterialItem>(item2.GetRawText());
							MaterialItem materialItem = new MaterialItem
							{
								Name = rawMaterialItem?.name,
								DomainName = rawMaterialItem?.domain
							};
							if (!string.IsNullOrEmpty(rawMaterialItem?.icon))
							{
								materialItem.IconImage = new BitmapImage(new Uri(rawMaterialItem.icon));
							}
							foreach (string item3 in rawMaterialItem?.materials)
							{
								if (!string.IsNullOrEmpty(item3))
								{
									materialItem.Materials.Add(new BitmapImage(new Uri(item3)));
								}
							}
							materialGroup.Items.Add(materialItem);
						}
						MaterialGroups.Add(materialGroup);
					}
				}
			}
			return MaterialGroups.Count > 0;
			void NavHandler(WebView2 s, CoreWebView2NavigationCompletedEventArgs e)
			{
				tcs.TrySetResult(result: true);
			}
		}
		catch (Exception)
		{
			return false;
		}
	}

	private void UpdateBirthdayVisibility()
	{
		BirthdayInfoVisibility = (string.IsNullOrEmpty(BirthdayRoleName) ? Visibility.Collapsed : Visibility.Visible);
	}

	private async void DailyNoteWindow_Activated(object sender, WindowActivatedEventArgs args)
	{
		if (!_isWebViewInitialized)
		{
			_isWebViewInitialized = true;
			await InitializeAndFetchAsync();
		}
	}

	private void OnRefreshClick(object sender, RoutedEventArgs e)
	{
		if (!_isRefreshing)
		{
			InitializeAndFetchAsync();
		}
	}

	private async Task InitializeAndFetchAsync()
	{
		_isRefreshing = true;
		try
		{
			StatusText = "DailyNote_Connecting".GetLocalized();
			MaterialGroups.Clear();
			Activities.Clear();
			await ScraperWebView.EnsureCoreWebView2Async();
			LocalWebPolicy.Attach(ScraperWebView.CoreWebView2);
			ScraperWebView.CoreWebView2.Settings.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36";
			ScraperWebView.CoreWebView2.Settings.IsScriptEnabled = true;
			await ScraperWebView.CoreWebView2.CallDevToolsProtocolMethodAsync("Emulation.setDeviceMetricsOverride", "{\"width\": 1920, \"height\": 1080, \"deviceScaleFactor\": 1, \"mobile\": false}");
			bool flag = false;
			int retryCountMat = 0;
			IsLoadingMaterials = true;
			while (!flag)
			{
				if (retryCountMat > 0)
				{
					StatusText = "DailyNote_Connecting".GetLocalized();
					await Task.Delay(300);
				}
				flag = await FetchDailyMaterialsAsync();
				if (!flag)
				{
					retryCountMat++;
				}
			}
			IsLoadingMaterials = false;
			bool flag2 = false;
			int retryCountAct = 0;
			IsLoadingActivities = true;
			while (!flag2)
			{
				if (retryCountAct > 0)
				{
					StatusText = "DailyNote_Connecting".GetLocalized();
					await Task.Delay(300);
				}
				flag2 = await FetchActivitiesAsync();
				if (!flag2)
				{
					retryCountAct++;
				}
			}
			IsLoadingActivities = false;
			StatusText = "DailyNote_Updated".GetLocalized();
		}
		catch (Exception)
		{
			StatusText = "DailyNote_InitError".GetLocalized();
			IsLoadingMaterials = false;
			IsLoadingActivities = false;
		}
		finally
		{
			_isRefreshing = false;
		}
	}

	private async Task<bool> WaitForElementAsync(string selector, int timeoutMs = 10000)
	{
		for (int elapsed = 0; elapsed < timeoutMs; elapsed += 200)
		{
			try
			{
				string javascriptCode = "document.querySelectorAll('" + selector + "').length";
				if (int.TryParse(await ScraperWebView.ExecuteScriptAsync(javascriptCode), out var result) && result > 0)
				{
					return true;
				}
			}
			catch
			{
			}
			await Task.Delay(200);
		}
		return false;
	}

	public DailyNoteWindow()
	{
		InitializeComponent();
		base.Activated += DailyNoteWindow_Activated;
		base.ExtendsContentIntoTitleBar = true;
		SetTitleBar(AppTitleBar);
	}

	private void OnPropertyChanged(string propertyName)
	{
		this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Windows/DailyNoteWindow.xaml");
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
		case 3:
			MainPivot = target.As<Pivot>();
			break;
		case 4:
			ScraperWebView = target.As<WebView2>();
			break;
		case 19:
			target.As<Button>().Click += OnRefreshClick;
			break;
		}
		_contentLoaded = true;
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public IComponentConnector GetBindingConnector(int connectionId, object target)
	{
		IComponentConnector result = null;
		if (connectionId == 1)
		{
			Window obj = (Window)target;
			DailyNoteWindow_obj1_Bindings dailyNoteWindow_obj1_Bindings = new DailyNoteWindow_obj1_Bindings();
			result = dailyNoteWindow_obj1_Bindings;
			dailyNoteWindow_obj1_Bindings.SetDataRoot(this);
			Bindings = dailyNoteWindow_obj1_Bindings;
			obj.Activated += dailyNoteWindow_obj1_Bindings.Activated;
		}
		return result;
	}
}
