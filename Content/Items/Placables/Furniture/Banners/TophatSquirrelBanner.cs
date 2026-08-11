using FargowiltasSouls.Assets.Textures;
using Terraria;
using Terraria.Enums;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Placables.Furniture.Banners
{
    public class TophatSquirrelBanner : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Placables/Furniture/Banners", Name);

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<TophatSquirrelBannerTile>());
            Item.width = 14;
            Item.height = 36;
            Item.SetShopValues(ItemRarityColor.Blue1, Item.buyPrice(silver: 10));
        }
    }
    [LegacyName("TophatSquirrelBannerSheet")]
    public class TophatSquirrelBannerTile : ModBannerTile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Placables/Furniture/Banners", Name);
    }
}