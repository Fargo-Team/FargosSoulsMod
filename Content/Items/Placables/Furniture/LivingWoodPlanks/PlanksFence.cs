 
using FargowiltasSouls.Content.Items.Materials;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Placables.Furniture.LivingWoodPlanks
{
    public class PlanksFence : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Placables.Furniture.LivingWoodPlanks.PlanksFence.KEY;
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableWall(ModContent.WallType<PlanksFenceTile>());
        }

        public override void AddRecipes()
        {
            CreateRecipe(4)
                .AddIngredient<Planks>()
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }

    public class PlanksFenceTile : ModWall
    {
        public override string Texture => FargoTexture.Content.Items.Placables.Furniture.LivingWoodPlanks.PlanksFenceTile.KEY;
        public override void SetStaticDefaults()
        {
            Main.wallHouse[Type] = true;
            Main.wallLight[Type] = true;

            DustType = DustID.WoodFurniture;

            AddMapEntry(new Microsoft.Xna.Framework.Color(63, 46, 33));
        }
    }
}
