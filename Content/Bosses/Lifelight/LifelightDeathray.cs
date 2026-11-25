 
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Content.Projectiles.Deathrays;
using FargowiltasSouls.Core.Systems;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.Lifelight
{
    public class LifelightDeathray : BaseDeathray
    {
        public override string Texture => FargoTexture.Content.Projectiles.Deathrays.AbomDeathray.KEY;

        public LifelightDeathray() : base(3600) { }
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.timeLeft *= 10;
        }

        public override void AI()
        {
            Vector2? vector78 = null;
            if (Projectile.velocity.HasNaNs() || Projectile.velocity == Vector2.Zero)
            {
                Projectile.velocity = -Vector2.UnitY;
            }
            NPC npc = FargoSoulsUtil.NPCExists(Projectile.ai[1], ModContent.NPCType<Lifelight>());
            if (npc == null || !npc.active || npc.type != ModContent.NPCType<Lifelight>())
            {
                Projectile.Kill();
                return;
            }
            else
            {
                Projectile.Center = npc.Center;
                Lifelight lifelight = npc.As<Lifelight>();
                Projectile.rotation = lifelight.GunRotation;
                Projectile.velocity = Projectile.rotation.ToRotationVector2();
                maxTime = Projectile.ai[2];
            }
            if (Projectile.velocity.HasNaNs() || Projectile.velocity == Vector2.Zero)
            {
                Projectile.velocity = -Vector2.UnitY;
            }
            if (Projectile.localAI[0] == 0f)
            {
                //SoundEngine.PlaySound(SoundID.Item12, Projectile.Center);
            }
            float num801 = 1f;
            Projectile.localAI[0] += 1f;
            if (Projectile.localAI[0] >= maxTime)
            {
                Projectile.Kill();
                return;
            }
            Projectile.scale = (float)Math.Sin(Projectile.localAI[0] * 3.14159274f / maxTime) * 2f * num801;
            if (Projectile.scale > num801)
            {
                Projectile.scale = num801;
            }
            float num804 = Projectile.velocity.ToRotation();
            num804 += Projectile.ai[0];
            Projectile.rotation = num804 - 1.57079637f;
            Projectile.velocity = num804.ToRotationVector2();
            float num805 = 3f;
            float num806 = Projectile.width;
            Vector2 samplingPoint = Projectile.Center;
            if (vector78.HasValue)
            {
                samplingPoint = vector78.Value;
            }
            float[] array3 = new float[(int)num805];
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
            Vector2 vector79 = Projectile.Center + Projectile.velocity * (Projectile.localAI[1] - 14f);
            for (int num809 = 0; num809 < 2; num809 = num3 + 1)
            {
                float num810 = Projectile.velocity.ToRotation() + (Main.rand.NextBool(2) ? -1f : 1f) * 1.57079637f;
                float num811 = (float)Main.rand.NextDouble() * 2f + 2f;
                Vector2 vector80 = new((float)Math.Cos((double)num810) * num811, (float)Math.Sin((double)num810) * num811);
                int num812 = Dust.NewDust(vector79, 0, 0, DustID.CopperCoin, vector80.X, vector80.Y, 0, default, 1f);
                Main.dust[num812].noGravity = true;
                Main.dust[num812].scale = 1.7f;
                num3 = num809;
            }
            if (Main.rand.NextBool(5))
            {
                Vector2 value29 = Projectile.velocity.RotatedBy(1.5707963705062866, default) * ((float)Main.rand.NextDouble() - 0.5f) * (float)Projectile.width;
                int num813 = Dust.NewDust(vector79 + value29 - Vector2.One * 4f, 8, 8, DustID.CopperCoin, 0f, 0f, 100, default, 1.5f);
                Dust dust = Main.dust[num813];
                dust.velocity *= 0.5f;
                Main.dust[num813].velocity.Y = -Math.Abs(Main.dust[num813].velocity.Y);
            }

            SpawnSparks();
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            if (WorldSavingSystem.EternityMode)
            {
                target.AddBuff(ModContent.BuffType<SmiteBuff>(), 60 * 4);
            }
        }

        public void SpawnSparks()
        {
            int sparkRate = (int)MathHelper.Lerp(3f, 20f, Utils.GetLerpValue(1f, 0f, Projectile.scale));

            if (Main.rand.NextBool(sparkRate) && Main.netMode != NetmodeID.Server)
            {
                Vector2 position = Projectile.Center + Projectile.velocity * 30f + Main.rand.NextVector2Circular(10f, 10f);

                Vector2 velocity = Main.rand.NextFloat(MathF.Tau).ToRotationVector2() * Main.rand.NextFloat(7f, 15f);

                Color color = Color.Lerp(Color.Gold, Color.OrangeRed, Main.rand.NextFloat(0f, 0.5f));
                if (Main.rand.NextBool(3))
                    color = Color.Lerp(color, Color.Pink, Main.rand.NextFloat(0f, 0.6f));

                SparkParticleEmitter.SpawnSparkWithBloom(new()
                {
                    SpawnPosition = position,
                    Velocity = velocity,
                    DrawColor = color,
                    Scale = new(Main.rand.NextFloat(1.5f, 1.9f)),
                    Lifetime = Main.rand.Next(25, 45)
                }, Color.PaleGoldenrod);
            }
        }
    }
}