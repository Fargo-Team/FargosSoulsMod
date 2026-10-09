
using Fargowiltas.Common.Systems.Recipes;
using FargowiltasSouls.Content.Items.Materials;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Armor.Squirrel
{
    [AutoloadEquip(EquipType.Body)]
    public class ExplorerVest : SoulsItem
    {
        public override bool IsLoadingEnabled(Mod mod) => FargowiltasSouls.LoadWIP;
        public override string Texture => FargoTexture.Content.Items.Armor.Explorer.ExplorerVest.KEY;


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
            .AddRecipeGroup("FargowiltasSouls:AnyCopperBar", 8)
            .AddIngredient(ItemID.Leather, 3)
            .AddIngredient(ItemID.AntlionMandible, 3)
            .AddIngredient(ItemID.ShellPileBlock, 3)
            .AddTile(TileID.Anvils)

            .Register();
        }
    }
}