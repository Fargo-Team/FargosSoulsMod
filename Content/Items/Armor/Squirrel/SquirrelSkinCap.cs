using FargowiltasSouls.Assets.Textures;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Armor.Squirrel
{
    [AutoloadEquip(EquipType.Head)]
    public class SquirrelSkinCap : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Armor/Squirrel", Name);

        public override void SetStaticDefaults()
        {

        }

        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 26;
            Item.rare = ItemRarityID.Blue;
            Item.value = Item.sellPrice(0, 0, 50);
            Item.defense = 3;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetAttackSpeed(DamageClass.SummonMeleeSpeed) += 0.1f;
        }

        public override void AddRecipes()
        {
            //TEMPORARY!!! remove when added to workshop
            CreateRecipe()
            .AddRecipeGroup("FargowiltasSouls:AnySquirrel", 5)
            .AddTile(TileID.Loom)
            .Register();
        }
    }
}