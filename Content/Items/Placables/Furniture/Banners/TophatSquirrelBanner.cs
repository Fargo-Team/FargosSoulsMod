using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Tiles.Furniture.Banners;
using Terraria;
using Terraria.Enums;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Placables.Furniture.Banners
{
    public class TophatSquirrelBanner : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Placables.Furniture.Banners.TophatSquirrelBanner.KEY;

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<TophatSquirrelBannerSheet>());
            Item.width = 14;
            Item.height = 36;
            Item.SetShopValues(ItemRarityColor.Blue1, Item.buyPrice(silver: 10));
        }
    }
}