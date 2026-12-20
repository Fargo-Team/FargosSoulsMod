using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Placables.Furniture.Banners
{
    public class FlonxBanner : BaseBanner
    {
        protected override int TileType => ModContent.TileType<FlonxBannerTile>();
        public override int KillCount => 10;
    }

    public class FlonxBannerTile : BaseBannerTile { }
}
