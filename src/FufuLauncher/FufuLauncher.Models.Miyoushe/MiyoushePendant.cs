using System;
using System.Text.Json;
using FufuLauncher.Helpers;

namespace FufuLauncher.Models.Miyoushe;

public sealed record MiyoushePendant(string Id, string Name, string Description, string Author, string Url, long ExpiredTime, long RemainTime, bool Owned, bool IsUsed)
{
	public bool Available
	{
		get
		{
			if (Owned)
			{
				if (ExpiredTime > 0)
				{
					return ExpiredTime > DateTimeOffset.UtcNow.ToUnixTimeSeconds();
				}
				return true;
			}
			return false;
		}
	}

	public string RemainText
	{
		get
		{
			if (RemainTime <= 0)
			{
				if (ExpiredTime <= 0 || Available)
				{
					return "";
				}
				return "MiyoushePendant_Expired".GetLocalized();
			}
			return string.Format("MiyoushePendant_Remain".GetLocalized(), TimeSpan.FromSeconds(RemainTime).Days, TimeSpan.FromSeconds(RemainTime).Hours);
		}
	}

	public string AuthorText
	{
		get
		{
			if (Author.Length != 0)
			{
				return string.Format("MiyoushePendant_Author".GetLocalized(), Author);
			}
			return "";
		}
	}

	public string StateText
	{
		get
		{
			if (!IsUsed)
			{
				if (!Owned)
				{
					return "MiyoushePendant_NotOwned".GetLocalized();
				}
				return "";
			}
			return "MiyoushePendant_Equipped".GetLocalized();
		}
	}

	internal static MiyoushePendant Parse(JsonElement item)
	{
		return new MiyoushePendant(item.Text("id"), item.Text("name"), item.Text("description"), item.Text("author"), item.Text("url"), item.Number("expired_time"), item.Number("remain_time"), item.Flag("owned"), item.Flag("is_used"));
	}
}
