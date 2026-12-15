 
using FargowiltasSouls.Content.Items.Materials;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Armor.Squirrel
{
    [AutoloadEquip(EquipType.Legs)]
    public class SquirrelGreaves : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Armor.Squirrel.SquirrelGreaves.KEY;

        public override void SetStaticDefaults()
        {
            ArmorIDs.Legs.Sets.HidesBottomSkin[Item.legSlot] = true;
            ArmorIDs.Legs.Sets.OverridesLegs[Item.legSlot] = true;
        }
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
            .AddIngredient<Planks>(25)
            .AddRecipeGroup(RecipeGroupID.IronBar, 5)
            .AddTile(TileID.Anvils)

            .Register();
        }
    }
}