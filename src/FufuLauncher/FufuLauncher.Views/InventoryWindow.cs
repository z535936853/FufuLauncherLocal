using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Messaging;
using FufuLauncher.Helpers;
using FufuLauncher.Messages;
using FufuLauncher.Models;
using FufuLauncher.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Markup;
using WinRT;
using WinRT.FufuLauncherVtableClasses;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
public sealed class InventoryWindow : Window, IComponentConnector
{
	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private interface IInventoryWindow_Bindings
	{
		void Initialize();

		void Update();

		void StopTracking();

		void DisconnectUnloadedObject(int connectionId);
	}

	private interface IInventoryWindow_BindingsScopeConnector
	{
		WeakReference Parent { get; set; }

		bool ContainsElement(int connectionId);

		void RegisterForElementConnection(int connectionId, IComponentConnector connector);
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	private static class XamlBindingSetters
	{
		public static void Set_FufuLauncher_Views_GameRoleSelector_Scope(GameRoleSelector obj, GameRoleScope value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = (GameRoleScope)XamlBindingHelper.ConvertValue(typeof(GameRoleScope), targetNullValue);
			}
			obj.Scope = value;
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
	[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
	private class InventoryWindow_obj1_Bindings : IComponentConnector, IInventoryWindow_Bindings
	{
		private InventoryWindow dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private GameRoleSelector obj3;

		public void Connect(int connectionId, object target)
		{
			if (connectionId == 3)
			{
				obj3 = target.As<GameRoleSelector>();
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
				dataRoot = newDataRoot.As<InventoryWindow>();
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

		private void Update_(InventoryWindow obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_RoleSelection(obj.RoleSelection, phase);
			}
		}

		private void Update_RoleSelection(GameRoleScope obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_GameRoleSelector_Scope(obj3, obj, null);
			}
		}
	}

	private string _cachePath = "";

	private readonly GameRoleService _roles = App.GetService<GameRoleService>();

	private SelectedGameRole? _loadedRole;

	private int _loadVersion;

	private bool _closed;

	private List<InventoryItemModel> _currentItems = new List<InventoryItemModel>();

	private static readonly HttpClient _httpClient = new HttpClient(new HttpClientHandler
	{
		AutomaticDecompression = (DecompressionMethods.GZip | DecompressionMethods.Deflate)
	});

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid AppTitleBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ListView TargetListView;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private GridView InventoryGridView;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button RefreshButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock StatusText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private IInventoryWindow_Bindings Bindings;

	public GameRoleScope RoleSelection { get; } = new GameRoleScope();

	public InventoryWindow()
	{
		InitializeComponent();
		base.ExtendsContentIntoTitleBar = true;
		SetTitleBar(AppTitleBar);
		WeakReferenceMessenger.Default.Register<GameRoleChangedMessage>(this, delegate
		{
			if (!RoleSelection.HasOverride)
			{
				base.DispatcherQueue.TryEnqueue(async delegate
				{
					await LoadInitialDataAsync();
				});
			}
		});
		WeakReferenceMessenger.Default.Register(this, delegate(object r, FeatureGameRoleChangedMessage m)
		{
			if (m.Scope == RoleSelection)
			{
				base.DispatcherQueue.TryEnqueue(async delegate
				{
					await LoadInitialDataAsync();
				});
			}
		});
		WeakReferenceMessenger.Default.Register(this, delegate(object r, GameRolesUpdatedMessage m)
		{
			AccountEntry activeAccountEntry = App.GetService<AccountManager>().GetActiveAccountEntry();
			if (activeAccountEntry?.Id == m.AccountId && RoleSelection.Current(activeAccountEntry) == null)
			{
				base.DispatcherQueue.TryEnqueue(async delegate
				{
					await LoadInitialDataAsync();
				});
			}
		});
		WeakReferenceMessenger.Default.Register<AccountChangedMessage>(this, delegate
		{
			RoleSelection.Reset();
			base.DispatcherQueue.TryEnqueue(async delegate
			{
				await LoadInitialDataAsync();
			});
		});
		base.Closed += delegate
		{
			_closed = true;
			_loadVersion++;
			WeakReferenceMessenger.Default.UnregisterAll(this);
		};
		if (_httpClient.DefaultRequestHeaders.UserAgent.Count == 0)
		{
			_httpClient.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36");
			_httpClient.DefaultRequestHeaders.Add("Referer", "https://webstatic.mihoyo.com");
		}
		LoadInitialDataAsync();
	}

	private async Task LoadInitialDataAsync()
	{
		if (_closed)
		{
			return;
		}
		int version = ++_loadVersion;
		_loadedRole = null;
		RefreshButton.IsEnabled = true;
		_currentItems = new List<InventoryItemModel>();
		RefreshUiBindings();
		try
		{
			SelectedGameRole selected = await _roles.GetCurrentAsync(RoleSelection);
			if (version != _loadVersion || _closed || selected == null)
			{
				return;
			}
			_cachePath = GetCachePath(selected);
			if (File.Exists(_cachePath))
			{
				InventoryData inventoryData = JsonSerializer.Deserialize<InventoryData>(await File.ReadAllTextAsync(_cachePath));
				if (version != _loadVersion || _closed || !_roles.IsCurrent(selected, RoleSelection))
				{
					return;
				}
				if (inventoryData != null)
				{
					_loadedRole = selected;
					_currentItems = inventoryData.Items;
					RefreshUiBindings();
					StatusText.Text = string.Format("Inventory_LastUpdated_Format".GetLocalized(), DateTimeOffset.FromUnixTimeSeconds(inventoryData.LastUpdateTime).LocalDateTime.ToString("MM-dd HH:mm"));
					return;
				}
			}
			await LoadInventoryDataAsync(isManualRefresh: false);
		}
		catch (Exception ex)
		{
			if (version == _loadVersion && !_closed)
			{
				StatusText.Text = ex.Message;
			}
		}
	}

	private static string GetCachePath(SelectedGameRole selected)
	{
		return Path.Combine(AppPaths.DataDir, $"inventory_{selected.Role.region}_{selected.Role.game_uid}.json");
	}

	private void RefreshUiBindings()
	{
		List<InventoryItemModel> itemsSource = _currentItems.OrderByDescending((InventoryItemModel x) => x.OwnedCount).ToList();
		InventoryGridView.ItemsSource = itemsSource;
		TargetListView.ItemsSource = itemsSource;
	}

	private async void OnRefreshClick(object sender, RoutedEventArgs e)
	{
		await LoadInventoryDataAsync(isManualRefresh: true);
	}

	private async void OnTargetValueChanged(NumberBox sender, NumberBoxValueChangedEventArgs args)
	{
		await SaveToCacheAsync();
		List<InventoryItemModel> itemsSource = _currentItems.OrderByDescending((InventoryItemModel x) => x.OwnedCount).ToList();
		InventoryGridView.ItemsSource = null;
		InventoryGridView.ItemsSource = itemsSource;
	}

	private async Task SaveToCacheAsync()
	{
		if (_loadedRole == null || string.IsNullOrEmpty(_cachePath))
		{
			return;
		}
		string cachePath = _cachePath;
		try
		{
			string contents = JsonSerializer.Serialize(new InventoryData
			{
				Items = _currentItems,
				LastUpdateTime = DateTimeOffset.Now.ToUnixTimeSeconds()
			}, new JsonSerializerOptions
			{
				WriteIndented = false
			});
			await File.WriteAllTextAsync(cachePath, contents);
		}
		catch
		{
		}
	}

	private async Task LoadInventoryDataAsync(bool isManualRefresh)
	{
		if (_closed)
		{
			return;
		}
		int version = ++_loadVersion;
		RefreshButton.IsEnabled = false;
		List<InventoryItemModel> existingItems = _currentItems.ToList();
		try
		{
			StatusText.Text = (isManualRefresh ? "Inventory_RequestingMiyoushe".GetLocalized() : "Inventory_FetchingData".GetLocalized());
			SelectedGameRole selected = (await _roles.GetCurrentAsync(RoleSelection)) ?? throw new InvalidOperationException("Inventory_LoginRequired".GetLocalized());
			if (selected.ServerType != "cn")
			{
				throw new InvalidOperationException("Inventory_CnOnly".GetLocalized());
			}
			if (version != _loadVersion || _closed)
			{
				return;
			}
			if (_loadedRole == null || _loadedRole.Role.game_uid != selected.Role.game_uid || _loadedRole.Role.region != selected.Role.region)
			{
				existingItems.Clear();
			}
			string cookie = string.Join("; ", selected.Cookies.Select<KeyValuePair<string, string>, string>((KeyValuePair<string, string> x) => x.Key + "=" + x.Value));
			List<InventoryItemModel> list = await SyncInventoryFromApiAsync(cookie, selected.Role.game_uid, selected.Role.region);
			if (version != _loadVersion || _closed || !_roles.IsCurrent(selected, RoleSelection))
			{
				return;
			}
			foreach (InventoryItemModel newItem in list)
			{
				InventoryItemModel inventoryItemModel = existingItems.FirstOrDefault((InventoryItemModel i) => i.Id == newItem.Id);
				if (inventoryItemModel != null)
				{
					newItem.TargetCount = inventoryItemModel.TargetCount;
				}
			}
			_loadedRole = selected;
			_cachePath = GetCachePath(selected);
			_currentItems = list;
			await SaveToCacheAsync();
			if (version == _loadVersion && !_closed && _roles.IsCurrent(selected, RoleSelection))
			{
				RefreshUiBindings();
				StatusText.Text = string.Format("Inventory_SyncSuccess_Format".GetLocalized(), DateTime.Now.ToString("HH:mm:ss"));
			}
		}
		catch (Exception ex)
		{
			if (version == _loadVersion && !_closed)
			{
				StatusText.Text = string.Format("Inventory_SyncFailed_Format".GetLocalized(), ex.Message);
			}
		}
		finally
		{
			if (version == _loadVersion && !_closed)
			{
				RefreshButton.IsEnabled = true;
			}
		}
	}

	private async Task<List<InventoryItemModel>> SyncInventoryFromApiAsync(string cookie, string uid, string region)
	{
		var payload = new
		{
			page = 1,
			size = 1000,
			is_all = true
		};
		using JsonDocument avatarDoc = JsonDocument.Parse(await PostWithCookieAsync("https://api-takumi.mihoyo.com/event/e20200928calculate/v1/avatar/list", payload, cookie));
		List<(int Id, List<int> SkillIds, int WeaponCatId)> avatars = new List<(int, List<int>, int)>();
		foreach (JsonElement item in avatarDoc.RootElement.GetProperty("data").GetProperty("list").EnumerateArray())
		{
			if (!(item.GetProperty("name").GetString() == "旅行者"))
			{
				List<int> list = (from s in item.GetProperty("skill_list").EnumerateArray()
					where s.GetProperty("max_level").GetInt32() > 1
					select s.GetProperty("group_id").GetInt32()).ToList();
				if (list.Count > 0)
				{
					avatars.Add((item.GetProperty("id").GetInt32(), list, item.GetProperty("weapon_cat_id").GetInt32()));
				}
			}
		}
		var payload2 = new
		{
			page = 1,
			size = 1000,
			weapon_levels = new int[5] { 1, 2, 3, 4, 5 }
		};
		using JsonDocument weaponDoc = JsonDocument.Parse(await PostWithCookieAsync("https://api-takumi.mihoyo.com/event/e20200928calculate/v1/weapon/list", payload2, cookie));
		Dictionary<int, JsonElement> weaponDict = (from w in weaponDoc.RootElement.GetProperty("data").GetProperty("list").EnumerateArray()
			group w by w.GetProperty("weapon_cat_id").GetInt32()).ToDictionary((IGrouping<int, JsonElement> g) => g.Key, (IGrouping<int, JsonElement> g) => g.First());
		var payload3 = new
		{
			items = Enumerable.Select(avatars, ((int Id, List<int> SkillIds, int WeaponCatId) a) => new
			{
				avatar_id = a.Id,
				avatar_level_current = 1,
				avatar_level_target = 90,
				skill_list = a.SkillIds.Select((int sid) => new
				{
					id = sid,
					level_current = 1,
					level_target = 10
				}).ToArray(),
				weapon = new
				{
					id = weaponDict[a.WeaponCatId].GetProperty("id").GetInt32(),
					level_current = 1,
					level_target = 90
				}
			}).ToList(),
			region = region,
			uid = uid
		};
		using JsonDocument jsonDocument = JsonDocument.Parse(await PostWithCookieAsync("https://api-takumi.mihoyo.com/event/e20200928calculate/v3/batch_compute", payload3, cookie));
		List<InventoryItemModel> list2 = new List<InventoryItemModel>();
		foreach (JsonElement item2 in jsonDocument.RootElement.GetProperty("data").GetProperty("overall_consume").EnumerateArray())
		{
			int num = item2.GetProperty("num").GetInt32() - item2.GetProperty("lack_num").GetInt32();
			if (num > 0)
			{
				list2.Add(new InventoryItemModel
				{
					Id = item2.GetProperty("id").GetInt32(),
					Name = (item2.GetProperty("name").GetString() ?? "Common_Unknown".GetLocalized()),
					OwnedCount = num,
					IconUrl = (item2.TryGetProperty("icon", out var value) ? value.GetString() : "")
				});
			}
		}
		return list2;
	}

	private async Task<string> PostWithCookieAsync(string url, object payload, string cookie)
	{
		HttpRequestMessage httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, url);
		httpRequestMessage.Headers.Add("Cookie", cookie);
		httpRequestMessage.Content = JsonContent.Create(payload);
		using HttpResponseMessage response = await _httpClient.SendAsync(httpRequestMessage);
		response.EnsureSuccessStatusCode();
		string text = await response.Content.ReadAsStringAsync();
		using JsonDocument jsonDocument = JsonDocument.Parse(text);
		if (!jsonDocument.RootElement.TryGetProperty("retcode", out var value) || value.GetInt32() != 0)
		{
			throw new InvalidOperationException("Inventory_ApiRequestFailed".GetLocalized());
		}
		return text;
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Windows/InventoryWindow.xaml");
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
		case 4:
			TargetListView = target.As<ListView>();
			break;
		case 6:
			target.As<NumberBox>().ValueChanged += OnTargetValueChanged;
			break;
		case 7:
			InventoryGridView = target.As<GridView>();
			break;
		case 9:
			RefreshButton = target.As<Button>();
			RefreshButton.Click += OnRefreshClick;
			break;
		case 10:
			StatusText = target.As<TextBlock>();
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
			InventoryWindow_obj1_Bindings inventoryWindow_obj1_Bindings = new InventoryWindow_obj1_Bindings();
			result = inventoryWindow_obj1_Bindings;
			inventoryWindow_obj1_Bindings.SetDataRoot(this);
			Bindings = inventoryWindow_obj1_Bindings;
			obj.Activated += inventoryWindow_obj1_Bindings.Activated;
		}
		return result;
	}
}
