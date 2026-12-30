using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using FufuLauncher.Models.Miyoushe;
using FufuLauncher.Services.Miyoushe;
using HtmlAgilityPack;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Input;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using Windows.Storage.Streams;
using Windows.System;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
[WinRTExposedType(typeof(FufuLauncher_Views_Controls_CycleChallenge_SpiralAbyssPanelWinRTTypeDetails))]
public sealed class MiyousheShopView : UserControl, IComponentConnector
{
	private enum ShopPaneKind
	{
		Catalog,
		Plans,
		Pendants
	}

	private sealed record DetailSnapshot(MiyousheShopGoods Goods, string Notes, long LoadedAt);

	private const string ViewModeSetting = "MiyousheShopGridView";

	private const string DetailsWidthSetting = "MiyousheShopDetailsWidth";

	private const double MinimumCatalogWidth = 310.0;

	private const double MinimumDetailsWidth = 248.0;

	private const double MaximumDetailsWidth = 540.0;

	private const double DividerWidth = 12.0;

	private const double MinimumTileWidth = 144.0;

	private const double MaximumTileWidth = 184.0;

	private readonly ILocalSettingsService _settings = App.GetService<ILocalSettingsService>();

	private readonly InputSystemCursor _resizeCursor = InputSystemCursor.Create(InputSystemCursorShape.SizeWestEast);

	private Task? _layoutLoad;

	private double _preferredDetailsWidth = 320.0;

	private bool _gridView;

	private bool _updatingSelection;

	private const int TileImageWidth = 240;

	private const int PreviewImageWidth = 720;

	private const int TileDecodeWidth = 120;

	private const int PreviewDecodeWidth = 320;

	private readonly ObservableCollection<MiyoushePendantItem> _pendants = new ObservableCollection<MiyoushePendantItem>();

	private readonly Dictionary<string, ImageSource> _pendantIcons = new Dictionary<string, ImageSource>(StringComparer.Ordinal);

	private IReadOnlyList<MiyoushePendant> _allPendants = Array.Empty<MiyoushePendant>();

	private CancellationTokenSource? _pendantRequest;

	private CancellationTokenSource? _pendantSave;

	private MiyoushePendantItem? _pendant;

	private ShopPaneKind _pane;

	private bool _pendantsLoaded;

	private bool _pendantSaving;

	private bool _renderingPendants;

	private int _previewVersion;

	private const int DetailCacheLifetimeMs = 20000;

	private readonly MiyousheShopClient _client = App.GetService<MiyousheShopClient>();

	private readonly MiyousheShopPlans _planStore = App.GetService<MiyousheShopPlans>();

	private readonly MiyousheShopExecution _execution = App.GetService<MiyousheShopExecution>();

	private readonly ObservableCollection<MiyousheShopGoods> _goods = new ObservableCollection<MiyousheShopGoods>();

	private readonly Dictionary<string, DetailSnapshot> _detailCache = new Dictionary<string, DetailSnapshot>(StringComparer.Ordinal);

	private readonly Microsoft.UI.Dispatching.DispatcherQueueTimer _countdown;

	private IReadOnlyList<MiyousheShopPlan> _plans = Array.Empty<MiyousheShopPlan>();

	private CancellationTokenSource? _lifetime;

	private CancellationTokenSource? _listRequest;

	private CancellationTokenSource? _detailRequest;

	private MiyousheShopSession? _catalogSession;

	private MiyousheShopGoods? _detail;

	private DateTimeOffset? _nextUiDeadline;

	private int _page;

	private string? _loadedGame;

	private string _game = "all";

	private string _accountId = "";

	private string _accountName = "";

	private bool _open;

	private bool _saving;

	private ContentDialog? _dialog;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private InfoBar ShopStatus;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid CatalogPane;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid PlansPane;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid PendantsPane;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock PendantPlaceholder;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ScrollViewer PendantDetailsScroll;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock PendantName;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Border PendantStateBadge;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock PendantDescription;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock PendantAuthor;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock PendantRemain;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button EquipPendantButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button RemovePendantButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ProgressBar PendantSaveProgress;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock PendantState;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private FontIcon PendantAvatarFallback;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Image PendantPreview;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ImageBrush PendantAvatarBrush;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ProgressBar PendantProgress;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private GridView PendantGrid;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock EmptyPendants;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private CheckBox OwnedOnlyCheck;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock EmptyPlans;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ListView PlansList;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ColumnDefinition DetailsColumn;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Thumb DetailDivider;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock DetailsPlaceholder;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ScrollViewer DetailsScroll;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock GoodsName;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Border GoodsTiming;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button ScheduleButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button ExchangeButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ProgressBar DetailProgress;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel GoodsNotes;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock GoodsDetails;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock GoodsOpeningLabel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock GoodsOpening;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock GoodsRestockQuantity;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock GoodsCountdown;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock GoodsPrice;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock GoodsStock;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Image GoodsImage;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ProgressBar ListProgress;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ListView GoodsList;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private GridView GoodsGrid;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock EmptyGoods;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button MoreGoods;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Border ViewModeControls;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button PendantsButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button PlansButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ToggleButton ListViewButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ToggleButton GridViewButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	private ListViewBase ActiveGoodsView
	{
		get
		{
			if (!_gridView)
			{
				return GoodsList;
			}
			return GoodsGrid;
		}
	}

	private double AvailableDetailsWidth
	{
		get
		{
			if (!(CatalogPane.ActualWidth > 0.0))
			{
				return 540.0;
			}
			return Math.Clamp(CatalogPane.ActualWidth - 12.0 - 310.0, 248.0, 540.0);
		}
	}

	private bool PendantsVisible => _pane == ShopPaneKind.Pendants;

	internal event Action<IReadOnlyList<MiyousheShopGame>>? GamesLoaded;

	private async Task RestoreLayoutAsync()
	{
		try
		{
			object[] array = await Task.WhenAll<object>(_settings.ReadSettingAsync("MiyousheShopGridView"), _settings.ReadSettingAsync("MiyousheShopDetailsWidth"));
			if (array[1] is double num && double.IsFinite(num))
			{
				_preferredDetailsWidth = Math.Clamp(num, 248.0, 540.0);
			}
			MiyousheShopView miyousheShopView = this;
			object obj = array[0];
			miyousheShopView.ApplyViewMode(obj is bool && (bool)obj);
			ApplyDetailsWidth();
		}
		catch (Exception)
		{
		}
		finally
		{
			ToggleButton listViewButton = ListViewButton;
			ToggleButton gridViewButton = GridViewButton;
			bool flag = (DetailDivider.IsEnabled = true);
			bool isEnabled = (gridViewButton.IsEnabled = flag);
			listViewButton.IsEnabled = isEnabled;
		}
	}

	private async void OnViewModeClick(object sender, RoutedEventArgs e)
	{
		ToggleButton toggleButton = (ToggleButton)sender;
		bool flag = toggleButton == GridViewButton;
		if (flag == _gridView)
		{
			toggleButton.IsChecked = true;
			return;
		}
		ApplyViewMode(flag);
		await _settings.TrySaveSettingAsync("MiyousheShopGridView", flag);
	}

	private void ApplyViewMode(bool grid)
	{
		object selectedItem = ActiveGoodsView.SelectedItem;
		_updatingSelection = true;
		try
		{
			_gridView = grid;
			ListViewButton.IsChecked = !grid;
			GridViewButton.IsChecked = grid;
			GoodsList.Visibility = (grid ? Visibility.Collapsed : Visibility.Visible);
			GoodsGrid.Visibility = ((!grid) ? Visibility.Collapsed : Visibility.Visible);
			ActiveGoodsView.SelectedItem = selectedItem;
		}
		finally
		{
			_updatingSelection = false;
		}
		if (selectedItem != null)
		{
			ActiveGoodsView.ScrollIntoView(selectedItem);
		}
	}

	private void OnCatalogSizeChanged(object sender, SizeChangedEventArgs e)
	{
		ApplyDetailsWidth();
	}

	private void OnGoodsGridSizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (GoodsGrid.ItemsPanelRoot is ItemsWrapGrid itemsWrapGrid && !(e.NewSize.Width <= 0.0))
		{
			double num = e.NewSize.Width - 16.0;
			int num2 = Math.Max(1, (int)(num / 144.0));
			itemsWrapGrid.ItemWidth = Math.Clamp(Math.Floor(num / (double)num2), 144.0, 184.0);
		}
	}

	private void ApplyDetailsWidth()
	{
		double num = Math.Min(_preferredDetailsWidth, AvailableDetailsWidth);
		if (DetailsColumn.Width.Value != num)
		{
			DetailsColumn.Width = new GridLength(num);
		}
	}

	private bool ResizeDetails(double horizontalChange)
	{
		double value = DetailsColumn.Width.Value;
		double num = Math.Clamp(value - horizontalChange, 248.0, AvailableDetailsWidth);
		if (num == value)
		{
			return false;
		}
		_preferredDetailsWidth = num;
		ApplyDetailsWidth();
		return true;
	}

	private void OnDetailsDragDelta(object sender, DragDeltaEventArgs e)
	{
		ResizeDetails(e.HorizontalChange);
	}

	private async void OnDetailsDragCompleted(object sender, DragCompletedEventArgs e)
	{
		await _settings.TrySaveSettingAsync("MiyousheShopDetailsWidth", _preferredDetailsWidth);
	}

	private void OnDetailsSplitterEntered(object sender, PointerRoutedEventArgs e)
	{
		base.ProtectedCursor = _resizeCursor;
	}

	private void OnDetailsSplitterExited(object sender, PointerRoutedEventArgs e)
	{
		base.ProtectedCursor = null;
	}

	private async void OnDetailsSplitterKeyDown(object sender, KeyRoutedEventArgs e)
	{
		VirtualKey key = e.Key;
		if ((key == VirtualKey.Left || key == VirtualKey.Right) ? true : false)
		{
			e.Handled = true;
			if (ResizeDetails((e.Key == VirtualKey.Left) ? (-16) : 16))
			{
				await _settings.TrySaveSettingAsync("MiyousheShopDetailsWidth", _preferredDetailsWidth);
			}
		}
	}

	private async void OnTogglePendants(object sender, RoutedEventArgs e)
	{
		if (PendantsVisible)
		{
			ShowPane(ShopPaneKind.Catalog);
			return;
		}
		ShowPane(ShopPaneKind.Pendants);
		await LoadPendantsAsync();
	}

	private void OnOwnedOnlyChanged(object sender, RoutedEventArgs e)
	{
		RenderPendants();
	}

	private async Task LoadPendantsAsync(bool renew = false)
	{
		if (!_open || _lifetime == null || (_pendantsLoaded && !renew))
		{
			return;
		}
		if (_accountId.Length == 0)
		{
			ShowError("MiyoushePendant_LoginRequired");
			return;
		}
		_pendantRequest?.Cancel();
		using CancellationTokenSource request = new CancellationTokenSource();
		_pendantRequest = request;
		CancellationToken ct = request.Token;
		PendantProgress.Visibility = Visibility.Visible;
		try
		{
			using MiyousheClient client = new MiyousheClient((await _execution.GetCatalogSessionAsync(_accountId, ct)).Context);
			IReadOnlyList<MiyoushePendant> pendants = await client.GetPendantsAsync(ct);
			if (ct.IsCancellationRequested)
			{
				return;
			}
			string avatar = "";
			try
			{
				avatar = await client.GetMyAvatarAsync(ct);
			}
			catch (Exception ex) when (!(ex is OperationCanceledException) || !ct.IsCancellationRequested)
			{
			}
			if (ct.IsCancellationRequested)
			{
				return;
			}
			_allPendants = pendants;
			_pendantsLoaded = true;
			ShowAvatar(avatar);
			RenderPendants();
		}
		catch (OperationCanceledException) when (ct.IsCancellationRequested)
		{
		}
		catch (CommunityApiException ex3)
		{
			_pendantsLoaded = false;
			_allPendants = Array.Empty<MiyoushePendant>();
			RenderPendants();
			ShowStatus(ex3.Message, InfoBarSeverity.Warning);
		}
		catch (MiyousheShopException ex4)
		{
			_pendantsLoaded = false;
			ShowStatus(ex4.Message, InfoBarSeverity.Warning);
		}
		catch (Exception ex5) when (((ex5 is HttpRequestException || ex5 is JsonException || ex5 is InvalidDataException || ex5 is IOException || ex5 is TaskCanceledException || ex5 is OperationCanceledException || ex5 is InvalidOperationException) ? 1 : 0) != 0)
		{
			if (!ct.IsCancellationRequested)
			{
				ShowError("MiyoushePendant_LoadError", ex5);
			}
		}
		finally
		{
			if (_pendantRequest == request)
			{
				_pendantRequest = null;
				PendantProgress.Visibility = Visibility.Collapsed;
			}
		}
	}

	private void RenderPendants()
	{
		bool ownedOnly = OwnedOnlyCheck.IsChecked != false;
		MiyoushePendantItem[] array = (from pendant in _allPendants
			where !ownedOnly || pendant.Owned
			orderby pendant.Owned descending, miyoushePendant.IsUsed descending, miyoushePendant.Available descending
			select new MiyoushePendantItem(pendant)
			{
				Icon = _pendantIcons.GetValueOrDefault(pendant.Id)
			}).ToArray();
		_renderingPendants = true;
		try
		{
			_pendants.Clear();
			MiyoushePendantItem[] array2 = array;
			foreach (MiyoushePendantItem item in array2)
			{
				_pendants.Add(item);
			}
			PendantGrid.ItemsSource = _pendants;
			PendantGrid.Visibility = ((array.Length == 0) ? Visibility.Collapsed : Visibility.Visible);
			EmptyPendants.Visibility = ((array.Length != 0) ? Visibility.Collapsed : Visibility.Visible);
			string selectedId = _pendant?.Id ?? "";
			if (selectedId.Length == 0)
			{
				selectedId = array.FirstOrDefault((MiyoushePendantItem miyoushePendantItem) => miyoushePendantItem.IsUsed)?.Id ?? "";
			}
			PendantGrid.SelectedItem = array.FirstOrDefault((MiyoushePendantItem miyoushePendantItem) => miyoushePendantItem.Id == selectedId);
		}
		finally
		{
			_renderingPendants = false;
		}
		ShowPendant(PendantGrid.SelectedItem as MiyoushePendantItem);
		LoadPendantIconsAsync(array);
	}

	private async Task LoadPendantIconsAsync(IReadOnlyList<MiyoushePendantItem> items)
	{
		CancellationToken ct = _lifetime?.Token ?? CancellationToken.None;
		MiyoushePendantItem[] pending = items.Where((MiyoushePendantItem miyoushePendantItem) => miyoushePendantItem.Icon == null).ToArray();
		for (int round = 0; round < 3; round++)
		{
			if (pending.Length == 0)
			{
				break;
			}
			if (ct.IsCancellationRequested)
			{
				break;
			}
			if (round > 0)
			{
				try
				{
					await Task.Delay(TimeSpan.FromMilliseconds(400 * round), ct);
				}
				catch (OperationCanceledException)
				{
					return;
				}
			}
			await Task.WhenAll(pending.Select((MiyoushePendantItem item2) => LoadPendantIconAsync(item2, ct)));
			pending = pending.Where((MiyoushePendantItem miyoushePendantItem) => miyoushePendantItem.Icon == null).ToArray();
		}
		if (ct.IsCancellationRequested)
		{
			return;
		}
		MiyoushePendantItem[] array = pending;
		foreach (MiyoushePendantItem item in array)
		{
			if (!CommunityContent.TryWebUri(item.Pendant.Url, out Uri uri))
			{
				continue;
			}
			BitmapImage bitmapImage = new BitmapImage
			{
				DecodePixelType = DecodePixelType.Logical,
				DecodePixelWidth = 120,
				UriSource = uri
			};
			_pendantIcons[item.Id] = bitmapImage;
			foreach (MiyoushePendantItem item2 in _pendants.Where((MiyoushePendantItem current) => current.Id == item.Id))
			{
				item2.Icon = bitmapImage;
			}
		}
	}

	private async Task LoadPendantIconAsync(MiyoushePendantItem item, CancellationToken ct)
	{
		try
		{
			byte[] array = await MiyoushePendantImages.GetAsync(MiyoushePendantImages.Thumbnail(item.Pendant.Url, 240), ct);
			if (array == null || ct.IsCancellationRequested)
			{
				return;
			}
			BitmapImage bitmapImage = await DecodeAsync(array, 120);
			if (bitmapImage == null || ct.IsCancellationRequested)
			{
				return;
			}
			_pendantIcons[item.Id] = bitmapImage;
			foreach (MiyoushePendantItem item2 in _pendants.Where((MiyoushePendantItem current) => current.Id == item.Id))
			{
				item2.Icon = bitmapImage;
			}
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception)
		{
		}
	}

	private void OnPendantChanged(object sender, SelectionChangedEventArgs e)
	{
		if (!_renderingPendants)
		{
			ShowPendant(PendantGrid.SelectedItem as MiyoushePendantItem);
		}
	}

	private void ShowPendant(MiyoushePendantItem? pendant)
	{
		string text = _pendant?.Id ?? "";
		_pendant = pendant;
		if (pendant == null)
		{
			_previewVersion++;
			PendantPreview.Source = null;
			PendantDetailsScroll.Visibility = Visibility.Collapsed;
			PendantPlaceholder.Visibility = Visibility.Visible;
			UpdatePendantButtons();
			return;
		}
		PendantDetailsScroll.Visibility = Visibility.Visible;
		PendantPlaceholder.Visibility = Visibility.Collapsed;
		PendantName.Text = pendant.Name;
		PendantDescription.Text = pendant.Pendant.Description;
		PendantDescription.Visibility = ((pendant.Pendant.Description.Length <= 0) ? Visibility.Collapsed : Visibility.Visible);
		PendantAuthor.Text = pendant.Pendant.AuthorText;
		PendantAuthor.Visibility = ((pendant.Pendant.AuthorText.Length <= 0) ? Visibility.Collapsed : Visibility.Visible);
		PendantRemain.Text = pendant.Pendant.RemainText;
		PendantRemain.Visibility = ((pendant.Pendant.RemainText.Length <= 0) ? Visibility.Collapsed : Visibility.Visible);
		PendantState.Text = pendant.Pendant.StateText;
		PendantStateBadge.Visibility = ((pendant.Pendant.StateText.Length <= 0) ? Visibility.Collapsed : Visibility.Visible);
		if (text != pendant.Id)
		{
			PendantPreview.Source = null;
		}
		LoadPendantPreviewAsync(pendant);
		UpdatePendantButtons();
	}

	private async Task LoadPendantPreviewAsync(MiyoushePendantItem pendant)
	{
		int version = ++_previewVersion;
		CancellationToken ct = _lifetime?.Token ?? CancellationToken.None;
		for (int attempt = 0; attempt < 3; attempt++)
		{
			if (attempt > 0)
			{
				try
				{
					await Task.Delay(TimeSpan.FromMilliseconds(400 * attempt), ct);
				}
				catch (OperationCanceledException)
				{
					return;
				}
			}
			try
			{
				byte[] array = await MiyoushePendantImages.GetAsync(MiyoushePendantImages.Thumbnail(pendant.Pendant.Url, 720), ct);
				if (ct.IsCancellationRequested || version != _previewVersion)
				{
					return;
				}
				if (array != null)
				{
					BitmapImage bitmapImage = await DecodeAsync(array, 320);
					if (ct.IsCancellationRequested || version != _previewVersion)
					{
						return;
					}
					if (!(bitmapImage == null))
					{
						PendantPreview.Source = bitmapImage;
						return;
					}
				}
			}
			catch (OperationCanceledException)
			{
				return;
			}
			catch (Exception)
			{
			}
		}
		if (version == _previewVersion && !ct.IsCancellationRequested && CommunityContent.TryWebUri(pendant.Pendant.Url, out Uri uri))
		{
			PendantPreview.Source = new BitmapImage
			{
				DecodePixelType = DecodePixelType.Logical,
				DecodePixelWidth = 320,
				UriSource = uri
			};
		}
	}

	private static async Task<BitmapImage?> DecodeAsync(byte[] bytes, int width)
	{
		for (int attempt = 0; attempt < 2; attempt++)
		{
			try
			{
				using IRandomAccessStream stream = new MemoryStream(bytes).AsRandomAccessStream();
				BitmapImage bitmap = new BitmapImage
				{
					DecodePixelType = DecodePixelType.Logical,
					DecodePixelWidth = width
				};
				await bitmap.SetSourceAsync(stream);
				return bitmap;
			}
			catch (Exception ex) when (!(ex is OperationCanceledException))
			{
				_ = attempt;
				_ = 1;
			}
		}
		return null;
	}

	private void ShowAvatar(string url)
	{
		if (CommunityContent.TryWebUri(url, out Uri uri))
		{
			PendantAvatarBrush.ImageSource = new BitmapImage
			{
				DecodePixelType = DecodePixelType.Logical,
				DecodePixelWidth = 320,
				UriSource = uri
			};
			PendantAvatarFallback.Visibility = Visibility.Collapsed;
		}
		else
		{
			PendantAvatarBrush.ImageSource = null;
			PendantAvatarFallback.Visibility = Visibility.Visible;
		}
	}

	private void UpdatePendantButtons()
	{
		if (!(EquipPendantButton == null))
		{
			Button equipPendantButton = EquipPendantButton;
			MiyoushePendantItem pendant = _pendant;
			equipPendantButton.Visibility = ((pendant == null || !pendant.Available || pendant.IsUsed) ? Visibility.Collapsed : Visibility.Visible);
			EquipPendantButton.IsEnabled = !_pendantSaving;
			RemovePendantButton.Visibility = ((_pendantSaving || !_allPendants.Any((MiyoushePendant item) => item.IsUsed)) ? Visibility.Collapsed : Visibility.Visible);
			RemovePendantButton.IsEnabled = !_pendantSaving;
			PendantSaveProgress.Visibility = ((!_pendantSaving) ? Visibility.Collapsed : Visibility.Visible);
		}
	}

	private async void OnEquipPendant(object sender, RoutedEventArgs e)
	{
		MiyoushePendantItem pendant = _pendant;
		if (pendant != null && pendant.Available && !pendant.IsUsed)
		{
			await ApplyPendantAsync(pendant.Id);
		}
	}

	private async void OnRemovePendant(object sender, RoutedEventArgs e)
	{
		await ApplyPendantAsync("0");
	}

	private async Task ApplyPendantAsync(string id)
	{
		if (_pendantSaving || !_open || _lifetime == null)
		{
			return;
		}
		if (_accountId.Length == 0)
		{
			ShowError("MiyoushePendant_LoginRequired");
			return;
		}
		_pendantSave?.Cancel();
		using CancellationTokenSource save = CancellationTokenSource.CreateLinkedTokenSource(_lifetime.Token);
		_pendantSave = save;
		_pendantSaving = true;
		UpdatePendantButtons();
		try
		{
			using MiyousheClient client = new MiyousheClient((await _execution.GetCatalogSessionAsync(_accountId, save.Token)).Context);
			await client.SetPendantAsync(id, save.Token);
			if (save.IsCancellationRequested)
			{
				return;
			}
			_allPendants = _allPendants.Select((MiyoushePendant item) => item with
			{
				IsUsed = (item.Id == id)
			}).ToArray();
			RenderPendants();
			ShowStatus(((id == "0") ? "MiyoushePendant_Removed" : "MiyoushePendant_Updated").GetLocalized(), InfoBarSeverity.Success);
			_pendantsLoaded = false;
			await LoadPendantsAsync(renew: true);
		}
		catch (OperationCanceledException) when (save.IsCancellationRequested)
		{
		}
		catch (CommunityApiException ex2)
		{
			ShowStatus(ex2.Message, InfoBarSeverity.Warning);
		}
		catch (MiyousheShopException ex3)
		{
			ShowStatus(ex3.Message, InfoBarSeverity.Warning);
		}
		catch (Exception ex4)
		{
			ShowError("MiyoushePendant_UpdateError", ex4);
		}
		finally
		{
			if (_pendantSave == save)
			{
				_pendantSave = null;
			}
			_pendantSaving = false;
			if (_open)
			{
				UpdatePendantButtons();
				if (_pendant != null)
				{
					PendantGrid.SelectedItem = _pendants.FirstOrDefault((MiyoushePendantItem item) => item.Id == _pendant.Id);
				}
			}
		}
	}

	private bool TryClosePane()
	{
		if (_pane == ShopPaneKind.Catalog)
		{
			return false;
		}
		ShowPane(ShopPaneKind.Catalog);
		return true;
	}

	private void ResetPendants()
	{
		_pendantRequest?.Cancel();
		_pendantSave?.Cancel();
		_previewVersion++;
		_pendant = null;
		_pendantsLoaded = false;
		_allPendants = Array.Empty<MiyoushePendant>();
		_pendants.Clear();
		if (!(PendantGrid == null))
		{
			PendantGrid.ItemsSource = _pendants;
			PendantGrid.SelectedItem = null;
			ShowPendant(null);
		}
	}

	public MiyousheShopView()
	{
		InitializeComponent();
		GoodsList.ItemsSource = _goods;
		GoodsGrid.ItemsSource = _goods;
		_countdown = base.DispatcherQueue.CreateTimer();
		_countdown.Interval = TimeSpan.FromSeconds(1.0);
		_countdown.Tick += delegate
		{
			TickCountdown();
		};
	}

	internal async Task OpenAsync(string game)
	{
		if (!_open)
		{
			_open = true;
			_game = game;
			_lifetime = new CancellationTokenSource();
			_planStore.Changed += OnPlansChanged;
			_execution.Completed += OnExchangeCompleted;
			ShowPane(ShopPaneKind.Catalog);
			UpdateOpening();
			await Task.WhenAll(_layoutLoad ?? (_layoutLoad = RestoreLayoutAsync()), LoadPlansAsync(), RefreshAsync());
		}
	}

	internal void Stop()
	{
		_open = false;
		_planStore.Changed -= OnPlansChanged;
		_execution.Completed -= OnExchangeCompleted;
		_countdown.Stop();
		_lifetime?.Cancel();
		_lifetime?.Dispose();
		_lifetime = null;
		_dialog?.Hide();
		_listRequest?.Cancel();
		_detailRequest?.Cancel();
		_pendantRequest?.Cancel();
		_pendantSave?.Cancel();
		_catalogSession = null;
		_detail = null;
		_pendant = null;
		_pendantsLoaded = false;
		_allPendants = Array.Empty<MiyoushePendant>();
		_pendants.Clear();
		_detailCache.Clear();
	}

	internal Task RefreshAsync()
	{
		return _pane switch
		{
			ShopPaneKind.Plans => LoadPlansAsync(), 
			ShopPaneKind.Pendants => LoadPendantsAsync(renew: true), 
			_ => LoadPageAsync(reset: true, renewSession: true), 
		};
	}

	internal Task SetGameAsync(string game)
	{
		if (_game == game)
		{
			return Task.CompletedTask;
		}
		_game = game;
		ShowPane(ShopPaneKind.Catalog);
		return LoadPageAsync(reset: true);
	}

	internal void SetAccount(string id, string name)
	{
		_accountName = name;
		if (_accountId == id)
		{
			return;
		}
		_accountId = id;
		_catalogSession = null;
		_detailCache.Clear();
		_loadedGame = null;
		_detailRequest?.Cancel();
		_detail = null;
		ResetPendants();
		UpdateOpening();
		if (_open)
		{
			if (_pane != ShopPaneKind.Pendants)
			{
				LoadPageAsync(reset: true);
			}
			else
			{
				LoadPendantsAsync();
			}
		}
	}

	internal bool TryClosePlans()
	{
		return TryClosePane();
	}

	private async Task LoadPageAsync(bool reset, bool renewSession = false)
	{
		if (!_open || (!reset && _listRequest != null))
		{
			return;
		}
		string game = _game;
		string accountId = _accountId;
		if (_loadedGame != game)
		{
			_goods.Clear();
			EmptyGoods.Visibility = Visibility.Collapsed;
			MoreGoods.Visibility = Visibility.Collapsed;
		}
		_listRequest?.Cancel();
		using CancellationTokenSource request = new CancellationTokenSource();
		_listRequest = request;
		int page = (reset ? 1 : (_page + 1));
		ListProgress.Visibility = Visibility.Visible;
		MoreGoods.IsEnabled = false;
		ShopStatus.IsOpen = false;
		try
		{
			MiyousheShopSession session = _catalogSession;
			if (accountId.Length > 0 && (renewSession || session == null))
			{
				session = await _execution.GetCatalogSessionAsync(accountId, request.Token);
			}
			MiyousheShopPage miyousheShopPage = await _client.GetPageAsync((game == "all") ? "" : game, page, session, request.Token);
			if (request.IsCancellationRequested)
			{
				return;
			}
			_catalogSession = session;
			if (miyousheShopPage.Games.Count > 0)
			{
				this.GamesLoaded?.Invoke(miyousheShopPage.Games);
			}
			string selectedId = (ActiveGoodsView.SelectedItem as MiyousheShopGoods)?.Id;
			if (reset)
			{
				_detailCache.Clear();
				_goods.Clear();
			}
			HashSet<string> hashSet = _goods.Select((MiyousheShopGoods item) => item.Id).ToHashSet<string>(StringComparer.Ordinal);
			int num = _goods.TakeWhile((MiyousheShopGoods item) => !item.AccountLimitReached).Count();
			foreach (MiyousheShopGoods good in miyousheShopPage.Goods)
			{
				if (hashSet.Add(good.Id))
				{
					if (good.AccountLimitReached)
					{
						_goods.Add(good);
					}
					else
					{
						_goods.Insert(num++, good);
					}
				}
			}
			if (reset)
			{
				ActiveGoodsView.SelectedItem = _goods.FirstOrDefault((MiyousheShopGoods item) => item.Id == selectedId) ?? _goods.FirstOrDefault();
			}
			_page = page;
			_loadedGame = game;
			EmptyGoods.Visibility = ((_goods.Count != 0) ? Visibility.Collapsed : Visibility.Visible);
			MoreGoods.Visibility = (((long)page * 20L >= miyousheShopPage.Total || miyousheShopPage.Goods.Count <= 0) ? Visibility.Collapsed : Visibility.Visible);
		}
		catch (MiyousheShopException ex)
		{
			if (!request.IsCancellationRequested)
			{
				_catalogSession = null;
				_detailCache.Clear();
				_detailRequest?.Cancel();
				_detail = null;
				UpdateOpening();
				ShowStatus(ex.Message, InfoBarSeverity.Warning);
			}
		}
		catch (Exception ex2) when (((Func<bool>)delegate
		{
			// Could not convert BlockContainer to single expression
			bool flag = request.IsCancellationRequested;
			if (!flag)
			{
				flag = ((ex2 is HttpRequestException || ex2 is JsonException || ex2 is InvalidDataException || ex2 is TaskCanceledException || ex2 is IOException || ex2 is InvalidOperationException) ? true : false);
			}
			return flag;
		}).Invoke())
		{
			if (!request.IsCancellationRequested)
			{
				ShowError("MiyousheShop_LoadError", ex2);
			}
		}
		finally
		{
			if (_listRequest == request)
			{
				_listRequest = null;
				ListProgress.Visibility = Visibility.Collapsed;
				MoreGoods.IsEnabled = true;
			}
		}
	}

	private async void OnGoodsChanged(object sender, SelectionChangedEventArgs e)
	{
		if (!_updatingSelection && (ListViewBase)sender == ActiveGoodsView)
		{
			await LoadSelectedGoodsAsync(resetScroll: true);
		}
	}

	private async Task LoadSelectedGoodsAsync(bool resetScroll, bool reportError = true)
	{
		_detailRequest?.Cancel();
		_detailRequest = null;
		DetailProgress.Visibility = Visibility.Collapsed;
		_detail = null;
		if (!_open || !(ActiveGoodsView.SelectedItem is MiyousheShopGoods miyousheShopGoods))
		{
			DetailsScroll.Visibility = Visibility.Collapsed;
			DetailsPlaceholder.Visibility = Visibility.Visible;
			UpdateOpening();
			return;
		}
		MiyousheShopSession catalogSession = _catalogSession;
		if (_detailCache.TryGetValue(miyousheShopGoods.Id, out DetailSnapshot value) && Environment.TickCount64 - value.LoadedAt < 20000)
		{
			_detail = value.Goods;
			ShowGoods(value.Goods, value.Notes);
			UpdateOpening();
			if (resetScroll)
			{
				DetailsScroll.ChangeView(null, 0.0, null, disableAnimation: true);
			}
			return;
		}
		ShowGoods(miyousheShopGoods, resetScroll ? "" : GoodsDetails.Text);
		UpdateOpening();
		if (resetScroll)
		{
			DetailsScroll.ChangeView(null, 0.0, null, disableAnimation: true);
		}
		if (_accountId.Length > 0 && catalogSession == null)
		{
			return;
		}
		using CancellationTokenSource request = new CancellationTokenSource();
		_detailRequest = request;
		DetailProgress.Visibility = Visibility.Visible;
		try
		{
			MiyousheShopGoods miyousheShopGoods2 = await _client.GetGoodsAsync(miyousheShopGoods.Id, catalogSession, request.Token);
			if (!request.IsCancellationRequested)
			{
				string notes = ReadGoodsNotes(miyousheShopGoods2);
				_detailCache[miyousheShopGoods2.Id] = new DetailSnapshot(miyousheShopGoods2, notes, Environment.TickCount64);
				_detail = miyousheShopGoods2;
				UpdateCatalogGoods(miyousheShopGoods2);
				ShowGoods(miyousheShopGoods2, notes);
				UpdateOpening();
			}
		}
		catch (MiyousheShopException ex)
		{
			if (reportError && !request.IsCancellationRequested)
			{
				ShowStatus(ex.Message, InfoBarSeverity.Warning);
			}
		}
		catch (Exception ex2) when (((Func<bool>)delegate
		{
			// Could not convert BlockContainer to single expression
			bool flag = request.IsCancellationRequested;
			if (!flag)
			{
				flag = ((ex2 is HttpRequestException || ex2 is JsonException || ex2 is InvalidDataException || ex2 is TaskCanceledException) ? true : false);
			}
			return flag;
		}).Invoke())
		{
			if (reportError && !request.IsCancellationRequested)
			{
				ShowError("MiyousheShop_DetailError", ex2);
			}
		}
		finally
		{
			if (_detailRequest == request)
			{
				_detailRequest = null;
				DetailProgress.Visibility = Visibility.Collapsed;
			}
		}
	}

	private void UpdateCatalogGoods(MiyousheShopGoods detail)
	{
		MiyousheShopGoods miyousheShopGoods = _goods.FirstOrDefault((MiyousheShopGoods item) => item.Id == detail.Id);
		if (miyousheShopGoods == null)
		{
			return;
		}
		MiyousheShopGoods miyousheShopGoods2 = miyousheShopGoods with
		{
			AccountLimitReached = detail.AccountLimitReached,
			Status = detail.Status,
			Stock = detail.Stock,
			Unlimited = detail.Unlimited,
			SaleStart = detail.SaleStart,
			Restock = detail.Restock
		};
		if (miyousheShopGoods == miyousheShopGoods2)
		{
			return;
		}
		int num = _goods.IndexOf(miyousheShopGoods);
		int num2 = _goods.TakeWhile((MiyousheShopGoods item) => !item.AccountLimitReached).Count();
		MiyousheShopGoods miyousheShopGoods3 = ActiveGoodsView.SelectedItem as MiyousheShopGoods;
		_updatingSelection = true;
		try
		{
			_goods[num] = miyousheShopGoods2;
			if (miyousheShopGoods2.AccountLimitReached != miyousheShopGoods.AccountLimitReached)
			{
				_goods.Move(num, miyousheShopGoods2.AccountLimitReached ? (_goods.Count - 1) : num2);
			}
			ActiveGoodsView.SelectedItem = ((miyousheShopGoods3?.Id == detail.Id) ? miyousheShopGoods2 : miyousheShopGoods3);
		}
		finally
		{
			_updatingSelection = false;
		}
	}

	private void OnExchangeCompleted(MiyousheShopPlan plan)
	{
		if (plan.Status == MiyousheShopPlanStatus.Succeeded)
		{
			base.DispatcherQueue.TryEnqueue(async delegate
			{
				await RefreshRedeemedGoodsAsync(plan);
			});
		}
	}

	private async Task RefreshRedeemedGoodsAsync(MiyousheShopPlan plan)
	{
		if (!_open || plan.AccountId != _accountId)
		{
			return;
		}
		MiyousheShopSession session = _catalogSession;
		if ((object)session == null || !_goods.Any((MiyousheShopGoods item) => item.Id == plan.GoodsId) || _lifetime == null)
		{
			return;
		}
		_detailCache.Remove(plan.GoodsId);
		if (!(ActiveGoodsView.SelectedItem is MiyousheShopGoods miyousheShopGoods) || !(miyousheShopGoods.Id == plan.GoodsId))
		{
			try
			{
				MiyousheShopGoods detail = await _client.GetGoodsAsync(plan.GoodsId, session, _lifetime.Token);
				if (_open && session == _catalogSession)
				{
					UpdateCatalogGoods(detail);
				}
				return;
			}
			catch (Exception ex) when (((ex is HttpRequestException || ex is JsonException || ex is InvalidDataException || ex is OperationCanceledException || ex is MiyousheShopException) ? 1 : 0) != 0)
			{
				return;
			}
		}
		await LoadSelectedGoodsAsync(resetScroll: false, reportError: false);
	}

	private void ShowGoods(MiyousheShopGoods goods, string notes)
	{
		DetailsScroll.Visibility = Visibility.Visible;
		DetailsPlaceholder.Visibility = Visibility.Collapsed;
		GoodsName.Text = goods.Name;
		if (!(GoodsImage.DataContext is MiyousheShopGoods miyousheShopGoods) || miyousheShopGoods.Icon != goods.Icon)
		{
			GoodsImage.DataContext = goods;
		}
		GoodsPrice.Text = goods.Price.ToString("N0");
		GoodsStock.Text = goods.StockText;
		GoodsDetails.Text = notes;
		GoodsNotes.Visibility = ((notes.Length <= 0) ? Visibility.Collapsed : Visibility.Visible);
	}

	private static string ReadGoodsNotes(MiyousheShopGoods goods)
	{
		if (string.IsNullOrEmpty(goods.Details))
		{
			return HtmlEntity.DeEntitize(goods.Description).Trim();
		}
		HtmlDocument htmlDocument = new HtmlDocument();
		htmlDocument.LoadHtml(goods.Details);
		IEnumerable<string> second = htmlDocument.DocumentNode.SelectNodes("//p|//li")?.Select((HtmlNode node) => node.InnerText) ?? new global::_003C_003Ez__ReadOnlySingleElementList<string>(htmlDocument.DocumentNode.InnerText);
		return string.Join("\n\n", (from p in new string[1] { goods.Description }.Concat(second)
			select HtmlEntity.DeEntitize(p).Trim() into p
			where p.Length > 0
			select p).Distinct());
	}

	private void UpdateOpening()
	{
		bool flag = false;
		bool flag2 = false;
		DateTimeOffset? dateTimeOffset = null;
		string text = "";
		string text2 = "";
		string text3 = "";
		_nextUiDeadline = null;
		MiyousheShopGoods miyousheShopGoods = _detail ?? (ActiveGoodsView.SelectedItem as MiyousheShopGoods);
		if ((object)miyousheShopGoods != null)
		{
			DateTimeOffset? nextOpening = miyousheShopGoods.NextOpening;
			if (nextOpening.HasValue)
			{
				DateTimeOffset opening = nextOpening.GetValueOrDefault();
				MiyousheShopGoods detail = miyousheShopGoods;
				dateTimeOffset = opening;
				TimeSpan timeSpan = opening - DateTimeOffset.UtcNow;
				bool num = detail.Status == "online";
				text = (num ? "MiyousheShop_NextBatchTime" : "MiyousheShop_StartTime").GetLocalized();
				if (num && detail.RestockQuantity > 0)
				{
					text3 = string.Format("MiyousheShop_NextBatchQuantity".GetLocalized(), detail.RestockQuantity);
				}
				if (timeSpan > TimeSpan.Zero)
				{
					_nextUiDeadline = opening;
					text2 = FormatCountdown(timeSpan);
				}
				flag = _plans.Any(delegate(MiyousheShopPlan item)
				{
					bool flag3 = item.AccountId == _accountId && item.GoodsId == detail.Id && item.OpensAt == opening;
					if (flag3)
					{
						MiyousheShopPlanStatus status = item.Status;
						bool flag4 = (uint)status <= 1u;
						flag3 = flag4;
					}
					return flag3;
				});
				int num2;
				if (_detail != null && detail.SupportsExchange && timeSpan > TimeSpan.Zero)
				{
					nextOpening = detail.End;
					if (nextOpening.HasValue)
					{
						DateTimeOffset valueOrDefault = nextOpening.GetValueOrDefault();
						num2 = ((opening < valueOrDefault) ? 1 : 0);
					}
					else
					{
						num2 = 1;
					}
				}
				else
				{
					num2 = 0;
				}
				flag2 = (byte)num2 != 0;
				goto IL_01eb;
			}
		}
		if ((object)miyousheShopGoods != null && miyousheShopGoods.IsAvailable)
		{
			DateTimeOffset? nextOpening = miyousheShopGoods.End;
			if (nextOpening.HasValue)
			{
				DateTimeOffset valueOrDefault2 = nextOpening.GetValueOrDefault();
				dateTimeOffset = valueOrDefault2;
				_nextUiDeadline = valueOrDefault2;
				text = "MiyousheShop_EndTime".GetLocalized();
			}
		}
		goto IL_01eb;
		IL_01eb:
		GoodsTiming.Visibility = ((!dateTimeOffset.HasValue) ? Visibility.Collapsed : Visibility.Visible);
		GoodsOpeningLabel.Text = text;
		GoodsOpening.Text = dateTimeOffset?.ToOffset(TimeSpan.FromHours(8.0)).ToString("yyyy-MM-dd HH:mm:ss") ?? "";
		GoodsRestockQuantity.Text = text3;
		GoodsRestockQuantity.Visibility = ((text3.Length <= 0) ? Visibility.Collapsed : Visibility.Visible);
		GoodsCountdown.Text = text2;
		GoodsCountdown.Visibility = ((text2.Length <= 0) ? Visibility.Collapsed : Visibility.Visible);
		ScheduleButton.Visibility = ((!flag2) ? Visibility.Collapsed : Visibility.Visible);
		ScheduleButton.IsEnabled = flag2 && !flag && !_saving;
		ScheduleButton.Content = (flag ? "MiyousheShop_Scheduled" : "MiyousheShop_Schedule").GetLocalized();
		Button exchangeButton = ExchangeButton;
		MiyousheShopGoods detail2 = _detail;
		exchangeButton.Visibility = (((object)detail2 == null || !detail2.SupportsExchange || !detail2.IsAvailable) ? Visibility.Collapsed : Visibility.Visible);
		ExchangeButton.IsEnabled = !_saving;
		UpdateCountdownTimer();
	}

	private void UpdateCountdownTimer()
	{
		bool flag = _open && _nextUiDeadline.HasValue && CatalogPane.Visibility == Visibility.Visible;
		if (flag && !_countdown.IsRunning)
		{
			_countdown.Start();
		}
		else if (!flag && _countdown.IsRunning)
		{
			_countdown.Stop();
		}
	}

	private void TickCountdown()
	{
		DateTimeOffset? nextUiDeadline = _nextUiDeadline;
		if (nextUiDeadline.HasValue)
		{
			DateTimeOffset valueOrDefault = nextUiDeadline.GetValueOrDefault();
			TimeSpan timeSpan = valueOrDefault - DateTimeOffset.UtcNow;
			if (timeSpan <= TimeSpan.Zero)
			{
				UpdateOpening();
			}
			else if (GoodsCountdown.Visibility == Visibility.Visible)
			{
				GoodsCountdown.Text = FormatCountdown(timeSpan);
			}
		}
	}

	private static string FormatCountdown(TimeSpan remaining)
	{
		TimeSpan timeSpan = TimeSpan.FromSeconds(Math.Ceiling(remaining.TotalSeconds));
		return string.Format("MiyousheShop_Countdown".GetLocalized(), timeSpan.Days, timeSpan.Hours, timeSpan.Minutes, timeSpan.Seconds);
	}

	private async void OnSchedule(object sender, RoutedEventArgs e)
	{
		await ConfirmExchangeAsync(scheduled: true);
	}

	private async void OnExchangeNow(object sender, RoutedEventArgs e)
	{
		await ConfirmExchangeAsync(scheduled: false);
	}

	private async Task ConfirmExchangeAsync(bool scheduled)
	{
		MiyousheShopGoods detail = _detail;
		if ((object)detail == null || !detail.SupportsExchange || _saving || _lifetime == null)
		{
			return;
		}
		if (_accountId.Length == 0)
		{
			ShowError("MiyousheShop_LoginRequired");
			return;
		}
		DateTimeOffset? dateTimeOffset = (scheduled ? detail.NextOpening : new DateTimeOffset?(DateTimeOffset.UtcNow));
		if (!dateTimeOffset.HasValue)
		{
			return;
		}
		DateTimeOffset opening = dateTimeOffset.GetValueOrDefault();
		if (scheduled ? (opening <= DateTimeOffset.UtcNow) : (!detail.IsAvailable))
		{
			return;
		}
		string id = _accountId;
		string name = _accountName;
		CancellationToken ct = _lifetime.Token;
		_saving = true;
		UpdateOpening();
		try
		{
			IReadOnlyList<MiyousheShopTarget> readOnlyList = await _execution.GetTargetsAsync(id, detail, ct);
			if (ct.IsCancellationRequested || _accountId != id)
			{
				return;
			}
			if (readOnlyList.Count == 0)
			{
				ShowError("MiyousheShop_NoTarget");
				return;
			}
			ComboBox selector = new ComboBox
			{
				Header = "MiyousheShop_Target".GetLocalized(),
				ItemsSource = readOnlyList,
				SelectedIndex = ((readOnlyList.Count != 1) ? (-1) : 0),
				HorizontalAlignment = HorizontalAlignment.Stretch
			};
			StackPanel stackPanel = new StackPanel
			{
				Spacing = 10.0
			};
			stackPanel.Children.Add(new TextBlock
			{
				Text = string.Format("MiyousheShop_ConfirmItem".GetLocalized(), detail.Name, detail.PriceText, name),
				TextWrapping = TextWrapping.Wrap
			});
			stackPanel.Children.Add(new TextBlock
			{
				Text = (scheduled ? string.Format("MiyousheShop_ConfirmScheduled".GetLocalized(), opening.ToOffset(TimeSpan.FromHours(8.0))) : "MiyousheShop_ConfirmImmediate".GetLocalized()),
				TextWrapping = TextWrapping.Wrap
			});
			stackPanel.Children.Add(selector);
			ContentDialog dialog = new ContentDialog
			{
				XamlRoot = base.XamlRoot,
				Content = stackPanel,
				Title = (scheduled ? "MiyousheShop_Schedule" : "MiyousheShop_ExchangeNow").GetLocalized(),
				PrimaryButtonText = "MiyousheShop_Confirm".GetLocalized(),
				CloseButtonText = "MiyousheShop_Cancel".GetLocalized(),
				IsPrimaryButtonEnabled = (selector.SelectedIndex >= 0)
			};
			selector.SelectionChanged += delegate
			{
				dialog.IsPrimaryButtonEnabled = selector.SelectedIndex >= 0;
			};
			if (!(await ShowConfirmationAsync(dialog)) || ct.IsCancellationRequested || _accountId != id || !(selector.SelectedItem is MiyousheShopTarget target))
			{
				return;
			}
			MiyousheShopPlan plan = new MiyousheShopPlan(Guid.NewGuid(), detail.Id, detail.Name, opening, id, name, detail.Type, detail.Game, detail.GameBiz, target, scheduled, MiyousheShopPlanStatus.Pending);
			if (scheduled)
			{
				if (await _execution.ScheduleAsync(plan))
				{
					ShowStatus("MiyousheShop_Scheduled".GetLocalized(), InfoBarSeverity.Success);
				}
				else
				{
					ShowError("MiyousheShop_Conflict");
				}
				return;
			}
			MiyousheShopResult miyousheShopResult = await _execution.ExchangeNowAsync(plan);
			string localized = ("MiyousheShop_Plan" + miyousheShopResult.Status).GetLocalized();
			if (!ct.IsCancellationRequested && _accountId == id)
			{
				ShowStatus(string.IsNullOrEmpty(miyousheShopResult.Message) ? localized : (localized + " · " + miyousheShopResult.Message), (miyousheShopResult.Status == MiyousheShopPlanStatus.Succeeded) ? InfoBarSeverity.Success : InfoBarSeverity.Warning);
			}
			if (miyousheShopResult.Status == MiyousheShopPlanStatus.Succeeded)
			{
				await RefreshRedeemedGoodsAsync(plan);
			}
		}
		catch (OperationCanceledException) when (ct.IsCancellationRequested)
		{
		}
		catch (MiyousheShopException ex2)
		{
			ShowStatus(ex2.Message, InfoBarSeverity.Warning);
		}
		catch (Exception ex3)
		{
			ShowError("MiyousheShop_PrepareError", ex3);
		}
		finally
		{
			_saving = false;
			if (_open)
			{
				UpdateOpening();
			}
		}
	}

	private async Task<bool> ShowConfirmationAsync(ContentDialog dialog)
	{
		if (_dialog != null || !_open)
		{
			return false;
		}
		_dialog = dialog;
		try
		{
			return await dialog.ShowAsync() == ContentDialogResult.Primary;
		}
		finally
		{
			_dialog = null;
		}
	}

	private async void OnRemovePlan(object sender, RoutedEventArgs e)
	{
		if (!(sender is Button { Tag: MiyousheShopPlan tag }))
		{
			return;
		}
		try
		{
			await _planStore.RemoveAsync(tag.Id);
		}
		catch (Exception ex) when (((ex is IOException || ex is JsonException || ex is InvalidDataException) ? 1 : 0) != 0)
		{
			ShowError("MiyousheShop_PlanError", ex);
		}
	}

	private async void OnResolvePlan(object sender, RoutedEventArgs e)
	{
		if (!(sender is Button { Tag: var tag }) || !(tag is MiyousheShopPlan { CanResolve: not false } plan))
		{
			return;
		}
		try
		{
			ContentDialog dialog = new ContentDialog
			{
				XamlRoot = base.XamlRoot,
				Title = "MiyousheShop_Resolve".GetLocalized(),
				Content = "MiyousheShop_ResolveHint".GetLocalized(),
				PrimaryButtonText = "MiyousheShop_Confirm".GetLocalized(),
				CloseButtonText = "MiyousheShop_Cancel".GetLocalized()
			};
			if (await ShowConfirmationAsync(dialog))
			{
				await _planStore.TransitionAsync(plan.Id, MiyousheShopPlanStatus.Unknown, MiyousheShopPlanStatus.Reviewed);
			}
		}
		catch (Exception ex)
		{
			ShowError("MiyousheShop_PlanError", ex);
		}
	}

	private void OnPlansChanged()
	{
		base.DispatcherQueue.TryEnqueue(async delegate
		{
			await LoadPlansAsync();
		});
	}

	private async Task LoadPlansAsync()
	{
		try
		{
			IReadOnlyList<MiyousheShopPlan> plans = await _planStore.GetAsync();
			if (_open)
			{
				_plans = plans;
				if (PlansPane.Visibility == Visibility.Visible)
				{
					RenderPlans();
				}
				UpdateOpening();
			}
		}
		catch (Exception ex) when (((ex is IOException || ex is JsonException || ex is InvalidDataException) ? 1 : 0) != 0)
		{
			ShowError("MiyousheShop_PlanError", ex);
		}
	}

	private void RenderPlans()
	{
		MiyousheShopPlan[] array = (from item in _plans
			where item.Scheduled || item.CanResolve || item.Status == MiyousheShopPlanStatus.Submitting
			orderby item.Status, item.OpensAt
			select item).ToArray();
		PlansList.ItemsSource = array;
		EmptyPlans.Visibility = ((array.Length != 0) ? Visibility.Collapsed : Visibility.Visible);
	}

	private void OnTogglePlans(object sender, RoutedEventArgs e)
	{
		ShowPane((_pane != ShopPaneKind.Plans) ? ShopPaneKind.Plans : ShopPaneKind.Catalog);
	}

	private void ShowPane(ShopPaneKind pane)
	{
		_pane = pane;
		PlansPane.Visibility = ((pane != ShopPaneKind.Plans) ? Visibility.Collapsed : Visibility.Visible);
		PendantsPane.Visibility = ((pane != ShopPaneKind.Pendants) ? Visibility.Collapsed : Visibility.Visible);
		CatalogPane.Visibility = ((pane != ShopPaneKind.Catalog) ? Visibility.Collapsed : Visibility.Visible);
		ViewModeControls.Visibility = ((pane != ShopPaneKind.Catalog) ? Visibility.Collapsed : Visibility.Visible);
		PlansButton.Content = ((pane == ShopPaneKind.Plans) ? "MiyousheShop_BackToGoods" : "MiyousheShop_Plans").GetLocalized();
		PendantsButton.Content = ((pane == ShopPaneKind.Pendants) ? "MiyousheShop_BackToGoods" : "MiyoushePendant_Open").GetLocalized();
		PendantsButton.IsEnabled = _accountId.Length > 0;
		if (pane == ShopPaneKind.Plans)
		{
			RenderPlans();
		}
		UpdateCountdownTimer();
		UpdatePendantButtons();
	}

	private async void OnRefresh(object sender, RoutedEventArgs e)
	{
		await RefreshAsync();
	}

	private async void OnLoadMore(object sender, RoutedEventArgs e)
	{
		await LoadPageAsync(reset: false);
	}

	private async void OnOpenSelectedGoods(object sender, RoutedEventArgs e)
	{
		if (ActiveGoodsView.SelectedItem is MiyousheShopGoods miyousheShopGoods)
		{
			await OpenOfficialAsync(MiyousheShopClient.OfficialUri(miyousheShopGoods.Id));
		}
	}

	private async void OnOpenPlanGoods(object sender, RoutedEventArgs e)
	{
		if (sender is Button { Tag: MiyousheShopPlan tag })
		{
			await OpenOfficialAsync((tag.CanResolve || tag.Status == MiyousheShopPlanStatus.Succeeded) ? MiyousheShopClient.OfficialHistoryUri : MiyousheShopClient.OfficialUri(tag.GoodsId));
		}
	}

	private async Task OpenOfficialAsync(Uri uri)
	{
		try
		{
			if (await Launcher.LaunchUriAsync(uri))
			{
				return;
			}
		}
		catch (Exception ex)
		{
			ShowError("MiyousheShop_OpenError", ex);
			return;
		}
		ShowError("MiyousheShop_OpenError");
	}

	private void ShowError(string key, Exception? ex = null)
	{
		ShowStatus(key.GetLocalized(), InfoBarSeverity.Error);
	}

	private void ShowStatus(string message, InfoBarSeverity severity)
	{
		if (_open)
		{
			ShopStatus.Severity = severity;
			ShopStatus.Message = message;
			ShopStatus.IsOpen = true;
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Controls/MiyousheShopView.xaml");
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
			ShopStatus = target.As<InfoBar>();
			break;
		case 3:
			CatalogPane = target.As<Grid>();
			CatalogPane.SizeChanged += OnCatalogSizeChanged;
			break;
		case 4:
			PlansPane = target.As<Grid>();
			break;
		case 5:
			PendantsPane = target.As<Grid>();
			break;
		case 6:
			PendantPlaceholder = target.As<TextBlock>();
			break;
		case 7:
			PendantDetailsScroll = target.As<ScrollViewer>();
			break;
		case 8:
			PendantName = target.As<TextBlock>();
			break;
		case 9:
			PendantStateBadge = target.As<Border>();
			break;
		case 10:
			PendantDescription = target.As<TextBlock>();
			break;
		case 11:
			PendantAuthor = target.As<TextBlock>();
			break;
		case 12:
			PendantRemain = target.As<TextBlock>();
			break;
		case 13:
			EquipPendantButton = target.As<Button>();
			EquipPendantButton.Click += OnEquipPendant;
			break;
		case 14:
			RemovePendantButton = target.As<Button>();
			RemovePendantButton.Click += OnRemovePendant;
			break;
		case 15:
			PendantSaveProgress = target.As<ProgressBar>();
			break;
		case 16:
			PendantState = target.As<TextBlock>();
			break;
		case 17:
			PendantAvatarFallback = target.As<FontIcon>();
			break;
		case 18:
			PendantPreview = target.As<Image>();
			break;
		case 19:
			PendantAvatarBrush = target.As<ImageBrush>();
			break;
		case 20:
			PendantProgress = target.As<ProgressBar>();
			break;
		case 21:
			PendantGrid = target.As<GridView>();
			PendantGrid.SelectionChanged += OnPendantChanged;
			break;
		case 22:
			EmptyPendants = target.As<TextBlock>();
			break;
		case 24:
			OwnedOnlyCheck = target.As<CheckBox>();
			OwnedOnlyCheck.Click += OnOwnedOnlyChanged;
			break;
		case 25:
			EmptyPlans = target.As<TextBlock>();
			break;
		case 26:
			PlansList = target.As<ListView>();
			break;
		case 28:
			target.As<Button>().Click += OnOpenPlanGoods;
			break;
		case 29:
			target.As<Button>().Click += OnResolvePlan;
			break;
		case 30:
			target.As<Button>().Click += OnRemovePlan;
			break;
		case 31:
			DetailsColumn = target.As<ColumnDefinition>();
			break;
		case 32:
			DetailDivider = target.As<Thumb>();
			DetailDivider.DragDelta += OnDetailsDragDelta;
			DetailDivider.DragCompleted += OnDetailsDragCompleted;
			DetailDivider.KeyDown += OnDetailsSplitterKeyDown;
			DetailDivider.PointerEntered += OnDetailsSplitterEntered;
			DetailDivider.PointerExited += OnDetailsSplitterExited;
			break;
		case 33:
			DetailsPlaceholder = target.As<TextBlock>();
			break;
		case 34:
			DetailsScroll = target.As<ScrollViewer>();
			break;
		case 35:
			GoodsName = target.As<TextBlock>();
			break;
		case 36:
			GoodsTiming = target.As<Border>();
			break;
		case 37:
			ScheduleButton = target.As<Button>();
			ScheduleButton.Click += OnSchedule;
			break;
		case 38:
			ExchangeButton = target.As<Button>();
			ExchangeButton.Click += OnExchangeNow;
			break;
		case 39:
			DetailProgress = target.As<ProgressBar>();
			break;
		case 40:
			GoodsNotes = target.As<StackPanel>();
			break;
		case 41:
			target.As<HyperlinkButton>().Click += OnOpenSelectedGoods;
			break;
		case 42:
			GoodsDetails = target.As<TextBlock>();
			break;
		case 43:
			GoodsOpeningLabel = target.As<TextBlock>();
			break;
		case 44:
			GoodsOpening = target.As<TextBlock>();
			break;
		case 45:
			GoodsRestockQuantity = target.As<TextBlock>();
			break;
		case 46:
			GoodsCountdown = target.As<TextBlock>();
			break;
		case 47:
			GoodsPrice = target.As<TextBlock>();
			break;
		case 48:
			GoodsStock = target.As<TextBlock>();
			break;
		case 49:
			GoodsImage = target.As<Image>();
			break;
		case 58:
			ListProgress = target.As<ProgressBar>();
			break;
		case 59:
			GoodsList = target.As<ListView>();
			GoodsList.SelectionChanged += OnGoodsChanged;
			break;
		case 60:
			GoodsGrid = target.As<GridView>();
			GoodsGrid.SelectionChanged += OnGoodsChanged;
			GoodsGrid.SizeChanged += OnGoodsGridSizeChanged;
			break;
		case 61:
			EmptyGoods = target.As<TextBlock>();
			break;
		case 62:
			MoreGoods = target.As<Button>();
			MoreGoods.Click += OnLoadMore;
			break;
		case 65:
			ViewModeControls = target.As<Border>();
			break;
		case 66:
			target.As<Button>().Click += OnRefresh;
			break;
		case 67:
			PendantsButton = target.As<Button>();
			PendantsButton.Click += OnTogglePendants;
			break;
		case 68:
			PlansButton = target.As<Button>();
			PlansButton.Click += OnTogglePlans;
			break;
		case 69:
			ListViewButton = target.As<ToggleButton>();
			ListViewButton.Click += OnViewModeClick;
			break;
		case 70:
			GridViewButton = target.As<ToggleButton>();
			GridViewButton.Click += OnViewModeClick;
			break;
		}
		_contentLoaded = true;
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public IComponentConnector GetBindingConnector(int connectionId, object target)
	{
		return null;
	}
}
