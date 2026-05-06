using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Items;
using FargowiltasSouls.Content.Items.Materials;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Tiles
{
    public class LivingWoodPlankWallItem : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Placables/Furniture/LivingWoodPlanks", Name);
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableWall(ModContent.WallType<LivingWoodPlankWall>());
        }

        public override void AddRecipes()
        {
            CreateRecipe(4)
                .AddIngredient<LivingWoodPlanks>()
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }

    public class LivingWoodPlankWall : ModWall
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Tiles", Name);
        public override void SetStaticDefaults()
        {
            Main.wallHouse[Type] = true;

            DustType = DustID.WoodFurniture;

            AddMapEntry(new Microsoft.Xna.Framework.Color(63, 46, 33));
        }
    }
}
