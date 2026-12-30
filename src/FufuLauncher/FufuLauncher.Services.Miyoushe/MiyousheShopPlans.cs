using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Models.Miyoushe;

namespace FufuLauncher.Services.Miyoushe;

internal sealed class MiyousheShopPlans(ILocalSettingsService settings)
{
	private const string Setting = "MiyousheShopPlans";

	private readonly SemaphoreSlim _gate = new SemaphoreSlim(1, 1);

	private IReadOnlyList<MiyousheShopPlan>? _items;

	internal event Action? Changed;

	internal async Task<IReadOnlyList<MiyousheShopPlan>> GetAsync()
	{
		await _gate.WaitAsync();
		try
		{
			return await LoadAsync();
		}
		finally
		{
			_gate.Release();
		}
	}

	internal Task<bool> AddAsync(MiyousheShopPlan plan)
	{
		return UpdateAsync(delegate(List<MiyousheShopPlan> items)
		{
			if (plan.Target == null || string.IsNullOrWhiteSpace(plan.AccountId) || (plan.Scheduled && plan.OpensAt <= DateTimeOffset.UtcNow) || items.Any(delegate(MiyousheShopPlan item)
			{
				bool flag = item.AccountId == plan.AccountId;
				if (flag)
				{
					bool flag2 = !plan.Scheduled && item.Scheduled && item.Status == MiyousheShopPlanStatus.Pending && item.OpensAt <= DateTimeOffset.UtcNow.AddSeconds(12.0);
					if (!flag2)
					{
						bool flag3 = item.GoodsId == plan.GoodsId;
						if (flag3)
						{
							MiyousheShopPlanStatus status = item.Status;
							bool flag4 = ((status == MiyousheShopPlanStatus.Submitting || status == MiyousheShopPlanStatus.Unknown) ? true : false);
							flag3 = flag4 || (item.Status == MiyousheShopPlanStatus.Pending && (!plan.Scheduled || item.OpensAt == plan.OpensAt));
						}
						flag2 = flag3;
					}
					flag = flag2;
				}
				return flag;
			}))
			{
				return false;
			}
			items.Add(plan);
			return true;
		});
	}

	internal Task<bool> RemoveAsync(Guid id)
	{
		return UpdateAsync((List<MiyousheShopPlan> items) => items.RemoveAll((MiyousheShopPlan item) => item.Id == id && item.CanRemove) > 0);
	}

	internal Task<bool> TransitionAsync(Guid id, MiyousheShopPlanStatus expected, MiyousheShopPlanStatus next, string result = "")
	{
		return UpdateAsync(delegate(List<MiyousheShopPlan> items)
		{
			int index = items.FindIndex((MiyousheShopPlan item) => item.Id == id && item.Status == expected);
			if (index < 0)
			{
				return false;
			}
			if (next == MiyousheShopPlanStatus.Submitting && items.Any((MiyousheShopPlan item) => item.Id != id && item.AccountId == items[index].AccountId && item.GoodsId == items[index].GoodsId && item.Status == MiyousheShopPlanStatus.Unknown))
			{
				return false;
			}
			items[index] = items[index]with
			{
				Status = next,
				Result = result
			};
			return true;
		});
	}

	internal Task<bool> RecoverAsync(DateTimeOffset startedAt)
	{
		return UpdateAsync(delegate(List<MiyousheShopPlan> items)
		{
			bool result = false;
			for (int num = 0; num < items.Count; num++)
			{
				MiyousheShopPlan miyousheShopPlan = items[num];
				MiyousheShopPlanStatus status = miyousheShopPlan.Status;
				MiyousheShopPlanStatus miyousheShopPlanStatus;
				if (status != MiyousheShopPlanStatus.Pending)
				{
					if (status != MiyousheShopPlanStatus.Submitting)
					{
						goto IL_004a;
					}
					miyousheShopPlanStatus = MiyousheShopPlanStatus.Unknown;
				}
				else
				{
					if (!(miyousheShopPlan.Target == null) && !(miyousheShopPlan.OpensAt < startedAt))
					{
						goto IL_004a;
					}
					miyousheShopPlanStatus = MiyousheShopPlanStatus.Missed;
				}
				goto IL_0052;
				IL_004a:
				miyousheShopPlanStatus = miyousheShopPlan.Status;
				goto IL_0052;
				IL_0052:
				MiyousheShopPlanStatus miyousheShopPlanStatus2 = miyousheShopPlanStatus;
				if (miyousheShopPlanStatus2 != miyousheShopPlan.Status)
				{
					items[num] = miyousheShopPlan with
					{
						Status = miyousheShopPlanStatus2
					};
					result = true;
				}
			}
			return result;
		});
	}

	private async Task<IReadOnlyList<MiyousheShopPlan>> LoadAsync()
	{
		if (_items != null)
		{
			return _items;
		}
		object obj = await settings.ReadSettingAsync("MiyousheShopPlans");
		MiyousheShopPlan[] items;
		if (obj != null)
		{
			if (!(obj is string json))
			{
				throw new InvalidDataException("Invalid shop plans.");
			}
			items = JsonSerializer.Deserialize<MiyousheShopPlan[]>(json) ?? throw new InvalidDataException("Invalid shop plans.");
		}
		else
		{
			items = Array.Empty<MiyousheShopPlan>();
		}
		return _items = items;
	}

	private async Task<bool> UpdateAsync(Func<List<MiyousheShopPlan>, bool> update)
	{
		await _gate.WaitAsync();
		try
		{
			List<MiyousheShopPlan> next = (await LoadAsync()).ToList();
			if (!update(next))
			{
				return false;
			}
			if (!(await settings.TrySaveSettingAsync("MiyousheShopPlans", JsonSerializer.Serialize(next))))
			{
				throw new IOException("Could not save shop plans.");
			}
			_items = next.ToArray();
		}
		finally
		{
			_gate.Release();
		}
		this.Changed?.Invoke();
		return true;
	}
}
