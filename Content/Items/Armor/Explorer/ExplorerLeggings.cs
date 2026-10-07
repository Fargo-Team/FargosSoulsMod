 
using FargowiltasSouls.Content.Items.Materials;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Armor.Squirrel
{
    [AutoloadEquip(EquipType.Legs)]
    public class ExplorerLeggings : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Armor.Explorer.ExplorerLeggings.KEY;

        public override void SetDefaults()
        {
            Item.width = 18;
            Item.height = 18;
            Item.rare = ItemRarityID.Blue;
            Item.value = Item.sellPrice(0, 0, 50);
            Item.defense = 3;
        }

        public override void UpdateEquip(Player player)
        {

        }

        public override void AddRecipes()
        {
            CreateRecipe()
            .AddRecipeGroup("FargowiltasSouls:AnyCopperBar", 10)
            .AddIngredient(ItemID.Leather, 4)
            .AddIngredient(ItemID.AntlionMandible, 4)
            .AddIngredient(ItemID.ShellPileBlock, 4)
            .AddTile(TileID.Anvils)

            .Register();
        }
    }
}