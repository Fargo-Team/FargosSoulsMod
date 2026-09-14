using FargowiltasSouls.Common.Utilities;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons
{
    public class SpearRework : GlobalProjectile
    {
        public override bool InstancePerEntity => true;

        public float SwingDirection = 0f;
        public Vector2 Velocity = Vector2.Zero;

        public static List<int> ReworkedSpears =
        [
                ProjectileID.Spear,
                ProjectileID.AdamantiteGlaive,
                ProjectileID.CobaltNaginata,
                ProjectileID.MythrilHalberd,
                ProjectileID.OrichalcumHalberd,
                ProjectileID.PalladiumPike,
                ProjectileID.TitaniumTrident,
                ProjectileID.Trident,
                ProjectileID.ObsidianSwordfish,
                ProjectileID.Swordfish,
                ProjectileID.ChlorophytePartisan
            ];
        public override void AI(Projectile projectile)
        {
            base.AI(projectile);
            if (WorldSavingSystem.EternityMode && SoulConfig.Instance.WeaponReworks)
            {
                if (ReworkedSpears.Contains(projectile.type))
                {
                    ReworkedSpearSwing(projectile, ref SwingDirection, ref Velocity);
                }
            }
        }
        public static void ReworkedSpearSwing(Projectile projectile, ref float swingDirection, ref Vector2 velocity)
        {
            Texture2D tex = (Texture2D)TextureAssets.Projectile[projectile.type];
            float HoldoutRangeMax = (float)tex.Size().Length() * projectile.scale; //since sprite is diagonal
            float HoldoutRangeMin = (float)projectile.Size.Length(); //(float)-tex.Size().Length() / 4 * projectile.scale; 
            Player player = Main.player[projectile.owner];

            float duration = (float)player.itemAnimationMax;
            int WaitTime = player.itemAnimationMax / 5;
            player.heldProj = projectile.whoAmI;
            projectile.spriteDirection = player.direction;
            if (projectile.ai[1] == 0)
            {
                swingDirection = Main.rand.NextFloat(-0.5f, 0.5f);
            }
            float Swing = 13; //higher value = less swing
            projectile.usesLocalNPCImmunity = true;
            projectile.localNPCHitCooldown = player.itemAnimationMax; //only hit once per swing
                                                                      //projectile.ai[1] is time from spawn
                                                                      //projectile.ai[0] is extension, between 0 and 1
            if (projectile.timeLeft > player.itemAnimationMax)
            {
                projectile.timeLeft = player.itemAnimationMax;
            }

            projectile.ai[1]++;

            float dir = projectile.velocity.ToRotation();

            velocity = Easing.KeyVector2(projectile.ai[1], 0f, duration / 5f, new Vector2(-20, 0).RotatedBy(dir + MathHelper.ToRadians(150 * swingDirection)), new Vector2(HoldoutRangeMax, 0).RotatedBy(dir), Easing.OutBack);
            velocity = Easing.KeyVector2(projectile.ai[1], duration / 5f, duration / 2f, new Vector2(HoldoutRangeMax, 0).RotatedBy(dir), new Vector2(HoldoutRangeMax - 20, 0).RotatedBy(dir), Easing.OutCirc, velocity);
            velocity = Easing.KeyVector2(projectile.ai[1], duration / 2f, duration, new Vector2(HoldoutRangeMax - 20, 0).RotatedBy(dir), new Vector2(30, 3 * swingDirection).RotatedBy(dir), Easing.InCirc, velocity);

            var stretchAmount = Player.CompositeArmStretchAmount.ThreeQuarters;

            if (projectile.ai[1] > duration / 1.5f)
            {
                stretchAmount = Player.CompositeArmStretchAmount.Quarter;
                if (projectile.ai[1] > duration / 1.25f)
                {
                    stretchAmount = Player.CompositeArmStretchAmount.None;
                }
            }
            if (projectile.ai[1] < duration / 6f)
            {
                stretchAmount = Player.CompositeArmStretchAmount.Full;
            }

            projectile.Center = player.MountedCenter + velocity;

            projectile.rotation = Vector2.Zero.AngleTo(velocity);
            projectile.velocity = new Vector2(1, 0).RotatedBy(projectile.rotation);
            if (projectile.spriteDirection == -1)
            {
                projectile.rotation += MathHelper.ToRadians(45f);
            }
            else
            {
                projectile.rotation += MathHelper.ToRadians(135f);
            }

            player.SetCompositeArmFront(true, stretchAmount, velocity.ToRotation() - MathHelper.PiOver2);
            player.SetCompositeArmBack(true, stretchAmount, velocity.ToRotation() - MathHelper.PiOver2 + MathHelper.ToRadians(player.direction * (projectile.velocity.Y * 25f)));
        }

        public static float OrichalcumDoTDamageModifier(float lifeRegen)
        {
            if (lifeRegen > 0)
                return 1f;
            float result = 1f - lifeRegen * 0.001f;
            result = MathHelper.Clamp(result, 1f, 2f);
            return result;
        }
    }
}
