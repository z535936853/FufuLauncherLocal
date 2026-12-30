using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Helpers;
using FufuLauncher.Models.MiHoYo.Identity;
using FufuLauncher.Models.Miyoushe;
using WinRT;
using WinRT.FufuLauncherVtableClasses;

namespace FufuLauncher.Services.Miyoushe;

[WinRTRuntimeClassName("Windows.Foundation.IClosable")]
[WinRTExposedType(typeof(FufuLauncher_Services_Miyoushe_MiyousheClientWinRTTypeDetails))]
internal sealed class MiyousheShopClient : IDisposable
{
	internal const int PageSize = 20;

	private const string Api = "https://bbs-api.miyoushe.com/common/homushop/v1/web/goods/";

	private const string OfficialPage = "https://webstatic.mihoyo.com/app/community-shop/index.html#/myb/";

	private readonly HttpClient _http;

	private const string Origin = "https://webstatic.mihoyo.com";

	internal static Uri OfficialHistoryUri { get; } = new Uri("https://webstatic.mihoyo.com/app/community-shop/index.html#/myb/miyobHistory/exchange");

	public MiyousheShopClient()
		: this(new HttpClientHandler
		{
			UseCookies = false,
			AllowAutoRedirect = false
		})
	{
	}

	internal MiyousheShopClient(HttpMessageHandler handler)
	{
		_http = new HttpClient(handler)
		{
			Timeout = TimeSpan.FromSeconds(10.0)
		};
	}

	internal static Uri OfficialUri(string? goodsId = null)
	{
		return new Uri("https://webstatic.mihoyo.com/app/community-shop/index.html#/myb/" + (string.IsNullOrEmpty(goodsId) ? "redeem" : ("goodsDetail/" + Uri.EscapeDataString(goodsId))));
	}

	internal async Task<MiyousheShopPage> GetPageAsync(string game, int page, MiyousheShopSession? session, CancellationToken ct)
	{
		JsonElement element = await GetAsync($"{"list"}?page={page}&page_size={20}&game={Uri.EscapeDataString(game)}", session, ct).ConfigureAwait(continueOnCapturedContext: false);
		if (element.Get("list").ValueKind != JsonValueKind.Array)
		{
			throw new InvalidDataException("Invalid shop list.");
		}
		return new MiyousheShopPage((from item in element.Get("list").Items()
			select MiyousheShopGoods.Parse(item, session != null) into item
			where item.Id.Length > 0 && item.Name.Length > 0
			select item).ToArray(), (from element2 in element.Get("games").Items()
			select new MiyousheShopGame(element2.Text("key"), element2.Text("name")) into miyousheShopGame
			where miyousheShopGame.Key.Length > 0 && miyousheShopGame.Name.Length > 0
			select miyousheShopGame).ToArray(), element.Number("total"));
	}

	internal async Task<MiyousheShopGoods> GetGoodsAsync(string id, MiyousheShopSession? session, CancellationToken ct)
	{
		MiyousheShopGoods miyousheShopGoods = MiyousheShopGoods.Parse(await GetAsync("detail?goods_id=" + Uri.EscapeDataString(id), session, ct).ConfigureAwait(continueOnCapturedContext: false), session != null);
		if (!(miyousheShopGoods.Id == id) || miyousheShopGoods.Name.Length <= 0)
		{
			throw new InvalidDataException("Invalid shop goods.");
		}
		return miyousheShopGoods;
	}

	private async Task<JsonElement> GetAsync(string path, MiyousheShopSession? session, CancellationToken ct)
	{
		string text = "https://bbs-api.miyoushe.com/common/homushop/v1/web/goods/" + path + "&app_id=1&point_sn=myb";
		if (session != null)
		{
			return await ReadAccountDataAsync(text, session.Context, session.Uid, ct).ConfigureAwait(continueOnCapturedContext: false);
		}
		using HttpResponseMessage response = await _http.GetAsync(text, ct).ConfigureAwait(continueOnCapturedContext: false);
		response.EnsureSuccessStatusCode();
		using JsonDocument jsonDocument = JsonDocument.Parse(await response.Content.ReadAsStringAsync(ct).ConfigureAwait(continueOnCapturedContext: false));
		JsonElement rootElement = jsonDocument.RootElement;
		if (rootElement.Text("retcode") != "0" || rootElement.Get("data").ValueKind != JsonValueKind.Object)
		{
			throw new InvalidDataException("Shop API retcode: " + rootElement.Text("retcode"));
		}
		return rootElement.Get("data").Clone();
	}

	public void Dispose()
	{
		_http.Dispose();
	}

	internal async Task<MiyousheShopGoods> GetAccountGoodsAsync(string id, AccountContext account, string uid, CancellationToken ct)
	{
		MiyousheShopGoods obj = await GetGoodsAsync(id, new MiyousheShopSession(account, uid), ct);
		if (!obj.SupportsExchange)
		{
			throw ShopError("MiyousheShop_Unsupported");
		}
		if (obj.AccountLimitReached)
		{
			throw ShopError("MiyousheShop_LimitReached");
		}
		return obj;
	}

	internal async Task<IReadOnlyList<MiyousheShopTarget>> GetTargetsAsync(MiyousheShopGoods goods, AccountContext account, string uid, CancellationToken ct)
	{
		if (!goods.SupportsExchange)
		{
			throw ShopError("MiyousheShop_Unsupported");
		}
		string communityUid = ((goods.Game == "bbs") ? uid : "");
		string communityBiz = ((goods.Game == "bbs") ? "bbs" : "");
		if (!goods.RequiresAddress && !goods.RequiresRole)
		{
			return new global::_003C_003Ez__ReadOnlySingleElementList<MiyousheShopTarget>(new MiyousheShopTarget("UID " + uid, communityUid, "", communityBiz, 0L));
		}
		string url = (goods.RequiresAddress ? "https://api-takumi.mihoyo.com/account/address/list?point_sn=myb" : ("https://api-takumi.mihoyo.com/binding/api/getUserGameRolesByCookie?game_biz=" + Uri.EscapeDataString(goods.GameBiz)));
		JsonElement element = await ReadAccountDataAsync(url, account, uid, ct);
		if (goods.RequiresAddress)
		{
			return (from item in element.Get("list").Items()
				where item.Number("id") > 0
				select item).Select(delegate(JsonElement item)
			{
				string text = item.Text("connect_name");
				string text2 = item.Text("connect_mobile");
				string[] obj = new string[3]
				{
					item.Text("city_name"),
					(text.Length > 0) ? (text.Substring(0, 1) + "**") : "",
					null
				};
				object obj2;
				if (text2.Length < 4)
				{
					obj2 = "";
				}
				else
				{
					obj2 = "****" + text2.Substring(text2.Length - 4);
				}
				obj[2] = (string)obj2;
				return new MiyousheShopTarget(string.Join(" ", obj).Trim(), communityUid, "", communityBiz, item.Number("id"));
			}).ToArray();
		}
		return (from item in element.Get("list").Items()
			where item.Text("game_biz") == goods.GameBiz && IsDigits(item.Text("game_uid")) && item.Text("region").Length > 0
			select new MiyousheShopTarget($"{item.Text("nickname")} · {item.Text("region_name")} · UID {item.Text("game_uid")}", item.Text("game_uid"), item.Text("region"), goods.GameBiz, 0L)).ToArray();
	}

	internal HttpRequestMessage PrepareExchange(MiyousheShopPlan plan, AccountContext account, string uid)
	{
		MiyousheShopTarget miyousheShopTarget = plan.Target ?? throw ShopError("MiyousheShop_NoTarget");
		Dictionary<string, object> dictionary = new Dictionary<string, object>
		{
			["app_id"] = 1,
			["point_sn"] = "myb",
			["goods_id"] = plan.GoodsId,
			["exchange_num"] = 1,
			["address_id"] = miyousheShopTarget.AddressId
		};
		if (miyousheShopTarget.Uid.Length > 0)
		{
			dictionary["uid"] = miyousheShopTarget.Uid;
		}
		if (miyousheShopTarget.Region.Length > 0)
		{
			dictionary["region"] = miyousheShopTarget.Region;
		}
		if (miyousheShopTarget.GameBiz.Length > 0)
		{
			dictionary["game_biz"] = miyousheShopTarget.GameBiz;
		}
		HttpRequestMessage httpRequestMessage = CreateAccountRequest(HttpMethod.Post, "https://bbs-api.miyoushe.com/common/homushop/v1/web/goods/exchange", account, uid);
		httpRequestMessage.Content = new ByteArrayContent(JsonSerializer.SerializeToUtf8Bytes(dictionary));
		httpRequestMessage.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json")
		{
			CharSet = "utf-8"
		};
		return httpRequestMessage;
	}

	internal async Task<MiyousheShopResult> SubmitAsync(HttpRequestMessage request, CancellationToken ct)
	{
		_ = 1;
		try
		{
			using HttpResponseMessage response = await _http.SendAsync(request, ct);
			if (response.StatusCode == HttpStatusCode.TooManyRequests)
			{
				return new MiyousheShopResult(MiyousheShopPlanStatus.Failed, "MiyousheShop_RateLimited".GetLocalized());
			}
			if (response.Headers.Contains("x-rpc-aigis"))
			{
				return new MiyousheShopResult(MiyousheShopPlanStatus.Verification, "MiyousheShop_ManualVerification".GetLocalized());
			}
			if (!response.IsSuccessStatusCode)
			{
				return new MiyousheShopResult(MiyousheShopPlanStatus.Unknown);
			}
			using JsonDocument jsonDocument = JsonDocument.Parse(await response.Content.ReadAsStringAsync(ct));
			JsonElement rootElement = jsonDocument.RootElement;
			if (!int.TryParse(rootElement.Text("retcode"), out var result))
			{
				return new MiyousheShopResult(MiyousheShopPlanStatus.Unknown);
			}
			MiyousheShopResult result2;
			switch (result)
			{
			case 0:
				result2 = new MiyousheShopResult(MiyousheShopPlanStatus.Succeeded, rootElement.Get("data").Text("order_sn"));
				break;
			case 1028:
			case 1034:
				result2 = new MiyousheShopResult(MiyousheShopPlanStatus.Verification, "MiyousheShop_ManualVerification".GetLocalized());
				break;
			default:
				result2 = new MiyousheShopResult(MiyousheShopPlanStatus.Failed, FormatRejection(rootElement));
				break;
			}
			return result2;
		}
		catch (Exception ex) when (((ex is HttpRequestException || ex is OperationCanceledException || ex is IOException || ex is JsonException) ? 1 : 0) != 0)
		{
			return new MiyousheShopResult(MiyousheShopPlanStatus.Unknown);
		}
	}

	private async Task<JsonElement> ReadAccountDataAsync(string url, AccountContext account, string uid, CancellationToken ct)
	{
		using HttpRequestMessage request = CreateAccountRequest(HttpMethod.Get, url, account, uid);
		using HttpResponseMessage response = await _http.SendAsync(request, ct).ConfigureAwait(continueOnCapturedContext: false);
		response.EnsureSuccessStatusCode();
		using JsonDocument jsonDocument = JsonDocument.Parse(await response.Content.ReadAsStringAsync(ct).ConfigureAwait(continueOnCapturedContext: false));
		if (jsonDocument.RootElement.Text("retcode") != "0")
		{
			throw new MiyousheShopException(FormatRejection(jsonDocument.RootElement));
		}
		JsonElement jsonElement = jsonDocument.RootElement.Get("data");
		if (jsonElement.ValueKind != JsonValueKind.Object)
		{
			throw new InvalidDataException("Invalid shop response.");
		}
		return jsonElement.Clone();
	}

	private static HttpRequestMessage CreateAccountRequest(HttpMethod method, string url, AccountContext account, string uid)
	{
		string text = MiyousheClient.BuildShopCookies(account.Cookies, uid);
		if (account.ServerType != ServerType.Cn || !IsDigits(uid) || text.Length == 0 || text.Any(char.IsControl) || string.IsNullOrEmpty(account.Device.DeviceFp))
		{
			throw ShopError("MiyousheShop_LoginRequired");
		}
		bool flag = new Uri(url).Host == new Uri("https://bbs-api.miyoushe.com").Host;
		HttpRequestMessage httpRequestMessage = new HttpRequestMessage(method, url);
		httpRequestMessage.Headers.Referrer = new Uri((flag ? "https://webstatic.mihoyo.com" : "https://user.mihoyo.com") + "/");
		httpRequestMessage.Headers.TryAddWithoutValidation("Origin", httpRequestMessage.Headers.Referrer.GetLeftPart(UriPartial.Authority));
		httpRequestMessage.Headers.TryAddWithoutValidation("Cookie", text);
		httpRequestMessage.Headers.TryAddWithoutValidation("User-Agent", account.UserAgent.Mobile);
		httpRequestMessage.Headers.TryAddWithoutValidation("Accept", "application/json");
		httpRequestMessage.Headers.TryAddWithoutValidation("x-rpc-client_type", flag ? "1" : "5");
		httpRequestMessage.Headers.TryAddWithoutValidation("x-rpc-app_version", "2.112.0");
		httpRequestMessage.Headers.TryAddWithoutValidation("x-rpc-channel", "appstore");
		httpRequestMessage.Headers.TryAddWithoutValidation("x-rpc-verify_key", "bll8iq97cem8");
		httpRequestMessage.Headers.TryAddWithoutValidation("x-rpc-device_id", account.Device.BbsDeviceId);
		httpRequestMessage.Headers.TryAddWithoutValidation("x-rpc-device_fp", Uri.EscapeDataString(account.Device.DeviceFp));
		httpRequestMessage.Headers.TryAddWithoutValidation("x-rpc-device_model", account.Device.Model);
		httpRequestMessage.Headers.TryAddWithoutValidation("x-rpc-device_name", Uri.EscapeDataString(account.Device.DeviceName));
		httpRequestMessage.Headers.TryAddWithoutValidation("x-rpc-sys_version", account.Device.SysVersion);
		return httpRequestMessage;
	}

	internal static MiyousheShopException ShopError(string key)
	{
		return new MiyousheShopException(key.GetLocalized());
	}

	private static bool IsDigits(string text)
	{
		int length = text.Length;
		if (length > 0 && length <= 20)
		{
			return text.All(char.IsAsciiDigit);
		}
		return false;
	}

	private static string FormatRejection(JsonElement root)
	{
		string text = root.Text("retcode");
		if ((text == "1028" || text == "1034") ? true : false)
		{
			return "MiyousheShop_ManualVerification".GetLocalized();
		}
		bool flag;
		switch (text)
		{
		case "-100":
		case "-2007":
		case "10001":
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		if (flag)
		{
			return "MiyousheShop_LoginRequired".GetLocalized();
		}
		string text2 = root.Text("message");
		return text2.Substring(0, Math.Min(text2.Length, 160)) + " (" + text + ")";
	}
}
