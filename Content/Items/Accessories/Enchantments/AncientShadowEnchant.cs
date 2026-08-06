using Fargowiltas.Content.Items.Tiles;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Items.Accessories.Forces;
using FargowiltasSouls.Content.Projectiles.Accessories.Souls;
using FargowiltasSouls.Content.UI.Elements;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.Toggler.Content;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using static System.Net.Mime.MediaTypeNames;

namespace FargowiltasSouls.Content.Items.Accessories.Enchantments
{
    public class AncientShadowEnchant : BaseEnchant
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }

        public override Color nameColor => new(94, 85, 220);

        public override void SetDefaults()
        {
            base.SetDefaults();

            Item.rare = ItemRarityID.Green;
            Item.value = 100000;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.AddEffect<AncientShadowBolt>(Item);
        }

        public override void AddRecipes()
        {
            CreateRecipe()

                .AddIngredient(ItemID.AncientShadowHelmet)
                .AddIngredient(ItemID.AncientShadowScalemail)
                .AddIngredient(ItemID.AncientShadowGreaves)
                .AddIngredient(ItemID.WarAxeoftheNight)
                .AddIngredient(ItemID.TentacleSpike)
                .AddIngredient(ItemID.PurpleClubberfish)

                .AddTile<EnchantedTreeSheet>()
                .Register();
        }
        public override int DamageTooltip(out DamageClass damageClass, out Color? tooltipColor, out int? scaling)
        {
            Player player = Main.LocalPlayer;
            scaling = AncientShadowBolt.BaseDamage(player, player.HeldItem.damage + player.FindAmmo([player.HeldItem.useAmmo]).damage);
            if (scaling < 0) scaling = 0;
            damageClass = DamageClass.Generic;
            tooltipColor = null;
            return 75;
        }
    }
    public class AncientShadowBolt : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<ShadowHeader>();
        public override int ToggleItemType => ModContent.ItemType<AncientShadowEnchant>();
        public override bool ExtraAttackEffect => true;
        public override void PostUpdateMiscEffects(Player player)
        {
            if (!player.HasEffectEnchant<AncientShadowBolt>() || player.HasEffect<ShadowForceTendrilEffect>())
                return;
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            player.IncrementCooldownTowards<AncientShadowBolt>(-1, 0);
        }
        public override void OnHitNPCEither(Player player, NPC target, NPC.HitInfo hitInfo, DamageClass damageClass, int baseDamage, Projectile projectile, Item item)
        {
            if (!player.HasEffectEnchant<AncientShadowBolt>() || player.HasEffect<ShadowForceTendrilEffect>())
                return;
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            if (hitInfo.Crit && hitInfo.Damage >= 3 && player.GetCooldown<AncientShadowBolt>() <= 0)
            {
                // stack effect
                bool force = player.ForceEffect<AncientShadowBolt>();
                player.SetCooldown<AncientShadowBolt>(force ? 20 : 30);

                int damage = BaseDamage(player, baseDamage);
                int spd = 20;
                SoundEngine.PlaySound(SoundID.Item103 with { Volume = 0.4f }, player.Center);
                for (int i = -1; i < 2; i += 2)
                {
                    Vector2 aim = (target != null && target.Alive() && target.Hostile()) ? target.Center : Main.MouseWorld;
                    Projectile.NewProjectile(player.GetSource_EffectItem<AncientShadowBolt>(), player.Center, player.DirectionTo(aim) * spd, ModContent.ProjectileType<ShadowBolt>(),
                        damage, 0, player.whoAmI, ai0: force.ToInt(), ai1: i);
                }
                
            }
        }
        public static int BaseDamage(Player player, int baseDamage)
        {
            float projDamage = (int)(baseDamage * 7.5f / 10f);
            if (player.HeldItem != null && player.HeldItem.IsWeaponWithDamageClass())
            {
                projDamage = FargoSoulsUtil.HighestDamageTypeScaling(player, (int)projDamage) / player.ActualClassDamage(player.HeldItem.DamageType);
                float softcap = player.ForceEffect<BorealEffect>() ? 60f : 18f;
                if (projDamage > softcap) // diminishing returns
                    projDamage = (float)Math.Round(((2f * softcap) + projDamage) / 3f); // (https://www.desmos.com/calculator/vyaqqoegxq)
            }
            return (int)projDamage;
        }
    }
}
