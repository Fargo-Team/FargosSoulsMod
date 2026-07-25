using FargowiltasSouls.Assets.Textures;
using Terraria;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Placables.Furniture.Banners
{
    public abstract class BaseBanner : ModItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Placables/Furniture/Banners", Name);
        protected abstract int TileType { get; }
        public virtual int KillCount => 50;


        public override void SetStaticDefaults()
        {
            ItemID.Sets.KillsToBanner[Type] = KillCount;
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType);
            Item.width = 14;
            Item.height = 36;
            Item.SetShopValues(ItemRarityColor.Blue1, Item.buyPrice(silver: 10));
        }
    }

    public abstract class BaseBannerTile : ModBannerTile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Placables/Furniture/Banners", Name);
    }
}
