using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Placables.Furniture.Banners
{
    public class WendidogBanner : BaseBanner
    {
        protected override int TileType => ModContent.TileType<WendidogBannerTile>();
    }

    public class WendidogBannerTile : BaseBannerTile { }
}
