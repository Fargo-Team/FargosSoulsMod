using System;
using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using FargowiltasSouls.Common.Utilities;
using FargowiltasSouls.Content.Projectiles.Deathrays;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.Champions.Will
{
    public class WillDeathraySmall : BaseDeathray
    {
        public override string Texture => FargoTexture.Content.Projectiles.Deathrays.AbomDeathray.KEY;
        public WillDeathraySmall() : base(60, drawDistance: 3600) { }
        public override bool? CanDamage()
        {
            return false;
        }

        public override void AI()
        {
            Vector2? vector78 = null;
            if (Projectile.velocity.HasNaNs() || Projectile.velocity == Vector2.Zero)
            {
                Projectile.velocity = -Vector2.UnitY;
            }
            NPC npc = FargoSoulsUtil.NPCExists(Projectile.ai[1], ModContent.NPCType<WillChampion>());
            if (npc != null && (npc.ai[0] == 2 && npc.ai[1] < 30 || npc.ai[0] == -1 && npc.ai[1] < 10))
            {
                Projectile.Kill();
                return;
            }
            if (Projectile.velocity.HasNaNs() || Projectile.velocity == Vector2.Zero)
            {
                Projectile.velocity = -Vector2.UnitY;
            }
            float num801 = 0.2f;
            Projectile.localAI[0] += 1f;
            if (Projectile.localAI[0] >= maxTime)
            {
                Projectile.Kill();
                return;
            }
            Projectile.scale = (float)Math.Sin(Projectile.localAI[0] * 3.14159274f / maxTime) * 2.5f * num801;
            if (Projectile.scale > num801)
            {
                Projectile.scale = num801;
            }
            float num804 = Projectile.velocity.ToRotation() - 1.57079637f;
            Projectile.rotation = num804;
            num804 += 1.57079637f;
            Projectile.velocity = num804.ToRotationVector2();
            float num805 = 3f;
            float num806 = Projectile.width;
            Vector2 samplingPoint = Projectile.Center;
            if (vector78.HasValue)
            {
                samplingPoint = vector78.Value;
            }
            float[] array3 = new float[(int)num805];
            //Collision.LaserScan(samplingPoint, Projectile.velocity, num806 * Projectile.scale, 3000f, array3);
            for (int i = 0; i < array3.Length; i++)
                array3[i] = 4000f;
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
            Vector2 vector79 = Projectile.Center + Projectile.velocity * (Projectile.localAI[1] - 14f);
            if (Projectile.localAI[0] < maxTime / 2)
            {
                const int increment = 100;
                for (int i = 0; i < array3[0]; i += increment)
                {
                    if (Main.rand.NextBool(3))
                    {
                        float offset = i + Main.rand.NextFloat(-increment, increment);
                        Vector2 spawnPos = Projectile.position + Projectile.velocity * offset;
                        if (Math.Abs(spawnPos.Y - Main.LocalPlayer.Center.Y) > Main.screenHeight * 0.75f)
                            continue;
                        float spawnRange = Projectile.scale * 1f;
                        Vector2 pos = Projectile.position + Projectile.velocity * offset + Projectile.velocity.RotatedBy(MathHelper.PiOver2) * Main.rand.NextFloat(-spawnRange, spawnRange);
                        ParticleSpawnSettings p = new() { SpawnPosition = pos, Velocity = new(Main.rand.NextFloat(-1f, 1f), 5f), Scale = new(0.5f, 0.8f), Lifetime = Main.rand.Next(20, 41), AdjustToLightColor = false, DrawColor = Color.Lerp(Color.White, Color.Goldenrod, Main.rand.NextFloat(0.5f, 1f)) * 0.5f };
                        SparkParticleEmitter.SpawnSpark(p, easingFunction: Easing.InOutSine);
                    }
                    /*int d = Dust.NewDust(Projectile.position + Projectile.velocity * offset + Projectile.velocity.RotatedBy(MathHelper.PiOver2) * Main.rand.NextFloat(-spawnRange, spawnRange),
                        Projectile.width, Projectile.height, DustID.Firework_Yellow, Scale: 0.6f);
                    Main.dust[d].velocity.X += (Main.dust[d].position.X - Projectile.Center.X) * 0.05f;
                    Main.dust[d].velocity.Y -= 5f;*/
                }
            }

            Projectile.position.X = Projectile.ai[0];
            Projectile.position.X += Main.rand.NextFloat(-0.3f, 0.3f) * Main.rand.NextFloat(10 * 16) * (1f - Projectile.localAI[0] / maxTime);
            Projectile.position -= Projectile.velocity;
        }

        public override void OnKill(int timeLeft)
        {
            if (Projectile.ai[2] == 0f)
            {
                if (FargoSoulsUtil.HostCheck)
                    Projectile.NewProjectile(Terraria.Entity.InheritSource(Projectile), Projectile.Center, Projectile.velocity, ModContent.ProjectileType<WillDeathrayBig>(), Projectile.damage, 0f, Main.myPlayer, 0f, Projectile.ai[1]);
            }
            else
            {
                Terraria.Audio.SoundEngine.PlaySound(SoundID.Zombie125 with
                {
                    MaxInstances = 0,
                    SoundLimitBehavior = Terraria.Audio.SoundLimitBehavior.ReplaceOldest,
                    Volume = 1.5f
                }, Projectile.Center + Vector2.UnitY * 2000);
            }
        }

        public override bool PreDraw(ref Color lightColor) => false;
    }
}