using Fargowiltas.Content.Items.Tiles;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Content.Buffs.Souls;
using FargowiltasSouls.Content.Items.Accessories.Forces;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.Toggler.Content;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories.Enchantments
{
    public class AshWoodEnchant : BaseEnchant
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }

        public override Color nameColor => new(139, 116, 100);


        public override void SetDefaults()
        {
            base.SetDefaults();

            Item.rare = ItemRarityID.Blue;
            Item.value = 10000;
        }
        public static void PassiveEffect(Player player)
        {
            //player.FargoSouls().fireNoDamage = true;
        }
        public override void UpdateInventory(Player player) => PassiveEffect(player);
        public override void UpdateVanity(Player player) => PassiveEffect(player);
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            PassiveEffect(player);
            player.AddEffect<AshWoodEffect>(Item);
            player.AddEffect<AshWoodFireballs>(Item);
            player.lavaMax += 60 * 3;
            if (player.lavaWet)
            {
                player.AddBuff(ModContent.BuffType<ObsidianLavaWetBuff>(), ObsidianEnchant.LavaWetTime);
            }
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.AshWoodHelmet)
                .AddIngredient(ItemID.AshWoodBreastplate)
                .AddIngredient(ItemID.AshWoodGreaves)
                .AddIngredient(ItemID.Fireblossom)
                .AddRecipeGroup("FargowiltasSouls:SpicyPepperOrPomegranate")
                .AddIngredient(ItemID.LavaBucket)
                .AddTile<EnchantedTreeSheet>()
                .Register();
        }
        public override int DamageTooltip(out DamageClass damageClass, out Color? tooltipColor, out int? scaling)
        {
            Player player = Main.LocalPlayer;
            scaling = (int)((player.HeldItem.damage + player.FindAmmo([player.HeldItem.useAmmo]).damage) * player.ActualClassDamage(DamageClass.Magic)) / 2;
            if (scaling < 0)
                scaling = 0;

            int softcapMult = (int)(player.ForceEffect<AshWoodFireballs>() ? 1.75 : 1);
            if (scaling > 24 * softcapMult)
                scaling = ((48 * softcapMult) + scaling) / 3;
            scaling = (int)Math.Round((decimal)scaling, MidpointRounding.AwayFromZero);

            damageClass = DamageClass.Magic;
            tooltipColor = null;
            return 100;
        }
    }
    public class AshWoodEffect : AccessoryEffect
    {
        public override Header ToggleHeader => null;

        public override void PostUpdateEquips(Player player)
        {
            AshWoodEnchant.PassiveEffect(player);
            //player.buffImmune[ModContent.BuffType<OiledBuff>()] = true;
            player.ashWoodBonus = true;
        }
        public static bool TriggerFromDebuffs(Player player)
        {
            for (int i = 0; i < Player.MaxBuffs; i++)
            {
                int type = player.buffType[i];
                if (type > 0 && Main.debuff[type] && FargoSoulsSets.Buffs.Debuffs[type])
                {
                    return true;
                }
            }
            return false;
        }
    }
    public class AshWoodFireballs : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<TerraHeader>();
        public override int ToggleItemType => ModContent.ItemType<AshWoodEnchant>();
        public override bool ExtraAttackEffect => true;
        public override void PostUpdateEquips(Player player)
        {
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            if (modPlayer.AshwoodCD > 0)
                modPlayer.AshwoodCD--;
        }
        public override void TryAdditionalAttacks(Player player, int damage, DamageClass damageType)
        {
            if (!HasEffectEnchant(player))
                return;
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            if (modPlayer.AshwoodCD <= 0 && (AshWoodEffect.TriggerFromDebuffs(player) || player.lavaWet || modPlayer.LavaWet))
            {
                modPlayer.AshwoodCD = modPlayer.ForceEffect<AshWoodEnchant>() ? 20 : 35;

                float softcapMult = 1.75f;
                int effectItemType = EffectItem(player).type;
                Item heldItem = player.HeldItem;
                int ashwood = ModContent.ItemType<AshWoodEnchant>();
                if (!player.ForceEffect<AshWoodFireballs>() && effectItemType == ashwood)
                    softcapMult = 1f;

                float fireballDamage = damage;
                if (heldItem != null && heldItem.IsWeaponWithDamageClass())
                {
                    fireballDamage *= player.ActualClassDamage(DamageClass.Magic) / player.ActualClassDamage(heldItem.DamageType);
                    if (fireballDamage > 24f * softcapMult)
                        fireballDamage = (float)Math.Round(((48f * softcapMult) + fireballDamage) / 3f);
                }
                Vector2 vel = Vector2.Normalize(Main.MouseWorld - player.Center) * 17f;
                vel = vel.RotatedByRandom(Math.PI / 10);

                if (player.whoAmI == Main.myPlayer)
                {
                    int p = Projectile.NewProjectile(GetSource_EffectItem(player), player.Center, vel, ProjectileID.BallofFire, (int)fireballDamage, 1, Main.myPlayer);
                    if (p != Main.maxProjectiles)
                    {
                        Main.projectile[p].DamageType = DamageClass.Magic;
                    }
                }

            }
        }
    }
}
