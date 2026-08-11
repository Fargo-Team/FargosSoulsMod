using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Placables.Furniture.Banners
{
    public class SnowElementalBanner : BaseBanner
    {
        protected override int TileType => ModContent.TileType<SnowElementalBannerTile>();
    }

    public class SnowElementalBannerTile : BaseBannerTile { }
}
