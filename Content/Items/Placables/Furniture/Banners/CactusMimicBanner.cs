using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Core;
using Terraria;
using Terraria.Enums;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Placables.Furniture.Banners
{
    public class CactusMimicBanner : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Placables.Furniture.Banners.CactusMimicBanner.KEY;

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<Tiles.Furniture.Banners.CactusMimicBannerSheet>());
            Item.width = 14;
            Item.height = 36;
            Item.SetShopValues(ItemRarityColor.Blue1, Terraria.Item.buyPrice(silver: 10));
        }
    }
}
