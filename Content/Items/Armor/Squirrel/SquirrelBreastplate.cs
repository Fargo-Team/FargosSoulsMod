using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Items.Materials;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Armor.Squirrel
{
    [AutoloadEquip(EquipType.Body)]
    public class SquirrelBreastplate : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Armor/Squirrel", Name);


        public override void SetDefaults()
        {
            Item.width = 18;
            Item.height = 18;
            Item.rare = ItemRarityID.Blue;
            Item.value = Item.sellPrice(0, 0, 50);
            Item.defense = 6;
        }

        public override void UpdateEquip(Player player)
        {
            
        }

        public override void AddRecipes()
        {
            CreateRecipe()
            .AddIngredient<LivingWoodPlanks>(30)
            .AddRecipeGroup(RecipeGroupID.IronBar, 16)
            .AddTile(TileID.Anvils)

            .Register();
        }
    }
}