using Fargowiltas.Content.Items.Misc;
using FargowiltasSouls.Content.Items.Materials;
using Terraria;
using Terraria.ID;

namespace FargowiltasSouls.Content.Items.Accessories
{
    public class LivingWoodLure : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Accessories.LivingWoodLure.KEY;

        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.accessory = true;
            Item.rare = ItemRarityID.Blue;
            Item.value = Item.sellPrice(0, 2);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.FargoSouls().LivingWoodLure = true;
        }

        public override void AddRecipes()
        {
            Recipe.Create(Type)
                .AddIngredient<GizmoParts>(2)
                .AddIngredient<Planks>(15)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}

