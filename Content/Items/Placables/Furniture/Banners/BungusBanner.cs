using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Placables.Furniture.Banners
{
    public class BungusBanner : BaseBanner
    {
        protected override int TileType => ModContent.TileType<BungusBannerTile>();
    }

    public class BungusBannerTile : BaseBannerTile { }
}
