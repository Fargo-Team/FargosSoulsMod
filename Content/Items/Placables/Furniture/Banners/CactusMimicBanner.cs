using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Placables.Furniture.Banners
{
    public class CactusMimicBanner : BaseBanner
    {
        protected override int TileType => ModContent.TileType<CactusMimicBannerTile>();
    }

    public class CactusMimicBannerTile : BaseBannerTile { }
}
