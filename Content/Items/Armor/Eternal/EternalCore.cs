using Fargowiltas.Content.Items.Tiles;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Items.Armor.Gaia;
using FargowiltasSouls.Content.Items.Armor.Nekomi;
using FargowiltasSouls.Content.Items.Armor.Styx;
using FargowiltasSouls.Content.Items.Materials;
using FargowiltasSouls.Content.Rarities;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Armor.Eternal
{
    [AutoloadEquip(EquipType.Body)]
    [LegacyName("MutantBody")]
    public class EternalCore : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Armor/Eternal", Name);


        public override void SetDefaults()
        {
            Item.width = 18;
            Item.height = 18;
            Item.rare = ModContent.RarityType<EternitySoulRarity>();
            Item.value = Item.sellPrice(0, 70);
            Item.defense = 70;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Generic) += 0.70f;
            player.GetCritChance(DamageClass.Generic) += 30;

            player.statLifeMax2 += 200;
            player.statManaMax2 += 200;

            player.endurance += 0.3f;

            player.lifeRegen += 7;
            player.lifeRegenCount += 7;
            player.lifeRegenTime += 7;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
            .AddIngredient(ModContent.ItemType<NekomiHoodie>())
            .AddIngredient(ModContent.ItemType<GaiaPlate>())
            .AddIngredient(ModContent.ItemType<StyxChestplate>())
            .AddIngredient(ModContent.ItemType<EternalEnergy>(), 16)
            .AddTile(ModContent.TileType<CrucibleCosmosSheet>())
            .Register();
        }
    }
}