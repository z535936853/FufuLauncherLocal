using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Helpers;
using FufuLauncher.Models;
using FufuLauncher.Models.MiHoYo.Identity;
using FufuLauncher.Models.Miyoushe;
using FufuLauncher.Services.MiHoYo;
using FufuLauncher.Services.MiHoYo.Fingerprint;

namespace FufuLauncher.Services.Miyoushe;

internal sealed class MiyousheShopExecution(MiyousheShopPlans plans, MiyousheShopClient client, AccountManager accounts, AccountIdentityService identity, DeviceFpService deviceFingerprint)
{
	private static readonly TimeSpan PrepareLead = TimeSpan.FromSeconds(25.0);

	private static readonly TimeSpan ReserveLead = TimeSpan.FromSeconds(1.0);

	private static readonly TimeSpan DeadlineGrace = TimeSpan.FromSeconds(2.0);

	private readonly DateTimeOffset _startedAt = DateTimeOffset.UtcNow;

	private readonly SemaphoreSlim _recoveryGate = new SemaphoreSlim(1, 1);

	private bool _recovered;

	private readonly ConcurrentDictionary<string, SemaphoreSlim> _accountGates = new ConcurrentDictionary<string, SemaphoreSlim>();

	private readonly SemaphoreSlim _wake = new SemaphoreSlim(0);

	internal event Action<MiyousheShopPlan>? Completed;

	internal async Task<MiyousheShopSession> GetCatalogSessionAsync(string accountId, CancellationToken ct)
	{
		(AccountEntry, AccountContext) obj = await GetIdentityAsync(accountId, ct);
		var (accountEntry, _) = obj;
		return new MiyousheShopSession(obj.Item2, accountEntry.Stuid);
	}

	internal async Task<IReadOnlyList<MiyousheShopTarget>> GetTargetsAsync(string accountId, MiyousheShopGoods goods, CancellationToken ct)
	{
		var (accountEntry, account) = await GetIdentityAsync(accountId, ct);
		return await client.GetTargetsAsync(goods, account, accountEntry.Stuid, ct);
	}

	internal async Task<bool> ScheduleAsync(MiyousheShopPlan plan)
	{
		await RecoverAsync();
		return await plans.AddAsync(plan);
	}

	internal async Task<MiyousheShopResult> ExchangeNowAsync(MiyousheShopPlan plan)
	{
		await RecoverAsync();
		return (await ExecuteAsync(plan, CancellationToken.None)) ?? new MiyousheShopResult(MiyousheShopPlanStatus.Unknown);
	}

	internal async Task RunAsync(CancellationToken ct)
	{
		Dictionary<Guid, Task> workers = new Dictionary<Guid, Task>();
		plans.Changed += Wake;
		try
		{
			_ = 3;
			try
			{
				while (!ct.IsCancellationRequested)
				{
					TimeSpan delay = Timeout.InfiniteTimeSpan;
					try
					{
						await RecoverAsync();
						KeyValuePair<Guid, Task>[] array = workers.Where<KeyValuePair<Guid, Task>>((KeyValuePair<Guid, Task> w) => w.Value.IsCompleted).ToArray();
						for (int num = 0; num < array.Length; num++)
						{
							KeyValuePair<Guid, Task> finished = array[num];
							await finished.Value;
							workers.Remove(finished.Key);
						}
						IReadOnlyList<MiyousheShopPlan> source = await plans.GetAsync();
						DateTimeOffset utcNow = DateTimeOffset.UtcNow;
						foreach (MiyousheShopPlan item in from item in source
							where item.Scheduled && item.Status == MiyousheShopPlanStatus.Pending
							orderby item.OpensAt
							select item)
						{
							if (!workers.ContainsKey(item.Id))
							{
								TimeSpan timeSpan = item.OpensAt - utcNow - PrepareLead;
								if (timeSpan > TimeSpan.Zero)
								{
									delay = ((timeSpan < TimeSpan.FromSeconds(5.0)) ? timeSpan : TimeSpan.FromSeconds(5.0));
									break;
								}
								workers.Add(item.Id, RunScheduledAsync(item, ct));
							}
						}
						if (delay == Timeout.InfiniteTimeSpan && workers.Count > 0)
						{
							delay = TimeSpan.FromSeconds(5.0);
						}
					}
					catch (Exception) when (!ct.IsCancellationRequested)
					{
						delay = TimeSpan.FromSeconds(30.0);
					}
					await _wake.WaitAsync(delay, ct);
				}
			}
			catch (OperationCanceledException) when (ct.IsCancellationRequested)
			{
			}
		}
		finally
		{
			plans.Changed -= Wake;
			await Task.WhenAll(workers.Values);
		}
	}

	private async Task RunScheduledAsync(MiyousheShopPlan plan, CancellationToken ct)
	{
		try
		{
			MiyousheShopResult miyousheShopResult = await ExecuteAsync(plan, ct);
			if (miyousheShopResult != null && !ct.IsCancellationRequested)
			{
				this.Completed?.Invoke(plan with
				{
					Status = miyousheShopResult.Status,
					Result = miyousheShopResult.Message
				});
			}
		}
		catch (Exception)
		{
		}
	}

	private async Task<MiyousheShopResult?> ExecuteAsync(MiyousheShopPlan plan, CancellationToken ct)
	{
		bool reserved = false;
		bool sending = false;
		try
		{
			if (TooLate(plan))
			{
				return await FinishAsync(plan, MiyousheShopPlanStatus.Pending, new MiyousheShopResult(MiyousheShopPlanStatus.Missed));
			}
			using CancellationTokenSource prepare = CancellationTokenSource.CreateLinkedTokenSource(ct);
			if (plan.Scheduled)
			{
				TimeSpan timeSpan = plan.OpensAt - DateTimeOffset.UtcNow + DeadlineGrace;
				if (timeSpan <= TimeSpan.Zero)
				{
					return await FinishAsync(plan, MiyousheShopPlanStatus.Pending, new MiyousheShopResult(MiyousheShopPlanStatus.Missed));
				}
				prepare.CancelAfter(timeSpan);
			}
			using HttpRequestMessage request = await PrepareAsync(plan, prepare.Token);
			if (plan.Scheduled)
			{
				await WaitUntilAsync(plan.OpensAt - ReserveLead, prepare.Token);
			}
			SemaphoreSlim gate = _accountGates.GetOrAdd(plan.AccountId, (string _) => new SemaphoreSlim(1, 1));
			await gate.WaitAsync(prepare.Token);
			try
			{
				if (TooLate(plan))
				{
					return await FinishAsync(plan, MiyousheShopPlanStatus.Pending, new MiyousheShopResult(MiyousheShopPlanStatus.Missed));
				}
				bool flag = ((!plan.Scheduled) ? (await plans.AddAsync(plan with
				{
					Status = MiyousheShopPlanStatus.Submitting
				})) : (await plans.TransitionAsync(plan.Id, MiyousheShopPlanStatus.Pending, MiyousheShopPlanStatus.Submitting)));
				reserved = flag;
				if (!reserved)
				{
					return await FinishAsync(plan, MiyousheShopPlanStatus.Pending, new MiyousheShopResult(MiyousheShopPlanStatus.Failed, "MiyousheShop_Conflict".GetLocalized()));
				}
				if (plan.Scheduled)
				{
					await WaitUntilAsync(plan.OpensAt, ct);
				}
				ct.ThrowIfCancellationRequested();
				MiyousheShopResult result;
				if (TooLate(plan))
				{
					result = new MiyousheShopResult(MiyousheShopPlanStatus.Missed);
				}
				else
				{
					if (FindAccount(plan.AccountId) == null)
					{
						throw MiyousheShopClient.ShopError("MiyousheShop_LoginRequired");
					}
					sending = true;
					result = await client.SubmitAsync(request, ct);
				}
				return await FinishAsync(plan, MiyousheShopPlanStatus.Submitting, result);
			}
			finally
			{
				gate.Release();
			}
		}
		catch (Exception ex)
		{
			if (ex is OperationCanceledException && ct.IsCancellationRequested && !reserved)
			{
				return null;
			}
			MiyousheShopResult result = (sending ? new MiyousheShopResult(MiyousheShopPlanStatus.Unknown) : ((TooLate(plan) || ct.IsCancellationRequested) ? new MiyousheShopResult(MiyousheShopPlanStatus.Missed) : new MiyousheShopResult(MiyousheShopPlanStatus.Failed, (ex is MiyousheShopException) ? ex.Message : "MiyousheShop_PrepareError".GetLocalized())));
			try
			{
				return await FinishAsync(plan, reserved ? MiyousheShopPlanStatus.Submitting : MiyousheShopPlanStatus.Pending, result);
			}
			catch when (sending)
			{
				return result;
			}
		}
	}

	private async Task<MiyousheShopResult?> FinishAsync(MiyousheShopPlan plan, MiyousheShopPlanStatus expected, MiyousheShopResult result)
	{
		if (!plan.Scheduled && expected == MiyousheShopPlanStatus.Pending)
		{
			return result;
		}
		if (!plan.Scheduled && result.Status != MiyousheShopPlanStatus.Unknown)
		{
			await plans.TransitionAsync(plan.Id, expected, result.Status, result.Message);
			await plans.RemoveAsync(plan.Id);
			return result;
		}
		return (await plans.TransitionAsync(plan.Id, expected, result.Status, result.Message)) ? result : null;
	}

	private async Task<HttpRequestMessage> PrepareAsync(MiyousheShopPlan plan, CancellationToken ct)
	{
		(AccountEntry, AccountContext) tuple = await GetIdentityAsync(plan.AccountId, ct);
		AccountEntry account = tuple.Item1;
		AccountContext context = tuple.Item2;
		MiyousheShopGoods miyousheShopGoods = await client.GetAccountGoodsAsync(plan.GoodsId, context, account.Stuid, ct);
		if (miyousheShopGoods.Type == plan.GoodsType && !(miyousheShopGoods.Game != plan.Game) && !(miyousheShopGoods.GameBiz != plan.GameBiz))
		{
			DateTimeOffset? end = miyousheShopGoods.End;
			if (end.HasValue)
			{
				DateTimeOffset valueOrDefault = end.GetValueOrDefault();
				if (valueOrDefault <= plan.OpensAt)
				{
					goto IL_01de;
				}
			}
			if (!(plan.Scheduled ? (!MatchesSale(miyousheShopGoods, plan.OpensAt)) : (!miyousheShopGoods.IsAvailable)))
			{
				IReadOnlyList<MiyousheShopTarget> source = await client.GetTargetsAsync(miyousheShopGoods, context, account.Stuid, ct);
				MiyousheShopTarget target = plan.Target;
				if ((object)target == null || !source.Any((MiyousheShopTarget candidate) => candidate.Uid == target.Uid && candidate.Region == target.Region && candidate.GameBiz == target.GameBiz && candidate.AddressId == target.AddressId))
				{
					throw MiyousheShopClient.ShopError("MiyousheShop_NoTarget");
				}
				return client.PrepareExchange(plan, context, account.Stuid);
			}
		}
		goto IL_01de;
		IL_01de:
		throw MiyousheShopClient.ShopError("MiyousheShop_SaleChanged");
	}

	private async Task RecoverAsync()
	{
		await _recoveryGate.WaitAsync();
		try
		{
			if (!_recovered)
			{
				await plans.RecoverAsync(_startedAt);
				_recovered = true;
			}
		}
		finally
		{
			_recoveryGate.Release();
		}
	}

	private async Task<(AccountEntry Account, AccountContext Context)> GetIdentityAsync(string id, CancellationToken ct)
	{
		AccountEntry account = FindAccount(id) ?? throw MiyousheShopClient.ShopError("MiyousheShop_LoginRequired");
		await deviceFingerprint.WaitStartupSyncAsync().WaitAsync(ct).ConfigureAwait(continueOnCapturedContext: false);
		return (Account: account, Context: await identity.BuildAsync(id, ct));
	}

	private AccountEntry? FindAccount(string id)
	{
		return accounts.GetAllAccounts().FirstOrDefault((AccountEntry item) => item.Id == id && item.ServerType == "cn" && item.Id == "cn_" + item.Stuid);
	}

	private static bool TooLate(MiyousheShopPlan plan)
	{
		if (plan.Scheduled)
		{
			return DateTimeOffset.UtcNow - plan.OpensAt > DeadlineGrace;
		}
		return false;
	}

	private static bool MatchesSale(MiyousheShopGoods goods, DateTimeOffset opensAt)
	{
		string status = goods.Status;
		if ((status == "not_in_sell" || status == "online") ? true : false)
		{
			if (!(goods.NextOpening == opensAt))
			{
				if (goods.IsAvailable)
				{
					if (!(goods.Restock == opensAt))
					{
						return goods.SaleStart == opensAt;
					}
					return true;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	private static async Task WaitUntilAsync(DateTimeOffset time, CancellationToken ct)
	{
		while (true)
		{
			TimeSpan timeSpan = time - DateTimeOffset.UtcNow;
			if (!(timeSpan > TimeSpan.Zero))
			{
				break;
			}
			await Task.Delay(timeSpan, ct);
		}
	}

	private void Wake()
	{
		if (_wake.CurrentCount == 0)
		{
			_wake.Release();
		}
	}
}
