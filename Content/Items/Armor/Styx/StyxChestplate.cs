using Fargowiltas.Content.Items.Tiles;
 
using FargowiltasSouls.Content.Items.Materials;
using FargowiltasSouls.Content.Rarities;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Armor.Styx
{
    [AutoloadEquip(EquipType.Body)]
    public class StyxChestplate : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Armor.Styx.StyxChestplate.KEY;


        public override void SetStaticDefaults()
        {
            ArmorIDs.Body.Sets.showsShouldersWhileJumping[Item.bodySlot] = true;
        }

        public override void SetDefaults()
        {
            Item.width = 18;
            Item.height = 18;
            Item.rare = ModContent.RarityType<AbominableRarity>();
            Item.value = Item.sellPrice(0, 25);
            Item.defense = 35;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Generic) += 0.15f;
            player.GetCritChance(DamageClass.Generic) += 10;
            player.endurance += 0.04f;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
            .AddIngredient(ItemID.SoulofMight, 15)
            .AddIngredient(ItemID.LunarBar, 5)
            .AddIngredient<AbomEnergy>(10)
            .AddTile<CrucibleCosmosSheet>()

            .Register();
        }
    }
}