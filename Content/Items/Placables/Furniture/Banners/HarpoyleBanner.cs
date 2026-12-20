using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Placables.Furniture.Banners
{
    public class HarpoyleBanner : BaseBanner
    {
        protected override int TileType => ModContent.TileType<HarpoyleBannerTile>();
    }

    public class HarpoyleBannerTile : BaseBannerTile { }
}
