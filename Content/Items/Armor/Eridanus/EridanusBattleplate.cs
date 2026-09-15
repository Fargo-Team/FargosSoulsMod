using Fargowiltas.Content.Items.Tiles;
 
using FargowiltasSouls.Content.Items.Materials;
using FargowiltasSouls.Content.Rarities;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Armor.Eridanus
{
    [AutoloadEquip(EquipType.Body)]
    public class EridanusBattleplate : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Armor.Eridanus.EridanusBattleplate.KEY;


        public override void SetDefaults()
        {
            Item.width = 18;
            Item.height = 18;
            Item.rare = ModContent.RarityType<EridanusRarity>();
            Item.value = Item.sellPrice(0, 20);
            Item.defense = 30;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Generic) += 0.05f;
            player.GetCritChance(DamageClass.Generic) += 10;
            player.endurance += 0.04f;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
            .AddIngredient<Eridanium>(5)
            .AddIngredient(ItemID.FragmentSolar, 5)
            .AddIngredient(ItemID.FragmentVortex, 5)
            .AddIngredient(ItemID.FragmentNebula, 5)
            .AddIngredient(ItemID.FragmentStardust, 5)
            .AddTile<LuminiteOmniforgeTile>()

            .Register();
        }
    }
}