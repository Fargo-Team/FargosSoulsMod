using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Tiles.Furniture.Paintings;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Placables.Furniture.Paintings
{
    public class Squirrelisa : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Placables/Furniture/Paintings", Name);
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<SquirrelisaTile>());
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<Materials.LivingWoodPlanks>(), 8)
                .AddIngredient(ItemID.Silk, 12)
                .AddTile(TileID.Sawmill)
                .Register();
        }
    }
}
