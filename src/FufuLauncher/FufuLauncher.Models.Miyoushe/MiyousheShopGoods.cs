using System;
using System.Text.Json;
using FufuLauncher.Helpers;

namespace FufuLauncher.Models.Miyoushe;

public sealed record MiyousheShopGoods(string Id, string Name, string Icon, long Price, long Stock, bool Unlimited, string Status, DateTimeOffset? SaleStart, DateTimeOffset? Restock, long RestockQuantity, DateTimeOffset? End, string Description, string Details, long Type, string Game, string GameBiz)
{
	public bool AccountLimitReached { get; init; }

	public bool IsAvailable
	{
		get
		{
			if (!AccountLimitReached && Status == "online" && (Unlimited || Stock > 0))
			{
				DateTimeOffset? end = End;
				if (end.HasValue)
				{
					DateTimeOffset valueOrDefault = end.GetValueOrDefault();
					return valueOrDefault > DateTimeOffset.UtcNow;
				}
				return true;
			}
			return false;
		}
	}

	public bool RequiresAddress
	{
		get
		{
			long type = Type;
			if (type == 1 || type == 4)
			{
				return true;
			}
			return false;
		}
	}

	public bool RequiresRole
	{
		get
		{
			if (Type == 2)
			{
				return Game != "bbs";
			}
			return false;
		}
	}

	public bool SupportsExchange
	{
		get
		{
			long type = Type;
			if (type >= 1 && type <= 6)
			{
				if (RequiresRole)
				{
					return GameBiz.Length > 0;
				}
				return true;
			}
			return false;
		}
	}

	public DateTimeOffset? NextOpening
	{
		get
		{
			string status = Status;
			if (!AccountLimitReached)
			{
				if (!(status == "not_in_sell"))
				{
					if (status == "online" && !Unlimited && Stock == 0L)
					{
						return Restock;
					}
					return null;
				}
				return SaleStart ?? Restock;
			}
			return null;
		}
	}

	public string PriceText => string.Format("MiyousheShop_Price".GetLocalized(), Price);

	public string CatalogTimingText
	{
		get
		{
			DateTimeOffset? nextOpening = NextOpening;
			if (nextOpening.HasValue)
			{
				DateTimeOffset valueOrDefault = nextOpening.GetValueOrDefault();
				return string.Format(((Status == "online") ? "MiyousheShop_CatalogRestock" : "MiyousheShop_CatalogOpening").GetLocalized(), valueOrDefault.ToOffset(TimeSpan.FromHours(8.0)));
			}
			return "";
		}
	}

	public string StockText
	{
		get
		{
			string status = Status;
			if (!AccountLimitReached)
			{
				if (!(status == "not_in_sell"))
				{
					if (status == "online")
					{
						if (Unlimited)
						{
							return "MiyousheShop_Unlimited".GetLocalized();
						}
						if (Stock > 0)
						{
							return string.Format("MiyousheShop_Stock".GetLocalized(), Stock);
						}
						return "MiyousheShop_SoldOut".GetLocalized();
					}
					return "MiyousheShop_Unavailable".GetLocalized();
				}
				return "MiyousheShop_Upcoming".GetLocalized();
			}
			return "MiyousheShop_LimitReachedLabel".GetLocalized();
		}
	}

	internal static MiyousheShopGoods Parse(JsonElement item, bool authenticated)
	{
		string id = item.Text("goods_id");
		string name = item.Text("goods_name");
		string text = item.Text("icon");
		MiyousheShopGoods miyousheShopGoods = new MiyousheShopGoods(id, name, (text != null && text.Length > 0) ? text : item.Get("cover").Text("url"), item.Number("price"), item.Number("total"), item.Flag("unlimit"), item.Text("status"), ReadTime(item, "sale_start_time") ?? ReadTime(item, "start"), ReadTime(item, "next_time"), item.Number("next_num"), ReadTime(item, "end"), item.Text("goods_desc"), item.Text("goods_detail"), item.Number("type"), item.Text("game"), item.Text("game_biz"));
		int accountLimitReached;
		if (authenticated && item.Text("account_cycle_type") != "not_limit")
		{
			long num = item.Number("account_cycle_limit");
			if (num > 0)
			{
				accountLimitReached = ((item.Number("account_exchange_num") >= num) ? 1 : 0);
				goto IL_0132;
			}
		}
		accountLimitReached = 0;
		goto IL_0132;
		IL_0132:
		miyousheShopGoods.AccountLimitReached = (byte)accountLimitReached != 0;
		return miyousheShopGoods;
	}

	private static DateTimeOffset? ReadTime(JsonElement item, string key)
	{
		long num = item.Number(key);
		if (num <= 0 || num > 253402300799L)
		{
			return null;
		}
		return DateTimeOffset.FromUnixTimeSeconds(num);
	}
}
