using FargowiltasSouls.Assets.Textures;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Placables
{
    public class AcornPile : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Placables", Name);
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 10;
        }

        public override void SetDefaults()
        {
            Item.width = 29;
            Item.height = 29;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = ItemRarityID.White;
            Item.useTurn = true;
            Item.value = Item.sellPrice(0, 0, 0, 0);
            Item.DefaultToPlaceableTile(ModContent.TileType<Tiles.AcornPileTile>());
        }
    }
}