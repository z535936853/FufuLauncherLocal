using FufuLauncher.Models.Miyoushe;

namespace FufuLauncher.Services.Miyoushe;

internal sealed record MiyousheShopResult(MiyousheShopPlanStatus Status, string Message = "");
