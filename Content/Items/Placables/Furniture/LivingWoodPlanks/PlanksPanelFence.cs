 
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Placables.Furniture.LivingWoodPlanks
{
    public class PlanksPanelFence : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Placables.Furniture.LivingWoodPlanks.PlanksPanelFence.KEY;
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableWall(ModContent.WallType<PlanksPanelFenceTile>());
        }

        public override void AddRecipes()
        {
            CreateRecipe(4)
                .AddIngredient<PlanksPanel>()
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }

    public class PlanksPanelFenceTile : ModWall
    {
        public override string Texture => FargoTexture.Content.Items.Placables.Furniture.LivingWoodPlanks.PlanksPanelFenceTile.KEY;
        public override void SetStaticDefaults()
        {
            Main.wallHouse[Type] = true;
            Main.wallLight[Type] = true;

            DustType = DustID.WoodFurniture;

            AddMapEntry(new Microsoft.Xna.Framework.Color(63, 46, 33));
        }
    }
}
