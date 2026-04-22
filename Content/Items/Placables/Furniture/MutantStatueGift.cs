using FargowiltasSouls.Assets.Textures;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Placables.Furniture
{
    public class MutantStatueGift : MutantStatue
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Placables/Furniture", Name);

        public override void SetDefaults()
        {
            base.SetDefaults();

            Item.createTile = ModContent.TileType<Tiles.Furniture.MutantStatueGift>();
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<MutantStatue>()
                .AddIngredient<Masochist>()
                .Register();
        }
    }
}