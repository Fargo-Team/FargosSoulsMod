using Fargowiltas.Content.Items.Tiles;
using FargowiltasSouls.Content.Projectiles.Accessories.Souls;
using FargowiltasSouls.Content.Projectiles.Weapons.BossWeapons;
using FargowiltasSouls.Content.Projectiles.Weapons.SwarmDrops;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.Toggler.Content;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using static FargowiltasSouls.Content.Items.Weapons.Tyrantlion.MantisBlade;

namespace FargowiltasSouls.Content.Items.Accessories.Enchantments
{
    public class TungstenEnchant : BaseEnchant
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }

        public override Color nameColor => new(176, 210, 178);

        public override void SetDefaults()
        {
            base.SetDefaults();

            Item.rare = ItemRarityID.Blue;
            Item.value = 40000;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.AddEffect<TungstenEffect>(Item);
            player.AddEffect<TungstenShockwaveEffect>(Item);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.TungstenHelmet)
                .AddIngredient(ItemID.TungstenChainmail)
                .AddIngredient(ItemID.TungstenGreaves)
                .AddIngredient(ItemID.TungstenBroadsword)
                .AddIngredient(ItemID.Katana)
                .AddIngredient(ItemID.Ruler)

                .AddTile<EnchantedTreeSheet>()
                .Register();
        }
        public static float Scaling => 0.75f;
        public override int DamageTooltip(out DamageClass damageClass, out Color? tooltipColor, out int? scaling)
        {
            Player player = Main.LocalPlayer;
            scaling = (int)(((player.HeldItem.damage + player.FindAmmo([player.HeldItem.useAmmo]).damage) * player.ActualClassDamage(player.HeldItem.DamageType)) * Scaling);

            int falloffMin = 200;
            if (scaling > falloffMin)
            {
                scaling -= falloffMin;
                scaling = (int)(scaling * MathF.Exp((float)(-scaling / falloffMin)));
                scaling += falloffMin;
            }

            damageClass = DamageClass.Default;
            tooltipColor = null;

            if (scaling < 20)
            {
                scaling = null;
                return 20;
            }

            return (int)(Scaling * 100);
        }
    }
    public class TungstenShockwaveEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<TerraHeader>();
        public override int ToggleItemType => ModContent.ItemType<TungstenEnchant>();
        public override bool ExtraAttackEffect => true;
        public override void PostUpdateMiscEffects(Player player)
        {
            player.IncrementCooldownTowards<TungstenShockwaveEffect>(-1, 0);
        }
        public override void OnHitNPCEither(Player player, NPC target, NPC.HitInfo hitInfo, DamageClass damageClass, int baseDamage, Projectile projectile, Item item)
        {
            if (!HasEffectEnchant(player))
                return;
            if (projectile != null && (projectile.IsMinionOrSentryRelated || (projectile.FargoSouls().TungstenAffected || ProjectileID.Sets.IsAWhip[projectile.type])))
                return;
            if (item != null && FargoGlobalItem.TungstenCondition(item) && player.HasEffect<TungstenEffect>())
                return;

            bool weaponAttack = false;
            if (item != null)
                weaponAttack = true;
            if (projectile != null && projectile.FargoSouls().ItemSource)
                weaponAttack = true;

            if (player.GetCooldown<TungstenShockwaveEffect>() == 0 && weaponAttack)
            {
                int damage = (int)(baseDamage * TungstenEnchant.Scaling);
                if (damage < 20)
                    damage = 20;
                int falloffMin = 200;
                if (damage > falloffMin)
                {
                    damage -= falloffMin;
                    damage = (int)(damage * MathF.Exp(-damage / falloffMin));
                    damage += falloffMin;
                }
                float ai0 = player.ForceEffect<TungstenShockwaveEffect>() ? 1 : 0;
                Projectile.NewProjectile(GetSource_EffectItem(player), target.Center, player.DirectionTo(target.Center), ModContent.ProjectileType<TungstenShockwave>(), damage, 3f, player.whoAmI, ai0);
                player.SetCooldown<TungstenShockwaveEffect>(2.5f * 60);
                if (ai0 == 1)
                    player.SetCooldown<TungstenShockwaveEffect>(2.5f * 60 / 3);
            }
        }
    }
    public class TungstenEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<TerraHeader>();
        public override int ToggleItemType => ModContent.ItemType<TungstenEnchant>();
        public override void PostUpdateMiscEffects(Player player)
        {
            player.whipRangeMultiplier += player.ForceEffect<TungstenEffect>() ? 0.3f : 0.25f;
        }
        public static float SizeMult(FargoSoulsPlayer player) => player.ForceEffect<TungstenEnchant>() ? 1.7f : 1.5f;
        public static float TungstenIncreaseWeaponSize(FargoSoulsPlayer modPlayer) // modplayer variable used for dlc
        {
            return SizeMult(modPlayer);
        }

        public static List<int> TungstenAlwaysAffectProjType =
        [
            ProjectileID.MonkStaffT2,
            ProjectileID.Arkhalis,
            ProjectileID.Terragrim,
            ProjectileID.JoustingLance,
            ProjectileID.HallowJoustingLance,
            ProjectileID.ShadowJoustingLance,
            ModContent.ProjectileType<PrismaRegaliaProj>(),
            //ModContent.ProjectileType<UmbraRegaliaProj>(),
            ModContent.ProjectileType<SlimeKingSlasherProj>(),
            ModContent.ProjectileType<SlimeSlingingSlasherProj>(),
            ProjectileID.TerraBlade2,
            ProjectileID.NightsEdge
        ];
        public static List<int> TungstenAlwaysAffectProjStyle =
        [
            ProjAIStyleID.Spear,
            ProjAIStyleID.ShortSword,
            ProjAIStyleID.Flail,
            ProjAIStyleID.SleepyOctopod,
            ProjAIStyleID.NightsEdge
        ];
        public static List<int> TungstenNerfedProjType =
        [
            ProjectileID.PiercingStarlight,
            ModContent.ProjectileType<SlimeKingSlasherProj>(),
            ModContent.ProjectileType<SlimeSlingingSlasherProj>(),
            ModContent.ProjectileType<PrismaRegaliaProj>(),
            ModContent.ProjectileType<MantisBladeProj>()
        ];
        public static bool TungstenAlwaysAffectProj(Projectile projectile)
        {
            return ProjectileID.Sets.IsAWhip[projectile.type] ||
                TungstenAlwaysAffectProjType.Contains(projectile.type) ||
                TungstenAlwaysAffectProjStyle.Contains(projectile.aiStyle);
        }
        public static List<int> TungstenNeverAffectProjType =
        [

        ];
        public static List<int> TungstenNeverAffectProjStyle =
        [
            ProjAIStyleID.Yoyo
        ];
        public static bool TungstenNerfedProj(Projectile projectile) => TungstenNerfedProjType.Contains(projectile.type);
        public static bool TungstenNeverAffectsProj(Projectile projectile)
        {
            return TungstenNeverAffectProjType.Contains(projectile.type) ||
                TungstenNeverAffectProjStyle.Contains(projectile.aiStyle);
        }

        public static float TungstenIncreaseProjSize(Projectile projectile, FargoSoulsPlayer modPlayer, IEntitySource? source)
        {
            // Prevents projectiles shot from size boosted sources from triggering shockwaves
            if (source is EntitySource_ItemUse e2 && e2.Item is Item item)
            {
                if (FargoGlobalItem.TungstenCondition(item))
                    projectile.FargoSouls().TungstenAffected = true;
            }
            else if (source is EntitySource_Parent e)
            {
                if (e.Entity is Item item2)
                {
                    if (FargoGlobalItem.TungstenCondition(item2))
                        projectile.FargoSouls().TungstenAffected = true;
                }
                else if (e.Entity is Projectile sourceProj)
                {
                    if (sourceProj.FargoSouls().TungstenAffected)
                        projectile.FargoSouls().TungstenAffected = true;
                }
            }
            if (TungstenNeverAffectsProj(projectile) || !projectile.DamageType.CountsAsClass(DamageClass.Melee))
                return 0f;
            bool canAffect = false;
            if (TungstenAlwaysAffectProj(projectile) || projectile.FargoSouls().IsAHeldProj)
                canAffect = true;
            if (canAffect)
            {
                float scaleIncrease = SizeMult(modPlayer) - 1;
                if (TungstenNerfedProj(projectile))
                    scaleIncrease /= 2;

                projectile.FargoSouls().TungstenAffected = true;

                return scaleIncrease;
            }

            return 0f;
        }
    }
}
