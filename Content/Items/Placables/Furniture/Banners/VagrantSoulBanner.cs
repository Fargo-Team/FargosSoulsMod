using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Placables.Furniture.Banners
{
    public class VagrantSoulBanner : BaseBanner
    {
        protected override int TileType => ModContent.TileType<VagrantSoulBannerTile>();
        public override int KillCount => 10;
    }

    public class VagrantSoulBannerTile : BaseBannerTile { }
}
