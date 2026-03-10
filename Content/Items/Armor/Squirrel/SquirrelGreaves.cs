using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Items.Materials;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Armor.Squirrel
{
    [AutoloadEquip(EquipType.Legs)]
    public class SquirrelGreaves : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Armor/Squirrel", Name);

        public override void SetDefaults()
        {
            Item.width = 18;
            Item.height = 18;
            Item.rare = ItemRarityID.Blue;
            Item.value = Item.sellPrice(0, 0, 50);
            Item.defense = 5;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetCritChance(DamageClass.Generic) += 7;
            player.moveSpeed += 0.10f;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
            .AddIngredient<LivingWoodPlanks>(25)
            .AddRecipeGroup(RecipeGroupID.IronBar, 12)
            .AddTile(TileID.Anvils)

            .Register();
        }
    }
}