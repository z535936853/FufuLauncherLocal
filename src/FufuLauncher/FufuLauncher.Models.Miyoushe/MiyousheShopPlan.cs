using System;
using System.Text.Json.Serialization;
using FufuLauncher.Helpers;

namespace FufuLauncher.Models.Miyoushe;

public sealed record MiyousheShopPlan(Guid Id, string GoodsId, string GoodsName, DateTimeOffset OpensAt, string AccountId, string AccountName, long GoodsType, string Game, string GameBiz, MiyousheShopTarget? Target, bool Scheduled, MiyousheShopPlanStatus Status, string Result = "")
{
	[JsonIgnore]
	public string TimeText => string.Format("MiyousheShop_BeijingTime".GetLocalized(), OpensAt.ToOffset(TimeSpan.FromHours(8.0)));

	[JsonIgnore]
	public string StatusText => ("MiyousheShop_Plan" + Status).GetLocalized();

	[JsonIgnore]
	public string RecipientText
	{
		get
		{
			if (!(Target == null))
			{
				return AccountName + " · " + Target.Label;
			}
			return "";
		}
	}

	[JsonIgnore]
	public bool CanRemove
	{
		get
		{
			MiyousheShopPlanStatus status = Status;
			bool flag = ((status == MiyousheShopPlanStatus.Submitting || status == MiyousheShopPlanStatus.Unknown) ? true : false);
			return !flag;
		}
	}

	[JsonIgnore]
	public bool CanResolve => Status == MiyousheShopPlanStatus.Unknown;

	[JsonIgnore]
	public string OfficialLinkText => ((CanResolve || Status == MiyousheShopPlanStatus.Succeeded) ? "MiyousheShop_OfficialHistory" : "MiyousheShop_OfficialGoods").GetLocalized();
}
