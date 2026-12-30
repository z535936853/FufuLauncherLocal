using System.Collections.Generic;

namespace FufuLauncher.Models.Miyoushe;

public sealed record MiyousheShopPage(IReadOnlyList<MiyousheShopGoods> Goods, IReadOnlyList<MiyousheShopGame> Games, long Total);
