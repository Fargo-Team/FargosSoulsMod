using Fargowiltas.Content.Items.Tiles;
using FargowiltasSouls.Common.Collections;
using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories.Forces
{
    public class NatureForce : BaseForce
    {
        public override float DrawScaleMultiplier => 1.4f;
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            Enchants[Type] =
            [
                ModContent.ItemType<CrimsonEnchant>(),
                ModContent.ItemType<MoltenEnchant>(),
                ModContent.ItemType<RainEnchant>(),
                ModContent.ItemType<FrostEnchant>(),
                ModContent.ItemType<ChlorophyteEnchant>(),
                ModContent.ItemType<ShroomiteEnchant>()
            ];

            SoulsItemSets.HasPassiveInventoryEffects[Type] = true;

            Main.RegisterItemAnimation(Item.type, new DrawAnimationRectangularV(6, 11, 7, 74));
            ItemID.Sets.AnimatesAsSoul[Item.type] = true;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            SetActive(player);
            player.AddEffect<NatureEffect>(Item);

            // crimson
            player.AddEffect<CrimsonEffect>(Item);
            // molten
            player.AddEffect<MoltenEffect>(Item);
            // rain
            //player.AddEffect<RainUmbrellaEffect>(Item);
            // frost
            player.AddEffect<FrostEffect>(Item);
            player.AddEffect<SnowEffect>(Item);
            // chloro
            //player.AddEffect<ChloroMinion>(Item);
            player.FargoSouls().ChlorophyteEnchantActive = true;
            player.AddEffect<JungleHerbEffect>(Item);
            player.AddEffect<JungleDashEffect>(Item);
            player.AddEffect<JungleSporesEffect>(Item);
            player.AddEffect<JungleDashCooldownEffect>(Item);
            // shroomite
            player.AddEffect<ShroomiteHealEffect>(Item);
            if (player.HasEffect<ShroomiteHealEffect>())
                player.AddEffect<ShroomiteMushroomPriority>(Item);
            player.AddEffect<ShroomiteShroomEffect>(Item);
        }
        public override void UpdateVanity(Player player)
        {
            player.AddEffect<LightningImmunity>(Item);
        }
        public override void UpdateInventory(Player player)
        {
            player.AddEffect<LightningImmunity>(Item);
        }
        public override void SafeModifyTooltips(List<TooltipLine> tooltips)
        {
            float bonus = 4f * Main.LocalPlayer.statLife / 50;
            int i = tooltips.FindIndex(line => line.Name == "Tooltip4");
            if (i != -1)
                tooltips[i].Text = string.Format(tooltips[i].Text, bonus);
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            foreach (int ench in Enchants[Type])
                recipe.AddIngredient(ench);
            recipe.AddTile<LuminiteOmniforgeTile>();
            recipe.Register();
        }

        public override int DamageTooltip(out DamageClass damageClass, out Color? tooltipColor, out int? scaling)
        {
            damageClass = DamageClass.Generic;
            tooltipColor = null;
            scaling = null;

            //tooltip gives the maxxed charge dmg always
            int damage = NatureEffect.BaseDamage(Main.LocalPlayer);
            damage += (int)(damage * SnowEffect.MULT_CAP(Main.LocalPlayer));
            return damage;
        }
    }
    public class NatureEffect : AccessoryEffect
    {
        public override Header ToggleHeader => null;
        //public override int ToggleItemType => ModContent.ItemType<NatureForce>();
        public static int BaseDamage(Player player) => FargoSoulsUtil.HighestDamageTypeScaling(player, 146);
        public static int DamageFormula(Player player)
        {
            int damage = BaseDamage(player);
            float buildup = (float)player.FargoSouls().SnowEnchantBuildup / SnowEffect.SNOW_CAP(player);
            damage += (int)(damage * buildup * SnowEffect.MULT_CAP(player));
            return damage;
        }
    }
}
