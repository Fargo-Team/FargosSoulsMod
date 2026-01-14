using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Bosses.MechanicalBosses
{
    public class ProbeLaserHostile : ModProjectile
    {

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailingMode[Type] = 2;
            ProjectileID.Sets.TrailCacheLength[Type] = 20;
        }

        public override void SetDefaults()
        {
            Projectile.width = 4;
            Projectile.height = 8;
            Projectile.aiStyle = -1;
            Projectile.hostile = true;
            Projectile.tileCollide = false;

            Projectile.timeLeft = 600;

            Projectile.extraUpdates = 3;
            Projectile.light = 1;

            ProjectileID.Sets.TrailingMode[Type] = 2;
            ProjectileID.Sets.TrailCacheLength[Type] = 25;
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (projHitbox.Intersects(targetHitbox))
                return true;

            float length = Math.Max(Projectile.width, Projectile.velocity.Length() * 2);
            float dummy = 0f;
            Vector2 offset = length / 3 * Projectile.scale * (Projectile.rotation - MathHelper.ToRadians(135f)).ToRotationVector2();
            Vector2 end = Projectile.Center - offset;
            Vector2 tip = Projectile.Center + offset;

            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), end, tip, Projectile.width / 2, ref dummy))
                return true;

            return false;
        }

        public override void AI()
        {
            int totalUpdates = Projectile.MaxUpdates;

            Projectile.rotation = (-Projectile.velocity).ToRotation();

            if (Projectile.localAI[0] == 0)
            {
                Projectile.localAI[0] = 1;
                SoundEngine.PlaySound(SoundID.Item12, Projectile.Center);
            }
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.Electrified, 60);
        }

        public override bool? CanDamage() => Projectile.timeLeft > 10 * (Projectile.extraUpdates + 1);
        public override bool PreDraw(ref Color lightColor)
        {
            var resprite = WorldSavingSystem.EternityMode && SoulConfig.Instance.BossRecolors;
            Texture2D texture = resprite ? Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value : ModContent.Request<Texture2D>(Texture + "_Vanilla").Value;

            FargoSoulsUtil.ProjectileWithTrailDraw(Projectile, lightColor, texture);
            return false;
        }
    }
}