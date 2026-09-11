using Fargowiltas.Content.Items.Tiles;
using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Content.Items.Accessories.Forces;
using FargowiltasSouls.Content.Items.Materials;
using FargowiltasSouls.Content.Rarities;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories.Souls
{
    [AutoloadEquip(EquipType.Shield)]
    public class TerrariaSoul : BaseSoul
    {
        public override float DrawScaleMultiplier => 1.2f;
        public override List<AccessoryEffect> ActiveSkillTooltips =>
            [AccessoryEffectLoader.GetEffect<ParryEffect>(),
             AccessoryEffectLoader.GetEffect<StardustEffect>(),
             AccessoryEffectLoader.GetEffect<SpiritTornadoEffect>()];

        public static List<int> Forces =
            [
            ModContent.ItemType<TimberForce>(),
            ModContent.ItemType<TerraForce>(),
            ModContent.ItemType<EarthForce>(),
            ModContent.ItemType<NatureForce>(),
            ModContent.ItemType<LifeForce>(),
            ModContent.ItemType<DeathForce>(),
            ModContent.ItemType<SpiritForce>(),
            ModContent.ItemType<WillForce>(),
            ModContent.ItemType<CosmoForce>()
            ];
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            Main.RegisterItemAnimation(Item.type, new DrawAnimationRectangularV(6, 6, 8));
            ItemID.Sets.AnimatesAsSoul[Item.type] = true;
        }

        public override bool PreDrawTooltipLine(DrawableTooltipLine line, ref int yOffset)
        {
            return true;
        }

        public override void SetDefaults()
        {
            base.SetDefaults();

            Item.value = 5000000;
            Item.rare = ModContent.RarityType<AbominableRarity>();
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            FargoSoulsPlayer modPlayer = player.FargoSouls();

            foreach (int force in Forces)
                modPlayer.ForceEffects.Add(force);

            modPlayer.TerrariaSoul = true;
            modPlayer.WizardEnchantActive = true;

            //TIMBER
            ModContent.GetInstance<TimberForce>().UpdateAccessory(player, hideVisual);
            //TERRA
            ModContent.GetInstance<TerraForce>().UpdateAccessory(player, hideVisual);
            //EARTH
            ModContent.GetInstance<EarthForce>().UpdateAccessory(player, hideVisual);
            //NATURE
            ModContent.GetInstance<NatureForce>().UpdateAccessory(player, hideVisual);
            //LIFE
            ModContent.GetInstance<LifeForce>().UpdateAccessory(player, hideVisual);
            //SPIRIT
            ModContent.GetInstance<SpiritForce>().UpdateAccessory(player, hideVisual);
            //SHADOW
            ModContent.GetInstance<DeathForce>().UpdateAccessory(player, hideVisual);
            //WILL
            ModContent.GetInstance<WillForce>().UpdateAccessory(player, hideVisual);
            //COSMOS
            ModContent.GetInstance<CosmoForce>().UpdateAccessory(player, hideVisual);

        }

        public override void UpdateVanity(Player player)
        {
            player.FargoSouls().WoodEnchantDiscount = true;
            player.AddEffect<LightningImmunity>(Item);
            IronEnchant.PassiveEffects(player, Item);
        }

        public override void UpdateInventory(Player player)
        {
            player.FargoSouls().WoodEnchantDiscount = true;
            player.AddEffect<LightningImmunity>(Item);
            IronEnchant.PassiveEffects(player, Item);
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            foreach (int force in Forces)
                recipe.AddIngredient(force);

            recipe.AddIngredient<AbomEnergy>(10)
            .AddTile<CrucibleCosmosSheet>()
            .Register();
        }
    }
}
