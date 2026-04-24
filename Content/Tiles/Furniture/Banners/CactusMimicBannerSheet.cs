using FargowiltasSouls.Assets.Textures;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Tiles.Furniture.Banners
{
    public class CactusMimicBannerSheet : ModBannerTile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Tiles/Furniture/Banners", Name);
    }
}
