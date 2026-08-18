using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Items.Placables.FramedTiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Materials
{
    public class Bounshroom : ModItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Materials", Name);
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 50;
        }

        public override void SetDefaults()
        {
            Item.width = 21;
            Item.height = 25;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = ItemRarityID.White;
            Item.useTurn = true;
            Item.value = Item.sellPrice(0, 0, 0, 10);
            Item.DefaultToPlaceableTile(ModContent.TileType<BounshroomTile>());
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.GlowingMushroom, 25)
                .AddIngredient(ItemID.PinkGel)
                .AddTile(TileID.WorkBenches)
                .Register();
        }

    }
}