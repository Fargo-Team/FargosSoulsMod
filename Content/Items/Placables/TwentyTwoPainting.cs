using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Tiles;
using Terraria.ID;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Placables
{
    public class TwentyTwoPainting : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Placables", "TwentyTwoPainting");
        public override void SetStaticDefaults()
        {

            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 20;
            Item.maxStack = Item.CommonMaxStack;
            Item.useTurn = true;
            Item.autoReuse = true;
            Item.useAnimation = 15;
            Item.useTime = 10;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.consumable = true;
            Item.rare = ItemRarityID.Blue;
            Item.createTile = ModContent.TileType<TwentyTwoPaintingSheet>();
        }
    }
}