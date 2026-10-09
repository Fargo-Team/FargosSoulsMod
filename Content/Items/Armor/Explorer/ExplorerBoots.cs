 
using FargowiltasSouls.Content.Items.Materials;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Armor.Squirrel
{
    [AutoloadEquip(EquipType.Legs)]
    public class ExplorerBoots : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Armor.Explorer.ExplorerBoots.KEY;

        public override void SetDefaults()
        {
            Item.width = 18;
            Item.height = 18;
            Item.rare = ItemRarityID.Blue;
            Item.value = Item.sellPrice(0, 0, 50);
            Item.defense = 2;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetCritChance(DamageClass.Generic) += 2f;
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