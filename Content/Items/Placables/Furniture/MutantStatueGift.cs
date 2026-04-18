using FargowiltasSouls.Assets.Textures;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Placables.Furniture
{
    public class MutantStatueGift : MutantStatue
    {
        public override string Texture => FargoTexture.Content.Items.Placables.Furniture.MutantStatueGift.KEY;

        public override void SetDefaults()
        {
            base.SetDefaults();

            Item.createTile = ModContent.TileType<Tiles.Furniture.MutantStatueGift>();
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<MutantStatue>())
                .AddIngredient(ModContent.ItemType<Masochist>())
                .Register();
        }
    }
}