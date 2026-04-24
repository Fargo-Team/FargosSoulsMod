using FargowiltasSouls.Assets.Textures;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Tiles.Furniture.Banners
{
    public class TophatSquirrelBannerSheet : ModBannerTile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Tiles/Furniture/Banners", Name);
    }
}