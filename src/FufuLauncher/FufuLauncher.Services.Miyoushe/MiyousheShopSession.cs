using FufuLauncher.Models.MiHoYo.Identity;

namespace FufuLauncher.Services.Miyoushe;

internal sealed record MiyousheShopSession(AccountContext Context, string Uid);
