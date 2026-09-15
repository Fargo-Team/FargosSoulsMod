using Fargowiltas.Content.Items.Tiles;
 
using FargowiltasSouls.Content.Items.Armor.Gaia;
using FargowiltasSouls.Content.Items.Armor.Nekomi;
using FargowiltasSouls.Content.Items.Armor.Styx;
using FargowiltasSouls.Content.Items.Materials;
using FargowiltasSouls.Content.Rarities;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Armor.Eternal
{
    [AutoloadEquip(EquipType.Legs)]
    [LegacyName("MutantPants")]
    public class EternalLeggings : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Armor.Eternal.EternalLeggings.KEY;


        public override void SetDefaults()
        {
            Item.width = 18;
            Item.height = 18;
            Item.rare = ModContent.RarityType<EternitySoulRarity>();
            Item.value = Item.sellPrice(0, 50);
            Item.defense = 50;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Generic) += 0.50f;
            player.GetCritChance(DamageClass.Generic) += 20;

            player.moveSpeed += 0.4f;
            player.GetAttackSpeed(DamageClass.Melee) += 0.4f;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
            .AddIngredient<NekomiLeggings>()
            .AddIngredient<GaiaGreaves>()
            .AddIngredient<StyxLeggings>()
            .AddIngredient<EternalEnergy>(12)
            .AddTile<CrucibleCosmosSheet>()
            .Register();
        }
    }
}