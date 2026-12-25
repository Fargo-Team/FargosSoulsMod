 
using FargowiltasSouls.Content.Items.Placables.Furniture.LivingWoodPlanks;
using Iced.Intel;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Materials
{
    [LegacyName("LivingWoodPlanks")]
    public class Planks : ModItem, IVariants
    {   
        public override string Texture => FargoTexture.Content.Items.Materials.Planks.KEY;

        int IVariants.VariantCount => 3;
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
        }
    }
}