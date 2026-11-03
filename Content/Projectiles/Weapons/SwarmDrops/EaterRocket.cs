using System;
using FargowiltasSouls.Assets.Particles;
 
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
namespace FargowiltasSouls.Content.Projectiles.Weapons.SwarmDrops
{
    public class EaterRocket : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Weapons.SwarmWeapons.EaterRocket.KEY;
        public float targetRotation;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 4;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
            Main.projFrames[Type] = 8;
        }
        public override void SetDefaults()
        {
            Projectile.width = 24;
            Projectile.height = 24;
            Projectile.aiStyle = ProjAIStyleID.Arrow;
            AIType = ProjectileID.Bullet;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.timeLeft = 600;
            Projectile.extraUpdates = 1;
            Projectile.Opacity = 0f;
        }

        public override void OnSpawn(IEntitySource source)
        {
            Projectile.frame = Main.rand.Next(Main.projFrames[Type]);
            Projectile.ai[1] = Main.rand.NextFloat(-10, 10);
        }

        public override void AI()
        {
            if (Projectile.Opacity < 1f)
                Projectile.Opacity += 0.1f;
            else Projectile.Opacity = 1f;

            if (Projectile.ai[2] != 0f)
            {
                const int period = 65;

                if (Projectile.localAI[0] == 0f)
                {
                    Projectile.localAI[0] = 1f;
                    Projectile.localAI[2] = 50;
                    targetRotation = Projectile.velocity.ToRotation();
                }

                float speed = Projectile.velocity.Length();
                float rotation = targetRotation + (float)Math.PI / 4 * (float)Math.Sin(2 * (float)Math.PI * Projectile.localAI[2] / period) * Projectile.ai[2];
                if (++Projectile.localAI[2] > period)
                    Projectile.localAI[2] = 0;
                Projectile.velocity = speed * rotation.ToRotationVector2();
            }

            if (Projectile.timeLeft == ContentSamples.ProjectilesByType[Type].timeLeft)
            {
                for (int j = 0; j < 3; j++)
                {
                    Vector2 pos = Projectile.Center - Projectile.velocity + (Main.player[Projectile.owner] != null ? Main.player[Projectile.owner].velocity : Vector2.Zero);
                    Color color = Color.Lerp(Color.Lime, Color.Black, Main.rand.NextFloat(0.3f, 0.7f));
                    int lifetime = Main.rand.Next(16, 24);
                    ParticleSpawnSettings p = new() { SpawnPosition = pos, Velocity = Projectile.velocity * Main.rand.NextFloat(0.3f, 0.65f), DrawColor = color, Lifetime = lifetime, Scale = new(1f) };
                    SmokeParticleEmitter.SpawnSmoke(p, scaleChangeRate: 0.04f, rotationOffset: MathF.Tau / 4 + Main.rand.NextFloat(MathF.Tau / 4));
                }
            }

            if (Projectile.Opacity > 0.3f)
            {
                float max = 3;
                for (int i = 0; i < max; i++)
                {
                    Dust d = Dust.NewDustPerfect(Projectile.Center - Projectile.velocity / max * i, DustID.CursedTorch, Main.rand.NextVector2Circular(0.2f, 0.2f), Scale: Projectile.scale * 0.8f);
                    d.noGravity = true;
                }
            }

            Projectile.Animate(4);

            DelegateMethods.v3_1 = new Vector3(0, 0.8f, 0);
            Utils.PlotTileLine(Projectile.Center, Projectile.Center + Projectile.velocity, 10, DelegateMethods.CastLight);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.CursedInferno, 420);
        }

        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            width = 6;
            height = 6;
            return base.TileCollideStyle(ref width, ref height, ref fallThrough, ref hitboxCenterFrac);
        }

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 3; i++)
            {
                Vector2 vel = Projectile.velocity.RotatedByRandom(MathHelper.PiOver2 * 0.5f) * Main.rand.NextFloat(1f, 1.5f);
                new RectangleParticle(Main.rand.NextVector2FromRectangle(Projectile.Hitbox) + vel, vel, Color.Lime, 0.2f, 40, true).Spawn();
            }

            //i dont know how else to prevent one specific variant of a sound from playing so yeah
            SoundEngine.PlaySound(new SoundStyle("Terraria/Sounds/Custom/dd2_betsy_fireball_impact_" + (Main.rand.NextBool() ? "1" : "2")) with { Volume = 0.7f, MaxInstances = 1 }, Projectile.Center);

            for (int j = 0; j < 3; j++)
            {
                Color color = Color.Lerp(Color.Lime, Color.Black, Main.rand.NextFloat(0.3f, 0.7f));
                int lifetime = Main.rand.Next(18, 32);
                ParticleSpawnSettings p = new() { SpawnPosition = Main.rand.NextVector2FromRectangle(Projectile.Hitbox), Velocity = Projectile.velocity.RotatedByRandom(MathHelper.TwoPi) / 4, DrawColor = color, Lifetime = lifetime, Scale = new(2f) };
                SmokeParticleEmitter.SpawnSmoke(p, scaleChangeRate: 0.02f, rotationOffset: Main.rand.NextFloat(MathF.Tau));
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture2D13 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value;
            Texture2D glowTexture = FargoTexture.Content.Projectiles.Weapons.SwarmWeapons.EaterRocket_glow.Asset.Value;
            int num156 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value.Height / Main.projFrames[Projectile.type]; //ypos of lower right corner of sprite to draw
            int y3 = num156 * Projectile.frame; //ypos of upper left corner of sprite to draw
            Rectangle rectangle = new(0, y3, texture2D13.Width, num156);
            Vector2 origin2 = rectangle.Size() / 2f;
            SpriteEffects effects = Projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            for (int i = 0; i < ProjectileID.Sets.TrailCacheLength[Projectile.type]; i++)
            {
                Color color27 = Color.Lime * Projectile.Opacity * 0.55f;
                color27 *= (float)(ProjectileID.Sets.TrailCacheLength[Projectile.type] - i) / ProjectileID.Sets.TrailCacheLength[Projectile.type];
                Vector2 value4 = Projectile.oldPos[i];
                float num165 = Projectile.oldRot[i];
                Main.EntitySpriteDraw(texture2D13, value4 + Projectile.Size / 2f - Main.screenPosition + new Vector2(0, Projectile.gfxOffY), new Rectangle?(rectangle), color27, num165, origin2, Projectile.scale, effects, 0);
            }

            Main.EntitySpriteDraw(texture2D13, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Rectangle?(rectangle), Projectile.GetAlpha(lightColor), Projectile.rotation, origin2, Projectile.scale, effects, 0);
            Main.EntitySpriteDraw(glowTexture, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Rectangle?(rectangle), Color.White, Projectile.rotation, origin2, Projectile.scale, effects, 0);
            return false;
        }
    }
}