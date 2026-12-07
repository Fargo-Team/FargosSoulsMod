 
using FargowiltasSouls.Content.Items.Placables.Furniture.LivingWoodPlanks;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Materials
{
    [LegacyName("LivingWoodPlanks")]
    public class Planks : ModItem
    {
        public override string Texture => FargoTexture.Content.Items.Materials.Planks.KEY;
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 50;
        }

        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 20;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = ItemRarityID.White;
            Item.value = Item.sellPrice(0, 0, 0, 0);
            Item.DefaultToPlaceableTile(ModContent.TileType<PlanksTile>());
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<PlanksPlatform>(2)
                .Register();

            CreateRecipe()
                .AddIngredient<PlanksPanel>(4)
                .Register();

            CreateRecipe()
                .AddIngredient<PlanksWall>(4)
                .Register();

            CreateRecipe()
                .AddIngredient<PlanksFence>(4)
                .Register();

            var r = CreateRecipe()
                .AddRecipeGroup(RecipeGroupID.Wood, 5)
                .AddRecipeGroup(RecipeGroupID.IronBar)
                .AddTile(TileID.LivingLoom)
                .DisableDecraft();
            r.ReplaceResult(Type, 5);
            r.Register();
        }
    }
}