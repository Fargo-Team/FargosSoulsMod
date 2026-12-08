using FargowiltasSouls.Common.Graphics.Layering;
using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using FargowiltasSouls.Content.Buffs.Boss;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Content.Projectiles.Deathrays;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.MutantBoss
{
    public class MutantDeathray2 : MutantSpecialDeathray
    {
        public MutantDeathray2() : base(180, drawDistance: 6000) { }
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            ProjectileID.Sets.DontAttachHideToAlpha[Projectile.type] = true;
        }
        public override bool? CanDamage()
        {
            return Projectile.scale >= .7f;
        }
        public override bool CanHitPlayer(Player target)
        {
            return target.hurtCooldowns[1] == 0;
        }
        public override void OnSpawn(IEntitySource source)
        {
            randomNumber = 1;
        }
        public override void AI()
        {
            base.AI();
            ShaderColors[1] = new Vector4(0.035f, 0.063f, 0.188f, 1); // new gradient
            ShaderColors[5] = new Vector4(0.192f, 0.929f, 0.784f, 1);
            meshOffset = Vector2.Normalize(Projectile.velocity) * -3000f;
            textureStretchX1 = 0.6f;

            if (Projectile.velocity.HasNaNs() || Projectile.velocity == Vector2.Zero)
            {
                Projectile.velocity = -Vector2.UnitY;
            }

            Projectile.localAI[0] += 1f;
            if (Projectile.localAI[0] >= maxTime)
            {
                Projectile.Kill();
                return;
            }

            float scaleThreshold = .7f;
            Projectile.scale = (float)Math.Sin(Projectile.localAI[0] * 3.14159274f / maxTime) * 2.5f * scaleThreshold;
            if (Projectile.scale > scaleThreshold)
            {
                Projectile.scale = scaleThreshold;
            }

            float num805 = 3f;
            float num806 = Projectile.width;
            Vector2? vector78 = null;
            Vector2 samplingPoint = Projectile.Center;
            if (vector78.HasValue)
            {
                samplingPoint = vector78.Value;
            }
            float[] array3 = new float[(int)num805];
            //Collision.LaserScan(samplingPoint, Projectile.velocity, num806 * Projectile.scale, 3000f, array3);
            for (int i = 0; i < array3.Length; i++)
                array3[i] = 3000f;
            float num807 = 0f;
            int num3;
            for (int num808 = 0; num808 < array3.Length; num808 = num3 + 1)
            {
                num807 += array3[num808];
                num3 = num808;
            }
            num807 /= num805;
            float amount = 0.5f;
            Projectile.localAI[1] = MathHelper.Lerp(Projectile.localAI[1], num807, amount);

            Projectile.position -= Projectile.velocity;
            Projectile.rotation = Projectile.velocity.ToRotation() - 1.57079637f;
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (projHitbox.Intersects(targetHitbox))
            {
                return true;
            }
            float num6 = 0f;
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center + Vector2.Normalize(Projectile.velocity) * -3000f, Projectile.Center + Projectile.velocity * Projectile.localAI[1], 22f * Projectile.scale * hitboxModifier, ref num6))
            {
                return true;
            }
            return false;
        }
        public override void ShaderVisuals()
        {
            widthJitter += 0.01f;
            if (Projectile.localAI[0] > maxTime / 1.5f)
            {
                if (CountUpIncrement > 0)
                    CountUpIncrement -= 0.001f;
            }
            CountUp += CountUpIncrement;

            if (Projectile.localAI[0] > maxTime / 1.2f)
            {
                decayFactor += 0.1f;
            }
        }
        public override void Particles()
        {
            Vector2 pos = Projectile.Center + Vector2.Normalize(Projectile.velocity) * Main.rand.Next(-drawDistance,drawDistance);
            for (int i = 0; i < 2; i++)
            {
                ParticleSpawnSettings spawninfo = new()
                {
                    SpawnPosition = pos,
                    Velocity = Vector2.Normalize(Projectile.velocity).MoveTowards(Main.rand.NextVector2Circular(1, 0) * pos, 0.2f) * 10 + Main.rand.NextVector2Circular(1, 4),
                    DrawColor = Color.Cyan,
                    Scale = new Vector2(0.1f),
                    Lifetime = 25,
                    Rotation = 1f
                };

                BloomParticleEmitter.SpawnScalingBloom(spawninfo, scaleUpRatio: 6);
            }

        }
        public override float WidthFunction(float x)
        {
            float width = Projectile.width * Projectile.scale;
            return width + (float.Sin(MathHelper.SmoothStep(width * widthJitter, width, x)) * -6);
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(ModContent.BuffType<CurseoftheMoonBuff>(), 240);
            if (ModeHandler.EternityMode)
                target.AddBuff(ModContent.BuffType<MutantFangBuff>(), 180);
        }
        public override void Load()
        {
            DrawAtLayerSystem.OnBeforeNPCs += StartSpriteBatchDrawFunc;
        }

        private static void StartSpriteBatchDrawFunc()
        {
            foreach (var p in Main.ActiveProjectiles)
            {
                if (p.ModProjectile is MutantDeathray2 mproj)
                {
                    Main.spriteBatch.Begin();
                    mproj.DrawFunc(p);
                    Main.spriteBatch.End();
                }
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            return false;
        }
    }
}